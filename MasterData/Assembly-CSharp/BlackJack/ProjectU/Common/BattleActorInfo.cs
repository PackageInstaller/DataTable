using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using JetBrains.Annotations;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class BattleActorInfo
{
	private readonly List<BufFuncType> _0024pBb = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CanGuardAttack,
		BufFuncType.BufFuncType_PassiveGuardAttack
	};

	[CompilerGenerated]
	private bool _0024PBb;

	[CompilerGenerated]
	private int _0024qBb;

	[CompilerGenerated]
	private int _0024QBb;

	[CompilerGenerated]
	private int _0024rBb;

	[CompilerGenerated]
	private int _0024RBb;

	[CompilerGenerated]
	private ConfigDataCharacterInfo _0024sBb;

	[CompilerGenerated]
	private BattleActorChar _0024SBb;

	[CompilerGenerated]
	private BattleTeamType _0024tBb;

	[CompilerGenerated]
	private MoveType _0024TBb;

	[CompilerGenerated]
	private int _0024uBb;

	[CompilerGenerated]
	private ControllerId _0024UBb;

	[CompilerGenerated]
	private ActorSign _0024vBb;

	[CompilerGenerated]
	private string _0024VBb;

	[CompilerGenerated]
	private int _0024wBb;

	[CompilerGenerated]
	private Grid2D _0024WBb;

	[CompilerGenerated]
	private Grid2D _0024xBb;

	[CompilerGenerated]
	private Vector3 _0024XBb;

	[CompilerGenerated]
	private int _0024yBb;

	[CompilerGenerated]
	private int _0024YBb;

	[CompilerGenerated]
	private int _0024zBb;

	[CompilerGenerated]
	private int _0024ZBb;

	[CompilerGenerated]
	private int _0024acb;

	[CompilerGenerated]
	private int _0024Acb;

	[CompilerGenerated]
	private int _0024bcb;

	[CompilerGenerated]
	private int _0024Bcb;

	[CompilerGenerated]
	private int _0024ccb;

	[CompilerGenerated]
	private int _0024Ccb;

	[CompilerGenerated]
	private int _0024dcb;

	[CompilerGenerated]
	private List<Buf> _0024Dcb;

	[CompilerGenerated]
	private ActorSkillNormalAttackBase _0024ecb;

	public List<SkillWrap> PositiveSkills = new List<SkillWrap>();

	public List<SkillWrap> PrePositiveSkills;

	public List<SkillWrap> PassiveSkills = new List<SkillWrap>();

	public int m_tempSkillUseCnt;

	private SkillWrap _0024Ecb;

	private ConfigDataCharacterShowInfo _0024fcb;

	private ConfigDataCharacterShowInfo _0024Fcb;

	private Action<int, SkillTypeEnum, int, bool> _0024gcb;

	private Action<int, SkillTypeEnum, int, int> _0024Gcb;

	public bool IsVisible
	{
		[CompilerGenerated]
		get
		{
			return _0024PBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024PBb = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024qBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024qBb = value;
		}
	}

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024QBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024QBb = value;
		}
	}

	public int WeaponGradeId
	{
		[CompilerGenerated]
		get
		{
			return _0024rBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024rBb = value;
		}
	}

	public int CharacterShowId
	{
		[CompilerGenerated]
		get
		{
			return _0024RBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024RBb = value;
		}
	}

	public ConfigDataCharacterInfo CharacterInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024sBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024sBb = value;
		}
	}

	public ConfigDataCharacterShowInfo CharacterShowInfo
	{
		get
		{
			if (_0024Fcb != null)
			{
				return _0024Fcb;
			}
			return _0024fcb;
		}
	}

	public BattleActorChar BattleActor
	{
		[CompilerGenerated]
		get
		{
			return _0024SBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024SBb = value;
		}
	}

	public BattleTeamType TeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024tBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024tBb = value;
		}
	}

	public MoveType MoveType
	{
		[CompilerGenerated]
		get
		{
			return _0024TBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024TBb = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024uBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024uBb = value;
		}
	}

	public ControllerId ControllerId
	{
		[CompilerGenerated]
		get
		{
			return _0024UBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024UBb = value;
		}
	}

	public ActorSign ActorSign
	{
		[CompilerGenerated]
		get
		{
			return _0024vBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024vBb = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024VBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024VBb = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024wBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024wBb = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024WBb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024WBb = value;
		}
	}

	public Grid2D RawLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024xBb;
		}
		[CompilerGenerated]
		set
		{
			_0024xBb = value;
		}
	}

	public Vector3 Dir
	{
		[CompilerGenerated]
		get
		{
			return _0024XBb;
		}
		[CompilerGenerated]
		internal set
		{
			_0024XBb = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024yBb;
		}
		[CompilerGenerated]
		set
		{
			_0024yBb = value;
		}
	}

	public int MaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024YBb;
		}
		[CompilerGenerated]
		set
		{
			_0024YBb = value;
		}
	}

	public int Shield
	{
		[CompilerGenerated]
		get
		{
			return _0024zBb;
		}
		[CompilerGenerated]
		set
		{
			_0024zBb = value;
		}
	}

	public int MaxShield
	{
		[CompilerGenerated]
		get
		{
			return _0024ZBb;
		}
		[CompilerGenerated]
		set
		{
			_0024ZBb = value;
		}
	}

	public int ShieldLifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024acb;
		}
		[CompilerGenerated]
		set
		{
			_0024acb = value;
		}
	}

	public int PhysicAttackValue
	{
		[CompilerGenerated]
		get
		{
			return _0024Acb;
		}
		[CompilerGenerated]
		set
		{
			_0024Acb = value;
		}
	}

	public int PhysicDefendValue
	{
		[CompilerGenerated]
		get
		{
			return _0024bcb;
		}
		[CompilerGenerated]
		set
		{
			_0024bcb = value;
		}
	}

	public int MagicAttackValue
	{
		[CompilerGenerated]
		get
		{
			return _0024Bcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Bcb = value;
		}
	}

	public int MagicDefendValue
	{
		[CompilerGenerated]
		get
		{
			return _0024ccb;
		}
		[CompilerGenerated]
		set
		{
			_0024ccb = value;
		}
	}

	public int ExtraHpBarCurIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024Ccb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ccb = value;
		}
	}

	public int RiderShi
	{
		[CompilerGenerated]
		get
		{
			return _0024dcb;
		}
		[CompilerGenerated]
		set
		{
			_0024dcb = value;
		}
	}

	public List<Buf> Bufs
	{
		[CompilerGenerated]
		get
		{
			return _0024Dcb;
		}
		[CompilerGenerated]
		set
		{
			_0024Dcb = value;
		}
	}

	public ActorSkillNormalAttackBase NormalSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024ecb;
		}
		[CompilerGenerated]
		private set
		{
			_0024ecb = value;
		}
	}

	public int NormalSkillId
	{
		get
		{
			if (NormalSkill != null)
			{
				return NormalSkill._0024wtC();
			}
			return -1;
		}
	}

	public int TalentPassiveSkillId
	{
		get
		{
			int? num = BattleActor._0024hi();
			if (num.HasValue)
			{
				return num.Value;
			}
			return -1;
		}
	}

	public SkillWrap TempSkillWrap
	{
		get
		{
			m_tempSkillUseCnt = 0;
			BattleActor._0024BIC(out var p, out m_tempSkillUseCnt, out var p2);
			if (p != null && (_0024Ecb == null || _0024Ecb.SkillId != p._0024wtC()))
			{
				_0024Ecb = new SkillWrap(p._0024wtC(), p);
			}
			if (p2 != null && (_0024Ecb == null || _0024Ecb.SkillId != p2._0024wtC()))
			{
				_0024Ecb = new SkillWrap(p2._0024wtC(), p2);
			}
			return _0024Ecb;
		}
	}

	public bool IsNeedExtraAction => BattleActor._0024DGC();

	public bool IsNeedExtraMove => BattleActor._0024eGC();

	public bool IsHaveSkill
	{
		get
		{
			if (TalentPassiveSkillId != 0)
			{
				return true;
			}
			if (PositiveSkills != null && PositiveSkills.Count > 0)
			{
				return true;
			}
			if (PassiveSkills != null && PassiveSkills.Count > 0)
			{
				return true;
			}
			return false;
		}
	}

	public CareerType CareerType => BattleActor._0024ZgC();

	public void _0024QTb(BattleActorChar p1, int p2 = 0)
	{
		BattleActor = p1;
		CharacterId = BattleActor._0024IJC();
		WeaponGradeId = p1._0024NjC();
		CharacterShowId = p1._0024JJC();
		Name = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId).NameStrKey);
		CharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
		if (p2 > 0)
		{
			CharacterShowId = p2;
		}
		if (CharacterShowId == 0)
		{
			CharacterShowId = CharacterInfo.CharacterShowId;
		}
		_0024fcb = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(CharacterShowId);
		_0024Fcb = null;
		_0024RTb(p1: true, ActorSign.ActorSign_Unknow, p3: true);
		bool? p3 = null;
		if (TeamUtility.IsHostCamp(ActorId) && (_0024gub(SceneActorType.Facility) || _0024gub(SceneActorType.GroundBuff)))
		{
			p3 = true;
		}
		_0024gUb(p3);
	}

	public void _0024rTb()
	{
		if (Bufs != null)
		{
			Bufs.Clear();
		}
		if (PositiveSkills != null)
		{
			PositiveSkills.Clear();
		}
		if (PassiveSkills != null)
		{
			PassiveSkills.Clear();
		}
		if (PrePositiveSkills != null)
		{
			PrePositiveSkills.Clear();
		}
		_0024Ecb = null;
	}

	public void _0024RTb(bool p1 = true, ActorSign p2 = ActorSign.ActorSign_Unknow, bool p3 = false, bool p4 = true)
	{
		if (BattleActor == null)
		{
			return;
		}
		ActorId = BattleActor._0024wgC();
		Level = BattleActor._0024WgC();
		ActorSign = ((p2 != ActorSign.ActorSign_Unknow) ? p2 : BattleActor._0024XgC());
		if (p1)
		{
			if (p3)
			{
				Hp = BattleActor._0024WGC();
				Shield = BattleActor._0024wkC();
				RiderShi = ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(BattleActor._0024IJC());
			}
			else
			{
				Hp = BattleActor.GetCurrHp();
				Shield = BattleActor._0024VkC();
				RiderShi = BattleActor._0024AlC();
			}
			MaxHp = BattleActor._0024UGC();
			MaxShield = BattleActor._0024xkC();
			ShieldLifeTime = BattleActor._0024YkC();
		}
		MoveType = BattleActor._0024jI();
		_0024kub(BattleActor._0024LhC());
		foreach (ActorBufBase item2 in BattleActor._0024LhC())
		{
			_0024jub(item2._0024WK(), item2._0024wK(), item2._0024xK(), item2._0024Fl());
		}
		_0024UTb(p4);
		TeamType = BattleActor._0024BGC();
		TeamId = BattleActor._0024bGC();
		ControllerId = BattleActor._0024sKC();
		NormalSkill = BattleActor._0024MJC();
		PositiveSkills.Clear();
		foreach (ActorSkillBase item3 in BattleActor._0024biC())
		{
			int num = item3._0024wtC();
			if (NormalSkill != null && NormalSkill._0024wtC() == num)
			{
				continue;
			}
			if (ConfigDataLoader.Instance.IsHomologySkill(num))
			{
				int parentSkillId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(num);
				int num2 = PositiveSkills.FindIndex((SkillWrap skillWrap3) => skillWrap3.SkillId == parentSkillId);
				SkillWrap skillWrap;
				if (num2 != -1)
				{
					skillWrap = PositiveSkills.get_Item(num2);
				}
				else
				{
					skillWrap = new SkillWrap(parentSkillId);
					PositiveSkills.Add(skillWrap);
				}
				skillWrap.ChildSkillList.Add(new SkillWrap(num, item3));
			}
			else
			{
				SkillWrap skillWrap = new SkillWrap(num, item3);
				PositiveSkills.Add(skillWrap);
			}
		}
		for (int num3 = PositiveSkills.Count - 1; num3 >= 0; num3--)
		{
			SkillWrap skillWrap2 = PositiveSkills.get_Item(num3);
			if (skillWrap2.ChildSkillList != null && skillWrap2.ChildSkillList.Count != 0)
			{
				int skillId = skillWrap2.SkillId;
				List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(skillId);
				if (homologySkillChildIdsByParentId != null && homologySkillChildIdsByParentId.Count != skillWrap2.ChildSkillList.Count)
				{
					PositiveSkills.RemoveAt(num3);
				}
			}
		}
		BattleActor._0024BIC(out var _, out var _, out var p7);
		PassiveSkills.Clear();
		foreach (ActorPassiveSkill item4 in BattleActor._0024PIC())
		{
			if (item4 != p7)
			{
				SkillWrap item = new SkillWrap(item4._0024wtC(), item4);
				PassiveSkills.Add(item);
			}
		}
		_0024Ecb = null;
		_0024vub();
	}

	public void _0024sTb(bool p1 = true)
	{
		if (BattleActor == null)
		{
			return;
		}
		Location = BattleActor._0024GGC();
		if (p1)
		{
			RawLocation = BattleActor._0024GGC();
		}
		_0024kub(BattleActor._0024LhC());
		foreach (ActorBufBase item in BattleActor._0024LhC())
		{
			_0024jub(item._0024WK(), item._0024wK(), item._0024xK(), item._0024Fl());
		}
	}

	public void _0024STb()
	{
		BuffStoreValue storeValue = default;
		foreach (Buf buf in Bufs)
		{
			if (!(BattleActor._0024lhC(buf.BufInstanceId) is IActorBufStoreValueForShow actorBufStoreValueForShow))
			{
				continue;
			}
			int num = actorBufStoreValueForShow._0024YnC();
			IActorBufStoreValue actorBufStoreValue = null;
			foreach (Buf buf2 in Bufs)
			{
				if (num == buf2.BufId)
				{
					actorBufStoreValue = BattleActor._0024lhC(buf2.BufInstanceId) as IActorBufStoreValue;
					break;
				}
			}
			if (actorBufStoreValue == null)
			{
				Debug.LogError("storeValueBuff==null");
				continue;
			}
			storeValue.m_isStoreValue = true;
			storeValue.m_storeValue1 = actorBufStoreValue._0024lnC().m_storeValue1;
			storeValue.m_storeValue2 = actorBufStoreValue._0024lnC().m_storeValue2;
			storeValue.m_storeValue3 = actorBufStoreValue._0024lnC().m_storeValue3;
			storeValue.m_storeValue4 = actorBufStoreValue._0024lnC().m_storeValue4;
			storeValue.m_storeValue5 = actorBufStoreValue._0024lnC().m_storeValue5;
			buf.StoreValue = storeValue;
		}
	}

	public void _0024tTb(int p1, int p2, int p3, int p4)
	{
		if (BattleActor != null)
		{
			Hp = p1;
			MaxHp = p2;
			if (BattleActor._0024TkC())
			{
				Shield = p3;
				MaxShield = p4;
			}
		}
	}

	public void _0024TTb(int? p1)
	{
		if (BattleActor != null && BattleActor._0024TkC())
		{
			if (!p1.HasValue)
			{
				Shield = BattleActor._0024VkC();
			}
			else
			{
				Shield = p1.Value;
			}
			MaxShield = BattleActor._0024xkC();
			ShieldLifeTime = BattleActor._0024YkC();
		}
	}

	public void _0024uTb(int p1)
	{
		if (BattleActor != null)
		{
			RiderShi += p1;
			RiderShi = Mathf.Clamp(RiderShi, 0, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(BattleActor._0024IJC()));
		}
	}

	public void _0024UTb(bool p1 = true)
	{
		if (BattleActor != null)
		{
			Location = BattleActor._0024GGC();
			if (p1)
			{
				RawLocation = BattleActor._0024GGC();
			}
		}
	}

	public void _0024vTb(Grid2D? p1)
	{
		if (p1.HasValue)
		{
			RawLocation = p1.Value;
		}
		Location = RawLocation;
	}

	public void _0024VTb()
	{
		RawLocation = Location;
	}

	public int _0024wTb()
	{
		return Math.Max(0, BattleActor._0024wJC()) / 1000;
	}

	public int _0024WTb()
	{
		return (int)(long)BattleActor._0024ogC();
	}

	public int _0024xTb()
	{
		return (int)(long)BattleActor._0024pgC();
	}

	public void _0024XTb(int p1)
	{
		_0024Fcb = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1);
	}

	public void _0024yTb()
	{
		_0024Fcb = null;
	}

	public bool _0024YTb()
	{
		return BattleActor._0024TkC();
	}

	public bool _0024zTb()
	{
		if (BattleActor._0024TkC())
		{
			return Shield > 0;
		}
		return false;
	}

	public bool _0024ZTb(BattleActorInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return BattleTeamTypeRelationship._0024bYA(BattleActor, p1.BattleActor);
	}

	public bool _0024aub(BattleGrid p1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)p1._0024cH());
		if (BattleActor._0024lI())
		{
			return (configDataBattleGridTypeInfo.GridStayFlags & 1) != 0;
		}
		if (BattleActor._0024kI())
		{
			return (configDataBattleGridTypeInfo.GridStayFlags & 2) != 0;
		}
		return false;
	}

	public bool _0024Aub()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024BzC(BattleActor);
	}

	public bool _0024bub()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024czC(BattleActor);
	}

	public bool _0024Bub()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024VWA(BattleActor);
	}

	public bool _0024cub()
	{
		if (TeamUtility.IsFriendTeamActorId(ActorId))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
		if (configDataBattleSceneInfo != null)
		{
			foreach (ConfigDataWinCondAndGroupInfo attackWinCondGroup in configDataBattleSceneInfo.AttackWinCondGroups)
			{
				foreach (ConfigDataBattleWinConditionInfo winConditionInfo in attackWinCondGroup.WinConditionInfoList)
				{
					if (winConditionInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorDead && winConditionInfo.Param1 == ActorId)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool _0024Cub()
	{
		if (!TeamUtility.IsFriendTeamActorId(ActorId))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024ied();
		if (configDataBattleSceneInfo != null)
		{
			foreach (ConfigDataWinCondAndGroupInfo defendWinCondGroup in configDataBattleSceneInfo.DefendWinCondGroups)
			{
				foreach (ConfigDataBattleWinConditionInfo winConditionInfo in defendWinCondGroup.WinConditionInfoList)
				{
					if (winConditionInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorDead && winConditionInfo.Param1 == ActorId)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool _0024dub()
	{
		if (BattleActor._0024dGC())
		{
			return !BattleActor._0024HJC();
		}
		return false;
	}

	public bool _0024Dub()
	{
		return BattleActor._0024vHC();
	}

	public bool _0024eub()
	{
		return BattleActor._0024HkC();
	}

	public bool _0024Eub()
	{
		if (BattleActor == null)
		{
			return false;
		}
		if (BattleActor._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			return battleTeamPlayer._0024zIA();
		}
		return false;
	}

	public bool _0024fub(int p1)
	{
		foreach (SkillWrap positiveSkill in PositiveSkills)
		{
			if (positiveSkill.SkillId == p1)
			{
				return true;
			}
		}
		return false;
	}

	public SceneActorType _0024Fub()
	{
		if (BattleActor is BattleActorFacilitie)
		{
			return SceneActorType.Facility;
		}
		if (BattleActor is BattleActorGroundBuf)
		{
			return SceneActorType.GroundBuff;
		}
		if (BattleActor is BattleActorFaBao)
		{
			return SceneActorType.FaBaoActor;
		}
		return SceneActorType.Character;
	}

	public bool _0024gub(SceneActorType p1)
	{
		return (p1 & _0024Fub()) != 0;
	}

	public bool _0024Gub()
	{
		if (BattleActor is BattleActorPlayer battleActorPlayer)
		{
			return battleActorPlayer._0024Nj();
		}
		return false;
	}

	public bool _0024hub()
	{
		return BattleActor is BattleActorHuanShou;
	}

	public bool _0024Hub()
	{
		return BattleActor is BattleActorSouShenMonsterRefiner;
	}

	public void _0024iub(int p1, bool p2, bool p3)
	{
		int p7;
		if (p2)
		{
			int p5;
			if (p3)
			{
				if (!GameStaticVar.playerContext.ManualActionCtxSelectSkill(ControllerId, ActorId, p1, out var p4))
				{
					CommonUtility.ShowErrorCodeStringInfo(p4);
				}
			}
			else if (!GameStaticVar.playerContext.ManualActionCtxUnSelectSkill(ControllerId, ActorId, p1, out p5))
			{
				CommonUtility.ShowErrorCodeStringInfo(p5);
			}
		}
		else if (p3)
		{
			if (!GameStaticVar.playerContext.ManualActionCtxSelectPassiveSkill(ControllerId, ActorId, p1, out var p6))
			{
				CommonUtility.ShowErrorCodeStringInfo(p6);
			}
		}
		else if (!GameStaticVar.playerContext.ManualActionCtxUnSelectPassiveSkill(ControllerId, ActorId, p1, out p7))
		{
			CommonUtility.ShowErrorCodeStringInfo(p7);
		}
	}

	public Buf _0024Iub(int p1)
	{
		if (Bufs == null)
		{
			return null;
		}
		Buf result = null;
		foreach (Buf buf in Bufs)
		{
			if (buf.BufInstanceId == p1)
			{
				result = buf;
				break;
			}
		}
		return result;
	}

	public void _0024jub(int p1, int p2, int p3, int p4)
	{
		if (Bufs == null)
		{
			Bufs = new List<Buf>();
		}
		Buf buf = _0024Iub(p1);
		if (buf == null)
		{
			buf = new Buf(p1, p2);
			Bufs.Add(buf);
		}
		buf.Level = p3;
		buf.LifeTime = p4;
	}

	public void _0024Jub(int p1)
	{
		if (Bufs == null)
		{
			Bufs = new List<Buf>();
		}
		Buf buf = _0024Iub(p1);
		if (buf != null)
		{
			Bufs.Remove(buf);
		}
	}

	public void _0024kub(IEnumerable<ActorBufBase> p1)
	{
		if (Bufs == null)
		{
			return;
		}
		for (int num = Bufs.Count - 1; num >= 0; num--)
		{
			bool flag = false;
			foreach (ActorBufBase item in p1)
			{
				if (item._0024WK() == Bufs.get_Item(num).BufInstanceId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				_0024Jub(Bufs.get_Item(num).BufInstanceId);
			}
		}
	}

	public bool _0024Kub(BattleActorInfo p1)
	{
		return BattleActor._0024tHC(p1.BattleActor);
	}

	public bool _0024lub(BattleActorInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return BattleActor._0024THC(p1.BattleActor);
	}

	public bool _0024Lub()
	{
		return _0024mub(FightLogicFlag.FightLogicFlag_BanCommonSkill);
	}

	public bool _0024mub(FightLogicFlag p1)
	{
		bool result = false;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				if (BattleHelper._0024Nvb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId), p1))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public List<ConfigDataActorBufInfo> _0024Mub(FightLogicFlag p1)
	{
		List<ConfigDataActorBufInfo> list = null;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (BattleHelper._0024Nvb(configDataActorBufInfo, p1))
				{
					if (list == null)
					{
						list = new List<ConfigDataActorBufInfo>();
					}
					list.Add(configDataActorBufInfo);
				}
			}
		}
		return list;
	}

	public bool _0024nub(BufFuncType p1)
	{
		bool flag = false;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				flag = BattleHelper._0024ovb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId), p1);
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	[CanBeNull]
	public List<ConfigDataActorBufInfo> _0024Nub(BufFuncType p1)
	{
		List<ConfigDataActorBufInfo> list = null;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (BattleHelper._0024ovb(configDataActorBufInfo, p1))
				{
					if (list == null)
					{
						list = new List<ConfigDataActorBufInfo>();
					}
					list.Add(configDataActorBufInfo);
				}
			}
		}
		return list;
	}

	public List<ActorBufBase> _0024oub()
	{
		List<ActorBufBase> list = new List<ActorBufBase>();
		IEnumerable<ActorBufBase> collection = _0024Oub(FightLogicFlag.FightLogicFlag_Stun);
		list.AddRange(collection);
		collection = _0024Oub(FightLogicFlag.FightLogicFlag_JinBi);
		list.AddRange(collection);
		return list;
	}

	private IEnumerable<ActorBufBase> _0024Oub(FightLogicFlag p1, bool p2 = true, List<BufCategory> p3 = null)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024RhC(p1, p2, p3);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	private IEnumerable<ActorBufBase> _0024pub(BufFuncType p1)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024NhC(p1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	private IEnumerable<ActorBufBase> _0024Pub(List<BufFuncType> p1)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024PhC(p1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	public bool _0024qub()
	{
		foreach (ActorBufBase item in _0024Pub(_0024pBb))
		{
			if (!item._0024Nl())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024Qub()
	{
		foreach (ActorBufBase item in BattleActor._0024LhC())
		{
			if (item._0024Ul(FightLogicFlag.FightLogicFlag_Petrified))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024rub(Grid2D p1)
	{
		int p2;
		return _0024Rub(NormalSkillId, p1, Grid2D.Null, out p2);
	}

	public bool _0024Rub(int p1, Grid2D p2, Grid2D p3, out int p4, List<int> p5 = null)
	{
		p4 = 0;
		if (!_0024uub(p1, out p4, p5))
		{
			return false;
		}
		if (!Singleton<BattleManager>.Instance.mainBattle._0024AxA(ControllerId, ActorId))
		{
			Debug.LogError("Cant Open Ctx!");
			return false;
		}
		bool flag = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1).GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
		if (!((!_0024gub(SceneActorType.FaBaoActor)) ? GameStaticVar.playerContext.ManualActionCtxMakeCastSkill(ControllerId, ActorId, p1, BattleActor._0024GGC(), flag ? RawLocation : p2, p3, out p4, p5) : GameStaticVar.playerContext.ManualActionCtxMakeCastFaBaoSkill(ControllerId, ActorId, p1, p2, p3, out p4)))
		{
			Debug.LogErrorFormat("Cast Skill Fail! Errcode {0}", p4);
			return false;
		}
		return true;
	}

	public CooperateAttackInfo _0024sub()
	{
		return BattleActor._0024tJC();
	}

	public bool _0024Sub()
	{
		if (BattleActor != null)
		{
			return BattleActor._0024oKC();
		}
		Debug.LogErrorFormat("[ManualActionCtxOpen] BattleActor == null");
		return false;
	}

	public List<BattleGrid> _0024tub(Grid2D p1)
	{
		BattleActorChar battleActor = BattleActor;
		if (battleActor != null)
		{
			if (_0024Sub())
			{
				return battleActor._0024Bj(p1).ToList();
			}
		}
		else
		{
			Debug.LogError("Actor not a BattleActorPlayer type");
		}
		return null;
	}

	public bool _0024Tub(Grid2D p1)
	{
		if (Singleton<BattleManager>.Instance.mainBattle._0024AxA(ControllerId, ActorId))
		{
			return Singleton<BattleManager>.Instance.mainBattle._0024cxA(ControllerId, ActorId, p1);
		}
		return false;
	}

	public bool _0024uub(int p1, out int p2, List<int> p3 = null)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p2 = 0;
			return true;
		}
		if (!BattleActor._0024siC(p1, out p2, p3))
		{
			return false;
		}
		return Singleton<BattleManager>.Instance.mainBattle._0024axA(ControllerId, ActorId, out p2);
	}

	public void _0024Uub()
	{
		if (BattleActor != null)
		{
			PhysicAttackValue = (int)(long)BattleActor.GetAttack();
			PhysicDefendValue = (int)(long)BattleActor._0024ogC();
			MagicAttackValue = (int)(long)BattleActor.GetSpirit();
			MagicDefendValue = (int)(long)BattleActor._0024pgC();
		}
	}

	public void _0024vub()
	{
		if (BattleActor != null)
		{
			ExtraHpBarCurIndex = BattleActor._0024ZKC();
		}
	}

	public bool _0024Vub()
	{
		if (!BattleActor._0024xKC())
		{
			return false;
		}
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(BattleActor._0024XKC());
		if (configDataSelfBuildSectOrganInfo == null)
		{
			Debug.LogError($"organConfig==null OrganId:{BattleActor._0024XKC()}");
			return false;
		}
		return configDataSelfBuildSectOrganInfo.IsDynamicInvokeRange;
	}

	public string _0024wub()
	{
		foreach (ActorBufBase item in BattleActor._0024NhC(BufFuncType.BufFuncType_PassiveGuardAttack))
		{
			if (!item._0024WlC() || !(item is ActorBufPassiveGuardAttack actorBufPassiveGuardAttack))
			{
				continue;
			}
			SkillFormType skillFormType = actorBufPassiveGuardAttack._0024SL();
			foreach (ConfigDataSkillRangeInfo value in ConfigDataLoader.Instance.GetAllConfigDataSkillRangeInfo().Values)
			{
				if (value.SrcSkillFromType == skillFormType)
				{
					return value.SkillEffectRange;
				}
			}
		}
		return string.Empty;
	}

	public BattleGrid _0024Wub()
	{
		return BattleActor._0024oGC();
	}

	public ActorSkillBase _0024xub(int p1)
	{
		foreach (SkillWrap positiveSkill in PositiveSkills)
		{
			ISkill skill = positiveSkill._0024OUb(p1);
			if (skill != null)
			{
				return skill as ActorSkillBase;
			}
		}
		if (NormalSkillId == p1)
		{
			return NormalSkill;
		}
		return BattleActor._0024piC(p1);
	}

	public ActorSkillBase _0024Xub(int p1)
	{
		if (PrePositiveSkills == null)
		{
			return null;
		}
		foreach (SkillWrap prePositiveSkill in PrePositiveSkills)
		{
			ISkill skill = prePositiveSkill._0024OUb(p1);
			if (skill != null)
			{
				return skill as ActorSkillBase;
			}
		}
		return null;
	}

	public void _0024yub()
	{
		if (PrePositiveSkills != null)
		{
			PrePositiveSkills.Clear();
		}
	}

	public int _0024Yub(int p1)
	{
		int result = 0;
		foreach (SkillWrap positiveSkill in PositiveSkills)
		{
			if (positiveSkill.SkillId == p1)
			{
				result = positiveSkill.SkillCd;
			}
		}
		return result;
	}

	public ActorPassiveSkill _0024zub(int p1)
	{
		foreach (SkillWrap passiveSkill in PassiveSkills)
		{
			ISkill skill = passiveSkill._0024OUb(p1);
			if (skill != null)
			{
				return skill as ActorPassiveSkill;
			}
		}
		return BattleActor._0024rIC(p1);
	}

	public List<BattleGridInfo4Move> _0024Zub()
	{
		if (BattleActor._0024gJC())
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		return BattleActor._0024BkC();
	}

	public List<BattleGridInfo4Attack> _0024aUb()
	{
		return BattleActor._0024pJC();
	}

	public List<BattleGridInfo4Select> _0024AUb()
	{
		return BattleActor._0024dkC();
	}

	public List<BattleGridInfo4Move> _0024bUb()
	{
		if (BattleActor._0024gJC())
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState && battleActor != null)
		{
			if (!battleActor._0024dGC())
			{
				return BattleActor._0024WJC();
			}
			if (battleActor._0024oKC())
			{
				return battleActor._0024zI();
			}
		}
		return BattleActor._0024WJC();
	}

	public List<BattleGridInfo4Attack> _0024BUb()
	{
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState)
		{
			if (battleActor == null)
			{
				return BattleActor._0024ekC();
			}
			return battleActor._0024Aj();
		}
		return _0024aUb();
	}

	public List<BattleGridInfo4Select> _0024cUb()
	{
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState)
		{
			if (battleActor != null)
			{
				if (!battleActor._0024dGC())
				{
					return battleActor._0024ckC().ToList();
				}
				if (battleActor._0024oKC())
				{
					return battleActor._0024ZI().ToList();
				}
			}
			return BattleActor._0024ckC().ToList();
		}
		return BattleActor._0024dkC().ToList();
	}

	public BattleGrid _0024CUb(BattleGrid p1, Grid2D p2)
	{
		return BattleActor._0024qJC(p1, p2);
	}

	public List<BattleGrid> _0024dUb()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		if (BattleActor is BattleActorFacilitie)
		{
			BattleActorFacilitie battleActorFacilitie = BattleActor as BattleActorFacilitie;
			list.AddRange(battleActorFacilitie.OccupyGrids);
		}
		else
		{
			BattleGrid battleGrid = BattleActor._0024oGC();
			list.Add(battleGrid);
			if (BattleActor._0024LI())
			{
				list.AddRange(battleGrid._0024LH());
			}
		}
		return list;
	}

	public BattleActorInfo _0024DUb(BattleActorInfo p1)
	{
		BattleActorChar battleActorChar = BattleActor._0024sJC(p1.BattleActor);
		if (battleActorChar != null)
		{
			return BattleActorInfoManager.Instance.GetActor(battleActorChar._0024wgC());
		}
		return null;
	}

	public BattleActorInfo _0024eUb(BattleActorInfo p1, ActorSkillBase p2)
	{
		BattleActorChar battleActorChar = BattleActor._0024TJC(p1.BattleActor, p2, out var _);
		if (battleActorChar != null)
		{
			return BattleActorInfoManager.Instance.GetActor(battleActorChar._0024wgC());
		}
		return null;
	}

	public long _0024EUb()
	{
		return BattleActor._0024CGC();
	}

	public int _0024fUb()
	{
		int result = 0;
		if (BattleActor != null)
		{
			ICommonActorCompDivineWeapon commonActorCompDivineWeapon = BattleActor._0024BgC();
			if (commonActorCompDivineWeapon != null)
			{
				result = commonActorCompDivineWeapon._0024ApC();
			}
		}
		return result;
	}

	public bool _0024FUb()
	{
		return BattleActor._0024wI();
	}

	public void _0024gUb(bool? p1 = null)
	{
		IsVisible = p1 ?? _0024FUb();
	}

	public int _0024GUb()
	{
		return (BattleActor as BattleActorHuanShou)._0024kj();
	}

	public int _0024hUb()
	{
		return (BattleActor as BattleActorHuanShou)._0024Kj();
	}

	public void _0024HUb(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
		if (p1 != ActorId)
		{
			return;
		}
		switch (p2)
		{
		case SkillTypeEnum.PassiveSkill:
			if (p4)
			{
				if (PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p3) == -1)
				{
					ISkill p6 = BattleActor._0024rIC(p3);
					SkillWrap item2 = new SkillWrap(p3, p6);
					PassiveSkills.Add(item2);
				}
			}
			else
			{
				int num2 = PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p3);
				if (num2 != -1)
				{
					PassiveSkills.RemoveAt(num2);
				}
			}
			break;
		case SkillTypeEnum.PositiveSkill:
		{
			if (p4)
			{
				if (PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p3) == -1)
				{
					ISkill p5 = BattleActor._0024piC(p3);
					SkillWrap item = new SkillWrap(p3, p5);
					PositiveSkills.Add(item);
				}
				break;
			}
			int num = PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p3);
			if (num != -1)
			{
				if (PrePositiveSkills == null)
				{
					PrePositiveSkills = new List<SkillWrap>();
				}
				PrePositiveSkills.Add(PositiveSkills.get_Item(num));
				PositiveSkills.RemoveAt(num);
			}
			break;
		}
		}
	}

	public void _0024iUb(int p1, SkillTypeEnum p2, int p3, int p4)
	{
		if (p1 != ActorId)
		{
			return;
		}
		if (NormalSkill != null && (NormalSkill._0024wtC() == p3 || NormalSkill._0024wtC() == p4))
		{
			NormalSkill = BattleActor._0024MJC();
			return;
		}
		switch (p2)
		{
		case SkillTypeEnum.PassiveSkill:
		{
			if (PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p4) != -1)
			{
				break;
			}
			ISkill skill2 = BattleActor._0024rIC(p4);
			if (skill2 != null)
			{
				int num2 = PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p3);
				if (num2 != -1)
				{
					PassiveSkills.get_Item(num2)._0024nUb(p4, skill2);
					break;
				}
				SkillWrap item2 = new SkillWrap(p4, skill2);
				PassiveSkills.Add(item2);
			}
			break;
		}
		case SkillTypeEnum.PositiveSkill:
		{
			if (PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p4) != -1)
			{
				break;
			}
			ISkill skill = BattleActor._0024piC(p4);
			if (skill != null)
			{
				int num = PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == p3);
				if (num != -1)
				{
					PositiveSkills.get_Item(num)._0024nUb(p4, skill);
					break;
				}
				SkillWrap item = new SkillWrap(p4, skill);
				PositiveSkills.Add(item);
			}
			break;
		}
		}
	}
}
