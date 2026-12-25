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

	public GamePlayerCompGuildBattleBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024NrB();
		m_dcBase = gamePlayerCompOwner._0024zrd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBagBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGuildBase = _0024NrB()._0024aQD<IGamePlayerCompGuildBase>("Guild");
		m_operateLog = gamePlayerCompOwner._0024bQD().GetOperateLog();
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

	public override string GetName()
	{
		return "GuildBattle";
	}

	public int _0024RBe()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId);
	}

	public bool _0024sBe(GuildBattleSetDefFormationInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 8127;
			return false;
		}
		if (!_0024NYB(p1.Actors, out p2))
		{
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024SBe(GuildBattleAttackBattleInfo p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = 8134;
			return false;
		}
		return true;
	}

	public void _0024tBe(int p1, GuildBattleAttackBattleInfo p2)
	{
		m_dcBase._0024wbE(p2);
		m_compBattleBase._0024LKd(BattleType.BattleType_GuildBattleAttack, p1, -1, 1);
	}

	public bool _0024TBe(GuildBattleAttackBattleInfo p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = 8134;
			return false;
		}
		return true;
	}

	public void _0024uBe(int p1, GuildBattleAttackBattleInfo p2)
	{
		m_dcBase._0024wbE(p2);
		BattleType battleType = BattleType.BattleType_GuildBattleAttack;
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_GuildBattleDeployBattleSceneId;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		m_operateLog.OutputFightOperateLog(configDataConfigableConstInt, battleType, BattleControlType.BattleControlType_Manual, BattleResult.Start);
		m_compBattleBase._0024LKd(battleType, p2.AttackIndexInfo.AttackIdx, p1, 0, configDataConfigableConstInt);
	}

	public void _0024UBe(ulong p1, bool p2, List<int> p3, int p4)
	{
		if (!p2)
		{
			return;
		}
		if (p3 != null)
		{
			foreach (int item in p3)
			{
				m_compBattleBase._0024YKd(item);
			}
		}
		m_dcBase._0024ABE(p4);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new EnumableGameEvent(GameEventIdDefine.GuildBattleAttackVictory));
	}

	public GuildBattleAttackBattleInfo _0024vBe()
	{
		return m_dcBase._0024WbE();
	}

	public bool _0024VBe(GuildBattlePVEBattleInfo p1, out int p2)
	{
		p2 = 0;
		if (p1 == null || p1.ActorDetailInfos == null)
		{
			p2 = 8153;
			return false;
		}
		int p3 = _0024ZBe(p1.LevelGroupId);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(p3);
		if (configDataGuildBattlePveLevelInfo == null)
		{
			p2 = 8157;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGuildBattlePveLevelInfo.BattleSceneID) == null)
		{
			p2 = 3101;
			return false;
		}
		if (p1.LibraryId == 2 && ConfigDataLoader.Instance.GetConfigDataGuildBattlePveHeroInfo(p1.HeroInfoId) == null)
		{
			p2 = 3101;
			return false;
		}
		return true;
	}

	public void _0024wBe(int p1, GuildBattlePVEBattleInfo p2)
	{
		BattleType battleType = ((p2.LibraryId == 2) ? BattleType.BattleType_GuildBattlePveHero : BattleType.BattleType_GuildBattlePveMonster);
		int battleSceneID = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(p2.LevelId).BattleSceneID;
		m_compBattleBase._0024LKd(battleType, p2.LibraryId, p1, p2.LevelGroupId, p2.LevelId, battleSceneID);
		if (battleType == BattleType.BattleType_GuildBattlePveHero)
		{
			ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(p2.LevelId);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGuildBattlePveLevelInfo.BattleSceneID);
			ConfigDataGuildBattlePveHeroInfo configDataGuildBattlePveHeroInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveHeroInfo(p2.HeroInfoId);
			for (int i = 0; i < p2.ActorDetailInfos.Count; i++)
			{
				PlayerTeamBattleFormationInfo.Item item = p2.ActorDetailInfos.get_Item(i);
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
		m_dcBase._0024XbE(p2);
		m_operateLog.OutputFightOperateLog(p2.LevelId, battleType, BattleControlType.BattleControlType_Manual, BattleResult.Start);
	}

	public void _0024WBe(bool p1, int p2, int p3, List<int> p4)
	{
		if (p1)
		{
			m_dcBase._0024ABE(p2);
			if (p3 > 0)
			{
				m_dcBase._0024cBE(p3, p4);
			}
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new EnumableGameEvent(GameEventIdDefine.GuildBattlePVEVictory, (int)m_compBattleBase._0024kKd()));
		}
	}

	public GuildBattlePVEBattleInfo _0024xBe()
	{
		return m_dcBase._0024ybE();
	}

	public void _0024XBe(GuildBattleSetDefFormationInfo p1)
	{
		m_dcBase._0024zbE(p1);
	}

	public GuildBattleSetDefFormationInfo _0024yBe()
	{
		return m_dcBase._0024ZbE();
	}

	public int _0024YBe()
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array == null || array.Length < 3)
		{
			return -1;
		}
		return array[2];
	}

	public int _0024zBe()
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array == null || array.Length < 2)
		{
			return -1;
		}
		return array[1];
	}

	public void _0024ace()
	{
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.GuildBattleUseTeam));
	}

	public bool _0024Ace(int p1, out int p2, out int p3, out int p4)
	{
		p4 = 0;
		p3 = _0024ZBe(p1);
		ConfigDataGuildBattlePveLevelInfo configDataGuildBattlePveLevelInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelInfo(p3);
		if (configDataGuildBattlePveLevelInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (!m_dcBase._0024bBE(p3))
		{
			p2 = 8166;
			return false;
		}
		if (configDataGuildBattlePveLevelInfo.SweepCoin > m_dcBase._0024aBE())
		{
			p2 = 8167;
			return false;
		}
		p4 = configDataGuildBattlePveLevelInfo.SuccessScore;
		foreach (int item in m_dcBase._0024BBE(p3))
		{
			ConfigDataGuildBattlePveAchieveInfo configDataGuildBattlePveAchieveInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveAchieveInfo(item);
			if (configDataGuildBattlePveAchieveInfo != null)
			{
				p4 += configDataGuildBattlePveAchieveInfo.Score;
			}
		}
		p2 = 0;
		return true;
	}

	public virtual void _0024vyd()
	{
		_0024orB("GuildBattle cancel battle!");
		switch (m_compBattleBase._0024kKd())
		{
		case BattleType.BattleType_GuildBattleAttack:
		{
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024vBe();
			if (guildBattleAttackBattleInfo != null && _0024YBe() == 0)
			{
				_0024UBe(guildBattleAttackBattleInfo.TargetGuildId, p2: false, null, 0);
			}
			break;
		}
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
		{
			GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024xBe();
			if (guildBattlePVEBattleInfo != null)
			{
				_0024WBe(p1: false, 0, guildBattlePVEBattleInfo.LevelId, null);
			}
			break;
		}
		}
	}

	public int _0024ZBe(int p1)
	{
		ConfigDataGuildBattlePveLevelGroupInfo configDataGuildBattlePveLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveLevelGroupInfo(p1);
		if (configDataGuildBattlePveLevelGroupInfo == null)
		{
			return -1;
		}
		int num = m_compBasicCtxBase._0024wjD();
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

	protected void _0024MYB()
	{
		m_dcBase._0024xbE();
	}

	protected void _0024nYB()
	{
		m_dcBase._0024YbE();
	}

	private bool _0024NYB(List<GuildBattleSetDefFormationActorInfo> p1, out int p2)
	{
		if (p1.Count != ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationTotalCharCountPerFormation))
		{
			p2 = 8129;
			return false;
		}
		int p3 = _0024RBe();
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p3);
		if (configDataBattleSceneInfo == null)
		{
			p2 = 8122;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GuildBattleSetDefFormationActorInfo item in p1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(item.CharacterId);
			if (staticActor == null)
			{
				p2 = 3200;
				return false;
			}
			if (item.ActionPositionIndex >= configDataBattleSceneInfo.DefendTeamFormationGrids.Count || item.ActionPositionIndex < 0)
			{
				p2 = 4516;
				return false;
			}
			if (hashSet.Contains(item.CharacterId))
			{
				p2 = 8130;
				return false;
			}
			if (!staticActor.CanSelectSkills(item.SelectActiveSkills, item.SelectPassiveSkills, p4: true, out p2))
			{
				return false;
			}
			hashSet.Add(item.CharacterId);
		}
		p2 = 0;
		return true;
	}

	private IEnumerable<BattleType> _0024khe()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_GuildBattleAttack,
			BattleType.BattleType_GuildBattlePveHero,
			BattleType.BattleType_GuildBattlePveMonster
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $khe
		return this._0024khe();
	}

	private bool _0024Khe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Khe
		return this._0024Khe(p1, out p2);
	}

	private IEnumerable<int> _0024lhe(BattleType p1)
	{
		if (p1 == BattleType.BattleType_GuildBattleAttack || p1 == BattleType.BattleType_GuildBattlePveHero || p1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			return m_compGuildBase._0024pyd();
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lhe
		return this._0024lhe(p1);
	}

	private BattleBase _0024Lhe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		if (p1 == BattleType.BattleType_GuildBattleAttack || p1 == BattleType.BattleType_GuildBattlePveHero)
		{
			return new Battle4GuildBattle(p1, p2);
		}
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lhe
		return this._0024Lhe(p1, p2);
	}

	private void _0024mhe(BattleType p1)
	{
		if (p1 == BattleType.BattleType_GuildBattleAttack || p1 == BattleType.BattleType_GuildBattlePveHero || p1 == BattleType.BattleType_GuildBattlePveMonster)
		{
			_0024vyd();
		}
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mhe
		this._0024mhe(p1);
	}

	private void _0024Mhe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mhe
		this._0024Mhe(p1, out p2);
	}

	private BattleCamp _0024nhe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nhe
		return this._0024nhe(p1);
	}

	private bool _0024Nhe(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nhe
		return this._0024Nhe(p1);
	}

	private bool _0024ohe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ohe
		return this._0024ohe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024Ohe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		if (p1 != BattleType.BattleType_GuildBattleAttack)
		{
			return;
		}
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024vBe();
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
				p2.Add(configDataGuildBattleHPInheritInfo.ActorId, value);
			}
		}
		string text = guildBattleAttackBattleInfo.AttackIndexInfo.AttackCrystalLostHpPercentList.ToString(',');
		_0024OrB("GetHpInheritInfoActorIdDic AttackCrystalLostHpPercentList:{0}", text);
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ohe
		this._0024Ohe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024phe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		if (p1 != BattleType.BattleType_GuildBattlePveHero)
		{
			return;
		}
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024xBe();
		if (guildBattlePVEBattleInfo == null)
		{
			return;
		}
		foreach (int envBufId in guildBattlePVEBattleInfo.EnvBufIds)
		{
			p2.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = envBufId,
				SrcType = BufSrcType.GuildBattlePVEHero
			});
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $phe
		this._0024phe(p1, ref p2, ref p3, p4);
	}

	private void _0024Phe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Phe
		this._0024Phe(p1, p2, ref p3, ref p4);
	}

	private void _0024qhe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		if (p1 != BattleType.BattleType_GuildBattlePveHero)
		{
			return;
		}
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024xBe();
		if (guildBattlePVEBattleInfo != null)
		{
			ConfigDataGuildBattlePveHeroInfo configDataGuildBattlePveHeroInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveHeroInfo(guildBattlePVEBattleInfo.HeroInfoId);
			if (configDataGuildBattlePveHeroInfo != null && configDataGuildBattlePveHeroInfo.BattleAssistId > 0)
			{
				p4.Add(configDataGuildBattlePveHeroInfo.BattleAssistId);
			}
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qhe
		this._0024qhe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024Qhe(BattleType p1)
	{
		switch (p1)
		{
		case BattleType.BattleType_GuildBattleAttack:
		{
			List<int> list2 = new List<int>();
			GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = _0024vBe();
			if (guildBattleAttackBattleInfo != null)
			{
				if (guildBattleAttackBattleInfo.FormationInfo != null && guildBattleAttackBattleInfo.FormationInfo.SimpleInfo != null)
				{
					list2.AddRange(GuildBattleHelper._0024AJb(guildBattleAttackBattleInfo.FormationInfo.SimpleInfo.CharacterIds));
				}
				list2.AddRange(guildBattleAttackBattleInfo.TalentTriggers);
			}
			return list2;
		}
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
		{
			List<int> list = new List<int>();
			GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = _0024xBe();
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

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qhe
		return this._0024Qhe(p1);
	}
}
