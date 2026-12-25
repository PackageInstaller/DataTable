using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompUnrealSeaBase : GamePlayerCompBase, IGamePlayerCompUnrealSeaBase, IGamePlayerUnrealSeaBase, IGamePlayerComp, ICustomizedProviderForBattle
{
	protected IUnrealSeaDataContainerBase m_dcBase;

	protected IGamePlayerFuncOpenBase m_compGameFunBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompCharacterBase m_compCharBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompULRBoxBase m_compULRBoxBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IOperateLog m_operateLog;

	public GamePlayerCompUnrealSeaBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "UnrealSea";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024rrd();
		m_compGameFunBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compULRBoxBase = _0024NrB()._0024aQD<IGamePlayerCompULRBoxBase>("ULRBox");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public bool _0024qae(int p1)
	{
		return m_dcBase._0024zLE().Contains(p1);
	}

	public bool _0024Qae(int p1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaInfo.IsLineModeSupport())
		{
			foreach (KeyValuePair<LineSectionInfo, bool> item in _0024Zae(p1))
			{
				if (!item.Value)
				{
					return false;
				}
			}
			return true;
		}
		if (configDataUnrealSeaInfo.BattleSectionId > 0)
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			return _0024qae(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		}
		if (configDataUnrealSeaInfo.DialogSectionId > 0 && !m_dcBase._0024xLE().Contains(configDataUnrealSeaInfo.DialogSectionId))
		{
			return false;
		}
		if (configDataUnrealSeaInfo.TreasureBoxSectionId > 0 && !m_dcBase._0024yLE().Contains(configDataUnrealSeaInfo.TreasureBoxSectionId))
		{
			return false;
		}
		return true;
	}

	public bool _0024rae(int p1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaInfo.IsLineModeSupport())
		{
			foreach (KeyValuePair<LineSectionInfo, bool> item in _0024Zae(p1))
			{
				if (!item.Value)
				{
					return false;
				}
			}
			return true;
		}
		if (configDataUnrealSeaInfo.BattleSectionId > 0)
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo.TianDiJourneyCompleteLevelIds.Count == 0)
			{
				return _0024qae(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
			}
			bool result = true;
			foreach (int tianDiJourneyCompleteLevelId in configDataUnrealSeaBattleSectionInfo.TianDiJourneyCompleteLevelIds)
			{
				if (!_0024qae(tianDiJourneyCompleteLevelId))
				{
					result = false;
					break;
				}
			}
			return result;
		}
		if (configDataUnrealSeaInfo.DialogSectionId > 0 && !m_dcBase._0024xLE().Contains(configDataUnrealSeaInfo.DialogSectionId))
		{
			return false;
		}
		if (configDataUnrealSeaInfo.TreasureBoxSectionId > 0 && !m_dcBase._0024yLE().Contains(configDataUnrealSeaInfo.TreasureBoxSectionId))
		{
			return false;
		}
		return true;
	}

	private bool _0024Kqc(int p1, int p2)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value))
		{
			return false;
		}
		if (value.StartID <= p2)
		{
			return p2 <= value.EndID;
		}
		return false;
	}

	public bool _0024Pae(int p1, out int p2)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var _))
		{
			p2 = 7309;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 7309;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Mke())
		{
			p2 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		if (dateTime < iLBOperationalActivityBase._0024Gke())
		{
			p2 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024hke())
		{
			p2 = 7311;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Rae(int p1, int p2, out int p3)
	{
		if (!_0024Kqc(p1, p2))
		{
			p3 = 7308;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo == null)
		{
			p3 = 7308;
			return false;
		}
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value);
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			p3 = 7309;
			return false;
		}
		if (iLBOperationalActivityBase != null)
		{
			if (!iLBOperationalActivityBase._0024Mke())
			{
				p3 = 6955;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase._0024Gke();
			DateTime dateTime2 = m_compBasicBase._0024PUd();
			if (configDataUnrealSeaInfo.DaysSinceFuncOpen == 0)
			{
				if (dateTime2 < dateTime)
				{
					p3 = 7310;
					return false;
				}
			}
			else
			{
				DateTime p4 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
				DateTime dateTime3 = m_compBasicBase._0024FJD(p4);
				if (dateTime2 < dateTime3)
				{
					p3 = 7310;
					return false;
				}
			}
			if (dateTime2 > iLBOperationalActivityBase._0024hke())
			{
				p3 = 7311;
				return false;
			}
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024Qae(item))
				{
					p3 = 7303;
					return false;
				}
			}
		}
		p3 = 0;
		return true;
	}

	protected bool _0024lqc(int p1)
	{
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_ULRBox, out var _))
		{
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var _))
		{
			return false;
		}
		if (ConfigDataULRBoxInfo.GetULRBoxOfActivityId(p1) == null)
		{
			return false;
		}
		return true;
	}

	public bool _0024sae(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024Kqc(p1, p2))
		{
			p3 = 7308;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo == null)
		{
			p3 = 7308;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(m_compBasicBase._0024PUd()))
		{
			DateTime dateTime = iLBOperationalActivityBase._0024Gke();
			DateTime dateTime2 = m_compBasicBase._0024PUd();
			if (configDataUnrealSeaInfo.DaysSinceFuncOpen == 0)
			{
				if (dateTime2 < dateTime)
				{
					p3 = 7310;
					return false;
				}
			}
			else
			{
				DateTime p4 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
				DateTime dateTime3 = m_compBasicBase._0024FJD(p4);
				if (dateTime2 < dateTime3)
				{
					p3 = 7310;
					return false;
				}
			}
		}
		else
		{
			ConfigDataULRBoxInfo uLRBoxOfActivityId = ConfigDataULRBoxInfo.GetULRBoxOfActivityId(p1);
			if (uLRBoxOfActivityId == null)
			{
				p3 = 7318;
				return false;
			}
			int iD = uLRBoxOfActivityId.ID;
			if (!m_compULRBoxBase._0024Are(iD, p1))
			{
				p3 = 7318;
				return false;
			}
			if (uLRBoxOfActivityId.BoxStory != null && m_compBasicBase._0024PUd() < uLRBoxOfActivityId.BoxStory.BeginTime)
			{
				p3 = 7321;
				return false;
			}
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024Qae(item))
				{
					p3 = 7303;
					return false;
				}
			}
		}
		return true;
	}

	protected bool _0024Lqc(int p1)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value))
		{
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(m_compBasicBase._0024PUd()))
		{
			return false;
		}
		if (!m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_TianDiCollect, out var _))
		{
			return false;
		}
		return true;
	}

	public bool _0024Sae(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024Kqc(p1, p2))
		{
			p3 = 7308;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo == null)
		{
			p3 = 7308;
			return false;
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024Qae(item))
				{
					p3 = 7303;
					return false;
				}
			}
		}
		return true;
	}

	public IEnumerable<int> _0024tae(int p1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			if (m_compBattleBase._0024yKd(battleAchievementId))
			{
				list.Add(battleAchievementId);
			}
		}
		return list;
	}

	public void _0024Tae(int p1, int p2)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		m_compBattleBase._0024LKd(BattleType.BattleType_UnrealSea, p2, p1, configDataUnrealSeaLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_UnrealSea, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024uae(int p1, bool p2, List<int> p3, List<int> p4, BattleRecord p5, BattleStatisticsInfo p6)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
		if (p2)
		{
			if (m_dcBase._0024zLE().Contains(p1))
			{
				m_compBasicBase._0024DkD(-configDataUnrealSeaLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, p3: true, p1.ToString());
				m_compBasicBase._0024dkD(configDataUnrealSeaLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, p1.ToString());
				if (p3 != null)
				{
					foreach (int item in p3)
					{
						m_compCharBase._0024unD(item, configDataUnrealSeaLevelInfo.CharExp, GameFunctionType.GameFunctionType_UnrealSeaBattle);
					}
				}
			}
			else
			{
				m_dcBase._0024YLE(p1);
				m_compBasicBase._0024DkD(-configDataUnrealSeaLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, p3: true, p1.ToString());
				m_compBasicBase._0024dkD(configDataUnrealSeaLevelInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, p1.ToString());
				if (p3 != null)
				{
					foreach (int item2 in p3)
					{
						m_compCharBase._0024unD(item2, configDataUnrealSeaLevelInfo.FirstCharExp, GameFunctionType.GameFunctionType_UnrealSeaBattle);
					}
				}
			}
			if (p4 != null)
			{
				foreach (int item3 in p4)
				{
					m_compBattleBase._0024YKd(item3);
				}
				_0024OrB("{0} unreal sea complete {1} achievement ids: {2}", m_compBasicBase._0024qkD(), p1, p4.ToString('|'));
			}
			int iD = configDataUnrealSeaLevelInfo.Belong.Belong.ID;
			if (_0024Qae(iD))
			{
				GameEventDefault p7 = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, iD);
				m_compPipeBase._0024StD(p7);
			}
			GameEventDefault p8 = new GameEventDefault(GameEventIdDefine.UnrealSeaBattleLevelCompelte, p1);
			m_compPipeBase._0024StD(p8);
			if (p5 != null)
			{
				m_compBattleBase._0024Eld(BattleType.BattleType_UnrealSea, p5, p6);
			}
		}
		else
		{
			m_compBasicBase._0024DkD(-configDataUnrealSeaLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_UnrealSeaBattle, p3: true, p1.ToString());
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_Battle, p1, p2 ? 2 : 3);
		if (p5 != null)
		{
			m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_UnrealSea, p5.m_controlTypes.get_Item(0), p2 ? BattleResult.Win : BattleResult.Fail, p5, p6);
		}
		m_compBattleBase._0024rKd();
	}

	public void _0024Uae(int p1)
	{
		if (!m_dcBase._0024xLE().Contains(p1))
		{
			m_dcBase._0024WLE(p1);
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p1);
			m_compBasicBase._0024dkD(configDataUnrealSeaDialogSectionInfo.PlayerExpReward, GameFunctionType.GameFunctionType_UnrealSeaBattle, p1.ToString());
			int iD = configDataUnrealSeaDialogSectionInfo.Belong.ID;
			if (_0024Qae(iD))
			{
				GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, configDataUnrealSeaDialogSectionInfo.Belong.ID);
				m_compPipeBase._0024StD(p2);
			}
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_Dialog, p1, 2);
	}

	public void _0024vae(int p1)
	{
		if (!m_dcBase._0024yLE().Contains(p1))
		{
			m_dcBase._0024XLE(p1);
			ConfigDataUnrealSeaTreasureBoxSectionInfo configDataUnrealSeaTreasureBoxSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaTreasureBoxSectionInfo(p1);
			int iD = configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID;
			if (_0024Qae(iD))
			{
				GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID);
				m_compPipeBase._0024StD(p2);
			}
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_TreasureBox, p1, 2);
	}

	public bool _0024Vae(int p1)
	{
		return m_dcBase._0024amE().Contains(p1);
	}

	public void _0024wae(int p1)
	{
		m_dcBase._0024ZLE(p1);
	}

	public int _0024Wae(int p1)
	{
		int num = 0;
		foreach (int item in m_dcBase._0024zLE())
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(item);
			if (configDataUnrealSeaLevelInfo == null || !_0024Kqc(p1, configDataUnrealSeaLevelInfo.Belong.Belong.ID))
			{
				continue;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo == null)
			{
				continue;
			}
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (m_compBattleBase._0024yKd(battleAchievementId))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024xae(int p1, int p2, out int p3)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		if (configDataUnrealSeaLevelInfo == null)
		{
			p3 = 7301;
			return false;
		}
		if (!_0024Rae(p1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out p3))
		{
			return false;
		}
		if (m_compOperationalActivityBase._0024XZD(p1) == null)
		{
			p3 = 7309;
			return false;
		}
		if (!_0024qae(p2))
		{
			p3 = 7312;
			return false;
		}
		if (!configDataUnrealSeaLevelInfo.LoopStage)
		{
			p3 = 7313;
			return false;
		}
		if (configDataUnrealSeaLevelInfo.ItemId != 0 && !m_compBagBase._0024YiD(ItemType.ItemType_Item, configDataUnrealSeaLevelInfo.ItemId, 1))
		{
			p3 = 7314;
			return false;
		}
		int p4 = Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
		if (!m_compBasicBase._0024BJD(p4))
		{
			p3 = 2005;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024Xae(int p1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
		if (configDataUnrealSeaLevelInfo.ItemId != 0)
		{
			m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataUnrealSeaLevelInfo.ItemId, 1, GameFunctionType.GameFunctionType_UnrealSeaBattle);
		}
		m_compBasicBase._0024DkD(-configDataUnrealSeaLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, p3: false, p1.ToString());
		m_compBasicBase._0024dkD(configDataUnrealSeaLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, p1.ToString());
	}

	public Dictionary<LineSectionInfo, bool> _0024Zae(int p1)
	{
		Dictionary<LineSectionInfo, bool> dictionary = new Dictionary<LineSectionInfo, bool>();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null || !configDataUnrealSeaInfo.IsLineModeSupport())
		{
			return dictionary;
		}
		foreach (LineSectionInfo allLineSection in configDataUnrealSeaInfo.GetAllLineSections())
		{
			bool value = false;
			if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
			{
				value = m_dcBase._0024xLE().Contains(allLineSection.SectionId);
			}
			else if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(allLineSection.SectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					value = _0024qae(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
				}
			}
			dictionary.set_Item(allLineSection, value);
		}
		return dictionary;
	}

	public bool _0024aAe(UnrealSeaLineSectionType p1, int p2)
	{
		switch (p1)
		{
		case UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog:
			return m_dcBase._0024xLE().Contains(p2);
		case UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle:
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p2);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				return _0024qae(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
			}
			break;
		}
		}
		return false;
	}

	public bool _0024Bre(int p1, out int p2)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (configDataUnrealSeaSetting == null)
		{
			p2 = 7309;
			return false;
		}
		DateTime p3 = m_compBasicBase._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataUnrealSeaSetting.ActivityID);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(p3))
		{
			p2 = 7309;
			return false;
		}
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo == null)
			{
				continue;
			}
			if (configDataUnrealSeaInfo.IsLineModeSupport())
			{
				foreach (LineSectionInfo allLineSection in configDataUnrealSeaInfo.GetAllLineSections())
				{
					if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
					{
						m_dcBase._0024WLE(allLineSection.SectionId);
					}
					else if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
					{
						_0024Pqc(allLineSection.SectionId);
					}
				}
			}
			else
			{
				if (configDataUnrealSeaInfo.BattleSectionId > 0)
				{
					_0024Pqc(configDataUnrealSeaInfo.BattleSectionId);
				}
				if (configDataUnrealSeaInfo.DialogSectionId > 0)
				{
					m_dcBase._0024WLE(configDataUnrealSeaInfo.DialogSectionId);
				}
			}
		}
		p2 = 0;
		return true;
	}

	protected bool _0024mqc(int p1, int p2, out int p3)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		if (configDataUnrealSeaLevelInfo == null)
		{
			p3 = 7301;
			return false;
		}
		if (_0024lqc(p1))
		{
			if (!_0024sae(p1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out p3))
			{
				return false;
			}
			if (configDataUnrealSeaLevelInfo.LoopStage)
			{
				p3 = 7319;
				return false;
			}
			if (configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Challlenge)
			{
				p3 = 7319;
				return false;
			}
		}
		else if (_0024Lqc(p1))
		{
			if (!_0024Sae(p1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out p3))
			{
				return false;
			}
			if (configDataUnrealSeaLevelInfo.LoopStage)
			{
				p3 = 7320;
				return false;
			}
			if (configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Challlenge)
			{
				p3 = 7320;
				return false;
			}
		}
		else if (!_0024Rae(p1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out p3))
		{
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataUnrealSeaLevelInfo.Belong.Belong.UnlockCond, out p3))
		{
			return false;
		}
		if (configDataUnrealSeaLevelInfo.PreLevel != null && !_0024qae(configDataUnrealSeaLevelInfo.PreLevel.ID))
		{
			p3 = 7302;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaLevelInfo.Belong.Belong.ID);
		if (configDataUnrealSeaInfo.IsLineModeSupport() && configDataUnrealSeaLevelInfo.PreLevel == null)
		{
			int iD = configDataUnrealSeaLevelInfo.Belong.ID;
			if (_0024Nqc(configDataUnrealSeaInfo.ID, UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle, iD))
			{
				p3 = 7303;
				return false;
			}
		}
		int p4 = Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
		if (!m_dcBase._0024zLE().Contains(p2))
		{
			p4 = configDataUnrealSeaLevelInfo.FirstEnergySuccess;
		}
		if (!m_compBasicBase._0024BJD(p4))
		{
			p3 = 2005;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected bool _0024Mqc(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(m_compBasicBase._0024PUd()))
		{
			return false;
		}
		if (_0024lqc(p1))
		{
			return true;
		}
		if (_0024Lqc(p1))
		{
			return true;
		}
		return false;
	}

	protected bool _0024nqc(int p1, int p2, out int p3)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p2);
		if (configDataUnrealSeaDialogSectionInfo == null)
		{
			p3 = 7304;
			return false;
		}
		if (_0024lqc(p1))
		{
			if (!_0024sae(p1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out p3))
			{
				return false;
			}
		}
		else if (_0024Lqc(p1))
		{
			if (!_0024Sae(p1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out p3))
			{
				return false;
			}
		}
		else if (!_0024Rae(p1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out p3))
		{
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataUnrealSeaDialogSectionInfo.Belong.UnlockCond, out p3))
		{
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaDialogSectionInfo.Belong.ID);
		if (configDataUnrealSeaInfo.IsLineModeSupport() && _0024Nqc(configDataUnrealSeaInfo.ID, UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog, p2))
		{
			p3 = 7303;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected bool _0024Nqc(int p1, UnrealSeaLineSectionType p2, int p3)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		if (configDataUnrealSeaInfo == null || !configDataUnrealSeaInfo.IsLineModeSupport())
		{
			return false;
		}
		Dictionary<LineSectionInfo, bool> dictionary = _0024Zae(configDataUnrealSeaInfo.ID);
		foreach (LineSectionInfo allLineSection in configDataUnrealSeaInfo.GetAllLineSections())
		{
			bool value = false;
			if (!dictionary.TryGetValue(allLineSection, out value))
			{
				return true;
			}
			if (allLineSection.SectionType == p2 && allLineSection.SectionId == p3)
			{
				break;
			}
			if (!value)
			{
				return true;
			}
		}
		return false;
	}

	protected bool _0024oqc(int p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_UnrealSea, out p3))
		{
			return false;
		}
		ConfigDataUnrealSeaTreasureBoxSectionInfo configDataUnrealSeaTreasureBoxSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaTreasureBoxSectionInfo(p2);
		if (configDataUnrealSeaTreasureBoxSectionInfo == null)
		{
			p3 = 7315;
			return false;
		}
		if (!_0024Rae(p1, configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID, out p3))
		{
			return false;
		}
		if (m_compOperationalActivityBase._0024XZD(p1) == null)
		{
			p3 = 7309;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataUnrealSeaTreasureBoxSectionInfo.Belong.UnlockCond, out p3))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID).IsLineModeSupport())
		{
			p3 = 7316;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool _0024Oqc(int p1, int p2)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value))
		{
			return false;
		}
		if (value.RewardStartID <= p2)
		{
			return p2 <= value.RewardEndID;
		}
		return false;
	}

	protected bool _0024pqc(int p1, int p2, out int p3)
	{
		if (!_0024Oqc(p1, p2))
		{
			p3 = 7305;
			return false;
		}
		ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(p2);
		if (configDataUnrealSeaStarRewardInfo == null)
		{
			p3 = 7305;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p3 = 7309;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Mke())
		{
			p3 = 6955;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024Hke())
		{
			p3 = 7311;
			return false;
		}
		if (m_dcBase._0024amE().Contains(p2))
		{
			p3 = 7307;
			return false;
		}
		if (_0024Wae(p1) < configDataUnrealSeaStarRewardInfo.StarCount)
		{
			p3 = 7306;
			return false;
		}
		p3 = 0;
		return true;
	}

	private void _0024Pqc(int p1)
	{
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
		{
			m_dcBase._0024YLE(configDataUnrealSeaLevelInfo.ID);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					m_compBattleBase._0024YKd(battleAchievementId);
				}
			}
		}
	}

	public bool _0024yae(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(p2);
		if (configDataUnrealSeaAnniversaryNewsInfo == null)
		{
			p3 = 7322;
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value))
		{
			p3 = 7308;
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (m_compOperationalActivityBase._0024yZD(p1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			p3 = 7309;
			return false;
		}
		if (!value.IsAnniversarySupport())
		{
			p3 = 7322;
			return false;
		}
		if (!value.AnniversaryExt.NewsIds.Contains(p2))
		{
			p3 = 7322;
			return false;
		}
		if (m_dcBase._0024AmE().ContainsKey(p2))
		{
			p3 = 7323;
			return false;
		}
		if (configDataUnrealSeaAnniversaryNewsInfo.UnlockLevelId > 0 && !_0024Qae(configDataUnrealSeaAnniversaryNewsInfo.UnlockLevelId))
		{
			p3 = 7317;
			return false;
		}
		return true;
	}

	protected void _0024qqc(int p1)
	{
		m_dcBase._0024bmE(p1);
	}

	public bool _0024Yae(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(p2) == null)
		{
			p3 = 7322;
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value))
		{
			p3 = 7308;
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (m_compOperationalActivityBase._0024yZD(p1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			p3 = 7309;
			return false;
		}
		if (!value.IsAnniversarySupport())
		{
			p3 = 7322;
			return false;
		}
		if (!value.AnniversaryExt.NewsIds.Contains(p2))
		{
			p3 = 7322;
			return false;
		}
		Dictionary<int, bool> dictionary = m_dcBase._0024AmE();
		if (!dictionary.ContainsKey(p2))
		{
			p3 = 7324;
			return false;
		}
		if (dictionary.get_Item(p2))
		{
			p3 = 7327;
			return false;
		}
		return true;
	}

	protected void _0024Qqc(int p1)
	{
		m_dcBase._0024BmE(p1);
	}

	public bool _0024zae(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataUnrealSeaAnniversaryActionInfo configDataUnrealSeaAnniversaryActionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryActionInfo(p2);
		if (configDataUnrealSeaAnniversaryActionInfo == null)
		{
			p3 = 7325;
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value))
		{
			p3 = 7308;
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (m_compOperationalActivityBase._0024yZD(p1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			p3 = 7309;
			return false;
		}
		if (!value.IsAnniversarySupport())
		{
			p3 = 7325;
			return false;
		}
		if (!value.AnniversaryExt.ActionIds.Contains(p2))
		{
			p3 = 7325;
			return false;
		}
		if (m_dcBase._0024cmE().Contains(p2))
		{
			p3 = 7326;
			return false;
		}
		if (configDataUnrealSeaAnniversaryActionInfo.UnlockLevelId > 0 && !_0024Qae(configDataUnrealSeaAnniversaryActionInfo.UnlockLevelId))
		{
			p3 = 7317;
			return false;
		}
		return true;
	}

	protected void _0024rqc(int p1)
	{
		m_dcBase._0024CmE(p1);
	}

	public bool _0024AAe(int p1, out bool p2, out bool p3)
	{
		p2 = false;
		p3 = false;
		if (!m_dcBase._0024AmE().TryGetValue(p1, out p3))
		{
			return false;
		}
		p2 = true;
		return true;
	}

	public bool _0024bAe(int p1)
	{
		return m_dcBase._0024cmE().Contains(p1);
	}

	public bool _0024BAe(int p1)
	{
		ConfigDataUnrealSeaAnniversaryVoiceInfo configDataUnrealSeaAnniversaryVoiceInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryVoiceInfo(p1);
		if (configDataUnrealSeaAnniversaryVoiceInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaAnniversaryVoiceInfo.UnlockActionId > 0)
		{
			return m_dcBase._0024cmE().Contains(configDataUnrealSeaAnniversaryVoiceInfo.UnlockActionId);
		}
		return true;
	}

	private IEnumerable<BattleType> _0024cre()
	{
		return new List<BattleType> { BattleType.BattleType_UnrealSea };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cre
		return this._0024cre();
	}

	private bool _0024Cre(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cre
		return this._0024Cre(p1, out p2);
	}

	private IEnumerable<int> _0024dre(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dre
		return this._0024dre(p1);
	}

	private BattleBase _0024Dre(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dre
		return this._0024Dre(p1, p2);
	}

	private void _0024ere(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ere
		this._0024ere(p1);
	}

	private void _0024Ere(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ere
		this._0024Ere(p1, out p2);
	}

	private BattleCamp _0024fre(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fre
		return this._0024fre(p1);
	}

	private bool _0024Fre(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fre
		return this._0024Fre(p1);
	}

	private bool _0024gre(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gre
		return this._0024gre(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024Gre(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gre
		this._0024Gre(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024hre(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array.Length == 0)
		{
			return;
		}
		int p5 = array[0];
		if (!_0024qae(p5))
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p5);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return;
		}
		foreach (int item in configDataUnrealSeaLevelInfo.Buff)
		{
			p2.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = item,
				SrcType = BufSrcType.UnrealSeaCompleted
			});
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hre
		this._0024hre(p1, ref p2, ref p3, p4);
	}

	private void _0024Hre(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hre
		this._0024Hre(p1, p2, ref p3, ref p4);
	}

	private void _0024ire(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ire
		this._0024ire(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024Ire(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ire
		return this._0024Ire(p1);
	}
}
