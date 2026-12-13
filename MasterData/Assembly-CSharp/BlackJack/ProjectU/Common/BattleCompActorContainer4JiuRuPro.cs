using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompActorContainer4JiuRuPro(IBattleCompOwner _1) : BattleCompActorContainer(_1)
{
	private class SummonInfo
	{
		public JiuRuProCharacterGroupType m_characterType;

		public int m_id;

		public ConfActorPose m_pos;
	}

	protected IBattleCompFightBase m_compFight;

	private ConfigDataJiuRuProBattleSceneInfo _0024Uq;

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024vq = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024Vq = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024wq = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly Dictionary<int, List<SummonInfo>> _0024Wq = new Dictionary<int, List<SummonInfo>>();

	private const int _0024xq = 40;

	private const int _0024Xq = 91;

	private int _0024yq;

	private readonly Dictionary<int, List<int>> _0024Yq = new Dictionary<int, List<int>>();

	private const int _0024zq = 200;

	private int _0024Zq = 1;

	private const int _0024aQ = 300;

	private int _0024AQ = 1;

	private const int _0024bQ = 500;

	private int _0024BQ = 1;

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compFight = m_owner._0024TCd();
		if (!_0024cJA())
		{
			return false;
		}
		_0024CJA();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024eJA();
		return true;
	}

	public override void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorDie)
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			_0024HJA(battleEventOnActorDie.DeadActor);
		}
		base._0024KUC(_1);
	}

	private bool _0024cJA()
	{
		int iD = m_compBasicCtx._0024dDC().ID;
		_0024Uq = ConfigDataLoader.Instance.GetConfigDataJiuRuProBattleSceneInfo(iD);
		if (_0024Uq == null)
		{
			DebugUtility._0024rdb("BattleCompActorContainer4JiuRuPro InitConfigData Fail, battleSceneId:{0} ", iD);
			return false;
		}
		foreach (int item in _0024Uq.RandomSummonNormalGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item);
			_0024vq.Add(configDataJiuRuProCharacterGroupInfo);
		}
		foreach (int item2 in _0024Uq.RandomSummonHeroGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item2);
			_0024Vq.Add(configDataJiuRuProCharacterGroupInfo2);
		}
		foreach (int item3 in _0024Uq.RandomSummonFacilitieGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo3 = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item3);
			_0024wq.Add(configDataJiuRuProCharacterGroupInfo3);
		}
		return true;
	}

	private void _0024CJA()
	{
		foreach (int item in _0024Uq.GroupRefreshRule)
		{
			ConfigDataJiuRuProRefreshRuleInfo configDataJiuRuProRefreshRuleInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProRefreshRuleInfo(item);
			if (configDataJiuRuProRefreshRuleInfo == null)
			{
				continue;
			}
			if (configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal) || configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare))
			{
				ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = _0024gJA();
				int rareCount = configDataJiuRuProCharacterGroupInfo.RareCount;
				int normalCount = configDataJiuRuProCharacterGroupInfo.NormalCount;
				List<List<ConfActorPose>> list = new List<List<ConfActorPose>>();
				list.Add(_0024dJA(_0024Uq.RandomAreaParam1));
				list.Add(_0024dJA(_0024Uq.RandomAreaParam2));
				list.Add(_0024dJA(_0024Uq.RandomAreaParam3));
				list.Add(_0024dJA(_0024Uq.RandomAreaParam4));
				list.Add(_0024dJA(_0024Uq.RandomAreaParam5));
				list.Add(_0024dJA(_0024Uq.RandomAreaParam6));
				for (int i = 0; i < configDataJiuRuProRefreshRuleInfo.AreaCount; i++)
				{
					int index = m_compBasicCtx._0024fDC(list.Count);
					List<ConfActorPose> list2 = list.get_Item(index);
					for (int j = 0; j < rareCount; j++)
					{
						int num = _0024FJA(configDataJiuRuProCharacterGroupInfo.RareCharacterList);
						int index2 = m_compBasicCtx._0024fDC(list2.Count);
						ConfActorPose confActorPose = list2.get_Item(index2);
						_0024DJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare, num, confActorPose);
						list2.RemoveAt(index2);
					}
					for (int k = 0; k < normalCount; k++)
					{
						int num2 = _0024FJA(configDataJiuRuProCharacterGroupInfo.NormalCharacterList);
						int index3 = m_compBasicCtx._0024fDC(list2.Count);
						ConfActorPose confActorPose2 = list2.get_Item(index3);
						_0024DJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal, num2, confActorPose2);
						list2.RemoveAt(index3);
					}
					list.RemoveAt(index);
				}
			}
			if (configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero))
			{
				ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo2 = _0024GJA();
				int heroCount = configDataJiuRuProCharacterGroupInfo2.HeroCount;
				List<ConfActorPose> list3 = _0024dJA(_0024Uq.RandomAreaForHero);
				List<int> list4 = new List<int>();
				for (int l = 0; l < heroCount; l++)
				{
					int num3 = _0024FJA(configDataJiuRuProCharacterGroupInfo2.HeroCharacterList, list4);
					list4.Add(num3);
					int index4 = m_compBasicCtx._0024fDC(list3.Count);
					ConfActorPose confActorPose3 = list3.get_Item(index4);
					_0024DJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero, num3, confActorPose3);
					list3.RemoveAt(index4);
				}
			}
			if (!configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie))
			{
				continue;
			}
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo3 = _0024hJA();
			int facilitieCount = configDataJiuRuProCharacterGroupInfo3.FacilitieCount;
			List<ConfActorPose> list5 = _0024dJA(_0024Uq.RandomAreaForFacilitie);
			for (int m = 0; m < facilitieCount; m++)
			{
				int num4 = _0024FJA(configDataJiuRuProCharacterGroupInfo3.FacilitieList);
				int index5 = m_compBasicCtx._0024fDC(list5.Count);
				ConfActorPose confActorPose4 = list5.get_Item(index5);
				_0024DJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie, num4, confActorPose4);
				list5.RemoveAt(index5);
				if (list5.Count == 0)
				{
					break;
				}
			}
		}
	}

	private List<ConfActorPose> _0024dJA(List<ConfActorPose> _1)
	{
		List<ConfActorPose> list = new List<ConfActorPose>();
		foreach (ConfActorPose item in _1)
		{
			list.Add(item);
		}
		return list;
	}

	private void _0024DJA(int _1, JiuRuProCharacterGroupType _1, int _1, ConfActorPose _1)
	{
		if (!_0024Wq.TryGetValue(_1, out var value))
		{
			value = new List<SummonInfo>();
			_0024Wq.Add(_1, value);
		}
		SummonInfo item = new SummonInfo
		{
			m_characterType = _1,
			m_id = _1,
			m_pos = _1.Copy()
		};
		value.Add(item);
	}

	private void _0024eJA()
	{
		_0024yq++;
		if (!_0024Wq.TryGetValue(_0024yq, out var value))
		{
			return;
		}
		bool flag = value.FirstOrDefault((SummonInfo summonInfo) => summonInfo.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero) != null;
		m_compProcessQueue._0024IAb(_0024yq, flag);
		if (_0024yq > 1)
		{
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024Oab(null, ProcessType.ProcessType_SummonGroupStart);
		}
		foreach (SummonInfo item in value)
		{
			if (item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal || item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare || item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero)
			{
				_0024EJA(_0024yq, item.m_id, item.m_pos, item.m_characterType);
			}
			else if (item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie)
			{
				_0024fJA(_0024yq, item.m_id, item.m_pos);
			}
		}
		if (_0024yq > 1)
		{
			m_compProcessQueue._0024Oab(null, ProcessType.ProcessType_SummonGroupEnd);
			m_compProcessQueue._0024Cab();
			m_compFight._0024XzC();
		}
		m_compProcessQueue._0024WDC();
	}

	private void _0024EJA(int _1, int _1, ConfActorPose _1, JiuRuProCharacterGroupType _1)
	{
		BattleGrid[,] array = m_compMap._0024ceC();
		Grid2D grid2D = new Grid2D(_1.X, _1.Y);
		ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		int summonX = -1;
		int summonY = -1;
		GridUtility._0024ef(array, grid2D, 1, (BattleGrid battleGrid) =>
		{
			if (battleGrid != null && battleGrid._0024JH() == null && battleGrid._0024gH(charInfo.MoveType))
			{
				summonX = battleGrid._0024ueC();
				summonY = battleGrid._0024UeC();
				return true;
			}
			return false;
		});
		if (summonX < 0 || summonY < 0)
		{
			DebugUtility._0024rdb("BattleCompActorContainer4JiuRuPro.SummonCharacter can not find pos charId:{0}, pos:{1},{2}", _1, _1.X, _1.Y);
			return;
		}
		int defaultNpcLevel = m_compBasicCtx._0024dDC().DefaultNpcLevel;
		int num = 40 + _1;
		if (_1 > 1)
		{
			m_compProcessQueue._0024Oab(null, ProcessType.ProcessType_SummonOnceStart);
		}
		int num2;
		if (_1 == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero)
		{
			num2 = 500 + _0024BQ;
			_0024BQ++;
		}
		else
		{
			num2 = 300 + _0024AQ;
			_0024AQ++;
		}
		if (m_compFight._0024cZC(_1, defaultNpcLevel, 10000, 4, num, summonX, summonY, null, out var _2, out var _3, null, _1: false, num2))
		{
			if (_1 > 1)
			{
				Grid2D value = new Grid2D(_1.DirX, _1.DirY);
				m_compProcessQueue._0024mab(null, _2, 0, 0, value);
				_2._0024eEC();
				BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(_2 as BattleActorChar);
				m_compFight._0024vZC(battleEventOnActorMove);
			}
			if (!_0024Yq.TryGetValue(_1, out var value2))
			{
				value2 = new List<int>();
				_0024Yq.Add(_1, value2);
			}
			value2.Add(_2._0024AFC());
		}
		else
		{
			DebugUtility._0024rdb("BattleCompActorContainer4JiuRuPro.SummonCharacter fail charId:{0}, errCode:{1}", _1, _3);
		}
		if (_1 > 1)
		{
			m_compProcessQueue._0024Oab(null, ProcessType.ProcessType_SummonOnceEnd);
		}
	}

	private void _0024fJA(int _1, int _1, ConfActorPose _1)
	{
		int num = 200 + _0024Zq;
		_0024Zq++;
		BattleActorFacilitie battleActorFacilitie = _0024BUC(BattleActorSourceType.Summon, 91, _1, 10000, new Grid2D(_1.X, _1.Y), BattleDir.BattleDir_Up, num);
		if (battleActorFacilitie != null && _1 > 1)
		{
			battleActorFacilitie._0024eEC();
		}
	}

	private int _0024FJA(List<int> _1, List<int> _1 = null)
	{
		if (_1 == null || _1.Count == 0)
		{
			int index = m_compBasicCtx._0024fDC(_1.Count);
			return _1.get_Item(index);
		}
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			if (!_1.Contains(item))
			{
				list.Add(item);
			}
		}
		int index2 = m_compBasicCtx._0024fDC(list.Count);
		return list.get_Item(index2);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024gJA()
	{
		int index = m_compBasicCtx._0024fDC(_0024vq.Count);
		return _0024vq.get_Item(index);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024GJA()
	{
		int index = m_compBasicCtx._0024fDC(_0024Vq.Count);
		return _0024Vq.get_Item(index);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024hJA()
	{
		int index = m_compBasicCtx._0024fDC(_0024wq.Count);
		return _0024wq.get_Item(index);
	}

	private void _0024HJA(BattleActorBase _1)
	{
		if (_1 != null)
		{
			List<int> value = null;
			if (_0024Yq.TryGetValue(_0024yq, out value))
			{
				value.Remove(_1._0024AFC());
			}
			if (value == null || value.Count == 0)
			{
				_0024eJA();
			}
		}
	}
}
