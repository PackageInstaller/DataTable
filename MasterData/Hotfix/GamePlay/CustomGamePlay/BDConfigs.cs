using System;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class BDConfigs
{
	private Random _random;

	public int BDModeID;

	public int TotalBDSlotNum;

	public int TotalBDTriggerNum;

	public int GlobalSpecialBDModeID;

	public int GlobalSpecialBDSeq;

	public int ForceBDId;

	public BDConfigs(World world, uint idMS)
	{
		int num = 0;
		SceneGameModeConfig sceneGameModeConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameModesConfig.Get((int)idMS);
		if (sceneGameModeConfig != null)
		{
			num = sceneGameModeConfig.BDModeID;
		}
		if (num == 0)
		{
			num = LevelUtils.CalcModeId(idMS);
		}
		_random = new Random(DateTime.Now.Second);
		BDModeID = num;
		GlobalSpecialBDModeID = 20001;
		GlobalSpecialBDSeq = 0;
	}

	public void Clear()
	{
	}

	public Random GetRandom()
	{
		return _random;
	}
}
