using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public static class LevelPODExtension
{
	public static bool IsHero(this LevelEntityPOD pod)
	{
		if (pod.type == LevelEntityType.Hero)
		{
			return true;
		}
		return false;
	}
}
