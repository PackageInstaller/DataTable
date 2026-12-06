using System;
using System.Collections.Generic;
using Animancer;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;
using behaviac;

namespace GameLogic.GameModules.CombatModule;

public class DCombater : SignalManager
{
	private class EffectState
	{
		public Transform bindPoint;

		public string bindPointName;

		public bool followPos;

		public bool followRot;

		public DCombatDefine.EffectSource source;
	}

	private class SkillAuxInfo
	{
		public SkillAction SkillAction;

		public SkillAuxData AuxData;

		public bool Init(SkillAction in_SkillAction)
		{
			if (in_SkillAction != null && in_SkillAction.AuxData != null)
			{
				SkillAction = in_SkillAction;
				AuxData = SkillAuxData.Create(in_SkillAction.AuxData);
				return AuxData != null;
			}
			return false;
		}
	}

	public static readonly string NAME_ALIAS_RAGE_BALL = "RageBall";

	public static readonly string NAME_ALIAS_HEAL_BALL = "HealBall";

	public static readonly string NAME_ALIAS_SLP_BALL = "SlpBall";

	private static readonly float _TIME_ARMOR_HIT_EFFECT_TIME = 1f;

	private static readonly int _MAX_AUX_INVOKE_PER_UPDATE = 20;

	private static readonly int _MAX_BUFF_CREATE_PER_UPDATE = 20;

	private static readonly int _MAX_BULLET_CREATE_PER_UPDATE = 20;

	private DCombatCore _core;

	private DCombaterState _curState;

	private CharacterAttribute _attributes;

	private Dictionary<int, DCombatSkill> _skillState = new Dictionary<int, DCombatSkill>();

	private List<SkillAuxInfo> _skillAuxPool = new List<SkillAuxInfo>();

	private Dictionary<int, int> _skillActionTransition;

	private Dictionary<int, DCombatBuff> _buffPool = new Dictionary<int, DCombatBuff>();

	private List<int> _buffPoolRemoveUsage = new List<int>();

	private Dictionary<CommonEffect, EffectState> _effectPool = new Dictionary<CommonEffect, EffectState>();

	private Dictionary<CommonEffect, int> _dictBuffEffect = new Dictionary<CommonEffect, int>();

	private Dictionary<CommonEffect, string> _dictBuffEffectParam = new Dictionary<CommonEffect, string>();

	private Dictionary<ModelMatModifier, int> _dictBuffMatModify = new Dictionary<ModelMatModifier, int>();

	private CommonEffect _hitEffectBySuffer;

	private List<GameData_BulletMech> _listEquipBulletMech = new List<GameData_BulletMech>();

	private Dictionary<int, string> _auxParams = new Dictionary<int, string>();

	private DCombaterAnalysis _analysis;

	private int _rp;

	private int _slp;

	private int _lockedRp;

	private float _timeScale = 1f;

	private float _timeScaleTimeLeft;

	private float _bulletTimeScale = 1f;

	private float _bulletTimeScaleTimeLeft;

	private float _combatTimeScale = 1f;

	private float _actionTimeScale = 1f;

	private float _actionTimeScaleTimeLeft;

	private int _stateNum;

	private float _lastManualTime;

	public float SwitchCD;

	public int CounterAttackID;

	private Dictionary<string, Agent> _dictSkillAuxAgent = new Dictionary<string, Agent>();

	public List<DCombatBuffLockRp> lockRpBuffs = new List<DCombatBuffLockRp>();

	private Dictionary<string, int> _dictSkillUsageCountBonus = new Dictionary<string, int>();

	private float _longPressMarkAngle = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_MARK_ANGLE);

	private float _longPressMarkRange = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_MARK_RANGE);

	private int _weight;

	private float _stamina;

	private int _tough;

	private float _outToughTimeLeft;

	private Dictionary<CharacterAttribKey, List<DCombatBuffChangeAttrOnCalc>> _tempCalcValueAfterBuffDict = new Dictionary<CharacterAttribKey, List<DCombatBuffChangeAttrOnCalc>>();

	private int _hate;

	private ModelMatModifier _armorMM;

	private float _armorMMTime;

	private Dictionary<string, float> _dictBuffEnhance = new Dictionary<string, float>();

	private Dictionary<int, float> _dictRpGainRatioToTeam = new Dictionary<int, float>();

	public int ShieldBreakCounter;

	private List<int> _listShieldBreakAdd = new List<int>();

	private Dictionary<int, int> _reactionDamageBonus = new Dictionary<int, int>();

	private Dictionary<int, int> _tempAttributes = new Dictionary<int, int>();

	private Dictionary<int, int> _weakElementBonus = new Dictionary<int, int>();

	private List<DCombater> _pushOthers = new List<DCombater>();

	private float _pushTime = -1f;

	private int _tmpAuxCounter;

	private Dictionary<int, int> _buffCounters = new Dictionary<int, int>();

	private int _bulletCounter;

	private List<GameData_BulletMech> _tempListBulletMech = new List<GameData_BulletMech>();

	private List<DCombatBuff> _tempConfirmHitBuff = new List<DCombatBuff>();

	private List<DCombater> _dsCombaters = new List<DCombater>();

	private List<DCombatBuffDamageShare> _tempConfirmHitBuffDamageShare = new List<DCombatBuffDamageShare>();

	private List<DCombater> _tempBuffCombaters = new List<DCombater>();

	private List<DCombater> _tempCreateBuff1 = new List<DCombater>();

	private List<DCombater> _tempCreateBuff2 = new List<DCombater>();

	private List<DCombatBuff> _tempListBuff2 = new List<DCombatBuff>();

	private List<DCombatBuff> _tempListSetBuffLifeOfAlias = new List<DCombatBuff>();

	private List<DCombatBuff> _tempAddBuffCountOfAlias = new List<DCombatBuff>();

	private List<DCombatBuff> _tempExpandBuffTime = new List<DCombatBuff>();

	private List<DCombatBuff> _tempGetBuffMaxCount = new List<DCombatBuff>();

	private List<DCombatBuffChangeBuffCycle> _tempGetBuffCycle = new List<DCombatBuffChangeBuffCycle>();

	private List<DCombatBuff> _tempGetElementEndureAfterBuff = new List<DCombatBuff>();

	private List<DCombatBuffElementChange> _tempElementChangeBuffs = new List<DCombatBuffElementChange>();

	private List<DCombatBuffSpeedRatio> _tempResetSpeedRatio = new List<DCombatBuffSpeedRatio>();

	private List<DCombatBuff> _tempUpdateBuff = new List<DCombatBuff>();

	private List<CommonEffect> _tempEffectList = new List<CommonEffect>();

	private List<DCombatTeam> _listPlayerTeam = new List<DCombatTeam>();

	private Dictionary<string, (string, List<int>, List<int>, List<string>)> _bullet2Ball = new Dictionary<string, (string, List<int>, List<int>, List<string>)>
	{
		{
			"RageBullet",
			(NAME_ALIAS_RAGE_BALL, GlobalConfig.RageBallId, GlobalConfig.RageBallPer, GlobalConfig.RageBallRes)
		},
		{
			"HealBullet",
			(NAME_ALIAS_HEAL_BALL, GlobalConfig.HealBallId, GlobalConfig.HealBallPer, GlobalConfig.HealBallRes)
		},
		{
			"SlpBullet",
			(NAME_ALIAS_SLP_BALL, GlobalConfig.SlpBallId, GlobalConfig.SlpBallPer, GlobalConfig.SlpBallRes)
		}
	};

	public DCombatCore Core => _core;

	public CharacterAttribute BaseAttributes => _attributes;

	public DCombaterAnalysis Analysis => _analysis;

	public int elementType => BindChar?.Data?.element_type.ToInt() ?? (-1);

	public int Slp => _slp;

	public int weight => _weight;

	public Character BindChar
	{
		get
		{
			if (!(_core != null))
			{
				return null;
			}
			return _core.BindChar;
		}
	}

	public bool Valid
	{
		get
		{
			if (BindChar != null && BindChar.Active)
			{
				return State != DCombatDefine.State.Null;
			}
			return false;
		}
	}

	public bool Alive
	{
		get
		{
			if (BindChar != null)
			{
				return Hp > 0;
			}
			return false;
		}
	}

	public bool InvalidOrFail
	{
		get
		{
			if (Valid)
			{
				return State == DCombatDefine.State.Fail;
			}
			return true;
		}
	}

	public bool Cloaking
	{
		get
		{
			if (!(_core == null))
			{
				return _core.cloaking > 0;
			}
			return false;
		}
	}

	public bool InManual
	{
		get
		{
			if (_core != null)
			{
				return _core.InManual;
			}
			return false;
		}
	}

	public bool IsPlayer { get; set; }

	public bool IsSupporter
	{
		get
		{
			if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().InDevPlay)
			{
				return false;
			}
			if (Camp == Camp.Red)
			{
				GameData_Character data = Data;
				if (data != null && data.type == 2)
				{
					GameData_Character data2 = Data;
					if (data2 == null)
					{
						return false;
					}
					return data2.alias?.LineSpliteContain_and("Supporter") == true;
				}
			}
			return false;
		}
	}

	public float Stamina => _stamina;

	public float StaminaMax
	{
		get
		{
			if (!(BindChar != null) || !(BindChar.Data.stamina >= 1f))
			{
				return 1f;
			}
			return BindChar.Data.stamina;
		}
	}

	public int Tough
	{
		get
		{
			return _tough;
		}
		set
		{
			_tough = value;
			if (_tough <= 0)
			{
				OutTough();
			}
		}
	}

	public int MaxTough
	{
		get
		{
			if (!(BindChar != null))
			{
				return 0;
			}
			return BindChar.MaxTough;
		}
	}

	public float ToughRatio
	{
		get
		{
			if (MaxTough <= 0)
			{
				return 0f;
			}
			return (float)Tough / (float)MaxTough;
		}
	}

	public int ToughRecover
	{
		get
		{
			if (!(BindChar != null))
			{
				return 0;
			}
			return BindChar.ToughRecover;
		}
	}

	public float ToughWeakTime
	{
		get
		{
			if (!(BindChar != null))
			{
				return 0f;
			}
			return BindChar.ToughWeakTime;
		}
	}

	public int ToughAttack
	{
		get
		{
			if (!(BindChar != null))
			{
				return 0;
			}
			return BindChar.Data.toughnessAtk;
		}
	}

	public int ToughDefence
	{
		get
		{
			if (!(BindChar != null))
			{
				return 0;
			}
			return BindChar.ToughDefence;
		}
	}

	public int ToughBuffId
	{
		get
		{
			if (!(BindChar != null))
			{
				return 0;
			}
			return BindChar.ToughArmorLevel + GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_TOUGHNESS_ARMORBUFF);
		}
	}

	public Dictionary<int, DCombatSkill> SkillState => _skillState;

	public Dictionary<int, DCombatBuff> BuffPool => _buffPool;

	public int StateNum => _stateNum;

	public GameData_Character Data { get; }

	public DCombater SkillTarget
	{
		get
		{
			if (!(_core != null))
			{
				return null;
			}
			return _core.SkillTarget;
		}
	}

	public Collider TargetHitBody
	{
		get
		{
			if (!(_core != null))
			{
				return null;
			}
			return _core.HitCollider;
		}
	}

	public DCombater SearchTarget
	{
		get
		{
			if (!(_core != null))
			{
				return null;
			}
			return _core.SearchTarget;
		}
	}

	public DCombater Owner { get; set; }

	public DCombatTeam Team { get; set; }

	public DCombaterState CurState => _curState;

	public bool Started { get; set; }

	public bool InChasing { get; set; }

	public bool InFighting { get; set; }

	public Camp Camp
	{
		get
		{
			if (!(_core != null))
			{
				return Camp.Void;
			}
			return _core.Camp;
		}
	}

	public long Hp
	{
		get
		{
			if (!(_core != null))
			{
				return 0L;
			}
			return _core.Hp;
		}
	}

	public float MaxSwitchCD => GetAttributeValue(CharacterAttribKey.SwitchCD).ToFloat10000();

	public float HpRatio
	{
		get
		{
			if (MaxHp > 0)
			{
				return (float)Hp / (float)MaxHp;
			}
			return 0f;
		}
	}

	public int HpRatio10000 => (int)(HpRatio * 10000f);

	public int Rp => _rp;

	public int SoulLinkPoint => _slp;

	public int ShieldPoint
	{
		get
		{
			if (!(_core != null))
			{
				return 0;
			}
			return _core.ShieldPoint;
		}
	}

	public long MaxHp
	{
		get
		{
			long num = GetAttributeValue(CharacterAttribKey.HP);
			if (num < 1)
			{
				num = 1L;
			}
			return num;
		}
		set
		{
			long num = _attributes.Get(CharacterAttribKey.HP);
			if (_core != null)
			{
				_core.attributes.Set(CharacterAttribKey.HP, (int)(value - num));
			}
		}
	}

	public int MaxRp => GetAttributeValue(CharacterAttribKey.RP);

	public int MaxSlp => GetAttributeValue(CharacterAttribKey.SlpMax);

	public int MaxShieldPoint
	{
		get
		{
			if (_core == null)
			{
				return 0;
			}
			int num = _attributes.Get(CharacterAttribKey.ShieldPoint) + _core.attributes.Get(CharacterAttribKey.ShieldPoint) + _core.GetShieldPointShellPoint();
			if (ShieldBreakCounter > 0 && _listShieldBreakAdd.Count > 0)
			{
				int num2 = Mathf.Min(_listShieldBreakAdd.Count, ShieldBreakCounter);
				for (int i = 0; i < num2; i++)
				{
					num += _listShieldBreakAdd.get_Item(i);
				}
			}
			var (min, max) = DCombatDefine.AttrRanges.get_Item(CharacterAttribKey.ShieldPoint);
			return num.Between(min, max);
		}
	}

	public int Hate => _hate;

	public int GhostInvincible
	{
		get
		{
			if (!(_core == null))
			{
				return _core.GetGhostInvincibleLevel();
			}
			return 0;
		}
	}

	public float TimeScale => _timeScale;

	public float CombatTimeScale => _combatTimeScale;

	public float TimeScaleTimeLeft => _timeScaleTimeLeft;

	public float ActionTimeScale => _actionTimeScale;

	public float ActionTimeScaleTimeLeft => _actionTimeScaleTimeLeft;

	public DCombatDefine.State State => _curState?.Type ?? DCombatDefine.State.Null;

	public byte Priority => _curState?.Priority ?? 0;

	public bool CanFinish
	{
		get
		{
			if (_curState != null)
			{
				return _curState.CanFinish;
			}
			return false;
		}
	}

	public VecInt2 ElementEndureValue
	{
		get
		{
			if (!(_core == null))
			{
				return _core.CurrentElementEndure;
			}
			return VecInt2.minusOne;
		}
	}

	public bool IsInShieldPoint => HasBuffOfAlias("ShieldPoint");

	public bool IsHoldUpCharacter
	{
		get
		{
			if (BindChar != null)
			{
				return BindChar.IsHoldUpCharacter;
			}
			return false;
		}
	}

	public int GetAttributeValue(CharacterAttribKey key)
	{
		int val = _attributes.Get(key) + ((_core != null) ? _core.attributes.Get(key) : 0);
		val = CalcValueAfterBuff(val, key);
		if (DCombatDefine.AttrRanges.ContainsKey(key))
		{
			(int, int) tuple = DCombatDefine.AttrRanges.get_Item(key);
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			val = val.Between(item, item2);
		}
		return val;
	}

	public int CalcValueAfterBuff(int val, CharacterAttribKey key)
	{
		if (!_tempCalcValueAfterBuffDict.ContainsKey(key))
		{
			_tempCalcValueAfterBuffDict.Add(key, new List<DCombatBuffChangeAttrOnCalc>());
		}
		List<DCombatBuffChangeAttrOnCalc> list = _tempCalcValueAfterBuffDict.get_Item(key);
		GetBuffOfType2(70, list);
		foreach (DCombatBuffChangeAttrOnCalc item in list)
		{
			if (item.key == key)
			{
				val += item.GetCalcValue();
			}
		}
		list.Clear();
		return val;
	}

	public int GetSpecialValue(string key)
	{
		int result = 0;
		if (key == DCombatDefine.SpecialAttributeKey.RpRatio.ToString())
		{
			result = _core.Self.Rp * 10000 / _core.Self.MaxRp;
		}
		else if (key == DCombatDefine.SpecialAttributeKey.HpRatio.ToString())
		{
			result = _core.Self.HpRatio10000;
		}
		else if (key == DCombatDefine.SpecialAttributeKey.LostHpRatio.ToString())
		{
			result = 10000 - _core.Self.HpRatio10000;
		}
		else if (key == DCombatDefine.SpecialAttributeKey.Rp.ToString())
		{
			result = _core.Self.Rp;
		}
		else if (key == DCombatDefine.SpecialAttributeKey.Hp.ToString())
		{
			result = (int)_core.Self.Hp;
		}
		else if (key == DCombatDefine.SpecialAttributeKey.LostHp.ToString())
		{
			result = (int)(_core.Self.MaxHp - _core.Self.Hp);
		}
		else if (key == DCombatDefine.SpecialAttributeKey.BonusAttack.ToString())
		{
			result = ((_core != null) ? _core.attributes.Get(CharacterAttribKey.Attack) : 0);
		}
		else if (key == DCombatDefine.SpecialAttributeKey.BonusAttackRatio.ToString())
		{
			result = (int)((float)((_core != null) ? _core.attributes.Get(CharacterAttribKey.Attack) : 0) / (float)_attributes.Get(CharacterAttribKey.Attack) * 10000f);
		}
		return result;
	}

	public void AddHate(int change)
	{
		_hate += change;
	}

	public DCombater(Character bindChar, Camp camp)
	{
		_attributes = bindChar.GetBaseAttribute();
		_stateNum = 1;
		Data = bindChar.Data;
		bindChar.ActiveModel.enabled = false;
		bindChar.ActiveModel.EnableRootMotion = true;
		if (bindChar.Token != 0)
		{
			Owner = Singleton<DCombatManager>.Get().GetAliveCombater(bindChar.Token);
			if (Owner?.BindChar != null)
			{
				bindChar.SetLevel(Owner.BindChar.Level);
			}
		}
		if (camp == Camp.Blue && Owner == null)
		{
			Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
			if (currentDungeon != null && currentDungeon.DungeonContext != null && currentDungeon.DungeonContext.DungeonGameData != null && currentDungeon.DungeonContext.DungeonGameData.subType == 14)
			{
				Singleton<RogueManager>.Get().GetRogueFightParam(out var out_hp, out var out_attack, out var out_defence);
				int x = _attributes.Get(CharacterAttribKey.HP);
				_attributes.Set(CharacterAttribKey.HP, x.Multi(out_hp));
				x = _attributes.Get(CharacterAttribKey.Attack);
				_attributes.Set(CharacterAttribKey.Attack, x.Multi(out_attack));
				x = _attributes.Get(CharacterAttribKey.Defence);
				_attributes.Set(CharacterAttribKey.Defence, x.Multi(out_defence));
				GameData_Rogue gameData_Rogue = Singleton<RogueManager>.Get().GetGameData_Rogue();
				if (gameData_Rogue != null)
				{
					bindChar.SetLevel(gameData_Rogue.SuggestLevel);
				}
			}
			else if (currentDungeon != null && currentDungeon.DungeonContext != null && currentDungeon.DungeonContext.DungeonGameData != null && currentDungeon.DungeonContext.DungeonGameData.subType == 15)
			{
				GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
				if (abyssStageData != null)
				{
					int x2 = _attributes.Get(CharacterAttribKey.HP);
					_attributes.Set(CharacterAttribKey.HP, x2.Multi(abyssStageData.HP.ToFloat10000()));
					x2 = _attributes.Get(CharacterAttribKey.Attack);
					_attributes.Set(CharacterAttribKey.Attack, x2.Multi(abyssStageData.Attack.ToFloat10000()));
					x2 = _attributes.Get(CharacterAttribKey.Defence);
					_attributes.Set(CharacterAttribKey.Defence, x2.Multi(abyssStageData.Defend.ToFloat10000()));
				}
				bindChar.SetLevel(Singleton<AbyssManager>.Get().GetAbyssLevelRange().x);
			}
		}
		_slp = _attributes.Get(CharacterAttribKey.SlpBase);
		_weight = Data.weight;
		if (bindChar.Data != null)
		{
			_rp = bindChar.Data.startRp;
			_hate = bindChar.Data.hate;
		}
		_stamina = 0f;
		_core = bindChar.GetComponent<DCombatCore>();
		if (_core != null)
		{
			UnityEngine.Object.DestroyImmediate(_core);
		}
		_core = bindChar.gameObject.AddComponent<DCombatCore>();
		_core.attributes = bindChar.GetBonusAttributes();
		int attackType = Data.attackType;
		GameData_Equip gameData_Equip = bindChar?.OwnerBuddy?.EquipWear?.CoreData;
		List<Skill> list = new List<Skill>(bindChar.SkillSystem.Selected);
		if (bindChar.OwnerBuddy != null)
		{
			if (gameData_Equip != null && gameData_Equip.charType == attackType)
			{
				List<Skill> coreSkill = bindChar.OwnerBuddy.EquipWear.CoreSkill;
				if (coreSkill != null)
				{
					for (int i = 0; i < coreSkill.Count; i++)
					{
						if (coreSkill.get_Item(i) != null)
						{
							list.Add(coreSkill.get_Item(i));
						}
					}
				}
			}
			List<Skill> list2 = bindChar?.OwnerBuddy?.EquipWear?.SuitSkills;
			if (list2 != null)
			{
				list.AddRange(list2);
			}
			bindChar.ActiveModel.AddCallbackLookup("ShowStep", Callback_ShowStep);
		}
		_listEquipBulletMech.Clear();
		List<string> list3 = new List<string>();
		GameData_EquipAwake gameData_EquipAwake = null;
		if (bindChar.OwnerBuddy != null && bindChar.OwnerBuddy.EquipWear != null && gameData_Equip != null && gameData_Equip.charType == attackType)
		{
			bindChar.OwnerBuddy.EquipWear.GetCoreBulletMech(list3);
			gameData_EquipAwake = bindChar.OwnerBuddy.EquipWear.GetCoreAwakeData();
		}
		if (gameData_EquipAwake != null)
		{
			for (int j = 0; j < list3.Count; j++)
			{
				if (list3.get_Item(j).IsNullOrEmpty())
				{
					continue;
				}
				string[] array = list3.get_Item(j).Split(';');
				if (array.Length == 2 && (array[0].IsNullOrEmpty(containUnderLine: true) || IsSkillAliasHave(list, array[0])))
				{
					GameData_BulletMech data = Singleton<DataHub>.Get().GetData<GameData_BulletMech>(array[1].ToInt() + gameData_EquipAwake.level);
					if (data != null)
					{
						_listEquipBulletMech.Add(data);
					}
				}
			}
		}
		list3.Clear();
		if (bindChar.OwnerBuddy != null && bindChar.OwnerBuddy.EquipWear != null)
		{
			bindChar.OwnerBuddy.EquipWear.GetSuitBulletMech(list3);
		}
		for (int k = 0; k < list3.Count; k++)
		{
			if (list3.get_Item(k).IsNullOrEmpty())
			{
				continue;
			}
			string[] array2 = list3.get_Item(k).Split(';');
			if (array2.Length == 2 && (array2[0].IsNullOrEmpty() || IsSkillAliasHave(list, array2[0])))
			{
				GameData_BulletMech data2 = Singleton<DataHub>.Get().GetData<GameData_BulletMech>(array2[1].ToInt());
				if (data2 != null)
				{
					_listEquipBulletMech.Add(data2);
				}
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			Skill skill = list.get_Item(l);
			if (skill != null)
			{
				AddSkill(skill);
			}
		}
		Subscribe<Combat_EffectInitByParent>(Callback_EffectInitByParent);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDisableMainCameraOver>(Callback_EffectDisableMainCameraOver);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectInScene>(Callback_EffectInScene);
		_core.Init(this);
		_core.SetCamp(camp);
		_listShieldBreakAdd.Clear();
		if (BindChar != null && BindChar.Data != null && !BindChar.Data.shieldPointAddAfterBreak.IsNullOrEmpty())
		{
			string[] array3 = BindChar.Data.shieldPointAddAfterBreak.Split('|');
			for (int m = 0; m < array3.Length; m++)
			{
				_listShieldBreakAdd.Add(array3[m].ToInt());
			}
		}
		_reactionDamageBonus.Clear();
		for (int n = 5; n <= 20; n++)
		{
			_reactionDamageBonus.Add(n, 0);
		}
		if (BindChar != null && BindChar.DdgnExtrInfo != null && BindChar.DdgnExtrInfo.BuffGroupId != 0)
		{
			CreateBuffGroup(BindChar.DdgnExtrInfo.BuffGroupId);
		}
		_analysis = new DCombaterAnalysis(this);
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null && dungeonContext.DungeonGameData != null)
			{
				if (!dungeonContext.DungeonGameData.startBuffGroupPlayer.IsNullOrEmpty() && camp == Camp.Red && Data.type != 14 && Data.type != 5)
				{
					foreach (int item in dungeonContext.DungeonGameData.startBuffGroupPlayer.ParseIntFromStr_cache())
					{
						CreateBuffGroup(item);
					}
				}
				if (!dungeonContext.DungeonGameData.startBuffGroupMonster.IsNullOrEmpty() && camp == Camp.Blue && Data.type != 14 && Data.type != 5)
				{
					foreach (int item2 in dungeonContext.DungeonGameData.startBuffGroupMonster.ParseIntFromStr_cache())
					{
						CreateBuffGroup(item2);
					}
				}
			}
		}
		if (Data.type != 14 && Data.type != 5)
		{
			if (Camp == Camp.Red)
			{
				foreach (int extraRedBuffGroupId in Singleton<DCombatManager>.Get().ExtraRedBuffGroupIds)
				{
					CreateBuffGroup(extraRedBuffGroupId);
				}
			}
			else if (Camp == Camp.Blue)
			{
				foreach (int extraBlueBuffGroupId in Singleton<DCombatManager>.Get().ExtraBlueBuffGroupIds)
				{
					CreateBuffGroup(extraBlueBuffGroupId);
				}
			}
		}
		if (Camp == Camp.Red)
		{
			foreach (int abyssStampBuffGroupId in Singleton<DCombatManager>.Get().AbyssStampBuffGroupIds)
			{
				CreateBuffGroup(abyssStampBuffGroupId);
			}
		}
		if (IsSupporter)
		{
			CheckSkillAux(1, this, null);
		}
	}

	public void Destroy(bool isQuit)
	{
		Dispose();
		if (_curState != null)
		{
			_curState.isQuit = isQuit;
			_curState.Dispose();
			_curState = null;
		}
		clearModelMatModifyer();
		if (Camp == Camp.Blue && _analysis != null)
		{
			_analysis.Destroy();
			_analysis = null;
		}
		CommonModel commonModel = ((_core != null) ? _core.BindChar.ActiveModel : null);
		if (commonModel != null)
		{
			commonModel.ResetEffectLookup();
			commonModel.ResetCallbackLookup();
			commonModel.ResetAllMatProperty();
			commonModel.ClearEffects();
			commonModel.enabled = true;
		}
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (!(item.Key == null) && !(item.Key.gameObject == null))
			{
				if (item.Value.followPos)
				{
					item.Key.Term();
				}
				else
				{
					item.Key.ManualUpdate = false;
				}
				Singleton<SignalManager>.Get().Find<Signal_Combat__CombaterEffectUnregister>()?.Invoke(item.Key);
			}
		}
		_effectPool.Clear();
		foreach (KeyValuePair<CommonEffect, int> item2 in _dictBuffEffect)
		{
			if (!(item2.Key == null) && !(item2.Key.gameObject == null))
			{
				item2.Key.Term();
			}
		}
		_dictBuffEffect.Clear();
		_dictBuffEffectParam.Clear();
		foreach (KeyValuePair<ModelMatModifier, int> item3 in _dictBuffMatModify)
		{
			BindChar?.ActiveModel?.RemoveMatModifier(item3.Key);
		}
		_dictBuffMatModify.Clear();
		_auxParams.Clear();
		ClearAllBuff(isQuit);
		Team?.RemoveCombater(this);
		if (_core != null)
		{
			UnityEngine.Object.Destroy(_core);
			_core = null;
		}
		foreach (Agent value in _dictSkillAuxAgent.Values)
		{
			if (value != null)
			{
				value.gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(value.gameObject);
			}
		}
		_dictSkillAuxAgent.Clear();
		_reactionDamageBonus.Clear();
		_tempAttributes.Clear();
		_weakElementBonus.Clear();
		_pushOthers.Clear();
		_tempBuffCombaters.Clear();
		_tempCalcValueAfterBuffDict.Clear();
		Unsubscribe<Combat_EffectInitByParent>(Callback_EffectInitByParent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDisableMainCameraOver>(Callback_EffectDisableMainCameraOver);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectInScene>(Callback_EffectInScene);
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		_tmpAuxCounter = 0;
		_buffCounters.Clear();
		_bulletCounter = 0;
		float num = time.deltaTime;
		float num2 = num;
		if (_timeScaleTimeLeft > 0f)
		{
			num *= _timeScale;
			_timeScaleTimeLeft -= time.deltaTime;
		}
		if (_bulletTimeScaleTimeLeft > 0f)
		{
			num *= _bulletTimeScale;
			_bulletTimeScaleTimeLeft -= time.deltaTime;
		}
		else
		{
			num *= _combatTimeScale;
		}
		if (BindChar != null)
		{
			Singleton<DCombatManager>.Get().UpdateAnimBlend(BindChar.RemoteSerial, num);
		}
		if (!time.played)
		{
			UpdateAction(num, num2, time.deltaTimeUnityTime);
		}
		else
		{
			UpdateSkillStates(num2);
			UpdateBuff(num, num2);
			if (Valid && _core != null)
			{
				_core.UpdateCore(num2);
				UpdateAction(num, num2, time.deltaTimeUnityTime);
			}
		}
		if (_pushTime > 0f)
		{
			_pushTime -= num;
		}
		if (_pushOthers.Count > 0 && _pushTime <= 0f)
		{
			if (BindChar?.ActiveModel != null && BindChar.ActiveModel.BodyCollider != null)
			{
				BindChar.ActiveModel.BodyCollider.isTrigger = true;
			}
			foreach (DCombater pushOther in _pushOthers)
			{
				if (pushOther != null && pushOther.BindChar?.ActiveModel != null && pushOther.BindChar.ActiveModel.BodyCollider != null)
				{
					pushOther.BindChar.ActiveModel.BodyCollider.isTrigger = true;
				}
			}
			_pushOthers.Clear();
		}
		if (_armorMMTime > 0f)
		{
			_armorMMTime -= num2;
			if (_armorMMTime < 0f)
			{
				clearModelMatModifyer();
			}
		}
		if (MaxTough > 0)
		{
			UpdateTough(num);
		}
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (Valid && dungeonContext != null && !dungeonContext.IsRecordStopped && dungeonContext.DungeonPassTime > 0)
			{
				Analysis?.AddStandTime(num2);
			}
		}
	}

	public void SetGoodVisualShow(bool in_show)
	{
		if (BindChar != null && BindChar.ActiveModel != null)
		{
			BindChar.ActiveModel.SetGoodVisualShow(in_show);
		}
	}

	public void AddSkill(Skill skill)
	{
		if (_skillState.ContainsKey(skill.Data.ID))
		{
			return;
		}
		DCombatSkill dCombatSkill = new DCombatSkill(this, skill);
		if (skill.Data.coolDownType == 2)
		{
			dCombatSkill.ResetCD();
			Singleton<SignalManager>.Get().Find<Signal_Combat__SkillCDStart>()?.Invoke(this, skill.Data.ID, dCombatSkill.CurCD);
		}
		_skillState.set_Item(skill.Data.ID, dCombatSkill);
		SkillAction[] actions = skill.Actions;
		foreach (SkillAction skillAction in actions)
		{
			if (skillAction.Data.auxID != 0)
			{
				SkillAuxInfo skillAuxInfo = new SkillAuxInfo();
				if (skillAuxInfo.Init(skillAction))
				{
					_skillAuxPool.Add(skillAuxInfo);
				}
			}
		}
	}

	public void RemoveSkill(Skill skill)
	{
		if (skill == null)
		{
			return;
		}
		_skillState.Remove(skill.Data.ID);
		SkillAction[] actions = skill.Actions;
		foreach (SkillAction skillAction in actions)
		{
			if (skillAction.Data.auxID == 0)
			{
				continue;
			}
			for (int num = _skillAuxPool.Count - 1; num >= 0; num--)
			{
				if (_skillAuxPool.get_Item(num).SkillAction == skillAction)
				{
					_skillAuxPool.RemoveAt(num);
				}
			}
		}
	}

	public void BindCaptainSkill(Skill skill)
	{
		if (skill != null && skill.Data.type == 9)
		{
			AddSkill(skill);
		}
	}

	public void CheckTeamBonus(Team in_team)
	{
		if (in_team == null || !MonoSingleton<DungeonSwitchMgr>.Valid() || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null)
		{
			return;
		}
		GameData_Dungeon dungeonGameData = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData;
		if (dungeonGameData == null || dungeonGameData.recommendAttribute.IsNullOrEmpty() || dungeonGameData.recommendAttributeBuffGroup <= 0)
		{
			return;
		}
		string[] array = dungeonGameData.recommendAttribute.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int.TryParse(array[i], out var result);
			bool flag = false;
			for (int j = 0; j < in_team.Count; j++)
			{
				if (in_team[j] != null && in_team[j].BindChar != null && in_team[j].BindChar.Data != null && in_team[j].BindChar.Data.attackType == result)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		CreateBuffGroup(dungeonGameData.recommendAttributeBuffGroup, -1f, null, in_allowNegativeGroup: false, in_allowNegativeBuff: false);
	}

	public void StartCombat()
	{
		if (_curState != null && _curState.Type == DCombatDefine.State.Fail)
		{
			return;
		}
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (item.Key != null)
			{
				item.Key.ShowEffect(value: true);
			}
		}
		SetState(DCombatDefine.State.Think);
		if (InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__RpChange>()?.Invoke(this, _rp);
		}
		if (!Started)
		{
			Started = true;
		}
	}

	public void ShutdownCombat()
	{
		clearModelMatModifyer();
		if (_core != null)
		{
			_core.BindChar.ActiveModel?.StopMove();
		}
		bool enabled = DCombatBulletSkill.Enabled;
		DCombatBulletSkill.Enabled = false;
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (!(item.Key != null) || !item.Key.ManualUpdate)
			{
				continue;
			}
			if (item.Value.source == DCombatDefine.EffectSource.Action)
			{
				item.Key.Term();
				continue;
			}
			bool flag = true;
			if (_dictBuffEffectParam.ContainsKey(item.Key))
			{
				flag = _dictBuffEffectParam.get_Item(item.Key).GetValueByKey("isKeep").ToBool();
			}
			if (flag)
			{
				item.Key.ShowEffect(value: false);
			}
		}
		DCombatBulletSkill.Enabled = enabled;
		SetState(DCombatDefine.State.Null);
		SetSkillActionTransition(null);
		ClearBuffOfAlias(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_AISUPPORT_DODGEBUFFALIAS));
	}

	public DCombatDefine.CombatContext SnapshotCombatContext()
	{
		DCombatDefine.CombatContext combatContext = new DCombatDefine.CombatContext();
		combatContext.combater = this;
		combatContext.baseAttributes = _attributes;
		combatContext.attributes = CharacterAttribute.Sum(_attributes, (_core != null) ? _core.attributes : new CharacterAttribute());
		combatContext.attackType = ((BindChar != null && BindChar.Data != null) ? BindChar.Data.attackType : 0);
		combatContext.level = ((!(BindChar != null)) ? 1 : BindChar.Level);
		combatContext.trait = ((BindChar != null) ? BindChar.Trait : new CharacterTag());
		return combatContext;
	}

	public DCombatCmd CreateCmd(DCombatDefine.Cmd type)
	{
		DCombatCmd dCombatCmd = ObjectCache<DCombatCmd>.Get(type.ToString());
		dCombatCmd.Core = _core;
		dCombatCmd.CanSync = _core != null && _core.InManual;
		dCombatCmd.State = DCombatDefine.CmdState.Exec;
		return dCombatCmd;
	}

	public DCombatCmd CreateCmd(string type)
	{
		DCombatCmd dCombatCmd = ObjectCache<DCombatCmd>.Get(type);
		dCombatCmd.Core = _core;
		dCombatCmd.CanSync = _core != null && _core.InManual;
		dCombatCmd.State = DCombatDefine.CmdState.Exec;
		return dCombatCmd;
	}

	public void SetSkillActionTransition(Dictionary<int, int> value)
	{
		_skillActionTransition = value;
	}

	public void ChangeSkillCdMax(int in_skillId, int in_secChange, float in_percentChange)
	{
		if (_skillState.TryGetValue(in_skillId, out var value))
		{
			ChangeSkillCdMax(value, in_secChange, in_percentChange);
		}
	}

	public void ChangeSkillCdMax(DCombatSkill state, int in_secChange, float in_percentChange)
	{
		state.MaxCDAdd += in_secChange;
		state.MaxCDPercentAdd += in_percentChange;
	}

	public void ChangeSkillCdSpeedUp(int in_skillId, float in_speedUp)
	{
		if (_skillState.TryGetValue(in_skillId, out var value))
		{
			ChangeSkillCdSpeedUp(value, in_speedUp);
		}
	}

	public void ChangeSkillCdSpeedUp(DCombatSkill state, float in_speedUp)
	{
		state.CDAddSpeedUp += in_speedUp;
	}

	public void ChangeSkillCd(int in_skillId, float in_changeSecond, float in_changePercent, float in_bonus)
	{
		if (_skillState.TryGetValue(in_skillId, out var value))
		{
			ChangeSkillCd(value, in_changeSecond, in_changePercent, in_bonus);
		}
	}

	public void ChangeSkillCd(DCombatSkill state, float in_changeSecond, float in_changePercent, float in_bonus)
	{
		if (state != null)
		{
			float in_changeValue = (in_changeSecond + (float)state.MaxCD * 0.001f * in_changePercent) * in_bonus;
			state.ChangeSkillCd(in_changeValue);
		}
	}

	public void ScaleTime(float scale)
	{
		if (scale.AlmostSame(1f))
		{
			ScaleTime(scale, 0f);
		}
		else
		{
			ScaleTime(scale, float.MaxValue);
		}
	}

	public void ScaleTime(float scale, float time)
	{
		_timeScale = scale;
		_timeScaleTimeLeft = time;
	}

	public void BulletScaleTime(float scale, float time)
	{
		_bulletTimeScale = scale;
		_bulletTimeScaleTimeLeft = time;
	}

	public void SetCombatScaleTime(float scale)
	{
		_combatTimeScale = scale;
	}

	public void ScaleActionTime(float scale, float time)
	{
		_actionTimeScale = scale;
		_actionTimeScaleTimeLeft = time;
	}

	public void SetManual(bool manual)
	{
		if (!(_core == null))
		{
			_core.SetManual(manual);
		}
	}

	public void SetCamp(Camp camp)
	{
		if (!(_core == null))
		{
			_core.SetCamp(camp);
		}
	}

	public void SetSearchTarget(DCombater target)
	{
		if (!(_core == null))
		{
			_core.SetSearchTarget(target);
		}
	}

	public void ResetThreat(uint remoteSerial)
	{
		if (!(_core == null))
		{
			_core.ResetThreat(remoteSerial);
		}
	}

	public Skill GetSkill(int skillId)
	{
		if (_skillState.TryGetValue(skillId, out var value) && value != null && value.BindSkill != null)
		{
			return value.BindSkill;
		}
		return null;
	}

	public DCombatSkill GetCombatSkill(Skill skill)
	{
		if (skill != null && _skillState.TryGetValue(skill.Data.ID, out var value))
		{
			return value;
		}
		return null;
	}

	public List<DCombatSkill> GetSkillStateByType(int in_skillType)
	{
		List<DCombatSkill> list = new List<DCombatSkill>();
		foreach (DCombatSkill value in _skillState.Values)
		{
			if (value != null && value.BindSkill?.Data.type == in_skillType)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<DCombatSkill> GetSkillStateByAlias(string in_alias)
	{
		List<DCombatSkill> list = new List<DCombatSkill>();
		foreach (DCombatSkill value in _skillState.Values)
		{
			if (value != null && value.BindSkill?.Data.alias.LineSpliteContain_and(in_alias) == true)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public bool CheckSkillState(SkillAction skillAction)
	{
		if (skillAction == null || skillAction.Data == null || skillAction.Owner == null || skillAction.Owner.Data == null)
		{
			return false;
		}
		Skill owner = skillAction.Owner;
		if (_skillState.TryGetValue(owner.Data.ID, out var value) && (!MonoSingleton<VGMain>.Valid() || !MonoSingleton<VGMain>.Get().InDevPlay || (value.BindSkill != null && value.BindSkill.Data != null && value.BindSkill.Data.type == 6)))
		{
			if (value.MaxCD > 0 && value.BindSkill != null && value.BindSkill.Data != null && value.BindSkill.Data.type == 6 && !skillAction.Entry && value.ExecutedAuxSkillActionAfterCdReset.Contains(skillAction.Data.ID))
			{
				return false;
			}
			if (skillAction.Entry && MonoSingleton<VGMain>.Valid() && !MonoSingleton<VGMain>.Get().InDevPlay)
			{
				bool flag = false;
				flag = value.CurUsageCount > 0 || value.CurCD == 0f;
				if (owner.Data.rp > 0)
				{
					flag &= CheckRp(value);
				}
				else if (owner.Data.slp > 0)
				{
					flag &= CheckSlp(value);
				}
				return flag;
			}
		}
		return true;
	}

	public void ResetSkillState(SkillAction skillAction)
	{
		if (skillAction == null)
		{
			Debug.LogError("null skill action");
		}
		else
		{
			if (!skillAction.Entry)
			{
				return;
			}
			Skill owner = skillAction.Owner;
			if (!_skillState.TryGetValue(owner.Data.ID, out var value) || (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().InDevPlay && (value.BindSkill == null || value.BindSkill.Data == null || value.BindSkill.Data.type != 6)))
			{
				return;
			}
			value.ResetCD();
			Singleton<SignalManager>.Get().Find<Signal_Combat__SkillCDStart>()?.Invoke(this, owner.Data.ID, (float)value.MaxCD / 1000f);
			if (IsPlayer)
			{
				if (owner.Data.rp > 0)
				{
					ConsumeRp(value);
				}
				else if (owner.Data.slp > 0 && Team != null)
				{
					ConsumeSlp(value);
				}
			}
		}
	}

	public void UpdateBuffEnhance(string in_alias, float in_enhance, bool in_add)
	{
		if (string.IsNullOrEmpty(in_alias))
		{
			return;
		}
		if (!_dictBuffEnhance.ContainsKey(in_alias))
		{
			if (in_add)
			{
				_dictBuffEnhance.Add(in_alias, in_enhance);
			}
		}
		else
		{
			_dictBuffEnhance.get_Item(in_alias);
			_dictBuffEnhance.set_Item(in_alias, Mathf.Max(0f, _dictBuffEnhance.get_Item(in_alias) + (in_add ? in_enhance : (-1f * in_enhance))));
		}
		_dictBuffEnhance.ContainsKey(in_alias);
		if (_dictBuffEnhance.ContainsKey(in_alias) && _dictBuffEnhance.get_Item(in_alias) == 0f)
		{
			_dictBuffEnhance.Remove(in_alias);
		}
	}

	public float GetBuffEnhance(string in_buffAlias)
	{
		float num = 1f;
		if (!string.IsNullOrEmpty(in_buffAlias))
		{
			foreach (KeyValuePair<string, float> item in _dictBuffEnhance)
			{
				if (in_buffAlias.LineSpliteContain_and(item.Key))
				{
					num += item.Value;
				}
			}
		}
		return num;
	}

	public void SetStamina(float in_value, bool in_notifyUI = true)
	{
		float stamina = _stamina;
		_stamina = in_value;
		_stamina = Mathf.Max(_stamina, 0f);
		_stamina = Mathf.Min(_stamina, StaminaMax);
		if (_stamina < stamina)
		{
			float x = stamina - _stamina;
			CheckSkillAux(41, this, this, null, new Vector3(x, 0f, 0f));
		}
		if (in_notifyUI)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Combater_UpdateChargeStamina>()?.Invoke(this);
		}
	}

	public void AddStamina(float add)
	{
		if (add > 0f)
		{
			float in_float = GetAttributeValue(CharacterAttribKey.StaminaBonus);
			add *= 1f + in_float.ToFloat10000();
		}
		SetStamina(_stamina + add);
	}

	public void LockSkillPoint(SkillAction skillAction)
	{
		if (!skillAction.Entry || (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().InDevPlay))
		{
			return;
		}
		Skill owner = skillAction.Owner;
		if (InManual && _skillState.TryGetValue(owner.Data.ID, out var value))
		{
			if (owner.Data.rp > 0)
			{
				LockRp(value);
			}
			else if (owner.Data.slp > 0)
			{
				Team.LockSlp(value);
			}
		}
	}

	public void UnlockSkillPoint(SkillAction skillAction)
	{
		if (!skillAction.Entry || (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().InDevPlay))
		{
			return;
		}
		Skill owner = skillAction.Owner;
		if (InManual && _skillState.TryGetValue(owner.Data.ID, out var value))
		{
			if (owner.Data.rp > 0)
			{
				UnlockRp(value);
			}
			else if (owner.Data.slp > 0)
			{
				Team.UnlockSlp(value);
			}
		}
	}

	public bool RequestMove(Vector3 dir, bool withRunAction, SmoothType smooth, bool manual)
	{
		return RequestMove(dir, withRunAction, (int)smooth, manual);
	}

	public bool RequestMove(Vector3 dir, bool withRunAction, int smooth, bool manual)
	{
		bool flag = CanMove();
		if (flag)
		{
			withRunAction &= _core.BindChar.ActiveModel.forceWalk == 0;
			float num = (withRunAction ? BindChar.ActiveModel.RunSpeed : BindChar.ActiveModel.WalkSpeed);
			num *= _core.BindChar.ActiveModel.TotalSpeedRatio;
			if (num != 0f)
			{
				Vector3[] dest = new Vector3[1] { BindChar.Position + dir * num * 100f };
				Singleton<DCombatManager>.Get().CreateMoveCmd(this, dest, num, withRunAction, smooth, manual);
			}
		}
		return flag;
	}

	public bool RequestMove(Vector3[] corners, bool withRunAction, SmoothType smooth, bool manual)
	{
		return RequestMove(corners, withRunAction, (int)smooth, manual);
	}

	public bool RequestMove(Vector3[] corners, bool withRunAction, int smooth, bool manual)
	{
		bool flag = CanMove();
		if (flag)
		{
			withRunAction &= _core.BindChar.ActiveModel.forceWalk == 0;
			float num = (withRunAction ? BindChar.ActiveModel.RunSpeed : BindChar.ActiveModel.WalkSpeed);
			num *= _core.BindChar.ActiveModel.TotalSpeedRatio;
			if (num != 0f)
			{
				Singleton<DCombatManager>.Get().CreateMoveCmd(this, corners, num, withRunAction, smooth, manual);
			}
		}
		return flag;
	}

	public bool RequestTurn(Vector3 dir, SmoothType smooth)
	{
		return RequestTurn(dir, (int)smooth);
	}

	public bool RequestTurn(Vector3 dir, int smooth)
	{
		bool flag = CanMove();
		if (flag)
		{
			Singleton<DCombatManager>.Get().CreateTurnCmd(this, dir, smooth, 0);
		}
		return flag;
	}

	public bool RequestStop()
	{
		bool flag = CanMove();
		if (flag)
		{
			Singleton<DCombatManager>.Get().CreateStopCmd(this);
		}
		return flag;
	}

	public bool RequestWatchOn(string scriptName, string funcName, float timeInterval)
	{
		bool flag = CanMove();
		if (flag)
		{
			_core.thinkParams.watchOnScript = scriptName;
			_core.thinkParams.watchOnFunc = funcName;
			_core.thinkParams.watchOnTimeInterval = timeInterval;
			Singleton<DCombatManager>.Get().CreateStopCmd(this);
		}
		return flag;
	}

	public bool RequestAttack(SkillAction skillAction, DCombatDefine.SkillInvoke invokeType, DCombater target = null)
	{
		if (skillAction == null || skillAction.Owner == null || skillAction.Owner.Data == null)
		{
			Debug.LogError("attack skill action null");
			return false;
		}
		if (BindChar == null)
		{
			return false;
		}
		if (_core == null)
		{
			return false;
		}
		if (IsPlayer && !InManual && skillAction.Owner.Data.type != 4)
		{
			return false;
		}
		if (skillAction.Owner.Data.type == 1 && State == DCombatDefine.State.Attack && _skillActionTransition == null && !HasBuffOfAlias(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_BUFF_ALIAS_IGNORE_NORMAL_ATTACK_CHECK)) && (CurState as DCombaterStateAttack).AttackType == 1)
		{
			return false;
		}
		SkillAction skillAction2 = null;
		if (_skillActionTransition != null)
		{
			int num = 0;
			switch (invokeType)
			{
			case DCombatDefine.SkillInvoke.Release:
			case DCombatDefine.SkillInvoke.AIRelease:
				num = -skillAction.Data.ID;
				break;
			case DCombatDefine.SkillInvoke.Press:
			case DCombatDefine.SkillInvoke.AIPress:
			case DCombatDefine.SkillInvoke.Slide:
				num = skillAction.Data.ID;
				break;
			}
			if (num != 0 && _skillActionTransition.TryGetValue(num, out var value))
			{
				skillAction2 = BindChar.SkillSystem.GetSkillAction(value);
			}
		}
		if (skillAction2 == null && invokeType != DCombatDefine.SkillInvoke.Release && invokeType != DCombatDefine.SkillInvoke.AIRelease)
		{
			skillAction2 = skillAction;
		}
		bool flag = skillAction2 != null && CheckSkillState(skillAction2);
		if (!flag)
		{
			return flag;
		}
		flag &= CanAttack(skillAction2);
		if (flag)
		{
			List<DCombater> hostile = new List<DCombater>();
			if (InManual)
			{
				Singleton<DCombatManager>.Get().GetValidHostileCombaters(BindChar, withNeutral: true, ref hostile);
			}
			else
			{
				Singleton<DCombatManager>.Get().GetValidHostileCombaters(BindChar, withNeutral: true, ref hostile);
			}
			if (flag)
			{
				Vector3 refDir = BindChar.Rotation * Vector3.forward;
				if (MonoSingleton<WorldCameraCradle>.Valid())
				{
					if (invokeType == DCombatDefine.SkillInvoke.Slide)
					{
						refDir = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(InManual ? MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, BindChar) : Vector2.zero);
					}
					else if (skillAction2.Owner.Data.type != 10)
					{
						refDir = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(InManual ? MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, BindChar) : Vector2.zero);
					}
				}
				Collider hitBody = null;
				bool syncDenied = false;
				switch (invokeType)
				{
				case DCombatDefine.SkillInvoke.HitStrike:
					syncDenied = true;
					target = _core.Attacker;
					this.GetDistanceToCombater(target, out hitBody);
					break;
				case DCombatDefine.SkillInvoke.Press:
				case DCombatDefine.SkillInvoke.AIPress:
				case DCombatDefine.SkillInvoke.Slide:
					target = _core.FindSkillTarget(skillAction2, hostile, refDir, out hitBody);
					break;
				case DCombatDefine.SkillInvoke.Release:
				case DCombatDefine.SkillInvoke.AIRelease:
					target = ((skillAction2.Owner.Data.type != 10) ? _core.FindSkillTarget(skillAction2, hostile, refDir, out hitBody) : FindLongPressSkillTarget(_longPressMarkRange, _longPressMarkAngle, out hitBody));
					break;
				case DCombatDefine.SkillInvoke.State:
					target = _core.FindSkillTarget(skillAction2, hostile, refDir, out hitBody);
					break;
				case DCombatDefine.SkillInvoke.Aux:
					syncDenied = true;
					if (target == null)
					{
						target = _core.FindSkillTarget(skillAction2, hostile, refDir, out hitBody);
						break;
					}
					if (skillAction2.Owner?.Data != null && skillAction2.Owner.Data.alias.LineSpliteContain_and("DodgeCounter"))
					{
						CounterAttackID = skillAction2.Data.ID;
					}
					this.GetDistanceToCombater(target, out hitBody);
					break;
				case DCombatDefine.SkillInvoke.AttackCombo:
					syncDenied = true;
					target = _core.FindSkillTarget(skillAction2, hostile, refDir, out hitBody);
					break;
				}
				Singleton<DCombatManager>.Get().CreateAttackCmd(this, skillAction2, target, hitBody, refDir, syncDenied);
				if (skillAction.Entry && skillAction.Owner != null && skillAction.Owner.Data != null)
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__UseSkill>()?.Invoke(this, skillAction.Owner.Data.ID);
					if (skillAction.Owner.Data.type == 4)
					{
						SSReport.ssReportDungeon.switchSkillCount++;
					}
				}
				if (skillAction2?.Owner?.Data != null)
				{
					Analysis?.UseSkill(skillAction2.Owner.Data.type);
				}
			}
		}
		else
		{
			switch (invokeType)
			{
			case DCombatDefine.SkillInvoke.Press:
			case DCombatDefine.SkillInvoke.Release:
			case DCombatDefine.SkillInvoke.AIPress:
			case DCombatDefine.SkillInvoke.AIRelease:
			case DCombatDefine.SkillInvoke.Slide:
				Find<Combat_ComboAttack>()?.Invoke(skillAction2);
				break;
			}
		}
		return flag;
	}

	public void RequestFail()
	{
		Singleton<DCombatManager>.Get().CreateFailCmd(this);
	}

	public int CanSwitch(int index)
	{
		if (_core == null)
		{
			return -1;
		}
		if (HasBuffOfAlias("SwitchSkillButton_Cloaking"))
		{
			return -1;
		}
		bool flag = true;
		if (State == DCombatDefine.State.Attack)
		{
			if (_curState is DCombaterStateAttack dCombaterStateAttack)
			{
				int type = _core.attackParams.activeSkillAction.Owner.Data.type;
				if ((uint)(type - 4) <= 1u || type == 8)
				{
					flag = (dCombaterStateAttack.CanFinish ? true : false);
				}
			}
		}
		else if (State == DCombatDefine.State.Hit && _core.hitParams.hitAction.type == 2)
		{
			flag = false;
		}
		if (flag)
		{
			int num = -1;
			DCombater combaterInQueue = Team.GetCombaterInQueue(index);
			if (combaterInQueue != null && combaterInQueue.Hp > 0 && Team.StageSkillCD == 0f && combaterInQueue.SwitchCD == 0f)
			{
				num = Team.GetTeamIndexInQueue(index);
			}
			if (num != -1)
			{
				return num;
			}
		}
		return -1;
	}

	public void RequestSwitch(int teamID, int index, bool fromManual = false)
	{
		int num = CanSwitch(index);
		if (num >= 0)
		{
			Singleton<DCombatManager>.Get().CreateSwitchCmd(teamID, num, canSync: true);
			if (fromManual)
			{
				SSReport.ssReportDungeon.switchCount_manual++;
			}
		}
	}

	public void AddRpGainRatioToTeam(int in_actionId, float in_ratio)
	{
		if (_dictRpGainRatioToTeam.ContainsKey(in_actionId))
		{
			_dictRpGainRatioToTeam.get_Item(in_actionId) += in_ratio;
			if (_dictRpGainRatioToTeam.get_Item(in_actionId).AlmostZero())
			{
				_dictRpGainRatioToTeam.Remove(in_actionId);
			}
		}
		else if (in_ratio > 0f)
		{
			_dictRpGainRatioToTeam.Add(in_actionId, in_ratio);
		}
	}

	public string GetAuxParam(int key)
	{
		if (_auxParams.ContainsKey(key))
		{
			return _auxParams.get_Item(key);
		}
		return null;
	}

	public void SetAuxParam(int key, string value)
	{
		_auxParams.set_Item(key, value);
	}

	public void CheckSkillAux(byte cond, DCombater invoker, DCombater suffer, long[] in_extraParamLong = null, Vector3? in_extraParamVector3 = null, string in_extraParamString = null)
	{
		for (int i = 0; i < _skillAuxPool.Count; i++)
		{
			SkillAuxInfo skillAuxInfo = _skillAuxPool.get_Item(i);
			if (skillAuxInfo.SkillAction == null || skillAuxInfo.SkillAction.Data == null || skillAuxInfo.SkillAction.Owner == null || skillAuxInfo.SkillAction.Owner.Data == null || !CheckSkillState(skillAuxInfo.SkillAction) || !skillAuxInfo.AuxData.CheckFulFill(cond, this, invoker, suffer, in_extraParamLong, in_extraParamVector3, in_extraParamString) || Singleton<DCombatManager>.Get().Random(10000) >= skillAuxInfo.SkillAction.AuxData.odd)
			{
				continue;
			}
			skillAuxInfo.SkillAction.Owner.Data.AuxUnlockParam.IsNullOrEmpty();
			if (_tmpAuxCounter++ < _MAX_AUX_INVOKE_PER_UPDATE)
			{
				InvokeSkillAux(getSkillAuxEffectTarget(skillAuxInfo.SkillAction.AuxData.effect_target, suffer, invoker), skillAuxInfo.SkillAction);
				_skillState.TryGetValue(skillAuxInfo.SkillAction.Owner.Data.ID, out var value);
				if (value != null && value.MaxCD > 0 && !value.ExecutedAuxSkillActionAfterCdReset.Contains(skillAuxInfo.SkillAction.Data.ID) && !skillAuxInfo.SkillAction.Entry)
				{
					value.ExecutedAuxSkillActionAfterCdReset.Add(skillAuxInfo.SkillAction.Data.ID);
				}
			}
		}
	}

	public void InvokeSkillAux(List<DCombater> listTarget, SkillAction skillAction)
	{
		if (listTarget == null || skillAction == null || skillAction.AuxData == null)
		{
			return;
		}
		GameData_SkillAux auxData = skillAction.AuxData;
		if (auxData.actionFlag != 0)
		{
			DCombater target = ((listTarget.Count > 0) ? listTarget.get_Item(0) : null);
			RequestAttack(skillAction, DCombatDefine.SkillInvoke.Aux, target);
		}
		int num = Mathf.Max(1, skillAction.Owner?.PassiveExecuteCount ?? 1);
		for (int i = 0; i < listTarget.Count; i++)
		{
			DCombater dCombater = listTarget.get_Item(i);
			for (int j = 0; j < num; j++)
			{
				DCombatBuff buff = dCombater.CreateBuff(auxData.buffID, auxData.buffTime, SnapshotCombatContext());
				if (auxData.buffGroupID > 0)
				{
					dCombater.CreateBuffGroup(auxData.buffGroupID, auxData.buffGroupTime, SnapshotCombatContext());
				}
				for (int k = 0; k < auxData.effectName.Length; k++)
				{
					if (string.IsNullOrEmpty(auxData.effectName[k]))
					{
						continue;
					}
					string bindPoint = EnumEffectBindPoint.v_root.ToString();
					string text = "false";
					string text2 = "false";
					if (!auxData.effectBindPoint[k].IsNullOrEmpty())
					{
						string[] array = auxData.effectBindPoint[k].Split(';');
						if (array.Length != 0)
						{
							bindPoint = array[0];
						}
						if (array.Length > 1)
						{
							text = array[1];
						}
						if (array.Length > 2)
						{
							text2 = array[2];
						}
					}
					Transform bindPoint2 = null;
					if (dCombater.BindChar != null && dCombater.BindChar.ActiveModel != null)
					{
						bindPoint2 = dCombater.BindChar.ActiveModel[bindPoint];
					}
					CreateEffect(ActionEvent_effect.SRC_PATH + auxData.effectName[k], auxData.effectAlias[k], bindPoint2, text == "true", text2 == "true", DCombatDefine.EffectSource.SkillAux, -1f, buff, auxData.buffGroupID);
				}
			}
			if (!string.IsNullOrEmpty(auxData.auxControlBehavior))
			{
				dCombater.addSkillAuxBehaviac(auxData.auxControlBehavior);
			}
			for (int l = 0; l < num; l++)
			{
				DCombatBulletSkill dCombatBulletSkill = null;
				if (auxData.bulletID > 0)
				{
					GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>(auxData.bulletID);
					if (data != null)
					{
						Transform bindPoint3 = null;
						if (auxData.bulletType == 0)
						{
							if (BindChar != null && BindChar.ActiveModel != null)
							{
								bindPoint3 = BindChar.ActiveModel[auxData.bulletBindPoint];
							}
						}
						else if (dCombater != null && dCombater.Valid && dCombater.BindChar != null && dCombater.BindChar.ActiveModel != null)
						{
							bindPoint3 = dCombater.BindChar.ActiveModel[auxData.bulletBindPoint];
						}
						if (DCombatBulletSkill.InTrait(data.result, DCombatDefine.BulletResult.Rage))
						{
							CreateRageBullet(data, auxData.bulletAlias, bindPoint3, auxData.bulletFollowPos != 0, auxData.bulletFollowRot != 0, DCombatDefine.EffectSource.SkillAux, skillAction.Owner, auxData.bulletSpeed, this);
						}
						else if (!string.IsNullOrEmpty(auxData.bulletName))
						{
							int bulletID = auxData.bulletID;
							string bulletName = auxData.bulletName;
							Skill skill = skillAction.Owner;
							if (auxData.bulletSkillId > 0 && BindChar != null && BindChar.SkillSystem != null)
							{
								skill = BindChar.SkillSystem.GetSkillById(auxData.bulletSkillId);
							}
							dCombatBulletSkill = CreateBullet(ActionEvent_bullet.BUL_SRC_PATH + bulletName, auxData.bulletAlias, bindPoint3, auxData.bulletFollowPos != 0, auxData.bulletFollowRot != 0, DCombatDefine.EffectSource.SkillAux, bulletID, skill, auxData.bulletSpeed, -1);
							if (dCombatBulletSkill != null)
							{
								dCombatBulletSkill.SetTarget(dCombater);
							}
						}
					}
				}
				if (dCombatBulletSkill != null && skillAction.AuxData.bulletLifeTime > 0f)
				{
					dCombatBulletSkill.AddTimeLeft(skillAction.AuxData.bulletLifeTime - dCombatBulletSkill.lifeTime);
					dCombatBulletSkill.lifeTime = skillAction.AuxData.bulletLifeTime;
				}
			}
		}
		if (auxData.actionFlag == 0)
		{
			ResetSkillState(skillAction);
		}
		if (skillAction.Owner?.Data != null && skillAction.Owner.Data.alias.LineSpliteContain_and("BulletTime"))
		{
			Analysis?.BulletDodge();
		}
	}

	public bool CanUseExecuteStageSkill_skillState(Skill in_skill)
	{
		if (in_skill == null || in_skill.EntryAction == null || in_skill.EntryAction.Data == null)
		{
			return false;
		}
		if (SwitchCD != 0f || Team == null || Team.StageSkillCD != 0f)
		{
			return false;
		}
		if (BindChar == null)
		{
			return false;
		}
		if (!CheckSkillState(in_skill.EntryAction))
		{
			return false;
		}
		return true;
	}

	public bool CanUseExecuteStageSkill_skillRange(Skill in_skill)
	{
		if (in_skill == null || in_skill.EntryAction == null || in_skill.EntryAction.Data == null || _core == null)
		{
			return false;
		}
		if (BindChar == null)
		{
			return false;
		}
		List<DCombater> hostile = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidHostileCombaters(BindChar, withNeutral: false, ref hostile);
		Vector3 refDir = BindChar.Rotation * Vector3.forward;
		if (_core.FindSkillTarget(in_skill.EntryAction, hostile, refDir, out var _) != null)
		{
			return true;
		}
		return false;
	}

	public bool TryExecuteStageSkill()
	{
		Skill selectSkillByKey = BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RT, this);
		if (selectSkillByKey == null || selectSkillByKey.EntryAction == null || selectSkillByKey.EntryAction.Data == null)
		{
			return false;
		}
		if (CanUseExecuteStageSkill_skillState(selectSkillByKey) && CanUseExecuteStageSkill_skillRange(selectSkillByKey))
		{
			Singleton<DCombatManager>.Get().ClearAttackCmd(this);
			return RequestAttack(selectSkillByKey.EntryAction, DCombatDefine.SkillInvoke.State);
		}
		return false;
	}

	public SkillAction FindSkillAction(int id)
	{
		if (_core == null)
		{
			return null;
		}
		SkillAction skillAction = _core.BindChar.SkillSystem.GetSkillAction(id);
		if (skillAction == null)
		{
			for (int i = 0; i < _skillAuxPool.Count; i++)
			{
				if (_skillAuxPool.get_Item(i).SkillAction.Data != null && _skillAuxPool.get_Item(i).SkillAction.Data.ID == id)
				{
					skillAction = _skillAuxPool.get_Item(i).SkillAction;
				}
			}
		}
		return skillAction;
	}

	public void ConfirmAttack(GameData_Bullet bulletData, DCombater sufferer, Vector3 hitPoint)
	{
		if (_core == null)
		{
			return;
		}
		InFighting = true;
		Vector3 position = sufferer.BindChar.Position;
		DCombatBuffAttackCombo dCombatBuffAttackCombo = _core.FindAttackComboAction(position);
		if (dCombatBuffAttackCombo != null)
		{
			SkillAction skillAction = BindChar.SkillSystem.GetSkillAction(dCombatBuffAttackCombo.skill);
			if (skillAction != null)
			{
				RequestAttack(skillAction, DCombatDefine.SkillInvoke.AttackCombo);
			}
			_core.attackComboBuffs.Remove(dCombatBuffAttackCombo);
		}
	}

	public void ConfirmHit(DCombatBulletSkill bullet, GameData_Bullet bulletData, Vector3 hitPoint, Vector3 hitDir, DCombatDefine.CombatContext instigator)
	{
		if (bullet == null || bulletData == null || !Alive || _core == null)
		{
			return;
		}
		DCombatBuff tutorialBuff = GetTutorialBuff();
		if (tutorialBuff != null && tutorialBuff.TutorialBuffId == 2 && bullet.Skill != null && bullet.Skill.Data != null && bullet.Skill.Data.type != 10)
		{
			return;
		}
		InFighting = true;
		DCombater combater = instigator.combater;
		hitDir.Normalize();
		if (Camp == Camp.Blue && bulletData.toughnessFactor > 0 && combater != null && combater.BindChar != null && MaxTough > 0 && _outToughTimeLeft <= 0f)
		{
			float num = (float)combater.ToughAttack * bulletData.toughnessFactor.ToFloat10000() * (1f - ToughDefence.ToFloat10000());
			Tough -= (int)num;
		}
		Vector3 hitFrom = combater?.BindChar?.Position ?? hitPoint;
		int num2 = -1;
		int armorLevel = _core.GetArmorLevel(hitFrom);
		int bulletParamAfterCombaterBuffEffect = GLMisc.GetBulletParamAfterCombaterBuffEffect(combater, BulletParam.supressArmorLevel, bulletData.supressArmorLevel, bullet.Alias, bullet.Skill?.Data?.alias);
		if (_core.GetInvincibleLevel(hitFrom) > bulletData.supressInvincibleLevel)
		{
			num2 &= 0;
		}
		else if (armorLevel > bulletParamAfterCombaterBuffEffect)
		{
			num2 &= 0x7FC;
			_armorMMTime = _TIME_ARMOR_HIT_EFFECT_TIME;
			if (_armorMM != null)
			{
				if (BindChar != null && BindChar.ActiveModel != null)
				{
					BindChar.ActiveModel.RemoveMatModifier(_armorMM);
				}
				_armorMM = null;
			}
			string armorHitEffect = _core.GetArmorHitEffect();
			if (!string.IsNullOrEmpty(armorHitEffect) && BindChar != null && BindChar.ActiveModel != null)
			{
				_armorMM = ModelMatModifier.Get(armorHitEffect);
				if (_armorMM != null)
				{
					BindChar.ActiveModel.AddMatModifier(_armorMM);
				}
			}
		}
		num2 = bulletData.result & num2;
		bool flag = _core.Hp != 0;
		bool flag2 = false;
		if (HasDamageInvalid(bulletData.RealDamageType(combater)))
		{
			HarmValue harm = new HarmValue(0, in_physicCritical: false);
			harm.AttackerAttackType = bulletData.RealDamageType(combater);
			Singleton<SignalManager>.Get().Find<Signal_Combat__DamageInfo>()?.Invoke(combater, this, hitPoint, harm, fromBuff: false, continueBuff: false);
		}
		else if (DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.Harm))
		{
			int num3 = 1;
			HasBuffType(5);
			DCombatCalculator dCombatCalculator = new DCombatCalculator(SnapshotCombatContext(), instigator);
			int in_skillLogicType = -1;
			string str = null;
			if (bullet.Skill != null && bullet.Skill.Data != null)
			{
				in_skillLogicType = bullet.Skill.Data.type;
				str = bullet.Skill.Data.alias;
			}
			int in_attackerAttckType = 0;
			float in_skillBonus = 1f;
			if (combater != null)
			{
				in_skillBonus = GetAttributeValue(CharacterAttribKey.SkillDamageBonus).ToFloat10000();
				if (combater.BindChar != null && combater.BindChar.Data != null)
				{
					in_attackerAttckType = combater.BindChar.Data.attackType;
				}
			}
			_tempListBulletMech.Clear();
			if (combater != null)
			{
				if (combater._listEquipBulletMech != null)
				{
					List<GameData_BulletMech> listEquipBulletMech = combater._listEquipBulletMech;
					for (int i = 0; i < listEquipBulletMech.Count; i++)
					{
						if (dCombatCalculator.IsBulletMechEffected(listEquipBulletMech.get_Item(i)))
						{
							_tempListBulletMech.Add(listEquipBulletMech.get_Item(i));
						}
					}
				}
				_tempConfirmHitBuff.Clear();
				combater.GetBuffOfType(65, _tempConfirmHitBuff);
				foreach (DCombatBuff item in _tempConfirmHitBuff)
				{
					if (item is DCombatBuffMech dCombatBuffMech)
					{
						GameData_BulletMech data = Singleton<DataHub>.Get().GetData<GameData_BulletMech>(dCombatBuffMech.mechId);
						if (data != null && dCombatCalculator.IsBulletMechEffected(data) && (dCombatBuffMech.alias.IsNullOrEmpty() || bullet.Alias.LineSpliteContain_and(dCombatBuffMech.alias)) && (dCombatBuffMech.skillAlias.IsNullOrEmpty() || str.LineSpliteContain_and(dCombatBuffMech.skillAlias)))
						{
							_tempListBulletMech.Add(data);
						}
					}
				}
				_tempConfirmHitBuff.Clear();
			}
			if (!bulletData.mechId.IsNullOrEmpty())
			{
				string[] array = bulletData.mechId.Split('|');
				for (int j = 0; j < array.Length; j++)
				{
					int id = array[j].ToInt();
					GameData_BulletMech data2 = Singleton<DataHub>.Get().GetData<GameData_BulletMech>(id);
					if (dCombatCalculator.IsBulletMechEffected(data2))
					{
						_tempListBulletMech.Add(data2);
					}
				}
			}
			bool flag3 = bulletData.type > 4;
			int num4 = 0;
			if (flag3 && combater != null && combater.BindChar != null)
			{
				_ = combater.BindChar.Data.ID;
				int level = instigator.level;
				Singleton<DataHub>.Get().GetDataList(out List<GameData_Reaction> dataList);
				GameData_Reaction gameData_Reaction = dataList.Find((GameData_Reaction x) => x.ID == level);
				if (gameData_Reaction != null)
				{
					num4 = gameData_Reaction.reaction[bulletData.type - 5];
				}
			}
			dCombatCalculator.SetAttackerBulletMech(_tempListBulletMech, bullet.HitCounter, bullet.TotalTime);
			HarmValue harmValue;
			if (bulletData.type == 4)
			{
				float in_bonus = 1f;
				int in_wind = dCombatCalculator.CalcSameReactionBuffDamage(bulletData.type, in_bonus);
				harmValue = new HarmValue(bulletData.type, 0, 0, 0, 0, 0, in_wind, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 1);
			}
			else if (num4 > 0)
			{
				harmValue = dCombatCalculator.CalcReaction(num4, bulletData);
			}
			else
			{
				_dsCombaters.Clear();
				DCombatBuff source = DoShare(bullet);
				float num5 = combater?.GetAttackFactor(bullet) ?? 0f;
				if (_dsCombaters.Count > 0)
				{
					num5 /= (float)_dsCombaters.Count;
				}
				harmValue = dCombatCalculator.CalcHarm(bullet.Alias, in_attackerAttckType, bulletData, in_skillLogicType, in_skillBonus, num5);
				HarmValue harmValue2 = new HarmValue(harmValue);
				foreach (DCombater dsCombater in _dsCombaters)
				{
					if (dsCombater != this)
					{
						dsCombater.ConfirmSpecialHarm2(harmValue2, source, fromBuff: true, continueBuff: false);
					}
				}
				_dsCombaters.Clear();
			}
			num3 = harmValue.Harm;
			Singleton<SignalManager>.Get().Find<Signal_Combat__DamageInfo>()?.Invoke(combater, this, hitPoint, harmValue, fromBuff: false, continueBuff: false);
			if (IsInShieldPoint)
			{
				bulletData.RealDamageType(combater);
				float num6 = 1f;
				num6 = DCombatDefine.ElementShield_CostRatio_Normal.ToFloat10000();
				num6 *= 1f + instigator.combater.GetAttributeValue(CharacterAttribKey.ShieldBreak).ToFloat10000();
				EarnShieldPoint(-bulletData.hitQpInc.Multi(num6));
			}
			long hp = _core.Hp;
			_core.Hp_harm(num3, bullet, null, combater);
			long hp2 = _core.Hp;
			if (combater != null && combater.Valid && combater.Alive && combater.BindChar != null)
			{
				_core.SetThreat(combater.BindChar.RemoteSerial, num3);
			}
			if (combater != null && combater.Valid && combater.Alive)
			{
				int suckHpRatio = combater._core.GetSuckHpRatio();
				if (suckHpRatio > 0)
				{
					long num7 = (hp - hp2) * suckHpRatio / 10000;
					if (num7 == 0L)
					{
						num7 = 1L;
					}
					combater._core.Hp_heal(num7, bullet, null, combater);
					Singleton<SignalManager>.Get().Find<Signal_Combat__DamageInfo>()?.Invoke(null, combater, hitPoint, new HarmValue((int)(-num7), in_physicCritical: false), fromBuff: false, continueBuff: false);
				}
			}
			flag2 = true;
			if (bulletData.elementEndureValue > 0)
			{
				int value = dCombatCalculator.CalcElementEndure(bulletData, bullet.Alias);
				Core.EarnElementEndure(bulletData.RealDamageType(combater), value, instigator);
			}
			dCombatCalculator.SetAttackerBulletMech(null, 0, 0f);
		}
		if (DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.Buff1))
		{
			int id2 = bulletData.buffID[0];
			float life = bulletData.buffTime[0];
			DCombatBuff dCombatBuff = CreateBuff(id2, life, instigator);
			flag2 |= dCombatBuff != null;
		}
		if (DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.Buff2))
		{
			int id3 = bulletData.buffID[1];
			float life2 = bulletData.buffTime[1];
			DCombatBuff dCombatBuff2 = CreateBuff(id3, life2, instigator);
			flag2 |= dCombatBuff2 != null;
		}
		if (DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.Buff3))
		{
			int id4 = bulletData.buffID[2];
			float life3 = bulletData.buffTime[2];
			DCombatBuff dCombatBuff3 = CreateBuff(id4, life3, instigator);
			flag2 |= dCombatBuff3 != null;
		}
		if (DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.Buff4))
		{
			int id5 = bulletData.buffID[3];
			float life4 = bulletData.buffTime[3];
			DCombatBuff dCombatBuff4 = CreateBuff(id5, life4, instigator);
			flag2 |= dCombatBuff4 != null;
		}
		if (DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.BuffGroup) && CreateBuffGroup(bulletData.buffGroupId, bulletData.buffGroupTime, instigator, in_allowNegativeGroup: false).Count > 0)
		{
			flag2 = true;
		}
		flag &= _core.Hp == 0;
		if ((Valid && Alive) | flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__HarmConfirm>()?.Invoke(bulletData, combater, this, bullet);
		}
		DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.Heal);
		if (bulletData.hitRpInc > 0 && (!InManual || bullet.RpCounterAfterColliderEnableDefender++ == 0))
		{
			EarnRp(bulletData.hitRpInc, bullet.SkillActionId, GLMisc.IsBulletIsRageBall(bulletData.ID));
		}
		if (bulletData.hitHpInc > 0 && GlobalConfig.HealBallId.Contains(bulletData.ID) && bullet.HealCounterAfterColliderEnableDefender++ == 0)
		{
			long heal = MaxHp.Multi(bulletData.hitHpInc.ToFloat10000());
			Core.Hp_heal(heal, bullet, null, combater);
			DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam != null)
			{
				List<DCombater> allAliveStandingCombater = manualCombatTeam.GetAllAliveStandingCombater();
				for (int num8 = 0; num8 < allAliveStandingCombater.Count; num8++)
				{
					DCombater dCombater = allAliveStandingCombater.get_Item(num8);
					if (dCombater != null && dCombater != this && dCombater.Alive)
					{
						dCombater.Core.Hp_heal(heal, bullet, null, combater);
					}
				}
			}
		}
		if (bulletData.hitSlpInc > 0 && GlobalConfig.SlpBallId.Contains(bulletData.ID) && bullet.SlpCounterAfterColliderEnableDefender++ == 0)
		{
			int hitSlpInc = bulletData.hitSlpInc;
			EarnSlp(hitSlpInc);
			DCombatTeam manualCombatTeam2 = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam2 != null)
			{
				List<DCombater> allAliveStandingCombater2 = manualCombatTeam2.GetAllAliveStandingCombater();
				for (int num9 = 0; num9 < allAliveStandingCombater2.Count; num9++)
				{
					DCombater dCombater2 = allAliveStandingCombater2.get_Item(num9);
					if (dCombater2 != null && dCombater2 != this && dCombater2.Alive)
					{
						dCombater2.EarnSlp(hitSlpInc);
					}
				}
			}
		}
		bool flag4 = false;
		DCombatDefine.HitType type = bullet.hitType;
		if (BindChar != null && BindChar.Data != null && BindChar.Data.hitAction[7] > 0 && _curState != null && _curState.Type == DCombatDefine.State.Attack && HasBuffType(45))
		{
			type = DCombatDefine.HitType.InterruptAttack;
			flag4 = true;
		}
		GameData_HitAction hitActionData = _core.GetHitActionData(ref type);
		if (hitActionData == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(bullet.hitSfxAsset))
		{
			CommonEffect commonEffect = CreateSfxEffect(bullet.hitSfxAsset, BindChar.ActiveModelData.sfxMatGroup, DCombatDefine.EffectSource.Hit);
			if (commonEffect != null)
			{
				if (bullet.hitEffForceRoot && BindChar.ActiveModel != null && BindChar.ActiveModel[bullet.hitEffForceRootOnPoint.ToString()] != null)
				{
					commonEffect.Body.position = BindChar.ActiveModel[bullet.hitEffForceRootOnPoint.ToString()].position;
				}
				else
				{
					commonEffect.Body.position = hitPoint;
				}
				if (hitDir != Vector3.zero)
				{
					commonEffect.Body.rotation = Quaternion.LookRotation(-hitDir);
				}
			}
			else
			{
				Debug.LogError("miss sfx: " + bullet.hitSfxAsset.Path);
			}
		}
		if (bullet.hitMM != HitMatModifierType.none)
		{
			AddMatModifierByStr(GlobalConfig.GetStr("GLOBAL_CONFIG_BULLETHIT_SUFFERMATCHANGE_" + bullet.hitMM.ToString().ToUpper()));
		}
		bool flag5 = combater?.Valid ?? false;
		if (!string.IsNullOrEmpty(bullet.hitEffAsset))
		{
			CommonEffect commonEffect2 = (flag5 ? combater.CreateEffect(bullet.hitEffAsset, null, BindChar.ActiveModel.CachedTrans, followPos: false, followRot: false, DCombatDefine.EffectSource.Hit) : CreateEffect(bullet.hitEffAsset, null, BindChar.ActiveModel.CachedTrans, followPos: false, followRot: false, DCombatDefine.EffectSource.Hit));
			if (combater != null && !flag5 && commonEffect2 != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__CombaterEffectRegister>()?.Invoke(commonEffect2, combater);
			}
			if (commonEffect2 != null)
			{
				if (bullet.hitEffForceRoot && BindChar.ActiveModel != null && BindChar.ActiveModel[bullet.hitEffForceRootOnPoint.ToString()] != null)
				{
					commonEffect2.Body.position = BindChar.ActiveModel[bullet.hitEffForceRootOnPoint.ToString()].position;
				}
				else
				{
					commonEffect2.Body.position = hitPoint;
				}
				if (hitDir != Vector3.zero)
				{
					commonEffect2.Body.rotation = Quaternion.LookRotation(-hitDir);
				}
				commonEffect2.Body.localPosition += commonEffect2.offset;
				commonEffect2.Body.localEulerAngles += commonEffect2.rotation;
			}
		}
		bool flag6 = DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.State) | flag;
		_tempConfirmHitBuff.Clear();
		GetBuffOfType(57, _tempConfirmHitBuff);
		if (_tempConfirmHitBuff.Count > 0 && _tempConfirmHitBuff.get_Item(_tempConfirmHitBuff.Count - 1).Data != null && !_tempConfirmHitBuff.get_Item(_tempConfirmHitBuff.Count - 1).Data.stringParam[0].IsNullOrEmpty() && !_tempConfirmHitBuff.get_Item(_tempConfirmHitBuff.Count - 1).Data.stringParam[1].IsNullOrEmpty())
		{
			string text = _tempConfirmHitBuff.get_Item(_tempConfirmHitBuff.Count - 1).Data.stringParam[0];
			string[] array2 = _tempConfirmHitBuff.get_Item(_tempConfirmHitBuff.Count - 1).Data.stringParam[1].Split(':');
			string bindPoint = EnumEffectBindPoint.v_root.ToString();
			bool flag7 = true;
			bool flag8 = false;
			if (array2.Length != 0)
			{
				bindPoint = array2[0];
			}
			if (array2.Length > 1)
			{
				flag7 = array2[1] == "true";
			}
			if (array2.Length > 2)
			{
				flag8 = array2[2] == "true";
			}
			bool flag9 = false;
			if (array2.Length > 3)
			{
				flag9 = array2[3] == "true";
			}
			DCombater dCombater3 = (flag9 ? combater : this);
			if (dCombater3 != null)
			{
				Transform bindPoint2 = null;
				if (dCombater3.BindChar != null && dCombater3.BindChar.ActiveModel != null)
				{
					bindPoint2 = dCombater3.BindChar.ActiveModel[bindPoint];
				}
				if (flag7 | flag8)
				{
					dCombater3.DestroyEffectByName(text);
				}
				dCombater3.CreateEffect(text, null, bindPoint2, flag7, flag8, DCombatDefine.EffectSource.Hit);
			}
		}
		else if (bullet.hitEffInHitAction && (!flag4 || flag6))
		{
			string effName = hitActionData.hitEffect;
			bool flag10 = !hitActionData.hitEffectBindPoint.IsNullOrEmpty();
			if (_core.GetInvincibleLevel(hitFrom) > bulletData.supressInvincibleLevel)
			{
				effName = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_HIT_EFFECT_INVINCIBLE);
				flag10 = false;
			}
			else if (_core.HaveHpShell)
			{
				effName = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_HIT_EFFECT_HP_SHELL);
				flag10 = false;
			}
			if (_hitEffectBySuffer != null)
			{
				_hitEffectBySuffer.Term();
			}
			if (flag10)
			{
				List<string> list = hitActionData.hitEffectBindPoint.ParseCommonStrFromStr_noCache();
				if (list.Count == 3)
				{
					Transform bindPoint3 = BindChar.ActiveModel[list.get_Item(0)];
					bool followPos = list.get_Item(1).ToBool();
					bool followRot = list.get_Item(2).ToBool();
					_hitEffectBySuffer = CreateEffect(effName, null, bindPoint3, followPos, followRot, DCombatDefine.EffectSource.Hit);
				}
			}
			else
			{
				_hitEffectBySuffer = (flag5 ? combater.CreateEffect(effName, null, BindChar.ActiveModel.CachedTrans, followPos: false, followRot: false, DCombatDefine.EffectSource.Hit) : CreateEffect(effName, null, BindChar.ActiveModel.CachedTrans, followPos: false, followRot: false, DCombatDefine.EffectSource.Hit));
				if (_hitEffectBySuffer != null)
				{
					if (bullet.hitEffForceRoot && BindChar.ActiveModel != null && BindChar.ActiveModel[bullet.hitEffForceRootOnPoint.ToString()] != null)
					{
						_hitEffectBySuffer.Body.position = BindChar.ActiveModel[bullet.hitEffForceRootOnPoint.ToString()].position;
					}
					else
					{
						_hitEffectBySuffer.Body.position = hitPoint;
					}
					if (hitDir != Vector3.zero)
					{
						_hitEffectBySuffer.Body.rotation = Quaternion.LookRotation(-hitDir);
					}
					_hitEffectBySuffer.Body.localPosition += _hitEffectBySuffer.offset;
					_hitEffectBySuffer.Body.localEulerAngles += _hitEffectBySuffer.rotation;
				}
			}
		}
		_tempConfirmHitBuff.Clear();
		if (bullet.pauseForHit)
		{
			combater?.BulletScaleTime(bullet.pauseForHitTimeScale, bullet.pauseForHitTime);
		}
		if (flag6)
		{
			if ((Valid && Alive && Priority <= 40 + hitActionData.priority) | flag)
			{
				if (flag)
				{
					ClearAllBuff();
				}
				_core.hitParams.hitAction = hitActionData;
				_core.hitParams.hitDir = hitDir;
				_core.hitParams.shiftScheme = DCombatDefine.HitShiftScheme.Skill;
				if (DCombatBulletSkill.InTrait(num2, DCombatDefine.BulletResult.Shift))
				{
					switch (hitActionData.type)
					{
					case 0:
					case 3:
					case 4:
					case 5:
					case 6:
					{
						_core.hitParams.shiftScheme = DCombatDefine.HitShiftScheme.Distance;
						float num10 = bullet.hitDistance + hitActionData.hitDistance;
						num10 *= BindChar.ActiveModel.TotalSpeedRatio;
						_core.hitParams.shiftParam = Mathf.Max(0f, num10);
						_core.hitParams.shiftWhenPause = bullet.hitShiftWhenPause;
						break;
					}
					case 1:
						_core.hitParams.shiftScheme = DCombatDefine.HitShiftScheme.MotionRatio;
						_core.hitParams.shiftParam = Mathf.Max(0f, bullet.hitMotionRatio + hitActionData.hitMotionRatio);
						break;
					}
				}
				_core.hitParams.withRotate = bullet.hitAutoRotate;
				_core.hitParams.bulletPauseTime = (bullet.hitActionWithPause ? bullet.pauseTimeForHitAction : 0f);
				_core.hitParams.bulletPauseTimeScale = (bullet.hitActionWithPause ? bullet.pauseTimeScaleForHitAction : 0f);
				SetState(DCombatDefine.State.Hit);
				Singleton<SignalManager>.Get().Find<Signal_Combat__AttackHit>()?.Invoke(combater, this, bullet);
				if (InManual)
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__HitMe>()?.Invoke(this);
				}
				if (combater != null)
				{
					if (hitActionData.type == 1)
					{
						Singleton<SignalManager>.Get().Find<Signal_Combat__HitByLaunch>()?.Invoke(combater, this);
					}
					else if (hitActionData.type == 2)
					{
						Singleton<SignalManager>.Get().Find<Signal_Combat__HitByFloat>()?.Invoke(combater, this);
					}
				}
			}
		}
		else
		{
			if (bullet.hitNoStateShakeTime > 0f && bullet.hitNoStateShakeIntensity > 0f)
			{
				BindChar.ActiveModel.Shake(bullet.hitNoStateShakeTime, bullet.hitNoStateShakeIntensity);
			}
			_ = _core.constFloatHit;
			if (bullet.noHitActionWithPause)
			{
				BulletScaleTime(bullet.pauseTimeScaleForNoHitAction, bullet.pauseTimeForNoHitAction);
			}
			if (bullet.shiftWhenNoHitAction && (bullet.weightLimit == 0f || (float)weight <= bullet.weightLimit))
			{
				Vector3 dest = BindChar.Position + hitDir * Mathf.Max(0f, bullet.hitDistance + hitActionData.hitDistance) * BindChar.ActiveModel.TotalSpeedRatio;
				BindChar.ActiveModel.Hop(dest, keepDir: true, rayCheck: true, BindChar.ActiveModel.useMonsterBarrier, enableCC: true);
			}
		}
		DCombatBuffHitStrike dCombatBuffHitStrike = _core.FindHitStrikeAction(hitFrom);
		if (dCombatBuffHitStrike == null)
		{
			return;
		}
		if (bulletData.hitStrikeTrigger == 0)
		{
			SkillAction skillAction = BindChar.SkillSystem.GetSkillAction(dCombatBuffHitStrike.skillAction0);
			if (skillAction != null)
			{
				if (InManual)
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__Shield>()?.Invoke(this);
				}
				RequestAttack(skillAction, DCombatDefine.SkillInvoke.HitStrike);
				destroyBuff(dCombatBuffHitStrike);
			}
		}
		else
		{
			if (bulletData.hitStrikeTrigger != 2)
			{
				return;
			}
			ReboundBullet(dCombatBuffHitStrike.bullet1, bullet, dCombatBuffHitStrike.bulletDelay);
			SkillAction skillAction2 = BindChar.SkillSystem.GetSkillAction(dCombatBuffHitStrike.skillAction1);
			if (skillAction2 != null)
			{
				if (InManual)
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__Shield>()?.Invoke(this);
				}
				RequestAttack(skillAction2, DCombatDefine.SkillInvoke.HitStrike);
				destroyBuff(dCombatBuffHitStrike);
			}
		}
	}

	private DCombatBuff DoShare(DCombatBulletSkill bullet)
	{
		_tempConfirmHitBuffDamageShare.Clear();
		GetBuffOfType2(77, _tempConfirmHitBuffDamageShare);
		if (_tempConfirmHitBuffDamageShare.Count > 0)
		{
			DCombatBuff result = null;
			foreach (DCombatBuffDamageShare item in _tempConfirmHitBuffDamageShare)
			{
				if (item.bulletAlias.IsNullOrEmpty() || bullet.Alias.LineSpliteContain_and(item.bulletAlias))
				{
					int iD = item.Data.ID;
					List<DCombater> combaters = new List<DCombater>();
					Singleton<DCombatManager>.Get().GetCombatersInConditions(ref combaters, null, Camp, null, iD);
					if (combaters.Count > _dsCombaters.Count)
					{
						_dsCombaters = combaters;
						result = item;
					}
				}
			}
			_tempConfirmHitBuffDamageShare.Clear();
			return result;
		}
		_tempConfirmHitBuffDamageShare.Clear();
		return null;
	}

	public void ConfirmSpecialHarm(long harmValue, DCombatBuff source, bool fromBuff, bool continueBuff, bool in_showDamageText = true, bool ignoreShell = false)
	{
		if (source == null || source.Instigator == null || _core == null)
		{
			Debug.LogError("null buff harm source");
		}
		else if (_core.Hp > 0)
		{
			if (harmValue != 0L)
			{
				HarmValue harm = new HarmValue((int)harmValue, in_physicCritical: false);
				harm.Show = in_showDamageText;
				Singleton<SignalManager>.Get().Find<Signal_Combat__DamageInfo>()?.Invoke(source.Instigator.combater, _core.Self, Vector3.zero, harm, fromBuff, continueBuff);
			}
			_core.SetAttacker(source.Instigator.combater);
			_core.Hp_harm(harmValue, null, source, source.Instigator.combater, ignoreShell);
			CheckFail((source.Data.type == 15) ? DCombatDefine.HitType.TerminateSuicide : DCombatDefine.HitType.KnockoutByDot);
		}
	}

	public void ConfirmSpecialHarm2(HarmValue harmValue, DCombatBuff source, bool fromBuff, bool continueBuff)
	{
		if (source == null || source.Instigator == null || source.Data == null || _core == null)
		{
			Debug.LogError("null buff harm source");
		}
		else if (_core.Hp > 0)
		{
			if (harmValue.Harm != 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__DamageInfo>()?.Invoke(source.Instigator.combater, _core.Self, Vector3.zero, harmValue, fromBuff, continueBuff);
			}
			_core.SetAttacker(source.Instigator.combater);
			_core.Hp_harm(harmValue.Harm, null, source, source.Instigator.combater);
			CheckFail();
		}
	}

	public void CheckFail(DCombatDefine.HitType hitType = DCombatDefine.HitType.KnockoutByDot)
	{
		if (_core != null && _core.Hp == 0L && _core.Self.State != DCombatDefine.State.Hit && _core.Self.State != DCombatDefine.State.Fail)
		{
			int id = _core.BindChar.Data.hitAction[(int)hitType];
			GameData_HitAction data = Singleton<DataHub>.Get().GetData<GameData_HitAction>(id);
			_core.hitParams.hitAction = data;
			_core.hitParams.bulletPauseTime = 0f;
			_core.Self.ClearAllBuff();
			_core.Self.SetState(DCombatDefine.State.Hit);
		}
	}

	public void SetState(DCombatDefine.State state)
	{
		ChangeState(state);
	}

	public List<int> CreateBuffGroup(int in_buffGroupID, float in_lifeTime = 0f, DCombatDefine.CombatContext in_instigator = null, bool in_allowNegativeGroup = true, bool in_allowNegativeBuff = true)
	{
		List<int> list = new List<int>();
		GameData_BuffGroup gameData_BuffGroup = null;
		bool flag = false;
		if (in_buffGroupID < 0)
		{
			if (in_allowNegativeGroup)
			{
				in_buffGroupID = -in_buffGroupID;
				flag = true;
				gameData_BuffGroup = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(in_buffGroupID);
			}
		}
		else
		{
			gameData_BuffGroup = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(in_buffGroupID);
		}
		if (gameData_BuffGroup == null)
		{
			return list;
		}
		if (!gameData_BuffGroup.levelSource.IsNullOrEmpty())
		{
			int idAddByLevelSource = GLMisc.GetIdAddByLevelSource(gameData_BuffGroup.levelSource, this);
			if (idAddByLevelSource > 0)
			{
				gameData_BuffGroup = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(in_buffGroupID + idAddByLevelSource);
			}
			if (gameData_BuffGroup == null)
			{
				return list;
			}
		}
		DCombatDefine.CombatContext combatContext = in_instigator;
		if (combatContext == null)
		{
			combatContext = SnapshotCombatContext();
		}
		for (int i = 0; i < gameData_BuffGroup.buffID.Length; i++)
		{
			int num = gameData_BuffGroup.buffID[i];
			if (num == 0 || (!in_allowNegativeBuff && num < 0))
			{
				continue;
			}
			float life = gameData_BuffGroup.buffTime[i];
			if (in_lifeTime != 0f)
			{
				life = in_lifeTime;
			}
			if (flag && num > 0)
			{
				CreateBuff(-1 * num, life, combatContext);
				continue;
			}
			DCombatBuff dCombatBuff = CreateBuff(num, life, combatContext);
			if (dCombatBuff != null)
			{
				list.Add(dCombatBuff.ID);
			}
		}
		CheckSkillAux(32, in_instigator?.combater, this, null, null, gameData_BuffGroup.buffGroupAlias);
		in_instigator?.combater?.CheckSkillAux(38, in_instigator?.combater, this, null, null, gameData_BuffGroup.buffGroupAlias);
		return list;
	}

	public DCombatBuff CreateBuff(int id, float life, DCombatDefine.CombatContext instigator)
	{
		if (id > 0)
		{
			GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(id);
			if (data != null)
			{
				int result = 0;
				string[] targetParams = null;
				if (!data.buffEffectTarget.IsNullOrEmpty())
				{
					targetParams = data.buffEffectTarget.Split(';');
					if (targetParams.Length != 0)
					{
						int.TryParse(targetParams[0], out result);
					}
				}
				switch (result)
				{
				case 4:
					_tempCreateBuff1.Clear();
					Singleton<DCombatManager>.Get().GetAllCombaters(ref _tempCreateBuff1);
					if (!_tempCreateBuff1.Contains(this))
					{
						_tempCreateBuff1.Add(this);
					}
					foreach (DCombater item in _tempCreateBuff1)
					{
						if (item.Alive && item.Owner == this)
						{
							item.DoCreateBuff(id, life, instigator);
						}
					}
					_tempCreateBuff1.Clear();
					break;
				case 5:
					if (targetParams.Length < 2)
					{
						return null;
					}
					_tempCreateBuff2.Clear();
					Singleton<DCombatManager>.Get().GetAllCombaters(ref _tempCreateBuff2);
					if (!_tempCreateBuff2.Contains(this))
					{
						_tempCreateBuff2.Add(this);
					}
					foreach (DCombater item2 in _tempCreateBuff2)
					{
						if (item2.Alive && item2.BindChar != null && item2.BindChar.Data != null && item2.BindChar.Data.alias.LineSpliteContain_and(targetParams[1]))
						{
							bool flag2 = true;
							if (targetParams.Length > 2)
							{
								flag2 = ((targetParams[2].ToInt() <= 0) ? (item2.Camp != Camp) : (item2.Camp == Camp));
							}
							if (flag2 && targetParams.Length > 3 && !targetParams[3].ToBool() && item2 == this)
							{
								flag2 = false;
							}
							if (flag2)
							{
								item2.DoCreateBuff(id, life, instigator);
							}
						}
					}
					_tempCreateBuff2.Clear();
					break;
				case 6:
					foreach (DCombater campCombater in Singleton<DCombatManager>.Get().GetCampCombaters())
					{
						bool flag3 = true;
						if (targetParams.Length == 2)
						{
							flag3 = campCombater.BindChar != null && campCombater.BindChar.Data != null && campCombater.BindChar.Data.element_type == targetParams[1];
						}
						if (campCombater.Alive & flag3)
						{
							campCombater.DoCreateBuff(id, life, instigator);
						}
					}
					break;
				case 7:
					foreach (DCombater campCombater2 in Singleton<DCombatManager>.Get().GetCampCombaters(Camp.Blue))
					{
						bool flag = true;
						if (targetParams.Length == 2 && targetParams[1].ToBool())
						{
							flag = campCombater2 != this;
						}
						if (campCombater2.Alive & flag)
						{
							campCombater2.DoCreateBuff(id, life, instigator);
						}
					}
					break;
				case 8:
					Owner?.DoCreateBuff(id, life, instigator);
					break;
				case 9:
				{
					if (targetParams.Length < 4)
					{
						return null;
					}
					Camp value = (Camp)targetParams[1].ToInt();
					if (targetParams.Length > 4)
					{
						Singleton<DCombatManager>.Get().GetCombatersInConditions(ref _tempBuffCombaters, null, value, targetParams[4].ToBool());
					}
					else
					{
						Singleton<DCombatManager>.Get().GetCombatersInConditions(ref _tempBuffCombaters, null, value);
					}
					if (_tempBuffCombaters.Count == 0)
					{
						return null;
					}
					switch (targetParams[3].ToInt())
					{
					case 0:
						_tempBuffCombaters.Sort((DCombater x, DCombater y) => GetCombaterValue(x, targetParams[2]).CompareTo(GetCombaterValue(y, targetParams[2])));
						_tempBuffCombaters.get_Item(0).DoCreateBuff(id, life, instigator);
						break;
					case 1:
						_tempBuffCombaters.Sort((DCombater x, DCombater y) => -GetCombaterValue(x, targetParams[2]).CompareTo(GetCombaterValue(y, targetParams[2])));
						_tempBuffCombaters.get_Item(0).DoCreateBuff(id, life, instigator);
						break;
					}
					break;
				}
				case 10:
				{
					DCombatTeam manualCombatTeam2 = Singleton<DCombatManager>.Get().GetManualCombatTeam();
					if (manualCombatTeam2 == null)
					{
						break;
					}
					List<Member> members2 = null;
					manualCombatTeam2.GetAllStandings(ref members2);
					bool flag4 = true;
					if (targetParams.Length >= 2)
					{
						flag4 = targetParams[1].ToBool();
					}
					foreach (Member item3 in members2)
					{
						if (item3?.combater != null && item3.combater.Alive && item3.combater.InManual == flag4)
						{
							item3.combater.DoCreateBuff(id, life, instigator);
						}
					}
					break;
				}
				case 11:
				{
					DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
					if (manualCombatTeam == null)
					{
						break;
					}
					List<Member> members = null;
					manualCombatTeam.GetAllStandings(ref members);
					int num = 0;
					if (targetParams.Length >= 2)
					{
						num = targetParams[1].ToInt();
					}
					foreach (Member item4 in members)
					{
						if (item4?.combater?.Data != null && item4.combater.Alive && item4.combater.Data.attackType == num)
						{
							item4.combater.DoCreateBuff(id, life, instigator);
						}
					}
					break;
				}
				default:
				{
					List<DCombater> buffEffectOtherTarget = getBuffEffectOtherTarget(result);
					for (int i = 0; i < buffEffectOtherTarget.Count; i++)
					{
						buffEffectOtherTarget.get_Item(i).DoCreateBuff(id, life, instigator);
					}
					break;
				}
				case 0:
					break;
				}
				if (result != 0 && result != 3)
				{
					return null;
				}
			}
		}
		return DoCreateBuff(id, life, instigator);
		static int GetCombaterValue(DCombater c, string s)
		{
			if (s.get_Chars(0) == '#')
			{
				return c.GetAttributeValue((CharacterAttribKey)s.Substring(1).ToInt());
			}
			return c.GetSpecialValue(s);
		}
	}

	public DCombatBuff DoCreateBuff(int id, float life, DCombatDefine.CombatContext instigator)
	{
		if (id == 0)
		{
			return null;
		}
		bool flag = false;
		if (id < 0)
		{
			id = -id;
			flag = true;
		}
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(id);
		if (data == null)
		{
			return null;
		}
		id += GLMisc.GetIdAddByLevelSource(data.LevelSource, instigator?.combater);
		if (flag)
		{
			DestroyBuffByDataId(id);
			return null;
		}
		data = Singleton<DataHub>.Get().GetData<GameData_Buff>(id);
		if (data == null)
		{
			return null;
		}
		DCombatBuff dCombatBuff = null;
		DCombatBuff value = null;
		int num = id;
		int num2 = id;
		int buffTransfer = GetBuffTransfer(num2, out var out_nowBuff);
		if (buffTransfer > 0 && out_nowBuff != null)
		{
			num = buffTransfer;
			data = Singleton<DataHub>.Get().GetData<GameData_Buff>(num);
			if (data == null)
			{
				return null;
			}
			int iD = out_nowBuff.Data.ID;
			if (iD == num)
			{
				dCombatBuff = out_nowBuff;
				dCombatBuff.UnBind();
			}
			else if (GLMisc.IsBuffIdElement(num2) && GLMisc.IsBuffIdElement(iD))
			{
				SSReport.ssReportDungeon.elementReaction++;
				if (instigator != null && instigator.combater != null && instigator.combater != this)
				{
					instigator.combater.CheckSkillAux(29, instigator.combater, this, null, null, num.ToString());
					instigator.combater.CheckSkillAux(35, instigator.combater, this, new long[2] { num2, iD }, null, num.ToString());
				}
				DestroyBuffsByAlias("ElementState_Effect");
				if (num2 == iD)
				{
					out_nowBuff.AddBuffCount(1);
					out_nowBuff.ResetLife();
				}
				else if (!HasBuffOfAlias("KeepElementState"))
				{
					out_nowBuff.AddBuffCount(-1);
				}
				int num3 = out_nowBuff.Count;
				if (!HasBuff(iD))
				{
					num3 = 0;
				}
				if (num3 > 0)
				{
					DCombatBuffCreateBuffGroup dCombatBuffCreateBuffGroup = out_nowBuff as DCombatBuffCreateBuffGroup;
					for (int i = 0; i < num3; i++)
					{
						dCombatBuffCreateBuffGroup?.DoTrigger();
					}
				}
				Singleton<SignalManager>.Get().Find<Signal_Combat__ElementReaction>()?.Invoke(this, iD, num2, num);
			}
			else
			{
				DestroyBuffByDataId(iD);
			}
		}
		bool flag2 = true;
		bool flag3 = false;
		if (_core != null && dCombatBuff == null && data != null)
		{
			if (_buffCounters.ContainsKey(data.ID) && _buffCounters.get_Item(data.ID) > _MAX_BUFF_CREATE_PER_UPDATE)
			{
				return null;
			}
			if (!_core.CanImmunizeBuff(data.type, data.buffAlias))
			{
				DCombatDefine.BuffType type = (DCombatDefine.BuffType)data.type;
				if (_buffPool.TryGetValue(num, out value))
				{
					if (!DCombatBuff.CheckFungible(type))
					{
						return null;
					}
					if (instigator?.combater != null)
					{
						if (data.overlyingType == 2)
						{
							flag3 = true;
							flag2 = false;
						}
						else if (data.overlyingType == 1)
						{
							DCombatBuff buff = value.GetBuff(instigator.combater);
							if (buff == null)
							{
								flag2 = false;
							}
							else
							{
								value = buff;
							}
						}
					}
					if (!flag2)
					{
						dCombatBuff = ((!flag3) ? ObjectCache<DCombatBuff>.Get(type.ToString()) : value);
					}
					else
					{
						dCombatBuff = value;
						dCombatBuff.UnBind();
						dCombatBuff.AddBuffCount(1);
						dCombatBuff.Cancel();
					}
				}
				else
				{
					dCombatBuff = ObjectCache<DCombatBuff>.Get(type.ToString());
					_buffPool.set_Item(num, dCombatBuff);
				}
			}
		}
		if (dCombatBuff != null)
		{
			if (!flag3)
			{
				dCombatBuff.Bind(_core, data, life, instigator);
			}
			long[] in_extraParamLong = new long[1] { data.ID };
			CheckSkillAux(31, instigator?.combater, this, in_extraParamLong, null, data.buffAlias);
			if (instigator != null)
			{
				CheckSkillAux(22, instigator.combater, this, in_extraParamLong, null, dCombatBuff.Data.buffAlias);
				instigator.combater?.CheckSkillAux(50, instigator.combater, this, in_extraParamLong, null, dCombatBuff.Data.buffAlias);
				if (instigator.combater != null)
				{
					instigator.combater.CheckSkillAux(30, instigator.combater, this, in_extraParamLong, null, dCombatBuff.Data.buffAlias);
				}
			}
			if (!flag2)
			{
				if (data.overlyingType == 1)
				{
					value.AddBuff(dCombatBuff);
				}
				else if (data.overlyingType == 2)
				{
					value.ExpandLife((life == 0f) ? value.Data.life : life, changeMaxLife: true);
				}
			}
			if (_buffCounters.ContainsKey(dCombatBuff.Data.ID))
			{
				_buffCounters.get_Item(dCombatBuff.Data.ID)++;
			}
			else
			{
				_buffCounters.Add(dCombatBuff.Data.ID, 1);
			}
		}
		return dCombatBuff;
	}

	public void DestroyBuffByBuffId(int buffId, bool isQuit = false)
	{
		_tempListBuff2.Clear();
		GetAllBuffs(_tempListBuff2);
		DCombatBuff buff = _tempListBuff2.Find((DCombatBuff x) => x.ID == buffId);
		_tempListBuff2.Clear();
		if (isQuit)
		{
			DoRemoveBuff(buff, removeAllSameIdBuff: false);
		}
		else
		{
			destroyBuff(buff, removeAllSameIdBuff: false);
		}
	}

	public void DestroyBuffByDataId(int dataId, bool isQuit = false)
	{
		if (_buffPool.TryGetValue(dataId, out var value))
		{
			if (isQuit)
			{
				DoRemoveBuff(value);
			}
			else
			{
				destroyBuff(value);
			}
		}
	}

	public void DestroyBuffsByBuffGroupId(int groupId)
	{
		GameData_BuffGroup data = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(groupId);
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < data.buffID.Length; i++)
		{
			int num = data.buffID[i];
			if (num > 0)
			{
				DestroyBuffByDataId(num);
			}
		}
	}

	public void DestroyBuffsByAlias(string alias)
	{
		List<DCombatBuff> buffOfAlias = GetBuffOfAlias(alias);
		if (buffOfAlias == null)
		{
			return;
		}
		foreach (DCombatBuff item in buffOfAlias)
		{
			destroyBuff(item, removeAllSameIdBuff: false);
		}
	}

	private void destroyBuff(DCombatBuff buff, bool removeAllSameIdBuff = true)
	{
		if (buff != null)
		{
			DoRemoveBuff(buff, removeAllSameIdBuff);
			CheckSkillAux(37, this, null, new long[1] { buff.Data.ID }, null, buff.Data.buffAlias);
			buff.Instigator?.combater?.CheckSkillAux(49, buff.Instigator.combater, this, new long[1] { buff.Data.ID }, null, buff.Data.buffAlias);
		}
	}

	public void RemoveBuff(DCombatBuff buff)
	{
		destroyBuff(buff);
	}

	public void DoRemoveBuff(DCombatBuff buff, bool removeAllSameIdBuff = true)
	{
		if (buff == null)
		{
			return;
		}
		if (removeAllSameIdBuff)
		{
			if (_buffPool.Remove(buff.Data.ID))
			{
				buff.MeAndAllNextBuff_dispose();
			}
			return;
		}
		DCombatBuff buff2 = GetBuff(buff.Data.ID);
		if (buff2 == null)
		{
			return;
		}
		var (flag, dCombatBuff) = buff2.RemoveBuff(buff);
		if (flag)
		{
			if (dCombatBuff == null)
			{
				_buffPool.Remove(buff.Data.ID);
			}
			else
			{
				_buffPool.set_Item(buff.Data.ID, dCombatBuff);
			}
			buff.Dispose();
		}
	}

	public void ClearAllBuff(bool isQuit = false)
	{
		_buffPoolRemoveUsage.Clear();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			_buffPoolRemoveUsage.Add(item.Key);
		}
		for (int i = 0; i < _buffPoolRemoveUsage.Count; i++)
		{
			DestroyBuffByDataId(_buffPoolRemoveUsage.get_Item(i), isQuit);
		}
	}

	public void ClearBuffOfType(DCombatDefine.BuffType type)
	{
		_buffPoolRemoveUsage.Clear();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.type == (byte)type)
			{
				_buffPoolRemoveUsage.Add(item.Value.Data.ID);
			}
		}
		for (int i = 0; i < _buffPoolRemoveUsage.Count; i++)
		{
			DestroyBuffByDataId(_buffPoolRemoveUsage.get_Item(i));
		}
	}

	public void ClearBuffOfAlias(string in_alias)
	{
		if (string.IsNullOrEmpty(in_alias))
		{
			return;
		}
		_buffPoolRemoveUsage.Clear();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.buffAlias.LineSpliteContain_and(in_alias))
			{
				_buffPoolRemoveUsage.Add(item.Value.Data.ID);
			}
		}
		for (int i = 0; i < _buffPoolRemoveUsage.Count; i++)
		{
			DestroyBuffByDataId(_buffPoolRemoveUsage.get_Item(i));
		}
	}

	public bool HasBuff(int id)
	{
		return _buffPool.ContainsKey(id);
	}

	public DCombatBuff GetBuff(int id)
	{
		if (!HasBuff(id))
		{
			return null;
		}
		return _buffPool.get_Item(id);
	}

	public List<DCombatBuff> GetAllBuffs(List<DCombatBuff> list)
	{
		if (list == null)
		{
			list = new List<DCombatBuff>();
		}
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null)
			{
				DCombatBuff value = item.Value;
				if (value.NextBuff == null)
				{
					list.Add(value);
				}
				else
				{
					value.MeAndAllNextBuff_addRange(list);
				}
			}
		}
		return list;
	}

	public int GetOwnBuffOfAlias(string in_alias)
	{
		int result = 0;
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data != null && DataMisc.IsBuffDataHasAlias(item.Value.Data.ID, in_alias))
			{
				result = item.Value.Data.ID;
				break;
			}
		}
		return result;
	}

	public void SetBuffLifeOfAlias(string in_alias, float in_life, float in_percent = 0f)
	{
		_tempListSetBuffLifeOfAlias.Clear();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			_tempListSetBuffLifeOfAlias.Add(item.Value);
		}
		for (int i = 0; i < _tempListSetBuffLifeOfAlias.Count; i++)
		{
			if (_tempListSetBuffLifeOfAlias.get_Item(i) != null && _tempListSetBuffLifeOfAlias.get_Item(i).Data != null && DataMisc.IsBuffDataHasAlias(_tempListSetBuffLifeOfAlias.get_Item(i).Data.ID, in_alias))
			{
				_ = _tempListSetBuffLifeOfAlias.get_Item(i).Life;
				if (in_percent > 0f)
				{
					in_life = _tempListSetBuffLifeOfAlias.get_Item(i).MaxLife * in_percent;
				}
				_tempListSetBuffLifeOfAlias.get_Item(i).MeAndAllNextBuff_setLife(in_life);
			}
		}
		_tempListSetBuffLifeOfAlias.Clear();
	}

	public void AddBuffCountOfAlias(string in_alias, int in_add)
	{
		_tempAddBuffCountOfAlias.Clear();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			_tempAddBuffCountOfAlias.Add(item.Value);
		}
		for (int i = 0; i < _tempAddBuffCountOfAlias.Count; i++)
		{
			if (_tempAddBuffCountOfAlias.get_Item(i) != null && _tempAddBuffCountOfAlias.get_Item(i).Data != null && DataMisc.IsBuffDataHasAlias(_tempAddBuffCountOfAlias.get_Item(i).Data.ID, in_alias))
			{
				_tempAddBuffCountOfAlias.get_Item(i).MeAndAllNextBuff_addBuffCount(in_add);
			}
		}
		_tempAddBuffCountOfAlias.Clear();
	}

	public bool HasBuffOfAlias(string in_alias, DCombater instigator = null)
	{
		if (!string.IsNullOrEmpty(in_alias))
		{
			foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
			{
				if (item.Value != null && item.Value.Data != null && DataMisc.IsBuffDataHasAlias(item.Value.Data.ID, in_alias) && (instigator == null || item.Value.GetBuff(instigator) != null))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool HasBuffOfAliasList(string in_aliasList)
	{
		if (string.IsNullOrEmpty(in_aliasList))
		{
			return false;
		}
		string[] array = in_aliasList.Split(';');
		foreach (string in_alias in array)
		{
			if (HasBuffOfAlias(in_alias))
			{
				return true;
			}
		}
		return false;
	}

	public void ExpandBuffTime(string in_alias, float in_sec, float in_percent)
	{
		if (string.IsNullOrEmpty(in_alias))
		{
			return;
		}
		_tempExpandBuffTime.Clear();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			_tempExpandBuffTime.Add(item.Value);
		}
		for (int i = 0; i < _tempExpandBuffTime.Count; i++)
		{
			if (_tempExpandBuffTime.get_Item(i) != null && _tempExpandBuffTime.get_Item(i).Data != null && DataMisc.IsBuffDataHasAlias(_tempExpandBuffTime.get_Item(i).Data.ID, in_alias) && _tempExpandBuffTime.get_Item(i).Life > 0f && _tempExpandBuffTime.get_Item(i).MaxLife > 0f && _tempExpandBuffTime.get_Item(i).Life.IsFinite() && (in_sec != 0f || in_percent != 0f))
			{
				float in_expandSec = in_sec;
				if (in_sec == 0f)
				{
					in_expandSec = _tempExpandBuffTime.get_Item(i).MaxLife * in_percent;
				}
				_ = _tempExpandBuffTime.get_Item(i).Life;
				_tempExpandBuffTime.get_Item(i).MeAndAllNextBuff_expandLife(in_expandSec);
			}
		}
		_tempExpandBuffTime.Clear();
	}

	public int GetBuffTransfer(int in_incomeX, out DCombatBuff out_nowBuff)
	{
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value == null || string.IsNullOrEmpty(item.Value.Data.buffTransfer))
			{
				continue;
			}
			List<List<int>> list = item.Value.Data.buffTransfer.ParseMultiIntFromStr_cache();
			for (int i = 0; i < list.Count; i++)
			{
				List<int> list2 = list.get_Item(i);
				if (list2.Count == 2)
				{
					int num = list2.get_Item(0);
					int result = list2.get_Item(1);
					if (num == in_incomeX)
					{
						out_nowBuff = item.Value;
						return result;
					}
				}
			}
		}
		out_nowBuff = null;
		return 0;
	}

	public void GetBuffOfType(int in_buffType, List<DCombatBuff> out_list)
	{
		if (!HasBuffType(in_buffType) || out_list == null)
		{
			return;
		}
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.type == in_buffType)
			{
				item.Value.MeAndAllNextBuff_addRange(out_list);
			}
		}
	}

	public void GetBuffOfType2<T>(int in_buffType, List<T> out_list) where T : DCombatBuff
	{
		if (!HasBuffType(in_buffType) || out_list == null)
		{
			return;
		}
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.type == in_buffType)
			{
				item.Value.MeAndAllNextBuff_addRange2(out_list);
			}
		}
	}

	public DCombatBuff GetOneBuffOfAlias(string in_buffAlias)
	{
		if (!HasBuffOfAlias(in_buffAlias))
		{
			return null;
		}
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data != null && DataMisc.IsBuffDataHasAlias(item.Value.Data.ID, in_buffAlias))
			{
				return item.Value;
			}
		}
		return null;
	}

	public List<DCombatBuff> GetBuffOfAlias(string in_buffAlias)
	{
		if (!HasBuffOfAlias(in_buffAlias))
		{
			return null;
		}
		List<DCombatBuff> list = new List<DCombatBuff>();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data != null && DataMisc.IsBuffDataHasAlias(item.Value.Data.ID, in_buffAlias))
			{
				item.Value.MeAndAllNextBuff_addRange(list);
			}
		}
		return list;
	}

	public List<DCombatBuff> GetBuffOfShow(int show)
	{
		List<DCombatBuff> list = new List<DCombatBuff>();
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data != null && item.Value.Data.show == show)
			{
				item.Value.MeAndAllNextBuff_addRange(list);
			}
		}
		return list;
	}

	public int GetBuffMaxCount(int buffId)
	{
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(buffId);
		if (data == null)
		{
			return 0;
		}
		_tempGetBuffMaxCount.Clear();
		GetBuffOfType(61, _tempGetBuffMaxCount);
		foreach (DCombatBuff item in _tempGetBuffMaxCount)
		{
			if (item is DCombatBuffSetMaxCount dCombatBuffSetMaxCount && DataMisc.IsBuffDataHasAlias(buffId, dCombatBuffSetMaxCount.alias))
			{
				_tempGetBuffMaxCount.Clear();
				return dCombatBuffSetMaxCount.maxCount;
			}
		}
		_tempGetBuffMaxCount.Clear();
		return Math.Max(data.maxCount, 1);
	}

	public float GetBuffCycle(int buffId)
	{
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(buffId);
		if (data == null || data.cycle == 0f)
		{
			return 0f;
		}
		_tempGetBuffCycle.Clear();
		GetBuffOfType2(76, _tempGetBuffCycle);
		if (_tempGetBuffCycle.Count > 0)
		{
			float num = 1f;
			foreach (DCombatBuffChangeBuffCycle item in _tempGetBuffCycle)
			{
				if (DataMisc.IsBuffDataHasAlias(buffId, item.alias))
				{
					num += item.percent;
				}
			}
			float result = Mathf.Max(data.cycle * num, 0.01f);
			_tempGetBuffCycle.Clear();
			return result;
		}
		_tempGetBuffCycle.Clear();
		return data.cycle;
	}

	public int GetElementEndureAfterBuff(int type, int value)
	{
		int num = value;
		float num2 = 0f;
		int num3 = 0;
		_tempGetElementEndureAfterBuff.Clear();
		GetBuffOfType(63, _tempGetElementEndureAfterBuff);
		foreach (DCombatBuff item in _tempGetElementEndureAfterBuff)
		{
			if (item is DCombatBuffChangeElementEndureRatio dCombatBuffChangeElementEndureRatio && dCombatBuffChangeElementEndureRatio.type == type)
			{
				num2 += dCombatBuffChangeElementEndureRatio.changeRatio;
				num3 += dCombatBuffChangeElementEndureRatio.changeValue;
			}
		}
		_tempGetElementEndureAfterBuff.Clear();
		num += value.Multi(num2) + num3;
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	public DCombatBuff GetShocking()
	{
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.type == 13)
			{
				return item.Value;
			}
		}
		return null;
	}

	public DCombatBuff GetTutorialBuff()
	{
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.type == 51)
			{
				return item.Value;
			}
		}
		return null;
	}

	public DCombatBuffStunning GetStunningBuff(DCombatBuffStunning in_exceptMe)
	{
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value != in_exceptMe && item.Value.Data.type == 43 && item.Value is DCombatBuffStunning result)
			{
				return result;
			}
		}
		return null;
	}

	public int GetElementChangeBuffType()
	{
		_tempElementChangeBuffs.Clear();
		GetBuffOfType2(79, _tempElementChangeBuffs);
		if (_tempElementChangeBuffs.Count == 0)
		{
			return 0;
		}
		_tempElementChangeBuffs.Sort((DCombatBuffElementChange x, DCombatBuffElementChange y) => -x.priority.CompareTo(y.priority));
		return Mathf.Clamp(_tempElementChangeBuffs.get_Item(0).type, 0, 4);
	}

	public bool HasBuffType(int in_buffType)
	{
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.type == in_buffType)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasElementBuffType()
	{
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (GLMisc.IsBuffAliasElement(item.Value.Data.buffAlias))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasWeakElementBuff(int elemType)
	{
		return elemType switch
		{
			0 => HasBuffOfAlias("dungeon_DamageResist_PhysicDown"), 
			1 => HasBuffOfAlias("dungeon_DamageResist_FireDown"), 
			2 => HasBuffOfAlias("dungeon_DamageResist_ThunderDown"), 
			3 => HasBuffOfAlias("dungeon_DamageResist_IceDown"), 
			4 => HasBuffOfAlias("dungeon_DamageResist_WindDown"), 
			_ => false, 
		};
	}

	public bool HasDamageInvalid(int elemType)
	{
		foreach (KeyValuePair<int, DCombatBuff> item in _buffPool)
		{
			if (item.Value != null && item.Value.Data.type == 80 && item.Value is DCombatBuffDamageInvalid dCombatBuffDamageInvalid && dCombatBuffDamageInvalid.type == elemType)
			{
				return true;
			}
		}
		return false;
	}

	public DCombatBulletSkill CreateBullet(string bulletName, string alias, Transform bindPoint, bool followPos, bool followRot, DCombatDefine.EffectSource source, int bulletID, Skill skill, float speed, int skillActionId, DCombater in_combaterSource = null)
	{
		if (!bulletName.IsNullOrEmpty())
		{
			CommonEffect lifeExpandabledBulletOfName = MonoSingleton<EffectMgr>.Get().GetLifeExpandabledBulletOfName(bulletName);
			if (lifeExpandabledBulletOfName != null)
			{
				lifeExpandabledBulletOfName.AddTimeLeft(lifeExpandabledBulletOfName.lifeTime);
				return null;
			}
		}
		if (_bulletCounter++ > _MAX_BULLET_CREATE_PER_UPDATE)
		{
			return null;
		}
		DCombatBulletSkill dCombatBulletSkill = null;
		DCombater dCombater = in_combaterSource;
		if (dCombater == null)
		{
			dCombater = this;
		}
		dCombatBulletSkill = DCombatBulletSkill.Make(dCombater, bulletID, skill, bulletName, bindPoint, speed, alias, skillActionId, IsSupporter);
		if (dCombatBulletSkill != null)
		{
			EffectInit(dCombatBulletSkill, bindPoint, followPos, followRot, source);
		}
		return dCombatBulletSkill;
	}

	public DCombatBulletSkill ReboundBullet(int bulletID, DCombatBulletSkill bullet, float delay)
	{
		DCombatBulletSkill dCombatBulletSkill = null;
		if (Valid)
		{
			if (bulletID == 0)
			{
				bulletID = bullet.bulletID;
			}
			dCombatBulletSkill = DCombatBulletSkill.Clone(this, bulletID, null, bullet, null, "rebound", -1);
			if (dCombatBulletSkill != null)
			{
				EffectInit(dCombatBulletSkill, null, followPos: false, followRot: false, DCombatDefine.EffectSource.Hit);
				Vector3 vector = bullet.Body.rotation * Vector3.forward;
				vector.x = 0f - vector.x;
				vector.z = 0f - vector.z;
				if (vector != Vector3.zero)
				{
					dCombatBulletSkill.Body.rotation = Quaternion.LookRotation(vector);
				}
				dCombatBulletSkill.Body.position = BindChar.ActiveModel.CachedTrans.TransformPoint(bullet.OriginRelPos);
				if (delay != 0f)
				{
					dCombatBulletSkill.useDelay = true;
					dCombatBulletSkill.delayForArt = delay;
				}
			}
		}
		return dCombatBulletSkill;
	}

	public void CreateBuffEffect(string effName, string alias, Transform bindPoint, bool followPos, bool followRot, DCombatDefine.EffectSource source, float lifeTime = -1f, DCombatBuff buff = null, int buffGroupId = 0, string param = null)
	{
		if (effName.IsNullOrEmpty())
		{
			return;
		}
		effName = ActionEvent_bullet.EFF_SRC_PATH + effName;
		CommonEffect commonEffect = null;
		foreach (KeyValuePair<CommonEffect, int> item in _dictBuffEffect)
		{
			if (item.Key.Path == effName)
			{
				commonEffect = item.Key;
				break;
			}
		}
		if (commonEffect != null)
		{
			_dictBuffEffect.set_Item(commonEffect, _dictBuffEffect.get_Item(commonEffect) + 1);
			return;
		}
		CommonEffect commonEffect2 = CreateEffect(effName, alias, bindPoint, followPos, followRot, source, lifeTime, buff, buffGroupId);
		if (commonEffect2 != null)
		{
			_dictBuffEffect.Add(commonEffect2, 1);
			if (!param.IsNullOrEmpty())
			{
				_dictBuffEffectParam.Add(commonEffect2, param);
			}
			if (Valid)
			{
				commonEffect2.ShowEffect(value: true);
			}
		}
	}

	public void CreateCameraBuffEffect(string effName, string alias, float lifeTime = -1f, string param = null)
	{
		if (effName.IsNullOrEmpty())
		{
			return;
		}
		effName = ActionEvent_bullet.EFF_SRC_PATH + effName;
		CommonEffect commonEffect = null;
		foreach (KeyValuePair<CommonEffect, int> item in _dictBuffEffect)
		{
			if (item.Key.Path == effName)
			{
				commonEffect = item.Key;
				break;
			}
		}
		if (commonEffect != null)
		{
			_dictBuffEffect.set_Item(commonEffect, _dictBuffEffect.get_Item(commonEffect) + 1);
			return;
		}
		CommonEffect commonEffect2 = MonoSingleton<EffectMgr>.Get().PlayEffect(effName, MonoSingleton<GameMain>.Get().MainCamera.transform, alias);
		if (commonEffect2 != null)
		{
			commonEffect2.CanRecycle = true;
			commonEffect2.SetTimeLeft(lifeTime);
			_dictBuffEffect.Add(commonEffect2, 1);
			if (!param.IsNullOrEmpty())
			{
				_dictBuffEffectParam.Add(commonEffect2, param);
			}
		}
	}

	public void RemoveBuffEffect(string effName)
	{
		if (effName.IsNullOrEmpty())
		{
			return;
		}
		effName = ActionEvent_bullet.EFF_SRC_PATH + effName;
		CommonEffect commonEffect = null;
		foreach (KeyValuePair<CommonEffect, int> item in _dictBuffEffect)
		{
			if (item.Key.Path == effName)
			{
				commonEffect = item.Key;
				break;
			}
		}
		if (commonEffect != null)
		{
			_dictBuffEffect.set_Item(commonEffect, _dictBuffEffect.get_Item(commonEffect) - 1);
			if (_dictBuffEffect.get_Item(commonEffect) <= 0)
			{
				_dictBuffEffect.Remove(commonEffect);
				_dictBuffEffectParam.Remove(commonEffect);
				commonEffect.Term();
			}
		}
	}

	public void SetBuffEffectShow(string effName, bool show)
	{
		if (effName.IsNullOrEmpty())
		{
			return;
		}
		CommonEffect commonEffect = null;
		foreach (KeyValuePair<CommonEffect, int> item in _dictBuffEffect)
		{
			if (item.Key.Path == effName)
			{
				commonEffect = item.Key;
				break;
			}
		}
		if (commonEffect != null)
		{
			commonEffect.ShowEffect(show);
		}
	}

	public void CreateBuffMatModifier(string mmPath, float life = -1f)
	{
		if (mmPath.IsNullOrEmpty())
		{
			return;
		}
		ModelMatModifier modelMatModifier = null;
		foreach (KeyValuePair<ModelMatModifier, int> item in _dictBuffMatModify)
		{
			if (item.Key.AssetName == mmPath)
			{
				modelMatModifier = item.Key;
				break;
			}
		}
		if (modelMatModifier != null)
		{
			_dictBuffMatModify.set_Item(modelMatModifier, _dictBuffMatModify.get_Item(modelMatModifier) + 1);
		}
		else if (BindChar != null && BindChar.ActiveModel != null)
		{
			ModelMatModifier modelMatModifier2 = ModelMatModifier.Get(mmPath);
			if (modelMatModifier2 != null)
			{
				BindChar.ActiveModel.AddMatModifier(modelMatModifier2, life);
				_dictBuffMatModify.Add(modelMatModifier2, 1);
			}
		}
	}

	public void RemoveBuffMatModifier(string mmPath)
	{
		if (mmPath.IsNullOrEmpty())
		{
			return;
		}
		ModelMatModifier modelMatModifier = null;
		foreach (KeyValuePair<ModelMatModifier, int> item in _dictBuffMatModify)
		{
			if (item.Key.AssetName == mmPath)
			{
				modelMatModifier = item.Key;
				break;
			}
		}
		if (!(modelMatModifier != null))
		{
			return;
		}
		_dictBuffMatModify.set_Item(modelMatModifier, _dictBuffMatModify.get_Item(modelMatModifier) - 1);
		if (_dictBuffMatModify.get_Item(modelMatModifier) <= 0)
		{
			_dictBuffMatModify.Remove(modelMatModifier);
			if (BindChar != null && BindChar.ActiveModel != null)
			{
				BindChar.ActiveModel.RemoveMatModifier(modelMatModifier);
			}
		}
	}

	public void SetAvatar(int avatarId)
	{
		BindChar?.SetAvatar(avatarId);
	}

	public void AddMatModifierByStr(string str)
	{
		if (str.IsNullOrEmpty())
		{
			return;
		}
		string[] array = str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			float result = -1f;
			if (array2.Length > 1)
			{
				float.TryParse(array2[1], out result);
			}
			if (array2.Length != 0)
			{
				ModelMatModifier modelMatModifier = ModelMatModifier.Get(ActionEvent_matModifier.MM_SRC_PATH + array2[0]);
				if (modelMatModifier != null)
				{
					BindChar?.ActiveModel?.AddMatModifier(modelMatModifier, result);
				}
			}
		}
	}

	public CommonEffect CreateEffect(string effName, string alias, Transform bindPoint, bool followPos, bool followRot, DCombatDefine.EffectSource source, float lifeTime = -1f, DCombatBuff buff = null, int buffGroupId = 0)
	{
		if (alias.LineSpliteContain_and("CutinCamera") && !MonoSingleton<VGMain>.Get().InDevPlay && Singleton<DCombatManager>.Get().CombatOver)
		{
			return null;
		}
		CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(effName, bindPoint, alias, (CommonEffect effect) =>
		{
			if (effect != null && Camp == Camp.Red && BindChar != null && BindChar.Data != null && BindChar.Data.type != 0 && effect.GetComponent<CUWwiseEvent>() != null)
			{
				AkSoundEngine.SetRTPCValue("Sound_DiffP", 1f, effect.gameObject);
			}
			if (effect.Alias.LineSpliteContain_and("Character_Ghost"))
			{
				CharacterModelEffect component = effect.gameObject.GetComponent<CharacterModelEffect>();
				if (component != null && BindChar != null)
				{
					component.Init(BindChar.RemoteSerial);
				}
			}
		}, reply: false, IsSupporter);
		if (commonEffect != null)
		{
			commonEffect.CanRecycle = true;
			commonEffect.SetTimeLeft(lifeTime);
			EffectInit(commonEffect, bindPoint, followPos, followRot, source);
		}
		else
		{
			GameData_BuffGroup data = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(buffGroupId);
			if (alias.LineSpliteContain_and("Slp_Launch") && data != null)
			{
				for (int num = 0; num < data.buffID.Length; num++)
				{
					if (data.buffID[num] > 0)
					{
						GameData_Buff data2 = Singleton<DataHub>.Get().GetData<GameData_Buff>(data.buffID[num]);
						if (data2 != null && data2.buffAlias.LineSpliteContain_and("Slp_Launch") && _core != null)
						{
							Singleton<SignalManager>.Get().Find<Signal_Combat__LaunchSlp>()?.Invoke(_core.Self, data2.intParam[0]);
							break;
						}
					}
				}
			}
		}
		return commonEffect;
	}

	public CommonEffect CreateSfxEffect(string effName, string sfxGroup, DCombatDefine.EffectSource source)
	{
		Transform cachedTrans = BindChar.ActiveModel.CachedTrans;
		CommonEffect commonEffect = CreateEffect(effName, null, cachedTrans, followPos: false, followRot: false, source);
		if (commonEffect != null && !string.IsNullOrEmpty(sfxGroup))
		{
			commonEffect.SendMessage("Message_SetSwitch", sfxGroup, SendMessageOptions.DontRequireReceiver);
		}
		return commonEffect;
	}

	public CommonEffect GetEffectOfAliasOnMe(string in_effectAlias)
	{
		if (!string.IsNullOrEmpty(in_effectAlias))
		{
			foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
			{
				if (item.Key.Alias.LineSpliteContain_and(in_effectAlias))
				{
					return item.Key;
				}
			}
		}
		return null;
	}

	public void SetToIdle()
	{
		SetState(DCombatDefine.State.Think);
		if (BindChar != null && BindChar.ActiveModel != null)
		{
			BindChar.ActiveModel.ResetDefaultActionName();
			BindChar.ActiveModel.PlayDefault(queued: false, 0.3f);
		}
	}

	public void SetEffectShow(bool in_show)
	{
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			item.Key.ShowEffect(in_show);
		}
	}

	public void SetFollowEffectShow(bool in_show)
	{
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (item.Value.followPos)
			{
				item.Key.ShowEffect(in_show);
			}
		}
	}

	public void DestroyEffect(CommonEffect effect)
	{
		if (!(effect == null) && _effectPool.Remove(effect))
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CombaterEffectUnregister>()?.Invoke(effect);
			effect.Term();
		}
	}

	public void StopFollowEffect(CommonEffect effect)
	{
		if (!(effect == null) && _effectPool.ContainsKey(effect))
		{
			_effectPool.get_Item(effect).followPos = false;
			_effectPool.get_Item(effect).followRot = false;
		}
	}

	public void DestroyEffectByAlias(string alias)
	{
		if (string.IsNullOrEmpty(alias))
		{
			return;
		}
		List<CommonEffect> list = null;
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (item.Key.Alias.LineSpliteContain_and(alias))
			{
				if (list == null)
				{
					list = new List<CommonEffect>();
				}
				list.Add(item.Key);
			}
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				DestroyEffect(list.get_Item(i));
			}
		}
	}

	public void DestroyAllEffect()
	{
		List<CommonEffect> list = null;
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (list == null)
			{
				list = new List<CommonEffect>();
			}
			list.Add(item.Key);
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				DestroyEffect(list.get_Item(i));
			}
		}
		_effectPool.Clear();
	}

	public void DestroyEffectByName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		List<CommonEffect> list = null;
		string[] array = name.Split('/');
		name = array[array.Length - 1];
		name += "(Clone)";
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (item.Key.name == name)
			{
				if (list == null)
				{
					list = new List<CommonEffect>();
				}
				list.Add(item.Key);
			}
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				DestroyEffect(list.get_Item(i));
			}
		}
	}

	public bool CanMove()
	{
		int num;
		if (Valid && Alive && BindChar.ActiveModel != null && Priority <= 5)
		{
			num = ((_core != null) ? 1 : 0);
			if (num != 0 && CurState is DCombaterStateAttack { AttackType: 1, MoveCanInterrupt: not false, InComboAttack: not false })
			{
				Singleton<DCombatManager>.Get().ClearAttackCmd(this);
				Combat_ComboAttack combat_ComboAttack = Find<Combat_ComboAttack>();
				if (combat_ComboAttack == null)
				{
					return (byte)num != 0;
				}
				combat_ComboAttack(null);
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public bool CanAttack(SkillAction skillAction)
	{
		if (Valid && _core != null && Alive && !_core.InWeaken())
		{
			if (skillAction.Owner.Data.type == 2 && State == DCombatDefine.State.Hit)
			{
				int type = _core.hitParams.hitAction.type;
				if (type == 0 || (uint)(type - 3) <= 3u)
				{
					return true;
				}
			}
			return Priority < 20 + skillAction.Priority;
		}
		return false;
	}

	public void EarnRp(int value, int in_fromSkillActionId, bool isFromRageBall, bool inBattle = true)
	{
		if (value > 0 && in_fromSkillActionId > 0 && _dictRpGainRatioToTeam.ContainsKey(in_fromSkillActionId))
		{
			int num = Mathf.RoundToInt((float)value * _dictRpGainRatioToTeam.get_Item(in_fromSkillActionId));
			if (num > 0 && Team != null)
			{
				List<DCombater> allAliveStandingCombater = Team.GetAllAliveStandingCombater();
				for (int i = 0; i < allAliveStandingCombater.Count; i++)
				{
					if (allAliveStandingCombater.get_Item(i) != null && allAliveStandingCombater.get_Item(i) != this)
					{
						allAliveStandingCombater.get_Item(i).EarnRp(num, -1, isFromRageBall: false, inBattle: false);
					}
				}
			}
		}
		int num2 = value;
		if (num2 > 0)
		{
			num2 = (int)((float)num2 * (1f + GetAttributeValue(CharacterAttribKey.RpBonus).ToFloat10000() + (isFromRageBall ? GetTempAttribute(2).ToFloat10000() : 0f)));
		}
		num2 = ((!inBattle) ? ((int)((float)num2 * GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_RPCHARGE_SWITCHOUT_RATIO).ToFloat10000())) : ((int)((float)num2 * GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_RPCHARGE_SWITCHIN_RATIO).ToFloat10000())));
		if (num2 != 0)
		{
			bool flag = false;
			bool flag2 = num2 > 0;
			for (int j = 0; j < lockRpBuffs.Count; j++)
			{
				if (lockRpBuffs.get_Item(j).lockType == 0)
				{
					flag = true;
				}
				else if (lockRpBuffs.get_Item(j).lockType == 1 && !flag2)
				{
					flag = true;
				}
				else if ((lockRpBuffs.get_Item(j).lockType == 2) & flag2)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				int rp = _rp;
				_rp += num2;
				int maxRp = MaxRp;
				if (_rp > maxRp)
				{
					_rp = maxRp;
				}
				else if (_rp < 0)
				{
					_rp = 0;
				}
				if (rp != _rp)
				{
					Singleton<SignalManager>.Get().Find<Signal_Combat__RpChange>()?.Invoke(this, _rp);
					if (inBattle)
					{
						CheckSkillAux(10, this, null, new long[2] { rp, _rp });
					}
				}
			}
		}
		if (!inBattle || !isFromRageBall || value <= 0)
		{
			return;
		}
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam == null)
		{
			return;
		}
		value = value.Multi(1f + GetTempAttribute(1).ToFloat10000());
		List<DCombater> allAliveStandingCombater2 = manualCombatTeam.GetAllAliveStandingCombater();
		for (int k = 0; k < allAliveStandingCombater2.Count; k++)
		{
			DCombater dCombater = allAliveStandingCombater2.get_Item(k);
			if (dCombater != null && dCombater != this && dCombater.Alive)
			{
				dCombater.EarnRp(value, -1, isFromRageBall: false, inBattle: false);
			}
		}
	}

	public void EarnShieldPoint(int value)
	{
		if (!(_core == null))
		{
			_core.EarnShieldPoint(value);
		}
	}

	public void EarnSlp(int value)
	{
		float num = _slp;
		int num2 = (int)((float)value * ((value > 0) ? (1f + GetAttributeValue(CharacterAttribKey.SlpBonus).ToFloat10000()) : 1f));
		List<DCombatBuffLockSlp> list = new List<DCombatBuffLockSlp>();
		GetBuffOfType2(78, list);
		foreach (DCombatBuffLockSlp item in list)
		{
			if (item.lockType == 0 || (item.lockType == 1 && value > 0) || (item.lockType == 2 && value < 0))
			{
				return;
			}
		}
		_slp += num2;
		if (_slp > MaxSlp)
		{
			_slp = MaxSlp;
		}
		else if (_slp < 0)
		{
			_slp = 0;
		}
		if (num != (float)_slp)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__SlpChange>()?.Invoke(this, _slp);
		}
	}

	public void AddWeight(int value)
	{
		_weight += value;
	}

	public DCombater FindManualSkillTarget(float range, float angle, float priorRange, float priorAngle, out Collider hitBody, bool considerObject = false)
	{
		hitBody = null;
		if (_core != null)
		{
			if (BindChar.ActiveModel == null || BindChar.ActiveModel.CachedTrans == null)
			{
				return null;
			}
			Vector3 forward = BindChar.ActiveModel.CachedTrans.forward;
			List<DCombater> combaters = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetAllCombaters(ref combaters);
			return _core.FindManualSkillTarget(combaters, forward, range, angle, priorRange, priorAngle, considerObject, out hitBody);
		}
		return null;
	}

	public (List<DCombater> targets, List<Collider> hitbodys) FindManualSkillTargets(float range, float angle, float priorRange, float priorAngle)
	{
		if (_core != null && BindChar != null)
		{
			Vector3 dir = BindChar.Rotation * Vector3.forward;
			List<DCombater> combaters = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetAllCombaters(ref combaters);
			return _core.FindManualSkillTargets(combaters, dir, range, angle, priorRange, priorAngle, includeObject: true);
		}
		return (targets: null, hitbodys: null);
	}

	public DCombater FindLongPressSkillTarget(float range, float angle, out Collider hitBody)
	{
		hitBody = null;
		if (_core != null && BindChar != null)
		{
			List<DCombater> combaters = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetAllCombaters(ref combaters);
			Vector3 dir = BindChar.Rotation * Vector3.forward;
			return _core.FindManualSkillTarget(combaters, dir, range, angle, 0f, 0f, includeObject: true, out hitBody);
		}
		return null;
	}

	public int GetNowActiveSkillType()
	{
		if (_core != null && _core.attackParams != null && _core.attackParams.activeSkillAction != null && _core.attackParams.activeSkillAction.Owner != null && _core.attackParams.activeSkillAction.Owner.Data != null)
		{
			return _core.attackParams.activeSkillAction.Owner.Data.type;
		}
		return -1;
	}

	public void TurnToLastHitDir()
	{
		if (BindChar != null && _core != null)
		{
			BindChar.Turn(-_core.hitParams.hitDir, SmoothType.Fast);
		}
	}

	public void CheckRpBall(long lastHp, long nowHp, DCombater owner = null)
	{
		if (BindChar == null || (owner?.BindChar != null && owner.BindChar.Trait.Check(TagEnum.Object)) || HasBuffOfAlias("Suicide"))
		{
			return;
		}
		string supplyBallTrigger = BindChar.Data.supplyBallTrigger;
		if (supplyBallTrigger.IsNullOrEmpty())
		{
			return;
		}
		string[] array = supplyBallTrigger.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2.Length != 2)
			{
				continue;
			}
			float num = array2[0].ToFloat();
			int num2 = array2[1].ToInt();
			if (num2 == 0)
			{
				continue;
			}
			long num3 = (long)(num * (float)MaxHp);
			if (nowHp > num3 || lastHp <= num3)
			{
				continue;
			}
			GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>(num2);
			if (data == null)
			{
				continue;
			}
			string alias;
			if (DCombatBulletSkill.InTrait(data.result, DCombatDefine.BulletResult.Rage))
			{
				alias = "RageBullet";
			}
			else if (DCombatBulletSkill.InTrait(data.result, DCombatDefine.BulletResult.Heal))
			{
				alias = "HealBullet";
			}
			else
			{
				if (!DCombatBulletSkill.InTrait(data.result, DCombatDefine.BulletResult.Slp))
				{
					continue;
				}
				alias = "SlpBullet";
			}
			Transform bindPoint = BindChar.ActiveModel["v_body"];
			CreateRageBullet(data, alias, bindPoint, followPos: false, followRot: false, DCombatDefine.EffectSource.None, null, 8.5f, owner);
		}
	}

	public void AddReactionDamageBonus(int type, int value)
	{
		if (_reactionDamageBonus.ContainsKey(type))
		{
			_reactionDamageBonus.get_Item(type) += value;
		}
	}

	public int GetReactionDamageBonus(int type)
	{
		if (!_reactionDamageBonus.ContainsKey(type))
		{
			return 0;
		}
		return _reactionDamageBonus.get_Item(type).Between(-10000, int.MaxValue);
	}

	public void AddTempAttribute(int key, int value)
	{
		if (!_tempAttributes.ContainsKey(key))
		{
			_tempAttributes.Add(key, 0);
		}
		_tempAttributes.get_Item(key) += value;
	}

	public int GetTempAttribute(int key)
	{
		if (!_tempAttributes.ContainsKey(key))
		{
			return 0;
		}
		return _tempAttributes.get_Item(key).Between(-10000, int.MaxValue);
	}

	public void AddWeakElementBonus(int type, int value)
	{
		if (!_weakElementBonus.ContainsKey(type))
		{
			_weakElementBonus.Add(type, 0);
		}
		_weakElementBonus.set_Item(type, value);
	}

	public int GetWeakElementBonus(int type)
	{
		if (!_weakElementBonus.ContainsKey(type))
		{
			return 0;
		}
		return _weakElementBonus.get_Item(type);
	}

	private void addSkillAuxBehaviac(string in_btName)
	{
		if (MonoSingleton<VGMain>.Valid() && !string.IsNullOrEmpty(in_btName) && !_dictSkillAuxAgent.ContainsKey(in_btName) && !(BindChar == null) && !(BindChar.transform.parent == null))
		{
			GameObject gameObject = new GameObject(BindChar.transform.name + "__" + in_btName);
			gameObject.transform.parent = BindChar.transform.parent;
			SkillAuxController skillAuxController = gameObject.AddComponent<SkillAuxController>();
			if (skillAuxController != null)
			{
				skillAuxController.Init(this);
				skillAuxController.btsetcurrent(in_btName);
				_dictSkillAuxAgent.Add(in_btName, skillAuxController);
			}
		}
	}

	private void ChangeState(DCombatDefine.State state)
	{
		_curState?.Dispose();
		_curState = null;
		if (state != DCombatDefine.State.Null && _core != null)
		{
			_curState = ObjectCache<DCombaterState>.Get(state.ToString());
			_curState.Bind(_core);
			_stateNum++;
		}
	}

	private void LockRp(DCombatSkill state)
	{
	}

	private void UnlockRp(DCombatSkill state)
	{
	}

	private void ConsumeRp(DCombatSkill state)
	{
		int launchRP = state.LaunchRP;
		if (launchRP != 0)
		{
			int rp = _rp;
			_rp -= launchRP;
			Singleton<SignalManager>.Get().Find<Signal_Combat__RpChange>()?.Invoke(this, _rp);
			CheckSkillAux(10, this, null, new long[2] { rp, _rp });
		}
	}

	private bool CheckRp(DCombatSkill state)
	{
		return state.UseRP <= _rp;
	}

	public void ConsumeSlp(DCombatSkill state)
	{
		if (state.UseSLP != 0 && Team != null && Team.LastSwitchOutCombater != null)
		{
			Team.LastSwitchOutCombater.EarnSlp(-1 * Team.LastSwitchOutCombater._slp);
		}
	}

	public bool CheckSlp(DCombatSkill state)
	{
		if (Team != null && Team.LastSwitchOutCombater != null)
		{
			return CheckSlp(state, Team.LastSwitchOutCombater);
		}
		return false;
	}

	public bool CheckSlp(DCombatSkill state, DCombater combater)
	{
		if (state == null || combater == null)
		{
			return false;
		}
		return combater._slp >= combater.MaxSlp;
	}

	public void SetSkillUsageCountBonus(string in_alias, int bonus)
	{
		if (in_alias.IsNullOrEmpty())
		{
			return;
		}
		if (_dictSkillUsageCountBonus.ContainsKey(in_alias))
		{
			_dictSkillUsageCountBonus.set_Item(in_alias, Mathf.Max(0, _dictSkillUsageCountBonus.get_Item(in_alias) + bonus));
		}
		else
		{
			_dictSkillUsageCountBonus.Add(in_alias, Mathf.Max(0, bonus));
		}
		List<DCombatSkill> skillStateByAlias = GetSkillStateByAlias(in_alias);
		if (skillStateByAlias.Count > 0)
		{
			if (bonus > 0)
			{
				skillStateByAlias.get_Item(0).ChangeCurUsageCount(bonus);
			}
			else
			{
				skillStateByAlias.get_Item(0).ChangeCurUsageCount(0);
			}
		}
	}

	public int GetSkillUsageCountBonus(string in_skillAlias)
	{
		foreach (string key in _dictSkillUsageCountBonus.Keys)
		{
			if (in_skillAlias.LineSpliteContain_and(key))
			{
				return _dictSkillUsageCountBonus.get_Item(key);
			}
		}
		return 0;
	}

	public void ResetSpeedRatio()
	{
		if (BindChar?.ActiveModel == null)
		{
			return;
		}
		_tempResetSpeedRatio.Clear();
		GetBuffOfType2(41, _tempResetSpeedRatio);
		float num = 1f;
		if (_tempResetSpeedRatio.Count > 0)
		{
			foreach (DCombatBuffSpeedRatio item in _tempResetSpeedRatio)
			{
				num *= item.ratio;
			}
		}
		_tempResetSpeedRatio.Clear();
		BindChar.ActiveModel.SetSpeedRatio(num);
		BindChar.ActiveModel.ChangeActionMotionRatio(Vector3.one * num, -1f);
	}

	public void PushOut(float pushTime = -1f)
	{
		if (!Valid)
		{
			return;
		}
		Character bindChar = BindChar;
		if ((object)bindChar == null || !(bindChar.ActiveModel?.Bounds).HasValue)
		{
			return;
		}
		Singleton<DCombatManager>.Get().GetCombatersInConditions(ref _pushOthers, null, null, null, 0, this);
		if (_pushOthers.Count <= 0)
		{
			return;
		}
		BindChar.ActiveModel.BodyCollider.isTrigger = false;
		foreach (DCombater pushOther in _pushOthers)
		{
			if (pushOther != null && pushOther.BindChar != null && pushOther.BindChar.ActiveModel != null && pushOther.BindChar.ActiveModel.BodyCollider != null)
			{
				pushOther.BindChar.ActiveModel.BodyCollider.isTrigger = false;
			}
		}
		_pushTime = pushTime;
	}

	private bool IsSkillAliasHave(List<Skill> in_listSKill, string in_alias)
	{
		if (in_listSKill != null && !in_alias.IsNullOrEmpty())
		{
			for (int i = 0; i < in_listSKill.Count; i++)
			{
				Skill skill = in_listSKill.get_Item(i);
				if (skill != null && skill.Data != null && !skill.Data.alias.IsNullOrEmpty() && skill.Data.alias.LineSpliteContain_and(in_alias))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void UpdateSkillStates(float deltaTime)
	{
		foreach (KeyValuePair<int, DCombatSkill> item in _skillState)
		{
			item.Value.Update(deltaTime);
		}
	}

	private void UpdateBuff(float deltaTime, float deltaTime_ori)
	{
		_tempUpdateBuff.Clear();
		GetAllBuffs(_tempUpdateBuff);
		for (int i = 0; i < _tempUpdateBuff.Count; i++)
		{
			DCombatBuff dCombatBuff = _tempUpdateBuff.get_Item(i);
			float deltaTime2 = deltaTime;
			if (dCombatBuff.Data.type == 26 || dCombatBuff.Data.type == 29 || dCombatBuff.Data.type == 25 || dCombatBuff.Data.type == 22)
			{
				deltaTime2 = deltaTime_ori;
			}
			if (!dCombatBuff.Tick(deltaTime2))
			{
				destroyBuff(dCombatBuff, removeAllSameIdBuff: false);
			}
		}
		_tempUpdateBuff.Clear();
	}

	private void UpdateAction(float deltaTime, float deltaTime_ori, float deltaTime_unity)
	{
		float num = deltaTime;
		if (_actionTimeScaleTimeLeft > 0f)
		{
			num *= _actionTimeScale;
			_actionTimeScaleTimeLeft -= deltaTime;
		}
		UpdateState(deltaTime_ori, deltaTime);
		UpdateEffect(num, deltaTime_ori, deltaTime_unity);
		UpdateModel(num, deltaTime_ori);
		LateUpdateEffect();
		LateUpdateModel();
	}

	private void UpdateState(float deltaTime_ori, float deltaTime_scaled)
	{
		if (_curState != null && BindChar != null && BindChar.Active)
		{
			DCombatDefine.State state = _curState.Update(deltaTime_ori, deltaTime_scaled);
			if (state != _curState.Type)
			{
				ChangeState(state);
			}
			else if (_curState.Type != DCombatDefine.State.Move)
			{
				_ = _curState.Type;
				_ = 1;
			}
		}
	}

	private void UpdateTough(float deltaTime)
	{
		if (_outToughTimeLeft > 0f)
		{
			_outToughTimeLeft -= deltaTime;
			return;
		}
		if (_tough <= 0)
		{
			InTough();
			return;
		}
		_tough += Mathf.RoundToInt((float)ToughRecover * deltaTime);
		_tough = Mathf.Min(_tough, MaxTough);
	}

	private void InTough()
	{
		_tough = MaxTough;
		CreateBuff(ToughBuffId, -1f, SnapshotCombatContext());
		DestroyBuffsByBuffGroupId(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_TOUGHNESS_WEAK_BUFFGROUP));
	}

	private void OutTough()
	{
		_outToughTimeLeft = ToughWeakTime;
		DestroyBuffByDataId(ToughBuffId);
		CreateBuffGroup(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_TOUGHNESS_WEAK_BUFFGROUP), -1f);
	}

	private void UpdateModel(float deltaTime, float deltaTime_ori)
	{
		if (BindChar != null && BindChar.Active && BindChar.ActiveModel != null)
		{
			BindChar.ActiveModel.ModelUpdate(deltaTime, deltaTime_ori);
		}
	}

	private void LateUpdateModel()
	{
		if (BindChar.Active && BindChar.ActiveModel != null && BindChar.ActiveModel.NeedRectifyHeight)
		{
			BindChar.ActiveModel.RectifyHeight();
		}
	}

	private void UpdateEffect(float deltaTime, float deltaTime_ori, float deltaTime_unity)
	{
		_tempEffectList.Clear();
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (item.Key != null && item.Value != null)
			{
				_tempEffectList.Add(item.Key);
			}
		}
		for (int i = 0; i < _tempEffectList.Count; i++)
		{
			CommonEffect commonEffect = _tempEffectList.get_Item(i);
			if ((bool)commonEffect && !commonEffect.Recycled)
			{
				if (commonEffect.Initialized && commonEffect.ManualUpdate)
				{
					EffectState effectState = _effectPool.get_Item(commonEffect);
					float deltaTime2 = deltaTime_unity;
					if (!commonEffect.fixTimeScale)
					{
						deltaTime2 = ((!commonEffect.ignorCombatTimeScale) ? deltaTime : deltaTime_ori);
					}
					if (commonEffect.TimeLeft > 0f && effectState.bindPoint != null)
					{
						commonEffect.Tick(deltaTime2);
					}
					else if (commonEffect.DelayFadeTimeNotOver)
					{
						commonEffect.SetFadeNode(in_showAll: false);
						commonEffect.Tick(deltaTime2);
					}
					else
					{
						DestroyEffect(commonEffect);
					}
				}
			}
			else
			{
				_effectPool.Remove(commonEffect);
				Singleton<SignalManager>.Get().Find<Signal_Combat__CombaterEffectUnregister>()?.Invoke(commonEffect);
			}
		}
		_tempEffectList.Clear();
	}

	private void LateUpdateEffect()
	{
		foreach (KeyValuePair<CommonEffect, EffectState> item in _effectPool)
		{
			if (item.Key.Initialized && item.Key.ManualUpdate && item.Value.followPos)
			{
				EffectFollow(item.Key, item.Value);
			}
		}
	}

	private void EffectInit(CommonEffect effect, Transform bindPoint, bool followPos, bool followRot, DCombatDefine.EffectSource source)
	{
		if (effect == null)
		{
			return;
		}
		MonoSingleton<EffectMgr>.Get().MakeInScene(effect);
		if (followPos || effect.tickByCombater)
		{
			string bindPointName = null;
			if (bindPoint != null && BindChar?.ActiveModel?.CachedTrans?.root != null && bindPoint.root == BindChar.ActiveModel.CachedTrans.root)
			{
				bindPointName = bindPoint?.name;
			}
			EffectState effectState = new EffectState
			{
				bindPoint = bindPoint,
				bindPointName = bindPointName,
				followPos = followPos,
				followRot = followRot,
				source = source
			};
			_effectPool.set_Item(effect, effectState);
			effect.ManualUpdate = true;
			EffectFollow(effect, effectState);
		}
		else
		{
			effect.ManualUpdate = false;
		}
		DCombaterEffectModifier component = effect.GetComponent<DCombaterEffectModifier>();
		if (component != null)
		{
			component.SetCombater(this);
		}
		Singleton<SignalManager>.Get().Find<Signal_Combat__CombaterEffectRegister>()?.Invoke(effect, this);
	}

	private void EffectFollow(CommonEffect effect, EffectState effectState)
	{
		if (effectState == null || effectState.bindPoint == null || effect.tickByCombater)
		{
			return;
		}
		if (!effectState.bindPoint.gameObject.activeInHierarchy && !effectState.bindPointName.IsNullOrEmpty())
		{
			effectState.bindPoint = BindChar.ActiveModel[effectState.bindPointName];
		}
		if (!(effectState.bindPoint == null))
		{
			effect.Body.position = effectState.bindPoint.position;
			effect.Body.localPosition += effect.FollowPosOffset;
			if (effectState.followRot)
			{
				effect.Body.rotation = effectState.bindPoint.rotation;
			}
		}
	}

	private DCombatDefine.EffectSource GetEffectSource(CommonEffect effect)
	{
		DCombatDefine.EffectSource result = DCombatDefine.EffectSource.None;
		if (_effectPool.TryGetValue(effect, out var value))
		{
			result = value.source;
		}
		return result;
	}

	private void Callback_ShowStep(string param)
	{
		BindChar?.PlaySfxVoice("Prefab/SkillSound/footsteps_switch");
	}

	private void Callback_EffectInitByParent(CommonEffect eff, CommonEffect parent)
	{
		if (_effectPool.TryGetValue(parent, out var value))
		{
			EffectInit(eff, value.bindPoint, value.followPos, value.followRot, value.source);
		}
	}

	private void Callback_EffectDisableMainCameraOver()
	{
		if (BindChar != null && BindChar.ActiveModel != null)
		{
			BindChar.ActiveModel.ResetEmotionBlendShapeToZero();
		}
	}

	private void Callback_EffectInScene(CommonEffect effect)
	{
		if (_effectPool.ContainsKey(effect))
		{
			_effectPool.Remove(effect);
		}
	}

	private void clearModelMatModifyer()
	{
		if (_armorMM != null)
		{
			if (BindChar != null && BindChar.ActiveModel != null)
			{
				BindChar.ActiveModel.RemoveMatModifier(_armorMM);
			}
			_armorMM = null;
		}
	}

	private List<DCombater> getBuffEffectOtherTarget(int buffEffectTarget)
	{
		List<DCombater> list = new List<DCombater>();
		if (buffEffectTarget != 0)
		{
			if (buffEffectTarget == 1 || buffEffectTarget == 3)
			{
				_listPlayerTeam.Clear();
				Singleton<DCombatManager>.Get().GetCampTeams(ref _listPlayerTeam, Camp);
				for (int i = 0; i < _listPlayerTeam.Count; i++)
				{
					DCombatTeam dCombatTeam = _listPlayerTeam.get_Item(i);
					if (dCombatTeam == null)
					{
						continue;
					}
					List<Member> members = null;
					dCombatTeam.GetAllStandings(ref members);
					if (members == null)
					{
						continue;
					}
					for (int j = 0; j < members.Count; j++)
					{
						Member member = members.get_Item(j);
						if (member != null && member.combater != null && member.combater.Valid && member.combater.Alive && member.combater != this)
						{
							list.Add(member.combater);
						}
					}
				}
				_listPlayerTeam.Clear();
			}
			if ((buffEffectTarget == 2 || buffEffectTarget == 3) && Team != null)
			{
				List<DCombater> allAliveStandingCombater = Team.GetAllAliveStandingCombater();
				for (int k = 0; k < allAliveStandingCombater.Count; k++)
				{
					if (allAliveStandingCombater.get_Item(k) != null && !allAliveStandingCombater.get_Item(k).Valid && allAliveStandingCombater.get_Item(k).Alive && allAliveStandingCombater.get_Item(k) != this && !list.Contains(allAliveStandingCombater.get_Item(k)))
					{
						list.Add(allAliveStandingCombater.get_Item(k));
					}
				}
			}
		}
		return list;
	}

	public bool SkillAuxAttackInvincibleCheck(DCombater in_combater, long in_invincible, Vector3? in_extraParam2)
	{
		if (in_extraParam2.HasValue && in_combater != null && in_combater.BindChar != null && in_combater._core != null)
		{
			if (in_combater.BindChar.Trait.Check(TagEnum.Player))
			{
				return true;
			}
			if (in_combater.GhostInvincible <= in_invincible && in_combater._core.GetInvincibleLevel(in_extraParam2.Value) <= in_invincible)
			{
				return true;
			}
		}
		return false;
	}

	private List<DCombater> getSkillAuxEffectTarget(string effectTarget, DCombater suffer, DCombater attacker)
	{
		List<DCombater> list = new List<DCombater>();
		if (string.IsNullOrEmpty(effectTarget))
		{
			return list;
		}
		List<string> list2 = effectTarget.ParseCommonStrFromStr_cache();
		if (list2.Count == 0)
		{
			return list;
		}
		int.TryParse(list2.get_Item(0), out var result);
		switch (result)
		{
		case 0:
			list.Add(this);
			break;
		case 1:
			if (suffer != null)
			{
				list.Add(suffer);
			}
			break;
		case 2:
			if (list2.Count == 2 && suffer != null && suffer.BindChar != null && suffer.BindChar.Data != null && suffer.BindChar.Data.attackType == list2.get_Item(1).ToInt())
			{
				list.Add(suffer);
			}
			break;
		case 3:
			if (list2.Count == 2 && suffer != null && suffer.BindChar != null && suffer.BindChar.Data != null && suffer.BindChar.Data.element_type.Contains(list2.get_Item(1)))
			{
				list.Add(suffer);
			}
			break;
		case 4:
		{
			DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam != null)
			{
				list = manualCombatTeam.GetAllAliveStandingCombater();
			}
			break;
		}
		case 11:
		{
			DCombatTeam manualCombatTeam4 = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam4 == null)
			{
				break;
			}
			List<DCombater> allAliveStandingCombater3 = manualCombatTeam4.GetAllAliveStandingCombater();
			for (int k = 0; k < allAliveStandingCombater3.Count; k++)
			{
				if (allAliveStandingCombater3.get_Item(k) != null && allAliveStandingCombater3.get_Item(k).BindChar != null && allAliveStandingCombater3.get_Item(k) != this)
				{
					list.Add(allAliveStandingCombater3.get_Item(k));
				}
			}
			break;
		}
		case 5:
		{
			DCombatTeam manualCombatTeam2 = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam2 == null)
			{
				break;
			}
			List<DCombater> allAliveStandingCombater = manualCombatTeam2.GetAllAliveStandingCombater();
			for (int i = 0; i < allAliveStandingCombater.Count; i++)
			{
				if (list2.Count == 2 && allAliveStandingCombater.get_Item(i) != null && allAliveStandingCombater.get_Item(i).BindChar != null && allAliveStandingCombater.get_Item(i).BindChar.Data != null && allAliveStandingCombater.get_Item(i).BindChar.Data.attackType == list2.get_Item(1).ToInt())
				{
					list.Add(allAliveStandingCombater.get_Item(i));
				}
			}
			break;
		}
		case 6:
		{
			DCombatTeam manualCombatTeam5 = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam5 == null)
			{
				break;
			}
			List<DCombater> allAliveStandingCombater4 = manualCombatTeam5.GetAllAliveStandingCombater();
			for (int l = 0; l < allAliveStandingCombater4.Count; l++)
			{
				if (list2.Count == 2 && allAliveStandingCombater4.get_Item(l) != null && allAliveStandingCombater4.get_Item(l).BindChar != null && allAliveStandingCombater4.get_Item(l).BindChar.Data != null && allAliveStandingCombater4.get_Item(l).BindChar.Data.element_type.Contains(list2.get_Item(1)))
				{
					list.Add(allAliveStandingCombater4.get_Item(l));
				}
			}
			break;
		}
		case 7:
		{
			DCombatTeam manualCombatTeam3 = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam3 == null)
			{
				break;
			}
			List<DCombater> allAliveStandingCombater2 = manualCombatTeam3.GetAllAliveStandingCombater();
			for (int j = 0; j < allAliveStandingCombater2.Count; j++)
			{
				if (list2.Count == 2 && allAliveStandingCombater2.get_Item(j) != null && allAliveStandingCombater2.get_Item(j).BindChar != null && allAliveStandingCombater2.get_Item(j).BindChar.OwnerBuddy != null && allAliveStandingCombater2.get_Item(j).BindChar.OwnerBuddy.ID == list2.get_Item(1).ToInt())
				{
					list.Add(allAliveStandingCombater2.get_Item(j));
				}
			}
			break;
		}
		case 8:
			if (_core != null && _core.Attacker != null)
			{
				list.Add(_core.Attacker);
			}
			break;
		case 9:
		{
			Character target = Singleton<CharacterManager>.Get().Target;
			if (target != null)
			{
				DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
				if (combater != null && combater.Team != null)
				{
					list.Add(combater.Team.GetCurCombater());
				}
			}
			break;
		}
		case 10:
		{
			List<DCombater> combaters2 = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetAllCombaters(ref combaters2);
			foreach (DCombater item in combaters2)
			{
				if (item.Alive && item.BindChar != null && item.BindChar.Data != null && item.BindChar.Data.alias.LineSpliteContain_and(list2.get_Item(1)))
				{
					list.Add(item);
				}
			}
			break;
		}
		case 12:
		{
			List<DCombater> combaters = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetAllCombaters(ref combaters);
			foreach (DCombater item2 in combaters)
			{
				if (item2.Alive && item2.HasBuffOfAlias(list2.get_Item(1)))
				{
					list.Add(item2);
				}
			}
			break;
		}
		}
		return list;
	}

	private float GetAttackFactor(DCombatBulletSkill bullet)
	{
		if (bullet?.BulletData == null)
		{
			return 0f;
		}
		GameData_Bullet bulletData = bullet.BulletData;
		float num = 0f;
		for (int i = 0; i < bulletData.atkFactor.Length; i++)
		{
			if (bulletData.atkFactor[i] > 0)
			{
				if (bulletData.atkType[i] == -1)
				{
					num += (float)bulletData.atkFactor[i];
					continue;
				}
				float num2 = GLMisc.GetBulletParamAfterCombaterBuffEffect(this, BulletParam.factor, bulletData.atkFactor[i], bullet.Alias).ToFloat10000();
				num += (float)GetAttributeValue((CharacterAttribKey)bulletData.atkType[i]) * num2;
			}
		}
		return num;
	}

	public void CreateRageBullet(GameData_Bullet bulletData, string alias, Transform bindPoint, bool followPos, bool followRot, DCombatDefine.EffectSource source, Skill skill, float speed, DCombater owner = null)
	{
		int num = 0;
		if (bulletData.hitRpInc > 0)
		{
			num = GLMisc.GetBulletParamAfterCombaterBuffEffect(this, BulletParam.hitRpInc, bulletData.hitRpInc, alias);
		}
		else if (bulletData.hitHpInc > 0)
		{
			num = bulletData.hitHpInc;
		}
		else if (bulletData.hitSlpInc > 0)
		{
			num = bulletData.hitSlpInc;
		}
		if (num <= 0 || !_bullet2Ball.ContainsKey(alias))
		{
			return;
		}
		int bulletParamAfterCombaterBuffEffect = GLMisc.GetBulletParamAfterCombaterBuffEffect(this, BulletParam.rageBallCount, 1, alias);
		if (bulletParamAfterCombaterBuffEffect == 0)
		{
			return;
		}
		(string, List<int>, List<int>, List<string>) tuple = _bullet2Ball.get_Item(alias);
		string item = tuple.Item1;
		List<int> item2 = tuple.Item2;
		List<int> item3 = tuple.Item3;
		List<string> item4 = tuple.Item4;
		for (int i = 0; i < item3.Count; i++)
		{
			int num2 = item3.get_Item(i);
			if (i >= item2.Count || i >= item4.Count)
			{
				continue;
			}
			int num3 = item2.get_Item(i);
			string text = item4.get_Item(i);
			int a = 9;
			switch (i)
			{
			case 1:
				a = 3;
				break;
			case 2:
				a = 4;
				break;
			}
			int b = num / num2;
			b = Mathf.Min(a, b);
			num -= b * num2;
			for (int j = 1; j <= bulletParamAfterCombaterBuffEffect; j++)
			{
				for (int k = 0; k < b; k++)
				{
					int bulletID = num3;
					string text2 = text;
					if (!(Core != null))
					{
						continue;
					}
					DCombatBulletSkill dCombatBulletSkill = CreateBullet(ActionEvent_bullet.BUL_SRC_PATH + text2, item, bindPoint, followPos, followRot, source, bulletID, skill, speed, -1);
					if (!(dCombatBulletSkill != null))
					{
						continue;
					}
					k++;
					switch (i)
					{
					case 0:
						dCombatBulletSkill.delayForArt = 0.5f * (float)k;
						break;
					case 1:
						dCombatBulletSkill.Body.localEulerAngles += new Vector3(-10f * (float)j, 360f / (float)b * (float)k, 0f);
						break;
					default:
						dCombatBulletSkill.Body.localEulerAngles += new Vector3(-30f * (float)j, 360f / (float)b * (float)k, 0f);
						break;
					}
					if (owner == null)
					{
						DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
						if (validCombater != null)
						{
							dCombatBulletSkill.SetTarget(validCombater);
						}
					}
					else
					{
						dCombatBulletSkill.SetTarget(owner);
					}
				}
			}
			if (num <= 0)
			{
				break;
			}
		}
	}
}
