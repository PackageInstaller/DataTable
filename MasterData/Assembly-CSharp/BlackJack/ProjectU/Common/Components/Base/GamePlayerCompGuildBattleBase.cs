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
		IGamePlayerCompOwner gamePlayerCompOwner = _0024fQB();
		m_dcBase = gamePlayerCompOwner._0024xqd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBagBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGuildBase = _0024fQB()._0024ypD<IGamePlayerCompGuildBase>("Guild");
		m_operateLog = gamePlayerCompOwner._0024zpD().GetOperateLog();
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

	public override string GetName()
	{
		return "GuildBattle";
	}

	public int _0024PAe()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId);
	}

	public bool _0024qAe(GuildBattleSetDefFormationInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 8127;
			return false;
		}
		if (!_0024cyB(_1.Actors, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024QAe(GuildBattleAttackBattleInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 8134;
			return false;
		}
		return true;
	}

	public void _0024rAe(int _1, GuildBattleAttackBattleInfo _1)
	{
		m_dcBase._0024haE(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_GuildBattleAttack, _1, -1, 1);
	}

	public bool _0024RAe(GuildBattleAttackBattleInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 8134;
			return false;
		}
		return true;
	}

	public void _0024sAe(int _1, GuildBattleAttackBattleInfo _1)
	{
		m_dcBase._0024haE(_1);
		BattleType battleType = BattleType.BattleType_GuildBattleAttack;
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		m_operateLog.OutputFightOperateLog(configDataConfigableConstInt, battleType, BattleControlType.BattleControlType_Manual, BattleResult.Start);
		m_compBattleBase._0024JJd(battleType, _1.AttackIndexInfo.AttackIdx, _1, 0, configDataConfigableConstInt);
	}

	public void _0024SAe(ulong _1, bool _1, List<int> _1, int _1)
	{
		if (!_1)
		{
			return;
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				m_compBattleBase._0024WJd(item);
			}
		}
		m_dcBase._0024LaE(_1);
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new EnumableGameEvent(GameEventIdDefine.GuildBattleAttackVictory));
	}

	public GuildBattleAttackBattleInfo _0024tAe()
	{
		return m_dcBase._0024HaE();
	}

	public bool _0024TAe(GuildBattlePVEBattleInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.ActorDetailInfos == null)
		{
			_1 = 8153;
			return false;
		}
		int num = _0024XAe(_1.LevelGroupId);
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

	public void _0024uAe(int _1, GuildBattlePVEBattleInfo _1)
	{
		BattleType battleType = ((_1.LibraryId == 2) ? BattleType.BattleType_GuildBattlePveHero : BattleType.BattleType_GuildBattlePveMonster);
		int battleSceneID = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(_1.LevelId).BattleSceneID;
		m_compBattleBase._0024JJd(battleType, _1.LibraryId, _1, _1.LevelGroupId, _1.LevelId, battleSceneID);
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
		m_dcBase._0024IaE(_1);
		m_operateLog.OutputFightOperateLog(_1.LevelId, battleType, BattleControlType.BattleControlType_Manual, BattleResult.Start);
	}

	public void _0024UAe(bool _1, int _1, int _1, List<int> _1)
	{
		if (_1)
		{
			m_dcBase._0024LaE(_1);
			if (_1 > 0)
			{
				m_dcBase._0024naE(_1, _1);
			}
			_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new EnumableGameEvent(GameEventIdDefine.GuildBattlePVEVictory, (int)m_compBattleBase._0024iJd()));
		}
	}

	public GuildBattlePVEBattleInfo _0024vAe()
	{
		return m_dcBase._0024jaE();
	}

	public void _0024VAe(GuildBattleSetDefFormationInfo _1)
	{
		m_dcBase._0024kaE(_1);
	}

	public GuildBattleSetDefFormationInfo _0024wAe()
	{
		return m_dcBase._0024KaE();
	}

	public int _0024WAe()
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array == null || array.Length < 3)
		{
			return -1;
		}
		return array[2];
	}

	public int _0024xAe()
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array == null || array.Length < 2)
		{
			return -1;
		}
		return array[1];
	}

	public void _0024yAe()
	{
		m_compEventPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.GuildBattleUseTeam));
	}

	public bool _0024YAe(int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = _0024XAe(_1);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(_1);
		if (configDataGuildBattlePveLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!m_dcBase._0024maE(_1))
		{
			_1 = 8166;
			return false;
		}
		if (configDataGuildBattlePveLevelInfo.SweepCoin > m_dcBase._0024laE())
		{
			_1 = 8167;
			return false;
		}
		_1 = configDataGuildBattlePveLevelInfo.SuccessScore;
		foreach (int item in m_dcBase._0024MaE(_1))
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

	public virtual void _0024txd()
	{
		_0024FQB("GuildBattle cancel battle!");
		switch (m_compBattleBase._0024iJd())
		{
		case BattleType.BattleType_GuildBattleAttack:
		{
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024tAe();
			if (guildBattleAttackBattleInfo != null && _0024WAe() == 0)
			{
				_0024SAe(guildBattleAttackBattleInfo.TargetGuildId, _1: false, null, 0);
			}
			break;
		}
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
		{
			GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024vAe();
			if (guildBattlePVEBattleInfo != null)
			{
				_0024UAe(_1: false, 0, guildBattlePVEBattleInfo.LevelId, null);
			}
			break;
		}
		}
	}

	public int _0024XAe(int _1)
	{
		ConfigDataGuildBattlePveLevelGroupInfo configDataGuildBattlePveLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelGroupInfo(_1);
		if (configDataGuildBattlePveLevelGroupInfo == null)
		{
			return -1;
		}
		int num = m_compBasicCtxBase._0024uiD();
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

	protected void _0024byB()
	{
		m_dcBase._0024iaE();
	}

	protected void _0024ByB()
	{
		m_dcBase._0024JaE();
	}

	private bool _0024cyB(List<GuildBattleSetDefFormationActorInfo> _1, out int _1)
	{
		if (_1.Count != ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationTotalCharCountPerFormation))
		{
			_1 = 8129;
			return false;
		}
		int num = _0024PAe();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(num);
		if (configDataBattleSceneInfo == null)
		{
			_1 = 8122;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GuildBattleSetDefFormationActorInfo item in _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(item.CharacterId);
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

	private IEnumerable<BattleType> _0024ZFe()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_GuildBattleAttack,
			BattleType.BattleType_GuildBattlePveHero,
			BattleType.BattleType_GuildBattlePveMonster
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZFe
		return this._0024ZFe();
	}

	private bool _0024age(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $age
		return this._0024age(_1, out _1);
	}

	private IEnumerable<int> _0024Age(BattleType _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero || _1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			return m_compGuildBase._0024nxd();
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Age
		return this._0024Age(_1);
	}

	private BattleBase _0024bge(BattleType _1, IPropertiesCalculaterPool _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero)
		{
			return new Battle4GuildBattle(_1, _1);
		}
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bge
		return this._0024bge(_1, _1);
	}

	private void _0024Bge(BattleType _1)
	{
		if (_1 == BattleType.BattleType_GuildBattleAttack || _1 == BattleType.BattleType_GuildBattlePveHero || _1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			_0024txd();
		}
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bge
		this._0024Bge(_1);
	}

	private void _0024cge(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cge
		this._0024cge(_1, out _1);
	}

	private BattleCamp _0024Cge(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cge
		return this._0024Cge(_1);
	}

	private bool _0024dge(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dge
		return this._0024dge(_1);
	}

	private bool _0024Dge(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dge
		return this._0024Dge(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024ege(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		if (_1 != BattleType.BattleType_GuildBattleAttack)
		{
			return;
		}
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024tAe();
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
		_0024gQB("GetHpInheritInfoActorIdDic AttackCrystalLostHpPercentList:{0}", text);
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ege
		this._0024ege(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Ege(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		if (_1 != BattleType.BattleType_GuildBattlePveHero)
		{
			return;
		}
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024vAe();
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

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ege
		this._0024Ege(_1, ref _1, ref _1, _1);
	}

	private void _0024fge(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fge
		this._0024fge(_1, _1, ref _1, ref _1);
	}

	private void _0024Fge(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_GuildBattlePveHero)
		{
			return;
		}
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024vAe();
		if (guildBattlePVEBattleInfo != null)
		{
			ConfigDataGuildBattlePveHeroInfo configDataGuildBattlePveHeroInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveHeroInfo(guildBattlePVEBattleInfo.HeroInfoId);
			if (configDataGuildBattlePveHeroInfo != null && configDataGuildBattlePveHeroInfo.BattleAssistId > 0)
			{
				_1.Add(configDataGuildBattlePveHeroInfo.BattleAssistId);
			}
		}
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fge
		this._0024Fge(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024gge(BattleType _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_GuildBattleAttack:
		{
			List<int> list2 = new List<int>();
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024tAe();
			if (guildBattleAttackBattleInfo != null)
			{
				if (guildBattleAttackBattleInfo.FormationInfo != null && guildBattleAttackBattleInfo.FormationInfo.SimpleInfo != null)
				{
					list2.AddRange(GuildBattleHelper._0024UIb(guildBattleAttackBattleInfo.FormationInfo.SimpleInfo.CharacterIds));
				}
				list2.AddRange(guildBattleAttackBattleInfo.TalentTriggers);
			}
			return list2;
		}
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
		{
			List<int> list = new List<int>();
			GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024vAe();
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

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gge
		return this._0024gge(_1);
	}
}
