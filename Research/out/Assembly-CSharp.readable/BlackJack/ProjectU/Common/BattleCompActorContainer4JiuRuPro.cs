using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompActorContainer4JiuRuPro(IBattleCompOwner p1) : BattleCompActorContainer(p1)
{
	private class SummonInfo
	{
		public JiuRuProCharacterGroupType m_characterType;

		public int m_id;

		public ConfActorPose m_pos;
	}

	protected IBattleCompFightBase m_compFight;

	private ConfigDataJiuRuProBattleSceneInfo _0024EQ;

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024fQ = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024FQ = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly List<ConfigDataJiuRuProCharacterGroupInfo> _0024gQ = new List<ConfigDataJiuRuProCharacterGroupInfo>();

	private readonly Dictionary<int, List<SummonInfo>> _0024GQ = new Dictionary<int, List<SummonInfo>>();

	private const int _0024hQ = 40;

	private const int _0024HQ = 91;

	private int _0024iQ;

	private readonly Dictionary<int, List<int>> _0024IQ = new Dictionary<int, List<int>>();

	private const int _0024jQ = 200;

	private int _0024JQ = 1;

	private const int _0024kQ = 300;

	private int _0024KQ = 1;

	private const int _0024lQ = 500;

	private int _0024LQ = 1;

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compFight = m_owner._0024VDd();
		if (!_0024sJA())
		{
			return false;
		}
		_0024SJA();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024uJA();
		return true;
	}

	public override void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorDie)
		{
			BattleEventOnActorDie battleEventOnActorDie = p1 as BattleEventOnActorDie;
			_0024XJA(battleEventOnActorDie.DeadActor);
		}
		base._0024lVC(p1);
	}

	private bool _0024sJA()
	{
		int iD = m_compBasicCtx._0024yeC().ID;
		_0024EQ = ConfigDataLoader.Instance.GetConfigDataJiuRuProBattleSceneInfo(iD);
		if (_0024EQ == null)
		{
			DebugUtility._0024WDb("BattleCompActorContainer4JiuRuPro InitConfigData Fail, battleSceneId:{0} ", iD);
			return false;
		}
		foreach (int item in _0024EQ.RandomSummonNormalGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item);
			_0024fQ.Add(configDataJiuRuProCharacterGroupInfo);
		}
		foreach (int item2 in _0024EQ.RandomSummonHeroGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item2);
			_0024FQ.Add(configDataJiuRuProCharacterGroupInfo2);
		}
		foreach (int item3 in _0024EQ.RandomSummonFacilitieGroup)
		{
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo3 = ConfigDataLoader.Instance.GetConfigDataJiuRuProCharacterGroupInfo(item3);
			_0024gQ.Add(configDataJiuRuProCharacterGroupInfo3);
		}
		return true;
	}

	private void _0024SJA()
	{
		foreach (int item in _0024EQ.GroupRefreshRule)
		{
			ConfigDataJiuRuProRefreshRuleInfo configDataJiuRuProRefreshRuleInfo = ConfigDataLoader.Instance.GetConfigDataJiuRuProRefreshRuleInfo(item);
			if (configDataJiuRuProRefreshRuleInfo == null)
			{
				continue;
			}
			if (configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal) || configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare))
			{
				ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo = _0024wJA();
				int rareCount = configDataJiuRuProCharacterGroupInfo.RareCount;
				int normalCount = configDataJiuRuProCharacterGroupInfo.NormalCount;
				List<List<ConfActorPose>> list = new List<List<ConfActorPose>>();
				list.Add(_0024tJA(_0024EQ.RandomAreaParam1));
				list.Add(_0024tJA(_0024EQ.RandomAreaParam2));
				list.Add(_0024tJA(_0024EQ.RandomAreaParam3));
				list.Add(_0024tJA(_0024EQ.RandomAreaParam4));
				list.Add(_0024tJA(_0024EQ.RandomAreaParam5));
				list.Add(_0024tJA(_0024EQ.RandomAreaParam6));
				for (int i = 0; i < configDataJiuRuProRefreshRuleInfo.AreaCount; i++)
				{
					int index = m_compBasicCtx._0024aEC(list.Count);
					List<ConfActorPose> list2 = list.get_Item(index);
					for (int j = 0; j < rareCount; j++)
					{
						int p = _0024VJA(configDataJiuRuProCharacterGroupInfo.RareCharacterList);
						int index2 = m_compBasicCtx._0024aEC(list2.Count);
						ConfActorPose p2 = list2.get_Item(index2);
						_0024TJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare, p, p2);
						list2.RemoveAt(index2);
					}
					for (int k = 0; k < normalCount; k++)
					{
						int p3 = _0024VJA(configDataJiuRuProCharacterGroupInfo.NormalCharacterList);
						int index3 = m_compBasicCtx._0024aEC(list2.Count);
						ConfActorPose p4 = list2.get_Item(index3);
						_0024TJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal, p3, p4);
						list2.RemoveAt(index3);
					}
					list.RemoveAt(index);
				}
			}
			if (configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero))
			{
				ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo2 = _0024WJA();
				int heroCount = configDataJiuRuProCharacterGroupInfo2.HeroCount;
				List<ConfActorPose> list3 = _0024tJA(_0024EQ.RandomAreaForHero);
				List<int> list4 = new List<int>();
				for (int l = 0; l < heroCount; l++)
				{
					int num = _0024VJA(configDataJiuRuProCharacterGroupInfo2.HeroCharacterList, list4);
					list4.Add(num);
					int index4 = m_compBasicCtx._0024aEC(list3.Count);
					ConfActorPose p5 = list3.get_Item(index4);
					_0024TJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero, num, p5);
					list3.RemoveAt(index4);
				}
			}
			if (!configDataJiuRuProRefreshRuleInfo.NewCharacterRefreshInfos.Contains(JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie))
			{
				continue;
			}
			ConfigDataJiuRuProCharacterGroupInfo configDataJiuRuProCharacterGroupInfo3 = _0024xJA();
			int facilitieCount = configDataJiuRuProCharacterGroupInfo3.FacilitieCount;
			List<ConfActorPose> list5 = _0024tJA(_0024EQ.RandomAreaForFacilitie);
			for (int m = 0; m < facilitieCount; m++)
			{
				int p6 = _0024VJA(configDataJiuRuProCharacterGroupInfo3.FacilitieList);
				int index5 = m_compBasicCtx._0024aEC(list5.Count);
				ConfActorPose p7 = list5.get_Item(index5);
				_0024TJA(configDataJiuRuProRefreshRuleInfo.Wave, JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie, p6, p7);
				list5.RemoveAt(index5);
				if (list5.Count == 0)
				{
					break;
				}
			}
		}
	}

	private List<ConfActorPose> _0024tJA(List<ConfActorPose> p1)
	{
		List<ConfActorPose> list = new List<ConfActorPose>();
		foreach (ConfActorPose item in p1)
		{
			list.Add(item);
		}
		return list;
	}

	private void _0024TJA(int p1, JiuRuProCharacterGroupType p2, int p3, ConfActorPose p4)
	{
		if (!_0024GQ.TryGetValue(p1, out var value))
		{
			value = new List<SummonInfo>();
			_0024GQ.Add(p1, value);
		}
		SummonInfo item = new SummonInfo
		{
			m_characterType = p2,
			m_id = p3,
			m_pos = p4.Copy()
		};
		value.Add(item);
	}

	private void _0024uJA()
	{
		_0024iQ++;
		if (!_0024GQ.TryGetValue(_0024iQ, out var value))
		{
			return;
		}
		bool p = value.FirstOrDefault((SummonInfo summonInfo) => summonInfo.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero) != null;
		m_compProcessQueue._0024Nbb(_0024iQ, p);
		if (_0024iQ > 1)
		{
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024tAb(null, ProcessType.ProcessType_SummonGroupStart);
		}
		foreach (SummonInfo item in value)
		{
			if (item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal || item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Rare || item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero)
			{
				_0024UJA(_0024iQ, item.m_id, item.m_pos, item.m_characterType);
			}
			else if (item.m_characterType == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Facilitie)
			{
				_0024vJA(_0024iQ, item.m_id, item.m_pos);
			}
		}
		if (_0024iQ > 1)
		{
			m_compProcessQueue._0024tAb(null, ProcessType.ProcessType_SummonGroupEnd);
			m_compProcessQueue._0024hAb();
			m_compFight._0024Yad();
		}
		m_compProcessQueue._0024REC();
	}

	private void _0024UJA(int p1, int p2, ConfActorPose p3, JiuRuProCharacterGroupType p4)
	{
		BattleGrid[,] p5 = m_compMap._0024XEC();
		Grid2D p6 = new Grid2D(p3.X, p3.Y);
		ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		int summonX = -1;
		int summonY = -1;
		GridUtility._0024ef(p5, p6, 1, (BattleGrid battleGrid) =>
		{
			if (battleGrid != null && battleGrid._0024JH() == null && battleGrid._0024gH(charInfo.MoveType))
			{
				summonX = battleGrid._0024PfC();
				summonY = battleGrid._0024qfC();
				return true;
			}
			return false;
		});
		if (summonX < 0 || summonY < 0)
		{
			DebugUtility._0024WDb("BattleCompActorContainer4JiuRuPro.SummonCharacter can not find pos charId:{0}, pos:{1},{2}", p2, p3.X, p3.Y);
			return;
		}
		int defaultNpcLevel = m_compBasicCtx._0024yeC().DefaultNpcLevel;
		int p7 = 40 + p1;
		if (p1 > 1)
		{
			m_compProcessQueue._0024tAb(null, ProcessType.ProcessType_SummonOnceStart);
		}
		int p8;
		if (p4 == JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Hero)
		{
			p8 = 500 + _0024LQ;
			_0024LQ++;
		}
		else
		{
			p8 = 300 + _0024KQ;
			_0024KQ++;
		}
		if (m_compFight._0024dAd(p2, defaultNpcLevel, 10000, 4, p7, summonX, summonY, null, out var p9, out var p10, null, p12: false, p8))
		{
			if (p1 > 1)
			{
				ProcessPushHelper._0024QAb(p6: new Grid2D(p3.DirX, p3.DirY), p1: m_compProcessQueue, p2: null, p3: p9);
				p9._0024ZfC();
				BattleEventOnActorMove p11 = new BattleEventOnActorMove(p9 as BattleActorChar);
				m_compFight._0024wAd(p11);
			}
			if (!_0024IQ.TryGetValue(p1, out var value))
			{
				value = new List<int>();
				_0024IQ.Add(p1, value);
			}
			value.Add(p9._0024wgC());
		}
		else
		{
			DebugUtility._0024WDb("BattleCompActorContainer4JiuRuPro.SummonCharacter fail charId:{0}, errCode:{1}", p2, p10);
		}
		if (p1 > 1)
		{
			m_compProcessQueue._0024tAb(null, ProcessType.ProcessType_SummonOnceEnd);
		}
	}

	private void _0024vJA(int p1, int p2, ConfActorPose p3)
	{
		int p4 = 200 + _0024JQ;
		_0024JQ++;
		BattleActorFacilitie battleActorFacilitie = _0024cVC(BattleActorSourceType.Summon, 91, p2, 10000, new Grid2D(p3.X, p3.Y), BattleDir.BattleDir_Up, p4);
		if (battleActorFacilitie != null && p1 > 1)
		{
			battleActorFacilitie._0024ZfC();
		}
	}

	private int _0024VJA(List<int> p1, List<int> p2 = null)
	{
		if (p2 == null || p2.Count == 0)
		{
			int index = m_compBasicCtx._0024aEC(p1.Count);
			return p1.get_Item(index);
		}
		List<int> list = new List<int>();
		foreach (int item in p1)
		{
			if (!p2.Contains(item))
			{
				list.Add(item);
			}
		}
		int index2 = m_compBasicCtx._0024aEC(list.Count);
		return list.get_Item(index2);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024wJA()
	{
		int index = m_compBasicCtx._0024aEC(_0024fQ.Count);
		return _0024fQ.get_Item(index);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024WJA()
	{
		int index = m_compBasicCtx._0024aEC(_0024FQ.Count);
		return _0024FQ.get_Item(index);
	}

	private ConfigDataJiuRuProCharacterGroupInfo _0024xJA()
	{
		int index = m_compBasicCtx._0024aEC(_0024gQ.Count);
		return _0024gQ.get_Item(index);
	}

	private void _0024XJA(BattleActorBase p1)
	{
		if (p1 != null)
		{
			List<int> value = null;
			if (_0024IQ.TryGetValue(_0024iQ, out value))
			{
				value.Remove(p1._0024wgC());
			}
			if (value == null || value.Count == 0)
			{
				_0024uJA();
			}
		}
	}
}
