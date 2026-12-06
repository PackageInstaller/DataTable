using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;
using behaviac;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCore : Agent
{
	private class shellStatus
	{
		public DCombatBuff Buff;

		public long Value;

		public long MaxValue;
	}

	public class ElementEndureClass
	{
		public int LastType = -1;

		public int Value_fire;

		public int TriggerCounter_fire;

		public int MaxEndure_fire;

		public int Value_thunder;

		public int TriggerCounter_thunder;

		public int MaxEndure_thunder;

		public int Value_ice;

		public int TriggerCounter_ice;

		public int MaxEndure_ice;

		public int Value_wind;

		public int TriggerCounter_wind;

		public int MaxEndure_wind;

		private List<float> _listTriggerCounterEfficiency = new List<float>();

		public void Init(Character in_bindChar)
		{
			LastType = -1;
			Value_fire = 0;
			TriggerCounter_fire = 0;
			MaxEndure_fire = 1;
			Value_thunder = 0;
			TriggerCounter_thunder = 0;
			MaxEndure_thunder = 1;
			Value_ice = 0;
			TriggerCounter_ice = 0;
			MaxEndure_ice = 1;
			Value_wind = 0;
			TriggerCounter_wind = 0;
			MaxEndure_wind = 1;
			if (in_bindChar != null && in_bindChar.Data != null && !in_bindChar.Data.elementEndure.IsNullOrEmpty())
			{
				string[] array = in_bindChar.Data.elementEndure.Split('|');
				if (array.Length != 0)
				{
					MaxEndure_fire = array[0].ToInt();
				}
				if (array.Length > 1)
				{
					MaxEndure_thunder = array[1].ToInt();
				}
				if (array.Length > 2)
				{
					MaxEndure_ice = array[2].ToInt();
				}
				if (array.Length > 3)
				{
					MaxEndure_wind = array[3].ToInt();
				}
			}
			string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_ELEMENT_ENDURE_EFFICIENCY);
			if (str.IsNullOrEmpty())
			{
				return;
			}
			string[] array2 = str.Split('|');
			for (int i = 0; i < array2.Length; i++)
			{
				float num = array2[i].ToInt().ToFloat10000();
				if (num > 0f)
				{
					_listTriggerCounterEfficiency.Add(num);
				}
			}
		}

		public int GetValueAdd(int in_type, int in_value)
		{
			int num = in_value;
			if (_listTriggerCounterEfficiency.Count > 0)
			{
				int index = Mathf.Min(GetTriggerCounter(in_type), _listTriggerCounterEfficiency.Count - 1);
				num = Mathf.FloorToInt((float)num * _listTriggerCounterEfficiency.get_Item(index));
			}
			return num;
		}

		public int GetValue(int in_type)
		{
			return in_type switch
			{
				1 => Value_fire, 
				2 => Value_thunder, 
				3 => Value_ice, 
				4 => Value_wind, 
				_ => 0, 
			};
		}

		public void SetValue(int in_type, int in_value)
		{
			switch (in_type)
			{
			case 1:
				Value_fire = in_value;
				break;
			case 2:
				Value_thunder = in_value;
				break;
			case 3:
				Value_ice = in_value;
				break;
			case 4:
				Value_wind = in_value;
				break;
			}
		}

		public int GetMaxEndure(int in_type)
		{
			return in_type switch
			{
				1 => MaxEndure_fire, 
				2 => MaxEndure_thunder, 
				3 => MaxEndure_ice, 
				4 => MaxEndure_wind, 
				_ => 0, 
			};
		}

		public int GetTriggerCounter(int in_type)
		{
			return in_type switch
			{
				1 => TriggerCounter_fire, 
				2 => TriggerCounter_thunder, 
				3 => TriggerCounter_ice, 
				4 => TriggerCounter_wind, 
				_ => 0, 
			};
		}

		public void AddTriggerCounter(int in_type)
		{
			switch (in_type)
			{
			case 1:
				TriggerCounter_fire++;
				TriggerCounter_thunder = Mathf.Max(0, --TriggerCounter_thunder);
				TriggerCounter_ice = Mathf.Max(0, --TriggerCounter_ice);
				TriggerCounter_wind = Mathf.Max(0, --TriggerCounter_wind);
				break;
			case 2:
				TriggerCounter_thunder++;
				TriggerCounter_fire = Mathf.Max(0, --TriggerCounter_fire);
				TriggerCounter_ice = Mathf.Max(0, --TriggerCounter_ice);
				TriggerCounter_wind = Mathf.Max(0, --TriggerCounter_wind);
				break;
			case 3:
				TriggerCounter_ice++;
				TriggerCounter_fire = Mathf.Max(0, --TriggerCounter_fire);
				TriggerCounter_thunder = Mathf.Max(0, --TriggerCounter_thunder);
				TriggerCounter_wind = Mathf.Max(0, --TriggerCounter_wind);
				break;
			case 4:
				TriggerCounter_wind++;
				TriggerCounter_fire = Mathf.Max(0, --TriggerCounter_fire);
				TriggerCounter_thunder = Mathf.Max(0, --TriggerCounter_thunder);
				TriggerCounter_ice = Mathf.Max(0, --TriggerCounter_ice);
				break;
			}
		}
	}

	public class AISupportSkillSelected
	{
		public int skillIdx;

		public int skillType;

		public string skillAlias;

		public float skillDistance;

		public AISupportSkillSelected(int skillIdx, int skillType, string skillAlias, float skillDistance)
		{
			this.skillIdx = skillIdx;
			this.skillType = skillType;
			this.skillAlias = skillAlias;
			this.skillDistance = skillDistance;
		}
	}

	private class Stage
	{
		public int idx;

		public List<StagePolicy> policys = new List<StagePolicy>();

		public StagePolicy curPolicy
		{
			get
			{
				if (idx >= policys.Count)
				{
					idx = 0;
				}
				return policys.get_Item(idx);
			}
		}
	}

	private class StagePolicy
	{
		public string name;

		public int idx;

		public int idx2;

		public List<List<PolicyCombo>> combos = new List<List<PolicyCombo>>();

		public PolicyCombo curCombo
		{
			get
			{
				if (idx >= combos.Count)
				{
					idx = 0;
				}
				if (idx2 >= combos.get_Item(idx).Count)
				{
					idx2 = 0;
				}
				return combos.get_Item(idx).get_Item(idx2);
			}
		}
	}

	private class PolicyCombo
	{
		public string name;

		public int idx = -1;

		public bool running;

		public List<int> skillIdxs = new List<int>();

		public int curSkillIdx
		{
			get
			{
				if (idx >= skillIdxs.Count)
				{
					idx = 0;
				}
				if (idx == -1)
				{
					if (skillIdxs.Count > 0)
					{
						Debug.LogError("行为树Combo下标为-1, name: ", name);
						return skillIdxs.get_Item(0);
					}
					return 0;
				}
				return skillIdxs.get_Item(idx);
			}
		}
	}

	private class BuffCharAliasPaire
	{
		public int buffID;

		public string charAlias;
	}

	private static readonly string _NODE_NAME_SKILL_USE_MARKER = "SkillMarkerGroup";

	public DCombatDefine.ThinkParams thinkParams = new DCombatDefine.ThinkParams();

	public DCombatDefine.MoveParams moveParams = new DCombatDefine.MoveParams();

	public DCombatDefine.AttackParams attackParams = new DCombatDefine.AttackParams();

	public DCombatDefine.HitParams hitParams = new DCombatDefine.HitParams();

	public DCombatDefine.StatusParam statusParams = new DCombatDefine.StatusParam();

	public byte vertigo;

	public byte cloaking;

	public bool constFloatHit;

	public float constFloatActionTimeScale;

	public float constFloatActionTimeScaleTimeLeft;

	public CharacterAttribute attributes = new CharacterAttribute();

	public List<int> layerApplied = new List<int>();

	public List<DCombatBuffArmor> armorBuffs = new List<DCombatBuffArmor>();

	public List<DCombatBuffInvincible> invincibleBuffs = new List<DCombatBuffInvincible>();

	public List<DCombatBuffGhostInvincible> ghostInvincibleBuffs = new List<DCombatBuffGhostInvincible>();

	public List<DCombatBuffHitStrike> hitStrikeBuffs = new List<DCombatBuffHitStrike>();

	public List<DCombatBuffHitStrikeBeforeHit> hitStrikeBeforeHitBuffs = new List<DCombatBuffHitStrikeBeforeHit>();

	public List<DCombatBuffAttackCombo> attackComboBuffs = new List<DCombatBuffAttackCombo>();

	public List<DCombatBuffAttrChange> attrChangeBuffs = new List<DCombatBuffAttrChange>();

	public List<DCombatBuffWeaken> weakenBuffs = new List<DCombatBuffWeaken>();

	public List<DCombatBuffQTEReady> qteReadyBuffs = new List<DCombatBuffQTEReady>();

	public List<DCombatBuffImmune> immuneBuffs = new List<DCombatBuffImmune>();

	public List<DCombatBuffNewImmune> newimmuneBuffs = new List<DCombatBuffNewImmune>();

	public List<DCombatBuffLockHp> lockHpBuffs = new List<DCombatBuffLockHp>();

	public List<DCombatBuffLockHpAtRatio> lockHpAtRatioBuffs = new List<DCombatBuffLockHpAtRatio>();

	public List<DCombatBuffSuckHp> suckHpBuffs = new List<DCombatBuffSuckHp>();

	public List<DCombatBuffShocking> shockBuffs = new List<DCombatBuffShocking>();

	public Dictionary<uint, long> hostileThreat = new Dictionary<uint, long>();

	private Dictionary<string, int> _dictSkillMarkerGroup = new Dictionary<string, int>();

	private Dictionary<string, Vector4> _dictSkillCounter = new Dictionary<string, Vector4>();

	private Character _bindChar;

	private bool _inManual;

	private Camp _camp;

	private long _hp;

	private int _shieldPoint;

	private List<shellStatus> _hpShellList = new List<shellStatus>();

	private List<shellStatus> _shieldPointShellList = new List<shellStatus>();

	private DCombater _lastAttacker;

	private DCombater _skillTarget;

	private Collider _hitCollider;

	private DCombater _searchTarget;

	private float _existTime;

	private EBTStatus _status = EBTStatus.BT_RUNNING;

	private List<DCombatTeam> _tmpListTeam = new List<DCombatTeam>();

	private List<DCombater> _tmpListCombater = new List<DCombater>();

	private ElementEndureClass _elementEndure = new ElementEndureClass();

	private List<DCombatBuffFrail> _tempGetArmorLevel = new List<DCombatBuffFrail>();

	private Dictionary<Collider, DCombater> _dictTemp = new Dictionary<Collider, DCombater>();

	public string AILoopCounter = "AILoopCounter";

	public string AISupportDodge = "AISupportDodge";

	public int AISupportDodgeBuffGroup;

	public bool AISupportInLongPress;

	private string AISupportLongPress = "AISupportLongPress";

	public float AISupportStaminaLimit;

	public string AISupportSwitchSkillCDCounter = "AISupportSwitchSkillCDCounter";

	public string AtkCDCounter = "AtkCDCounter";

	public float AttackDistanceSet;

	public string AttAllowedWaitCounter = "AttAllowedWaitCounter";

	private float BornTimeSet;

	public string ChaseLimitCounter = "ChaseLimitCounter";

	public string ChaseLimitOdometer = "ChaseLimitOdometer";

	public int ComboCount;

	public List<string> ComboSkillIdxGroup;

	public float CounterTemp;

	public float CurrentTime;

	public MonsterActionMode DecisionActionMode;

	public int DecisionTemp;

	public int DefCDCount;

	public int DefCDSet;

	public int DustBuffGroup;

	public int DustConfigSet;

	public string EscapeCounter = "EscapeCounter";

	public string FileNameWatchOn = "";

	public bool IgnoreClassSkillCheck;

	public bool IgnoreLongPressSkillCheck;

	public bool IgnoreOugiSkillCheck;

	public string InCombo = "";

	public float InitAILoopCost;

	public string InPolicy = "";

	public int InStage;

	public int IsBorn;

	public bool IsHighPriority;

	public int isInDust;

	public int isInDustLv;

	public bool isManual;

	public static int IsManualCount = 1000;

	public bool IsNeedWaitAILoop;

	public bool IsOrderFlow;

	public int IsRunTo;

	public int isStageActCount;

	public bool isSummonPre = true;

	public bool isTriggered;

	public bool IsWeakened;

	public Vector3 LastBias;

	public int MasterAwakenLevel;

	public string MechanismActiveCounter = "MechanismActiveCounter";

	public string MechanismIntervalCounter = "MechanismIntervalCounter";

	public int MechanismSearchArrayBuff;

	public int ModeBranch;

	public float ParamFloat;

	public int ParamInt;

	public string ParamString = "";

	public string ParamString_ActSkill = "";

	public List<string> PolicyComboGroup;

	public List<string> SceneMarkerList;

	public string SelfGroupName = "";

	public int SelfRoleID;

	public int SkillChose;

	public string SkillChoseAlias = "";

	public int SkillChoseSave;

	public int SkillChoseTemp;

	public float SkillFixTemp;

	public int SkillLength;

	public int SkillNum;

	public List<string> StagePolicyGroup;

	public int StagePolicyIdx;

	public int SummonLimit;

	public int SummonNum;

	public int SummonSkillIndex;

	public string UnAttackedCounter = "UnAttackedCounter";

	public int WatchOnNumRandom;

	private static readonly string _LEFT_COLLIDER_NODE_NAME = "Bip02 L Hand";

	private static readonly string _RIGHT_COLLIDER_NODE_NAME = "Bip02 R Hand";

	private static readonly string _skillRange_NamePrefix = "skillRange_";

	private float _nextWaitTime;

	private double _lastThink;

	private bool _inPatrol;

	private bool _canPatrolToNextPoint;

	private List<Vector3> _patrolPoints;

	private List<Vector3> _patrolPointsInMoveTo;

	private Vector3 _patrolPointTarget;

	private bool _patrolLoop = true;

	private BoxCollider _leftHandBC;

	private BoxCollider _rightHandBC;

	private List<DCombater> _candidates1 = new List<DCombater>(5);

	private List<DCombater> _candidates2 = new List<DCombater>(5);

	private List<DCombater> _randomTargetList = new List<DCombater>();

	private Dictionary<string, CommonEffect> _effectsBehaviac = new Dictionary<string, CommonEffect>();

	private Dictionary<string, int[]> _randomList = new Dictionary<string, int[]>();

	private int _almostRPMax = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_AISUPPORT_ALMOSTRPENOUGH);

	private int _almostStaminaMax = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_AISUPPORT_ALMOSTSTAMINAENOUGH);

	private List<Stage> _stages = new List<Stage>();

	private List<StagePolicy> _stagePolicys = new List<StagePolicy>();

	private List<PolicyCombo> _policyCombos = new List<PolicyCombo>();

	private List<BuffCharAliasPaire> _auraResistance = new List<BuffCharAliasPaire>();

	private List<BuffCharAliasPaire> _IndividualsBonus = new List<BuffCharAliasPaire>();

	private List<BuffCharAliasPaire> _mechanismAux = new List<BuffCharAliasPaire>();

	private List<BuffCharAliasPaire> _PatrolViewType = new List<BuffCharAliasPaire>();

	public List<AISupportSkillSelected> AISupportSkillChoose = new List<AISupportSkillSelected>();

	public int[] dungeonWeakBuffGroup = new int[4] { 301, 302, 303, 304 };

	private string _interruptCombo;

	private string _waitInterruptCombo;

	private List<string> AISelectSkillIdx = new List<string>();

	public bool HaveHpShell => _hpShellList.Count > 0;

	public DCombater Self { get; private set; }

	public long Hp => _hp;

	public int ShieldPoint
	{
		get
		{
			if (!Self.IsInShieldPoint)
			{
				return 0;
			}
			return _shieldPoint;
		}
		private set
		{
			if (Self.IsInShieldPoint)
			{
				if (_shieldPoint != value)
				{
					Self.CheckSkillAux(17, Self, null, new long[2] { _shieldPoint, value });
				}
				_shieldPoint = value;
			}
		}
	}

	public ElementEndureClass ElementEndure => _elementEndure;

	public Character BindChar => _bindChar;

	public bool InManual => _inManual;

	public Camp Camp => _camp;

	public DCombater Attacker => _lastAttacker;

	public DCombater SkillTarget => _skillTarget;

	public Collider HitCollider => _hitCollider;

	public DCombater SearchTarget => _searchTarget;

	public VecInt2 CurrentElementEndure => new VecInt2(_elementEndure.LastType, _elementEndure.GetValue(_elementEndure.LastType));

	public void Init(DCombater combater)
	{
		Self = combater;
		_bindChar = GetComponent<Character>();
		layerApplied.Add(_bindChar.gameObject.layer);
		_hp = combater.MaxHp;
		ShieldPoint = combater.MaxShieldPoint;
		_elementEndure.Init(combater.BindChar);
		SetIdFlag(_bindChar.RemoteSerial);
		Init();
		string behavior = _bindChar.Data.behavior;
		if (!string.IsNullOrEmpty(behavior) && MonoSingleton<BehaviacMgr>.Valid())
		{
			btsetcurrent(behavior);
		}
		if (!MonoSingleton<WorldSceneMgr>.Valid())
		{
			return;
		}
		WorldMarkerArray currentWorldMarkerArray = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray;
		if (!(currentWorldMarkerArray != null))
		{
			return;
		}
		string[] allKey = currentWorldMarkerArray.GetAllKey();
		if (allKey == null)
		{
			return;
		}
		foreach (string text in allKey)
		{
			WorldMarker worldMarker = currentWorldMarkerArray[text];
			if (worldMarker != null && worldMarker.transform.parent != null && worldMarker.transform.parent.gameObject.name == _NODE_NAME_SKILL_USE_MARKER)
			{
				_dictSkillMarkerGroup.Add(text, 0);
			}
		}
	}

	public int GetHpShellPoint()
	{
		int num = 0;
		for (int i = 0; i < _hpShellList.Count; i++)
		{
			int num2 = (int)_hpShellList.get_Item(i).Value;
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public int GetShieldPointShellPoint()
	{
		int num = 0;
		for (int i = 0; i < _shieldPointShellList.Count; i++)
		{
			num += (int)_shieldPointShellList.get_Item(i).Value;
		}
		return num;
	}

	public void UpdateCore(float deltaTime)
	{
		_existTime += deltaTime;
		if (Self.Priority >= 60 || Self.State == DCombatDefine.State.Status || _status != EBTStatus.BT_RUNNING || ((Self.Team == null || !Self.Team.InManual || !Singleton<DCombatSetting>.Get().InAidedBattle) && (Self.Team != null || Self.InManual)))
		{
			return;
		}
		if (Self.IsPlayer)
		{
			if (!MonoSingleton<WorldTargetInput>.Valid() || MonoSingleton<WorldTargetInput>.Get().CanInput())
			{
				_status = btexec();
			}
		}
		else
		{
			_status = btexec();
		}
	}

	public void DoCreateCounter(string CounterKey, float CountLimitSet, float CountFix, float Counter, float CountStartTime)
	{
		if (!_dictSkillCounter.ContainsKey(CounterKey))
		{
			_dictSkillCounter.Add(CounterKey, new Vector4(CountLimitSet, CountFix, Counter, CountStartTime));
		}
		else
		{
			_dictSkillCounter.set_Item(CounterKey, new Vector4(CountLimitSet, CountFix, Counter, CountStartTime));
		}
	}

	public void DoSetCounterValue(string CounterKey, CounterParam ParamType, float ValueSet)
	{
		if (_dictSkillCounter.ContainsKey(CounterKey))
		{
			switch (ParamType)
			{
			case CounterParam.CountLimitSet:
				_dictSkillCounter.set_Item(CounterKey, new Vector4(ValueSet, _dictSkillCounter.get_Item(CounterKey).y, _dictSkillCounter.get_Item(CounterKey).z, _dictSkillCounter.get_Item(CounterKey).w));
				break;
			case CounterParam.CountFix:
				_dictSkillCounter.set_Item(CounterKey, new Vector4(_dictSkillCounter.get_Item(CounterKey).x, ValueSet, _dictSkillCounter.get_Item(CounterKey).z, _dictSkillCounter.get_Item(CounterKey).w));
				break;
			case CounterParam.Counter:
				_dictSkillCounter.set_Item(CounterKey, new Vector4(_dictSkillCounter.get_Item(CounterKey).x, _dictSkillCounter.get_Item(CounterKey).y, ValueSet, _dictSkillCounter.get_Item(CounterKey).w));
				break;
			case CounterParam.CountStartTime:
				_dictSkillCounter.set_Item(CounterKey, new Vector4(_dictSkillCounter.get_Item(CounterKey).x, _dictSkillCounter.get_Item(CounterKey).y, _dictSkillCounter.get_Item(CounterKey).z, ValueSet));
				break;
			}
		}
	}

	public float DoGetCounterValue(string CounterKey, CounterParam ParamType)
	{
		if (_dictSkillCounter.ContainsKey(CounterKey))
		{
			return ParamType switch
			{
				CounterParam.CountLimitSet => _dictSkillCounter.get_Item(CounterKey).x, 
				CounterParam.CountFix => _dictSkillCounter.get_Item(CounterKey).y, 
				CounterParam.Counter => _dictSkillCounter.get_Item(CounterKey).z, 
				CounterParam.CountStartTime => _dictSkillCounter.get_Item(CounterKey).w, 
				_ => 0f, 
			};
		}
		return 0f;
	}

	public void DoUpdateAICounter(string CounterName, AICounterUpdateType CounterUpdateType, float currentTime)
	{
		if (_dictSkillCounter.ContainsKey(CounterName))
		{
			float valueSet = 0f;
			switch (CounterUpdateType)
			{
			case AICounterUpdateType.UpdateDeltaTime:
				valueSet = currentTime - GetCounterValue(CounterName, CounterParam.CountStartTime) + GetCounterValue(CounterName, CounterParam.Counter);
				SetCounterValue(CounterName, CounterParam.Counter, valueSet);
				SetCounterValue(CounterName, CounterParam.CountStartTime, currentTime);
				break;
			case AICounterUpdateType.TimePause:
				SetCounterValue(CounterName, CounterParam.CountStartTime, currentTime);
				break;
			case AICounterUpdateType.ClearCounter:
				SetCounterValue(CounterName, CounterParam.Counter, valueSet);
				break;
			case AICounterUpdateType.ClearCounterWithStartTimeUpdate:
				SetCounterValue(CounterName, CounterParam.Counter, valueSet);
				SetCounterValue(CounterName, CounterParam.CountStartTime, currentTime);
				break;
			case AICounterUpdateType.SetCounterOverLimit:
				valueSet = GetCounterValue(CounterName, CounterParam.CountLimitSet) + 1f;
				SetCounterValue(CounterName, CounterParam.Counter, valueSet);
				break;
			case AICounterUpdateType.SetCounterOverLimitrWithStartTimeUpdate:
				valueSet = GetCounterValue(CounterName, CounterParam.CountLimitSet) + 1f;
				SetCounterValue(CounterName, CounterParam.Counter, valueSet);
				SetCounterValue(CounterName, CounterParam.CountStartTime, currentTime);
				break;
			case AICounterUpdateType.ConsumeCounter:
				SetCounterValue(CounterName, CounterParam.Counter, 0f);
				SetCounterValue(CounterName, CounterParam.CountStartTime, currentTime);
				break;
			}
		}
	}

	public void AddHpShell(DCombatBuff in_buff, long in_shellValue, long in_maxShellValue)
	{
		addShell(in_buff, in_shellValue, _hpShellList, in_maxShellValue);
	}

	public int RemoveHpShell(DCombatBuff in_buff)
	{
		shellStatus shellStatus2 = removeShell(in_buff, _hpShellList);
		if (shellStatus2 != null)
		{
			return (int)shellStatus2.Value;
		}
		return 0;
	}

	public int GetHpShellValue(DCombatBuff in_buff)
	{
		shellStatus shellStatus2 = _hpShellList.Find((shellStatus x) => x.Buff == in_buff);
		if (shellStatus2 != null)
		{
			return (int)shellStatus2.Value;
		}
		return 0;
	}

	public void ChangeHpShell(DCombatBuff in_buff, int change, DCombater sourceCombater)
	{
		shellStatus shellStatus2 = _hpShellList.Find((shellStatus x) => x.Buff == in_buff);
		if (shellStatus2 != null)
		{
			long value = shellStatus2.Value;
			shellStatus2.Value += change;
			long num = Math.Max(0L, shellStatus2.Value);
			if (shellStatus2.Value <= 0)
			{
				Self.RemoveBuff(in_buff);
			}
			else if (shellStatus2.Value >= shellStatus2.MaxValue)
			{
				shellStatus2.Value = shellStatus2.MaxValue;
			}
			Self.CheckSkillAux(2, sourceCombater, Self, new long[3] { value, num, shellStatus2.MaxValue }, null, in_buff?.Data?.buffAlias);
		}
	}

	public void AddSheildPointShell(DCombatBuff in_buff, long in_shellValue)
	{
		addShell(in_buff, in_shellValue, _shieldPointShellList, 0L);
	}

	public void RemoveShieldPointShell(DCombatBuff in_buff)
	{
		removeShell(in_buff, _shieldPointShellList);
	}

	public void RemoveAllShieldPointShell()
	{
		_shieldPointShellList.Clear();
	}

	public void EarnShieldPoint(int value)
	{
		if (value == 0 || (value < 0 && Self.HasBuffType(36)) || (value > 0 && Self.HasBuffType(37)))
		{
			return;
		}
		int num = (int)getChangeAfterShell(value, _shieldPointShellList);
		if (value >= 0 || num < 0)
		{
			float num2 = _shieldPoint;
			int value2 = ShieldPoint + num;
			value2 = Mathf.Clamp(value2, 0, Self.MaxShieldPoint);
			ShieldPoint = value2;
			if (num2 != (float)_shieldPoint)
			{
				Singleton<SignalManager>.Get().Find<Signal_Combat__ShieldPointChange>()?.Invoke(Self, _shieldPoint);
			}
		}
	}

	public void EarnElementEndure(int type, int value, DCombatDefine.CombatContext instigator)
	{
		if (_elementEndure.GetMaxEndure(type) == 0)
		{
			return;
		}
		DCombatBuff tutorialBuff = Self.GetTutorialBuff();
		if (tutorialBuff != null && tutorialBuff.TutorialBuffId == 1 && _elementEndure.GetTriggerCounter(type) >= 1)
		{
			return;
		}
		value = Self.GetElementEndureAfterBuff(type, value);
		int num = _elementEndure.GetValue(type) + _elementEndure.GetValueAdd(type, value);
		if (num < 0)
		{
			num = 0;
		}
		_elementEndure.LastType = type;
		if (num >= _elementEndure.GetMaxEndure(type))
		{
			int in_value = num - _elementEndure.GetMaxEndure(type);
			_elementEndure.AddTriggerCounter(type);
			num = _elementEndure.GetValueAdd(type, in_value);
			_elementEndure.SetValue(type, num);
			if (type > 0)
			{
				int id = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ELEMENT_ENDURE_BUFF_GROUP_FIRE);
				switch (type)
				{
				case 2:
					id = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ELEMENT_ENDURE_BUFF_GROUP_THUNDER);
					break;
				case 3:
					id = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ELEMENT_ENDURE_BUFF_GROUP_ICE);
					break;
				case 4:
					id = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ELEMENT_ENDURE_BUFF_GROUP_WIND);
					break;
				}
				Self.CreateBuff(id, 0f, instigator);
			}
		}
		else
		{
			_elementEndure.SetValue(type, num);
		}
	}

	private void addShell(DCombatBuff in_buff, long in_shellValue, List<shellStatus> mo_list, long in_maxShellValue = 0L)
	{
		if (in_buff == null || in_buff.Data == null || in_shellValue <= 0 || mo_list == null)
		{
			return;
		}
		for (int num = mo_list.Count - 1; num >= 0; num--)
		{
			if (mo_list.get_Item(num).Buff.Data.ID == in_buff.Data.ID)
			{
				mo_list.RemoveAt(num);
				break;
			}
		}
		mo_list.Add(new shellStatus
		{
			Buff = in_buff,
			Value = in_shellValue,
			MaxValue = ((in_maxShellValue > 0) ? in_maxShellValue : in_shellValue)
		});
	}

	private shellStatus removeShell(DCombatBuff in_buff, List<shellStatus> mo_shellList)
	{
		if (in_buff == null || mo_shellList == null)
		{
			return null;
		}
		for (int num = mo_shellList.Count - 1; num >= 0; num--)
		{
			if (mo_shellList.get_Item(num).Buff == in_buff)
			{
				shellStatus result = mo_shellList.get_Item(num);
				mo_shellList.RemoveAt(num);
				return result;
			}
		}
		return null;
	}

	private long getChangeAfterShell(long in_changeValue, List<shellStatus> mo_shellList, DCombater sourceCombater = null)
	{
		long num = in_changeValue;
		if (mo_shellList != null && in_changeValue < 0)
		{
			int count = mo_shellList.Count;
			if (mo_shellList == _hpShellList)
			{
				for (int num2 = mo_shellList.Count - 1; num2 >= 0; num2--)
				{
					long value = mo_shellList.get_Item(num2).Value;
					mo_shellList.get_Item(num2).Value = value + in_changeValue;
					long num3 = Math.Max(0L, mo_shellList.get_Item(num2).Value);
					Self.CheckSkillAux(2, sourceCombater, Self, new long[3]
					{
						value,
						num3,
						mo_shellList.get_Item(num2).MaxValue
					}, null, mo_shellList.get_Item(num2).Buff.Data.buffAlias);
					if (mo_shellList.get_Item(num2).Value <= 0)
					{
						if (num < mo_shellList.get_Item(num2).Value)
						{
							num = mo_shellList.get_Item(num2).Value;
						}
						Self.RemoveBuff(mo_shellList.get_Item(num2).Buff);
					}
					else
					{
						num = mo_shellList.get_Item(num2).Value;
					}
				}
			}
			else if (mo_shellList == _shieldPointShellList)
			{
				for (int num4 = mo_shellList.Count - 1; num4 >= 0; num4--)
				{
					long value2 = mo_shellList.get_Item(num4).Value;
					mo_shellList.get_Item(num4).Value = value2 + num;
					num += value2;
					if (mo_shellList.get_Item(num4).Value <= 0)
					{
						mo_shellList.RemoveAt(num4);
					}
					if (num >= 0)
					{
						break;
					}
				}
			}
			if (count > 0 && mo_shellList.Count == 0)
			{
				if (mo_shellList == _hpShellList)
				{
					Self.ClearBuffOfType(DCombatDefine.BuffType.HpShell);
				}
				else if (mo_shellList == _shieldPointShellList)
				{
					Self.ClearBuffOfType(DCombatDefine.BuffType.ShieldPointShell);
				}
			}
			return num;
		}
		return in_changeValue;
	}

	public void Hp_harm(long harm, DCombatBulletSkill sourceBullet, DCombatBuff sourceBuff, DCombater sourceCombater, bool ignoreShell = false)
	{
		hp_change(-1 * harm, sourceBullet, sourceBuff, sourceCombater, ignoreShell);
	}

	public void Hp_heal(long heal, DCombatBulletSkill sourceBullet, DCombatBuff sourceBuff, DCombater sourceCombater)
	{
		hp_change(heal, sourceBullet, sourceBuff, sourceCombater);
	}

	private void hp_change(long change, DCombatBulletSkill sourceBullet, DCombatBuff sourceBuff, DCombater sourceCombater, bool ignoreShell = false)
	{
		if (sourceCombater?.Owner != null)
		{
			sourceCombater = sourceCombater.Owner;
		}
		if (change > 0)
		{
			if (sourceCombater != null)
			{
				change = change.Multi(1f + sourceCombater.GetAttributeValue(CharacterAttribKey.HealBonus).ToFloat10000());
			}
			change = change.Multi(1f + Self.GetAttributeValue(CharacterAttribKey.RecoverBonus).ToFloat10000());
			Self.CheckSkillAux(42, sourceCombater, Self, new long[1] { change });
		}
		long num = change;
		if (!ignoreShell && change < 0)
		{
			num = getChangeAfterShell(change, _hpShellList, sourceCombater);
			if (change < 0 && num >= 0)
			{
				return;
			}
		}
		setHp(Hp + num, sourceBullet, sourceBuff, sourceCombater);
	}

	public void SetHp(long hp, DCombatBulletSkill sourceBullet, DCombatBuff sourceBuff, DCombater sourceCombater)
	{
		setHp(hp, sourceBullet, sourceBuff, sourceCombater);
	}

	public void ResetHp(float hpRatio)
	{
		long maxHp = Self.MaxHp;
		long x = maxHp.Multi(hpRatio);
		if (_hp > 0)
		{
			_hp = x.Between(1L, maxHp);
		}
	}

	private void setHp(long hp, DCombatBulletSkill sourceBullet, DCombatBuff sourceBuff, DCombater sourceCombater)
	{
		setFinalHp(hp, sourceBullet, sourceBuff, sourceCombater);
	}

	public void SetThreat(uint remoteSerial, long dmg)
	{
		if (!hostileThreat.ContainsKey(remoteSerial))
		{
			hostileThreat.set_Item(remoteSerial, 0L);
		}
		hostileThreat.get_Item(remoteSerial) += dmg;
	}

	public void ResetThreat(uint remoteSerial)
	{
		if (hostileThreat.ContainsKey(remoteSerial))
		{
			hostileThreat.set_Item(remoteSerial, 0L);
		}
	}

	public void SetManual(bool manual)
	{
		_inManual = manual;
	}

	public void SetCamp(Camp camp)
	{
		if (_camp != Camp.Void)
		{
			_bindChar.Trait.Remove((TagEnum)_camp);
		}
		_camp = camp;
		if (_camp != Camp.Void)
		{
			_bindChar.Trait.Add((TagEnum)camp);
		}
	}

	public void SetAttacker(DCombater attacker)
	{
		_lastAttacker = attacker;
	}

	public void SetSkillTarget(DCombater target, Collider hitCollider)
	{
		_skillTarget = target;
		_hitCollider = hitCollider;
	}

	public void SetSearchTarget(DCombater target)
	{
		if (target != Self)
		{
			_searchTarget = target;
			if (_searchTarget != null && Self.Alive && BindChar.ActiveModel != null && _searchTarget.BindChar != null && _searchTarget.BindChar.ActiveModel != null)
			{
				BindChar.ActiveModel.LookAtEnemy(BindChar, _searchTarget.BindChar.ActiveModel.transform);
			}
		}
	}

	public bool IsCombaterValid(DCombater combater)
	{
		if (combater != null && !combater.InvalidOrFail)
		{
			return combater.Alive;
		}
		return false;
	}

	public float GetTargetDistance(DCombater combater, bool excludeHitRange = true)
	{
		if (IsCombaterValid(combater))
		{
			float distanceToCombater = Self.GetDistanceToCombater(combater, out var _);
			return Mathf.Max(0f, distanceToCombater);
		}
		return -1f;
	}

	public Vector3 GetTowardDir(DCombater combater)
	{
		if (IsCombaterValid(combater))
		{
			Self.GetDistanceToCombater(combater, out var out_hitBody);
			if (out_hitBody != null)
			{
				Vector3 result = out_hitBody.bounds.center - _bindChar.Position;
				result.y = 0f;
				return result;
			}
		}
		return Vector3.zero;
	}

	public DCombater FindSkillTarget(SkillAction skillAction, List<DCombater> candidates, Vector3 refDir, out Collider hitBody)
	{
		DCombater dCombater = null;
		hitBody = null;
		if (_skillTarget != null && _skillTarget.InvalidOrFail)
		{
			SetSkillTarget(null, null);
		}
		if (Self.IsPlayer && MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().MarkTarget != null)
		{
			DCombater markTarget = MonoSingleton<DCombatFramePlayer>.Get().MarkTarget;
			Collider hitBody2 = MonoSingleton<DCombatFramePlayer>.Get().HitBody;
			if (CheckSkillRange(markTarget, hitBody2, refDir, skillAction.Data.targetRange, skillAction.Data.attackAngle, includeObject: true))
			{
				dCombater = markTarget;
				hitBody = hitBody2;
			}
		}
		if (dCombater == null)
		{
			if (Self.Team != null || Self.IsPlayer || (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().InDevPlay))
			{
				if ((skillAction.Data.targetScheme == 0 || skillAction.Data.targetScheme == 1) && refDir != Vector3.zero)
				{
					dCombater = FindManualSkillTarget(candidates, refDir, skillAction.Data.targetRange, 120f, skillAction.Data.targetPriorRange, skillAction.Data.targetPriorRangeAngle, includeObject: true, out hitBody);
				}
				if ((skillAction.Data.targetScheme == 0 || skillAction.Data.targetScheme == 2) && dCombater == null)
				{
					refDir = _bindChar.Rotation * Vector3.forward;
					dCombater = FindManualSkillTarget(candidates, refDir, skillAction.Data.targetRange, skillAction.Data.attackAngle, skillAction.Data.targetPriorRange, skillAction.Data.targetPriorRangeAngle, includeObject: false, out hitBody);
				}
			}
			else if (_searchTarget != null && _searchTarget.Valid)
			{
				dCombater = _searchTarget;
				Self.GetDistanceToCombater(dCombater, out hitBody);
			}
		}
		return dCombater;
	}

	public void FindSearchTargets(List<DCombater> candidates, List<DCombater> targets)
	{
		for (int i = 0; i < candidates.Count; i++)
		{
			DCombater dCombater = candidates.get_Item(i);
			if (CheckSearchRange(dCombater))
			{
				targets.Add(dCombater);
			}
		}
	}

	public void FindThreatTarget(bool include_neutral, int target_number)
	{
		if (MonoSingleton<VGMain>.Get().InDevPlay)
		{
			SetSearchTarget(Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target));
			return;
		}
		_tmpListTeam.Clear();
		_tmpListCombater.Clear();
		switch (Camp)
		{
		default:
			return;
		case Camp.Red:
			Singleton<DCombatManager>.Get().GetCampTeams(ref _tmpListTeam, Camp.Blue);
			Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref _tmpListCombater);
			if (include_neutral)
			{
				Singleton<DCombatManager>.Get().GetCampTeams(ref _tmpListTeam, Camp.Neutral);
				Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Neutral, ref _tmpListCombater);
			}
			break;
		case Camp.Blue:
			Singleton<DCombatManager>.Get().GetCampTeams(ref _tmpListTeam, Camp.Red);
			Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Red, ref _tmpListCombater);
			if (include_neutral)
			{
				Singleton<DCombatManager>.Get().GetCampTeams(ref _tmpListTeam, Camp.Neutral);
				Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Neutral, ref _tmpListCombater);
			}
			break;
		case Camp.Neutral:
			Singleton<DCombatManager>.Get().GetCampTeams(ref _tmpListTeam, Camp.Blue);
			Singleton<DCombatManager>.Get().GetCampTeams(ref _tmpListTeam, Camp.Red);
			Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref _tmpListCombater);
			Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Red, ref _tmpListCombater);
			break;
		}
		int num = 0;
		DCombater dCombater = null;
		for (int i = 0; i < _tmpListTeam.Count; i++)
		{
			DCombatTeam dCombatTeam = _tmpListTeam.get_Item(i);
			if (dCombatTeam != null)
			{
				num = Mathf.Max(num, dCombatTeam.GetMaxHate());
			}
		}
		for (int j = 0; j < _tmpListCombater.Count; j++)
		{
			DCombater dCombater2 = _tmpListCombater.get_Item(j);
			if (dCombater2 != null && dCombater2.Valid && dCombater2.Alive && dCombater2.Hate > num)
			{
				num = dCombater2.Hate;
				dCombater = dCombater2;
			}
		}
		if (dCombater != null)
		{
			SetSearchTarget(dCombater);
			return;
		}
		for (int num2 = _tmpListTeam.Count - 1; num2 >= 0; num2--)
		{
			DCombatTeam dCombatTeam2 = _tmpListTeam.get_Item(num2);
			dCombatTeam2.TeamThreat = 0L;
			_tmpListCombater.Clear();
			dCombatTeam2.GetAllCombaters(ref _tmpListCombater);
			if (_tmpListCombater.Count > 0)
			{
				for (int k = 0; k < _tmpListCombater.Count; k++)
				{
					dCombatTeam2.TeamThreat += GethostileThreat(_tmpListCombater.get_Item(k).BindChar.RemoteSerial);
				}
			}
			else
			{
				_tmpListTeam.Remove(dCombatTeam2);
			}
		}
		if (_tmpListTeam.Count > 0)
		{
			_tmpListTeam.Sort((DCombatTeam left, DCombatTeam right) =>
			{
				if (left.TeamThreat < right.TeamThreat)
				{
					return 1;
				}
				return (left.TeamThreat != right.TeamThreat) ? (-1) : 0;
			});
			if (target_number >= _tmpListTeam.Count)
			{
				SetSearchTarget(_tmpListTeam.get_Item(_tmpListTeam.Count - 1).GetCurCombater());
			}
			else
			{
				SetSearchTarget(_tmpListTeam.get_Item(target_number).GetCurCombater());
			}
		}
		else
		{
			SetSearchTarget(null);
		}
	}

	public GameData_HitAction GetHitActionData(ref DCombatDefine.HitType type)
	{
		if (constFloatHit)
		{
			switch (type)
			{
			case DCombatDefine.HitType.Normal:
			case DCombatDefine.HitType.Float:
			case DCombatDefine.HitType.Enhanced:
			case DCombatDefine.HitType.Knockout:
			case DCombatDefine.HitType.Raise:
			case DCombatDefine.HitType.KnockoutByDot:
				type = DCombatDefine.HitType.Float;
				break;
			case DCombatDefine.HitType.Launch:
				type = DCombatDefine.HitType.Launch;
				break;
			}
		}
		int id = _bindChar.Data.hitAction[(int)type];
		return Singleton<DataHub>.Get().GetData<GameData_HitAction>(id);
	}

	public long GethostileThreat(uint remoteSerial)
	{
		if (hostileThreat.ContainsKey(remoteSerial))
		{
			return hostileThreat.get_Item(remoteSerial);
		}
		return 0L;
	}

	public int GetArmorLevel(Vector3 hitFrom)
	{
		int num = 0;
		int num2 = 0;
		_tempGetArmorLevel.Clear();
		Self?.GetBuffOfType2(64, _tempGetArmorLevel);
		if (_tempGetArmorLevel.Count > 0)
		{
			foreach (DCombatBuffFrail item in _tempGetArmorLevel)
			{
				if (item.level > num2)
				{
					num2 = item.level;
				}
			}
		}
		_tempGetArmorLevel.Clear();
		for (int i = 0; i < armorBuffs.Count; i++)
		{
			if (InAngleRange(armorBuffs.get_Item(i).range, hitFrom) && armorBuffs.get_Item(i).level > num)
			{
				num = armorBuffs.get_Item(i).level;
			}
		}
		return num - num2;
	}

	public string GetArmorHitEffect()
	{
		for (int i = 0; i < armorBuffs.Count; i++)
		{
			if (armorBuffs.get_Item(i).Data != null && !string.IsNullOrEmpty(armorBuffs.get_Item(i).Data.matMod2))
			{
				return armorBuffs.get_Item(i).Data.matMod2;
			}
		}
		return string.Empty;
	}

	public int GetInvincibleLevel(Vector3 hitFrom)
	{
		int num = 0;
		for (int i = 0; i < invincibleBuffs.Count; i++)
		{
			if (InAngleRange(invincibleBuffs.get_Item(i).range, hitFrom) && invincibleBuffs.get_Item(i).level > num)
			{
				num = invincibleBuffs.get_Item(i).level;
			}
		}
		return num;
	}

	public int GetGhostInvincibleLevel()
	{
		int num = 0;
		for (int i = 0; i < ghostInvincibleBuffs.Count; i++)
		{
			if (ghostInvincibleBuffs.get_Item(i).level > num)
			{
				num = ghostInvincibleBuffs.get_Item(i).level;
			}
		}
		return num;
	}

	public DCombatBuffHitStrike FindHitStrikeAction(Vector3 hitFrom)
	{
		for (int num = hitStrikeBuffs.Count - 1; num >= 0; num--)
		{
			if (InAngleRange(hitStrikeBuffs.get_Item(num).range, hitFrom))
			{
				return hitStrikeBuffs.get_Item(num);
			}
		}
		return null;
	}

	public DCombatBuffHitStrikeBeforeHit FindHitStrikeBeforeHitAction(Vector3 hitFrom)
	{
		for (int num = hitStrikeBeforeHitBuffs.Count - 1; num >= 0; num--)
		{
			if (InAngleRange(hitStrikeBeforeHitBuffs.get_Item(num).range, hitFrom))
			{
				return hitStrikeBeforeHitBuffs.get_Item(num);
			}
		}
		return null;
	}

	public DCombatBuffAttackCombo FindAttackComboAction(Vector3 attackWith)
	{
		for (int num = attackComboBuffs.Count - 1; num >= 0; num--)
		{
			if (InAngleRange(attackComboBuffs.get_Item(num).range, attackWith))
			{
				return attackComboBuffs.get_Item(num);
			}
		}
		return null;
	}

	public bool InWeaken()
	{
		return weakenBuffs.Count > 0;
	}

	public bool InQTEScope(DCombater combater)
	{
		return true;
	}

	public int GetSuckHpRatio()
	{
		int num = 0;
		for (int i = 0; i < suckHpBuffs.Count; i++)
		{
			if (suckHpBuffs.get_Item(i).ratio > num)
			{
				num = suckHpBuffs.get_Item(i).ratio;
			}
		}
		return num;
	}

	public bool CanImmunizeBuff(int buffType, string buffAlias)
	{
		int num = 0;
		for (int i = 0; i < immuneBuffs.Count; i++)
		{
			num |= immuneBuffs.get_Item(i).Data.intParam[0];
		}
		if (((1 << buffType) & num) != 0)
		{
			return true;
		}
		for (int j = 0; j < newimmuneBuffs.Count; j++)
		{
			if (buffAlias.LineSpliteContain_or(newimmuneBuffs.get_Item(j).Data.stringParam[0]))
			{
				return true;
			}
		}
		return false;
	}

	public void ApplyLayer()
	{
		int num = 0;
		for (int i = 0; i < layerApplied.Count; i++)
		{
			if (layerApplied.get_Item(i) > num)
			{
				num = layerApplied.get_Item(i);
			}
		}
		if (num > 0 && _bindChar.ActiveModel != null)
		{
			Misc.SetLayer(_bindChar.ActiveModel.ListNodeNeedChangelayer, num);
		}
	}

	private void setFinalHp(long hp, DCombatBulletSkill sourceBullet, DCombatBuff sourceBuff, DCombater sourceCombater)
	{
		long hp2 = _hp;
		long num = hp;
		long maxHp = Self.MaxHp;
		hp = Misc.Clamp(hp, 0L, maxHp);
		if (hp == _hp)
		{
			return;
		}
		bool flag = false;
		bool flag2 = hp > _hp;
		for (int i = 0; i < lockHpBuffs.Count; i++)
		{
			if (lockHpBuffs.get_Item(i).lockType == 0)
			{
				flag = true;
			}
			else if (lockHpBuffs.get_Item(i).lockType == 1 && !flag2)
			{
				flag = true;
			}
			else if ((lockHpBuffs.get_Item(i).lockType == 2) & flag2)
			{
				flag = true;
			}
		}
		bool flag3 = false;
		long num2 = 0L;
		if (!flag2)
		{
			for (int j = 0; j < lockHpAtRatioBuffs.Count; j++)
			{
				DCombatBuffLockHpAtRatio dCombatBuffLockHpAtRatio = lockHpAtRatioBuffs.get_Item(j);
				if (dCombatBuffLockHpAtRatio.ValueHp > 0 && hp < dCombatBuffLockHpAtRatio.ValueHp)
				{
					hp = Math.Max(dCombatBuffLockHpAtRatio.ValueHp, hp);
				}
				if (dCombatBuffLockHpAtRatio.RatioHp > 0f && (float)hp < dCombatBuffLockHpAtRatio.RatioHp * (float)maxHp)
				{
					hp = Math.Max((long)((float)maxHp * dCombatBuffLockHpAtRatio.RatioHp), hp);
				}
				if (dCombatBuffLockHpAtRatio.needSetToCurrentHp)
				{
					num2 = _hp;
				}
			}
			if (num <= 0 && hp > 0)
			{
				flag3 = true;
			}
		}
		if (flag)
		{
			return;
		}
		if (flag3 && num2 > 0)
		{
			hp = num2;
		}
		if (hp2 != hp)
		{
			int damageType = 0;
			if (sourceBullet != null)
			{
				damageType = sourceBullet.BulletData.RealDamageType(sourceCombater);
			}
			Singleton<SignalManager>.Get().Find<Signal_Combat__HpChange>()?.Invoke(Self, hp2, hp, damageType);
		}
		_hp = hp;
		if (Self != null && Self.IsHoldUpCharacter && Self.BindChar != null && Self.BindChar.Data != null)
		{
			float num3 = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_HOLD_UP_HP_LOW_RATIO);
			if ((float)_hp <= (float)maxHp * num3)
			{
				_hp = (long)((float)maxHp * num3);
				Singleton<HoldUpManager>.Get().BeginHoldUpDialog(Self.BindChar.Data.ID);
			}
		}
		if (hp2 != hp)
		{
			Self.CheckSkillAux(9, sourceCombater, Self, new long[2] { hp2, _hp });
		}
		Self.CheckRpBall(hp2, _hp, (sourceCombater == Self) ? null : sourceCombater);
		if (hp2 > _hp)
		{
			int num4 = (int)(hp2 - _hp);
			if (sourceBullet != null && sourceBullet.Skill != null && sourceBullet.Skill.Data != null)
			{
				sourceCombater?.CheckSkillAux(39, sourceCombater, Self, new long[1] { sourceBullet.SkillActionId }, null, sourceBullet.Skill.Data.alias);
				if (!sourceBullet.Alias.LineSpliteContain_and("ElementReaction_attack"))
				{
					sourceCombater?.Analysis?.AddSkillDamage(sourceBullet.Skill.Data.alias, num4);
				}
			}
			if (sourceBullet != null)
			{
				sourceCombater?.CheckSkillAux(45, sourceCombater, Self, null, null, sourceBullet.Alias);
				if (sourceBullet.BulletData != null)
				{
					Self.CheckSkillAux(46, sourceCombater, Self, new long[1] { sourceBullet.BulletData.RealDamageType(sourceCombater) }, null, sourceBullet.Alias);
				}
				if (sourceBullet.Alias.LineSpliteContain_or("ElementReaction_attack;ElementState_attack_wind"))
				{
					sourceCombater?.Analysis?.AddReactionDamage(sourceBullet.BulletData.type, num4);
				}
			}
			if (sourceBuff != null && sourceCombater != null && Camp != sourceCombater.Camp)
			{
				sourceCombater.Analysis?.AddBuffDamage(sourceBuff.Data.ID, num4);
			}
			if (sourceCombater != null)
			{
				int sid = 0;
				if (sourceBullet?.Skill?.Data != null)
				{
					sid = sourceBullet.Skill.Data.ID;
				}
				Self.Analysis?.AddHurt(sourceCombater.BindChar?.Name, sid, num4);
			}
		}
		else if (hp2 < _hp)
		{
			if (sourceBullet != null && sourceBullet.Skill != null && sourceBullet.Skill.Data != null)
			{
				sourceCombater?.CheckSkillAux(40, sourceCombater, Self, new long[1] { sourceBullet.SkillActionId }, null, sourceBullet.Skill.Data.alias);
			}
			if (sourceBuff != null || sourceBullet != null)
			{
				int cure = (int)(_hp - hp2);
				sourceCombater?.Analysis?.Cure(cure);
				Self.Analysis?.BeCure(cure);
			}
		}
		if (flag3)
		{
			Self.CheckSkillAux(33, sourceCombater, Self);
		}
		if (_hp != 0L)
		{
			return;
		}
		Singleton<SignalManager>.Get().Find<Signal_Combat__CombaterDying>()?.Invoke(Self, sourceCombater);
		if (hp2 > 0 && sourceCombater != null)
		{
			sourceCombater.CheckSkillAux(20, sourceCombater, Self);
			if (sourceBullet != null)
			{
				sourceCombater.CheckSkillAux(18, sourceCombater, Self, null, null, sourceBullet.Alias);
				sourceCombater.CheckSkillAux(23, sourceCombater, Self, new long[1] { sourceBullet.SkillActionId }, null, sourceBullet.Skill?.Data?.alias);
			}
			if (sourceBuff != null && sourceBuff.Data != null)
			{
				sourceCombater.CheckSkillAux(19, sourceCombater, Self, null, null, sourceBuff.Data.buffAlias);
			}
		}
	}

	private bool InAngleRange(float angleRange, Vector3 relativePos)
	{
		Vector3 to = relativePos - Self.BindChar.Position;
		to.y = 0f;
		if (angleRange > 0f)
		{
			return angleRange / 2f >= Vector3.Angle(Self.BindChar.Rotation * Vector3.forward, to);
		}
		return 0f - angleRange / 2f >= Vector3.Angle(-(Self.BindChar.Rotation * Vector3.forward), to);
	}

	private bool CheckCollision(Character target, out Vector3 safeMove)
	{
		safeMove = Vector3.zero;
		float num = _bindChar.GetDistanceToCharacter(target, out var _) - (_bindChar.Data.collisionRange + target.Data.collisionRange);
		if (num < 0f)
		{
			Vector3 vector = target.Position - _bindChar.Position;
			vector.y = 0f;
			safeMove = vector.normalized * num;
			return true;
		}
		return false;
	}

	private bool CheckSearchRange(DCombater combater)
	{
		if ((!combater.Valid && !combater.Alive) || combater.BindChar.Trait.Check(TagEnum.Object))
		{
			return false;
		}
		Vector3 in_fanCenter = _bindChar.Position;
		Vector3 vector = _bindChar.Rotation * Vector3.forward;
		Vector2 in_fanAxis = new Vector2(vector.x, vector.z);
		Collider[] hitBodies = combater.BindChar.ActiveModel.HitBodies;
		if (hitBodies != null)
		{
			for (int i = 0; i < hitBodies.Length; i++)
			{
				Vector3 in_pointPos = hitBodies[i].ClosestPointOnBounds(_bindChar.Position);
				if (GLMisc.TestPointFanIntersection(ref in_fanCenter, ref in_fanAxis, _bindChar.Data.searchRange, _bindChar.Data.searchAngle, ref in_pointPos))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckSkillRange(DCombater combater, Collider col, Vector3 dir, float range, float angle, bool includeObject)
	{
		if (combater == null || col == null)
		{
			return false;
		}
		if ((!combater.Valid && !combater.Alive) || (!includeObject && combater.BindChar.Trait.Check(TagEnum.Object)))
		{
			return false;
		}
		Vector3 in_fanCenter = _bindChar.Position;
		Vector2 in_fanAxis = new Vector2(dir.x, dir.z);
		Vector3 in_pointPos = col.ClosestPointOnBounds(_bindChar.Position);
		if (GLMisc.TestPointFanIntersection(ref in_fanCenter, ref in_fanAxis, range, angle, ref in_pointPos))
		{
			return true;
		}
		return false;
	}

	public DCombater FindManualSkillTarget(List<DCombater> candidates, Vector3 dir, float range, float angle, float priorRange, float priorAngle, bool includeObject, out Collider col, bool considerBornDelay = false)
	{
		DCombater dCombater = null;
		col = null;
		if (candidates != null)
		{
			_dictTemp.Clear();
			for (int i = 0; i < candidates.Count; i++)
			{
				if (candidates.get_Item(i) == null || !(candidates.get_Item(i).BindChar != null) || candidates.get_Item(i).BindChar.Data == null || !(candidates.get_Item(i).BindChar.ActiveModel != null) || candidates.get_Item(i).BindChar.ActiveModel.HitBodies == null || (considerBornDelay && !candidates.get_Item(i).BindChar.IsBornDelayPass()) || candidates.get_Item(i).Cloaking || (!candidates.get_Item(i).BindChar.Trait.Check(TagEnum.Object) && !GLMisc.IsTwoCharacterHostile(candidates.get_Item(i).BindChar, BindChar, in_neutralAsHostile: false)))
				{
					continue;
				}
				for (int j = 0; j < candidates.get_Item(i).BindChar.ActiveModel.HitBodies.Length; j++)
				{
					Collider collider = candidates.get_Item(i).BindChar.ActiveModel.HitBodies[j];
					if (!(collider == null))
					{
						_dictTemp.Add(collider, candidates.get_Item(i));
					}
				}
			}
		}
		if (priorRange == 0f)
		{
			float num = float.MaxValue;
			foreach (Collider key in _dictTemp.Keys)
			{
				if (CheckSkillRange(_dictTemp.get_Item(key), key, dir, range, angle, includeObject))
				{
					bool flag = _dictTemp.get_Item(key).BindChar.Trait.Check(TagEnum.Object);
					float distanceToCollider = _bindChar.GetDistanceToCollider(key);
					if (distanceToCollider < num)
					{
						num = distanceToCollider;
						dCombater = _dictTemp.get_Item(key);
						col = key;
					}
				}
			}
		}
		else
		{
			if (MonoSingleton<WorldTargetInput>.Valid() && _bindChar != null)
			{
				float num2 = float.MaxValue;
				foreach (Collider key2 in _dictTemp.Keys)
				{
					if (CheckSkillRange(_dictTemp.get_Item(key2), key2, dir, priorRange, priorAngle, includeObject))
					{
						Vector3 vector = _bindChar.Rotation * Vector3.forward;
						Vector2 vector2 = new Vector2(vector.x, vector.z);
						Vector3 vector3 = key2.bounds.center - _bindChar.Position;
						Vector2 to = new Vector2(vector3.x, vector3.z);
						float num3 = Mathf.Abs(Vector2.SignedAngle(vector2, to));
						if (num3 < num2)
						{
							num2 = num3;
							dCombater = _dictTemp.get_Item(key2);
							col = key2;
						}
					}
				}
			}
			if (dCombater == null)
			{
				float num4 = float.MaxValue;
				foreach (Collider key3 in _dictTemp.Keys)
				{
					if (CheckSkillRange(_dictTemp.get_Item(key3), key3, dir, range, angle, includeObject))
					{
						bool flag2 = _dictTemp.get_Item(key3).BindChar.Trait.Check(TagEnum.Object);
						float distanceToCollider2 = _bindChar.GetDistanceToCollider(key3);
						if (distanceToCollider2 < num4)
						{
							num4 = distanceToCollider2;
							dCombater = _dictTemp.get_Item(key3);
							col = key3;
						}
					}
				}
			}
		}
		return dCombater;
	}

	public (List<DCombater> targets, List<Collider> hitbodys) FindManualSkillTargets(List<DCombater> candidates, Vector3 dir, float range, float angle, float priorRange, float priorAngle, bool includeObject, bool considerBornDelay = false)
	{
		List<DCombater> list = new List<DCombater>();
		List<Collider> list2 = new List<Collider>();
		if (candidates != null)
		{
			_dictTemp.Clear();
			for (int i = 0; i < candidates.Count; i++)
			{
				if (candidates.get_Item(i) == null || !(candidates.get_Item(i).BindChar != null) || !(candidates.get_Item(i).BindChar.ActiveModel != null) || candidates.get_Item(i).BindChar.ActiveModel.HitBodies == null)
				{
					continue;
				}
				for (int j = 0; j < candidates.get_Item(i).BindChar.ActiveModel.HitBodies.Length; j++)
				{
					Collider collider = candidates.get_Item(i).BindChar.ActiveModel.HitBodies[j];
					if (!(collider == null) && (!considerBornDelay || candidates.get_Item(i).BindChar.IsBornDelayPass()) && !candidates.get_Item(i).Cloaking && (candidates.get_Item(i).BindChar.Trait.Check(TagEnum.Object) || GLMisc.IsTwoCharacterHostile(candidates.get_Item(i).BindChar, BindChar, in_neutralAsHostile: false)))
					{
						_dictTemp.Add(collider, candidates.get_Item(i));
					}
				}
			}
		}
		if (priorRange == 0f)
		{
			foreach (Collider key in _dictTemp.Keys)
			{
				if (CheckSkillRange(_dictTemp.get_Item(key), key, dir, range, angle, includeObject))
				{
					list.Add(_dictTemp.get_Item(key));
					list2.Add(key);
				}
			}
		}
		else
		{
			if (MonoSingleton<WorldTargetInput>.Valid() && _bindChar != null)
			{
				foreach (Collider key2 in _dictTemp.Keys)
				{
					if (CheckSkillRange(_dictTemp.get_Item(key2), key2, dir, priorRange, priorAngle, includeObject))
					{
						list.Add(_dictTemp.get_Item(key2));
						list2.Add(key2);
					}
				}
			}
			if (list.Count <= 0)
			{
				foreach (Collider key3 in _dictTemp.Keys)
				{
					if (CheckSkillRange(_dictTemp.get_Item(key3), key3, dir, range, angle, includeObject))
					{
						list.Add(_dictTemp.get_Item(key3));
						list2.Add(key3);
					}
				}
			}
		}
		return (targets: list, hitbodys: list2);
	}

	public void _set_AISupportLongPress(string value)
	{
		AISupportLongPress = value;
	}

	public string _get_AISupportLongPress()
	{
		return AISupportLongPress;
	}

	public void _set_BornTimeSet(float value)
	{
		BornTimeSet = value;
	}

	public float _get_BornTimeSet()
	{
		return BornTimeSet;
	}

	public void BossRobot_changeDefaultAction(string param0)
	{
		if (!(_bindChar == null) && !(_bindChar.ActiveModel == null) && (!_bindChar.ActiveModel.InAction(param0) || !_bindChar.ActiveModel.InDefaultAction()))
		{
			_bindChar.ActiveModel.ChangeDefaultActionName(param0);
		}
	}

	public void BossRobot_changeHandCollider(bool param0)
	{
		bool flag = param0;
		if (_bindChar == null || _bindChar.ActiveModel.CachedTrans == null)
		{
			return;
		}
		if (_leftHandBC == null || _rightHandBC == null)
		{
			BoxCollider[] componentsInChildren = _bindChar.ActiveModel.CachedTrans.GetComponentsInChildren<BoxCollider>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].gameObject.name == _LEFT_COLLIDER_NODE_NAME)
				{
					_leftHandBC = componentsInChildren[i];
				}
				else if (componentsInChildren[i].gameObject.name == _RIGHT_COLLIDER_NODE_NAME)
				{
					_rightHandBC = componentsInChildren[i];
				}
			}
		}
		if (!(_leftHandBC == null) && !(_rightHandBC == null))
		{
			_leftHandBC.enabled = flag;
			_rightHandBC.enabled = !flag;
		}
	}

	public void BossRobot_lockDir()
	{
		if (_bindChar?.ActiveModel != null)
		{
			_bindChar.ActiveModel.RotateEnabled = false;
		}
	}

	public void BossRobot_lockPos()
	{
		if (_bindChar?.ActiveModel != null)
		{
			_bindChar.ActiveModel.MoveEnabled = false;
		}
	}

	public void Boss_talk(List<string> talk_string, List<Vector3> talk_time, bool dark_side)
	{
	}

	public void LogFloatValue(float in_Value)
	{
	}

	public void LogIntValue(int in_Value)
	{
	}

	public void LogStringValue(string in_Value)
	{
	}

	public void ActiveAnim(string param0)
	{
		_bindChar.ActiveModel.PlayAnimation(param0, loop: false, 0.3f);
	}

	public void Effect_play(string in_name, string in_bindPoint, bool in_followPos, bool in_followRot, float in_lifeTime, string in_alias)
	{
		if (!(BindChar == null) && !(BindChar.ActiveModel == null) && !in_name.IsNullOrEmpty() && !_effectsBehaviac.ContainsKey(in_name))
		{
			Transform bindPoint = BindChar.ActiveModel[in_bindPoint];
			CommonEffect value = Self.CreateEffect(ActionEvent_bullet.EFF_SRC_PATH + in_name, in_alias, bindPoint, in_followPos, in_followRot, DCombatDefine.EffectSource.AI, in_lifeTime);
			_effectsBehaviac.Add(in_name, value);
		}
	}

	public float GetCounterValue(string CounterKey, CounterParam ParamType)
	{
		return DoGetCounterValue(CounterKey, ParamType);
	}

	public float GetSelfAISupportDodgeCD()
	{
		DCombater self = Self;
		float result = 0f;
		if (self != null && !self.InvalidOrFail)
		{
			result = self.Data.AISupportDodgeCD;
		}
		return result;
	}

	public float GetSelfAIattackCD()
	{
		DCombater self = Self;
		float result = 0f;
		if (self != null && !self.InvalidOrFail)
		{
			result = self.Data.AIattackCD;
		}
		return result;
	}

	public int GetSelfIdxinListByAlias(string charAlias)
	{
		int result = -1;
		if (!charAlias.IsNullOrEmpty() && !Self.InvalidOrFail && Self.BindChar != null && Self.BindChar.Data != null && !Self.BindChar.Data.alias.IsNullOrEmpty() && Self.BindChar.Data.alias.LineSpliteContain_or(charAlias) && MonoSingleton<DungeonMonsterController>.Valid())
		{
			result = MonoSingleton<DungeonMonsterController>.Get().getCombaterIdxInListByAlias(charAlias, Self);
		}
		return result;
	}

	public float GetSelfAILoopCD()
	{
		DCombater self = Self;
		float result = 0f;
		if (self != null && !self.InvalidOrFail)
		{
			result = self.Data.AILoopCD;
		}
		return result;
	}

	public void FindTargetHasBuff(TargetType TargetType, bool include_neutral, string buffAlias, SearchTargetMode searchTargetMode, bool ignoreCloaking, bool is_selfInstigate, bool is_OwnerInstigate)
	{
		_candidates1.Clear();
		if (Self.BindChar == null || Self.InvalidOrFail)
		{
			return;
		}
		switch (TargetType)
		{
		case TargetType.Self:
		case TargetType.Ally:
			Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_bindChar, ref _candidates1);
			break;
		case TargetType.Player:
			Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Red, ref _candidates1);
			break;
		case TargetType.NPC:
		{
			List<DCombater> combaters = new List<DCombater>();
			Singleton<DCombatManager>.Get().GetAllCombaters(ref combaters);
			foreach (DCombater item in combaters)
			{
				if (item != null && !item.InvalidOrFail && item.Data.type == 8)
				{
					_candidates1.Add(item);
				}
			}
			break;
		}
		default:
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, include_neutral, ref _candidates1);
			break;
		}
		if (buffAlias.IsNullOrEmpty() || _candidates1.Count <= 0)
		{
			return;
		}
		if (searchTargetMode == SearchTargetMode.RandomList)
		{
			if (_randomTargetList.Count > 0 && _candidates1.ContainsList(_randomTargetList))
			{
				_randomTargetList.Clear();
			}
			for (int i = 0; i < _candidates1.Count; i++)
			{
				if (_candidates1.get_Item(i).Valid && _candidates1.get_Item(i).Alive && _candidates1.get_Item(i) != _searchTarget && !_randomTargetList.Contains(_candidates1.get_Item(i)) && (ignoreCloaking || !_candidates1.get_Item(i).Cloaking) && ((!is_selfInstigate && !is_OwnerInstigate && _candidates1.get_Item(i).HasBuffOfAlias(buffAlias)) || (is_selfInstigate && _candidates1.get_Item(i).HasBuffOfAlias(buffAlias, Self)) || (is_OwnerInstigate && this?.Self?.Owner != null && _candidates1.get_Item(i).HasBuffOfAlias(buffAlias, Self.Owner))))
				{
					SetSearchTarget(_candidates1.get_Item(i));
					_randomTargetList.Add(_candidates1.get_Item(i));
					break;
				}
			}
			return;
		}
		for (int j = 0; j < _candidates1.Count; j++)
		{
			if (_candidates1.get_Item(j).Valid && _candidates1.get_Item(j).Alive && (ignoreCloaking || !_candidates1.get_Item(j).Cloaking) && ((!is_selfInstigate && !is_OwnerInstigate && _candidates1.get_Item(j).HasBuffOfAlias(buffAlias)) || (is_selfInstigate && _candidates1.get_Item(j).HasBuffOfAlias(buffAlias, Self)) || (is_OwnerInstigate && this?.Self?.Owner != null && _candidates1.get_Item(j).HasBuffOfAlias(buffAlias, Self.Owner))))
			{
				SetSearchTarget(_candidates1.get_Item(j));
				_randomTargetList.Add(_candidates1.get_Item(j));
				break;
			}
		}
	}

	public void FindHostileTarget(bool include_neutral, bool is_coercion)
	{
		if (!is_coercion && IsCombaterValid(_searchTarget) && _searchTarget != Self.Owner && _searchTarget.Camp != Camp)
		{
			return;
		}
		_candidates1.Clear();
		_candidates2.Clear();
		Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, include_neutral, ref _candidates1);
		FindSearchTargets(_candidates1, _candidates2);
		float num = float.PositiveInfinity;
		DCombater searchTarget = null;
		for (int i = 0; i < _candidates2.Count; i++)
		{
			float distanceToCombater = Self.GetDistanceToCombater(_candidates2.get_Item(i), out var _);
			if (distanceToCombater < num)
			{
				num = distanceToCombater;
				searchTarget = _candidates2.get_Item(i);
			}
		}
		SetSearchTarget(searchTarget);
	}

	public void FindMarkTarget()
	{
		DCombater searchTarget = null;
		if (InManual && MonoSingleton<DCombatFramePlayer>.Valid() && MonoSingleton<DCombatFramePlayer>.Get().MarkTarget != null)
		{
			searchTarget = MonoSingleton<DCombatFramePlayer>.Get().MarkTarget;
			searchTarget = ((searchTarget.Hate >= 0) ? searchTarget : null);
		}
		SetSearchTarget(searchTarget);
	}

	public void FindPlayerTarget(int targetIdx)
	{
		if (IsCombaterValid(_searchTarget) && _searchTarget != Self.Owner)
		{
			return;
		}
		_candidates1.Clear();
		_candidates2.Clear();
		Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Red, ref _candidates1);
		FindSearchTargets(_candidates1, _candidates2);
		float num = float.PositiveInfinity;
		List<DCombater> list = new List<DCombater>();
		for (int i = 0; i < _candidates2.Count; i++)
		{
			float distanceToCombater = Self.GetDistanceToCombater(_candidates2.get_Item(i), out var _);
			if (distanceToCombater < num && _candidates2.get_Item(i).IsPlayer && _candidates2.get_Item(i).Valid && _candidates2.get_Item(i).Alive)
			{
				num = distanceToCombater;
				list.Add(_candidates2.get_Item(i));
			}
		}
		targetIdx = ((targetIdx >= 0) ? targetIdx : 0);
		targetIdx = ((list.Count > 0 && targetIdx < list.Count) ? targetIdx : (list.Count - 1));
		if (list != null && list.Count > 0 && list.get_Item(targetIdx) != null)
		{
			SetSearchTarget(list.get_Item(targetIdx));
		}
		else
		{
			SetSearchTarget(null);
		}
	}

	public void FindMiniHPTarget(bool include_neutral)
	{
		_candidates1.Clear();
		Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, include_neutral, ref _candidates1);
		float num = float.PositiveInfinity;
		DCombater searchTarget = null;
		for (int i = 0; i < _candidates1.Count; i++)
		{
			float num2 = (float)_candidates1.get_Item(i).Hp / (float)_candidates1.get_Item(i).MaxHp;
			if ((float)_candidates1.get_Item(i).Hp < num)
			{
				num = num2;
				searchTarget = _candidates1.get_Item(i);
			}
		}
		SetSearchTarget(searchTarget);
	}

	public void FindDesignatedCharacter(int character_id, bool include_neatral)
	{
		_candidates1.Clear();
		Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, include_neatral, ref _candidates1);
		DCombater searchTarget = null;
		for (int i = 0; i < _candidates1.Count; i++)
		{
			if (_candidates1.get_Item(i).BindChar.Data.ID == character_id)
			{
				searchTarget = _candidates1.get_Item(i);
				break;
			}
		}
		SetSearchTarget(searchTarget);
	}

	public void FindDesignatedGroupCharacter(string MonsterGroup)
	{
		_candidates1.Clear();
		Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, withNeutral: true, ref _candidates1);
		DCombater searchTarget = null;
		for (int i = 0; i < _candidates1.Count; i++)
		{
			if (_candidates1.get_Item(i).BindChar.GroupCode == MonsterGroup)
			{
				searchTarget = _candidates1.get_Item(i);
				break;
			}
		}
		SetSearchTarget(searchTarget);
	}

	public void FindMasterTarget(bool is_coercion)
	{
		SetSearchTarget(Self.Owner);
	}

	public bool RequestCreateCounter(string CounterKey, float CountLimitSet, float CountFix, float Counter, float CountStartTime, bool IsCover)
	{
		if (Self == null || !Self.Alive)
		{
			return false;
		}
		if (!_dictSkillCounter.ContainsKey(CounterKey) || (_dictSkillCounter.ContainsKey(CounterKey) & IsCover))
		{
			DoCreateCounter(CounterKey, CountLimitSet, CountFix, Counter, CountStartTime);
			return true;
		}
		return false;
	}

	public bool TryToCreateSkillCounter(int in_skillIdx, float in_skillCD, float in_distance)
	{
		if (_bindChar != null && Self != null && !Self.InvalidOrFail)
		{
			Skill[] selected = _bindChar.SkillSystem.Selected;
			if (selected != null && selected.Length != 0 && in_skillIdx >= 0 && in_skillIdx < selected.Length)
			{
				RequestCreateCounter(in_skillIdx.ToString(), in_skillCD, 0f, 0f, CurrentTime, IsCover: false);
				RequestCreateCounter(_skillRange_NamePrefix + in_skillIdx, in_distance, 0f, 0f, 0f, IsCover: false);
				SkillLength++;
				return true;
			}
		}
		return false;
	}

	public bool TryAutoAttack(int param0)
	{
		if (GetChoseSkillType(param0) == 10 && !Check_target_buff(0, 10503))
		{
			Debug.LogError("====== AI SUPPORT : 调用蓄力技能未能附加上跳转buff");
		}
		return AttackByAI(param0, DCombatDefine.SkillInvoke.AIPress);
	}

	public bool TryAutoAttacknpc(int in_skillIdx, bool is_buttonPress)
	{
		return AttackByAI(in_skillIdx, is_buttonPress ? DCombatDefine.SkillInvoke.AIPress : DCombatDefine.SkillInvoke.AIRelease);
	}

	public bool RequestInitPatrolByDungeonSettings()
	{
		if (!(BindChar == null) && !(BindChar.ActiveModel == null) && BindChar.DdgnExtrInfo != null && (BindChar.DdgnExtrInfo.ParamInts[1] != 0 || BindChar.DdgnExtrInfo.ParamInts[2] >= 1) && (BindChar.DdgnExtrInfo.ParamInts[1] != 1 || SceneMarkerList != null))
		{
			if (BindChar.DdgnExtrInfo.ParamInts[1] == 1)
			{
				List<string> sceneMarkerList = SceneMarkerList;
				if (sceneMarkerList != null && sceneMarkerList.Count < 1)
				{
					goto IL_00bf;
				}
			}
			if (_PatrolViewType != null && _PatrolViewType.Count >= 1)
			{
				bool result = false;
				float num = 3f;
				float in_maxSearchRange = Mathf.Max(num, BindChar.DdgnExtrInfo.ParamFloats[1]);
				if (BindChar.DdgnExtrInfo.ParamInts[1] == 0)
				{
					SetRandomPatrolPathNearby(num, in_maxSearchRange, 0, 360, BindChar.DdgnExtrInfo.ParamInts[2], in_loop: true);
				}
				else if (BindChar.DdgnExtrInfo.ParamInts[1] == 1)
				{
					SetPatrolPath(SceneMarkerList, param1: true);
				}
				List<Vector3> patrolPoints = _patrolPoints;
				if (patrolPoints != null && patrolPoints.Count > 1 && _dictSkillCounter.ContainsKey(AILoopCounter) && BindChar.DdgnExtrInfo.ParamFloats[0] > 0f)
				{
					AddPatrolViewBuffByDungeonSettings(_PatrolViewType, isBuffGroup: false);
					DoSetCounterValue(AILoopCounter, CounterParam.CountLimitSet, BindChar.DdgnExtrInfo.ParamFloats[0]);
					result = true;
				}
				return result;
			}
		}
		goto IL_00bf;
		IL_00bf:
		return false;
	}

	public bool TrytoFollowOwnerEffectBind(string EffectAlias, string BindPoint, float posSmooth)
	{
		if (Self != null && Self.Owner != null && BindChar != null && BindChar.ActiveModel != null)
		{
			CommonEffect effectOfAliasOnMe = Self.Owner.GetEffectOfAliasOnMe(EffectAlias);
			if (effectOfAliasOnMe != null)
			{
				Transform[] componentsInChildren = effectOfAliasOnMe.GetComponentsInChildren<Transform>(includeInactive: false);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i].gameObject.name == BindPoint)
					{
						FollowTransform followTransform = BindChar.ActiveModel.gameObject.SafeAddComponent<FollowTransform>();
						if (followTransform != null)
						{
							FollowTransform.Follow(followTransform.transform, componentsInChildren[i], posSmooth);
						}
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool TrytoFollowOwnerBind(string BindPoint, float posSmooth)
	{
		if (Self != null && BindChar != null && BindChar.ActiveModel != null && Self.Owner != null && Self.Owner.BindChar != null && Self.Owner.BindChar.ActiveModel != null)
		{
			FollowTransform followTransform = BindChar.ActiveModel.gameObject.SafeAddComponent<FollowTransform>();
			if (followTransform != null)
			{
				Transform transform = Self.Owner.BindChar.ActiveModel[BindPoint];
				if (transform != null)
				{
					FollowTransform.Follow(followTransform.transform, transform, posSmooth);
					return true;
				}
			}
		}
		return false;
	}

	public bool TryToGetMarkerListInChildren(string SceneObject, bool IsOverWrite)
	{
		if (SceneObject.IsNullOrEmpty())
		{
			return false;
		}
		if (SceneMarkerList == null)
		{
			SceneMarkerList = new List<string>();
		}
		bool result = false;
		if ((MonoSingleton<WorldSceneMgr>.Valid() && SceneMarkerList.Count == 0) || ((MonoSingleton<WorldSceneMgr>.Valid() && SceneMarkerList.Count > 0) & IsOverWrite))
		{
			WorldMarkerArray currentWorldMarkerArray = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray;
			SceneMarkerList.Clear();
			if (currentWorldMarkerArray != null)
			{
				string[] allKey = currentWorldMarkerArray.GetAllKey();
				if (allKey != null && allKey.Length >= 1)
				{
					foreach (string text in allKey)
					{
						WorldMarker worldMarker = currentWorldMarkerArray[text];
						if (worldMarker != null && worldMarker.transform.parent != null && worldMarker.transform.parent.gameObject.name == SceneObject)
						{
							SceneMarkerList.Add(text);
						}
					}
				}
			}
			if (SceneMarkerList != null && SceneMarkerList.Count > 0)
			{
				result = true;
			}
		}
		return result;
	}

	public bool TryToApplyCharGroupListByAlias(string charAlias, int numLimit, bool isStackMode)
	{
		if (!Self.InvalidOrFail && !charAlias.IsNullOrEmpty() && Self.BindChar != null && Self.BindChar.Data != null && !Self.BindChar.Data.alias.IsNullOrEmpty() && Self.BindChar.Data.alias.LineSpliteContain_or(charAlias))
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat_ApplyCharGroupList_request>()?.Invoke(charAlias, numLimit, isStackMode, Self);
			return !IsSelfShouldLeaveByAlias(charAlias, numLimit);
		}
		return false;
	}

	public bool TryToChaseTarget()
	{
		if (IsRunTo == 0)
		{
			IsRunTo = 1;
			return true;
		}
		return false;
	}

	public bool TryToStartComboFlow(string comboFlowName, bool ignoreInCombo)
	{
		if (_policyCombos.Find((PolicyCombo x) => x.name == comboFlowName) == null)
		{
			return false;
		}
		if (ignoreInCombo)
		{
			_interruptCombo = comboFlowName;
		}
		else
		{
			_waitInterruptCombo = comboFlowName;
		}
		return true;
	}

	public bool TryToStartOrderFlow()
	{
		return IsOrderFlow = !IsOrderFlow;
	}

	public bool TryToSwitchHerdStruggle(bool SwitchON)
	{
		string text = "HerdStruggle_" + GetGenParamIdx(0);
		float counter = (SwitchON ? 1 : 0);
		bool result = false;
		if (!_dictSkillCounter.ContainsKey(text))
		{
			CreateCounter(text, 0f, 0f, counter, 0f);
		}
		if ((GetCounterValue(text, CounterParam.Counter) == 0f) & SwitchON)
		{
			SetCounterValue(text, CounterParam.Counter, 1f);
			result = true;
		}
		else if (GetCounterValue(text, CounterParam.Counter) == 1f && !SwitchON)
		{
			SetCounterValue(text, CounterParam.Counter, 0f);
			result = true;
		}
		return result;
	}

	public bool RequestInFight()
	{
		Self.InFighting = true;
		return true;
	}

	public bool TryMoveToGuideMarker(AISmoothType AISmoothType, float inDistance)
	{
		bool result = false;
		if (WorldGuideMarker.Current != null && IsCombaterValid(Self))
		{
			Vector3 position = WorldGuideMarker.Current.CachedTrans.position;
			if ((_bindChar.Position - position).magnitude > inDistance)
			{
				GLMisc.FindNavCorner(_bindChar.Position, position, (Vector3[] corners, bool value) =>
				{
					Self.RequestMove(corners, withRunAction: true, SmoothTypeTranslate(AISmoothType), manual: false);
				});
				result = true;
			}
		}
		return result;
	}

	public bool TryToPatrolMove(bool is_Run, bool is_FindFarthestPoint, string in_PatrolCDCounter)
	{
		if (_patrolPoints != null)
		{
			if (!_inPatrol)
			{
				_inPatrol = true;
			}
			if (!_canPatrolToNextPoint && !in_PatrolCDCounter.IsNullOrEmpty() && _dictSkillCounter.ContainsKey(in_PatrolCDCounter))
			{
				if (_patrolPointsInMoveTo == null)
				{
					UpdateAICounter(in_PatrolCDCounter, AICounterUpdateType.SetCounterOverLimitrWithStartTimeUpdate);
					_canPatrolToNextPoint = true;
				}
				else
				{
					List<Vector3> patrolPointsInMoveTo = _patrolPointsInMoveTo;
					if (patrolPointsInMoveTo != null && patrolPointsInMoveTo.Count >= 0 && GetCounterValue(in_PatrolCDCounter, CounterParam.Counter) > 0f)
					{
						UpdateAICounter(in_PatrolCDCounter, AICounterUpdateType.ClearCounterWithStartTimeUpdate);
						_canPatrolToNextPoint = true;
					}
				}
			}
			else if (in_PatrolCDCounter.IsNullOrEmpty())
			{
				_canPatrolToNextPoint = true;
			}
			if (_patrolPointsInMoveTo == null || (_patrolPointsInMoveTo.Count < 1 && _patrolLoop))
			{
				_patrolPointsInMoveTo = new List<Vector3>(_patrolPoints);
				_patrolPointTarget = _bindChar.Position;
			}
			Vector3 vector = _bindChar.Position - _patrolPointTarget;
			vector.y = 0f;
			if (in_PatrolCDCounter.IsNullOrEmpty() || (!in_PatrolCDCounter.IsNullOrEmpty() && _dictSkillCounter.ContainsKey(in_PatrolCDCounter) && GetCounterValue(in_PatrolCDCounter, CounterParam.Counter) > GetCounterValue(in_PatrolCDCounter, CounterParam.CountLimitSet)))
			{
				if (vector.magnitude < 0.4f)
				{
					List<Vector3> patrolPointsInMoveTo2 = _patrolPointsInMoveTo;
					if (patrolPointsInMoveTo2 != null && patrolPointsInMoveTo2.Count > 0 && _canPatrolToNextPoint)
					{
						Vector3 vector2 = _patrolPointsInMoveTo.get_Item(0);
						float num = 0f;
						if (is_FindFarthestPoint)
						{
							for (int i = 0; i < _patrolPointsInMoveTo.Count; i++)
							{
								if (Vector3.Distance(_patrolPointTarget, _patrolPointsInMoveTo.get_Item(i)) > num)
								{
									vector2 = _patrolPointsInMoveTo.get_Item(i);
									num = Vector3.Distance(_patrolPointTarget, vector2);
								}
							}
						}
						_patrolPointTarget = vector2;
						_canPatrolToNextPoint = false;
						Vector3 vector3 = _bindChar.Position - _patrolPointTarget;
						vector3.y = 0f;
						if (vector3.magnitude < 0.4f)
						{
							_patrolPointsInMoveTo.Remove(vector2);
						}
					}
				}
				GLMisc.FindNavCorner(_bindChar.Position, _patrolPointTarget, (Vector3[] corners, bool value) =>
				{
					Self.RequestMove(corners, is_Run, value ? SmoothType.Immediate : SmoothType.Faster, manual: false);
				});
				return true;
			}
			if (vector.magnitude.AlmostZero())
			{
				Self.RequestStop();
			}
		}
		return false;
	}

	public bool RequestUnfoldATField()
	{
		if (!Self.InvalidOrFail)
		{
			AddBuffGroup(2, 0f);
			return RequestInFight();
		}
		return false;
	}

	public bool ApplyToStartCurPolicyCombo(int in_PolicyIdx, int in_comboIdx, bool ignoreInCombo)
	{
		in_PolicyIdx = Math.Max(0, in_PolicyIdx);
		in_comboIdx = Math.Max(0, in_comboIdx);
		Stage curStage = GetCurStage();
		if (curStage == null || curStage.curPolicy == null || curStage.curPolicy.combos == null || in_PolicyIdx >= curStage.curPolicy.combos.Count || in_comboIdx >= curStage.curPolicy.combos.get_Item(curStage.curPolicy.idx).Count)
		{
			return false;
		}
		List<PolicyCombo> list = curStage.curPolicy.combos.get_Item(in_PolicyIdx);
		if (list == null)
		{
			return false;
		}
		curStage.curPolicy.idx2 = in_comboIdx;
		TryToStartComboFlow(list.get_Item(in_comboIdx).name, ignoreInCombo);
		return true;
	}

	public int GetNumberOfRoleType(int param0)
	{
		return Singleton<DCombatManager>.Get().GetCharacterCountByID(param0);
	}

	public int GetNumberOfAlias(string in_alias)
	{
		return Singleton<DCombatManager>.Get().GetCharacterCountByAlias(in_alias);
	}

	public int GetNumOfTargetType(TargetType TargetType, CharacterCamp TargetCamp, bool IncludeNeutral)
	{
		int num = 0;
		int num2 = 0;
		_candidates1.Clear();
		_candidates2.Clear();
		if (Self != null && !Self.InvalidOrFail)
		{
			switch (TargetType)
			{
			case TargetType.Self:
				num = 1;
				break;
			case TargetType.Target:
				Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, IncludeNeutral, ref _candidates1);
				FindSearchTargets(_candidates1, _candidates2);
				num = _candidates2.Count;
				break;
			case TargetType.Player:
			{
				Singleton<DCombatManager>.Get().GetAllCombaters(ref _candidates1);
				for (int j = 0; j < _candidates1.Count; j++)
				{
					if (_candidates1.get_Item(j) != null && !_candidates1.get_Item(j).InvalidOrFail && _candidates1.get_Item(j).IsPlayer)
					{
						if (TargetCamp == CharacterCamp.Neutral)
						{
							num2++;
						}
						if (TargetCamp == CharacterCamp.Red && _candidates1.get_Item(j).Camp == Camp.Red)
						{
							num++;
						}
						else if (TargetCamp == CharacterCamp.Blue && _candidates1.get_Item(j).Camp == Camp.Blue)
						{
							num++;
						}
						else if (TargetCamp == CharacterCamp.Neutral && _candidates1.get_Item(j).Camp == Camp.Neutral)
						{
							num++;
						}
					}
				}
				if (((TargetCamp == CharacterCamp.Red) & IncludeNeutral) || ((TargetCamp == CharacterCamp.Blue) & IncludeNeutral))
				{
					num += num2;
				}
				break;
			}
			case TargetType.NPC:
			{
				Singleton<DCombatManager>.Get().GetAllCombaters(ref _candidates1);
				for (int i = 0; i < _candidates1.Count; i++)
				{
					if (_candidates1.get_Item(i) != null && !_candidates1.get_Item(i).InvalidOrFail && _candidates1.get_Item(i).Data.type == 8)
					{
						if (TargetCamp == CharacterCamp.Neutral)
						{
							num2++;
						}
						if (TargetCamp == CharacterCamp.Red && _candidates1.get_Item(i).Camp == Camp.Red)
						{
							num++;
						}
						else if (TargetCamp == CharacterCamp.Blue && _candidates1.get_Item(i).Camp == Camp.Blue)
						{
							num++;
						}
						else if (TargetCamp == CharacterCamp.Neutral && _candidates1.get_Item(i).Camp == Camp.Neutral)
						{
							num++;
						}
					}
				}
				if (((TargetCamp == CharacterCamp.Red) & IncludeNeutral) || ((TargetCamp == CharacterCamp.Blue) & IncludeNeutral))
				{
					num += num2;
				}
				break;
			}
			case TargetType.Ally:
				Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_bindChar, ref _candidates1);
				num = _candidates1.Count;
				break;
			case TargetType.Hostile:
				Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, IncludeNeutral, ref _candidates1);
				num = _candidates1.Count;
				break;
			}
		}
		return num;
	}

	public int getGroupMonsterNum(string in_GroupName, bool is_ExceptSelf)
	{
		int num = Singleton<DCombatManager>.Get().GetCharacterCountByGroupCode(in_GroupName);
		if ((is_ExceptSelf && in_GroupName != null && in_GroupName == GetSelfGroupCode()) || (in_GroupName.IsNullOrEmpty() && MonoSingleton<VGMain>.Get().InDevPlay))
		{
			num--;
		}
		return num;
	}

	public int GetSelfAideNum()
	{
		List<DCombater> combaters = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidCombatersByOwner(Self, ref combaters);
		return combaters.Count;
	}

	public void BornSettings(string fileNameWatchOn, int dustConfigSet, float bornTimeSet, int bornArmorBuff)
	{
		DCombater self = Self;
		if (self == null)
		{
			return;
		}
		if (!fileNameWatchOn.IsNullOrEmpty())
		{
			FileNameWatchOn = fileNameWatchOn;
			WatchOnNumRandom = RandomNum(3);
		}
		SelfGroupName = GetSelfGroupCode();
		int groupMonsterNum = getGroupMonsterNum(SelfGroupName, is_ExceptSelf: true);
		InitAILoopCost = ((InitAILoopCost > 0f) ? InitAILoopCost : 1f);
		InitAILoopCost = (float)groupMonsterNum * InitAILoopCost;
		string in_str = "";
		int num = 0;
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			bool flag = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.subType == 14;
			if (!flag)
			{
				in_str = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.dungeonDamageResist;
			}
			else if (flag && Singleton<RogueManager>.Valid() && Singleton<RogueManager>.Get().GetGameData_Rogue() != null && Singleton<RogueManager>.Get().GetGameData_Rogue().DungeonDamageResist != null)
			{
				in_str = Singleton<RogueManager>.Get().GetGameData_Rogue().DungeonDamageResist;
			}
		}
		if (!in_str.IsNullOrEmpty() && MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonMonsterController>.Valid())
		{
			num = MonoSingleton<DungeonMonsterController>.Get().GetDungeonResistCountAchieve();
		}
		if (num > 0 && num <= dungeonWeakBuffGroup.Length)
		{
			self.Core.AddBuffGroup(dungeonWeakBuffGroup[num - 1], 0f);
		}
		if (dustConfigSet > 0)
		{
			DustConfigSet = dustConfigSet;
		}
		CurrentTime = GetNowTime();
		bornTimeSet = ((bornTimeSet > 0f) ? bornTimeSet : BindChar.ActiveModelData.bornDelay.ToFloat10000());
		if (bornTimeSet > 0f)
		{
			BornTimeSet = bornTimeSet;
			GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(bornArmorBuff);
			if (data != null && data.type == 4)
			{
				self.CreateBuff(bornArmorBuff, BornTimeSet, Self.SnapshotCombatContext());
			}
		}
	}

	public void CreateCounter(string CounterKey, float CountLimitSet, float CountFix, float Counter, float CountStartTime)
	{
		DoCreateCounter(CounterKey, CountLimitSet, CountFix, Counter, CountStartTime);
	}

	public int CreateRandomList(string randomListName, int idexCount, bool isCoverSave)
	{
		int num = 0;
		int[] array = new int[idexCount];
		for (int i = 0; i < idexCount; i++)
		{
			array[i] = i;
		}
		if (randomListName.IsNullOrEmpty() || idexCount <= 1)
		{
			return 0;
		}
		if ((isCoverSave && _randomList.ContainsKey(randomListName)) || (_randomList.ContainsKey(randomListName) && (int)_randomList.get_Item(randomListName).GetValue(_randomList.get_Item(randomListName).Length - 1) < 0))
		{
			_randomList.Remove(randomListName);
		}
		if (!_randomList.ContainsKey(randomListName))
		{
			array = Misc.Shuffle(array);
			_randomList.Add(randomListName, array);
		}
		array = _randomList.get_Item(randomListName);
		for (int j = 0; j < array.Length; j++)
		{
			num = array[j];
			if (num >= 0)
			{
				_randomList.get_Item(randomListName)[j] = -1;
				break;
			}
		}
		return num;
	}

	public void PrintfGenParam()
	{
	}

	public void CombatLogCounter(string in_counterName)
	{
		if (this?.Self != null && this?.BindChar?.Data != null && !in_counterName.IsNullOrEmpty() && _dictSkillCounter.ContainsKey(in_counterName))
		{
			_dictSkillCounter.get_Item(in_counterName).ToString();
		}
	}

	public EBTStatus wait_time(float time)
	{
		if (_nextWaitTime == 0f)
		{
			_nextWaitTime = _existTime + time;
		}
		if (_existTime >= _nextWaitTime)
		{
			_nextWaitTime = 0f;
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_RUNNING;
	}

	public bool AISupportTryToInvokeMateSwitchWithOugiReady()
	{
		bool result = false;
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
			if (combater == null)
			{
				return result;
			}
			if ((combater != null && combater.State == DCombatDefine.State.Attack && combater.CurState is DCombaterStateAttack { AttackType: 5 }) || (combater != null && combater.State == DCombatDefine.State.Attack && combater.CurState is DCombaterStateAttack { AttackType: 4 }))
			{
				return result;
			}
			DCombatTeam team = combater.Team;
			if (team != null)
			{
				for (int i = 1; i <= 2; i++)
				{
					DCombater combaterInQueue = team.GetCombaterInQueue(i);
					if (combaterInQueue == null || !(combaterInQueue.BindChar != null) || combaterInQueue.InManual || !combaterInQueue.Alive)
					{
						continue;
					}
					Skill selectSkillByKey = combaterInQueue.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RT, combaterInQueue);
					if (combaterInQueue.CanUseExecuteStageSkill_skillState(selectSkillByKey) && combater.CanUseExecuteStageSkill_skillRange(selectSkillByKey))
					{
						Skill selectSkillByKey2 = combaterInQueue.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RS, combaterInQueue);
						if (selectSkillByKey2 != null && combaterInQueue.CheckSkillState(selectSkillByKey2.EntryAction))
						{
							combater.RequestSwitch(combater.Team.ID, i);
							result = true;
							SSReport.ssReportDungeon.switchCount_auto++;
						}
					}
				}
			}
		}
		return result;
	}

	public bool AISupportTryToInvokeMateSwitchSkill()
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
			if (combater != null)
			{
				DCombatTeam team = combater.Team;
				if (team != null)
				{
					Singleton<DCombatManager>.Get().ManualSwitchNext(team.ID);
				}
			}
		}
		return false;
	}

	public void SetAISupportSkillLauncher(List<string> chooseSkillIdx)
	{
		if (chooseSkillIdx.Count <= 0 || _bindChar == null)
		{
			return;
		}
		Skill[] selected = _bindChar.SkillSystem.Selected;
		if (selected == null || selected.Length < 1)
		{
			return;
		}
		for (int i = 0; i < chooseSkillIdx.Count; i++)
		{
			int num = -1;
			List<string> list = chooseSkillIdx.get_Item(i).ParseCommonStrFromStr_cache();
			if (list == null || list.Count < 1 || list.get_Item(0).IsNullOrEmpty())
			{
				break;
			}
			if (int.TryParse(list.get_Item(0), out var result))
			{
				num = result;
			}
			else
			{
				for (int j = 0; j < selected.Length; j++)
				{
					if (selected[j].Data.alias.LineSpliteContain_and(list.get_Item(0)))
					{
						num = j;
						break;
					}
				}
			}
			if (num >= 0)
			{
				AISupportSkillChoose.Add(new AISupportSkillSelected(num, selected[num].Data.type, selected[num].Data.alias, TryParseStringToFloat(list.get_Item(1))));
			}
		}
	}

	public float GetAISupportSkillChoseDistance(int in_skillNum, string in_skillAlias)
	{
		in_skillNum = ((in_skillNum > 0) ? in_skillNum : 0);
		float result = 0f;
		AISupportSkillSelected aISupportSkillSelected = getAISupportSkillSelected(in_skillNum, in_skillAlias);
		if (aISupportSkillSelected != null)
		{
			result = aISupportSkillSelected.skillDistance;
		}
		return result;
	}

	public int GetAISupportSkillNum()
	{
		if (AISupportSkillChoose != null && AISupportSkillChoose.Count > 0)
		{
			return AISupportSkillChoose.Count;
		}
		return 0;
	}

	public int GetAISupportSkillChose(int in_skillNum, string in_skillAlias)
	{
		in_skillNum = ((in_skillNum >= 0) ? in_skillNum : 0);
		int result = 1;
		AISupportSkillSelected aISupportSkillSelected = getAISupportSkillSelected(in_skillNum, in_skillAlias);
		if (aISupportSkillSelected != null)
		{
			result = aISupportSkillSelected.skillIdx;
		}
		return result;
	}

	public bool CheckAISupportSelectSkillAllowed(int in_skillIdx, string in_skillAlias)
	{
		bool result = false;
		int num = -1;
		if (_bindChar == null || Self.InvalidOrFail)
		{
			return result;
		}
		AISupportSkillSelected aISupportSkillSelected = getAISupportSkillSelected(in_skillIdx, in_skillAlias);
		if (aISupportSkillSelected != null)
		{
			num = aISupportSkillSelected.skillType;
		}
		if (in_skillAlias.Equals("SwitchSkill"))
		{
			num = 4;
		}
		switch (num)
		{
		case 2:
			result = Singleton<GameSettingManager>.Get().AutoMiss;
			break;
		case 4:
			result = IsSelfValidPlayerRole() && InManual && Singleton<GameSettingManager>.Get().AutoEntrance;
			break;
		case 5:
			result = !IsSelfValidPlayerRole() || Singleton<GameSettingManager>.Get().AutoOugi;
			break;
		case 0:
			result = !IsSelfValidPlayerRole() || Singleton<GameSettingManager>.Get().AutoSpecial;
			break;
		case 10:
			result = !IsSelfValidPlayerRole() || Singleton<GameSettingManager>.Get().AutoCast;
			break;
		}
		return result;
	}

	public bool AISupportCheckSkillState(int in_skillIdx, string in_skillAlias)
	{
		bool result = false;
		if (_bindChar == null || Self.InvalidOrFail)
		{
			return result;
		}
		AISupportSkillSelected aISupportSkillSelected = getAISupportSkillSelected(in_skillIdx, in_skillAlias);
		if (aISupportSkillSelected != null)
		{
			result = IsSkillCDOk(aISupportSkillSelected.skillIdx);
		}
		return result;
	}

	public bool CheckAISupportSelfHasMaxSlp()
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
			if (combater != null)
			{
				DCombatTeam team = combater.Team;
				if (team != null)
				{
					for (int i = 1; i <= 2; i++)
					{
						if (combater.CanSwitch(i) < 0)
						{
							continue;
						}
						DCombater combaterInQueue = team.GetCombaterInQueue(i);
						if (combaterInQueue != null && combaterInQueue.BindChar != null && !combaterInQueue.InManual)
						{
							Skill selectSkillByKey = combaterInQueue.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RT, combaterInQueue);
							if (combaterInQueue.CheckSlp(combaterInQueue.GetCombatSkill(selectSkillByKey), combater) && combater.CanUseExecuteStageSkill_skillRange(selectSkillByKey))
							{
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	public bool CheckAISupportHasTeamMateWithMaxSlp()
	{
		int num = 0;
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
			if (combater != null)
			{
				DCombatTeam team = combater.Team;
				if (team != null)
				{
					for (int i = 1; i <= 2; i++)
					{
						if (combater.CanSwitch(i) < 0)
						{
							continue;
						}
						DCombater combaterInQueue = team.GetCombaterInQueue(i);
						if (combaterInQueue != null && combaterInQueue.BindChar != null && !combaterInQueue.InManual)
						{
							Skill selectSkillByKey = combaterInQueue.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RT, combaterInQueue);
							if (combaterInQueue.CheckSlp(combaterInQueue.GetCombatSkill(selectSkillByKey), combater) && combater.CanUseExecuteStageSkill_skillRange(selectSkillByKey))
							{
								num++;
							}
						}
					}
				}
			}
		}
		return num > 0;
	}

	public bool CheckAISupportHasTeamMateWithOugiReady()
	{
		int num = 0;
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
			if (combater != null)
			{
				DCombatTeam team = combater.Team;
				if (team != null)
				{
					for (int i = 1; i <= 2; i++)
					{
						DCombater combaterInQueue = team.GetCombaterInQueue(i);
						if (combaterInQueue != null && combaterInQueue.BindChar != null && !combaterInQueue.InManual && combaterInQueue.Alive)
						{
							Skill selectSkillByKey = combaterInQueue.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.RS, combaterInQueue);
							if (selectSkillByKey != null && combaterInQueue.CheckSkillState(selectSkillByKey.EntryAction))
							{
								num++;
							}
						}
					}
				}
			}
		}
		return num > 0;
	}

	public void AddBuffToAlly(int BuffId, float BuffTime, bool IsBuffGroup)
	{
		_candidates1.Clear();
		Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_bindChar, ref _candidates1);
		for (int i = 0; i < _candidates1.Count; i++)
		{
			if (IsBuffGroup)
			{
				_candidates1.get_Item(i).CreateBuffGroup(BuffId, BuffTime, Self.SnapshotCombatContext());
			}
			else
			{
				_candidates1.get_Item(i).CreateBuff(BuffId, BuffTime, Self.SnapshotCombatContext());
			}
		}
	}

	public void AddBuffToMonsterGroup(int in_buffID, float in_buffLife, bool isBuffGroup, string in_groupCode)
	{
		DCombater dC = getDC(TargetType.Self);
		if (in_groupCode.IsNullOrEmpty() || dC == null || dC.BindChar == null || dC.InvalidOrFail)
		{
			return;
		}
		_candidates1.Clear();
		Singleton<DCombatManager>.Get().GetAllCombaters(ref _candidates1);
		for (int i = 0; i < _candidates1.Count; i++)
		{
			if (_candidates1.get_Item(i).BindChar?.GroupCode == in_groupCode)
			{
				if (isBuffGroup)
				{
					_candidates1.get_Item(i).CreateBuffGroup(in_buffID, in_buffLife, Self.SnapshotCombatContext());
				}
				else
				{
					_candidates1.get_Item(i).CreateBuff(in_buffID, in_buffLife, Self.SnapshotCombatContext());
				}
			}
		}
	}

	public void AddBuff(int param0, float param1)
	{
		Self.CreateBuff(param0, param1, Self.SnapshotCombatContext());
	}

	public void AddBuffGroup(int BuffGroupID, float LifeTime)
	{
		Self.CreateBuffGroup(BuffGroupID, LifeTime, Self.SnapshotCombatContext());
	}

	public void AddExtraBlueBuffGroup(float in_buffLife, string in_buffGroupAlias)
	{
		DCombater self = Self;
		if (self == null || self.BindChar == null || self.InvalidOrFail)
		{
			return;
		}
		List<int> extraBlueBuffGroupIds = Singleton<DCombatManager>.Get().ExtraBlueBuffGroupIds;
		if (extraBlueBuffGroupIds == null || extraBlueBuffGroupIds.Count < 1)
		{
			return;
		}
		GameData_BuffGroup gameData_BuffGroup = null;
		for (int i = 0; i < extraBlueBuffGroupIds.Count; i++)
		{
			int id = Math.Abs(extraBlueBuffGroupIds.get_Item(i));
			gameData_BuffGroup = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(id);
			if ((gameData_BuffGroup != null && in_buffGroupAlias.IsNullOrEmpty()) || (gameData_BuffGroup != null && gameData_BuffGroup.buffGroupAlias.LineSpliteContain_and(in_buffGroupAlias)))
			{
				self.CreateBuffGroup(extraBlueBuffGroupIds.get_Item(i), in_buffLife, Self.SnapshotCombatContext());
			}
		}
	}

	public void InitAliasCounterByStageState(string in_CounterName)
	{
		if (!in_CounterName.IsNullOrEmpty() && _dictSkillCounter.ContainsKey(in_CounterName) && Self?.BindChar?.DdgnExtrInfo != null)
		{
			Character bindChar = BindChar;
			if ((object)bindChar != null && bindChar.DdgnExtrInfo?.StageState == 2)
			{
				DoUpdateAICounter(in_CounterName, AICounterUpdateType.ConsumeCounter, CurrentTime);
			}
			else
			{
				DoUpdateAICounter(in_CounterName, AICounterUpdateType.SetCounterOverLimitrWithStartTimeUpdate, CurrentTime);
			}
		}
	}

	public void FindThreatenedTarget(bool include_neutral, int target_number)
	{
		FindThreatTarget(include_neutral, target_number);
	}

	public void AddAuraBuffGroupByCharAlias()
	{
		List<BuffCharAliasPaire> auraResistance = _auraResistance;
		if (auraResistance != null && auraResistance.Count > 0)
		{
			AddBuffByCharAlias(TargetType.Self, _auraResistance, isBuffGroup: true);
		}
	}

	public void AddTriggerAuxByCharAlias()
	{
		List<BuffCharAliasPaire> mechanismAux = _mechanismAux;
		if (mechanismAux != null && mechanismAux.Count > 0)
		{
			AddBuffByCharAlias(TargetType.Self, _mechanismAux, isBuffGroup: false);
		}
	}

	public void AddIndividualsBuffByCharAlias()
	{
		List<BuffCharAliasPaire> individualsBonus = _IndividualsBonus;
		if (individualsBonus != null && individualsBonus.Count > 0)
		{
			AddBuffByCharAlias(TargetType.Self, _IndividualsBonus, isBuffGroup: false);
		}
	}

	public void UpdateAICounter(string CounterName, AICounterUpdateType CounterUpdateType)
	{
		if (CheckSkillIdxActive(SkillChose) && !CounterName.IsNullOrEmpty() && _dictSkillCounter.ContainsKey(CounterName) && GetCounterValue(CounterName, CounterParam.Counter) == 0f && CounterUpdateType == AICounterUpdateType.UpdateDeltaTime && (CounterName.Equals(SkillChose.ToString()) || CounterName.Equals(AILoopCounter) || CounterName.Equals(AtkCDCounter) || CounterName.Equals(AttAllowedWaitCounter)))
		{
			CounterUpdateType = AICounterUpdateType.TimePause;
		}
		DoUpdateAICounter(CounterName, CounterUpdateType, CurrentTime);
	}

	public bool TryToSwitchStage(int StageSet)
	{
		if (!getDC(TargetType.Self).InvalidOrFail && StageSet > InStage)
		{
			ForceStopCombo(InCombo);
			ForceStopPolicy();
			InStage = StageSet;
			UpdateAICounter(AILoopCounter, AICounterUpdateType.SetCounterOverLimit);
			UpdateAICounter(AtkCDCounter, AICounterUpdateType.SetCounterOverLimit);
			for (int i = 0; i < SkillLength; i++)
			{
				UpdateAICounter(AtkCDCounter, AICounterUpdateType.ClearCounterWithStartTimeUpdate);
			}
			return true;
		}
		return false;
	}

	public void WatchOn(string scriptName, string funcName, float timeInterval)
	{
		string text = "Combat/Ai_WatchOn/";
		Self.RequestWatchOn(text + scriptName, funcName, timeInterval);
	}

	public void MonsterWatchOn(string ScriptName, MonsterWatchOnType WanderType, int SampleNum, float MinActTime, float ActTimeDelta)
	{
		if (!ScriptName.IsNullOrEmpty())
		{
			string scriptName = "Combat/Ai_WatchOn/" + ScriptName + ".lua";
			string funcName = "";
			float timeInterval = MinActTime + ActTimeDelta * (float)RandomNum(SampleNum);
			switch (WanderType)
			{
			case MonsterWatchOnType.Near_Wander:
				funcName = "Near_Wander_" + RandomNum(SampleNum);
				break;
			case MonsterWatchOnType.Far_Wander:
				funcName = "Far_Wander_" + RandomNum(SampleNum);
				break;
			case MonsterWatchOnType.Forward_Wander:
				funcName = "Forward_Wander";
				break;
			case MonsterWatchOnType.Back_Wander:
				funcName = "Back_Wander";
				break;
			case MonsterWatchOnType.Stop_Wander:
				funcName = "Stop_Wander";
				break;
			}
			Self.RequestWatchOn(scriptName, funcName, timeInterval);
		}
	}

	public bool MechanismRequestCreateMovingWalls(string bullet_alias, int bulletId, int targetType, bool followPos, bool followRot, string bindPoint)
	{
		if (BindChar == null || BindChar.ActiveModel == null || BindChar.DdgnExtrInfo == null || BindChar.DdgnExtrInfo.ParamInts[0] != 0)
		{
			return false;
		}
		int num = 0;
		string text = ActionEvent_bullet.BUL_SRC_PATH + BindChar.DdgnExtrInfo.ParamStrings[0];
		string bindPoint2 = (bindPoint.IsNullOrEmpty() ? "v_root" : bindPoint);
		float num2 = MathF.Max(0.1f, BindChar.DdgnExtrInfo.ParamFloats[0]);
		float num3 = MathF.Max(1f, BindChar.DdgnExtrInfo.ParamFloats[2]);
		float num4 = MathF.Max(1f, BindChar.DdgnExtrInfo.ParamFloats[3] - 1f);
		int num5 = Math.Max(1, BindChar.DdgnExtrInfo.ParamInts[1]);
		float x = MathF.Max(0.1f, BindChar.DdgnExtrInfo.ParamFloats[1]);
		Transform transform = null;
		if (targetType == 0)
		{
			transform = Self.BindChar.ActiveModel[bindPoint2];
		}
		else
		{
			DCombater searchTarget = SearchTarget;
			if ((searchTarget == null || !searchTarget.InvalidOrFail) && SearchTarget.BindChar?.ActiveModel != null)
			{
				transform = SearchTarget.BindChar.ActiveModel[bindPoint2];
			}
		}
		if (transform == null)
		{
			return false;
		}
		string text2 = "MovingWallsPre";
		int num6 = Convert.ToInt32(Math.Max(1f, MathF.Floor(num4 / num2)));
		if (!_dictSkillCounter.ContainsKey(text2))
		{
			CreateCounter(text2, 0f, 0f, num6, 0f);
		}
		num6 = (int)Math.Max(1f, GetCounterValue(text2, CounterParam.Counter));
		for (int i = 0; i < num6; i++)
		{
			DCombatBulletSkill dCombatBulletSkill = Self.CreateBullet(text, bullet_alias, transform, followPos, followRot, DCombatDefine.EffectSource.Buff, bulletId, null, num2, 0, Self);
			if (dCombatBulletSkill == null)
			{
				Debug.LogError("====== Dcombatcore create bullet fail: ", bulletId, text);
				break;
			}
			float num7 = (float)Math.Round(num3 / (float)num5, 3);
			int num8 = CreateRandomList("MovingWalls", num5, isCoverSave: false);
			float num9 = 0f - (float)Math.Round(num3 / 2f, 3) + num7 * (float)num8 + num7 / 2f;
			float num10 = GetCounterValue(text2, CounterParam.Counter) * GetCounterValue(AILoopCounter, CounterParam.CountLimitSet) * num2;
			float timeLeft = (float)Math.Round((num4 - num10) / num2, 3);
			dCombatBulletSkill.SetTimeLeft(timeLeft);
			float counterValue = GetCounterValue(text2, CounterParam.Counter);
			counterValue = ((counterValue > 0f) ? (counterValue - 1f) : 0f);
			if (counterValue != GetCounterValue(text2, CounterParam.Counter))
			{
				SetCounterValue(text2, CounterParam.Counter, counterValue);
			}
			Vector3 position = new Vector3(dCombatBulletSkill.offset.x + num9, dCombatBulletSkill.offset.y, dCombatBulletSkill.offset.z + num10);
			dCombatBulletSkill.Body.position = dCombatBulletSkill.Body.TransformPoint(position);
			dCombatBulletSkill.Body.localScale = new Vector3(x, dCombatBulletSkill.Body.localScale.y, dCombatBulletSkill.Body.localScale.z);
			num++;
		}
		return num >= num6;
	}

	public int GetMantissaOfIntValue(int ParamInt, int Num)
	{
		return ParamInt % (int)Math.Pow(10.0, Num);
	}

	public int GetCurrentStage()
	{
		if (!getDC(TargetType.Self).InvalidOrFail)
		{
			return InStage;
		}
		return 0;
	}

	public float GetTargetRpRatio(TargetType TargetType)
	{
		DCombater dC = getDC(TargetType);
		if (dC != null && dC.MaxRp > 0)
		{
			return Mathf.Clamp01((float)dC.Rp / (float)dC.MaxRp);
		}
		return 0f;
	}

	public float GetTargetHpRatio()
	{
		if (IsCombaterValid(_searchTarget))
		{
			return (float)_searchTarget.Hp / (float)_searchTarget.MaxHp;
		}
		return 0f;
	}

	public float GetNowTime()
	{
		return _existTime;
	}

	public float GetNowStamina()
	{
		if (Self.BindChar != null && !Self.InvalidOrFail)
		{
			return Self.Stamina;
		}
		return 0f;
	}

	public string GetGenParamIdx(int ParamIdx)
	{
		List<string> genParam = GetGenParam();
		if (0 <= ParamIdx && genParam.Count > 0 && ParamIdx < genParam.Count)
		{
			return genParam.get_Item(ParamIdx);
		}
		return "";
	}

	public string GetGenTargetGroupDefine()
	{
		if (Self.BindChar != null && Self.BindChar.DdgnExtrInfo != null)
		{
			return Self.BindChar.DdgnExtrInfo.GroupCode;
		}
		return "";
	}

	public float GetGenDistanceDefine()
	{
		if (Self.BindChar != null && Self.BindChar.DdgnExtrInfo != null)
		{
			if (Self.BindChar.DdgnExtrInfo.LogicType == 1 && Self.BindChar.DdgnExtrInfo.ModeGuardian == 1)
			{
				return Self.BindChar.DdgnExtrInfo.Mode2Distance;
			}
			if (Self.BindChar.DdgnExtrInfo.LogicType == 2 && Self.BindChar.DdgnExtrInfo.ModeInterception == 1)
			{
				return Self.BindChar.DdgnExtrInfo.Mode2Distance;
			}
		}
		return 0f;
	}

	public int GetGenLogicType()
	{
		int result = 0;
		if (Self?.BindChar?.DdgnExtrInfo != null)
		{
			result = Self.BindChar.DdgnExtrInfo.LogicType;
		}
		return result;
	}

	public int GetGenLogicTypeMode()
	{
		if (Self?.BindChar?.DdgnExtrInfo != null)
		{
			if (Self.BindChar.DdgnExtrInfo.LogicType == 1)
			{
				return Self.BindChar.DdgnExtrInfo.ModeGuardian;
			}
			if (Self.BindChar.DdgnExtrInfo.LogicType == 2)
			{
				return Self.BindChar.DdgnExtrInfo.ModeInterception;
			}
			if (Self.BindChar.DdgnExtrInfo.LogicType == 5)
			{
				return Self.BindChar.DdgnExtrInfo.ModeMechanism;
			}
		}
		return 0;
	}

	public float GetGenHpRatioDefine()
	{
		if (Self?.BindChar?.DdgnExtrInfo != null)
		{
			if (Self.BindChar.DdgnExtrInfo.LogicType == 1 && Self.BindChar.DdgnExtrInfo.ModeGuardian == 2)
			{
				return Self.BindChar.DdgnExtrInfo.Mode3HpRatio;
			}
			if (Self.BindChar.DdgnExtrInfo.LogicType == 2 && Self.BindChar.DdgnExtrInfo.ModeInterception == 2)
			{
				return Self.BindChar.DdgnExtrInfo.Mode3HpRatio;
			}
		}
		return 0f;
	}

	public string GetGenPatrolNode()
	{
		if (Self?.BindChar?.DdgnExtrInfo != null)
		{
			return Self.BindChar.DdgnExtrInfo.PatrolNodeName;
		}
		return "";
	}

	public int GetMechanismColdType()
	{
		if (BindChar?.DdgnExtrInfo != null)
		{
			return (BindChar?.DdgnExtrInfo.ColdType).Value;
		}
		return 0;
	}

	public int CountTargetCampMemberHasBuff(int TargetType, bool include_neutral, int BuffID)
	{
		int num = 0;
		_candidates1.Clear();
		if (TargetType == 0)
		{
			Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_bindChar, ref _candidates1);
		}
		else
		{
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, include_neutral, ref _candidates1);
		}
		if (BuffID > 0)
		{
			for (int i = 0; i < _candidates1.Count; i++)
			{
				if (_candidates1.get_Item(i).HasBuff(BuffID))
				{
					num++;
				}
			}
		}
		else
		{
			num = _candidates1.Count;
		}
		return num;
	}

	public int GetTargetBuffCountOfAlias(TargetType targetType, string buffAlias)
	{
		DCombater dC = getDC(targetType);
		if (dC != null && dC.Alive && !buffAlias.IsNullOrEmpty())
		{
			List<DCombatBuff> buffOfAlias = dC.GetBuffOfAlias(buffAlias);
			if (buffOfAlias == null || buffOfAlias.Count <= 0)
			{
				return 0;
			}
			return buffOfAlias.get_Item(0).Count;
		}
		return 0;
	}

	public int GetTargetBuffOfAlias(TargetType TargetType, string BuffAlias)
	{
		DCombater dC = getDC(TargetType);
		if (IsCombaterValid(dC))
		{
			return dC.GetOwnBuffOfAlias(BuffAlias);
		}
		return 0;
	}

	public int CountPlayerTeamMemberLower(float in_hpRatio)
	{
		int num = 0;
		DCombater dC = getDC(TargetType.Player);
		in_hpRatio = Mathf.Clamp01(in_hpRatio);
		if (dC != null && !dC.InvalidOrFail)
		{
			DCombatTeam team = dC.Team;
			if (team != null && team.Members.Count > 1)
			{
				for (int i = 0; i < team.Members.Count; i++)
				{
					DCombater combaterInQueue = team.GetCombaterInQueue(i);
					if (combaterInQueue != null && combaterInQueue.BindChar != null && combaterInQueue.Alive && (float)combaterInQueue.Hp / (float)combaterInQueue.MaxHp < in_hpRatio)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public int GetManualDtime()
	{
		int manualTimeInterval = MonoSingleton<DCombatFramePlayer>.Get().ManualTimeInterval;
		_ = isManual;
		return manualTimeInterval;
	}

	public int GetChoseSkillType(int in_skillIdx)
	{
		int result = -1;
		if (_bindChar != null)
		{
			Skill[] selected = _bindChar.SkillSystem.Selected;
			if (0 <= in_skillIdx && in_skillIdx < selected.Length)
			{
				result = selected[in_skillIdx].Data.type;
			}
		}
		return result;
	}

	public float GetDistanceToMonster(int mon_id)
	{
		List<Character> charactersByID = Singleton<CharacterManager>.Get().GetCharactersByID(mon_id);
		float result = 0f;
		if (charactersByID.Count > 0)
		{
			result = float.MaxValue;
			for (int i = 0; i < charactersByID.Count; i++)
			{
				if (charactersByID == null)
				{
					continue;
				}
				DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(charactersByID.get_Item(i));
				if (validCombater != null)
				{
					float targetDistance = GetTargetDistance(validCombater, excludeHitRange: false);
					if (targetDistance < result)
					{
						result = targetDistance;
					}
				}
			}
			result = Math.Max(result, 0f);
		}
		return result;
	}

	public float GetDistanceToTarget()
	{
		float targetDistance = GetTargetDistance(_searchTarget);
		return (targetDistance >= 0f) ? targetDistance : float.MaxValue;
	}

	public float GetDistanceToPlayer()
	{
		return GetTargetDistance(Singleton<DCombatManager>.Get().GetManualCombater(), excludeHitRange: false);
	}

	public float GetDistanceToMaster()
	{
		return GetTargetDistance(Self.Owner, excludeHitRange: false);
	}

	public float GetMonsterHpRatio(int mon_id)
	{
		List<Character> charactersByID = Singleton<CharacterManager>.Get().GetCharactersByID(mon_id);
		float result = 0f;
		if (charactersByID.Count > 0)
		{
			float num = float.MaxValue;
			Character character = null;
			for (int i = 0; i < charactersByID.Count; i++)
			{
				float num2 = Vector3.Distance(charactersByID.get_Item(i).Position, BindChar.Position);
				if (num2 < num)
				{
					num = num2;
					character = charactersByID.get_Item(i);
				}
			}
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
			if (validCombater != null && validCombater.Hp >= 0)
			{
				result = (float)validCombater.Hp / (float)validCombater.MaxHp;
			}
		}
		return result;
	}

	public float GetSkillRange(int in_skillIdx)
	{
		string text = _skillRange_NamePrefix + in_skillIdx;
		if (_dictSkillCounter.ContainsKey(text))
		{
			return GetCounterValue(text, CounterParam.CountLimitSet);
		}
		return 0f;
	}

	public int GetComboStep(string in_Combo)
	{
		int result = -1;
		if (!in_Combo.IsNullOrEmpty())
		{
			PolicyCombo policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == in_Combo);
			if (policyCombo != null && policyCombo.name.Equals(in_Combo))
			{
				result = ((policyCombo.idx < policyCombo.skillIdxs.Count) ? policyCombo.idx : (-1));
			}
		}
		return result;
	}

	public int GetRandomListResult(string randomListName)
	{
		int result = -1;
		if (!randomListName.IsNullOrEmpty() && _randomList.ContainsKey(randomListName) && (int)_randomList.get_Item(randomListName).GetValue(_randomList.get_Item(randomListName).Length - 1) >= 0)
		{
			int[] array = _randomList.get_Item(randomListName);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] >= 0)
				{
					result = array[i];
					break;
				}
			}
		}
		return result;
	}

	public int GetSelfCharacterID()
	{
		if (Self != null)
		{
			return Self.Data.ID;
		}
		return 0;
	}

	public string GetSelfCharacterName()
	{
		string result = "";
		if (Self != null)
		{
			result = Self.Data.name;
		}
		return result;
	}

	public float GetSelfAttackWaitCount()
	{
		float result = -1f;
		DCombater self = Self;
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null && MonoSingleton<DungeonMonsterController>.Valid() && self != null)
		{
			float canAttMonInterval = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().CanAttMonInterval;
			int selfIdxInListWaitAttack = MonoSingleton<DungeonMonsterController>.Get().getSelfIdxInListWaitAttack(Self);
			result = ((canAttMonInterval * (float)selfIdxInListWaitAttack >= 0f) ? (canAttMonInterval * (float)selfIdxInListWaitAttack) : (-1f));
		}
		return result;
	}

	public float GetSelfMaxStamina()
	{
		DCombater self = Self;
		float num = 3f;
		if (self != null)
		{
			if (Self.StaminaMax < 2f)
			{
				Debug.LogError("###AI===============  角色蓄力槽配置有问题");
			}
			num = ((Self.StaminaMax >= 2f) ? Self.StaminaMax : num);
		}
		return num;
	}

	public float GetHpRatio()
	{
		return (float)Hp / (float)Self.MaxHp;
	}

	public int GetSelfGenMonsterIndex()
	{
		return 0;
	}

	public string GetSelfGroupCode()
	{
		if (Self != null)
		{
			return Self.BindChar.GroupCode;
		}
		return null;
	}

	public float MechanismGetActiveLifeSetting()
	{
		float num = 0f;
		DCombater dC = getDC(TargetType.Self);
		if (dC.BindChar?.DdgnExtrInfo != null)
		{
			num = MathF.Max(dC.BindChar.DdgnExtrInfo.MechanismActiveLife, num);
		}
		return num;
	}

	public float MechanismGetIntervalSetting()
	{
		float num = 0f;
		DCombater dC = getDC(TargetType.Self);
		if (dC.BindChar?.DdgnExtrInfo != null)
		{
			num = MathF.Max(dC.BindChar.DdgnExtrInfo.MechanismInterval, num);
		}
		return num;
	}

	public bool MechanismCheckLevelSceneObjectActive()
	{
		bool ret = false;
		if (Self.BindChar != null && Self.BindChar.Data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessageResult>()?.Invoke(3, Self.BindChar.Data.ID, "", (bool objectEnable) =>
			{
				ret = objectEnable;
			});
		}
		return ret;
	}

	public bool MechanismRequestSwitchLevelSceneGameObject()
	{
		if (Self.BindChar != null && Self.BindChar.Data != null)
		{
			Character bindChar = BindChar;
			if ((object)bindChar != null)
			{
				DdgnExtraInfo ddgnExtrInfo = bindChar.DdgnExtrInfo;
				if (((ddgnExtrInfo != null) ? new bool?(ddgnExtrInfo.CommonParam.IsNullOrEmpty()) : ((bool?)null)) == true)
				{
					goto IL_0086;
				}
			}
			bool switch_on = !MechanismCheckLevelSceneObjectActive();
			MechanismSwitchLevelSceneGameObject(switch_on);
			return true;
		}
		goto IL_0086;
		IL_0086:
		return false;
	}

	public void MechanismSwitchLevelSceneGameObject(bool switch_on)
	{
		if (Self.BindChar != null && Self.BindChar.Data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(3, Self.BindChar.Data.ID, switch_on ? "true" : "false");
		}
	}

	public bool IsSkillCDOk(int param0)
	{
		bool result = false;
		Skill[] selected = _bindChar.SkillSystem.Selected;
		if (0 <= param0 && param0 < selected.Length)
		{
			result = Self.CheckSkillState(selected[param0].EntryAction);
		}
		return result;
	}

	public bool CheckThink()
	{
		double num = GetNowTime();
		bool flag = num - _lastThink >= (double)_bindChar.Data.searchTime;
		if (flag)
		{
			_lastThink = num;
		}
		return flag;
	}

	public void SetTargetToOtherMonster(float range_radius)
	{
		_candidates1.Clear();
		Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_bindChar, ref _candidates1);
		for (int i = 0; i < _candidates1.Count; i++)
		{
			if (_bindChar.GetDistanceToCharacter(_candidates1.get_Item(i).BindChar, out var _) <= range_radius)
			{
				_candidates1.get_Item(i).SetSearchTarget(_searchTarget);
			}
		}
	}

	public void TermCurrentCombo()
	{
		ComboForceToLastStep();
	}

	public void TermOrderFlow()
	{
		IsOrderFlow = false;
	}

	public void SetPolicyComboGroup(List<string> in_PolicyComboGroup)
	{
		_policyCombos.Clear();
		foreach (string item in in_PolicyComboGroup)
		{
			string[] array = item.Split('=');
			if (array.Length != 2)
			{
				continue;
			}
			string name = array[0];
			StagePolicy stagePolicy = _stagePolicys.Find((StagePolicy x) => x.name == name);
			if (stagePolicy == null)
			{
				continue;
			}
			stagePolicy.combos.Clear();
			array = array[1].Split(';');
			string[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				string[] array3 = array2[num].Split('#');
				List<PolicyCombo> list = new List<PolicyCombo>();
				string[] array4 = array3;
				foreach (string elem in array4)
				{
					PolicyCombo policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == elem);
					if (policyCombo == null)
					{
						policyCombo = new PolicyCombo();
					}
					policyCombo.name = elem;
					list.Add(policyCombo);
					_policyCombos.Add(policyCombo);
				}
				stagePolicy.combos.Add(list);
			}
		}
	}

	public void SetStagePolicyGroup(List<string> in_StagePolicyGroup)
	{
		_stagePolicys.Clear();
		foreach (string item in in_StagePolicyGroup)
		{
			Stage stage = new Stage();
			string[] array = item.Split(';');
			foreach (string policy in array)
			{
				if (_stagePolicys.Find((StagePolicy x) => x.name == policy) != null)
				{
					Debug.LogError("===policy exists:", policy);
				}
				else
				{
					StagePolicy stagePolicy = new StagePolicy();
					stagePolicy.name = policy;
					stage.policys.Add(stagePolicy);
					_stagePolicys.Add(stagePolicy);
				}
			}
			_stages.Add(stage);
		}
	}

	public void SetComboSkillIdxGroup(List<string> in_ComboSkillIdxGroup)
	{
		foreach (string item in in_ComboSkillIdxGroup)
		{
			string[] array = item.Split('=');
			if (array.Length != 2)
			{
				continue;
			}
			string name = array[0];
			PolicyCombo policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == name);
			if (policyCombo == null)
			{
				policyCombo = new PolicyCombo();
				policyCombo.name = name;
				_policyCombos.Add(policyCombo);
			}
			policyCombo.skillIdxs.Clear();
			array = array[1].Split(';');
			string[] array2 = array;
			foreach (string s in array2)
			{
				int result = -1;
				int.TryParse(s, out result);
				if (result != -1)
				{
					policyCombo.skillIdxs.Add(result);
				}
			}
		}
	}

	public void BeginFindAutoTarget()
	{
		if (_searchTarget == null || _searchTarget.Cloaking || _searchTarget.Hp <= 0)
		{
			_candidates1.Clear();
			_candidates2.Clear();
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, withNeutral: true, ref _candidates1);
			FindSearchTargets(_candidates1, _candidates2);
		}
	}

	public void ToNextSkill()
	{
		DoToNextSkill();
	}

	public bool CheckDungeonType(int in_subType)
	{
		if (Self == null)
		{
			return false;
		}
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			return in_subType == MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.subType;
		}
		return false;
	}

	public bool CheckCurrentTargetType(TargetType in_targetType, TargetType in_charType)
	{
		DCombater dC = getDC(in_targetType);
		if (dC != null && IsCombaterValid(dC) && dC.BindChar?.Data != null)
		{
			return (Enum.Parse(typeof(TagEnum), dC.BindChar.Data.type.ToString()) as Enum).ToString() == in_charType.ToString();
		}
		return false;
	}

	public bool CheckSelfTrigger(string in_buffAlias)
	{
		if (Self == null || Self.BindChar == null || in_buffAlias.IsNullOrEmpty() || Self.BindChar.DdgnExtrInfo == null)
		{
			return false;
		}
		int targetBuffCountOfAlias = GetTargetBuffCountOfAlias(TargetType.Self, in_buffAlias);
		if (targetBuffCountOfAlias > 0)
		{
			return targetBuffCountOfAlias >= Math.Min(Self.BindChar.DdgnExtrInfo.TriggerCount, 1);
		}
		return false;
	}

	public bool Check_target_buff(int target_type, int buff_id)
	{
		if (target_type == 0)
		{
			DCombater self = Self;
			if (self != null)
			{
				return self.HasBuff(buff_id);
			}
		}
		else if (_searchTarget != null)
		{
			return _searchTarget.HasBuff(buff_id);
		}
		return false;
	}

	public bool Check_target_buffAlias(int target_type, string buff_alias)
	{
		bool result = false;
		if (target_type == 0)
		{
			DCombater self = Self;
			if (self != null)
			{
				result = self.HasBuffOfAlias(buff_alias);
			}
		}
		else if (_searchTarget != null)
		{
			result = _searchTarget.HasBuffOfAlias(buff_alias);
		}
		return result;
	}

	public bool CheckTargetCharacterAlias(TargetType TargetType, string Alias)
	{
		DCombater dC = getDC(TargetType);
		if (dC != null && dC.BindChar != null && dC.BindChar.Data != null && !dC.BindChar.Data.alias.IsNullOrEmpty())
		{
			return dC.BindChar.Data.alias.LineSpliteContain_and(Alias);
		}
		return false;
	}

	public bool CheckTargetActingSkillType(TargetType inTargetType, AISkillType inSkillType)
	{
		bool result = false;
		DCombater dC = getDC(inTargetType);
		if (dC != null && dC.BindChar != null && !dC.InvalidOrFail && dC.State == DCombatDefine.State.Attack && dC.CurState is DCombaterStateAttack dCombaterStateAttack && dCombaterStateAttack != null)
		{
			result = inSkillType switch
			{
				AISkillType.ClassSkill => dCombaterStateAttack.AttackType == 0, 
				AISkillType.NormalAttack => dCombaterStateAttack.AttackType == 1, 
				AISkillType.Dodge => dCombaterStateAttack.AttackType == 2, 
				AISkillType.Shield => dCombaterStateAttack.AttackType == 3, 
				AISkillType.SwitchSkill => dCombaterStateAttack.AttackType == 4, 
				AISkillType.Ougi => dCombaterStateAttack.AttackType == 5, 
				AISkillType.LongPress => dCombaterStateAttack.AttackType == 10, 
				_ => dCombaterStateAttack.AttackType == 6, 
			};
		}
		return result;
	}

	public bool CheckTargetCamp(TargetType in_target, CharacterCamp in_camp)
	{
		DCombater dC = getDC(in_target);
		if (dC != null && dC.Valid)
		{
			return dC.Camp == (Camp)in_camp;
		}
		return false;
	}

	public bool CheckTargetCampAllHasBuff(int TargetType, bool include_neutral, int BuffID)
	{
		int num = 0;
		_candidates1.Clear();
		if (TargetType == 0)
		{
			Singleton<DCombatManager>.Get().GetValidAlliedCombaters(_bindChar, ref _candidates1);
		}
		else
		{
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, include_neutral, ref _candidates1);
		}
		for (int i = 0; i < _candidates1.Count; i++)
		{
			if (BuffID > 0 && _candidates1.get_Item(i).HasBuff(BuffID))
			{
				num++;
			}
		}
		return num >= _candidates1.Count;
	}

	public bool IfGiveUpChase()
	{
		if (IsRunTo >= 0)
		{
			return false;
		}
		return true;
	}

	public bool CheckWantedDungeonKeepElementState(string in_buffGroupAlias)
	{
		DCombater self = Self;
		if (in_buffGroupAlias.IsNullOrEmpty() || self == null || self.BindChar == null || self.InvalidOrFail)
		{
			return false;
		}
		List<int> extraBlueBuffGroupIds = Singleton<DCombatManager>.Get().ExtraBlueBuffGroupIds;
		if (extraBlueBuffGroupIds == null || extraBlueBuffGroupIds.Count < 1)
		{
			return false;
		}
		int num = 0;
		GameData_BuffGroup gameData_BuffGroup = null;
		for (int i = 0; i < extraBlueBuffGroupIds.Count; i++)
		{
			int id = Math.Abs(extraBlueBuffGroupIds.get_Item(i));
			gameData_BuffGroup = Singleton<DataHub>.Get().GetData<GameData_BuffGroup>(id);
			if (gameData_BuffGroup != null && gameData_BuffGroup.buffGroupAlias.LineSpliteContain_and(in_buffGroupAlias))
			{
				num++;
			}
		}
		return num > 0;
	}

	public bool CheckCounterOverLimit(string in_CounterName)
	{
		if (!in_CounterName.IsNullOrEmpty() && _dictSkillCounter.ContainsKey(in_CounterName))
		{
			return GetCounterValue(in_CounterName, CounterParam.Counter) > GetCounterValue(in_CounterName, CounterParam.CountLimitSet);
		}
		return false;
	}

	public bool CheckSkillIncludeAlias(int in_skillIdx, string in_alias)
	{
		if (_bindChar != null && !in_alias.IsNullOrEmpty())
		{
			Skill[] selected = _bindChar.SkillSystem.Selected;
			if (0 <= in_skillIdx && in_skillIdx < selected?.Length && selected[in_skillIdx].Data != null)
			{
				return selected[in_skillIdx].Data.alias.LineSpliteContain_and(in_alias);
			}
		}
		return false;
	}

	public bool CheckSkillCDReady(int in_skillIdx, float in_deltaTime)
	{
		bool result = false;
		in_deltaTime = MathF.Max(in_deltaTime, 0.1f);
		Skill[] selected = _bindChar.SkillSystem.Selected;
		if (0 <= in_skillIdx && in_skillIdx < selected.Length)
		{
			Skill skill = selected[in_skillIdx];
			if (skill != null && skill.Data != null && Self.SkillState.TryGetValue(skill.Data.ID, out var value) && (!MonoSingleton<VGMain>.Valid() || !MonoSingleton<VGMain>.Get().InDevPlay || (value.BindSkill != null && value.BindSkill.Data != null && value.BindSkill.Data.type != 6)))
			{
				result = !MonoSingleton<VGMain>.Valid() || MonoSingleton<VGMain>.Get().InDevPlay || value.CurUsageCount > 0 || value.CurCD - in_deltaTime <= 0f;
			}
		}
		return result;
	}

	public bool IsSkillInAttackFlow(int in_skillIdx)
	{
		PolicyCombo policyCombo = ((!_interruptCombo.IsNullOrEmpty()) ? _policyCombos.Find((PolicyCombo x) => x.name == _interruptCombo) : GetCurStage()?.curPolicy?.curCombo);
		if (policyCombo == null)
		{
			return false;
		}
		if (policyCombo.idx < 0)
		{
			ToNextSkill();
		}
		int curSkillIdx = policyCombo.curSkillIdx;
		bool flag = in_skillIdx == curSkillIdx;
		if (flag)
		{
			SkillChoseTemp = in_skillIdx;
		}
		return flag;
	}

	public bool IsComboFinished(string in_Combo)
	{
		bool flag = false;
		if (!in_Combo.IsNullOrEmpty())
		{
			PolicyCombo policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == in_Combo);
			return policyCombo != null && policyCombo.name.Equals(InCombo) && !policyCombo.running;
		}
		return true;
	}

	public bool CheckSearchRange(int in_target_type)
	{
		if (IsCombaterValid(_searchTarget))
		{
			return CheckSearchRange(_searchTarget);
		}
		return false;
	}

	public bool CheckRandomListHasValidValue(string randomListName)
	{
		if (!randomListName.IsNullOrEmpty())
		{
			if (_randomList.ContainsKey(randomListName))
			{
				return (int)_randomList.get_Item(randomListName).GetValue(_randomList.get_Item(randomListName).Length - 1) >= 0;
			}
			return false;
		}
		return false;
	}

	public bool CheckMasterUnLockParamFullFill(string UnLockParam)
	{
		if (UnLockParam.IsNullOrEmpty() || Self.Owner == null || Self.Owner.Data.type != 0)
		{
			return false;
		}
		UnLockParam = GLMisc.GetUnlockString(UnLockParam);
		return GLMisc.IsUnlockParamFullFill(Self.Owner, UnLockParam);
	}

	public bool IsOwnerAlive()
	{
		if (Self?.Owner != null)
		{
			return Self.Owner.Alive;
		}
		return false;
	}

	public bool IsOwnerValid()
	{
		if (Self == null || Self.Owner == null || Self.Owner.InvalidOrFail)
		{
			return false;
		}
		return true;
	}

	public bool CheckOwnerHasBuffOfAlias(string in_buffAlias)
	{
		if (Self == null || Self.Owner == null || Self.Owner.InvalidOrFail || in_buffAlias.IsNullOrEmpty())
		{
			return false;
		}
		return Self.Owner.HasBuffOfAlias(in_buffAlias);
	}

	public bool CheckCurrentSkillActionType(AISkillType skill_type)
	{
		if (_bindChar != null && !Self.InvalidOrFail && Self.State == DCombatDefine.State.Attack)
		{
			SkillAction activeSkillAction = attackParams.activeSkillAction;
			if (activeSkillAction != null && activeSkillAction.Owner != null && activeSkillAction.Owner.Data != null)
			{
				return activeSkillAction.Owner.Data.type == (int)skill_type;
			}
		}
		return false;
	}

	public bool Check_attack_state()
	{
		return Self.State == DCombatDefine.State.Attack;
	}

	public bool IsSelfAllowedToAttack()
	{
		if (MonoSingleton<DungeonMonsterController>.Valid())
		{
			return MonoSingleton<DungeonMonsterController>.Get().IsMeAllowToAttack(Self);
		}
		return false;
	}

	public bool IsSelfAllowedToInvokeCounterAttack()
	{
		if (MonoSingleton<DungeonMonsterController>.Valid())
		{
			return MonoSingleton<DungeonMonsterController>.Get().IsMeAllowToInvokeCounter(Self);
		}
		return false;
	}

	public bool IsComboValid(string in_comboName)
	{
		if (in_comboName.IsNullOrEmpty())
		{
			return false;
		}
		if (_policyCombos.Find((PolicyCombo x) => x.name == in_comboName) == null)
		{
			return false;
		}
		return true;
	}

	public bool IsSelfRpAlmostEnough()
	{
		DCombater dC = getDC(TargetType.Self);
		if (!dC.InvalidOrFail && dC.MaxRp > 0)
		{
			return _almostRPMax >= dC.MaxRp - dC.Rp;
		}
		return false;
	}

	public bool IsSelfStaminaAlmostEnough()
	{
		return false;
	}

	public bool IsSelfValidPlayerRole()
	{
		if (_bindChar == null || Self.InvalidOrFail || Self.Data == null || Self.Data.type != 0)
		{
			return false;
		}
		return Self.IsPlayer;
	}

	public bool IsSelfAppliedToAttack()
	{
		if (MonoSingleton<DungeonMonsterController>.Valid())
		{
			return MonoSingleton<DungeonMonsterController>.Get().isMeInListWaitAttack(Self);
		}
		return false;
	}

	public bool IsSelfAppliedToInvokeCounterAttack()
	{
		if (MonoSingleton<DungeonMonsterController>.Valid())
		{
			return MonoSingleton<DungeonMonsterController>.Get().isMeInListWaitInvokeCounter(Self);
		}
		return false;
	}

	public bool IsSelfShouldLeaveByAlias(string charAlias, int numLimit)
	{
		bool result = false;
		if (Self.Alive && !charAlias.IsNullOrEmpty() && Self.BindChar != null && Self.BindChar.Data != null && !Self.BindChar.Data.alias.IsNullOrEmpty() && Self.BindChar.Data.alias.LineSpliteContain_or(charAlias) && MonoSingleton<DungeonMonsterController>.Valid())
		{
			result = MonoSingleton<DungeonMonsterController>.Get().checkCombaterOverLimit(charAlias, numLimit, Self);
		}
		return result;
	}

	public bool IsInAliasSkill(string in_Alias)
	{
		if (Self != null && Self.Alive && Self.BindChar != null && Self.CurState != null && Self.CurState.Type == DCombatDefine.State.Attack)
		{
			Skill owner = attackParams.activeSkillAction.Owner;
			if (!in_Alias.IsNullOrEmpty() && owner != null && owner.Data.alias.Contains(in_Alias))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckSelfInPatrolMove()
	{
		List<Vector3> patrolPoints = _patrolPoints;
		if (patrolPoints == null)
		{
			return false;
		}
		return patrolPoints.Count > 0;
	}

	public bool Check_hit_state()
	{
		return Self.State == DCombatDefine.State.Hit;
	}

	public bool Check_IsWeakened()
	{
		return IsWeakened;
	}

	public bool CheckSkillIdxActive(int in_skillIdx)
	{
		if (_bindChar != null && Self != null && !Self.InvalidOrFail && Self.State == DCombatDefine.State.Attack)
		{
			SkillAction activeSkillAction = attackParams.activeSkillAction;
			Skill[] selected = _bindChar.SkillSystem.Selected;
			if (selected != null && in_skillIdx >= 0 && in_skillIdx <= selected.Length && activeSkillAction != null && activeSkillAction.Owner != null && activeSkillAction.Owner.Data != null)
			{
				return activeSkillAction.Owner.Data.ID == selected[in_skillIdx].Data.ID;
			}
		}
		return false;
	}

	public bool IsAliasSkillAllStandby(string in_Alias)
	{
		if (in_Alias.IsNullOrEmpty())
		{
			return false;
		}
		if (!Self.InvalidOrFail && isActiveAndEnabled && _bindChar != null && _bindChar.SkillSystem != null)
		{
			Skill[] selected = _bindChar.SkillSystem.Selected;
			List<Skill> list = new List<Skill>();
			for (int i = 0; i < selected.Length; i++)
			{
				if (selected[i] != null && selected[i].EntryAction != null && !selected[i].Data.alias.IsNullOrEmpty() && selected[i].Data.alias.LineSpliteContain_and(in_Alias) && (selected[i].Data.type != 6 || selected[i].EntryAction.AuxData != null))
				{
					list.Add(selected[i]);
				}
			}
			int num = 0;
			if (list != null && list.Count > 0)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j) != null && Self.CheckSkillState(list.get_Item(j).EntryAction))
					{
						num++;
					}
				}
				return num >= list.Count;
			}
		}
		return false;
	}

	public bool CheckStateCanFinish()
	{
		bool result = false;
		if (_bindChar == null || Self.InvalidOrFail)
		{
			return result;
		}
		return (Self.CanFinish && Self.State == DCombatDefine.State.Attack) || (Self.State != DCombatDefine.State.Attack && Self.State != DCombatDefine.State.Hit && Self.State != DCombatDefine.State.Status);
	}

	public bool IsSelfStateCanActSkill(int in_skillIdx)
	{
		if (Self != null && Self.BindChar != null && !Self.InvalidOrFail)
		{
			int num = 0;
			Skill[] selected = _bindChar.SkillSystem.Selected;
			if (0 <= in_skillIdx && in_skillIdx < selected.Length)
			{
				num = selected[in_skillIdx].Data.action[0];
			}
			if (num != 0)
			{
				GameData_SkillAction data = Singleton<DataHub>.Get().GetData<GameData_SkillAction>(num);
				if (data != null)
				{
					return 20 + data.priority > Self.Priority;
				}
			}
		}
		return false;
	}

	public void Change_self_layer(string param0)
	{
		if (param0 == "Character0")
		{
			layerApplied.Remove(20);
			layerApplied.Add(11);
			ApplyLayer();
		}
		else if (param0 == "Character1")
		{
			layerApplied.Remove(11);
			layerApplied.Add(20);
			ApplyLayer();
		}
	}

	public void RemoveCurrentRecorder()
	{
		if (Self != null && Self.CurState != null && Self.CurState.Type == DCombatDefine.State.Attack && Self.CurState is DCombaterStateAttack dCombaterStateAttack)
		{
			Singleton<DCombatActionManager>.Get().ClearAttachActionDataOfAction(dCombaterStateAttack.ActionData);
		}
	}

	public void ClearTarget()
	{
		SetSearchTarget(null);
	}

	public void RemoveSelfBuff(int in_buffID, string in_buffAlias)
	{
		int id = -Mathf.Abs(in_buffID);
		Self.CreateBuff(id, 0f, Self.SnapshotCombatContext());
		Self.ClearBuffOfAlias(in_buffAlias);
	}

	public bool CheckFindNextTargetMode1()
	{
		if (_searchTarget != null && !_searchTarget.Cloaking && _searchTarget.Hp > 0)
		{
			return true;
		}
		float num = float.PositiveInfinity;
		DCombater searchTarget = null;
		for (int i = 0; i < _candidates2.Count; i++)
		{
			float distanceToCharacter = _candidates2.get_Item(i).BindChar.GetDistanceToCharacter(_bindChar, out var _);
			if (distanceToCharacter < num)
			{
				num = distanceToCharacter;
				searchTarget = _candidates2.get_Item(i);
			}
		}
		SetSearchTarget(searchTarget);
		return _searchTarget != null;
	}

	public void Effect_remove(string param0)
	{
		if (_effectsBehaviac.ContainsKey(param0))
		{
			CommonEffect commonEffect = _effectsBehaviac.get_Item(param0);
			_effectsBehaviac.Remove(param0);
			if (commonEffect != null)
			{
				commonEffect.Term();
			}
		}
	}

	public void SettingAuraResistanceBuffGroup(List<string> in_buffCharAliasPaire)
	{
		if (in_buffCharAliasPaire != null && in_buffCharAliasPaire.Count > 0 && _auraResistance != null)
		{
			_auraResistance.Clear();
			SetBuffCharAliasPaire(in_buffCharAliasPaire, _auraResistance);
		}
	}

	public void SettingMechanismAliasAuxGroup(List<string> in_AuxGroup)
	{
		if (in_AuxGroup != null && in_AuxGroup.Count > 0 && _mechanismAux != null)
		{
			_mechanismAux.Clear();
			SetBuffCharAliasPaire(in_AuxGroup, _mechanismAux);
		}
	}

	public void SetPatrolView(List<string> in_PatrolView)
	{
		if (in_PatrolView != null && in_PatrolView.Count > 0 && _PatrolViewType != null)
		{
			_PatrolViewType.Clear();
			SetBuffCharAliasPaire(in_PatrolView, _PatrolViewType);
		}
	}

	public void SettingIndividualsBonusBuffGroup(List<string> in_buffCharAliasPaire)
	{
		if (in_buffCharAliasPaire != null && in_buffCharAliasPaire.Count > 0 && _IndividualsBonus != null)
		{
			_IndividualsBonus.Clear();
			SetBuffCharAliasPaire(in_buffCharAliasPaire, _IndividualsBonus);
		}
	}

	public void SetPatrolPath(List<string> param0, bool param1)
	{
		List<Vector3> list = new List<Vector3>();
		bool patrolLoop = param1;
		if (param0 == null)
		{
			return;
		}
		for (int i = 0; i < param0.Count; i++)
		{
			WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[param0.get_Item(i)];
			if (worldMarker != null)
			{
				Vector3 position = worldMarker.CachedTrans.position;
				list.Add(position);
			}
		}
		_patrolPoints = list;
		_patrolLoop = patrolLoop;
	}

	public void SetSelfVisible(bool is_visible)
	{
		BindChar.ActiveModel.Show(is_visible);
	}

	public bool ApplyToUseSkill(int in_skillIdx, bool isHighPriority, bool unNeedWaitAILoop)
	{
		if (!IsSkillInAttackFlow(in_skillIdx))
		{
			return false;
		}
		string text = in_skillIdx.ToString();
		if (!_dictSkillCounter.ContainsKey(text))
		{
			return false;
		}
		PolicyCombo policyCombo;
		if (_interruptCombo.IsNullOrEmpty())
		{
			StagePolicy stagePolicy = GetCurStage()?.curPolicy;
			if (stagePolicy == null)
			{
				return false;
			}
			InPolicy = stagePolicy.name;
			policyCombo = stagePolicy.curCombo;
		}
		else
		{
			policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == _interruptCombo);
		}
		if (policyCombo == null)
		{
			return false;
		}
		policyCombo.running = true;
		IsHighPriority = isHighPriority;
		if (policyCombo.idx == policyCombo.skillIdxs.Count - 1)
		{
			IsNeedWaitAILoop = !unNeedWaitAILoop;
		}
		SkillChose = in_skillIdx;
		float counterValue = GetCounterValue(text, CounterParam.CountLimitSet);
		SetCounterValue(text, CounterParam.Counter, counterValue);
		IsRunTo = 0;
		InCombo = policyCombo.name;
		return true;
	}

	public bool CheckFindUseCurrent()
	{
		if (_searchTarget != null && (IsCombaterValid(_searchTarget) || !_searchTarget.BindChar.Active))
		{
			SetSearchTarget(null);
		}
		return _searchTarget != null;
	}

	public string TryParseFloatToString(float ParamFloat)
	{
		return ParamFloat.ToString();
	}

	public string TryParseIntToString(int ParamInt)
	{
		return ParamInt.ToString();
	}

	public float TryParseStringToFloat(string ParamString)
	{
		float result = 0f;
		float.TryParse(ParamString, out result);
		return result;
	}

	public int TryParseStringToInt(string ParamString)
	{
		int result = 0;
		int.TryParse(ParamString, out result);
		return result;
	}

	public void FindRandomTarget(bool include_neutral, bool is_coercion)
	{
		if (is_coercion || !IsCombaterValid(_searchTarget) || _searchTarget == Self.Owner)
		{
			_candidates1.Clear();
			_candidates2.Clear();
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(_bindChar, include_neutral, ref _candidates1);
			FindSearchTargets(_candidates1, _candidates2);
			DCombater searchTarget = null;
			if (_candidates2.Count > 0)
			{
				searchTarget = _candidates2.get_Item(Singleton<DCombatManager>.Get().Random(_candidates2.Count));
			}
			SetSearchTarget(searchTarget);
		}
	}

	public int RandomNum(int maxNum)
	{
		if (maxNum < 10000)
		{
			return Singleton<DCombatManager>.Get().Random(Mathf.Max(0, maxNum));
		}
		return Singleton<DCombatManager>.Get().Random(10000);
	}

	public void requestStop()
	{
		Self.RequestStop();
	}

	public void ApplyToInvokeCounter()
	{
		Singleton<SignalManager>.Get().Find<Signal_Combat_CanInvokeCounterApply_request>()?.Invoke(Self);
	}

	public void ApplyToFinishInvokeCounter()
	{
		Singleton<SignalManager>.Get().Find<Signal_Combat_CanInvokeCounterApply_remove>()?.Invoke(Self);
	}

	public void ApplyToAttack()
	{
		Singleton<SignalManager>.Get().Find<Signal_Combat_AttackApply_request>()?.Invoke(Self);
	}

	public void ApplyToFinishAttack()
	{
		Singleton<SignalManager>.Get().Find<Signal_Combat_AttackApply_remove>()?.Invoke(Self);
	}

	public void MoveToTarget(ref Vector3 param0)
	{
		if (BindChar != null)
		{
			Self.InChasing = true;
		}
		if (GetTargetDistance(_searchTarget) <= 0f)
		{
			Self.RequestStop();
			return;
		}
		Vector3 towardDir = GetTowardDir(_searchTarget);
		Vector3 dest = _bindChar.Position + towardDir.normalized * (towardDir.magnitude - (_searchTarget.BindChar.Data.collisionRange + _bindChar.Data.hitRange));
		if (Mathf.Abs(towardDir.magnitude - (_searchTarget.BindChar.Data.collisionRange + _bindChar.Data.hitRange)) > 0f)
		{
			GLMisc.FindNavCorner(_bindChar.Position, dest, (Vector3[] corners, bool value) =>
			{
				_inPatrol = false;
				Self.RequestMove(corners, withRunAction: true, value ? SmoothType.Immediate : SmoothType.Slow, manual: false);
			});
		}
	}

	public void MoveToTargetAdjust(Vector3 LastBias, AISmoothType AISmoothType)
	{
		if (BindChar != null)
		{
			Self.InChasing = true;
		}
		float targetDistance = GetTargetDistance(_searchTarget);
		if (targetDistance <= 0f)
		{
			Self.RequestStop();
			return;
		}
		Vector3 towardDir = GetTowardDir(_searchTarget);
		Vector3 dest = _bindChar.Position + towardDir.normalized * targetDistance;
		if (Mathf.Abs(targetDistance) > 0f)
		{
			GLMisc.FindNavCorner(_bindChar.Position, dest, (Vector3[] corners, bool value) =>
			{
				_inPatrol = false;
				Self.RequestMove(corners, withRunAction: true, value ? int.MaxValue : SmoothTypeTranslate(AISmoothType), manual: false);
			});
		}
	}

	public void MoveToTargetRandomPoint(ref TargetType in_TargetType, float in_minSearchRange, float in_maxSearchRange, int in_turnAngle, int in_searchAngle)
	{
		bool canMoveTo = false;
		List<Vector3> list = new List<Vector3>();
		DCombater dC = getDC(in_TargetType);
		if (IsCombaterValid(dC))
		{
			list = GetNavMeshPointNearbyTarget(in_TargetType, in_minSearchRange, in_maxSearchRange, in_turnAngle, in_searchAngle, 1, out canMoveTo);
		}
		if (!canMoveTo)
		{
			Self.RequestStop();
		}
		if (BindChar != null)
		{
			Self.InChasing = true;
		}
		if (list.Count <= 0)
		{
			return;
		}
		Vector3 dest = list.get_Item(0);
		if (Mathf.Abs(dest.magnitude) > 0f)
		{
			GLMisc.FindNavCorner(_bindChar.Position, dest, (Vector3[] corners, bool value) =>
			{
				_inPatrol = false;
				Self.RequestMove(corners, withRunAction: true, value ? SmoothType.Immediate : SmoothType.Fatest, manual: false);
			});
		}
	}

	public void SetPatrolFarawayFromTarget(TargetType in_targetType)
	{
	}

	public void Tutorial_UI_Highlight(string ui_name, string anchor_point)
	{
		GameObject gameObject = null;
		UIBase uI = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(ui_name);
		gameObject = ((!(uI != null)) ? GameObject.Find(ui_name) : uI.gameObject);
		if (gameObject == null)
		{
			Debug.LogError("can't find ui:" + ui_name + "|" + anchor_point);
			return;
		}
		Transform transform = UI_Tutorial.RecursiveFindChild(gameObject.transform, anchor_point);
		if (transform == null)
		{
			Debug.LogError("can't find node:" + ui_name + "|" + anchor_point);
			return;
		}
		CommonEffect commonEffect = GLMisc.PlayUIEffect("", transform);
		if (commonEffect != null)
		{
			Misc.SetLayer(commonEffect.gameObject, transform.gameObject.layer);
		}
	}

	public void SetCounterValue(string CounterKey, CounterParam ParamType, float ValueSet)
	{
		DoSetCounterValue(CounterKey, ParamType, ValueSet);
	}

	public void SetRandomPatrolPathNearby(float in_minSearchRange, float in_maxSearchRange, int in_forceAngle, int in_searchAngle, int in_sampleCount, bool in_loop)
	{
		bool canMoveTo = false;
		in_sampleCount = Math.Max(1, in_sampleCount);
		List<Vector3> list = new List<Vector3>();
		DCombater dC = getDC(TargetType.Self);
		if (IsCombaterValid(dC))
		{
			list = GetNavMeshPointNearbyTarget(TargetType.Self, in_minSearchRange, in_maxSearchRange, in_forceAngle, in_searchAngle, in_sampleCount, out canMoveTo);
		}
		if (list.Count > 0 && canMoveTo)
		{
			_patrolPoints = list;
			_patrolLoop = in_loop;
		}
	}

	public void Summon_monster(string group_name, int monster_id, string marker_name, float delay_time, int camp_num)
	{
		if (string.IsNullOrEmpty(marker_name))
		{
			Debug.LogError("null or empty marker name");
			return;
		}
		WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[marker_name];
		if (worldMarker == null)
		{
			Debug.LogError("fail to found marker: " + marker_name);
			return;
		}
		CharacterGroup.Create(group_name, (Camp)camp_num, new GroupMember[1]
		{
			new GroupMember
			{
				CharacterID = monster_id,
				Token = _bindChar.RemoteSerial,
				DelayTime = delay_time,
				MarkerPos = worldMarker.CachedTrans.position,
				MarkerRot = worldMarker.CachedTrans.rotation
			}
		}, CharacterTag.Zero, null);
	}

	public bool CheckExistTargetType(TargetType target_type)
	{
		if (IsCombaterValid(_searchTarget))
		{
			switch (target_type)
			{
			case TargetType.Self:
				return _searchTarget == Self;
			case TargetType.Hostile:
				return _searchTarget.Camp != Self.Camp;
			case TargetType.Ally:
				return _searchTarget.Camp == Self.Camp;
			case TargetType.Master:
				return _searchTarget == Self.Owner;
			case TargetType.Player:
				return _searchTarget.IsPlayer;
			case TargetType.Summon:
			{
				List<DCombater> combaters = new List<DCombater>();
				Singleton<DCombatManager>.Get().GetValidCombatersByOwner(Self, ref combaters);
				return combaters.Contains(_searchTarget);
			}
			default:
				return false;
			}
		}
		return false;
	}

	public bool CheckExistTarget(int target_type)
	{
		return IsCombaterValid(_searchTarget);
	}

	public bool IsTargetaAfterBorn()
	{
		if (_searchTarget != null && _searchTarget.BindChar != null)
		{
			return _searchTarget.BindChar.IsBornDelayPass();
		}
		return false;
	}

	public void Reset_IsWeakened(bool WeakenedState)
	{
		IsWeakened = WeakenedState;
	}

	public void FaceToTarget(ref Vector3 Target, int TurnSmooth)
	{
		if (BindChar != null)
		{
			Self.InChasing = true;
		}
		Vector3 towardDir = GetTowardDir(_searchTarget);
		Self.RequestTurn(towardDir, (TurnSmooth > 0) ? TurnSmooth : int.MaxValue);
	}

	public bool CheckParamStringNullOrEmpty(string in_string)
	{
		return in_string.IsNullOrEmpty();
	}

	public AISupportSkillSelected getAISupportSkillSelected(int skill_Idx, string skill_alias)
	{
		if (_bindChar == null || Self.InvalidOrFail)
		{
			return null;
		}
		if (AISupportSkillChoose != null && AISupportSkillChoose.Count > 0)
		{
			if (!skill_alias.IsNullOrEmpty())
			{
				return AISupportSkillChoose.Find((AISupportSkillSelected x) => x.skillAlias.LineSpliteContain_and(skill_alias) && AISupportSkillAliasCheck(x, skill_alias));
			}
			return AISupportSkillChoose.Find((AISupportSkillSelected x) => x.skillIdx == skill_Idx);
		}
		return null;
	}

	public bool AISupportSkillAliasCheck(AISupportSkillSelected selectedSkill, string in_skillAlias)
	{
		bool result = false;
		if (!in_skillAlias.IsNullOrEmpty() && selectedSkill != null)
		{
			result = in_skillAlias switch
			{
				"Dodge" => selectedSkill.skillType == 2, 
				"NormalAttack" => selectedSkill.skillType == 1, 
				"LongPress" => selectedSkill.skillType == 10, 
				"Ougi" => selectedSkill.skillType == 5, 
				_ => true, 
			};
		}
		return result;
	}

	private Stage GetCurStage()
	{
		if (InStage == -1)
		{
			Debug.LogError("InStage == -1");
			return null;
		}
		if (InStage >= _stages.Count)
		{
			Debug.LogError($"InStage({InStage}) >= _stages.Count({_stages.Count})");
			return null;
		}
		return _stages.get_Item(InStage);
	}

	private void DoToNextSkill()
	{
		if (_interruptCombo.IsNullOrEmpty())
		{
			Stage curStage = GetCurStage();
			if (curStage == null)
			{
				return;
			}
			StagePolicy curPolicy = curStage.curPolicy;
			PolicyCombo curCombo = curPolicy.curCombo;
			curCombo.idx++;
			if (curCombo.idx >= curCombo.skillIdxs.Count)
			{
				curCombo.idx = -1;
				curCombo.running = false;
				if (!_waitInterruptCombo.IsNullOrEmpty())
				{
					_interruptCombo = _waitInterruptCombo;
					_waitInterruptCombo = null;
				}
				curPolicy.idx2 = 0;
				curPolicy.idx++;
				if (curPolicy.idx >= curPolicy.combos.Count)
				{
					curPolicy.idx = 0;
				}
			}
		}
		else
		{
			PolicyCombo policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == _interruptCombo);
			policyCombo.idx++;
			if (policyCombo.idx >= policyCombo.skillIdxs.Count)
			{
				policyCombo.idx = -1;
				policyCombo.running = false;
				_interruptCombo = null;
			}
		}
	}

	private void ForceStopCombo(string name)
	{
		PolicyCombo policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == name);
		if (policyCombo != null)
		{
			policyCombo.idx = -1;
			policyCombo.running = false;
		}
	}

	private void ComboForceToLastStep()
	{
		PolicyCombo policyCombo = _policyCombos.Find((PolicyCombo x) => x.name == InCombo);
		if (policyCombo != null)
		{
			policyCombo.idx = policyCombo.skillIdxs.Count - 1;
			policyCombo.running = false;
		}
	}

	private void ForceStopPolicy()
	{
		Stage curStage = GetCurStage();
		if (curStage == null)
		{
			return;
		}
		StagePolicy curPolicy = curStage.curPolicy;
		if (curPolicy == null)
		{
			return;
		}
		curPolicy.idx = 0;
		curPolicy.idx2 = 0;
		foreach (List<PolicyCombo> combo in curPolicy.combos)
		{
			foreach (PolicyCombo item in combo)
			{
				item.idx = -1;
				item.running = false;
			}
		}
	}

	private int GetCurComboCount()
	{
		Stage curStage = GetCurStage();
		if (curStage == null)
		{
			return 0;
		}
		StagePolicy curPolicy = curStage.curPolicy;
		return curPolicy.combos.get_Item(curPolicy.idx).Count;
	}

	private int GetPolicyComboIndex()
	{
		return GetCurStage()?.curPolicy.idx ?? (-1);
	}

	private void PolicyFinishCombos()
	{
		Stage curStage = GetCurStage();
		if (curStage == null)
		{
			return;
		}
		StagePolicy curPolicy = curStage.curPolicy;
		foreach (PolicyCombo item in curPolicy.combos.get_Item(curPolicy.idx))
		{
			item.idx = -1;
			item.running = false;
		}
		curPolicy.idx++;
		curPolicy.idx2 = 0;
		if (curPolicy.idx >= curPolicy.combos.Count)
		{
			curPolicy.idx = 0;
		}
	}

	private bool AttackByAI(int skillIndex, DCombatDefine.SkillInvoke invoke)
	{
		if (BindChar != null)
		{
			Self.InChasing = true;
		}
		Skill[] selected = _bindChar.SkillSystem.Selected;
		if (0 > skillIndex || skillIndex >= selected.Length)
		{
			return false;
		}
		Skill skill = selected[skillIndex];
		if (skill == null || _searchTarget == null)
		{
			return false;
		}
		bool flag = false;
		DCombater self = Self;
		if (self != null && skill.EntryAction != null)
		{
			flag = self.RequestAttack(skill.EntryAction, invoke);
			if (flag && skill.Data != null && skill.Data.type == 10)
			{
				SSReport.ssReportDungeon.longPress_auto++;
			}
		}
		return flag;
	}

	private bool FindOptimalPosition(Character character, Vector3 dest, ref Vector3 lastBias, out Vector3 result)
	{
		float num = 5f;
		float a = 0.1f;
		bool result2 = false;
		result = character.Position;
		Vector3 vector = dest - result;
		float magnitude = vector.magnitude;
		if (magnitude > 0f)
		{
			Vector3 zero = Vector3.zero;
			_candidates1.Clear();
			Singleton<DCombatManager>.Get().GetValidAlliedCombaters(character, ref _candidates1);
			for (int i = 0; i < _candidates1.Count; i++)
			{
				DCombater dCombater = _candidates1.get_Item(i);
				if (CheckCollision(dCombater.BindChar, out var safeMove))
				{
					zero += safeMove;
				}
			}
			vector.Normalize();
			if (Vector3.Dot(vector, zero) < 0f)
			{
				Vector3 vector2 = Vector3.Project(zero.normalized, Quaternion.AngleAxis(90f, Vector3.up) * vector);
				if (Vector3.Dot(lastBias, zero) >= 0f)
				{
					lastBias = vector2;
				}
				else
				{
					result2 = true;
					vector2 = lastBias;
				}
				result += vector2 * num;
			}
			result += vector * Mathf.Min(num, Mathf.Max(a, magnitude));
			Vector3 position = character.Position;
			if (result != position)
			{
				result = GLMisc.FindNavValidPoint(position, result, 5f);
			}
		}
		return result2;
	}

	private List<Vector3> GetNavMeshPointNearbyTarget(TargetType targetType, float minSearchRange, float maxSearchRange, int turnAngel, int searchAngel, int sampleCount, out bool canMoveTo)
	{
		List<Vector3> result = new List<Vector3>();
		List<Vector3> list = new List<Vector3>();
		minSearchRange = Math.Max(1f, minSearchRange);
		maxSearchRange = Math.Max(minSearchRange + 0.5f, maxSearchRange);
		turnAngel = ((turnAngel < 0) ? (360 - turnAngel % 360) : (turnAngel % 360));
		searchAngel = ((searchAngel < 0) ? (360 - searchAngel % 360) : (searchAngel % 360));
		searchAngel = ((searchAngel == 0) ? 360 : searchAngel);
		searchAngel = Math.Max(1, searchAngel);
		sampleCount = Math.Max(1, sampleCount);
		canMoveTo = false;
		DCombater dC = getDC(targetType);
		if (dC == null || dC.InvalidOrFail)
		{
			return result;
		}
		Vector3 position = dC.BindChar.Position;
		Vector3 eulerAngles = (Quaternion.AngleAxis(turnAngel - searchAngel / 2, Vector3.up) * dC.BindChar.Rotation).eulerAngles;
		float[] array = Misc.Shuffle(getFloatArray(sampleCount, eulerAngles.y, searchAngel / sampleCount));
		float[] array2 = Misc.Shuffle(getFloatArray(sampleCount, (maxSearchRange - minSearchRange) / (float)sampleCount, (maxSearchRange - minSearchRange) / (float)sampleCount));
		if (array != null && array.Length >= sampleCount && array2 != null && array2.Length >= sampleCount)
		{
			for (int i = 0; i < sampleCount; i++)
			{
				Vector3 vector = new Vector3(0f, 0f, array2[i]);
				float angle = (array[i] + eulerAngles.y) % 360f;
				Vector3 vector2 = position + Quaternion.AngleAxis(angle, eulerAngles) * vector;
				if (GLMisc.CheckNavValidPoint(vector2, 0.1f, 1, out var _))
				{
					int sCENE_BLOCK_MASK_SCENE_AND_TERRAIN = DCombatBulletSkill.SCENE_BLOCK_MASK_SCENE_AND_TERRAIN;
					sCENE_BLOCK_MASK_SCENE_AND_TERRAIN |= 0x8000000;
					if (!Physics.Raycast(position + new Vector3(0f, 0.4f, 0f), (vector2 - position).normalized, out var _, Vector3.Distance(vector2, position), sCENE_BLOCK_MASK_SCENE_AND_TERRAIN))
					{
						list.Add(vector2);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			result = list;
			canMoveTo = true;
		}
		return result;
	}

	private float[] getFloatArray(int arrayLength, float startNum, float deltaAdd)
	{
		float[] array = new float[0];
		if (arrayLength > 0)
		{
			for (int i = 0; i < arrayLength; i++)
			{
				array = new List<float>(array) { deltaAdd * (float)i }.ToArray();
			}
		}
		return array;
	}

	private void SetBuffCharAliasPaire(List<string> in_strGroup, List<BuffCharAliasPaire> settingData)
	{
		if (in_strGroup == null || in_strGroup.Count <= 0 || settingData == null)
		{
			return;
		}
		foreach (string item in in_strGroup)
		{
			string[] array = item.Split('=');
			if (array.Length != 2 || !int.TryParse(array[0], out var BuffId) || array[1].IsNullOrEmpty())
			{
				continue;
			}
			if (settingData.Find((BuffCharAliasPaire x) => x.buffID == BuffId) != null)
			{
				Debug.LogError("========BuffCharAliasPaire check buff exists:", BuffId);
				continue;
			}
			BuffCharAliasPaire buffCharAliasPaire = new BuffCharAliasPaire();
			if (!array[1].IsNullOrEmpty())
			{
				buffCharAliasPaire.buffID = BuffId;
				buffCharAliasPaire.charAlias = array[1];
				settingData.Add(buffCharAliasPaire);
			}
		}
	}

	private void AddBuffByCharAlias(TargetType targetType, List<BuffCharAliasPaire> settingData, bool isBuffGroup)
	{
		DCombater dC = getDC(targetType);
		if (dC?.Data == null || !dC.Alive || settingData == null || settingData.Count <= 0 || dC.Data.alias.IsNullOrEmpty())
		{
			return;
		}
		foreach (BuffCharAliasPaire settingDatum in settingData)
		{
			if (dC.Data.alias.LineSpliteContain_or(settingDatum.charAlias))
			{
				if (isBuffGroup)
				{
					dC.Core.AddBuffGroup(settingDatum.buffID, 0f);
				}
				else
				{
					dC.Core.AddBuff(settingDatum.buffID, 0f);
				}
			}
		}
	}

	private void AddPatrolViewBuffByDungeonSettings(List<BuffCharAliasPaire> settingData, bool isBuffGroup)
	{
		DCombater dC = getDC(TargetType.Self);
		if (!(dC?.BindChar?.ActiveModel != null) || dC?.BindChar?.DdgnExtrInfo == null || dC == null || !dC.Alive || settingData == null || settingData.Count <= 0)
		{
			return;
		}
		EnumDdgnExtralnfoMode_PatrolViewType enumDdgnExtralnfoMode_PatrolViewType = (EnumDdgnExtralnfoMode_PatrolViewType)dC.BindChar.DdgnExtrInfo.ParamInts[0];
		string text = enumDdgnExtralnfoMode_PatrolViewType.ToString();
		if (text.IsNullOrEmpty())
		{
			return;
		}
		foreach (BuffCharAliasPaire settingDatum in settingData)
		{
			if (text.LineSpliteContain_or(settingDatum.charAlias))
			{
				if (isBuffGroup)
				{
					dC.Core.AddBuffGroup(settingDatum.buffID, 0f);
				}
				else
				{
					dC.Core.AddBuff(settingDatum.buffID, 0f);
				}
			}
		}
	}

	private DCombater getDC(TargetType TargetType, int targetIdx = 0)
	{
		_candidates1.Clear();
		_candidates2.Clear();
		switch (TargetType)
		{
		case TargetType.Self:
			return Self;
		case TargetType.Target:
			return _searchTarget;
		case TargetType.Player:
			Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Red, ref _candidates1);
			FindSearchTargets(_candidates1, _candidates2);
			return _candidates2.Find((DCombater x) => x.IsPlayer);
		case TargetType.Ally:
			Singleton<DCombatManager>.Get().GetValidAlliedCombaters(Self.BindChar, ref _candidates1);
			FindSearchTargets(_candidates1, _candidates2);
			return _candidates2.get_Item(targetIdx);
		case TargetType.Hostile:
			Singleton<DCombatManager>.Get().GetValidHostileCombaters(Self.BindChar, withNeutral: false, ref _candidates1);
			FindSearchTargets(_candidates1, _candidates2);
			return _candidates2.get_Item(targetIdx);
		case TargetType.Master:
			return Self.Owner;
		case TargetType.Summon:
			Singleton<DCombatManager>.Get().GetValidCombatersByOwner(Self, ref _candidates1);
			return _candidates1.get_Item(targetIdx);
		default:
			return _searchTarget;
		}
	}

	private int SmoothTypeTranslate(AISmoothType AISmoothType)
	{
		int num = 0;
		return ((int)AISmoothType) switch
		{
			0 => 0, 
			1 => 90, 
			2 => 270, 
			3 => 360, 
			4 => 720, 
			5 => 3600, 
			_ => int.MaxValue, 
		};
	}

	private List<string> GetGenParam()
	{
		List<string> result = new List<string>();
		if (Self.BindChar != null && Self.BindChar.DdgnExtrInfo != null && !Self.BindChar.DdgnExtrInfo.CommonParam.IsNullOrEmpty())
		{
			result = Self.BindChar.DdgnExtrInfo.CommonParam.ParseCommonStrFromStr_cache();
		}
		return result;
	}
}
