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
	private ICloudGalleryDataContainerBase _0024OJb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompCloudGalleryBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024OJb = _0024NrB()._0024pRd();
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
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

	public bool _0024pqD(int p1, out int p2)
	{
		if (!ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.TryGetValue(p1, out var _))
		{
			p2 = 14830;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Mke())
		{
			p2 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (dateTime < iLBOperationalActivityBase._0024Gke())
		{
			p2 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024hke())
		{
			p2 = 6916;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024PqD(int p1, out int p2)
	{
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(p1);
		if (configDataCloudGalleryEntryInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024pqD(configDataCloudGalleryEntryInfo.ActivityId, out p2))
		{
			return false;
		}
		if (_0024OJb._0024xxe(p1) == 0)
		{
			p2 = 14835;
			return false;
		}
		return true;
	}

	public bool _0024qqD(int p1, out int p2)
	{
		ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(p1);
		if (configDataCloudGalleryDifficultyInfo == null)
		{
			p2 = 3101;
			return false;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryDifficultyInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!entryInfo.DifficultyIdList.Contains(p1))
		{
			p2 = 14832;
			return false;
		}
		if (!_0024pqD(entryInfo.ActivityId, out p2))
		{
			return false;
		}
		if (_0024OJb._0024xxe(entryInfo.ID) != 0)
		{
			p2 = 14836;
			return false;
		}
		return true;
	}

	public bool _0024QqD(int p1, out int p2)
	{
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(p1);
		if (configDataCloudGalleryLevelInfo == null)
		{
			p2 = 3101;
			return false;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024pqD(entryInfo.ActivityId, out p2))
		{
			return false;
		}
		if (_0024SqD(entryInfo.ID, out var p3))
		{
			if (p3 != p1)
			{
				p2 = 14831;
				return false;
			}
			if (!m_compBasicCtxBase._0024BJD(configDataCloudGalleryLevelInfo.EnergyCost))
			{
				p2 = 2005;
				return false;
			}
			IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
			if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
			{
				p2 = 8946;
				return false;
			}
			return true;
		}
		p2 = 14835;
		return false;
	}

	public bool _0024rqD(int p1, out int p2)
	{
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(p1);
		if (configDataCloudGalleryScoreRewardInfo == null)
		{
			p2 = -111;
			return false;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryScoreRewardInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024pqD(entryInfo.ActivityId, out p2))
		{
			return false;
		}
		if (_0024OJb._0024zxe(entryInfo.ID) < configDataCloudGalleryScoreRewardInfo.Score || !_0024MrB(configDataCloudGalleryScoreRewardInfo.UnlockConditions))
		{
			p2 = 14834;
			return false;
		}
		int item = _0024OJb._0024yxe(entryInfo.ID);
		int num = entryInfo.ScoreRewardIdList.IndexOf(item);
		int num2 = entryInfo.ScoreRewardIdList.IndexOf(p1);
		if (num >= num2)
		{
			p2 = 14833;
			return false;
		}
		return true;
	}

	public int _0024RqD(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(p1)?.CharacterUseCountLimit ?? 0;
	}

	public IDictionary<int, int> _0024sqD(int p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CloudGalleryLevelInfo item in _0024OJb._0024vxe(p1))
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

	public bool _0024SqD(int p1, out int p2)
	{
		foreach (CloudGalleryLevelInfo item in _0024OJb._0024vxe(p1))
		{
			if (item.ObtainedScore == 0 && item.CompleteCharIdList.Count == 0)
			{
				p2 = item.LevelId;
				return true;
			}
		}
		p2 = 0;
		return false;
	}

	public void _0024tqD(int p1)
	{
		_0024OJb._0024Txe(p1);
	}

	protected void _0024JrB(int p1)
	{
		_0024OJb._0024uxe(p1);
	}

	protected void _0024krB(int p1, List<CloudGalleryLevelInfo> p2)
	{
		int iD = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(p1).GetEntryInfo().ID;
		_0024OJb._0024txe(iD);
		_0024OJb._0024Uxe(iD, p1, p2);
	}

	protected void _0024KrB(int p1)
	{
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_CloudGallery, p1, configDataCloudGalleryLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_CloudGallery, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024lrB(int p1, BattleRecord p2, BattleStatisticsInfo p3, List<int> p4, out int p5)
	{
		p5 = 0;
		int num = 0;
		int num2 = 0;
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(p1);
		int iD = configDataCloudGalleryLevelInfo.GetEntryInfo().ID;
		foreach (CloudGalleryLevelInfo item in _0024OJb._0024vxe(iD))
		{
			num += item.ObtainedScore;
		}
		bool flag = p2._0024hfb(m_compBasicCtxBase._0024qkD());
		if (flag)
		{
			int num3 = _0024OJb._0024xxe(iD);
			p5 = _0024mrB(num3, p4);
			CloudGalleryLevelInfo cloudGalleryLevelInfo = _0024OJb._0024Vxe(iD, p1);
			if (cloudGalleryLevelInfo == null)
			{
				_0024qrB("CloudGallery::OnCloudGalleryBattleFinish LevelInfo is null, EntryId = {0}, LevelId = {1}", iD, p1);
				return;
			}
			cloudGalleryLevelInfo.ObtainedScore = p5;
			cloudGalleryLevelInfo.CompleteCharIdList.Clear();
			if (p4 != null)
			{
				cloudGalleryLevelInfo.CompleteCharIdList.AddRange(p4);
			}
			_0024OJb._0024wxe(iD, cloudGalleryLevelInfo);
			_0024OJb._0024Zxe(iD, p5);
			int energyCost = configDataCloudGalleryLevelInfo.EnergyCost;
			if (energyCost > 0)
			{
				m_compBasicCtxBase._0024DkD(-energyCost, GameFunctionType.GameFunctionType_CloudGallery, p3: true, p1.ToString());
			}
			int playerExp = configDataCloudGalleryLevelInfo.PlayerExp;
			if (playerExp > 0)
			{
				m_compBasicCtxBase._0024dkD(playerExp, GameFunctionType.GameFunctionType_CloudGallery, p1.ToString());
			}
			if (p4 != null && p4.Count > 0)
			{
				int characterExp = configDataCloudGalleryLevelInfo.CharacterExp;
				foreach (int item2 in p4)
				{
					m_compCharacterBase._0024unD(item2, characterExp, GameFunctionType.GameFunctionType_CloudGallery);
				}
			}
			if (_0024OJb._0024vxe(iD).LastOrDefault().LevelId == p1)
			{
				_0024OJb._0024Wxe(iD, num3);
				_0024JrB(iD);
			}
			m_compBattleBase._0024Eld(BattleType.BattleType_CloudGallery, p2, p3);
		}
		m_compBattleBase._0024rKd();
		num += p5;
		num2 = _0024OJb._0024zxe(iD);
		string p6 = JsonConvert.SerializeObject(new Dictionary<string, int>
		{
			{ "score", p5 },
			{ "turnscore", num },
			{ "maxscore", num2 }
		});
		m_operateLog.OutputFightOperateLog(p2.m_battleSceneId, BattleType.BattleType_CloudGallery, p2.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, p2, p3, null, null, p6);
	}

	protected void _0024LrB(int p1, int p2)
	{
		_0024OJb._0024txe(p1);
		_0024OJb._0024Yxe(p1, p2);
	}

	protected int _0024mrB(int p1, IEnumerable<int> p2)
	{
		int result = 0;
		ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(p1);
		if (configDataCloudGalleryDifficultyInfo == null)
		{
			return result;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryDifficultyInfo.GetEntryInfo();
		if (entryInfo == null || p2 == null)
		{
			return result;
		}
		int basicScore = configDataCloudGalleryDifficultyInfo.BasicScore;
		int scoreUpCharacterAddition = entryInfo.ScoreUpCharacterAddition;
		int scoreAdditionLimit = entryInfo.ScoreAdditionLimit;
		int num = 0;
		RepeatedField<int> scoreUpCharacterIdList = entryInfo.ScoreUpCharacterIdList;
		foreach (int item in p2)
		{
			if (scoreUpCharacterIdList.Contains(item))
			{
				num++;
			}
		}
		return basicScore + Math.Min(scoreUpCharacterAddition * num, scoreAdditionLimit);
	}

	protected bool _0024MrB(List<CloudGalleryCondInfo> p1)
	{
		if (p1 == null)
		{
			return true;
		}
		foreach (CloudGalleryCondInfo item in p1)
		{
			if (!_0024nrB(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024nrB(CloudGalleryCondInfo p1)
	{
		if (p1.CondType == CloudGalleryConditionType.CloudGalleryConditionType_CompleteDifficultyRound)
		{
			ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(p1.P1);
			if (configDataCloudGalleryDifficultyInfo == null)
			{
				return false;
			}
			int iD = configDataCloudGalleryDifficultyInfo.GetEntryInfo().ID;
			if (_0024OJb._0024Xxe(iD).Contains(p1.P1))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_CloudGallery;
	}

	public bool _0024sld(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Sld(BattleType p1)
	{
		List<int> list = new List<int>();
		int p2 = m_compBattleBase._0024KKd(0);
		ConfigDataCloudGalleryLevelInfo configDataCloudGalleryLevelInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryLevelInfo(p2);
		if (configDataCloudGalleryLevelInfo == null)
		{
			return list;
		}
		ConfigDataCloudGalleryEntryInfo entryInfo = configDataCloudGalleryLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			return list;
		}
		int num = _0024RqD(entryInfo.ID);
		foreach (KeyValuePair<int, int> item in _0024sqD(entryInfo.ID))
		{
			if (item.Value >= num)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public BattleBase _0024tld(BattleType p1, IPropertiesCalculaterPool p2 = null)
	{
		return new Battle4SinglePlayer(p2);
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
		return false;
	}

	public bool _0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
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
		return EnumerableEmptyRefs.EmptyInts;
	}
}
