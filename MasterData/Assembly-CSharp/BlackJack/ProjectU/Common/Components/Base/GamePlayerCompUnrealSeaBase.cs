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

	public GamePlayerCompUnrealSeaBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_dcBase = _0024kPB()._0024mLd();
		m_compGameFunBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compULRBoxBase = _0024kPB()._0024ikD<IGamePlayerCompULRBoxBase>("ULRBox");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public bool _0024WTD(int _1)
	{
		return m_dcBase._0024rdE().Contains(_1);
	}

	public bool _0024xTD(int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaInfo.IsLineModeSupport())
		{
			foreach (KeyValuePair<LineSectionInfo, bool> item in _0024guD(_1))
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
			return _0024WTD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		}
		if (configDataUnrealSeaInfo.DialogSectionId > 0 && !m_dcBase._0024pdE().Contains(configDataUnrealSeaInfo.DialogSectionId))
		{
			return false;
		}
		if (configDataUnrealSeaInfo.TreasureBoxSectionId > 0 && !m_dcBase._0024qdE().Contains(configDataUnrealSeaInfo.TreasureBoxSectionId))
		{
			return false;
		}
		return true;
	}

	public bool _0024XTD(int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaInfo.IsLineModeSupport())
		{
			foreach (KeyValuePair<LineSectionInfo, bool> item in _0024guD(_1))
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
				return _0024WTD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
			}
			bool result = true;
			foreach (int tianDiJourneyCompleteLevelId in configDataUnrealSeaBattleSectionInfo.TianDiJourneyCompleteLevelIds)
			{
				if (!_0024WTD(tianDiJourneyCompleteLevelId))
				{
					result = false;
					break;
				}
			}
			return result;
		}
		if (configDataUnrealSeaInfo.DialogSectionId > 0 && !m_dcBase._0024pdE().Contains(configDataUnrealSeaInfo.DialogSectionId))
		{
			return false;
		}
		if (configDataUnrealSeaInfo.TreasureBoxSectionId > 0 && !m_dcBase._0024qdE().Contains(configDataUnrealSeaInfo.TreasureBoxSectionId))
		{
			return false;
		}
		return true;
	}

	private bool _0024aLc(int _1, int _1)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value))
		{
			return false;
		}
		if (value.StartID <= _1)
		{
			return _1 <= value.EndID;
		}
		return false;
	}

	public bool _0024wTD(int _1, out int _1)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var _))
		{
			_1 = 7309;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7309;
			return false;
		}
		if (!iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (dateTime < iLBOperationalActivityBase._0024FCe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024gCe())
		{
			_1 = 7311;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024yTD(int _1, int _1, out int _1)
	{
		if (!_0024aLc(_1, _1))
		{
			_1 = 7308;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			_1 = 7308;
			return false;
		}
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value);
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			_1 = 7309;
			return false;
		}
		if (iLBOperationalActivityBase != null)
		{
			if (!iLBOperationalActivityBase._0024LCe())
			{
				_1 = 6955;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase._0024FCe();
			DateTime dateTime2 = m_compBasicBase._0024Jpd();
			if (configDataUnrealSeaInfo.DaysSinceFuncOpen == 0)
			{
				if (dateTime2 < dateTime)
				{
					_1 = 7310;
					return false;
				}
			}
			else
			{
				DateTime dateTime3 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
				DateTime dateTime4 = m_compBasicBase._0024fDD(dateTime3);
				if (dateTime2 < dateTime4)
				{
					_1 = 7310;
					return false;
				}
			}
			if (dateTime2 > iLBOperationalActivityBase._0024gCe())
			{
				_1 = 7311;
				return false;
			}
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024xTD(item))
				{
					_1 = 7303;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024ALc(int _1)
	{
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_ULRBox, out var _))
		{
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var _))
		{
			return false;
		}
		if (ConfigDataULRBoxInfo.GetULRBoxOfActivityId(_1) == null)
		{
			return false;
		}
		return true;
	}

	public bool _0024YTD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024aLc(_1, _1))
		{
			_1 = 7308;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			_1 = 7308;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hCe(m_compBasicBase._0024Jpd()))
		{
			DateTime dateTime = iLBOperationalActivityBase._0024FCe();
			DateTime dateTime2 = m_compBasicBase._0024Jpd();
			if (configDataUnrealSeaInfo.DaysSinceFuncOpen == 0)
			{
				if (dateTime2 < dateTime)
				{
					_1 = 7310;
					return false;
				}
			}
			else
			{
				DateTime dateTime3 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
				DateTime dateTime4 = m_compBasicBase._0024fDD(dateTime3);
				if (dateTime2 < dateTime4)
				{
					_1 = 7310;
					return false;
				}
			}
		}
		else
		{
			ConfigDataULRBoxInfo uLRBoxOfActivityId = ConfigDataULRBoxInfo.GetULRBoxOfActivityId(_1);
			if (uLRBoxOfActivityId == null)
			{
				_1 = 7318;
				return false;
			}
			int iD = uLRBoxOfActivityId.ID;
			if (!m_compULRBoxBase._0024Rje(iD, _1))
			{
				_1 = 7318;
				return false;
			}
			if (uLRBoxOfActivityId.BoxStory != null && m_compBasicBase._0024Jpd() < uLRBoxOfActivityId.BoxStory.BeginTime)
			{
				_1 = 7321;
				return false;
			}
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024xTD(item))
				{
					_1 = 7303;
					return false;
				}
			}
		}
		return true;
	}

	protected bool _0024bLc(int _1)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value))
		{
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hCe(m_compBasicBase._0024Jpd()))
		{
			return false;
		}
		if (!m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_TianDiCollect, out var _))
		{
			return false;
		}
		return true;
	}

	public bool _0024zTD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024aLc(_1, _1))
		{
			_1 = 7308;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			_1 = 7308;
			return false;
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024xTD(item))
				{
					_1 = 7303;
					return false;
				}
			}
		}
		return true;
	}

	public IEnumerable<int> _0024ZTD(int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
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
			if (m_compBattleBase._0024ufd(battleAchievementId))
			{
				list.Add(battleAchievementId);
			}
		}
		return list;
	}

	public void _0024auD(int _1, int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_UnrealSea, _1, _1, configDataUnrealSeaLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_UnrealSea, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024AuD(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (_1)
		{
			if (m_dcBase._0024rdE().Contains(_1))
			{
				m_compBasicBase._0024deD(-configDataUnrealSeaLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: true, _1.ToString());
				m_compBasicBase._0024CeD(configDataUnrealSeaLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
				if (_1 != null)
				{
					foreach (int item in _1)
					{
						m_compCharBase._0024chD(item, configDataUnrealSeaLevelInfo.CharExp, GameFunctionType.GameFunctionType_UnrealSeaBattle);
					}
				}
			}
			else
			{
				m_dcBase._0024QdE(_1);
				m_compBasicBase._0024deD(-configDataUnrealSeaLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: true, _1.ToString());
				m_compBasicBase._0024CeD(configDataUnrealSeaLevelInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
				if (_1 != null)
				{
					foreach (int item2 in _1)
					{
						m_compCharBase._0024chD(item2, configDataUnrealSeaLevelInfo.FirstCharExp, GameFunctionType.GameFunctionType_UnrealSeaBattle);
					}
				}
			}
			if (_1 != null)
			{
				foreach (int item3 in _1)
				{
					m_compBattleBase._0024Ufd(item3);
				}
				_0024lPB("{0} unreal sea complete {1} achievement ids: {2}", m_compBasicBase._0024PeD(), _1, _1.ToString('|'));
			}
			int iD = configDataUnrealSeaLevelInfo.Belong.Belong.ID;
			if (_0024xTD(iD))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, iD);
				m_compPipeBase._0024AnD(gameEventDefault);
			}
			GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.UnrealSeaBattleLevelCompelte, _1);
			m_compPipeBase._0024AnD(gameEventDefault2);
			if (_1 != null)
			{
				m_compBattleBase._0024aFd(BattleType.BattleType_UnrealSea, _1, _1);
			}
		}
		else
		{
			m_compBasicBase._0024deD(-configDataUnrealSeaLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: true, _1.ToString());
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_Battle, _1, _1 ? 2 : 3);
		if (_1 != null)
		{
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_UnrealSea, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
		}
		m_compBattleBase._0024nfd();
	}

	public void _0024buD(int _1)
	{
		if (!m_dcBase._0024pdE().Contains(_1))
		{
			m_dcBase._0024OdE(_1);
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1);
			m_compBasicBase._0024CeD(configDataUnrealSeaDialogSectionInfo.PlayerExpReward, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
			int iD = configDataUnrealSeaDialogSectionInfo.Belong.ID;
			if (_0024xTD(iD))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, configDataUnrealSeaDialogSectionInfo.Belong.ID);
				m_compPipeBase._0024AnD(gameEventDefault);
			}
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_Dialog, _1, 2);
	}

	public void _0024BuD(int _1)
	{
		if (!m_dcBase._0024qdE().Contains(_1))
		{
			m_dcBase._0024PdE(_1);
			ConfigDataUnrealSeaTreasureBoxSectionInfo configDataUnrealSeaTreasureBoxSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaTreasureBoxSectionInfo(_1);
			int iD = configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID;
			if (_0024xTD(iD))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID);
				m_compPipeBase._0024AnD(gameEventDefault);
			}
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_TreasureBox, _1, 2);
	}

	public bool _0024cuD(int _1)
	{
		return m_dcBase._0024sdE().Contains(_1);
	}

	public void _0024CuD(int _1)
	{
		m_dcBase._0024RdE(_1);
	}

	public int _0024duD(int _1)
	{
		int num = 0;
		foreach (int item in m_dcBase._0024rdE())
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(item);
			if (configDataUnrealSeaLevelInfo == null || !_0024aLc(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID))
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
				if (m_compBattleBase._0024ufd(battleAchievementId))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024DuD(int _1, int _1, out int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo == null)
		{
			_1 = 7301;
			return false;
		}
		if (!_0024yTD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
		{
			return false;
		}
		if (m_compOperationalActivityBase._0024eTD(_1) == null)
		{
			_1 = 7309;
			return false;
		}
		if (!_0024WTD(_1))
		{
			_1 = 7312;
			return false;
		}
		if (!configDataUnrealSeaLevelInfo.LoopStage)
		{
			_1 = 7313;
			return false;
		}
		if (configDataUnrealSeaLevelInfo.ItemId != 0 && !m_compBagBase._0024ycD(ItemType.ItemType_Item, configDataUnrealSeaLevelInfo.ItemId, 1))
		{
			_1 = 7314;
			return false;
		}
		int num = Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
		if (!m_compBasicBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024euD(int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo.ItemId != 0)
		{
			m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataUnrealSeaLevelInfo.ItemId, 1, GameFunctionType.GameFunctionType_UnrealSeaBattle);
		}
		m_compBasicBase._0024deD(-configDataUnrealSeaLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: false, _1.ToString());
		m_compBasicBase._0024CeD(configDataUnrealSeaLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
	}

	public Dictionary<LineSectionInfo, bool> _0024guD(int _1)
	{
		Dictionary<LineSectionInfo, bool> dictionary = new Dictionary<LineSectionInfo, bool>();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null || !configDataUnrealSeaInfo.IsLineModeSupport())
		{
			return dictionary;
		}
		foreach (LineSectionInfo allLineSection in configDataUnrealSeaInfo.GetAllLineSections())
		{
			bool value = false;
			if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
			{
				value = m_dcBase._0024pdE().Contains(allLineSection.SectionId);
			}
			else if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(allLineSection.SectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					value = _0024WTD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
				}
			}
			dictionary.set_Item(allLineSection, value);
		}
		return dictionary;
	}

	public bool _0024GuD(UnrealSeaLineSectionType _1, int _1)
	{
		switch (_1)
		{
		case UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog:
			return m_dcBase._0024pdE().Contains(_1);
		case UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle:
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				return _0024WTD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
			}
			break;
		}
		}
		return false;
	}

	public bool _0024Sje(int _1, out int _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null)
		{
			_1 = 7309;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataUnrealSeaSetting.ActivityID);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(dateTime))
		{
			_1 = 7309;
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
						m_dcBase._0024OdE(allLineSection.SectionId);
					}
					else if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
					{
						_0024fLc(allLineSection.SectionId);
					}
				}
			}
			else
			{
				if (configDataUnrealSeaInfo.BattleSectionId > 0)
				{
					_0024fLc(configDataUnrealSeaInfo.BattleSectionId);
				}
				if (configDataUnrealSeaInfo.DialogSectionId > 0)
				{
					m_dcBase._0024OdE(configDataUnrealSeaInfo.DialogSectionId);
				}
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024BLc(int _1, int _1, out int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo == null)
		{
			_1 = 7301;
			return false;
		}
		if (_0024ALc(_1))
		{
			if (!_0024YTD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
			{
				return false;
			}
			if (configDataUnrealSeaLevelInfo.LoopStage)
			{
				_1 = 7319;
				return false;
			}
			if (configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Challlenge)
			{
				_1 = 7319;
				return false;
			}
		}
		else if (_0024bLc(_1))
		{
			if (!_0024zTD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
			{
				return false;
			}
			if (configDataUnrealSeaLevelInfo.LoopStage)
			{
				_1 = 7320;
				return false;
			}
			if (configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Challlenge)
			{
				_1 = 7320;
				return false;
			}
		}
		else if (!_0024yTD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
		{
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataUnrealSeaLevelInfo.Belong.Belong.UnlockCond, out _1))
		{
			return false;
		}
		if (configDataUnrealSeaLevelInfo.PreLevel != null && !_0024WTD(configDataUnrealSeaLevelInfo.PreLevel.ID))
		{
			_1 = 7302;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaLevelInfo.Belong.Belong.ID);
		if (configDataUnrealSeaInfo.IsLineModeSupport() && configDataUnrealSeaLevelInfo.PreLevel == null)
		{
			int iD = configDataUnrealSeaLevelInfo.Belong.ID;
			if (_0024dLc(configDataUnrealSeaInfo.ID, UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle, iD))
			{
				_1 = 7303;
				return false;
			}
		}
		int num = Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
		if (!m_dcBase._0024rdE().Contains(_1))
		{
			num = configDataUnrealSeaLevelInfo.FirstEnergySuccess;
		}
		if (!m_compBasicBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024cLc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hCe(m_compBasicBase._0024Jpd()))
		{
			return false;
		}
		if (_0024ALc(_1))
		{
			return true;
		}
		if (_0024bLc(_1))
		{
			return true;
		}
		return false;
	}

	protected bool _0024CLc(int _1, int _1, out int _1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1);
		if (configDataUnrealSeaDialogSectionInfo == null)
		{
			_1 = 7304;
			return false;
		}
		if (_0024ALc(_1))
		{
			if (!_0024YTD(_1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out _1))
			{
				return false;
			}
		}
		else if (_0024bLc(_1))
		{
			if (!_0024zTD(_1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out _1))
			{
				return false;
			}
		}
		else if (!_0024yTD(_1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out _1))
		{
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataUnrealSeaDialogSectionInfo.Belong.UnlockCond, out _1))
		{
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaDialogSectionInfo.Belong.ID);
		if (configDataUnrealSeaInfo.IsLineModeSupport() && _0024dLc(configDataUnrealSeaInfo.ID, UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog, _1))
		{
			_1 = 7303;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024dLc(int _1, UnrealSeaLineSectionType _1, int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null || !configDataUnrealSeaInfo.IsLineModeSupport())
		{
			return false;
		}
		Dictionary<LineSectionInfo, bool> dictionary = _0024guD(configDataUnrealSeaInfo.ID);
		foreach (LineSectionInfo allLineSection in configDataUnrealSeaInfo.GetAllLineSections())
		{
			bool value = false;
			if (!dictionary.TryGetValue(allLineSection, out value))
			{
				return true;
			}
			if (allLineSection.SectionType == _1 && allLineSection.SectionId == _1)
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

	protected bool _0024DLc(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_UnrealSea, out _1))
		{
			return false;
		}
		ConfigDataUnrealSeaTreasureBoxSectionInfo configDataUnrealSeaTreasureBoxSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaTreasureBoxSectionInfo(_1);
		if (configDataUnrealSeaTreasureBoxSectionInfo == null)
		{
			_1 = 7315;
			return false;
		}
		if (!_0024yTD(_1, configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID, out _1))
		{
			return false;
		}
		if (m_compOperationalActivityBase._0024eTD(_1) == null)
		{
			_1 = 7309;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataUnrealSeaTreasureBoxSectionInfo.Belong.UnlockCond, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID).IsLineModeSupport())
		{
			_1 = 7316;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024eLc(int _1, int _1)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value))
		{
			return false;
		}
		if (value.RewardStartID <= _1)
		{
			return _1 <= value.RewardEndID;
		}
		return false;
	}

	protected bool _0024ELc(int _1, int _1, out int _1)
	{
		if (!_0024eLc(_1, _1))
		{
			_1 = 7305;
			return false;
		}
		ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(_1);
		if (configDataUnrealSeaStarRewardInfo == null)
		{
			_1 = 7305;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7309;
			return false;
		}
		if (!iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6955;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024GCe())
		{
			_1 = 7311;
			return false;
		}
		if (m_dcBase._0024sdE().Contains(_1))
		{
			_1 = 7307;
			return false;
		}
		if (_0024duD(_1) < configDataUnrealSeaStarRewardInfo.StarCount)
		{
			_1 = 7306;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024fLc(int _1)
	{
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
		{
			m_dcBase._0024QdE(configDataUnrealSeaLevelInfo.ID);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					m_compBattleBase._0024Ufd(battleAchievementId);
				}
			}
		}
	}

	public bool _0024EuD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(_1);
		if (configDataUnrealSeaAnniversaryNewsInfo == null)
		{
			_1 = 7322;
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value))
		{
			_1 = 7308;
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (m_compOperationalActivityBase._0024ETD(_1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			_1 = 7309;
			return false;
		}
		if (!value.IsAnniversarySupport())
		{
			_1 = 7322;
			return false;
		}
		if (!value.AnniversaryExt.NewsIds.Contains(_1))
		{
			_1 = 7322;
			return false;
		}
		if (m_dcBase._0024SdE().ContainsKey(_1))
		{
			_1 = 7323;
			return false;
		}
		if (configDataUnrealSeaAnniversaryNewsInfo.UnlockLevelId > 0 && !_0024xTD(configDataUnrealSeaAnniversaryNewsInfo.UnlockLevelId))
		{
			_1 = 7317;
			return false;
		}
		return true;
	}

	protected void _0024FLc(int _1)
	{
		m_dcBase._0024tdE(_1);
	}

	public bool _0024fuD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(_1) == null)
		{
			_1 = 7322;
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value))
		{
			_1 = 7308;
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (m_compOperationalActivityBase._0024ETD(_1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			_1 = 7309;
			return false;
		}
		if (!value.IsAnniversarySupport())
		{
			_1 = 7322;
			return false;
		}
		if (!value.AnniversaryExt.NewsIds.Contains(_1))
		{
			_1 = 7322;
			return false;
		}
		Dictionary<int, bool> dictionary = m_dcBase._0024SdE();
		if (!dictionary.ContainsKey(_1))
		{
			_1 = 7324;
			return false;
		}
		if (dictionary.get_Item(_1))
		{
			_1 = 7327;
			return false;
		}
		return true;
	}

	protected void _0024gLc(int _1)
	{
		m_dcBase._0024TdE(_1);
	}

	public bool _0024FuD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataUnrealSeaAnniversaryActionInfo configDataUnrealSeaAnniversaryActionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryActionInfo(_1);
		if (configDataUnrealSeaAnniversaryActionInfo == null)
		{
			_1 = 7325;
			return false;
		}
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value))
		{
			_1 = 7308;
			return false;
		}
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(value.ID);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(value.ID);
		if (m_compOperationalActivityBase._0024ETD(_1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			_1 = 7309;
			return false;
		}
		if (!value.IsAnniversarySupport())
		{
			_1 = 7325;
			return false;
		}
		if (!value.AnniversaryExt.ActionIds.Contains(_1))
		{
			_1 = 7325;
			return false;
		}
		if (m_dcBase._0024udE().Contains(_1))
		{
			_1 = 7326;
			return false;
		}
		if (configDataUnrealSeaAnniversaryActionInfo.UnlockLevelId > 0 && !_0024xTD(configDataUnrealSeaAnniversaryActionInfo.UnlockLevelId))
		{
			_1 = 7317;
			return false;
		}
		return true;
	}

	protected void _0024GLc(int _1)
	{
		m_dcBase._0024UdE(_1);
	}

	public bool _0024huD(int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (!m_dcBase._0024SdE().TryGetValue(_1, out _1))
		{
			return false;
		}
		_1 = true;
		return true;
	}

	public bool _0024HuD(int _1)
	{
		return m_dcBase._0024udE().Contains(_1);
	}

	public bool _0024iuD(int _1)
	{
		ConfigDataUnrealSeaAnniversaryVoiceInfo configDataUnrealSeaAnniversaryVoiceInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryVoiceInfo(_1);
		if (configDataUnrealSeaAnniversaryVoiceInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaAnniversaryVoiceInfo.UnlockActionId > 0)
		{
			return m_dcBase._0024udE().Contains(configDataUnrealSeaAnniversaryVoiceInfo.UnlockActionId);
		}
		return true;
	}

	private IEnumerable<BattleType> _0024tje()
	{
		return new List<BattleType> { BattleType.BattleType_UnrealSea };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tje
		return this._0024tje();
	}

	private bool _0024Tje(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Tje
		return this._0024Tje(_1, out _1);
	}

	private IEnumerable<int> _0024uje(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uje
		return this._0024uje(_1);
	}

	private BattleBase _0024Uje(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Uje
		return this._0024Uje(_1, _1);
	}

	private void _0024vje(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vje
		this._0024vje(_1);
	}

	private void _0024Vje(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vje
		this._0024Vje(_1, out _1);
	}

	private BattleCamp _0024wje(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wje
		return this._0024wje(_1);
	}

	private bool _0024Wje(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wje
		return this._0024Wje(_1);
	}

	private bool _0024xje(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xje
		return this._0024xje(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Xje(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xje
		this._0024Xje(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024yje(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		int[] array = m_compBattleBase._0024hfd();
		if (array.Length == 0)
		{
			return;
		}
		int num = array[0];
		if (!_0024WTD(num))
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(num);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return;
		}
		foreach (int item in configDataUnrealSeaLevelInfo.Buff)
		{
			_1.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = item,
				SrcType = BufSrcType.UnrealSeaCompleted
			});
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yje
		this._0024yje(_1, ref _1, ref _1, _1);
	}

	private void _0024Yje(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yje
		this._0024Yje(_1, _1, ref _1, ref _1);
	}

	private void _0024zje(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zje
		this._0024zje(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Zje(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zje
		return this._0024Zje(_1);
	}
}
