using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class QuestEntityForMap : IReusableClass
{
	public int mainQuestCid;

	public CfgQuest cfgQuest;

	public TViewEntity entity;

	public int questTargetAreaSize;

	public uint MaxStore => 20u;

	public void OnReset()
	{
		mainQuestCid = 0;
		cfgQuest = null;
		entity = null;
		questTargetAreaSize = 0;
	}
}
