namespace SatsumaBuildGuideMod;

internal class Bolt
{
	public int Count;

	public int Wrench;

	public string Note;

	public string NoteFa;

	public string NoteUk;

	public string Format()
	{
		string text = ((Count >= 0) ? (Count + " x") : "? x") + " wrench " + Wrench;
		if (!string.IsNullOrEmpty(Note))
		{
			text = text + "  (" + Note + ")";
		}
		return text;
	}

	public string FormatFa()
	{
		string text = ((Count >= 0) ? Count.ToString() : "?") + " پیچ، آچار " + Wrench;
		string text2 = ((!string.IsNullOrEmpty(NoteFa)) ? NoteFa : Note);
		if (!string.IsNullOrEmpty(text2))
		{
			text = text + "  (" + text2 + ")";
		}
		return text;
	}

	public string FormatUk()
	{
		string text = ((Count >= 0) ? (Count + " x") : "? x") + " ключ " + Wrench;
		string text2 = ((!string.IsNullOrEmpty(NoteUk)) ? NoteUk : Note);
		if (!string.IsNullOrEmpty(text2))
		{
			text = text + "  (" + text2 + ")";
		}
		return text;
	}

	public string FormatLoc()
	{
		if (Loc.Uk)
		{
			return FormatUk();
		}
		if (!Loc.Fa)
		{
			return Format();
		}
		return FormatFa();
	}
}
