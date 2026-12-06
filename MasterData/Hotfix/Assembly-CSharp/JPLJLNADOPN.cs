using System;

public static class JPLJLNADOPN
{
	private static string EHGFOKMNIIP(string AIAFJJENNMK)
	{
		return AIAFJJENNMK.Replace('/', '\\');
	}

	public static bool AJOMGGFNJLF(string AIAFJJENNMK, string BBFAPKDLJOO = null)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return false;
		}
		string text = EHGFOKMNIIP(AIAFJJENNMK);
		if (!text.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
		{
			if (!IFJABGMAMOB(text, "Assets\\ArtsResource\\Scene\\SLG") && (!IFJABGMAMOB(text, "Assets\\ArtsResource\\Effect") || IFJABGMAMOB(text, "Assets\\ArtsResource\\Effect\\AVG") || text.EndsWith("prefab", StringComparison.OrdinalIgnoreCase)) && !IFJABGMAMOB(text, "Assets\\ArtsResource\\SkillTimeline") && (!IFJABGMAMOB(text, "Assets\\ArtsResource\\Enemy") || text.EndsWith(".controller", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".mesh", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".anim", StringComparison.OrdinalIgnoreCase)) && (!IFJABGMAMOB(text, "Assets\\ArtsResource\\NPC") || text.EndsWith(".controller", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".mesh", StringComparison.OrdinalIgnoreCase)) && (!IFJABGMAMOB(text, "Assets\\ArtsResource\\Player\\") || text.EndsWith(".mesh", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".controller", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".anim", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".overrideController", StringComparison.OrdinalIgnoreCase)) && (!IFJABGMAMOB(text, "Assets\\ArtsResource\\PlayerNonBattle\\") || text.EndsWith(".controller", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".anim", StringComparison.OrdinalIgnoreCase)) && (!IFJABGMAMOB(text, "Assets\\ArtsResource\\Weapon") || text.EndsWith(".mesh", StringComparison.OrdinalIgnoreCase) || text.EndsWith("prefab", StringComparison.OrdinalIgnoreCase)) && (!IFJABGMAMOB(text, "Assets\\_UI") || text.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(BBFAPKDLJOO)))
			{
				return IFJABGMAMOB(text, "Assets\\ArtsResource\\AVGRes");
			}
			return true;
		}
		return false;
	}

	private static bool IFJABGMAMOB(string LJOKKHADJFE, string OCMBBOHMIPN)
	{
		return LJOKKHADJFE.IndexOf(OCMBBOHMIPN, StringComparison.OrdinalIgnoreCase) >= 0;
	}
}
