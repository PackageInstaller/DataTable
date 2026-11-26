using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.Runtime;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FsmGlobalData : IClass
{
	public int MoveDirection;

	public int LastUpVelocity;

	public int Hit;

	public int HeavyHit;

	public int KnockUp;

	public int Run;

	public int Engage;

	public int CanWaterSurface;

	public int CanGround;

	public int CanAir;

	public int ObstacleCrossing;

	public int Breaking;

	public int Swim;

	public int HookFly;

	public int Glide;

	public int FastRun;

	public int OverHurt;

	public int Rescue;

	public int isDead;

	public int OnGround;

	public int CanMove;

	public int IsEvadeBack;

	public int PartyWindArea;

	public int InBattle;

	public int IsKiboCatchAim;

	public int Flying;

	public int Dismount;

	public int OnJointStrikeSkill;

	public int CurrentMoveType;

	public int LandOnType;

	public int SocialActionId;

	public int LagTime;

	public int SkillLagTime;

	public int FlyVerticalDir;

	public int TakeOff;

	public int LandOn;

	public int Social;

	public int Idle;

	public int WeakBreak;

	public int SwimTrigger;

	public int Perform;

	public int SpecialIdle;

	public int Dead;

	public int Caress;

	public int Stand;

	public int Turn;

	public int CutStone;

	public int MoveToPoint;

	public int Ghost;

	public int Entry;

	public int HoldEgg;

	public int EggTakeUpStart;

	public int CheckWater;

	public int CheckGround;

	public int Jump;

	public int DoubleJump;

	public int Evade;

	public int FlySprint;

	public int Sprint;

	public int Skill;

	public int FlightTravelEvade;

	public int FlightTravelRush;

	public int PartyHit;

	public Dictionary<int, int> intParameters;

	public int[] intParas;

	public Dictionary<int, MyFloat> floatParameters;

	public MyFloat[] floatParas;

	public Dictionary<int, bool> boolParameters;

	public bool[] boolParas;

	public HashSet<int> triggerParameters;

	public bool[] triggerParas;

	public Dictionary<int, string> stringParameters;

	public string[] stringParas;

	public Dictionary<int, EAnimatorControllerParameterType> animatorGlobalType;

	public EAnimatorControllerParameterType[] animatorGlobalTypeParas;

	public Dictionary<int, StateNotifyType> animStates;

	public Dictionary<string, int> parameterIndexDic;

	public Dictionary<int, EAnimatorControllerParameterType> paramterTypeIndexDic;

	public HitStateArgs hitStateArgs;

	public HeavyHitStateArgs heavyHitStateArgs;

	public KnockUpStateArgs knockUpStateArgs;

	public EggTakeUpStateArgs eggTakeUpStateArgs;

	public PopperPartyStateArgs popperPartyStateArgs;

	public DeadStateArgs deadStateArgs;

	public PopperPartyBowArgs popperPartyBowArgs;

	public GuideJumpStateArgs guideJumpStateArgs;

	public AirWallRepatriateFsmArgs airWallRepatriateFsmArgs;

	public int randomPersonalIndex;

	public string currentAnimStateName;

	public string currAnimStateName;

	public StateNotifyType currentStateNotifyType;

	public bool accumulatedVelocity;

	public Vector3 customVelocity;

	public Vector3 gravityvelocity = Vector3.zero;

	public EFsmPoseType pose;

	public EFsmControlMode fsmControlMode;

	public Vector3 tankModeDir;

	public Vector3 movementDirection;

	public bool limitInputPlanar = true;

	public bool overrideInputRelativeForward;

	public Vector3 inputRelativeForward;

	public Vector2 movementInput;

	public Vector3 recordCameraValue;

	public float speedRate;

	public float fastRunSpeedRate;

	public float forwardAxisSharpness = 25f;

	public float inputDirEaseX;

	public float inputDirEaseY;

	public Vector2 inputDirEase;

	public float targetRotationAngle;

	public float rotationAngle;

	public float slopAngle;

	public float slopAngleEase;

	public float horizontalAxis;

	public float verticalAxis;

	public float targetHorizontalAxis;

	public float targetVerticalAxis;

	public float straightAngle;

	public int flyVerticalDir;

	public int flyVerticalMin = -1;

	public bool canEnterWater;

	public float lastVelocitySpeed;

	public Vector3 lastStateVelocity;

	public int npcMoveInteger;

	public float moveDirection;

	public List<int> currentStateCheckTransitionIds;

	private int m_modeIdMax;

	public float deltaTime;

	public float skillOffsetTime;

	public Quaternion rootRot = Quaternion.identity;

	public Vector3 obstacleTargetPos = Vector3.zero;

	public Vector3 obstacleSurfaceNormal = Vector3.zero;

	public Vector3 obstacleStartPos = Vector3.zero;

	public FsmParameterChangeListeners parameterChangeListeners = new FsmParameterChangeListeners();

	public Dictionary<long, List<int>> stateIdToMoveRotateModeIdDict;

	public Dictionary<int, StateMoveRotateMode> stateMoveRotateModeDict;

	public bool isOpenStackDeubg;

	public List<NewFsmRecordData> fsmRecordDataList = new List<NewFsmRecordData>();

	public ulong evadeRelatedSkillIndex { get; private set; }

	public Vector3 skillVelocity { get; set; }

	public float skillDeltaTime { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetEvadeRelatedSkillIndex(ulong evadeRelatedSkillIndex)
	{
		this.evadeRelatedSkillIndex = evadeRelatedSkillIndex;
	}

	public FsmGlobalData()
	{
		forwardAxisSharpness = 25f;
	}

	public void InitAllArray(int length)
	{
		intParas = new int[length];
		floatParas = new MyFloat[length];
		boolParas = new bool[length];
		triggerParas = new bool[length];
		stringParas = new string[length];
		animatorGlobalTypeParas = new EAnimatorControllerParameterType[length];
		intParameters = new Dictionary<int, int>();
		floatParameters = new Dictionary<int, MyFloat>();
		boolParameters = new Dictionary<int, bool>();
		triggerParameters = new HashSet<int>();
		stringParameters = new Dictionary<int, string>();
		animatorGlobalType = new Dictionary<int, EAnimatorControllerParameterType>();
		animStates = new Dictionary<int, StateNotifyType>();
		hitStateArgs = ClassManager.Get<HitStateArgs>();
		heavyHitStateArgs = ClassManager.Get<HeavyHitStateArgs>();
		knockUpStateArgs = ClassManager.Get<KnockUpStateArgs>();
		eggTakeUpStateArgs = ClassManager.Get<EggTakeUpStateArgs>();
		popperPartyStateArgs = ClassManager.Get<PopperPartyStateArgs>();
		deadStateArgs = ClassManager.Get<DeadStateArgs>();
		popperPartyBowArgs = ClassManager.Get<PopperPartyBowArgs>();
		guideJumpStateArgs = ClassManager.Get<GuideJumpStateArgs>();
		airWallRepatriateFsmArgs = ClassManager.Get<AirWallRepatriateFsmArgs>();
		parameterIndexDic = new Dictionary<string, int>();
		paramterTypeIndexDic = new Dictionary<int, EAnimatorControllerParameterType>();
		stateIdToMoveRotateModeIdDict = new Dictionary<long, List<int>>();
		stateMoveRotateModeDict = new Dictionary<int, StateMoveRotateMode>();
		gravityvelocity = Vector3.zero;
	}

	public bool GetBool(string name)
	{
		if (parameterIndexDic.ContainsKey(name))
		{
			int num = parameterIndexDic.get_Item(name);
			return boolParas[num];
		}
		return false;
	}

	public bool GetBool(int name)
	{
		if (name != -1)
		{
			return boolParas[name];
		}
		return false;
	}

	public bool GetTrigger(string name)
	{
		if (parameterIndexDic.ContainsKey(name))
		{
			int num = parameterIndexDic.get_Item(name);
			return triggerParas[num];
		}
		return false;
	}

	public bool GetTrigger(int name)
	{
		if (name != -1)
		{
			return triggerParas[name];
		}
		return false;
	}

	public MyFloat GetFloat(string name)
	{
		if (parameterIndexDic.ContainsKey(name))
		{
			int num = parameterIndexDic.get_Item(name);
			return floatParas[num];
		}
		return MyFloat.Zero;
	}

	public MyFloat GetFloat(int name)
	{
		if (name == -1)
		{
			return MyFloat.Zero;
		}
		return floatParas[name];
	}

	public int GetInteger(string name)
	{
		if (parameterIndexDic.ContainsKey(name))
		{
			int num = parameterIndexDic.get_Item(name);
			return intParas[num];
		}
		return 0;
	}

	public int GetInteger(int name)
	{
		if (name == -1)
		{
			return 0;
		}
		return intParas[name];
	}

	public string GetString(string name)
	{
		if (parameterIndexDic.ContainsKey(name))
		{
			int num = parameterIndexDic.get_Item(name);
			return stringParas[num];
		}
		return string.Empty;
	}

	public void SetBool(string name, bool value)
	{
		if (parameterIndexDic.TryGetValue(name, out var value2))
		{
			SetBool(value2, value);
		}
	}

	public void SetBool(int _index, bool value)
	{
		if (boolParas[_index] != value)
		{
			parameterChangeListeners.TriggerBoolChange(_index, value);
			boolParas[_index] = value;
		}
	}

	public int GetIndex(string name)
	{
		int value = -1;
		if (parameterIndexDic.TryGetValue(name, out value))
		{
			return value;
		}
		return -1;
	}

	public void SetFloat(string name, MyFloat value)
	{
		if (parameterIndexDic.TryGetValue(name, out var value2))
		{
			SetFloat(value2, value);
		}
	}

	public void SetFloat(int nameHash, MyFloat value)
	{
		if (!Mathf.Approximately(floatParas[nameHash], value))
		{
			parameterChangeListeners.TriggerFloatChange(nameHash, value);
			floatParas[nameHash] = value;
		}
	}

	public void SetInteger(string name, int value)
	{
		if (parameterIndexDic.TryGetValue(name, out var value2))
		{
			SetInteger(value2, value);
		}
	}

	public void SetInteger(int nameHash, int value)
	{
		if (intParas[nameHash] != value)
		{
			parameterChangeListeners.TriggerIntChange(nameHash, value);
			intParas[nameHash] = value;
		}
	}

	public void SetTrigger(string name)
	{
		if (parameterIndexDic.TryGetValue(name, out var value))
		{
			SetTrigger(value);
		}
	}

	public void SetTrigger(int nameHash)
	{
		if (!triggerParas[nameHash])
		{
			parameterChangeListeners.TriggerTriggerChange(nameHash, newValue: true);
			triggerParas[nameHash] = true;
		}
	}

	public void UnsetTrigger(string name)
	{
		if (parameterIndexDic.TryGetValue(name, out var value))
		{
			UnsetTrigger(value);
		}
	}

	public void UnsetTrigger(int nameHash)
	{
		if (nameHash != -1 && triggerParas[nameHash])
		{
			parameterChangeListeners.TriggerTriggerChange(nameHash, newValue: false);
			triggerParas[nameHash] = false;
		}
	}

	public void SetString(string name, string value = "")
	{
		if (parameterIndexDic.TryGetValue(name, out var value2) && stringParas[value2] != value)
		{
			parameterChangeListeners.TriggerStringChange(value2, value);
			stringParas[value2] = value;
		}
	}

	public void SetAnimStateType(string stateName, StateNotifyType stateType, int hashcode)
	{
		animStates.set_Item(hashcode, stateType);
		currentAnimStateName = stateName;
		currentStateNotifyType = stateType;
		if (currentStateNotifyType == StateNotifyType.PrepEnter)
		{
			currAnimStateName = stateName;
		}
	}

	public StateNotifyType GetAnimStateType(string stateName)
	{
		int hashCode = stateName.GetHashCode();
		if (animStates.TryGetValue(hashCode, out var value))
		{
			return value;
		}
		return StateNotifyType.Exit;
	}

	public void SetHitStateArgs(HitStateArgs args)
	{
		hitStateArgs.SetData(args);
	}

	public void SetHeavyHitStateArgs(HeavyHitStateArgs args)
	{
		heavyHitStateArgs.SetData(args);
	}

	public void SetKnockUpStateArgs(KnockUpStateArgs args)
	{
		knockUpStateArgs.SetData(args);
	}

	public void SetEggTakeUpStateArgs(EggTakeUpStateArgs args)
	{
		eggTakeUpStateArgs.SetData(args);
	}

	public void SetPopperPartyStateArgs(PopperPartyStateArgs args)
	{
		popperPartyStateArgs.SetData(args);
	}

	public void SetDeadStateArgs(DeadStateArgs args)
	{
		deadStateArgs.SetData(args);
	}

	public void SetPopperPartyBowArgs(PopperPartyBowArgs args)
	{
		popperPartyBowArgs.SetData(args);
	}

	public int SetStateMoveRotateMode(long stateId, StateMoveRotateMode stateMoveRotateMode)
	{
		if (!stateIdToMoveRotateModeIdDict.TryGetValue(stateId, out var value))
		{
			value = new List<int>();
			stateIdToMoveRotateModeIdDict.Add(stateId, value);
		}
		int num = m_modeIdMax++;
		stateMoveRotateModeDict.Add(num, stateMoveRotateMode);
		value.Add(num);
		return num;
	}

	public void UnSetStateMoveRotateMode(long stateId, int modeId)
	{
		if (stateIdToMoveRotateModeIdDict.TryGetValue(stateId, out var value))
		{
			value.Remove(modeId);
		}
		stateMoveRotateModeDict.Remove(modeId);
	}

	public void SetGuideJumpStateArgs(GuideJumpStateArgs args)
	{
		guideJumpStateArgs.SetData(args);
	}

	public void SetGuideJumpStateId(ulong id)
	{
		guideJumpStateArgs.SetUniqueId(id);
	}

	public void SetAirWallRepatriateFsmArgs(AirWallRepatriateFsmArgs args)
	{
		airWallRepatriateFsmArgs.SetData(args);
	}

	public List<int> GetStateMoveRotateModeIds(long stateId)
	{
		if (stateIdToMoveRotateModeIdDict.TryGetValue(stateId, out var value))
		{
			return value;
		}
		return null;
	}

	public StateMoveRotateMode GetStateMoveRotateMode(int modeId)
	{
		if (stateMoveRotateModeDict.TryGetValue(modeId, out var value))
		{
			return value;
		}
		return StateMoveRotateMode.Default;
	}

	public void ResetDeadStateArgs()
	{
		deadStateArgs.ResetData();
	}

	public void SetTankModeDir(Vector3 dir)
	{
		tankModeDir = dir;
	}

	public void ResetAllTrigger()
	{
		triggerParameters.Clear();
		for (int i = 0; i < triggerParas.Length; i++)
		{
			UnsetTrigger(i);
		}
	}

	public void OnReset()
	{
		parameterChangeListeners.ClearAll();
		intParameters.Clear();
		floatParameters.Clear();
		boolParameters.Clear();
		triggerParameters.Clear();
		animatorGlobalType.Clear();
		stringParameters.Clear();
		animStates.Clear();
		parameterIndexDic.Clear();
		paramterTypeIndexDic.Clear();
		currentAnimStateName = "";
		currAnimStateName = null;
		limitInputPlanar = true;
		pose = EFsmPoseType.Default;
		currentStateNotifyType = StateNotifyType.Exit;
		pose = EFsmPoseType.Default;
		hitStateArgs.OnReset();
		heavyHitStateArgs.OnReset();
		knockUpStateArgs.OnReset();
		eggTakeUpStateArgs.OnReset();
		popperPartyStateArgs.OnReset();
		deadStateArgs.OnReset();
		popperPartyBowArgs.OnReset();
		guideJumpStateArgs.OnReset();
		airWallRepatriateFsmArgs.OnReset();
		flyVerticalDir = 0;
		flyVerticalMin = -1;
		skillOffsetTime = 0f;
		intParameters = null;
		floatParameters = null;
		boolParameters = null;
		triggerParameters = null;
		stringParameters = null;
		animatorGlobalType = null;
		animStates = null;
		ClassManager.Free(hitStateArgs);
		hitStateArgs = null;
		ClassManager.Free(heavyHitStateArgs);
		heavyHitStateArgs = null;
		ClassManager.Free(knockUpStateArgs);
		knockUpStateArgs = null;
		ClassManager.Free(eggTakeUpStateArgs);
		eggTakeUpStateArgs = null;
		ClassManager.Free(popperPartyStateArgs);
		popperPartyStateArgs = null;
		ClassManager.Free(deadStateArgs);
		deadStateArgs = null;
		ClassManager.Free(popperPartyBowArgs);
		popperPartyBowArgs = null;
		ClassManager.Free(guideJumpStateArgs);
		guideJumpStateArgs = null;
		ClassManager.Free(airWallRepatriateFsmArgs);
		airWallRepatriateFsmArgs = null;
		parameterIndexDic = null;
		paramterTypeIndexDic = null;
	}

	public void OnReborn()
	{
		parameterChangeListeners.ClearAll();
		intParameters.Clear();
		floatParameters.Clear();
		boolParameters.Clear();
		triggerParameters.Clear();
		animatorGlobalType.Clear();
		stringParameters.Clear();
		animStates.Clear();
		parameterIndexDic.Clear();
		paramterTypeIndexDic.Clear();
		currentAnimStateName = "";
		currAnimStateName = null;
		limitInputPlanar = true;
		currentStateNotifyType = StateNotifyType.Exit;
		pose = EFsmPoseType.Default;
		flyVerticalDir = 0;
		flyVerticalMin = -1;
		skillOffsetTime = 0f;
	}
}
