using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Google.Protobuf.Collections;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCloudGalleryBase : GamePlayerCompBase, IGamePlayerCompCloudGalleryBase, IGamePlayerComp, IGamePlayerCloudGalleryBase, ICustomizedProviderForBattle
{
	private ICloudGalleryDataContainerBase _0024rhb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompCloudGalleryBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "CloudGallery";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024rhb = _0024kPB()._0024kmd();
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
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

	public bool _0024xJD(int _1, out int _1)
	{
		if (!ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.TryGetValue(_1, out var _))
		{
			_1 = 14830;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (dateTime < iLBOperationalActivityBase._0024FCe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024gCe())
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024XJD(int _1, out int _1)
	{
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(_1);
		if (configDataCloudGalleryEntryInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024xJD(configDataCloudGalleryEntryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024rhb._0024oPe(_1) == 0)
		{
			_1 = 14835;
			return false;
		}
		return true;
	}

	public bool _0024yJD(int _1, out int _1)
	{
		ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(_1);
		if (configDataCloudGalleryDifficultyInfo == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryDifficultyInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!entryInfo.DifficultyIdList.Contains(_1))
		{
			_1 = 14832;
			return false;
		}
		if (!_0024xJD(entryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024rhb._0024oPe(entryInfo.ID) != 0)
		{
			_1 = 14836;
			return false;
		}
		return true;
	}

	public bool _0024YJD(int _1, out int _1)
	{
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(_1);
		if (configDataCloudGalleryLevelInfo == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024xJD(entryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024AkD(entryInfo.ID, out var _2))
		{
			if (_2 != _1)
			{
				_1 = 14831;
				return false;
			}
			if (!m_compBasicCtxBase._0024bDD(configDataCloudGalleryLevelInfo.EnergyCost))
			{
				_1 = 2005;
				return false;
			}
			IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
			if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
			{
				_1 = 8946;
				return false;
			}
			return true;
		}
		_1 = 14835;
		return false;
	}

	public bool _0024zJD(int _1, out int _1)
	{
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(_1);
		if (configDataCloudGalleryScoreRewardInfo == null)
		{
			_1 = -111;
			return false;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryScoreRewardInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024xJD(entryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024rhb._0024qPe(entryInfo.ID) < configDataCloudGalleryScoreRewardInfo.Score || !_0024jPB(configDataCloudGalleryScoreRewardInfo.UnlockConditions))
		{
			_1 = 14834;
			return false;
		}
		int item = _0024rhb._0024pPe(entryInfo.ID);
		int num = entryInfo.ScoreRewardIdList.IndexOf(item);
		int num2 = entryInfo.ScoreRewardIdList.IndexOf(_1);
		if (num >= num2)
		{
			_1 = 14833;
			return false;
		}
		return true;
	}

	public int _0024ZJD(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(_1)?.CharacterUseCountLimit ?? 0;
	}

	public IDictionary<int, int> _0024akD(int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CloudGalleryLevelInfo item in _0024rhb._0024mPe(_1))
		{
			foreach (int completeCharId in item.CompleteCharIdList)
			{
				if (dictionary.ContainsKey(completeCharId))
				{
					dictionary.get_Item(completeCharId)++;
				}
				else
				{
					dictionary.set_Item(completeCharId, 1);
				}
			}
		}
		return dictionary;
	}

	public bool _0024AkD(int _1, out int _1)
	{
		foreach (CloudGalleryLevelInfo item in _0024rhb._0024mPe(_1))
		{
			if (item.ObtainedScore == 0 && item.CompleteCharIdList.Count == 0)
			{
				_1 = item.LevelId;
				return true;
			}
		}
		_1 = 0;
		return false;
	}

	public void _0024bkD(int _1)
	{
		_0024rhb._0024KPe(_1);
	}

	protected void _0024gPB(int _1)
	{
		_0024rhb._0024lPe(_1);
	}

	protected void _0024GPB(int _1, List<CloudGalleryLevelInfo> _1)
	{
		int iD = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(_1).GetEntryInfo().ID;
		_0024rhb._0024kPe(iD);
		_0024rhb._0024LPe(iD, _1, _1);
	}

	protected void _0024hPB(int _1)
	{
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_CloudGallery, _1, configDataCloudGalleryLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_CloudGallery, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024HPB(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1, out int _1)
	{
		_1 = 0;
		int num = 0;
		int num2 = 0;
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(_1);
		int iD = configDataCloudGalleryLevelInfo.GetEntryInfo().ID;
		foreach (CloudGalleryLevelInfo item in _0024rhb._0024mPe(iD))
		{
			num += item.ObtainedScore;
		}
		bool flag = _1._0024Zeb(m_compBasicCtxBase._0024PeD());
		if (flag)
		{
			int num3 = _0024rhb._0024oPe(iD);
			_1 = _0024IPB(num3, _1);
			CloudGalleryLevelInfo cloudGalleryLevelInfo = _0024rhb._0024MPe(iD, _1);
			if (cloudGalleryLevelInfo == null)
			{
				_0024MPB("CloudGallery::OnCloudGalleryBattleFinish LevelInfo is null, EntryId = {0}, LevelId = {1}", iD, _1);
				return;
			}
			cloudGalleryLevelInfo.ObtainedScore = _1;
			cloudGalleryLevelInfo.CompleteCharIdList.Clear();
			if (_1 != null)
			{
				cloudGalleryLevelInfo.CompleteCharIdList.AddRange(_1);
			}
			_0024rhb._0024nPe(iD, cloudGalleryLevelInfo);
			_0024rhb._0024QPe(iD, _1);
			int energyCost = configDataCloudGalleryLevelInfo.EnergyCost;
			if (energyCost > 0)
			{
				m_compBasicCtxBase._0024deD(-energyCost, GameFunctionType.GameFunctionType_CloudGallery, _1: true, _1.ToString());
			}
			int playerExp = configDataCloudGalleryLevelInfo.PlayerExp;
			if (playerExp > 0)
			{
				m_compBasicCtxBase._0024CeD(playerExp, GameFunctionType.GameFunctionType_CloudGallery, _1.ToString());
			}
			if (_1 != null && _1.Count > 0)
			{
				int characterExp = configDataCloudGalleryLevelInfo.CharacterExp;
				foreach (int item2 in _1)
				{
					m_compCharacterBase._0024chD(item2, characterExp, GameFunctionType.GameFunctionType_CloudGallery);
				}
			}
			if (_0024rhb._0024mPe(iD).LastOrDefault().LevelId == _1)
			{
				_0024rhb._0024NPe(iD, num3);
				_0024gPB(iD);
			}
			m_compBattleBase._0024aFd(BattleType.BattleType_CloudGallery, _1, _1);
		}
		m_compBattleBase._0024nfd();
		num += _1;
		num2 = _0024rhb._0024qPe(iD);
		string text = JsonConvert.SerializeObject(new Dictionary<string, int>
		{
			{ "score", _1 },
			{ "turnscore", num },
			{ "maxscore", num2 }
		});
		m_operateLog.OutputFightOperateLog(_1.m_battleSceneId, BattleType.BattleType_CloudGallery, _1.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, _1, _1, null, null, text);
	}

	protected void _0024iPB(int _1, int _1)
	{
		_0024rhb._0024kPe(_1);
		_0024rhb._0024PPe(_1, _1);
	}

	protected int _0024IPB(int _1, IEnumerable<int> _1)
	{
		int result = 0;
		ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(_1);
		if (configDataCloudGalleryDifficultyInfo == null)
		{
			return result;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryDifficultyInfo.GetEntryInfo();
		if (entryInfo == null || _1 == null)
		{
			return result;
		}
		int basicScore = configDataCloudGalleryDifficultyInfo.BasicScore;
		int scoreUpCharacterAddition = entryInfo.ScoreUpCharacterAddition;
		int scoreAdditionLimit = entryInfo.ScoreAdditionLimit;
		int num = 0;
		RepeatedField<int> scoreUpCharacterIdList = entryInfo.ScoreUpCharacterIdList;
		foreach (int item in _1)
		{
			if (scoreUpCharacterIdList.Contains(item))
			{
				num++;
			}
		}
		return basicScore + Math.Min(scoreUpCharacterAddition * num, scoreAdditionLimit);
	}

	protected bool _0024jPB(List<CloudGalleryCondInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (CloudGalleryCondInfo item in _1)
		{
			if (!_0024JPB(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024JPB(CloudGalleryCondInfo _1)
	{
		if (_1.CondType == CloudGalleryConditionType.CloudGalleryConditionType_CompleteDifficultyRound)
		{
			ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(_1.P1);
			if (configDataCloudGalleryDifficultyInfo == null)
			{
				return false;
			}
			int iD = configDataCloudGalleryDifficultyInfo.GetEntryInfo().ID;
			if (_0024rhb._0024OPe(iD).Contains(_1.P1))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_CloudGallery;
	}

	public bool _0024NFd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024oFd(BattleType _1)
	{
		List<int> list = new List<int>();
		int num = m_compBattleBase._0024Gfd(0);
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(num);
		if (configDataCloudGalleryLevelInfo == null)
		{
			return list;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			return list;
		}
		int num2 = _0024ZJD(entryInfo.ID);
		foreach (KeyValuePair<int, int> item in _0024akD(entryInfo.ID))
		{
			if (item.Value >= num2)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public BattleBase _0024OFd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024pFd(BattleType _1)
	{
	}

	public void _0024PFd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024qFd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024QFd(BattleType _1)
	{
		return false;
	}

	public bool _0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	public void _0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	public void _0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024TFd(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
