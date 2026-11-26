using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigPetUltimateConfigCustomBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 212;

	public Hash128Key fingerprint => new Hash128Key(6462539029081070072uL, 14299748929097592927uL);

	public MyVector3 _petUltimateCastPoint => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 _petUltimateCastBackupPoint => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 _petUltimateCastPointAroundEnemy => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 _petUltimateCommonCemeraOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 96);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 100);

	public ConfigMyCurve _petUltimateCommonCemeraDisCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 104)
	};

	public ConfigMyCurve _petUltimateTimeSlowCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 108)
	};

	public ConfigMyCurve _petUltimateCommonCemeraFovCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 112)
	};

	public ConfigMyCurve _petUltimateCommonCemeraOffsetCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 116)
	};

	public ConfigMyCurve _petUltimateCommonCemeraVRotationCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 120)
	};

	public ConfigMyCurve _petUltimateCommonCemeraHRotationCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 124)
	};

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public float _petUltimateCommonCemeraVRotation => AzurConfigReadHelper.ReadSingle(_pointerOffset, 156);

	public float _petUltimateTimeSlowDuration => AzurConfigReadHelper.ReadSingle(_pointerOffset, 160);

	public float _petUltimateIgnoreOperateDuration => AzurConfigReadHelper.ReadSingle(_pointerOffset, 164);

	public float _petUltimateCommonCemeraPOVY => AzurConfigReadHelper.ReadSingle(_pointerOffset, 168);

	public float _petUltimateCommonCemeraPOVX => AzurConfigReadHelper.ReadSingle(_pointerOffset, 172);

	public float _petUltimateCehekcRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 176);

	public float _petUltimateCommonCemeraDuration => AzurConfigReadHelper.ReadSingle(_pointerOffset, 180);

	public float _petUltimateCommonCemeraStayTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 184);

	public float _petUltimateCommonCemeraDis => AzurConfigReadHelper.ReadSingle(_pointerOffset, 188);

	public float _petUltimateCommonCemeraResumeTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 192);

	public float _petUltimateCommonCemeraHRotation => AzurConfigReadHelper.ReadSingle(_pointerOffset, 196);

	public float _petUltimateCommonCemeraFov => AzurConfigReadHelper.ReadSingle(_pointerOffset, 200);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 204);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 205);

	public bool _isCustomedCfg => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 206);

	public bool _isGrounded => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 207);

	public bool _isPetCastPointEnemy => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 208);

	public bool _isCustomed => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 209);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 210);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 211);

	public static bool operator ==(ConfigPetUltimateConfigCustomBehaviorData a, ConfigPetUltimateConfigCustomBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigPetUltimateConfigCustomBehaviorData a, ConfigPetUltimateConfigCustomBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigPetUltimateConfigCustomBehaviorData? a, ConfigPetUltimateConfigCustomBehaviorData? b)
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

	public static bool operator !=(ConfigPetUltimateConfigCustomBehaviorData? a, ConfigPetUltimateConfigCustomBehaviorData? b)
	{
		return !(a == b);
	}
}
