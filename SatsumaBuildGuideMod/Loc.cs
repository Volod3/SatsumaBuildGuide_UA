namespace SatsumaBuildGuideMod;

internal static class Loc
{
	public static bool Fa;

	public static bool Uk;

	public static string Pick(string en, string fa)
	{
		if (!Fa || string.IsNullOrEmpty(fa))
		{
			return en;
		}
		return fa;
	}

	public static string Pick(string en, string fa, string uk)
	{
		if (Uk)
		{
			if (string.IsNullOrEmpty(uk))
			{
				return en;
			}
			return uk;
		}
		return Pick(en, fa);
	}
}
