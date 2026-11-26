using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTAreaElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 177;

	public Hash128Key fingerprint => new Hash128Key(11723359635149315086uL, 12648893607241668432uL);

	public Vector3 Offset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 HalfSize => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 24);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 32);

	public long TargetType => AzurConfigReadHelper.ReadInt64(_pointerOffset, 40);

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 48);

	public string elementIndex => elementIndexVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 52);

	public string groupGuid => groupGuidVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 56);

	public string describe => describeVS.value;

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 60);

	public string elementName => elementNameVS.value;

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 64);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 68);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 72);

	public ConfigArray<ConfigElementAddStruct> ElementAddListWithoutDelete => AzurConfigReadHelper.ReadArray<ConfigElementAddStruct>(_pointerOffset, 76);

	public ConfigArray<ConfigElementAddStruct> ElementAddListWithDelete => AzurConfigReadHelper.ReadArray<ConfigElementAddStruct>(_pointerOffset, 80);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 84);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 88);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 92);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 96)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public TAreaElementParams.EShapeType ShapeType => (TAreaElementParams.EShapeType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int CheckInterval => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int Duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public float Height => AzurConfigReadHelper.ReadSingle(_pointerOffset, 160);

	public float Radius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 164);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 168);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 169);

	public bool OnlyAffectTargetsInBattle => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 170);

	public bool InjectOnEnter => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 171);

	public bool OnGround => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 172);

	public bool FollowWithY => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 173);

	public bool FollowWithXZ => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 174);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 175);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 176);

	public static bool operator ==(ConfigTAreaElementParams a, ConfigTAreaElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTAreaElementParams a, ConfigTAreaElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTAreaElementParams? a, ConfigTAreaElementParams? b)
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

	public static bool operator !=(ConfigTAreaElementParams? a, ConfigTAreaElementParams? b)
	{
		return !(a == b);
	}
}
