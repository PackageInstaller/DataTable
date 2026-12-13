using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompEightDiagram : GamePlayerCompEightDiagramBase, IGamePlayerCompEightDiagram, IGamePlayerCompEightDiagramBase, IGamePlayerComp, IGamePlayerEightDiagramBase, IGamePlayerEightDiagram, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IEightDiagramDataContainer _0024Gdb;

	private IGamePlayerCompBattle _0024hdb;

	private IGamePlayerCompBag _0024Hdb;

	private IGamePlayerCompCharacter _0024idb;

	public GamePlayerCompEightDiagram(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Gdb = _0024fQB()._0024mQd() as IEightDiagramDataContainer;
		_0024hdb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024Hdb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024idb = _0024fQB()._0024ypD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public void _0024zvd(int _1, bool _1, int _1)
	{
		_0024oRB(_1, _1);
		_0024hdb._0024KJd(_1);
	}

	public void _0024Zvd(int _1, bool _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024Hdb._0024Ptd(_1);
		BattleResultStatInfo battleResultStatInfo = _0024hdb._0024OTd();
		battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024ojD(), out var value);
		_0024ORB(_1, _1, _1, value, _1, battleResultStatInfo._0024MEb());
	}

	public void _0024aVd(int _1)
	{
		_0024pRB(_1);
	}

	public EightDiagramFightRecord _0024AVd(int _1)
	{
		return _0024Gdb._0024fED(_1);
	}

	public EightDiagramRewardInfo _0024bVd(int _1)
	{
		return _0024Gdb._0024FED(_1);
	}

	public IEnumerable<int> _0024BVd(int _1)
	{
		return _0024Gdb._0024gXe(_1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024cVd(int _1)
	{
		int num = _0024hdb._0024IJd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(num);
		if (configDataEightDiagramLevelInfo == null || !configDataEightDiagramLevelInfo.Boss)
		{
			yield break;
		}
		int num2 = ((_0024hdb._0024IJd(2) == 1) ? configDataEightDiagramLevelInfo.HardSceneId : configDataEightDiagramLevelInfo.NormalSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num2);
		if (configDataBattleSceneInfo == null)
		{
			yield break;
		}
		int num3 = _0024hdb._0024hkd(configDataBattleSceneInfo);
		IStaticActorPool staticActorPool = _0024idb._0024EMD(configDataBattleSceneInfo.AttackStaticActorPoolId, num3);
		if (staticActorPool == null)
		{
			yield break;
		}
		foreach (int item2 in _0024Gdb._0024gXe(num))
		{
			if (item2 == 0)
			{
				continue;
			}
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item2);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter != 0)
			{
				IStaticActor staticActor = staticActorPool._0024rPd(configDataBattleAssistInfo.EyeCharacter);
				if (staticActor != null)
				{
					PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
					item.m_charIntanceInfo = staticActor._0024MLD();
					item.m_actionValue = _1++;
					yield return item;
				}
			}
		}
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024rSd(BattleType _1)
	{
		return true;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		int num = _0024hdb._0024IJd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(num);
		if (configDataEightDiagramLevelInfo == null || !configDataEightDiagramLevelInfo.Boss)
		{
			return true;
		}
		foreach (int item in _0024Gdb._0024gXe(num))
		{
			if (item != 0)
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
				if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter != 0 && configDataBattleAssistInfo.EyeCharacter == _1)
				{
					return false;
				}
			}
		}
		return true;
	}
}
