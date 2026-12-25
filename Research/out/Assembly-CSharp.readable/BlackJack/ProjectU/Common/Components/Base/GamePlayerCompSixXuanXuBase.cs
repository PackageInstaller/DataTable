using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSixXuanXuBase : GamePlayerCompBase, IGamePlayerCompSixXuanXuBase, IGamePlayerComp, IGamePlayerSixXuanXuBase, ICustomizedProviderForBattle
{
	protected ISixXuanXuDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompSixXuanXuBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "SixXuanXu";
	}

	public override void _0024Bxd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
			{
				if (p1 != null)
				{
					ConfigDataSixXuanXuEntryInfo p2 = _0024xfe(p1._0024eke());
					_0024ejc(p2);
				}
			};
		}
		base._0024Bxd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024XRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compBattleBase._0024Kld(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1 != null)
			{
				ConfigDataSixXuanXuEntryInfo p2 = _0024xfe(p1._0024eke());
				_0024ejc(p2);
			}
		};
		return true;
	}

	public bool _0024Ufe(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SixXuanXu, out p2))
		{
			return false;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuEntryInfo == null)
		{
			p2 = 16106;
			return false;
		}
		if (!configDataSixXuanXuEntryInfo.IsResident)
		{
			if (!m_compOperationalActivityBase._0024MBe(configDataSixXuanXuEntryInfo.ActivityId, out p2, ActivtyOpenLimitFlag.InOperation))
			{
				return false;
			}
			ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo2 = _0024xfe(configDataSixXuanXuEntryInfo.ActivityId);
			if (configDataSixXuanXuEntryInfo2 == null || configDataSixXuanXuEntryInfo2.ID != p1)
			{
				p2 = 16107;
				return false;
			}
		}
		if (m_dcBase._0024MIE(p1) == null)
		{
			p2 = 16108;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024vfe(int p1, IEnumerable<int> p2, out int p3)
	{
		if (!_0024Ufe(p1, out p3))
		{
			return false;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = m_dcBase._0024MIE(p1);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		List<int> list = ((p2 == null) ? new List<int>() : new List<int>(p2));
		int num = _0024Bjc(p1, configDataSixXuanXuEntryInfo);
		if (list.Count > num)
		{
			p3 = 16109;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool flag = false;
		foreach (int item in list)
		{
			ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(item);
			if (configDataSixXuanXuTalismanInfo == null)
			{
				p3 = 16110;
				return false;
			}
			if (configDataSixXuanXuTalismanInfo.IsDeriveTalisman)
			{
				p3 = 16112;
				return false;
			}
			if (configDataSixXuanXuTalismanInfo.GroupId != configDataSixXuanXuEntryInfo.TalismanGroupId)
			{
				p3 = 16111;
				return false;
			}
			if (!sixXuanXuEntryInfo.UnlockedTalismanIds.Contains(item))
			{
				p3 = 16112;
				return false;
			}
			if (!hashSet.Add(item))
			{
				p3 = 16113;
				return false;
			}
			if (configDataSixXuanXuTalismanInfo.DisableOthers)
			{
				flag = true;
			}
		}
		if (flag && list.Count > 1)
		{
			p3 = 16114;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024Vfe(int p1, int p2, out int p3)
	{
		if (!_0024Ufe(p1, out p3))
		{
			return false;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p2);
		if (configDataSixXuanXuLevelInfo == null)
		{
			p3 = 16101;
			return false;
		}
		if (configDataSixXuanXuLevelInfo.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId)
		{
			p3 = 16104;
			return false;
		}
		if (!configDataSixXuanXuEntryInfo.IsResident && configDataSixXuanXuLevelInfo.UnlockDayAfterActiveStart > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024yZD(configDataSixXuanXuEntryInfo.ActivityId, ActivtyOpenLimitFlag.InOperation);
			if (iLBOperationalActivityBase == null)
			{
				p3 = 16107;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase._0024Gke().AddDays(configDataSixXuanXuLevelInfo.UnlockDayAfterActiveStart);
			if (m_compBasicCtxBase._0024PUd() < dateTime)
			{
				p3 = 16115;
				return false;
			}
		}
		if (configDataSixXuanXuLevelInfo.PreLevelId > 0 && !m_dcBase._0024PIE(p1, configDataSixXuanXuLevelInfo.PreLevelId))
		{
			p3 = 16105;
			return false;
		}
		if (m_compPeakArenaBase != null && m_compPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024wfe(int p1, int p2, out int p3)
	{
		if (!_0024Ufe(p1, out p3))
		{
			return false;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p2);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuLevelInfo == null)
		{
			p3 = 16101;
			return false;
		}
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuLevelInfo.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId)
		{
			p3 = 16104;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024Wfe(int p1, int p2, out int p3)
	{
		if (!_0024Ufe(p1, out p3))
		{
			return false;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p2);
		if (configDataSixXuanXuLevelInfo == null)
		{
			p3 = 16101;
			return false;
		}
		if (!_0024Cjc(configDataSixXuanXuLevelInfo))
		{
			p3 = 16102;
			return false;
		}
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = m_dcBase._0024OIE(p1, p2);
		if (sixXuanXuLevelRecordInfo == null || sixXuanXuLevelRecordInfo.ChallengeRecord == null)
		{
			p3 = 16103;
			return false;
		}
		p3 = 0;
		return true;
	}

	public ConfigDataSixXuanXuEntryInfo _0024xfe(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataSixXuanXuEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuEntryInfo())
		{
			if (item.Value.ActivityId == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public SixXuanXuEntryInfo _0024Yfe(int p1)
	{
		return m_dcBase._0024MIE(p1);
	}

	public void _0024zfe(int p1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		m_dcBase._0024yIE(p1);
		_0024ejc(configDataSixXuanXuEntryInfo);
	}

	public void _0024Zfe(int p1, int p2)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuEntryInfo != null)
		{
			_0024zIc(p1, p2, configDataSixXuanXuEntryInfo.LevelGroupId, new HashSet<int>());
			List<int> list = _0024bjc(p1, configDataSixXuanXuEntryInfo);
			if (list.Count > 0)
			{
				m_dcBase._0024sIE(p1, list);
			}
			_0024gjc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements, p1, _0024Fjc(p1), p2);
		}
	}

	private void _0024zIc(int p1, int p2, int p3, HashSet<int> p4)
	{
		if (p2 <= 0 || !p4.Add(p2))
		{
			return;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p2);
		if (configDataSixXuanXuLevelInfo == null || configDataSixXuanXuLevelInfo.LevelGroupId != p3)
		{
			return;
		}
		if (configDataSixXuanXuLevelInfo.PreLevelId > 0 && !m_dcBase._0024PIE(p1, configDataSixXuanXuLevelInfo.PreLevelId))
		{
			_0024zIc(p1, configDataSixXuanXuLevelInfo.PreLevelId, p3, p4);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSixXuanXuLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					m_compBattleBase._0024YKd(battleAchievementId);
				}
			}
		}
		m_dcBase._0024qIE(p1, p2);
	}

	protected void _0024ZIc(int p1, int p2)
	{
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p2);
		if (configDataSixXuanXuLevelInfo != null)
		{
			List<int> list = new List<int> { p2, configDataSixXuanXuLevelInfo.BattleSceneId, p1 };
			list.AddRange(m_dcBase._0024tIE(p1));
			m_compBattleBase._0024LKd(BattleType.BattleType_SixXuanXu, list.ToArray());
			m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_SixXuanXu, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected bool _0024ajc(int p1, int p2)
	{
		if (m_compBattleBase._0024kKd() == BattleType.BattleType_SixXuanXu && m_compBattleBase._0024KKd(0) == p2)
		{
			return m_compBattleBase._0024KKd(2) == p1;
		}
		return false;
	}

	protected void _0024Ajc(BattleType p1, BattleRecord p2, BattleResultStatInfo p3, int p4 = 0, int p5 = 0)
	{
		if (p2 != null)
		{
			BattleResultSixXuanXuExtraInfo p6 = ((p3 == null) ? null : new BattleResultSixXuanXuExtraInfo
			{
				EntryId = p4,
				LevelId = p5,
				MaxBattleRate = p3.m_sixXuanXuMaxBattleRate
			});
			m_compBattleBase._0024Eld(p1, p2, p3?._0024Sfb(), p6);
		}
		m_compBattleBase._0024rKd();
	}

	protected List<int> _0024bjc(int p1, ConfigDataSixXuanXuEntryInfo p2)
	{
		List<int> list = new List<int>();
		if (p2 == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanInfo())
		{
			ConfigDataSixXuanXuTalismanInfo value = item.Value;
			if (value != null && !value.IsDeriveTalisman && !ConfigDataLoader.Instance.IsSixXuanXuDeriveTalisman(value.ID) && value.GroupId == p2.TalismanGroupId && !m_dcBase._0024SIE(p1, value.ID) && _0024yfe(p1, value.UnlockConditions))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	protected int _0024Bjc(int p1, ConfigDataSixXuanXuEntryInfo p2)
	{
		int num = 0;
		if (p2 == null)
		{
			return num;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanSlotInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanSlotInfo())
		{
			ConfigDataSixXuanXuTalismanSlotInfo value = item.Value;
			if (value.GroupId == p2.SlotGroupId && _0024yfe(p1, value.UnlockConditions))
			{
				num += Math.Max(0, value.SlotNum);
			}
		}
		return num;
	}

	protected List<ConfigDataSixXuanXuDamageRewardInfo> _0024cjc(int p1, ConfigDataSixXuanXuEntryInfo p2, int p3)
	{
		List<ConfigDataSixXuanXuDamageRewardInfo> list = new List<ConfigDataSixXuanXuDamageRewardInfo>();
		if (p2 == null || p2.DamageRewardGroupId <= 0)
		{
			return list;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = m_dcBase._0024MIE(p1);
		foreach (KeyValuePair<int, ConfigDataSixXuanXuDamageRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuDamageRewardInfo())
		{
			ConfigDataSixXuanXuDamageRewardInfo value = item.Value;
			if (value.GroupId == p2.DamageRewardGroupId && p3 >= value.NeedDamage && (sixXuanXuEntryInfo == null || !sixXuanXuEntryInfo.ClaimedDamageRewardStageIds.Contains(value.ID)))
			{
				list.Add(value);
			}
		}
		return list.OrderBy((ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo) => configDataSixXuanXuDamageRewardInfo.StageIndex).ToList();
	}

	protected bool _0024Cjc(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_ChallengeSingle)
			{
				return p1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE;
			}
			return true;
		}
		return false;
	}

	protected bool _0024djc(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 != null)
		{
			return p1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_Big;
		}
		return false;
	}

	public bool _0024Xfe(int p1, SixXuanXuCondition p2)
	{
		if (p2 == null)
		{
			return true;
		}
		if (p2.Type == SixXuanXuUnlockType.SixXuanXuUnlockType_LevelCompleted)
		{
			return m_dcBase._0024PIE(p1, p2.P1);
		}
		return false;
	}

	public bool _0024yfe(int p1, IEnumerable<SixXuanXuCondition> p2)
	{
		if (p2 == null)
		{
			return true;
		}
		foreach (SixXuanXuCondition item in p2)
		{
			if (!_0024Xfe(p1, item))
			{
				return false;
			}
		}
		return true;
	}

	private void _0024Djc(ILBOperationalActivityBase p1)
	{
		if (p1 != null)
		{
			ConfigDataSixXuanXuEntryInfo p2 = _0024xfe(p1._0024eke());
			_0024ejc(p2);
		}
	}

	private bool _0024ejc(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (p1 == null || m_dcBase._0024oIE(p1.ID))
		{
			return false;
		}
		if (!m_dcBase._0024nIE(p1.ID))
		{
			return false;
		}
		_0024Ejc(p1.ID, p1);
		return true;
	}

	protected void _0024Ejc(int p1, ConfigDataSixXuanXuEntryInfo p2)
	{
		List<int> list = _0024bjc(p1, p2);
		if (list.Count > 0)
		{
			m_dcBase._0024sIE(p1, list);
		}
	}

	protected void _0024fjc(ConfigDataSixXuanXuLevelInfo p1, BattleResultStatInfo p2)
	{
		if (!_0024djc(p1) || p2 == null || p2.m_completedAchievementIds == null || p2.m_completedAchievementIds.Count == 0)
		{
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneId);
		if (configDataBattleSceneInfo == null || configDataBattleSceneInfo.BattleAchievementIds == null || configDataBattleSceneInfo.BattleAchievementIds.Count == 0)
		{
			return;
		}
		foreach (int completedAchievementId in p2.m_completedAchievementIds)
		{
			if (configDataBattleSceneInfo.BattleAchievementIds.Contains(completedAchievementId) && !m_compBattleBase._0024yKd(completedAchievementId))
			{
				m_compBattleBase._0024YKd(completedAchievementId);
			}
		}
	}

	protected int _0024Fjc(int p1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuEntryInfo == null)
		{
			return 0;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, ConfigDataSixXuanXuLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuLevelInfo())
		{
			ConfigDataSixXuanXuLevelInfo value = item.Value;
			if (value == null || value.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId || !_0024djc(value))
			{
				continue;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(value.BattleSceneId);
			if (configDataBattleSceneInfo == null || configDataBattleSceneInfo.BattleAchievementIds == null)
			{
				continue;
			}
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				hashSet.Add(battleAchievementId);
			}
		}
		int num = 0;
		foreach (int item2 in hashSet)
		{
			if (m_compBattleBase._0024yKd(item2))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024gjc(MissionCompleteCondType p1, int p2, int p3, int p4)
	{
		if (m_compEventPipeBase != null)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SixXuanXuProgress, (int)p1, p2, p3, p4));
		}
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_SixXuanXu;
	}

	public bool _0024sld(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Sld(BattleType p1)
	{
		int num = m_compBattleBase._0024KKd(0);
		int p2 = m_compBattleBase._0024KKd(2);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num);
		if (!_0024Cjc(configDataSixXuanXuLevelInfo))
		{
			yield break;
		}
		HashSet<int> hashSet = m_dcBase._0024xIE(p2, num);
		foreach (int item in hashSet)
		{
			yield return item;
		}
	}

	public BattleBase _0024tld(BattleType p1, IPropertiesCalculaterPool p2 = null)
	{
		return new Battle4SixXuanXu(p2);
	}

	public void _0024Tld(BattleType p1)
	{
	}

	public void _0024uld(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	public BattleCamp _0024Uld(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024vld(BattleType p1)
	{
		return true;
	}

	public bool _0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		if (p2 == null || p2.Count == 0)
		{
			p3 = 1086;
			return false;
		}
		int num = m_compBattleBase._0024KKd(0);
		int p4 = m_compBattleBase._0024KKd(2);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num);
		if (_0024Cjc(configDataSixXuanXuLevelInfo))
		{
			HashSet<int> hashSet = m_dcBase._0024xIE(p4, num);
			foreach (PlayerTeamBattleFormationInfo.Item item in p2)
			{
				if (item != null && item.m_charIntanceInfo != null && hashSet.Contains(item.m_charIntanceInfo.m_charId))
				{
					p3 = 1086;
					return false;
				}
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	public void _0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	public void _0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	public void _0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	public void _0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	public IEnumerable<int> _0024yld(BattleType p1)
	{
		yield break;
	}
}
