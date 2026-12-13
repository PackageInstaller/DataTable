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
	private readonly List<BufFuncType> _0024Rbb = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CanGuardAttack,
		BufFuncType.BufFuncType_PassiveGuardAttack
	};

	[CompilerGenerated]
	private bool _0024sbb;

	[CompilerGenerated]
	private int _0024Sbb;

	[CompilerGenerated]
	private int _0024tbb;

	[CompilerGenerated]
	private int _0024Tbb;

	[CompilerGenerated]
	private int _0024ubb;

	[CompilerGenerated]
	private ConfigDataCharacterInfo _0024Ubb;

	[CompilerGenerated]
	private BattleActorChar _0024vbb;

	[CompilerGenerated]
	private BattleTeamType _0024Vbb;

	[CompilerGenerated]
	private MoveType _0024wbb;

	[CompilerGenerated]
	private int _0024Wbb;

	[CompilerGenerated]
	private ControllerId _0024xbb;

	[CompilerGenerated]
	private ActorSign _0024Xbb;

	[CompilerGenerated]
	private string _0024ybb;

	[CompilerGenerated]
	private int _0024Ybb;

	[CompilerGenerated]
	private Grid2D _0024zbb;

	[CompilerGenerated]
	private Grid2D _0024Zbb;

	[CompilerGenerated]
	private Vector3 _0024aBb;

	[CompilerGenerated]
	private int _0024ABb;

	[CompilerGenerated]
	private int _0024bBb;

	[CompilerGenerated]
	private int _0024BBb;

	[CompilerGenerated]
	private int _0024cBb;

	[CompilerGenerated]
	private int _0024CBb;

	[CompilerGenerated]
	private int _0024dBb;

	[CompilerGenerated]
	private int _0024DBb;

	[CompilerGenerated]
	private int _0024eBb;

	[CompilerGenerated]
	private int _0024EBb;

	[CompilerGenerated]
	private int _0024fBb;

	[CompilerGenerated]
	private int _0024FBb;

	[CompilerGenerated]
	private List<Buf> _0024gBb;

	[CompilerGenerated]
	private ActorSkillNormalAttackBase _0024GBb;

	public List<SkillWrap> PositiveSkills = new List<SkillWrap>();

	public List<SkillWrap> PrePositiveSkills;

	public List<SkillWrap> PassiveSkills = new List<SkillWrap>();

	public int m_tempSkillUseCnt;

	private SkillWrap _0024hBb;

	private ConfigDataCharacterShowInfo _0024HBb;

	private ConfigDataCharacterShowInfo _0024iBb;

	private Action<int, SkillTypeEnum, int, bool> _0024IBb;

	private Action<int, SkillTypeEnum, int, int> _0024jBb;

	public bool IsVisible
	{
		[CompilerGenerated]
		get
		{
			return _0024sbb;
		}
		[CompilerGenerated]
		private set
		{
			_0024sbb = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024Sbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024Sbb = value;
		}
	}

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024tbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024tbb = value;
		}
	}

	public int WeaponGradeId
	{
		[CompilerGenerated]
		get
		{
			return _0024Tbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024Tbb = value;
		}
	}

	public int CharacterShowId
	{
		[CompilerGenerated]
		get
		{
			return _0024ubb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024ubb = value;
		}
	}

	public ConfigDataCharacterInfo CharacterInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Ubb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024Ubb = value;
		}
	}

	public ConfigDataCharacterShowInfo CharacterShowInfo
	{
		get
		{
			if (_0024iBb != null)
			{
				return _0024iBb;
			}
			return _0024HBb;
		}
	}

	public BattleActorChar BattleActor
	{
		[CompilerGenerated]
		get
		{
			return _0024vbb;
		}
		[CompilerGenerated]
		private set
		{
			_0024vbb = value;
		}
	}

	public BattleTeamType TeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024Vbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024Vbb = value;
		}
	}

	public MoveType MoveType
	{
		[CompilerGenerated]
		get
		{
			return _0024wbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024wbb = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024Wbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024Wbb = value;
		}
	}

	public ControllerId ControllerId
	{
		[CompilerGenerated]
		get
		{
			return _0024xbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024xbb = value;
		}
	}

	public ActorSign ActorSign
	{
		[CompilerGenerated]
		get
		{
			return _0024Xbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024Xbb = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024ybb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024ybb = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024Ybb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024Ybb = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024zbb;
		}
		[CompilerGenerated]
		protected set
		{
			_0024zbb = value;
		}
	}

	public Grid2D RawLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024Zbb;
		}
		[CompilerGenerated]
		set
		{
			_0024Zbb = value;
		}
	}

	public Vector3 Dir
	{
		[CompilerGenerated]
		get
		{
			return _0024aBb;
		}
		[CompilerGenerated]
		internal set
		{
			_0024aBb = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024ABb;
		}
		[CompilerGenerated]
		set
		{
			_0024ABb = value;
		}
	}

	public int MaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024bBb;
		}
		[CompilerGenerated]
		set
		{
			_0024bBb = value;
		}
	}

	public int Shield
	{
		[CompilerGenerated]
		get
		{
			return _0024BBb;
		}
		[CompilerGenerated]
		set
		{
			_0024BBb = value;
		}
	}

	public int MaxShield
	{
		[CompilerGenerated]
		get
		{
			return _0024cBb;
		}
		[CompilerGenerated]
		set
		{
			_0024cBb = value;
		}
	}

	public int ShieldLifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024CBb;
		}
		[CompilerGenerated]
		set
		{
			_0024CBb = value;
		}
	}

	public int PhysicAttackValue
	{
		[CompilerGenerated]
		get
		{
			return _0024dBb;
		}
		[CompilerGenerated]
		set
		{
			_0024dBb = value;
		}
	}

	public int PhysicDefendValue
	{
		[CompilerGenerated]
		get
		{
			return _0024DBb;
		}
		[CompilerGenerated]
		set
		{
			_0024DBb = value;
		}
	}

	public int MagicAttackValue
	{
		[CompilerGenerated]
		get
		{
			return _0024eBb;
		}
		[CompilerGenerated]
		set
		{
			_0024eBb = value;
		}
	}

	public int MagicDefendValue
	{
		[CompilerGenerated]
		get
		{
			return _0024EBb;
		}
		[CompilerGenerated]
		set
		{
			_0024EBb = value;
		}
	}

	public int ExtraHpBarCurIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024fBb;
		}
		[CompilerGenerated]
		set
		{
			_0024fBb = value;
		}
	}

	public int RiderShi
	{
		[CompilerGenerated]
		get
		{
			return _0024FBb;
		}
		[CompilerGenerated]
		set
		{
			_0024FBb = value;
		}
	}

	public List<Buf> Bufs
	{
		[CompilerGenerated]
		get
		{
			return _0024gBb;
		}
		[CompilerGenerated]
		set
		{
			_0024gBb = value;
		}
	}

	public ActorSkillNormalAttackBase NormalSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024GBb;
		}
		[CompilerGenerated]
		private set
		{
			_0024GBb = value;
		}
	}

	public int NormalSkillId
	{
		get
		{
			if (NormalSkill != null)
			{
				return NormalSkill._0024XsC();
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
			BattleActor._0024FHC(out var , out m_tempSkillUseCnt, out var _2);
			if ( != null && (_0024hBb == null || _0024hBb.SkillId != ._0024XsC()))
			{
				_0024hBb = new SkillWrap(._0024XsC(), );
			}
			if (_2 != null && (_0024hBb == null || _0024hBb.SkillId != _2._0024XsC()))
			{
				_0024hBb = new SkillWrap(_2._0024XsC(), _2);
			}
			return _0024hBb;
		}
	}

	public bool IsNeedExtraAction => BattleActor._0024iFC();

	public bool IsNeedExtraMove => BattleActor._0024IFC();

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

	public CareerType CareerType => BattleActor._0024eFC();

	public void _0024jtb(BattleActorChar _1, int _1 = 0)
	{
		BattleActor = _1;
		CharacterId = BattleActor._0024MIC();
		WeaponGradeId = _1._0024RiC();
		CharacterShowId = _1._0024NIC();
		Name = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId).NameStrKey);
		CharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
		if (_1 > 0)
		{
			CharacterShowId = _1;
		}
		if (CharacterShowId == 0)
		{
			CharacterShowId = CharacterInfo.CharacterShowId;
		}
		_0024HBb = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(CharacterShowId);
		_0024iBb = null;
		_0024ktb(_1: true, ActorSign.ActorSign_Unknow, _1: true);
		bool? flag = null;
		if (TeamUtility.IsHostCamp(ActorId) && (_0024Ytb(SceneActorType.Facility) || _0024Ytb(SceneActorType.GroundBuff)))
		{
			flag = true;
		}
		_0024YTb(flag);
	}

	public void _0024Jtb()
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
		_0024hBb = null;
	}

	public void _0024ktb(bool _1 = true, ActorSign _1 = ActorSign.ActorSign_Unknow, bool _1 = false, bool _1 = true)
	{
		if (BattleActor == null)
		{
			return;
		}
		ActorId = BattleActor._0024AFC();
		Level = BattleActor._0024bFC();
		ActorSign = ((_1 != ActorSign.ActorSign_Unknow) ? _1 : BattleActor._0024cFC());
		if (_1)
		{
			if (_1)
			{
				Hp = BattleActor._0024bgC();
				Shield = BattleActor._0024yjC();
				RiderShi = ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(BattleActor._0024MIC());
			}
			else
			{
				Hp = BattleActor.GetCurrHp();
				Shield = BattleActor._0024XjC();
				RiderShi = BattleActor._0024dkC();
			}
			MaxHp = BattleActor._0024zFC();
			MaxShield = BattleActor._0024zjC();
			ShieldLifeTime = BattleActor._0024AJC();
		}
		MoveType = BattleActor._0024jI();
		_0024CTb(BattleActor._0024PgC());
		foreach (ActorBufBase item2 in BattleActor._0024PgC())
		{
			_0024BTb(item2._0024WK(), item2._0024wK(), item2._0024xK(), item2._0024Fl());
		}
		_0024ntb(_1);
		TeamType = BattleActor._0024gFC();
		TeamId = BattleActor._0024FFC();
		ControllerId = BattleActor._0024UJC();
		NormalSkill = BattleActor._0024QIC();
		PositiveSkills.Clear();
		foreach (ActorSkillBase item3 in BattleActor._0024fhC())
		{
			int num = item3._0024XsC();
			if (NormalSkill != null && NormalSkill._0024XsC() == num)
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
		BattleActor._0024FHC(out var _, out var _, out var _4);
		PassiveSkills.Clear();
		foreach (ActorPassiveSkill item4 in BattleActor._0024THC())
		{
			if (item4 != _4)
			{
				SkillWrap item = new SkillWrap(item4._0024XsC(), item4);
				PassiveSkills.Add(item);
			}
		}
		_0024hBb = null;
		_0024NTb();
	}

	public void _0024Ktb(bool _1 = true)
	{
		if (BattleActor == null)
		{
			return;
		}
		Location = BattleActor._0024lFC();
		if (_1)
		{
			RawLocation = BattleActor._0024lFC();
		}
		_0024CTb(BattleActor._0024PgC());
		foreach (ActorBufBase item in BattleActor._0024PgC())
		{
			_0024BTb(item._0024WK(), item._0024wK(), item._0024xK(), item._0024Fl());
		}
	}

	public void _0024ltb()
	{
		BuffStoreValue storeValue = default;
		foreach (Buf buf in Bufs)
		{
			if (!(BattleActor._0024pgC(buf.BufInstanceId) is IActorBufStoreValueForShow actorBufStoreValueForShow))
			{
				continue;
			}
			int num = actorBufStoreValueForShow._0024bMC();
			IActorBufStoreValue actorBufStoreValue = null;
			foreach (Buf buf2 in Bufs)
			{
				if (num == buf2.BufId)
				{
					actorBufStoreValue = BattleActor._0024pgC(buf2.BufInstanceId) as IActorBufStoreValue;
					break;
				}
			}
			if (actorBufStoreValue == null)
			{
				Debug.LogError("storeValueBuff==null");
				continue;
			}
			storeValue.m_isStoreValue = true;
			storeValue.m_storeValue1 = actorBufStoreValue._0024NmC().m_storeValue1;
			storeValue.m_storeValue2 = actorBufStoreValue._0024NmC().m_storeValue2;
			storeValue.m_storeValue3 = actorBufStoreValue._0024NmC().m_storeValue3;
			storeValue.m_storeValue4 = actorBufStoreValue._0024NmC().m_storeValue4;
			storeValue.m_storeValue5 = actorBufStoreValue._0024NmC().m_storeValue5;
			buf.StoreValue = storeValue;
		}
	}

	public void _0024Ltb(int _1, int _1, int _1, int _1)
	{
		if (BattleActor != null)
		{
			Hp = _1;
			MaxHp = _1;
			if (BattleActor._0024VjC())
			{
				Shield = _1;
				MaxShield = _1;
			}
		}
	}

	public void _0024mtb(int? _1)
	{
		if (BattleActor != null && BattleActor._0024VjC())
		{
			if (!_1.HasValue)
			{
				Shield = BattleActor._0024XjC();
			}
			else
			{
				Shield = _1.Value;
			}
			MaxShield = BattleActor._0024zjC();
			ShieldLifeTime = BattleActor._0024AJC();
		}
	}

	public void _0024Mtb(int _1)
	{
		if (BattleActor != null)
		{
			RiderShi += _1;
			RiderShi = Mathf.Clamp(RiderShi, 0, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(BattleActor._0024MIC()));
		}
	}

	public void _0024ntb(bool _1 = true)
	{
		if (BattleActor != null)
		{
			Location = BattleActor._0024lFC();
			if (_1)
			{
				RawLocation = BattleActor._0024lFC();
			}
		}
	}

	public void _0024Ntb(Grid2D? _1)
	{
		if (_1.HasValue)
		{
			RawLocation = _1.Value;
		}
		Location = RawLocation;
	}

	public void _0024otb()
	{
		RawLocation = Location;
	}

	public int _0024Otb()
	{
		return Math.Max(0, BattleActor._0024ajC()) / 1000;
	}

	public int _0024ptb()
	{
		return (int)(long)BattleActor._0024SfC();
	}

	public int _0024Ptb()
	{
		return (int)(long)BattleActor._0024TfC();
	}

	public void _0024qtb(int _1)
	{
		_0024iBb = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
	}

	public void _0024Qtb()
	{
		_0024iBb = null;
	}

	public bool _0024rtb()
	{
		return BattleActor._0024VjC();
	}

	public bool _0024Rtb()
	{
		if (BattleActor._0024VjC())
		{
			return Shield > 0;
		}
		return false;
	}

	public bool _0024stb(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return BattleTeamTypeRelationship._0024hyA(BattleActor, _1.BattleActor);
	}

	public bool _0024Stb(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_1._0024cH());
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

	public bool _0024ttb()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024byC(BattleActor);
	}

	public bool _0024Ttb()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024ByC(BattleActor);
	}

	public bool _0024utb()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024BWA(BattleActor);
	}

	public bool _0024Utb()
	{
		if (TeamUtility.IsFriendTeamActorId(ActorId))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024gdd();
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

	public bool _0024vtb()
	{
		if (!TeamUtility.IsFriendTeamActorId(ActorId))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024gdd();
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

	public bool _0024Vtb()
	{
		if (BattleActor._0024HFC())
		{
			return !BattleActor._0024LIC();
		}
		return false;
	}

	public bool _0024wtb()
	{
		return BattleActor._0024zGC();
	}

	public bool _0024Wtb()
	{
		return BattleActor._0024LjC();
	}

	public bool _0024xtb()
	{
		if (BattleActor == null)
		{
			return false;
		}
		if (BattleActor._0024GFC() is BattleTeamPlayer battleTeamPlayer)
		{
			return battleTeamPlayer._0024JIA();
		}
		return false;
	}

	public bool _0024Xtb(int _1)
	{
		foreach (SkillWrap positiveSkill in PositiveSkills)
		{
			if (positiveSkill.SkillId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public SceneActorType _0024ytb()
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

	public bool _0024Ytb(SceneActorType _1)
	{
		return (_1 & _0024ytb()) != 0;
	}

	public bool _0024ztb()
	{
		if (BattleActor is BattleActorPlayer battleActorPlayer)
		{
			return battleActorPlayer._0024Nj();
		}
		return false;
	}

	public bool _0024Ztb()
	{
		return BattleActor is BattleActorHuanShou;
	}

	public bool _0024aTb()
	{
		return BattleActor is BattleActorSouShenMonsterRefiner;
	}

	public void _0024ATb(int _1, bool _1, bool _1)
	{
		int _5;
		if (_1)
		{
			int _3;
			if (_1)
			{
				if (!GameStaticVar.playerContext.ManualActionCtxSelectSkill(ControllerId, ActorId, _1, out var _2))
				{
					CommonUtility.ShowErrorCodeStringInfo(_2);
				}
			}
			else if (!GameStaticVar.playerContext.ManualActionCtxUnSelectSkill(ControllerId, ActorId, _1, out _3))
			{
				CommonUtility.ShowErrorCodeStringInfo(_3);
			}
		}
		else if (_1)
		{
			if (!GameStaticVar.playerContext.ManualActionCtxSelectPassiveSkill(ControllerId, ActorId, _1, out var _4))
			{
				CommonUtility.ShowErrorCodeStringInfo(_4);
			}
		}
		else if (!GameStaticVar.playerContext.ManualActionCtxUnSelectPassiveSkill(ControllerId, ActorId, _1, out _5))
		{
			CommonUtility.ShowErrorCodeStringInfo(_5);
		}
	}

	public Buf _0024bTb(int _1)
	{
		if (Bufs == null)
		{
			return null;
		}
		Buf result = null;
		foreach (Buf buf in Bufs)
		{
			if (buf.BufInstanceId == _1)
			{
				result = buf;
				break;
			}
		}
		return result;
	}

	public void _0024BTb(int _1, int _1, int _1, int _1)
	{
		if (Bufs == null)
		{
			Bufs = new List<Buf>();
		}
		Buf buf = _0024bTb(_1);
		if (buf == null)
		{
			buf = new Buf(_1, _1);
			Bufs.Add(buf);
		}
		buf.Level = _1;
		buf.LifeTime = _1;
	}

	public void _0024cTb(int _1)
	{
		if (Bufs == null)
		{
			Bufs = new List<Buf>();
		}
		Buf buf = _0024bTb(_1);
		if (buf != null)
		{
			Bufs.Remove(buf);
		}
	}

	public void _0024CTb(IEnumerable<ActorBufBase> _1)
	{
		if (Bufs == null)
		{
			return;
		}
		for (int num = Bufs.Count - 1; num >= 0; num--)
		{
			bool flag = false;
			foreach (ActorBufBase item in _1)
			{
				if (item._0024WK() == Bufs.get_Item(num).BufInstanceId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				_0024cTb(Bufs.get_Item(num).BufInstanceId);
			}
		}
	}

	public bool _0024dTb(BattleActorInfo _1)
	{
		return BattleActor._0024xGC(_1.BattleActor);
	}

	public bool _0024DTb(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return BattleActor._0024XGC(_1.BattleActor);
	}

	public bool _0024eTb()
	{
		return _0024ETb(FightLogicFlag.FightLogicFlag_BanCommonSkill);
	}

	public bool _0024ETb(FightLogicFlag _1)
	{
		bool result = false;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				if (BattleHelper._0024gUb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId), _1))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public List<ConfigDataActorBufInfo> _0024fTb(FightLogicFlag _1)
	{
		List<ConfigDataActorBufInfo> list = null;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (BattleHelper._0024gUb(configDataActorBufInfo, _1))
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

	public bool _0024FTb(BufFuncType _1)
	{
		bool flag = false;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				flag = BattleHelper._0024GUb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId), _1);
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	[CanBeNull]
	public List<ConfigDataActorBufInfo> _0024gTb(BufFuncType _1)
	{
		List<ConfigDataActorBufInfo> list = null;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (BattleHelper._0024GUb(configDataActorBufInfo, _1))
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

	public List<ActorBufBase> _0024GTb()
	{
		List<ActorBufBase> list = new List<ActorBufBase>();
		IEnumerable<ActorBufBase> collection = _0024hTb(FightLogicFlag.FightLogicFlag_Stun);
		list.AddRange(collection);
		collection = _0024hTb(FightLogicFlag.FightLogicFlag_JinBi);
		list.AddRange(collection);
		return list;
	}

	private IEnumerable<ActorBufBase> _0024hTb(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024VgC(_1, _1, _1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	private IEnumerable<ActorBufBase> _0024HTb(BufFuncType _1)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024RgC(_1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	private IEnumerable<ActorBufBase> _0024iTb(List<BufFuncType> _1)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024TgC(_1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	public bool _0024ITb()
	{
		foreach (ActorBufBase item in _0024iTb(_0024Rbb))
		{
			if (!item._0024Nl())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024jTb()
	{
		foreach (ActorBufBase item in BattleActor._0024PgC())
		{
			if (item._0024Ul(FightLogicFlag.FightLogicFlag_Petrified))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024JTb(Grid2D _1)
	{
		int _2;
		return _0024kTb(NormalSkillId, _1, Grid2D.Null, out _2);
	}

	public bool _0024kTb(int _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null)
	{
		_1 = 0;
		if (!_0024MTb(_1, out _1, _1))
		{
			return false;
		}
		if (!Singleton<BattleManager>.Instance.mainBattle._0024GWA(ControllerId, ActorId))
		{
			Debug.LogError("Cant Open Ctx!");
			return false;
		}
		bool flag = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1).GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
		if (!((!_0024Ytb(SceneActorType.FaBaoActor)) ? GameStaticVar.playerContext.ManualActionCtxMakeCastSkill(ControllerId, ActorId, _1, BattleActor._0024lFC(), flag ? RawLocation : _1, _1, out _1, _1) : GameStaticVar.playerContext.ManualActionCtxMakeCastFaBaoSkill(ControllerId, ActorId, _1, _1, _1, out _1)))
		{
			Debug.LogErrorFormat("Cast Skill Fail! Errcode {0}", _1);
			return false;
		}
		return true;
	}

	public CooperateAttackInfo _0024KTb()
	{
		return BattleActor._0024xIC();
	}

	public bool _0024lTb()
	{
		if (BattleActor != null)
		{
			return BattleActor._0024QJC();
		}
		Debug.LogErrorFormat("[ManualActionCtxOpen] BattleActor == null");
		return false;
	}

	public List<BattleGrid> _0024LTb(Grid2D _1)
	{
		BattleActorChar battleActor = BattleActor;
		if (battleActor != null)
		{
			if (_0024lTb())
			{
				return battleActor._0024Bj(_1).ToList();
			}
		}
		else
		{
			Debug.LogError("Actor not a BattleActorPlayer type");
		}
		return null;
	}

	public bool _0024mTb(Grid2D _1)
	{
		if (Singleton<BattleManager>.Instance.mainBattle._0024GWA(ControllerId, ActorId))
		{
			return Singleton<BattleManager>.Instance.mainBattle._0024iWA(ControllerId, ActorId, _1);
		}
		return false;
	}

	public bool _0024MTb(int _1, out int _1, List<int> _1 = null)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!BattleActor._0024whC(_1, out _1, _1))
		{
			return false;
		}
		return Singleton<BattleManager>.Instance.mainBattle._0024gWA(ControllerId, ActorId, out _1);
	}

	public void _0024nTb()
	{
		if (BattleActor != null)
		{
			PhysicAttackValue = (int)(long)BattleActor.GetAttack();
			PhysicDefendValue = (int)(long)BattleActor._0024SfC();
			MagicAttackValue = (int)(long)BattleActor.GetSpirit();
			MagicDefendValue = (int)(long)BattleActor._0024TfC();
		}
	}

	public void _0024NTb()
	{
		if (BattleActor != null)
		{
			ExtraHpBarCurIndex = BattleActor._0024ckC();
		}
	}

	public bool _0024oTb()
	{
		if (!BattleActor._0024ZJC())
		{
			return false;
		}
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(BattleActor._0024akC());
		if (configDataSelfBuildSectOrganInfo == null)
		{
			Debug.LogError($"organConfig==null OrganId:{BattleActor._0024akC()}");
			return false;
		}
		return configDataSelfBuildSectOrganInfo.IsDynamicInvokeRange;
	}

	public string _0024OTb()
	{
		foreach (ActorBufBase item in BattleActor._0024RgC(BufFuncType.BufFuncType_PassiveGuardAttack))
		{
			if (!item._0024zkC() || !(item is ActorBufPassiveGuardAttack actorBufPassiveGuardAttack))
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

	public BattleGrid _0024pTb()
	{
		return BattleActor._0024SFC();
	}

	public ActorSkillBase _0024PTb(int _1)
	{
		foreach (SkillWrap positiveSkill in PositiveSkills)
		{
			ISkill skill = positiveSkill._0024hub(_1);
			if (skill != null)
			{
				return skill as ActorSkillBase;
			}
		}
		if (NormalSkillId == _1)
		{
			return NormalSkill;
		}
		return BattleActor._0024thC(_1);
	}

	public ActorSkillBase _0024qTb(int _1)
	{
		if (PrePositiveSkills == null)
		{
			return null;
		}
		foreach (SkillWrap prePositiveSkill in PrePositiveSkills)
		{
			ISkill skill = prePositiveSkill._0024hub(_1);
			if (skill != null)
			{
				return skill as ActorSkillBase;
			}
		}
		return null;
	}

	public void _0024QTb()
	{
		if (PrePositiveSkills != null)
		{
			PrePositiveSkills.Clear();
		}
	}

	public int _0024rTb(int _1)
	{
		int result = 0;
		foreach (SkillWrap positiveSkill in PositiveSkills)
		{
			if (positiveSkill.SkillId == _1)
			{
				result = positiveSkill.SkillCd;
			}
		}
		return result;
	}

	public ActorPassiveSkill _0024RTb(int _1)
	{
		foreach (SkillWrap passiveSkill in PassiveSkills)
		{
			ISkill skill = passiveSkill._0024hub(_1);
			if (skill != null)
			{
				return skill as ActorPassiveSkill;
			}
		}
		return BattleActor._0024vHC(_1);
	}

	public List<BattleGridInfo4Move> _0024sTb()
	{
		if (BattleActor._0024kIC())
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		return BattleActor._0024FjC();
	}

	public List<BattleGridInfo4Attack> _0024STb()
	{
		return BattleActor._0024tIC();
	}

	public List<BattleGridInfo4Select> _0024tTb()
	{
		return BattleActor._0024hjC();
	}

	public List<BattleGridInfo4Move> _0024TTb()
	{
		if (BattleActor._0024kIC())
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState && battleActor != null)
		{
			if (!battleActor._0024HFC())
			{
				return BattleActor._0024AjC();
			}
			if (battleActor._0024QJC())
			{
				return battleActor._0024zI();
			}
		}
		return BattleActor._0024AjC();
	}

	public List<BattleGridInfo4Attack> _0024uTb()
	{
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState)
		{
			if (battleActor == null)
			{
				return BattleActor._0024ijC();
			}
			return battleActor._0024Aj();
		}
		return _0024STb();
	}

	public List<BattleGridInfo4Select> _0024UTb()
	{
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState)
		{
			if (battleActor != null)
			{
				if (!battleActor._0024HFC())
				{
					return battleActor._0024gjC().ToList();
				}
				if (battleActor._0024QJC())
				{
					return battleActor._0024ZI().ToList();
				}
			}
			return BattleActor._0024gjC().ToList();
		}
		return BattleActor._0024hjC().ToList();
	}

	public BattleGrid _0024vTb(BattleGrid _1, Grid2D _1)
	{
		return BattleActor._0024uIC(_1, _1);
	}

	public List<BattleGrid> _0024VTb()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		if (BattleActor is BattleActorFacilitie)
		{
			BattleActorFacilitie battleActorFacilitie = BattleActor as BattleActorFacilitie;
			list.AddRange(battleActorFacilitie.OccupyGrids);
		}
		else
		{
			BattleGrid battleGrid = BattleActor._0024SFC();
			list.Add(battleGrid);
			if (BattleActor._0024LI())
			{
				list.AddRange(battleGrid._0024LH());
			}
		}
		return list;
	}

	public BattleActorInfo _0024wTb(BattleActorInfo _1)
	{
		BattleActorChar battleActorChar = BattleActor._0024wIC(_1.BattleActor);
		if (battleActorChar != null)
		{
			return BattleActorInfoManager.Instance.GetActor(battleActorChar._0024AFC());
		}
		return null;
	}

	public BattleActorInfo _0024WTb(BattleActorInfo _1, ActorSkillBase _1)
	{
		BattleActorChar battleActorChar = BattleActor._0024XIC(_1.BattleActor, _1, out var _);
		if (battleActorChar != null)
		{
			return BattleActorInfoManager.Instance.GetActor(battleActorChar._0024AFC());
		}
		return null;
	}

	public long _0024xTb()
	{
		return BattleActor._0024hFC();
	}

	public int _0024XTb()
	{
		int result = 0;
		if (BattleActor != null)
		{
			ICommonActorCompDivineWeapon commonActorCompDivineWeapon = BattleActor._0024gfC();
			if (commonActorCompDivineWeapon != null)
			{
				result = commonActorCompDivineWeapon._0024coC();
			}
		}
		return result;
	}

	public bool _0024yTb()
	{
		return BattleActor._0024wI();
	}

	public void _0024YTb(bool? _1 = null)
	{
		IsVisible = _1 ?? _0024yTb();
	}

	public int _0024zTb()
	{
		return (BattleActor as BattleActorHuanShou)._0024kj();
	}

	public int _0024ZTb()
	{
		return (BattleActor as BattleActorHuanShou)._0024Kj();
	}

	public void _0024aub(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		if (_1 != ActorId)
		{
			return;
		}
		switch (_1)
		{
		case SkillTypeEnum.PassiveSkill:
			if (_1)
			{
				if (PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1) == -1)
				{
					ISkill skill2 = BattleActor._0024vHC(_1);
					SkillWrap item2 = new SkillWrap(_1, skill2);
					PassiveSkills.Add(item2);
				}
			}
			else
			{
				int num2 = PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1);
				if (num2 != -1)
				{
					PassiveSkills.RemoveAt(num2);
				}
			}
			break;
		case SkillTypeEnum.PositiveSkill:
		{
			if (_1)
			{
				if (PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1) == -1)
				{
					ISkill skill = BattleActor._0024thC(_1);
					SkillWrap item = new SkillWrap(_1, skill);
					PositiveSkills.Add(item);
				}
				break;
			}
			int num = PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1);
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

	public void _0024Aub(int _1, SkillTypeEnum _1, int _1, int _1)
	{
		if (_1 != ActorId)
		{
			return;
		}
		if (NormalSkill != null && (NormalSkill._0024XsC() == _1 || NormalSkill._0024XsC() == _1))
		{
			NormalSkill = BattleActor._0024QIC();
			return;
		}
		switch (_1)
		{
		case SkillTypeEnum.PassiveSkill:
		{
			if (PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1) != -1)
			{
				break;
			}
			ISkill skill2 = BattleActor._0024vHC(_1);
			if (skill2 != null)
			{
				int num2 = PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1);
				if (num2 != -1)
				{
					PassiveSkills.get_Item(num2)._0024Fub(_1, skill2);
					break;
				}
				SkillWrap item2 = new SkillWrap(_1, skill2);
				PassiveSkills.Add(item2);
			}
			break;
		}
		case SkillTypeEnum.PositiveSkill:
		{
			if (PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1) != -1)
			{
				break;
			}
			ISkill skill = BattleActor._0024thC(_1);
			if (skill != null)
			{
				int num = PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1);
				if (num != -1)
				{
					PositiveSkills.get_Item(num)._0024Fub(_1, skill);
					break;
				}
				SkillWrap item = new SkillWrap(_1, skill);
				PositiveSkills.Add(item);
			}
			break;
		}
		}
	}
}
