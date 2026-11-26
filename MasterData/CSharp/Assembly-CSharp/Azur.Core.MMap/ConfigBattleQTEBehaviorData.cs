using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.QTE;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigBattleQTEBehaviorData : IAzurConfig, IConfigSkillBehaviorData
{
	private int _pointerOffset;

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 123;

	public Hash128Key fingerprint => new Hash128Key(2135255471626307129uL, 17321681024931333173uL);

	public Vector2 prefabAnchoredPosition => AzurConfigReadHelper.Read<Vector2>(_pointerOffset, 0);

	public VString qtePrefabPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string qtePrefabPath => qtePrefabPathVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 12);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<UObjectId> successElementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 16);

	public ConfigArray<UObjectId> failureElementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 20);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 24);

	public BattleQTEInputType inputType => (BattleQTEInputType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public BattleQTEResultAction failureAction => (BattleQTEResultAction)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public BattleQTEResultAction successAction => (BattleQTEResultAction)AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public BattleQTEResultExecuteTiming resultExecuteTiming => (BattleQTEResultExecuteTiming)AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public BattleQTETimeScaleMode timeScaleMode => (BattleQTETimeScaleMode)AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public QTERuntimeOperationMode operationMode => (QTERuntimeOperationMode)AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public TimeScalePriority timeScalePriority => (TimeScalePriority)AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 76);

	public int failureSubSkillIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 80);

	public int successSubSkillIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 84);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 88);

	public float qteDuration => AzurConfigReadHelper.ReadSingle(_pointerOffset, 92);

	public float qteTimeScale => AzurConfigReadHelper.ReadSingle(_pointerOffset, 96);

	public float targetProgress => AzurConfigReadHelper.ReadSingle(_pointerOffset, 100);

	public float clickIncreaseValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 104);

	public float autoDecreasePerSecond => AzurConfigReadHelper.ReadSingle(_pointerOffset, 108);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 112);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 113);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 114);

	public bool blockSkill => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 115);

	public bool blockEvade => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 116);

	public bool blockAttack => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 117);

	public bool blockMove => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 118);

	public bool enableTimeScale => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 119);

	public bool waitPresentationBeforeDispatchResult => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 120);

	public bool blockCountermeasures => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 121);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 122);

	public static bool operator ==(ConfigBattleQTEBehaviorData a, ConfigBattleQTEBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBattleQTEBehaviorData a, ConfigBattleQTEBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBattleQTEBehaviorData? a, ConfigBattleQTEBehaviorData? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigBattleQTEBehaviorData? a, ConfigBattleQTEBehaviorData? b)
	{
		return !(a == b);
	}
}
