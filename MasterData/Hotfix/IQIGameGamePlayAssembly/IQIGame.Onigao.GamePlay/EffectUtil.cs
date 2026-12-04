using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public static class EffectUtil
{
	public static int GetEffectDuration(Entity entity)
	{
		if (!(entity is EffectEntity effectEntity))
		{
			return -1;
		}
		return effectEntity.duration.SecToMillisec();
	}

	public static float GetEffectDurationSecond(Entity entity)
	{
		if (!(entity is EffectEntity effectEntity))
		{
			return -1f;
		}
		return effectEntity.duration;
	}
}
