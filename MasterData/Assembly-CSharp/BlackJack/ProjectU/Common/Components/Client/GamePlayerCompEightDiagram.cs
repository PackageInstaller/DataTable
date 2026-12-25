using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompEightDiagram : GamePlayerCompEightDiagramBase, IGamePlayerCompEightDiagram, IGamePlayerCompEightDiagramBase, IGamePlayerComp, IGamePlayerEightDiagramBase, IGamePlayerEightDiagram, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IEightDiagramDataContainer _0024eDb;

	private IGamePlayerCompBattle _0024EDb;

	private IGamePlayerCompBag _0024fDb;

	private IGamePlayerCompCharacter _0024FDb;

	public GamePlayerCompEightDiagram(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024eDb = _0024NrB()._0024oRd() as IEightDiagramDataContainer;
		_0024EDb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024fDb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024FDb = _0024NrB()._0024aQD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public void _0024bWd(int p1, bool p2, int p3)
	{
		_0024WsB(p1, p2);
		_0024EDb._0024MKd(p3);
	}

	public void _0024BWd(int p1, bool p2, bool p3, List<BagItem> p4, BattleRecord p5)
	{
		_0024fDb._0024Rud(p4);
		BattleResultStatInfo battleResultStatInfo = _0024EDb._0024QUd();
		battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024qkD(), out var value);
		_0024xsB(p1, p2, p3, value, p5, battleResultStatInfo._0024Sfb());
	}

	public void _0024cWd(int p1)
	{
		_0024XsB(p1);
	}

	public EightDiagramFightRecord _0024CWd(int p1)
	{
		return _0024eDb._0024hFD(p1);
	}

	public EightDiagramRewardInfo _0024dWd(int p1)
	{
		return _0024eDb._0024HFD(p1);
	}

	public IEnumerable<int> _0024DWd(int p1)
	{
		return _0024eDb._0024vYe(p1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024eWd(int p1)
	{
		int p2 = _0024EDb._0024KKd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p2);
		if (configDataEightDiagramLevelInfo == null || !configDataEightDiagramLevelInfo.Boss)
		{
			yield break;
		}
		int p3 = ((_0024EDb._0024KKd(2) == 1) ? configDataEightDiagramLevelInfo.HardSceneId : configDataEightDiagramLevelInfo.NormalSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p3);
		if (configDataBattleSceneInfo == null)
		{
			yield break;
		}
		int p4 = _0024EDb._0024jld(configDataBattleSceneInfo);
		IStaticActorPool staticActorPool = _0024FDb._0024GND(configDataBattleSceneInfo.AttackStaticActorPoolId, p4);
		if (staticActorPool == null)
		{
			yield break;
		}
		foreach (int item2 in _0024eDb._0024vYe(p2))
		{
			if (item2 == 0)
			{
				continue;
			}
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item2);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter != 0)
			{
				IStaticActor staticActor = staticActorPool._0024tQd(configDataBattleAssistInfo.EyeCharacter);
				if (staticActor != null)
				{
					PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
					item.m_charIntanceInfo = staticActor._0024OMD();
					item.m_actionValue = p1++;
					yield return item;
				}
			}
		}
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return false;
	}

	public bool _0024tTd(BattleType p1)
	{
		return true;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		int p3 = _0024EDb._0024KKd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p3);
		if (configDataEightDiagramLevelInfo == null || !configDataEightDiagramLevelInfo.Boss)
		{
			return true;
		}
		foreach (int item in _0024eDb._0024vYe(p3))
		{
			if (item != 0)
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
				if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter != 0 && configDataBattleAssistInfo.EyeCharacter == p2)
				{
					return false;
				}
			}
		}
		return true;
	}
}
