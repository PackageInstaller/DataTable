using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompEightDiagram : GamePlayerCompEightDiagramBase, IGamePlayerCompEightDiagram, IGamePlayerCompEightDiagramBase, IGamePlayerComp, IGamePlayerEightDiagramBase, IGamePlayerEightDiagram, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IEightDiagramDataContainer _0024lbb;

	private IGamePlayerCompBattle _0024Lbb;

	private IGamePlayerCompBag _0024mbb;

	private IGamePlayerCompCharacter _0024Mbb;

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
		_0024lbb = _0024kPB()._0024jmd() as IEightDiagramDataContainer;
		_0024Lbb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024mbb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024Mbb = _0024kPB()._0024ikD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public void _0024vQd(int _1, bool _1, int _1)
	{
		_0024tQB(_1, _1);
		_0024Lbb._0024Ifd(_1);
	}

	public void _0024VQd(int _1, bool _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024mbb._0024LOd(_1);
		BattleResultStatInfo battleResultStatInfo = _0024Lbb._0024Kpd();
		battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(m_compBasicBase._0024PeD(), out var value);
		_0024TQB(_1, _1, _1, value, _1, battleResultStatInfo._0024lEb());
	}

	public void _0024wQd(int _1)
	{
		_0024uQB(_1);
	}

	public EightDiagramFightRecord _0024WQd(int _1)
	{
		return _0024lbb._0024HZd(_1);
	}

	public EightDiagramRewardInfo _0024xQd(int _1)
	{
		return _0024lbb._0024iZd(_1);
	}

	public IEnumerable<int> _0024XQd(int _1)
	{
		return _0024lbb._0024mre(_1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024yQd(int _1)
	{
		int num = _0024Lbb._0024Gfd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(num);
		if (configDataEightDiagramLevelInfo == null || !configDataEightDiagramLevelInfo.Boss)
		{
			yield break;
		}
		int num2 = ((_0024Lbb._0024Gfd(2) == 1) ? configDataEightDiagramLevelInfo.HardSceneId : configDataEightDiagramLevelInfo.NormalSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num2);
		if (configDataBattleSceneInfo == null)
		{
			yield break;
		}
		int num3 = _0024Lbb._0024EFd(configDataBattleSceneInfo);
		IStaticActorPool staticActorPool = _0024Mbb._0024OhD(configDataBattleSceneInfo.AttackStaticActorPoolId, num3);
		if (staticActorPool == null)
		{
			yield break;
		}
		foreach (int item2 in _0024lbb._0024mre(num))
		{
			if (item2 == 0)
			{
				continue;
			}
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item2);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter != 0)
			{
				IStaticActor staticActor = staticActorPool._0024old(configDataBattleAssistInfo.EyeCharacter);
				if (staticActor != null)
				{
					PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
					item.m_charIntanceInfo = staticActor._0024oGD();
					item.m_actionValue = _1++;
					yield return item;
				}
			}
		}
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024nod(BattleType _1)
	{
		return true;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		int num = _0024Lbb._0024Gfd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(num);
		if (configDataEightDiagramLevelInfo == null || !configDataEightDiagramLevelInfo.Boss)
		{
			return true;
		}
		foreach (int item in _0024lbb._0024mre(num))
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
