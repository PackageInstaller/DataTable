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
	private ICloudGalleryDataContainerBase _0024rjb;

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
		_0024rjb = _0024fQB()._0024nQd();
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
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

	public bool _0024npD(int _1, out int _1)
	{
		if (!ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.TryGetValue(_1, out var _))
		{
			_1 = 14830;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (dateTime < iLBOperationalActivityBase._0024RIe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024sIe())
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024NpD(int _1, out int _1)
	{
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(_1);
		if (configDataCloudGalleryEntryInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024npD(configDataCloudGalleryEntryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024rjb._0024iwe(_1) == 0)
		{
			_1 = 14835;
			return false;
		}
		return true;
	}

	public bool _0024opD(int _1, out int _1)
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
		if (!_0024npD(entryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024rjb._0024iwe(entryInfo.ID) != 0)
		{
			_1 = 14836;
			return false;
		}
		return true;
	}

	public bool _0024OpD(int _1, out int _1)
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
		if (!_0024npD(entryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024QpD(entryInfo.ID, out var _2))
		{
			if (_2 != _1)
			{
				_1 = 14831;
				return false;
			}
			if (!m_compBasicCtxBase._0024ZiD(configDataCloudGalleryLevelInfo.EnergyCost))
			{
				_1 = 2005;
				return false;
			}
			IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
			if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
			{
				_1 = 8946;
				return false;
			}
			return true;
		}
		_1 = 14835;
		return false;
	}

	public bool _0024ppD(int _1, out int _1)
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
		if (!_0024npD(entryInfo.ActivityId, out _1))
		{
			return false;
		}
		if (_0024rjb._0024kwe(entryInfo.ID) < configDataCloudGalleryScoreRewardInfo.Score || !_0024eQB(configDataCloudGalleryScoreRewardInfo.UnlockConditions))
		{
			_1 = 14834;
			return false;
		}
		int item = _0024rjb._0024jwe(entryInfo.ID);
		int num = entryInfo.ScoreRewardIdList.IndexOf(item);
		int num2 = entryInfo.ScoreRewardIdList.IndexOf(_1);
		if (num >= num2)
		{
			_1 = 14833;
			return false;
		}
		return true;
	}

	public int _0024PpD(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(_1)?.CharacterUseCountLimit ?? 0;
	}

	public IDictionary<int, int> _0024qpD(int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CloudGalleryLevelInfo item in _0024rjb._0024gwe(_1))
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

	public bool _0024QpD(int _1, out int _1)
	{
		foreach (CloudGalleryLevelInfo item in _0024rjb._0024gwe(_1))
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

	public void _0024rpD(int _1)
	{
		_0024rjb._0024Ewe(_1);
	}

	protected void _0024bQB(int _1)
	{
		_0024rjb._0024fwe(_1);
	}

	protected void _0024BQB(int _1, List<CloudGalleryLevelInfo> _1)
	{
		int iD = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(_1).GetEntryInfo().ID;
		_0024rjb._0024ewe(iD);
		_0024rjb._0024Fwe(iD, _1, _1);
	}

	protected void _0024cQB(int _1)
	{
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_CloudGallery, _1, configDataCloudGalleryLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_CloudGallery, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024CQB(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1, out int _1)
	{
		_1 = 0;
		int num = 0;
		int num2 = 0;
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(_1);
		int iD = configDataCloudGalleryLevelInfo.GetEntryInfo().ID;
		foreach (CloudGalleryLevelInfo item in _0024rjb._0024gwe(iD))
		{
			num += item.ObtainedScore;
		}
		bool flag = _1._0024bEb(m_compBasicCtxBase._0024ojD());
		if (flag)
		{
			int num3 = _0024rjb._0024iwe(iD);
			_1 = _0024DQB(num3, _1);
			CloudGalleryLevelInfo cloudGalleryLevelInfo = _0024rjb._0024Gwe(iD, _1);
			if (cloudGalleryLevelInfo == null)
			{
				_0024HQB("CloudGallery::OnCloudGalleryBattleFinish LevelInfo is null, EntryId = {0}, LevelId = {1}", iD, _1);
				return;
			}
			cloudGalleryLevelInfo.ObtainedScore = _1;
			cloudGalleryLevelInfo.CompleteCharIdList.Clear();
			if (_1 != null)
			{
				cloudGalleryLevelInfo.CompleteCharIdList.AddRange(_1);
			}
			_0024rjb._0024hwe(iD, cloudGalleryLevelInfo);
			_0024rjb._0024Kwe(iD, _1);
			int energyCost = configDataCloudGalleryLevelInfo.EnergyCost;
			if (energyCost > 0)
			{
				m_compBasicCtxBase._0024BjD(-energyCost, GameFunctionType.GameFunctionType_CloudGallery, _1: true, _1.ToString());
			}
			int playerExp = configDataCloudGalleryLevelInfo.PlayerExp;
			if (playerExp > 0)
			{
				m_compBasicCtxBase._0024bjD(playerExp, GameFunctionType.GameFunctionType_CloudGallery, _1.ToString());
			}
			if (_1 != null && _1.Count > 0)
			{
				int characterExp = configDataCloudGalleryLevelInfo.CharacterExp;
				foreach (int item2 in _1)
				{
					m_compCharacterBase._0024smD(item2, characterExp, GameFunctionType.GameFunctionType_CloudGallery);
				}
			}
			if (_0024rjb._0024gwe(iD).LastOrDefault().LevelId == _1)
			{
				_0024rjb._0024Hwe(iD, num3);
				_0024bQB(iD);
			}
			m_compBattleBase._0024Ckd(BattleType.BattleType_CloudGallery, _1, _1);
		}
		m_compBattleBase._0024pJd();
		num += _1;
		num2 = _0024rjb._0024kwe(iD);
		string text = JsonConvert.SerializeObject(new Dictionary<string, int>
		{
			{ "score", _1 },
			{ "turnscore", num },
			{ "maxscore", num2 }
		});
		m_operateLog.OutputFightOperateLog(_1.m_battleSceneId, BattleType.BattleType_CloudGallery, _1.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, _1, _1, null, null, text);
	}

	protected void _0024dQB(int _1, int _1)
	{
		_0024rjb._0024ewe(_1);
		_0024rjb._0024Jwe(_1, _1);
	}

	protected int _0024DQB(int _1, IEnumerable<int> _1)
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

	protected bool _0024eQB(List<CloudGalleryCondInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (CloudGalleryCondInfo item in _1)
		{
			if (!_0024EQB(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024EQB(CloudGalleryCondInfo _1)
	{
		if (_1.CondType == CloudGalleryConditionType.CloudGalleryConditionType_CompleteDifficultyRound)
		{
			ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(_1.P1);
			if (configDataCloudGalleryDifficultyInfo == null)
			{
				return false;
			}
			int iD = configDataCloudGalleryDifficultyInfo.GetEntryInfo().ID;
			if (_0024rjb._0024Iwe(iD).Contains(_1.P1))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_CloudGallery;
	}

	public bool _0024qkd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Qkd(BattleType _1)
	{
		List<int> list = new List<int>();
		int num = m_compBattleBase._0024IJd(0);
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
		int num2 = _0024PpD(entryInfo.ID);
		foreach (KeyValuePair<int, int> item in _0024qpD(entryInfo.ID))
		{
			if (item.Value >= num2)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public BattleBase _0024rkd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024Rkd(BattleType _1)
	{
	}

	public void _0024skd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024Skd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024tkd(BattleType _1)
	{
		return false;
	}

	public bool _0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	public void _0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	public void _0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024wkd(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
