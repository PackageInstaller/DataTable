using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class LevelBuffData : IReusableClass
{
	public int cid => cfgBuff.Id;

	public int stack { get; protected set; }

	public int endTime { get; protected set; }

	public CfgLevelBuff cfgBuff { get; protected set; }

	public bool IsVisibleInUI
	{
		get
		{
			if (!cfgBuff.Invisible)
			{
				return !string.IsNullOrEmpty(cfgBuff.Icon);
			}
			return false;
		}
	}

	public uint MaxStore => 20u;

	public static LevelBuffData CreateLevelBuff(LevelBuffPOD buffPod)
	{
		LevelBuffData levelBuffData = ClassPool.Get<LevelBuffData>();
		levelBuffData.cfgBuff = TableCenter.levelBuff.Get(buffPod.cid);
		levelBuffData.stack = buffPod.stack;
		levelBuffData.endTime = Singleton<GameServerModule>.Instance.ServerTimestampSec + (int)buffPod.leftSec;
		return levelBuffData;
	}

	public void RefreshByPod(LevelBuffPOD buffPod)
	{
		stack = buffPod.stack;
		endTime = Singleton<GameServerModule>.Instance.ServerTimestampSec + (int)buffPod.leftSec;
	}

	public void OnReset()
	{
		stack = 0;
		endTime = 0;
		cfgBuff = null;
	}
}
