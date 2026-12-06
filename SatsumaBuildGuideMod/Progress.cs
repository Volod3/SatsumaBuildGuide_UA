using System.Collections.Generic;

namespace SatsumaBuildGuideMod;

internal class Progress
{
	public readonly List<Step> Steps;

	public readonly IdSet Done = new IdSet();

	public int Index;

	public Step Current => Steps[Index];

	public bool Finished => Done.Count >= Steps.Count;

	public Progress(List<Step> steps)
	{
		Steps = steps;
	}

	public int FirstUndone(int start)
	{
		for (int i = start; i < Steps.Count; i++)
		{
			if (!Done.Contains(Steps[i].Id))
			{
				return i;
			}
		}
		return Steps.Count - 1;
	}

	public void Next()
	{
		Done.Add(Current.Id);
		if (Index < Steps.Count - 1)
		{
			Index++;
		}
	}

	public void Back()
	{
		if (Index > 0)
		{
			Index--;
		}
		Done.Remove(Current.Id);
	}

	private bool PhaseHasUndone(string phaseId)
	{
		for (int i = 0; i < Steps.Count; i++)
		{
			if (Steps[i].PhaseId == phaseId && !Done.Contains(Steps[i].Id))
			{
				return true;
			}
		}
		return false;
	}

	public List<PhaseSummary> Summary()
	{
		List<PhaseSummary> list = new List<PhaseSummary>();
		for (int i = 0; i < Steps.Count; i++)
		{
			Step step = Steps[i];
			PhaseSummary phaseSummary = ((list.Count > 0) ? list[list.Count - 1] : null);
			if (phaseSummary == null || phaseSummary.Id != step.PhaseId)
			{
				phaseSummary = new PhaseSummary
				{
					Id = step.PhaseId,
					Title = step.PhaseTitle
				};
				list.Add(phaseSummary);
			}
			phaseSummary.Total++;
			if (Done.Contains(step.Id))
			{
				phaseSummary.Done++;
			}
		}
		return list;
	}

	public void MovePhase(int direction)
	{
		List<PhaseSummary> list = Summary();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Id == Current.PhaseId)
			{
				num = i;
				break;
			}
		}
		int num2 = num + direction;
		if (num2 < 0 || num2 >= list.Count)
		{
			return;
		}
		string id = list[num2].Id;
		for (int j = 0; j < Steps.Count; j++)
		{
			if (!(Steps[j].PhaseId != id))
			{
				Index = (PhaseHasUndone(id) ? FirstUndone(j) : j);
				break;
			}
		}
	}

	public void Reset()
	{
		Done.Clear();
		Index = 0;
	}

	public void Restore(List<string> done, string current)
	{
		Done.Clear();
		if (done != null)
		{
			for (int i = 0; i < done.Count; i++)
			{
				for (int j = 0; j < Steps.Count; j++)
				{
					if (Steps[j].Id == done[i])
					{
						Done.Add(done[i]);
						break;
					}
				}
			}
		}
		Index = FirstUndone(0);
		if (string.IsNullOrEmpty(current))
		{
			return;
		}
		for (int k = 0; k < Steps.Count; k++)
		{
			if (Steps[k].Id == current)
			{
				Index = k;
				break;
			}
		}
	}
}
