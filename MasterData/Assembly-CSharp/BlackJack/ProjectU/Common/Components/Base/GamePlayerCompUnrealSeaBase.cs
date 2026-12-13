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
		m_dcBase = _0024fQB()._0024pqd();
		m_compGameFunBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compULRBoxBase = _0024fQB()._0024ypD<IGamePlayerCompULRBoxBase>("ULRBox");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public bool _0024ozD(int _1)
	{
		return m_dcBase._0024HKE().Contains(_1);
	}

	public bool _0024OzD(int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaInfo.IsLineModeSupport())
		{
			foreach (KeyValuePair<LineSectionInfo, bool> item in _0024XzD(_1))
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
			return _0024ozD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
		}
		if (configDataUnrealSeaInfo.DialogSectionId > 0 && !m_dcBase._0024FKE().Contains(configDataUnrealSeaInfo.DialogSectionId))
		{
			return false;
		}
		if (configDataUnrealSeaInfo.TreasureBoxSectionId > 0 && !m_dcBase._0024GKE().Contains(configDataUnrealSeaInfo.TreasureBoxSectionId))
		{
			return false;
		}
		return true;
	}

	public bool _0024pzD(int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaInfo.IsLineModeSupport())
		{
			foreach (KeyValuePair<LineSectionInfo, bool> item in _0024XzD(_1))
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
				return _0024ozD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
			}
			bool result = true;
			foreach (int tianDiJourneyCompleteLevelId in configDataUnrealSeaBattleSectionInfo.TianDiJourneyCompleteLevelIds)
			{
				if (!_0024ozD(tianDiJourneyCompleteLevelId))
				{
					result = false;
					break;
				}
			}
			return result;
		}
		if (configDataUnrealSeaInfo.DialogSectionId > 0 && !m_dcBase._0024FKE().Contains(configDataUnrealSeaInfo.DialogSectionId))
		{
			return false;
		}
		if (configDataUnrealSeaInfo.TreasureBoxSectionId > 0 && !m_dcBase._0024GKE().Contains(configDataUnrealSeaInfo.TreasureBoxSectionId))
		{
			return false;
		}
		return true;
	}

	private bool _0024Qpc(int _1, int _1)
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

	public bool _0024NzD(int _1, out int _1)
	{
		if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var _))
		{
			_1 = 7309;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7309;
			return false;
		}
		if (!iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		if (dateTime < iLBOperationalActivityBase._0024RIe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024sIe())
		{
			_1 = 7311;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024PzD(int _1, int _1, out int _1)
	{
		if (!_0024Qpc(_1, _1))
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
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
		{
			_1 = 7309;
			return false;
		}
		if (iLBOperationalActivityBase != null)
		{
			if (!iLBOperationalActivityBase._0024XIe())
			{
				_1 = 6955;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase._0024RIe();
			DateTime dateTime2 = m_compBasicBase._0024NTd();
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
				DateTime dateTime4 = m_compBasicBase._0024DID(dateTime3);
				if (dateTime2 < dateTime4)
				{
					_1 = 7310;
					return false;
				}
			}
			if (dateTime2 > iLBOperationalActivityBase._0024sIe())
			{
				_1 = 7311;
				return false;
			}
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024OzD(item))
				{
					_1 = 7303;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024rpc(int _1)
	{
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_ULRBox, out var _))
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

	public bool _0024qzD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024Qpc(_1, _1))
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
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(m_compBasicBase._0024NTd()))
		{
			DateTime dateTime = iLBOperationalActivityBase._0024RIe();
			DateTime dateTime2 = m_compBasicBase._0024NTd();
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
				DateTime dateTime4 = m_compBasicBase._0024DID(dateTime3);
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
			if (!m_compULRBoxBase._0024LPe(iD, _1))
			{
				_1 = 7318;
				return false;
			}
			if (uLRBoxOfActivityId.BoxStory != null && m_compBasicBase._0024NTd() < uLRBoxOfActivityId.BoxStory.BeginTime)
			{
				_1 = 7321;
				return false;
			}
		}
		if (configDataUnrealSeaInfo.PreSection != null)
		{
			foreach (int item in configDataUnrealSeaInfo.PreSection)
			{
				if (item > 0 && !_0024OzD(item))
				{
					_1 = 7303;
					return false;
				}
			}
		}
		return true;
	}

	protected bool _0024Rpc(int _1)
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
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(m_compBasicBase._0024NTd()))
		{
			return false;
		}
		if (!m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_TianDiCollect, out var _))
		{
			return false;
		}
		return true;
	}

	public bool _0024QzD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024Qpc(_1, _1))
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
				if (item > 0 && !_0024OzD(item))
				{
					_1 = 7303;
					return false;
				}
			}
		}
		return true;
	}

	public IEnumerable<int> _0024rzD(int _1)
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
			if (m_compBattleBase._0024wJd(battleAchievementId))
			{
				list.Add(battleAchievementId);
			}
		}
		return list;
	}

	public void _0024RzD(int _1, int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_UnrealSea, _1, _1, configDataUnrealSeaLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_UnrealSea, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024szD(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (_1)
		{
			if (m_dcBase._0024HKE().Contains(_1))
			{
				m_compBasicBase._0024BjD(-configDataUnrealSeaLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: true, _1.ToString());
				m_compBasicBase._0024bjD(configDataUnrealSeaLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
				if (_1 != null)
				{
					foreach (int item in _1)
					{
						m_compCharBase._0024smD(item, configDataUnrealSeaLevelInfo.CharExp, GameFunctionType.GameFunctionType_UnrealSeaBattle);
					}
				}
			}
			else
			{
				m_dcBase._0024hKE(_1);
				m_compBasicBase._0024BjD(-configDataUnrealSeaLevelInfo.FirstEnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: true, _1.ToString());
				m_compBasicBase._0024bjD(configDataUnrealSeaLevelInfo.FirstPlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
				if (_1 != null)
				{
					foreach (int item2 in _1)
					{
						m_compCharBase._0024smD(item2, configDataUnrealSeaLevelInfo.FirstCharExp, GameFunctionType.GameFunctionType_UnrealSeaBattle);
					}
				}
			}
			if (_1 != null)
			{
				foreach (int item3 in _1)
				{
					m_compBattleBase._0024WJd(item3);
				}
				_0024gQB("{0} unreal sea complete {1} achievement ids: {2}", m_compBasicBase._0024ojD(), _1, _1.ToString('|'));
			}
			int iD = configDataUnrealSeaLevelInfo.Belong.Belong.ID;
			if (_0024OzD(iD))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, iD);
				m_compPipeBase._0024QsD(gameEventDefault);
			}
			GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.UnrealSeaBattleLevelCompelte, _1);
			m_compPipeBase._0024QsD(gameEventDefault2);
			if (_1 != null)
			{
				m_compBattleBase._0024Ckd(BattleType.BattleType_UnrealSea, _1, _1);
			}
		}
		else
		{
			m_compBasicBase._0024BjD(-configDataUnrealSeaLevelInfo.EnergyFail, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: true, _1.ToString());
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_Battle, _1, _1 ? 2 : 3);
		if (_1 != null)
		{
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_UnrealSea, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
		}
		m_compBattleBase._0024pJd();
	}

	public void _0024SzD(int _1)
	{
		if (!m_dcBase._0024FKE().Contains(_1))
		{
			m_dcBase._0024fKE(_1);
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1);
			m_compBasicBase._0024bjD(configDataUnrealSeaDialogSectionInfo.PlayerExpReward, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
			int iD = configDataUnrealSeaDialogSectionInfo.Belong.ID;
			if (_0024OzD(iD))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, configDataUnrealSeaDialogSectionInfo.Belong.ID);
				m_compPipeBase._0024QsD(gameEventDefault);
			}
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_Dialog, _1, 2);
	}

	public void _0024tzD(int _1)
	{
		if (!m_dcBase._0024GKE().Contains(_1))
		{
			m_dcBase._0024gKE(_1);
			ConfigDataUnrealSeaTreasureBoxSectionInfo configDataUnrealSeaTreasureBoxSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaTreasureBoxSectionInfo(_1);
			int iD = configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID;
			if (_0024OzD(iD))
			{
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.UnrealSeaSectionComplete, configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID);
				m_compPipeBase._0024QsD(gameEventDefault);
			}
		}
		m_operateLog.OutputActivityUnrealSea(UnrealSeaSectionType.UnrealSeaSectionType_TreasureBox, _1, 2);
	}

	public bool _0024TzD(int _1)
	{
		return m_dcBase._0024IKE().Contains(_1);
	}

	public void _0024uzD(int _1)
	{
		m_dcBase._0024iKE(_1);
	}

	public int _0024UzD(int _1)
	{
		int num = 0;
		foreach (int item in m_dcBase._0024HKE())
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(item);
			if (configDataUnrealSeaLevelInfo == null || !_0024Qpc(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID))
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
				if (m_compBattleBase._0024wJd(battleAchievementId))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024vzD(int _1, int _1, out int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo == null)
		{
			_1 = 7301;
			return false;
		}
		if (!_0024PzD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
		{
			return false;
		}
		if (m_compOperationalActivityBase._0024VYD(_1) == null)
		{
			_1 = 7309;
			return false;
		}
		if (!_0024ozD(_1))
		{
			_1 = 7312;
			return false;
		}
		if (!configDataUnrealSeaLevelInfo.LoopStage)
		{
			_1 = 7313;
			return false;
		}
		if (configDataUnrealSeaLevelInfo.ItemId != 0 && !m_compBagBase._0024WhD(ItemType.ItemType_Item, configDataUnrealSeaLevelInfo.ItemId, 1))
		{
			_1 = 7314;
			return false;
		}
		int num = Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
		if (!m_compBasicBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024VzD(int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo.ItemId != 0)
		{
			m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataUnrealSeaLevelInfo.ItemId, 1, GameFunctionType.GameFunctionType_UnrealSeaBattle);
		}
		m_compBasicBase._0024BjD(-configDataUnrealSeaLevelInfo.EnergySuccess, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1: false, _1.ToString());
		m_compBasicBase._0024bjD(configDataUnrealSeaLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_UnrealSeaBattle, _1.ToString());
	}

	public Dictionary<LineSectionInfo, bool> _0024XzD(int _1)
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
				value = m_dcBase._0024FKE().Contains(allLineSection.SectionId);
			}
			else if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(allLineSection.SectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					value = _0024ozD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
				}
			}
			dictionary.set_Item(allLineSection, value);
		}
		return dictionary;
	}

	public bool _0024yzD(UnrealSeaLineSectionType _1, int _1)
	{
		switch (_1)
		{
		case UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog:
			return m_dcBase._0024FKE().Contains(_1);
		case UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle:
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				return _0024ozD(configDataUnrealSeaBattleSectionInfo.CompleteLevel);
			}
			break;
		}
		}
		return false;
	}

	public bool _0024MPe(int _1, out int _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null)
		{
			_1 = 7309;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataUnrealSeaSetting.ActivityID);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(dateTime))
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
						m_dcBase._0024fKE(allLineSection.SectionId);
					}
					else if (allLineSection.SectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle)
					{
						_0024Vpc(allLineSection.SectionId);
					}
				}
			}
			else
			{
				if (configDataUnrealSeaInfo.BattleSectionId > 0)
				{
					_0024Vpc(configDataUnrealSeaInfo.BattleSectionId);
				}
				if (configDataUnrealSeaInfo.DialogSectionId > 0)
				{
					m_dcBase._0024fKE(configDataUnrealSeaInfo.DialogSectionId);
				}
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024spc(int _1, int _1, out int _1)
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (configDataUnrealSeaLevelInfo == null)
		{
			_1 = 7301;
			return false;
		}
		if (_0024rpc(_1))
		{
			if (!_0024qzD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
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
		else if (_0024Rpc(_1))
		{
			if (!_0024QzD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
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
		else if (!_0024PzD(_1, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out _1))
		{
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataUnrealSeaLevelInfo.Belong.Belong.UnlockCond, out _1))
		{
			return false;
		}
		if (configDataUnrealSeaLevelInfo.PreLevel != null && !_0024ozD(configDataUnrealSeaLevelInfo.PreLevel.ID))
		{
			_1 = 7302;
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaLevelInfo.Belong.Belong.ID);
		if (configDataUnrealSeaInfo.IsLineModeSupport() && configDataUnrealSeaLevelInfo.PreLevel == null)
		{
			int iD = configDataUnrealSeaLevelInfo.Belong.ID;
			if (_0024Tpc(configDataUnrealSeaInfo.ID, UnrealSeaLineSectionType.UnrealSeaLineSectionType_Battle, iD))
			{
				_1 = 7303;
				return false;
			}
		}
		int num = Math.Max(configDataUnrealSeaLevelInfo.EnergySuccess, configDataUnrealSeaLevelInfo.EnergyFail);
		if (!m_dcBase._0024HKE().Contains(_1))
		{
			num = configDataUnrealSeaLevelInfo.FirstEnergySuccess;
		}
		if (!m_compBasicBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024Spc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(m_compBasicBase._0024NTd()))
		{
			return false;
		}
		if (_0024rpc(_1))
		{
			return true;
		}
		if (_0024Rpc(_1))
		{
			return true;
		}
		return false;
	}

	protected bool _0024tpc(int _1, int _1, out int _1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1);
		if (configDataUnrealSeaDialogSectionInfo == null)
		{
			_1 = 7304;
			return false;
		}
		if (_0024rpc(_1))
		{
			if (!_0024qzD(_1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out _1))
			{
				return false;
			}
		}
		else if (_0024Rpc(_1))
		{
			if (!_0024QzD(_1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out _1))
			{
				return false;
			}
		}
		else if (!_0024PzD(_1, configDataUnrealSeaDialogSectionInfo.Belong.ID, out _1))
		{
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataUnrealSeaDialogSectionInfo.Belong.UnlockCond, out _1))
		{
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaDialogSectionInfo.Belong.ID);
		if (configDataUnrealSeaInfo.IsLineModeSupport() && _0024Tpc(configDataUnrealSeaInfo.ID, UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog, _1))
		{
			_1 = 7303;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024Tpc(int _1, UnrealSeaLineSectionType _1, int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null || !configDataUnrealSeaInfo.IsLineModeSupport())
		{
			return false;
		}
		Dictionary<LineSectionInfo, bool> dictionary = _0024XzD(configDataUnrealSeaInfo.ID);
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

	protected bool _0024upc(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_UnrealSea, out _1))
		{
			return false;
		}
		ConfigDataUnrealSeaTreasureBoxSectionInfo configDataUnrealSeaTreasureBoxSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaTreasureBoxSectionInfo(_1);
		if (configDataUnrealSeaTreasureBoxSectionInfo == null)
		{
			_1 = 7315;
			return false;
		}
		if (!_0024PzD(_1, configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID, out _1))
		{
			return false;
		}
		if (m_compOperationalActivityBase._0024VYD(_1) == null)
		{
			_1 = 7309;
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataUnrealSeaTreasureBoxSectionInfo.Belong.UnlockCond, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaTreasureBoxSectionInfo.Belong.ID).IsLineModeSupport())
		{
			_1 = 7316;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024Upc(int _1, int _1)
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

	protected bool _0024vpc(int _1, int _1, out int _1)
	{
		if (!_0024Upc(_1, _1))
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
		DateTime dateTime = m_compBasicBase._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7309;
			return false;
		}
		if (!iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6955;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024SIe())
		{
			_1 = 7311;
			return false;
		}
		if (m_dcBase._0024IKE().Contains(_1))
		{
			_1 = 7307;
			return false;
		}
		if (_0024UzD(_1) < configDataUnrealSeaStarRewardInfo.StarCount)
		{
			_1 = 7306;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024Vpc(int _1)
	{
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
		{
			m_dcBase._0024hKE(configDataUnrealSeaLevelInfo.ID);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					m_compBattleBase._0024WJd(battleAchievementId);
				}
			}
		}
	}

	public bool _0024wzD(int _1, int _1, out int _1)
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
		if (m_compOperationalActivityBase._0024wYD(_1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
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
		if (m_dcBase._0024jKE().ContainsKey(_1))
		{
			_1 = 7323;
			return false;
		}
		if (configDataUnrealSeaAnniversaryNewsInfo.UnlockLevelId > 0 && !_0024OzD(configDataUnrealSeaAnniversaryNewsInfo.UnlockLevelId))
		{
			_1 = 7317;
			return false;
		}
		return true;
	}

	protected void _0024wpc(int _1)
	{
		m_dcBase._0024JKE(_1);
	}

	public bool _0024WzD(int _1, int _1, out int _1)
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
		if (m_compOperationalActivityBase._0024wYD(_1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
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
		Dictionary<int, bool> dictionary = m_dcBase._0024jKE();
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

	protected void _0024Wpc(int _1)
	{
		m_dcBase._0024kKE(_1);
	}

	public bool _0024xzD(int _1, int _1, out int _1)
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
		if (m_compOperationalActivityBase._0024wYD(_1, ActivtyOpenLimitFlag.InOperation) == null && configDataTianDiCollectXunTianJiInfo == null && configDataTianDiCollectGodDemonStoryInfo == null)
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
		if (m_dcBase._0024KKE().Contains(_1))
		{
			_1 = 7326;
			return false;
		}
		if (configDataUnrealSeaAnniversaryActionInfo.UnlockLevelId > 0 && !_0024OzD(configDataUnrealSeaAnniversaryActionInfo.UnlockLevelId))
		{
			_1 = 7317;
			return false;
		}
		return true;
	}

	protected void _0024xpc(int _1)
	{
		m_dcBase._0024lKE(_1);
	}

	public bool _0024YzD(int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (!m_dcBase._0024jKE().TryGetValue(_1, out _1))
		{
			return false;
		}
		_1 = true;
		return true;
	}

	public bool _0024zzD(int _1)
	{
		return m_dcBase._0024KKE().Contains(_1);
	}

	public bool _0024ZzD(int _1)
	{
		ConfigDataUnrealSeaAnniversaryVoiceInfo configDataUnrealSeaAnniversaryVoiceInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryVoiceInfo(_1);
		if (configDataUnrealSeaAnniversaryVoiceInfo == null)
		{
			return false;
		}
		if (configDataUnrealSeaAnniversaryVoiceInfo.UnlockActionId > 0)
		{
			return m_dcBase._0024KKE().Contains(configDataUnrealSeaAnniversaryVoiceInfo.UnlockActionId);
		}
		return true;
	}

	private IEnumerable<BattleType> _0024nPe()
	{
		return new List<BattleType> { BattleType.BattleType_UnrealSea };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nPe
		return this._0024nPe();
	}

	private bool _0024NPe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NPe
		return this._0024NPe(_1, out _1);
	}

	private IEnumerable<int> _0024oPe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oPe
		return this._0024oPe(_1);
	}

	private BattleBase _0024OPe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OPe
		return this._0024OPe(_1, _1);
	}

	private void _0024pPe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pPe
		this._0024pPe(_1);
	}

	private void _0024PPe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PPe
		this._0024PPe(_1, out _1);
	}

	private BattleCamp _0024qPe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qPe
		return this._0024qPe(_1);
	}

	private bool _0024QPe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QPe
		return this._0024QPe(_1);
	}

	private bool _0024rPe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rPe
		return this._0024rPe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024RPe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RPe
		this._0024RPe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024sPe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array.Length == 0)
		{
			return;
		}
		int num = array[0];
		if (!_0024ozD(num))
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

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sPe
		this._0024sPe(_1, ref _1, ref _1, _1);
	}

	private void _0024SPe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SPe
		this._0024SPe(_1, _1, ref _1, ref _1);
	}

	private void _0024tPe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tPe
		this._0024tPe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024TPe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TPe
		return this._0024TPe(_1);
	}
}
