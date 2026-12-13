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

	private ConfigDataJiuRuProBattleSceneInfo _0024Qq;

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024rq = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024Rq = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024sq = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly Dictionary<int, List<SummonInfo>> _0024Sq = new Dictionary<int, List<SummonInfo>>();

	private const int _0024tq = 40;

	private const int _0024Tq = 91;

	private int _0024uq;

	private readonly Dictionary<int, List<int>> _0024Uq = new Dictionary<int, List<int>>();

	private const int _0024vq = 200;

	private int _0024Vq = 1;

	private const int _0024wq = 300;

	private int _0024Wq = 1;

	private const int _0024xq = 500;

	private int _0024Xq = 1;

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compFight = m_owner._0024RyC();
		if (!_0024XjA())
		{
			return false;
		}
		_0024yjA();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024ZjA();
		return true;
	}

	public override void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorDie)
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			_0024dJA(battleEventOnActorDie.DeadActor);
		}
		base._0024iqC(_1);
	}

	private bool _0024XjA()
	{
		int iD = m_compBasicCtx._0024hzc().ID;
		_0024Qq = ConfigDataLoader.Instance.GetConfigDataJiuRuProBattleSceneInfo(iD);
		if (_0024Qq == null)
		{
			DebugUtility._0024Pdb("BattleCompActorContainer4JiuRuPro InitConfigData Fail, battleSceneId:{0} ", iD);
			return false;
		}
		foreach (int item in _0024Qq.RandomSummonNormalGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item);
			_0024rq.Add(configDataJiuRuProCharacterGroupInfo);
		}
		foreach (int item2 in _0024Qq.RandomSummonHeroGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item2);
			_0024Rq.Add(configDataJiuRuProCharacterGroupInfo2);
		}
		foreach (int item3 in _0024Qq.RandomSummonFacilitieGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo3 = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item3);
			_0024sq.Add(configDataJiuRuProCharacterGroupInfo3);
		}
		return true;
	}

	private void _0024yjA()
	{
		foreach (int item in _0024Qq.GroupRefreshRule)
		{
			ConfigDataJiuRuProRefreshRuleInfo configDataJiuRuProRefreshRuleInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProRefreshRuleInfo(item);
			if (configDataJiuRuProRefreshRuleInfo == null)
			{
				continue;
			}
			if (configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal) || configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare))
			{
				ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = _0024BJA();
				int rareCount = configDataJiuRuProCharacterGroupInfo.RareCount;
				int normalCount = configDataJiuRuProCharacterGroupInfo.NormalCount;
				List<List<ConfActorPose>> list = new List<List<ConfActorPose>>();
				list.Add(_0024YjA(_0024Qq.RandomAreaParam1));
				list.Add(_0024YjA(_0024Qq.RandomAreaParam2));
				list.Add(_0024YjA(_0024Qq.RandomAreaParam3));
				list.Add(_0024YjA(_0024Qq.RandomAreaParam4));
				list.Add(_0024YjA(_0024Qq.RandomAreaParam5));
				list.Add(_0024YjA(_0024Qq.RandomAreaParam6));
				for (int i = 0; i < configDataJiuRuProRefreshRuleInfo.AreaCount; i++)
				{
					int index = m_compBasicCtx._0024jzc(list.Count);
					List<ConfActorPose> list2 = list.get_Item(index);
					for (int j = 0; j < rareCount; j++)
					{
						int num = _0024bJA(configDataJiuRuProCharacterGroupInfo.RareCharacterList);
						int index2 = m_compBasicCtx._0024jzc(list2.Count);
						ConfActorPose confActorPose = list2.get_Item(index2);
						_0024zjA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare, num, confActorPose);
						list2.RemoveAt(index2);
					}
					for (int k = 0; k < normalCount; k++)
					{
						int num2 = _0024bJA(configDataJiuRuProCharacterGroupInfo.NormalCharacterList);
						int index3 = m_compBasicCtx._0024jzc(list2.Count);
						ConfActorPose confActorPose2 = list2.get_Item(index3);
						_0024zjA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal, num2, confActorPose2);
						list2.RemoveAt(index3);
					}
					list.RemoveAt(index);
				}
			}
			if (configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero))
			{
				ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo2 = _0024cJA();
				int heroCount = configDataJiuRuProCharacterGroupInfo2.HeroCount;
				List<ConfActorPose> list3 = _0024YjA(_0024Qq.RandomAreaForHero);
				List<int> list4 = new List<int>();
				for (int l = 0; l < heroCount; l++)
				{
					int num3 = _0024bJA(configDataJiuRuProCharacterGroupInfo2.HeroCharacterList, list4);
					list4.Add(num3);
					int index4 = m_compBasicCtx._0024jzc(list3.Count);
					ConfActorPose confActorPose3 = list3.get_Item(index4);
					_0024zjA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero, num3, confActorPose3);
					list3.RemoveAt(index4);
				}
			}
			if (!configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie))
			{
				continue;
			}
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo3 = _0024CJA();
			int facilitieCount = configDataJiuRuProCharacterGroupInfo3.FacilitieCount;
			List<ConfActorPose> list5 = _0024YjA(_0024Qq.RandomAreaForFacilitie);
			for (int m = 0; m < facilitieCount; m++)
			{
				int num4 = _0024bJA(configDataJiuRuProCharacterGroupInfo3.FacilitieList);
				int index5 = m_compBasicCtx._0024jzc(list5.Count);
				ConfActorPose confActorPose4 = list5.get_Item(index5);
				_0024zjA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie, num4, confActorPose4);
				list5.RemoveAt(index5);
				if (list5.Count == 0)
				{
					break;
				}
			}
		}
	}

	private List<ConfActorPose> _0024YjA(List<ConfActorPose> _1)
	{
		List<ConfActorPose> list = new List<ConfActorPose>();
		foreach (ConfActorPose item in _1)
		{
			list.Add(item);
		}
		return list;
	}

	private void _0024zjA(int _1, JiuRuProCharacterGroupType _1, int _1, ConfActorPose _1)
	{
		if (!_0024Sq.TryGetValue(_1, out var value))
		{
			value = new List<SummonInfo>();
			_0024Sq.Add(_1, value);
		}
		SummonInfo item = new SummonInfo
		{
			m_characterType = _1,
			m_id = _1,
			m_pos = _1.Copy()
		};
		value.Add(item);
	}

	private void _0024ZjA()
	{
		_0024uq++;
		if (!_0024Sq.TryGetValue(_0024uq, out var value))
		{
			return;
		}
		bool flag = value.FirstOrDefault((SummonInfo summonInfo) => summonInfo.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero) != null;
		m_compProcessQueue._0024hAb(_0024uq, flag);
		if (_0024uq > 1)
		{
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024nab(null, ProcessType.ProcessType_SummonGroupStart);
		}
		foreach (SummonInfo item in value)
		{
			if (item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal || item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare || item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero)
			{
				_0024aJA(_0024uq, item.m_id, item.m_pos, item.m_characterType);
			}
			else if (item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie)
			{
				_0024AJA(_0024uq, item.m_id, item.m_pos);
			}
		}
		if (_0024uq > 1)
		{
			m_compProcessQueue._0024nab(null, ProcessType.ProcessType_SummonGroupEnd);
			m_compProcessQueue._0024bab();
			m_compFight._0024VUC();
		}
		m_compProcessQueue._0024AZc();
	}

	private void _0024aJA(int _1, int _1, ConfActorPose _1, JiuRuProCharacterGroupType _1)
	{
		BattleGrid[,] array = m_compMap._0024GZc();
		Grid2D grid2D = new Grid2D(_1.X, _1.Y);
		ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		int summonX = -1;
		int summonY = -1;
		GridUtility._0024Df(array, grid2D, 1, (BattleGrid battleGrid) =>
		{
			if (battleGrid != null && battleGrid._0024jH() == null && battleGrid._0024FH(charInfo.MoveType))
			{
				summonX = battleGrid._0024YZc();
				summonY = battleGrid._0024zZc();
				return true;
			}
			return false;
		});
		if (summonX < 0 || summonY < 0)
		{
			DebugUtility._0024Pdb("BattleCompActorContainer4JiuRuPro.SummonCharacter can not find pos charId:{0}, pos:{1},{2}", _1, _1.X, _1.Y);
			return;
		}
		int defaultNpcLevel = m_compBasicCtx._0024hzc().DefaultNpcLevel;
		int num = 40 + _1;
		if (_1 > 1)
		{
			m_compProcessQueue._0024nab(null, ProcessType.ProcessType_SummonOnceStart);
		}
		int num2;
		if (_1 == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero)
		{
			num2 = 500 + _0024Xq;
			_0024Xq++;
		}
		else
		{
			num2 = 300 + _0024Wq;
			_0024Wq++;
		}
		if (m_compFight._0024avC(_1, defaultNpcLevel, 10000, 4, num, summonX, summonY, null, out var _2, out var _3, null, _1: false, num2))
		{
			if (_1 > 1)
			{
				Grid2D value = new Grid2D(_1.DirX, _1.DirY);
				m_compProcessQueue._0024Kab(null, _2, 0, 0, value);
				_2._0024IaC();
				BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(_2 as BattleActorChar);
				m_compFight._0024tvC(battleEventOnActorMove);
			}
			if (!_0024Uq.TryGetValue(_1, out var value2))
			{
				value2 = new List<int>();
				_0024Uq.Add(_1, value2);
			}
			value2.Add(_2._0024EbC());
		}
		else
		{
			DebugUtility._0024Pdb("BattleCompActorContainer4JiuRuPro.SummonCharacter fail charId:{0}, errCode:{1}", _1, _3);
		}
		if (_1 > 1)
		{
			m_compProcessQueue._0024nab(null, ProcessType.ProcessType_SummonOnceEnd);
		}
	}

	private void _0024AJA(int _1, int _1, ConfActorPose _1)
	{
		int num = 200 + _0024Vq;
		_0024Vq++;
		BattleActorFacilitie battleActorFacilitie = _0024zPC(BattleActorSourceType.Summon, 91, _1, 10000, new Grid2D(_1.X, _1.Y), BattleDir.BattleDir_Up, num);
		if (battleActorFacilitie != null && _1 > 1)
		{
			battleActorFacilitie._0024IaC();
		}
	}

	private int _0024bJA(List<int> _1, List<int> _1 = null)
	{
		if (_1 == null || _1.Count == 0)
		{
			int index = m_compBasicCtx._0024jzc(_1.Count);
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
		int index2 = m_compBasicCtx._0024jzc(list.Count);
		return list.get_Item(index2);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024BJA()
	{
		int index = m_compBasicCtx._0024jzc(_0024rq.Count);
		return _0024rq.get_Item(index);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024cJA()
	{
		int index = m_compBasicCtx._0024jzc(_0024Rq.Count);
		return _0024Rq.get_Item(index);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024CJA()
	{
		int index = m_compBasicCtx._0024jzc(_0024sq.Count);
		return _0024sq.get_Item(index);
	}

	private void _0024dJA(BattleActorBase _1)
	{
		if (_1 != null)
		{
			List<int> value = null;
			if (_0024Uq.TryGetValue(_0024uq, out value))
			{
				value.Remove(_1._0024EbC());
			}
			if (value == null || value.Count == 0)
			{
				_0024ZjA();
			}
		}
	}
}
