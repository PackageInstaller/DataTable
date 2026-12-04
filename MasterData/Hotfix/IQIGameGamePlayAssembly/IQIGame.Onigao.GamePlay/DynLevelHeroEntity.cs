using System.Collections.Generic;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class DynLevelHeroEntity : BaseDynLevelEntity
{
	public override int mcid => 0;

	public override int mapSymbolCid => TableCenter.mapUiEntity.PlayerCid;

	public override IReadOnlyList<int> offeredQuests => null;

	public long playerId { get; private set; }

	public GameScenePhasing gameScenePhasing { get; set; }

	public override bool isIgnoreGroundAdjust => false;

	public bool isInMainPhasing => gameScenePhasing == GameScenePhasing.Main;

	public static DynLevelHeroEntity CreateByPOD(LevelEntityPOD pod)
	{
		DynLevelHeroEntity dynLevelHeroEntity = new DynLevelHeroEntity();
		dynLevelHeroEntity.id = pod.id;
		dynLevelHeroEntity.UpdateByPOD(pod);
		return dynLevelHeroEntity;
	}

	public void UpdateByPOD(LevelEntityPOD pod)
	{
		if (pod.hero != null)
		{
			playerId = pod.hero.playerId;
		}
		UpdatePos(pod.x, pod.y, pod.z);
		dirEuler = pod.dirEuler;
	}

	public void ClientSetDir(int dirEuler)
	{
		base.dirEuler = dirEuler;
	}
}
