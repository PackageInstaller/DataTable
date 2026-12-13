using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompGuildBattleBase : GamePlayerCompBase, IGamePlayerCompGuildBattleBase, IGamePlayerComp, IGamePlayerGuildBattleBase, ICustomizedProviderForBattle
{
	protected IGuildBattleDataContainerBase m_dcBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompGuildBase m_compGuildBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IOperateLog m_operateLog;

	public GamePlayerCompGuildBattleBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024kPB();
		m_dcBase = gamePlayerCompOwner._0024uLd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBagBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGuildBase = _0024kPB()._0024ikD<IGamePlayerCompGuildBase>("Guild");
		m_operateLog = gamePlayerCompOwner._0024jkD().GetOperateLog();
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

	public override string GetName()
	{
		return "GuildBattle";
	}

	public int _0024yvD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId);
	}

	public bool _0024YvD(GuildBattleSetDefFormationInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 8127;
			return false;
		}
		if (!_0024cxB(_1.Actors, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024zvD(GuildBattleAttackBattleInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 8134;
			return false;
		}
		return true;
	}

	public void _0024ZvD(int _1, GuildBattleAttackBattleInfo _1)
	{
		m_dcBase._0024nTe(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_GuildBattleAttack, _1, -1, 1);
	}

	public bool _0024aVD(GuildBattleAttackBattleInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 8134;
			return false;
		}
		return true;
	}

	public void _0024AVD(int _1, GuildBattleAttackBattleInfo _1)
	{
		m_dcBase._0024nTe(_1);
		BattleType battleType = BattleType.BattleType_GuildBattleAttack;
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		m_operateLog.OutputFightOperateLog(configDataConfigableConstInt, battleType, BattleControlType.BattleControlType_Manual, BattleResult.Start);
		m_compBattleBase._0024Hfd(battleType, _1.AttackIndexInfo.AttackIdx, _1, 0, configDataConfigableConstInt);
	}

	public void _0024bVD(ulong _1, bool _1, List<int> _1, int _1)
	{
		if (!_1)
		{
			return;
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				m_compBattleBase._0024Ufd(item);
			}
		}
		m_dcBase._0024RTe(_1);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new EnumableGameEvent(GameEventIdDefine.GuildBattleAttackVictory));
	}

	public GuildBattleAttackBattleInfo _0024BVD()
	{
		return m_dcBase._0024NTe();
	}

	public bool _0024cVD(GuildBattlePVEBattleInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.ActorDetailInfos == null)
		{
			_1 = 8153;
			return false;
		}
		int num = _0024gVD(_1.LevelGroupId);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(num);
		if (configDataGuildBattlePveLevelInfo == null)
		{
			_1 = 8157;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGuildBattlePveLevelInfo.BattleSceneID) == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1.LibraryId == 2 && ConfigDataLoader.Instance.GetConfigDataGuildBattlePveHeroInfo(_1.HeroInfoId) == null)
		{
			_1 = 3101;
			return false;
		}
		return true;
	}

	public void _0024CVD(int _1, GuildBattlePVEBattleInfo _1)
	{
		BattleType battleType = ((_1.LibraryId == 2) ? BattleType.BattleType_GuildBattlePveHero : BattleType.BattleType_GuildBattlePveMonster);
		int battleSceneID = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(_1.LevelId).BattleSceneID;
		m_compBattleBase._0024Hfd(battleType, _1.LibraryId, _1, _1.LevelGroupId, _1.LevelId, battleSceneID);
		if (battleType == BattleType.BattleType_GuildBattlePveHero)
		{
			ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(_1.LevelId);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGuildBattlePveLevelInfo.BattleSceneID);
			ConfigDataGuildBattlePveHeroInfo configDataGuildBattlePveHeroInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveHeroInfo(_1.HeroInfoId);
			for (int i = 0; i < _1.ActorDetailInfos.Count; i++)
			{
				PlayerTeamBattleFormationInfo.Item item = _1.ActorDetailInfos.get_Item(i);
				if (item != null && i < configDataGuildBattlePveHeroInfo.HeroData.Count && i < configDataBattleSceneInfo.DefendTeamFormationGrids.Count)
				{
					GuildBattleHeroData guildBattleHeroData = configDataGuildBattlePveHeroInfo.HeroData.get_Item(i);
					item.m_location = new Grid2D(configDataBattleSceneInfo.DefendTeamFormationGrids.get_Item(i).X, configDataBattleSceneInfo.DefendTeamFormationGrids.get_Item(i).Y);
					item.m_actionValue = guildBattleHeroData.ActValue;
					if (i < GuildBattleConst.PVEHeroActorIds.Length)
					{
						item.m_actorId = GuildBattleConst.PVEHeroActorIds[i];
					}
				}
			}
		}
		m_dcBase._0024OTe(_1);
		m_operateLog.OutputFightOperateLog(_1.LevelId, battleType, BattleControlType.BattleControlType_Manual, BattleResult.Start);
	}

	public void _0024dVD(bool _1, int _1, int _1, List<int> _1)
	{
		if (_1)
		{
			m_dcBase._0024RTe(_1);
			if (_1 > 0)
			{
				m_dcBase._0024tTe(_1, _1);
			}
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new EnumableGameEvent(GameEventIdDefine.GuildBattlePVEVictory, (int)m_compBattleBase._0024gfd()));
		}
	}

	public GuildBattlePVEBattleInfo _0024DVD()
	{
		return m_dcBase._0024pTe();
	}

	public void _0024eVD(GuildBattleSetDefFormationInfo _1)
	{
		m_dcBase._0024qTe(_1);
	}

	public GuildBattleSetDefFormationInfo _0024EVD()
	{
		return m_dcBase._0024QTe();
	}

	public int _0024fVD()
	{
		int[] array = m_compBattleBase._0024hfd();
		if (array == null || array.Length < 3)
		{
			return -1;
		}
		return array[2];
	}

	public int _0024FVD()
	{
		int[] array = m_compBattleBase._0024hfd();
		if (array == null || array.Length < 2)
		{
			return -1;
		}
		return array[1];
	}

	public void _0024GVD()
	{
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.GuildBattleUseTeam));
	}

	public bool _0024hVD(int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = _0024gVD(_1);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(_1);
		if (configDataGuildBattlePveLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!m_dcBase._0024sTe(_1))
		{
			_1 = 8166;
			return false;
		}
		if (configDataGuildBattlePveLevelInfo.SweepCoin > m_dcBase._0024rTe())
		{
			_1 = 8167;
			return false;
		}
		_1 = configDataGuildBattlePveLevelInfo.SuccessScore;
		foreach (int item in m_dcBase._0024STe(_1))
		{
			ConfigDataGuildBattlePveAchieveInfo configDataGuildBattlePveAchieveInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveAchieveInfo(item);
			if (configDataGuildBattlePveAchieveInfo != null)
			{
				_1 += configDataGuildBattlePveAchieveInfo.Score;
			}
		}
		_1 = 0;
		return true;
	}

	public virtual void _0024OSd()
	{
		_0024KPB("GuildBattle cancel battle!");
		switch (m_compBattleBase._0024gfd())
		{
		case BattleType.BattleType_GuildBattleAttack:
		{
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024BVD();
			if (guildBattleAttackBattleInfo != null && _0024fVD() == 0)
			{
				_0024bVD(guildBattleAttackBattleInfo.TargetGuildId, _1: false, null, 0);
			}
			break;
		}
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
		{
			GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024DVD();
			if (guildBattlePVEBattleInfo != null)
			{
				_0024dVD(_1: false, 0, guildBattlePVEBattleInfo.LevelId, null);
			}
			break;
		}
		}
	}

	public int _0024gVD(int _1)
	{
		ConfigDataGuildBattlePveLevelGroupInfo configDataGuildBattlePveLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelGroupInfo(_1);
		if (configDataGuildBattlePveLevelGroupInfo == null)
		{
			return -1;
		}
		int num = m_compBasicCtxBase._0024VdD();
		int result = 0;
		foreach (Level2ID level in configDataGuildBattlePveLevelGroupInfo.LevelList)
		{
			if (level.PlayerStartLevel > num)
			{
				break;
			}
			result = level.LevelId;
		}
		return result;
	}

	protected void _0024bxB()
	{
		m_dcBase._0024oTe();
	}

	protected void _0024BxB()
	{
		m_dcBase._0024PTe();
	}

	private bool _0024cxB(List<GuildBattleSetDefFormationActorInfo> _1, out int _1)
	{
		if (_1.Count != ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationTotalCharCountPerFormation))
		{
			_1 = 8129;
			return false;
		}
		int num = _0024yvD();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
		if (configDataBattleSceneInfo == null)
		{
			_1 = 8122;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GuildBattleSetDefFormationActorInfo item in _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item.CharacterId);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			if (item.ActionPositionIndex >= configDataBattleSceneInfo.DefendTeamFormationGrids.Count || item.ActionPositionIndex < 0)
			{
				_1 = 4516;
				return false;
			}
			if (hashSet.Contains(item.CharacterId))
			{
				_1 = 8130;
				return false;
			}
			if (!staticActor.CanSelectSkills(item.SelectActiveSkills, item.SelectPassiveSkills, _1: true, out _1))
			{
				return false;
			}
			hashSet.Add(item.CharacterId);
		}
		_1 = 0;
		return true;
	}

	private IEnumerable<BattleType> _0024Cae()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_GuildBattleAttack,
			BattleType.BattleType_GuildBattlePveHero,
			BattleType.BattleType_GuildBattlePveMonster
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cae
		return this._0024Cae();
	}

	private bool _0024dae(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dae
		return this._0024dae(_1, out _1);
	}

	private IEnumerable<int> _0024Dae(BattleType _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero || _1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			return m_compGuildBase._0024ISd();
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dae
		return this._0024Dae(_1);
	}

	private BattleBase _0024eae(BattleType _1, IPropertiesCalculaterPool _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero)
		{
			return new Battle4GuildBattle(_1, _1);
		}
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eae
		return this._0024eae(_1, _1);
	}

	private void _0024Eae(BattleType _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero || _1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			_0024OSd();
		}
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eae
		this._0024Eae(_1);
	}

	private void _0024fae(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fae
		this._0024fae(_1, out _1);
	}

	private BattleCamp _0024Fae(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fae
		return this._0024Fae(_1);
	}

	private bool _0024gae(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gae
		return this._0024gae(_1);
	}

	private bool _0024Gae(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gae
		return this._0024Gae(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024hae(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		if (_1 != BattleType.BattleType_GuildBattleAttack)
		{
			return;
		}
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024BVD();
		if (guildBattleAttackBattleInfo == null || guildBattleAttackBattleInfo.AttackIndexInfo == null)
		{
			return;
		}
		for (int i = 0; i < guildBattleAttackBattleInfo.AttackIndexInfo.AttackCrystalLostHpPercentList.Count; i++)
		{
			ConfigDataGuildBattleHPInheritInfo configDataGuildBattleHPInheritInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleHPInheritInfo(i + 1);
			if (configDataGuildBattleHPInheritInfo != null)
			{
				int value = 10000 - guildBattleAttackBattleInfo.AttackIndexInfo.AttackCrystalLostHpPercentList.get_Item(i);
				_1.Add(configDataGuildBattleHPInheritInfo.ActorId, value);
			}
		}
		string text = guildBattleAttackBattleInfo.AttackIndexInfo.AttackCrystalLostHpPercentList.ToString(',');
		_0024lPB("GetHpInheritInfoActorIdDic AttackCrystalLostHpPercentList:{0}", text);
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hae
		this._0024hae(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Hae(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 != BattleType.BattleType_GuildBattlePveHero)
		{
			return;
		}
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024DVD();
		if (guildBattlePVEBattleInfo == null)
		{
			return;
		}
		foreach (int envBufId in guildBattlePVEBattleInfo.EnvBufIds)
		{
			_1.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = envBufId,
				SrcType = BufSrcType.GuildBattlePVEHero
			});
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hae
		this._0024Hae(_1, ref _1, ref _1, _1);
	}

	private void _0024iae(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iae
		this._0024iae(_1, _1, ref _1, ref _1);
	}

	private void _0024Iae(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_GuildBattlePveHero)
		{
			return;
		}
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024DVD();
		if (guildBattlePVEBattleInfo != null)
		{
			ConfigDataGuildBattlePveHeroInfo configDataGuildBattlePveHeroInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveHeroInfo(guildBattlePVEBattleInfo.HeroInfoId);
			if (configDataGuildBattlePveHeroInfo != null && configDataGuildBattlePveHeroInfo.BattleAssistId > 0)
			{
				_1.Add(configDataGuildBattlePveHeroInfo.BattleAssistId);
			}
		}
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Iae
		this._0024Iae(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024jae(BattleType _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_GuildBattleAttack:
		{
			List<int> list2 = new List<int>();
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024BVD();
			if (guildBattleAttackBattleInfo != null)
			{
				if (guildBattleAttackBattleInfo.FormationInfo != null && guildBattleAttackBattleInfo.FormationInfo.SimpleInfo != null)
				{
					list2.AddRange(GuildBattleHelper._0024sIb(guildBattleAttackBattleInfo.FormationInfo.SimpleInfo.CharacterIds));
				}
				list2.AddRange(guildBattleAttackBattleInfo.TalentTriggers);
			}
			return list2;
		}
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
		{
			List<int> list = new List<int>();
			GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024DVD();
			if (guildBattlePVEBattleInfo != null)
			{
				list.AddRange(guildBattlePVEBattleInfo.TalentTriggers);
			}
			return list;
		}
		default:
			return EnumerableEmptyRefs.EmptyInts;
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jae
		return this._0024jae(_1);
	}
}
