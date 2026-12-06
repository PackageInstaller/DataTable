public static class BlockDefine
{
	public enum EffectType
	{
		hit,
		highlight,
		disappear,
		touch,
		loop,
		trigger,
		warning
	}

	public const string ANIM_OPENINIG = "opening";

	public const string ANIM_TURN_ON = "turn_on";

	public const string ANIM_TURN_OFF = "turn_off";

	public const string EFFECT = "effect";

	public const string BASE = "base";

	public const string EFFECT_HIT = "effect/hit";

	public const string EFFECT_HIGHLIGHT = "effect/highlight";

	public const string EFFECT_DISAPPEAR = "effect/disappear";

	public const string EFFECT_TOUCH = "effect/touch";

	public const string EFFECT_LOOP = "effect/loop";

	public const string EFFECT_TRIGGER = "effect/trigger";

	public const string EFFECT_WARNING = "effect/warning";

	public const int WZD_id = 100011;

	public static string GetStringByEffectType(EffectType effectType)
	{
		return effectType switch
		{
			EffectType.hit => "effect/hit", 
			EffectType.highlight => "effect/highlight", 
			EffectType.disappear => "effect/disappear", 
			EffectType.touch => "effect/touch", 
			EffectType.loop => "effect/loop", 
			EffectType.trigger => "effect/trigger", 
			EffectType.warning => "effect/warning", 
			_ => "effect/hit", 
		};
	}

	public static bool IsQuicksand(int id)
	{
		return id == 100027 || id == 100030 || id == 100033;
	}

	public static bool IsSandpile(int id)
	{
		return id == 100028 || id == 100031;
	}

	public static bool IsWZD(int id)
	{
		return id == 100011;
	}
}
