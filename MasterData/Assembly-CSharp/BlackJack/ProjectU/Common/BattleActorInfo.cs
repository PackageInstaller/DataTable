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
	private readonly List<BufFuncType> _0024wzA = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_CanGuardAttack,
		BufFuncType.BufFuncType_PassiveGuardAttack
	};

	[CompilerGenerated]
	private bool _0024WzA;

	[CompilerGenerated]
	private int _0024xzA;

	[CompilerGenerated]
	private int _0024XzA;

	[CompilerGenerated]
	private int _0024yzA;

	[CompilerGenerated]
	private int _0024YzA;

	[CompilerGenerated]
	private ConfigDataCharacterInfo _0024zzA;

	[CompilerGenerated]
	private BattleActorChar _0024ZzA;

	[CompilerGenerated]
	private BattleTeamType _0024aZA;

	[CompilerGenerated]
	private MoveType _0024AZA;

	[CompilerGenerated]
	private int _0024bZA;

	[CompilerGenerated]
	private ControllerId _0024BZA;

	[CompilerGenerated]
	private ActorSign _0024cZA;

	[CompilerGenerated]
	private string _0024CZA;

	[CompilerGenerated]
	private int _0024dZA;

	[CompilerGenerated]
	private Grid2D _0024DZA;

	[CompilerGenerated]
	private Grid2D _0024eZA;

	[CompilerGenerated]
	private Vector3 _0024EZA;

	[CompilerGenerated]
	private int _0024fZA;

	[CompilerGenerated]
	private int _0024FZA;

	[CompilerGenerated]
	private int _0024gZA;

	[CompilerGenerated]
	private int _0024GZA;

	[CompilerGenerated]
	private int _0024hZA;

	[CompilerGenerated]
	private int _0024HZA;

	[CompilerGenerated]
	private int _0024iZA;

	[CompilerGenerated]
	private int _0024IZA;

	[CompilerGenerated]
	private int _0024jZA;

	[CompilerGenerated]
	private int _0024JZA;

	[CompilerGenerated]
	private int _0024kZA;

	[CompilerGenerated]
	private List<Buf> _0024KZA;

	[CompilerGenerated]
	private ActorSkillNormalAttackBase _0024lZA;

	public List<SkillWrap> PositiveSkills = new List<SkillWrap>();

	public List<SkillWrap> PrePositiveSkills;

	public List<SkillWrap> PassiveSkills = new List<SkillWrap>();

	public int m_tempSkillUseCnt;

	private SkillWrap _0024LZA;

	private ConfigDataCharacterShowInfo _0024mZA;

	private ConfigDataCharacterShowInfo _0024MZA;

	private Action<int, SkillTypeEnum, int, bool> _0024nZA;

	private Action<int, SkillTypeEnum, int, int> _0024NZA;

	public bool IsVisible
	{
		[CompilerGenerated]
		get
		{
			return _0024WzA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WzA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024xzA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024xzA = value;
		}
	}

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024XzA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024XzA = value;
		}
	}

	public int WeaponGradeId
	{
		[CompilerGenerated]
		get
		{
			return _0024yzA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024yzA = value;
		}
	}

	public int CharacterShowId
	{
		[CompilerGenerated]
		get
		{
			return _0024YzA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024YzA = value;
		}
	}

	public ConfigDataCharacterInfo CharacterInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024zzA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024zzA = value;
		}
	}

	public ConfigDataCharacterShowInfo CharacterShowInfo
	{
		get
		{
			if (_0024MZA != null)
			{
				return _0024MZA;
			}
			return _0024mZA;
		}
	}

	public BattleActorChar BattleActor
	{
		[CompilerGenerated]
		get
		{
			return _0024ZzA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZzA = value;
		}
	}

	public BattleTeamType TeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024aZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024aZA = value;
		}
	}

	public MoveType MoveType
	{
		[CompilerGenerated]
		get
		{
			return _0024AZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024AZA = value;
		}
	}

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024bZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024bZA = value;
		}
	}

	public ControllerId ControllerId
	{
		[CompilerGenerated]
		get
		{
			return _0024BZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024BZA = value;
		}
	}

	public ActorSign ActorSign
	{
		[CompilerGenerated]
		get
		{
			return _0024cZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024cZA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024CZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024CZA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024dZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024dZA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024DZA;
		}
		[CompilerGenerated]
		protected set
		{
			_0024DZA = value;
		}
	}

	public Grid2D RawLocation
	{
		[CompilerGenerated]
		get
		{
			return _0024eZA;
		}
		[CompilerGenerated]
		set
		{
			_0024eZA = value;
		}
	}

	public Vector3 Dir
	{
		[CompilerGenerated]
		get
		{
			return _0024EZA;
		}
		[CompilerGenerated]
		internal set
		{
			_0024EZA = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024fZA;
		}
		[CompilerGenerated]
		set
		{
			_0024fZA = value;
		}
	}

	public int MaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024FZA;
		}
		[CompilerGenerated]
		set
		{
			_0024FZA = value;
		}
	}

	public int Shield
	{
		[CompilerGenerated]
		get
		{
			return _0024gZA;
		}
		[CompilerGenerated]
		set
		{
			_0024gZA = value;
		}
	}

	public int MaxShield
	{
		[CompilerGenerated]
		get
		{
			return _0024GZA;
		}
		[CompilerGenerated]
		set
		{
			_0024GZA = value;
		}
	}

	public int ShieldLifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024hZA;
		}
		[CompilerGenerated]
		set
		{
			_0024hZA = value;
		}
	}

	public int PhysicAttackValue
	{
		[CompilerGenerated]
		get
		{
			return _0024HZA;
		}
		[CompilerGenerated]
		set
		{
			_0024HZA = value;
		}
	}

	public int PhysicDefendValue
	{
		[CompilerGenerated]
		get
		{
			return _0024iZA;
		}
		[CompilerGenerated]
		set
		{
			_0024iZA = value;
		}
	}

	public int MagicAttackValue
	{
		[CompilerGenerated]
		get
		{
			return _0024IZA;
		}
		[CompilerGenerated]
		set
		{
			_0024IZA = value;
		}
	}

	public int MagicDefendValue
	{
		[CompilerGenerated]
		get
		{
			return _0024jZA;
		}
		[CompilerGenerated]
		set
		{
			_0024jZA = value;
		}
	}

	public int ExtraHpBarCurIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024JZA;
		}
		[CompilerGenerated]
		set
		{
			_0024JZA = value;
		}
	}

	public int RiderShi
	{
		[CompilerGenerated]
		get
		{
			return _0024kZA;
		}
		[CompilerGenerated]
		set
		{
			_0024kZA = value;
		}
	}

	public List<Buf> Bufs
	{
		[CompilerGenerated]
		get
		{
			return _0024KZA;
		}
		[CompilerGenerated]
		set
		{
			_0024KZA = value;
		}
	}

	public ActorSkillNormalAttackBase NormalSkill
	{
		[CompilerGenerated]
		get
		{
			return _0024lZA;
		}
		[CompilerGenerated]
		private set
		{
			_0024lZA = value;
		}
	}

	public int NormalSkillId
	{
		get
		{
			if (NormalSkill != null)
			{
				return NormalSkill._0024AoC();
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
			BattleActor._0024kdC(out var , out m_tempSkillUseCnt, out var _2);
			if ( != null && (_0024LZA == null || _0024LZA.SkillId != ._0024AoC()))
			{
				_0024LZA = new SkillWrap(._0024AoC(), );
			}
			if (_2 != null && (_0024LZA == null || _0024LZA.SkillId != _2._0024AoC()))
			{
				_0024LZA = new SkillWrap(_2._0024AoC(), _2);
			}
			return _0024LZA;
		}
	}

	public bool IsNeedExtraAction => BattleActor._0024mbC();

	public bool IsNeedExtraMove => BattleActor._0024MbC();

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

	public CareerType CareerType => BattleActor._0024ibC();

	public void _0024Etb(BattleActorChar _1, int _1 = 0)
	{
		BattleActor = _1;
		CharacterId = BattleActor._0024QeC();
		WeaponGradeId = _1._0024wDC();
		CharacterShowId = _1._0024ReC();
		Name = ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId).NameStrKey);
		CharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
		if (_1 > 0)
		{
			CharacterShowId = _1;
		}
		if (CharacterShowId == 0)
		{
			CharacterShowId = CharacterInfo.CharacterShowId;
		}
		_0024mZA = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(CharacterShowId);
		_0024MZA = null;
		_0024Ftb(_1: true, ActorSign.ActorSign_Unknow, _1: true);
		bool? flag = null;
		if (TeamUtility.IsHostCamp(ActorId) && (_0024utb(SceneActorType.Facility) || _0024utb(SceneActorType.GroundBuff)))
		{
			flag = true;
		}
		_0024uTb(flag);
	}

	public void _0024ftb()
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
		_0024LZA = null;
	}

	public void _0024Ftb(bool _1 = true, ActorSign _1 = ActorSign.ActorSign_Unknow, bool _1 = false, bool _1 = true)
	{
		if (BattleActor == null)
		{
			return;
		}
		ActorId = BattleActor._0024EbC();
		Level = BattleActor._0024fbC();
		ActorSign = ((_1 != ActorSign.ActorSign_Unknow) ? _1 : BattleActor._0024gbC());
		if (_1)
		{
			if (_1)
			{
				Hp = BattleActor._0024fBC();
				Shield = BattleActor._0024cfC();
				RiderShi = ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(BattleActor._0024QeC());
			}
			else
			{
				Hp = BattleActor.GetCurrHp();
				Shield = BattleActor._0024BfC();
				RiderShi = BattleActor._0024GFC();
			}
			MaxHp = BattleActor._0024dBC();
			MaxShield = BattleActor._0024dfC();
			ShieldLifeTime = BattleActor._0024EfC();
		}
		MoveType = BattleActor._0024jI();
		_0024ytb(BattleActor._0024uBC());
		foreach (ActorBufBase item2 in BattleActor._0024uBC())
		{
			_0024xtb(item2._0024WK(), item2._0024wK(), item2._0024xK(), item2._0024Fl());
		}
		_0024Itb(_1);
		TeamType = BattleActor._0024kbC();
		TeamId = BattleActor._0024JbC();
		ControllerId = BattleActor._0024yfC();
		NormalSkill = BattleActor._0024UeC();
		PositiveSkills.Clear();
		foreach (ActorSkillBase item3 in BattleActor._0024JCC())
		{
			int num = item3._0024AoC();
			if (NormalSkill != null && NormalSkill._0024AoC() == num)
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
		BattleActor._0024kdC(out var _, out var _, out var _4);
		PassiveSkills.Clear();
		foreach (ActorPassiveSkill item4 in BattleActor._0024ydC())
		{
			if (item4 != _4)
			{
				SkillWrap item = new SkillWrap(item4._0024AoC(), item4);
				PassiveSkills.Add(item);
			}
		}
		_0024LZA = null;
		_0024jTb();
	}

	public void _0024gtb(bool _1 = true)
	{
		if (BattleActor == null)
		{
			return;
		}
		Location = BattleActor._0024pbC();
		if (_1)
		{
			RawLocation = BattleActor._0024pbC();
		}
		_0024ytb(BattleActor._0024uBC());
		foreach (ActorBufBase item in BattleActor._0024uBC())
		{
			_0024xtb(item._0024WK(), item._0024wK(), item._0024xK(), item._0024Fl());
		}
	}

	public void _0024Gtb()
	{
		BuffStoreValue storeValue = default;
		foreach (Buf buf in Bufs)
		{
			if (!(BattleActor._0024TBC(buf.BufInstanceId) is IActorBufStoreValueForShow actorBufStoreValueForShow))
			{
				continue;
			}
			int num = actorBufStoreValueForShow._0024EiC();
			IActorBufStoreValue actorBufStoreValue = null;
			foreach (Buf buf2 in Bufs)
			{
				if (num == buf2.BufId)
				{
					actorBufStoreValue = BattleActor._0024TBC(buf2.BufInstanceId) as IActorBufStoreValue;
					break;
				}
			}
			if (actorBufStoreValue == null)
			{
				Debug.LogError("storeValueBuff==null");
				continue;
			}
			storeValue.m_isStoreValue = true;
			storeValue.m_storeValue1 = actorBufStoreValue._0024rHC().m_storeValue1;
			storeValue.m_storeValue2 = actorBufStoreValue._0024rHC().m_storeValue2;
			storeValue.m_storeValue3 = actorBufStoreValue._0024rHC().m_storeValue3;
			storeValue.m_storeValue4 = actorBufStoreValue._0024rHC().m_storeValue4;
			storeValue.m_storeValue5 = actorBufStoreValue._0024rHC().m_storeValue5;
			buf.StoreValue = storeValue;
		}
	}

	public void _0024htb(int _1, int _1, int _1, int _1)
	{
		if (BattleActor != null)
		{
			Hp = _1;
			MaxHp = _1;
			if (BattleActor._0024ZEC())
			{
				Shield = _1;
				MaxShield = _1;
			}
		}
	}

	public void _0024Htb(int? _1)
	{
		if (BattleActor != null && BattleActor._0024ZEC())
		{
			if (!_1.HasValue)
			{
				Shield = BattleActor._0024BfC();
			}
			else
			{
				Shield = _1.Value;
			}
			MaxShield = BattleActor._0024dfC();
			ShieldLifeTime = BattleActor._0024EfC();
		}
	}

	public void _0024itb(int _1)
	{
		if (BattleActor != null)
		{
			RiderShi += _1;
			RiderShi = Mathf.Clamp(RiderShi, 0, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(BattleActor._0024QeC()));
		}
	}

	public void _0024Itb(bool _1 = true)
	{
		if (BattleActor != null)
		{
			Location = BattleActor._0024pbC();
			if (_1)
			{
				RawLocation = BattleActor._0024pbC();
			}
		}
	}

	public void _0024jtb(Grid2D? _1)
	{
		if (_1.HasValue)
		{
			RawLocation = _1.Value;
		}
		Location = RawLocation;
	}

	public void _0024Jtb()
	{
		RawLocation = Location;
	}

	public int _0024ktb()
	{
		return Math.Max(0, BattleActor._0024eEC()) / 1000;
	}

	public int _0024Ktb()
	{
		return (int)(long)BattleActor._0024WAC();
	}

	public int _0024ltb()
	{
		return (int)(long)BattleActor._0024XAC();
	}

	public void _0024Ltb(int _1)
	{
		_0024MZA = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
	}

	public void _0024mtb()
	{
		_0024MZA = null;
	}

	public bool _0024Mtb()
	{
		return BattleActor._0024ZEC();
	}

	public bool _0024ntb()
	{
		if (BattleActor._0024ZEC())
		{
			return Shield > 0;
		}
		return false;
	}

	public bool _0024Ntb(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return BattleTeamTypeRelationship._0024FyA(BattleActor, _1.BattleActor);
	}

	public bool _0024otb(BattleGrid _1)
	{
		ConfigDataBattleGridTypeInfo configDataBattleGridTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleGridTypeInfo((int)_1._0024BH());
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

	public bool _0024Otb()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024YtC(BattleActor);
	}

	public bool _0024ptb()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024ztC(BattleActor);
	}

	public bool _0024Ptb()
	{
		return Singleton<BattleManager>.Instance.mainBattle._0024aWA(BattleActor);
	}

	public bool _0024qtb()
	{
		if (TeamUtility.IsFriendTeamActorId(ActorId))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024eYC();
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

	public bool _0024Qtb()
	{
		if (!TeamUtility.IsFriendTeamActorId(ActorId))
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = Singleton<BattleManager>.Instance.mainBattle._0024eYC();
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

	public bool _0024rtb()
	{
		if (BattleActor._0024LbC())
		{
			return !BattleActor._0024qeC();
		}
		return false;
	}

	public bool _0024Rtb()
	{
		return BattleActor._0024DCC();
	}

	public bool _0024stb()
	{
		return BattleActor._0024PEC();
	}

	public bool _0024Stb()
	{
		if (BattleActor == null)
		{
			return false;
		}
		if (BattleActor._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			return battleTeamPlayer._0024NIA();
		}
		return false;
	}

	public bool _0024ttb(int _1)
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

	public SceneActorType _0024Ttb()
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

	public bool _0024utb(SceneActorType _1)
	{
		return (_1 & _0024Ttb()) != 0;
	}

	public bool _0024Utb()
	{
		if (BattleActor is BattleActorPlayer battleActorPlayer)
		{
			return battleActorPlayer._0024Nj();
		}
		return false;
	}

	public bool _0024vtb()
	{
		return BattleActor is BattleActorHuanShou;
	}

	public bool _0024Vtb()
	{
		return BattleActor is BattleActorSouShenMonsterRefiner;
	}

	public void _0024wtb(int _1, bool _1, bool _1)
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

	public Buf _0024Wtb(int _1)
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

	public void _0024xtb(int _1, int _1, int _1, int _1)
	{
		if (Bufs == null)
		{
			Bufs = new List<Buf>();
		}
		Buf buf = _0024Wtb(_1);
		if (buf == null)
		{
			buf = new Buf(_1, _1);
			Bufs.Add(buf);
		}
		buf.Level = _1;
		buf.LifeTime = _1;
	}

	public void _0024Xtb(int _1)
	{
		if (Bufs == null)
		{
			Bufs = new List<Buf>();
		}
		Buf buf = _0024Wtb(_1);
		if (buf != null)
		{
			Bufs.Remove(buf);
		}
	}

	public void _0024ytb(IEnumerable<ActorBufBase> _1)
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
				_0024Xtb(Bufs.get_Item(num).BufInstanceId);
			}
		}
	}

	public bool _0024Ytb(BattleActorInfo _1)
	{
		return BattleActor._0024BCC(_1.BattleActor);
	}

	public bool _0024ztb(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return BattleActor._0024cCC(_1.BattleActor);
	}

	public bool _0024Ztb()
	{
		return _0024aTb(FightLogicFlag.FightLogicFlag_BanCommonSkill);
	}

	public bool _0024aTb(FightLogicFlag _1)
	{
		bool result = false;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				if (BattleHelper._0024BUb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId), _1))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public List<ConfigDataActorBufInfo> _0024ATb(FightLogicFlag _1)
	{
		List<ConfigDataActorBufInfo> list = null;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (BattleHelper._0024BUb(configDataActorBufInfo, _1))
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

	public bool _0024bTb(BufFuncType _1)
	{
		bool flag = false;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				flag = BattleHelper._0024cUb(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId), _1);
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	[CanBeNull]
	public List<ConfigDataActorBufInfo> _0024BTb(BufFuncType _1)
	{
		List<ConfigDataActorBufInfo> list = null;
		if (Bufs != null)
		{
			foreach (Buf buf in Bufs)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (BattleHelper._0024cUb(configDataActorBufInfo, _1))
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

	public List<ActorBufBase> _0024cTb()
	{
		List<ActorBufBase> list = new List<ActorBufBase>();
		IEnumerable<ActorBufBase> collection = _0024CTb(FightLogicFlag.FightLogicFlag_Stun);
		list.AddRange(collection);
		collection = _0024CTb(FightLogicFlag.FightLogicFlag_JinBi);
		list.AddRange(collection);
		return list;
	}

	private IEnumerable<ActorBufBase> _0024CTb(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024acC(_1, _1, _1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	private IEnumerable<ActorBufBase> _0024dTb(BufFuncType _1)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024wBC(_1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	private IEnumerable<ActorBufBase> _0024DTb(List<BufFuncType> _1)
	{
		if (BattleActor != null)
		{
			return BattleActor._0024yBC(_1);
		}
		return EnumerableEmptyRefs.EmptyBufLst;
	}

	public bool _0024eTb()
	{
		foreach (ActorBufBase item in _0024DTb(_0024wzA))
		{
			if (!item._0024Nl())
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024ETb()
	{
		foreach (ActorBufBase item in BattleActor._0024uBC())
		{
			if (item._0024Ul(FightLogicFlag.FightLogicFlag_Petrified))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024fTb(Grid2D _1)
	{
		int _2;
		return _0024FTb(NormalSkillId, _1, Grid2D.Null, out _2);
	}

	public bool _0024FTb(int _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null)
	{
		_1 = 0;
		if (!_0024iTb(_1, out _1, _1))
		{
			return false;
		}
		if (!Singleton<BattleManager>.Instance.mainBattle._0024fWA(ControllerId, ActorId))
		{
			Debug.LogError("Cant Open Ctx!");
			return false;
		}
		bool flag = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1).GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf;
		if (!((!_0024utb(SceneActorType.FaBaoActor)) ? GameStaticVar.playerContext.ManualActionCtxMakeCastSkill(ControllerId, ActorId, _1, BattleActor._0024pbC(), flag ? RawLocation : _1, _1, out _1, _1) : GameStaticVar.playerContext.ManualActionCtxMakeCastFaBaoSkill(ControllerId, ActorId, _1, _1, _1, out _1)))
		{
			Debug.LogErrorFormat("Cast Skill Fail! Errcode {0}", _1);
			return false;
		}
		return true;
	}

	public CooperateAttackInfo _0024gTb()
	{
		return BattleActor._0024bEC();
	}

	public bool _0024GTb()
	{
		if (BattleActor != null)
		{
			return BattleActor._0024ufC();
		}
		Debug.LogErrorFormat("[ManualActionCtxOpen] BattleActor == null");
		return false;
	}

	public List<BattleGrid> _0024hTb(Grid2D _1)
	{
		BattleActorChar battleActor = BattleActor;
		if (battleActor != null)
		{
			if (_0024GTb())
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

	public bool _0024HTb(Grid2D _1)
	{
		if (Singleton<BattleManager>.Instance.mainBattle._0024fWA(ControllerId, ActorId))
		{
			return Singleton<BattleManager>.Instance.mainBattle._0024GWA(ControllerId, ActorId, _1);
		}
		return false;
	}

	public bool _0024iTb(int _1, out int _1, List<int> _1 = null)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!BattleActor._0024AdC(_1, out _1, _1))
		{
			return false;
		}
		return Singleton<BattleManager>.Instance.mainBattle._0024EWA(ControllerId, ActorId, out _1);
	}

	public void _0024ITb()
	{
		if (BattleActor != null)
		{
			PhysicAttackValue = (int)(long)BattleActor.GetAttack();
			PhysicDefendValue = (int)(long)BattleActor._0024WAC();
			MagicAttackValue = (int)(long)BattleActor.GetSpirit();
			MagicDefendValue = (int)(long)BattleActor._0024XAC();
		}
	}

	public void _0024jTb()
	{
		if (BattleActor != null)
		{
			ExtraHpBarCurIndex = BattleActor._0024FFC();
		}
	}

	public bool _0024JTb()
	{
		if (!BattleActor._0024dFC())
		{
			return false;
		}
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(BattleActor._0024DFC());
		if (configDataSelfBuildSectOrganInfo == null)
		{
			Debug.LogError($"organConfig==null OrganId:{BattleActor._0024DFC()}");
			return false;
		}
		return configDataSelfBuildSectOrganInfo.IsDynamicInvokeRange;
	}

	public string _0024kTb()
	{
		foreach (ActorBufBase item in BattleActor._0024wBC(BufFuncType.BufFuncType_PassiveGuardAttack))
		{
			if (!item._0024CgC() || !(item is ActorBufPassiveGuardAttack actorBufPassiveGuardAttack))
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

	public BattleGrid _0024KTb()
	{
		return BattleActor._0024WbC();
	}

	public ActorSkillBase _0024lTb(int _1)
	{
		foreach (SkillWrap positiveSkill in PositiveSkills)
		{
			ISkill skill = positiveSkill._0024Cub(_1);
			if (skill != null)
			{
				return skill as ActorSkillBase;
			}
		}
		if (NormalSkillId == _1)
		{
			return NormalSkill;
		}
		return BattleActor._0024XCC(_1);
	}

	public ActorSkillBase _0024LTb(int _1)
	{
		if (PrePositiveSkills == null)
		{
			return null;
		}
		foreach (SkillWrap prePositiveSkill in PrePositiveSkills)
		{
			ISkill skill = prePositiveSkill._0024Cub(_1);
			if (skill != null)
			{
				return skill as ActorSkillBase;
			}
		}
		return null;
	}

	public void _0024mTb()
	{
		if (PrePositiveSkills != null)
		{
			PrePositiveSkills.Clear();
		}
	}

	public int _0024MTb(int _1)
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

	public ActorPassiveSkill _0024nTb(int _1)
	{
		foreach (SkillWrap passiveSkill in PassiveSkills)
		{
			ISkill skill = passiveSkill._0024Cub(_1);
			if (skill != null)
			{
				return skill as ActorPassiveSkill;
			}
		}
		return BattleActor._0024ZdC(_1);
	}

	public List<BattleGridInfo4Move> _0024NTb()
	{
		if (BattleActor._0024OeC())
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		return BattleActor._0024JEC();
	}

	public List<BattleGridInfo4Attack> _0024oTb()
	{
		return BattleActor._0024xeC();
	}

	public List<BattleGridInfo4Select> _0024OTb()
	{
		return BattleActor._0024lEC();
	}

	public List<BattleGridInfo4Move> _0024pTb()
	{
		if (BattleActor._0024OeC())
		{
			return EnumerableEmptyRefs.Empty4MoveGridLst;
		}
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState && battleActor != null)
		{
			if (!battleActor._0024LbC())
			{
				return BattleActor._0024EEC();
			}
			if (battleActor._0024ufC())
			{
				return battleActor._0024zI();
			}
		}
		return BattleActor._0024EEC();
	}

	public List<BattleGridInfo4Attack> _0024PTb()
	{
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState)
		{
			if (battleActor == null)
			{
				return BattleActor._0024mEC();
			}
			return battleActor._0024Aj();
		}
		return _0024oTb();
	}

	public List<BattleGridInfo4Select> _0024qTb()
	{
		BattleActorChar battleActor = BattleActor;
		if (BattleStaticVar.isInMainBattleState)
		{
			if (battleActor != null)
			{
				if (!battleActor._0024LbC())
				{
					return battleActor._0024kEC().ToList();
				}
				if (battleActor._0024ufC())
				{
					return battleActor._0024ZI().ToList();
				}
			}
			return BattleActor._0024kEC().ToList();
		}
		return BattleActor._0024lEC().ToList();
	}

	public BattleGrid _0024QTb(BattleGrid _1, Grid2D _1)
	{
		return BattleActor._0024yeC(_1, _1);
	}

	public List<BattleGrid> _0024rTb()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		if (BattleActor is BattleActorFacilitie)
		{
			BattleActorFacilitie battleActorFacilitie = BattleActor as BattleActorFacilitie;
			list.AddRange(battleActorFacilitie.OccupyGrids);
		}
		else
		{
			BattleGrid battleGrid = BattleActor._0024WbC();
			list.Add(battleGrid);
			if (BattleActor._0024LI())
			{
				list.AddRange(battleGrid._0024lH());
			}
		}
		return list;
	}

	public BattleActorInfo _0024RTb(BattleActorInfo _1)
	{
		BattleActorChar battleActorChar = BattleActor._0024aEC(_1.BattleActor);
		if (battleActorChar != null)
		{
			return BattleActorInfoManager.Instance.GetActor(battleActorChar._0024EbC());
		}
		return null;
	}

	public BattleActorInfo _0024sTb(BattleActorInfo _1, ActorSkillBase _1)
	{
		BattleActorChar battleActorChar = BattleActor._0024BEC(_1.BattleActor, _1, out var _);
		if (battleActorChar != null)
		{
			return BattleActorInfoManager.Instance.GetActor(battleActorChar._0024EbC());
		}
		return null;
	}

	public long _0024STb()
	{
		return BattleActor._0024lbC();
	}

	public int _0024tTb()
	{
		int result = 0;
		if (BattleActor != null)
		{
			ICommonActorCompDivineWeapon commonActorCompDivineWeapon = BattleActor._0024kAC();
			if (commonActorCompDivineWeapon != null)
			{
				result = commonActorCompDivineWeapon._0024FJC();
			}
		}
		return result;
	}

	public bool _0024TTb()
	{
		return BattleActor._0024wI();
	}

	public void _0024uTb(bool? _1 = null)
	{
		IsVisible = _1 ?? _0024TTb();
	}

	public int _0024UTb()
	{
		return (BattleActor as BattleActorHuanShou)._0024kj();
	}

	public int _0024vTb()
	{
		return (BattleActor as BattleActorHuanShou)._0024Kj();
	}

	public void _0024VTb(int _1, SkillTypeEnum _1, int _1, bool _1)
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
					ISkill skill2 = BattleActor._0024ZdC(_1);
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
					ISkill skill = BattleActor._0024XCC(_1);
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

	public void _0024wTb(int _1, SkillTypeEnum _1, int _1, int _1)
	{
		if (_1 != ActorId)
		{
			return;
		}
		if (NormalSkill != null && (NormalSkill._0024AoC() == _1 || NormalSkill._0024AoC() == _1))
		{
			NormalSkill = BattleActor._0024UeC();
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
			ISkill skill2 = BattleActor._0024ZdC(_1);
			if (skill2 != null)
			{
				int num2 = PassiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1);
				if (num2 != -1)
				{
					PassiveSkills.get_Item(num2)._0024bub(_1, skill2);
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
			ISkill skill = BattleActor._0024XCC(_1);
			if (skill != null)
			{
				int num = PositiveSkills.FindIndex((SkillWrap skillWrap) => skillWrap.SkillId == _1);
				if (num != -1)
				{
					PositiveSkills.get_Item(num)._0024bub(_1, skill);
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
