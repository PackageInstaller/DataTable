using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTDisplacementElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 219;

	public Hash128Key fingerprint => new Hash128Key(2700722437708307135uL, 2747454035745283789uL);

	public Vector3 euler => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 size => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public Vector3 offsetPos => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 36);

	public EEntityTypeFilter entityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 44);

	public long entityFilterData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 52);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 60);

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 68);

	public string groupGuid => groupGuidVS.value;

	public VString bindPointVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 72);

	public string bindPoint => bindPointVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 76);

	public string elementIndex => elementIndexVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 80);

	public string elementName => elementNameVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 84);

	public string describe => describeVS.value;

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 88);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 92);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 96);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 100);

	public ConfigArray<ConfigDisplacementElementKeyFrameData> KeyFrameDatas => AzurConfigReadHelper.ReadArray<ConfigDisplacementElementKeyFrameData>(_pointerOffset, 104);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 108);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 112);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 116)
	};

	public ConfigMyCurve displacementCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 120)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public TDisplacementElementParams.EDisplacementType displacementType => (TDisplacementElementParams.EDisplacementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public TDisplacementElementParams.ELineMoveType moveType => (TDisplacementElementParams.ELineMoveType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public TDisplacementElementParams.EPositionType positionType => (TDisplacementElementParams.EPositionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public TDisplacementElementParams.ERayCastType rayCastType => (TDisplacementElementParams.ERayCastType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public ETargetType targetType => (ETargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int interruptPriority => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public int durationTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public float radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 200);

	public float speed => AzurConfigReadHelper.ReadSingle(_pointerOffset, 204);

	public float maxDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 208);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 212);

	public bool useBindPoint => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 213);

	public bool isFollowTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 214);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 215);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 216);

	public bool followDirection => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 217);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 218);

	public static bool operator ==(ConfigTDisplacementElementParams a, ConfigTDisplacementElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTDisplacementElementParams a, ConfigTDisplacementElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTDisplacementElementParams? a, ConfigTDisplacementElementParams? b)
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

	public static bool operator !=(ConfigTDisplacementElementParams? a, ConfigTDisplacementElementParams? b)
	{
		return !(a == b);
	}
}
