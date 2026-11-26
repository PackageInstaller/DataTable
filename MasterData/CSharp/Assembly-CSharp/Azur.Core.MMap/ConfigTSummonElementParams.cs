using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigTSummonElementParams : IAzurConfig, IConfigTElementParams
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

	public int bodySize => 271;

	public Hash128Key fingerprint => new Hash128Key(12732545985914850052uL, 10657526117689717433uL);

	public MyVector3 rotOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public Vector3 summonEffectOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public Vector3 summonEffectScale => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 36);

	public Vector3 itemHpBarOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 48);

	public EEntityTypeFilter affectedEntityType => (EEntityTypeFilter)AzurConfigReadHelper.ReadInt64(_pointerOffset, 60);

	public long affectedEntityTypeData => AzurConfigReadHelper.ReadInt64(_pointerOffset, 68);

	public VString elementNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 76);

	public string elementName => elementNameVS.value;

	public VString summonEffectMediaPackVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 80);

	public string summonEffectMediaPack => summonEffectMediaPackVS.value;

	public VString elementIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 84);

	public string elementIndex => elementIndexVS.value;

	public VString effectVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 88);

	public string effect => effectVS.value;

	public VString groupGuidVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 92);

	public string groupGuid => groupGuidVS.value;

	public VString describeVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 96);

	public string describe => describeVS.value;

	public ConfigArray<Vector3Int> attributeData => AzurConfigReadHelper.ReadArray<Vector3Int>(_pointerOffset, 100);

	public ConfigArray<int> functionParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 104);

	public ConfigArray<ConfigElementEffect> baseEffectParams => AzurConfigReadHelper.ReadArray<ConfigElementEffect>(_pointerOffset, 108);

	public ConfigArray<int> cancelWithTags => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 112);

	public ConfigArray<int> types => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 116);

	public ConfigArray<MyVector3> summonPoints => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 120);

	public ConfigArray<int> baseIntParams => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 124);

	public ConfigArray<MyVector3> customVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 128);

	public ConfigFormulaParams formulaParams => new ConfigFormulaParams
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 132)
	};

	public ECombineType combineType => (ECombineType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public EElementClearType clearType => (EElementClearType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public EElementInheritType inheritType => (EElementInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public EElementType elementType => (EElementType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public EExecuteTargetType executeTargetType => (EExecuteTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public TElementParams.EKiBoApplyType kiBoApplyType => (TElementParams.EKiBoApplyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public ESummonCountType summonCountType => (ESummonCountType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public ESummonInheritTargetType summonInheritTargetType => (ESummonInheritTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public ESummonInheritType summonInheritType => (ESummonInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public ESummonPositionType summonPositionType => (ESummonPositionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public ESummonPropertyType summonPropertyType => (ESummonPropertyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public ESummonedEntityType summonType => (ESummonedEntityType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int mutuallyExclusiveId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public int stateType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public int combineNumber => AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public int areaType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 196);

	public int maxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 200);

	public int summonUnitId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 204);

	public int summonDelayTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 208);

	public int summonLifeTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 212);

	public int summonCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 216);

	public int summonTotalMaxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 220);

	public int dieOutTimeSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 224);

	public int dieOutMaxCountSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 228);

	public int dieWithChangeHeroSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 232);

	public int elementConfigId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 236);

	public int summonPointType => AzurConfigReadHelper.ReadInt32(_pointerOffset, 240);

	public int dieWithOwnerSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 244);

	public float capsuleRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 248);

	public float capsuleHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 252);

	public bool isCombo => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 256);

	public bool useBulletRot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 257);

	public bool snapshot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 258);

	public bool followOwnerControl => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 259);

	public bool itemUseHpBar => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 260);

	public bool dieWithOwner => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 261);

	public bool dieWithOutBattle => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 262);

	public bool dieWithChangeHero => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 263);

	public bool isGetTargetList => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 264);

	public bool isLasting => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 265);

	public bool autoGenerateTags => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 266);

	public bool exitBattleClear => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 267);

	public bool ground => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 268);

	public bool useFindPoint => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 269);

	public bool isSkillBornShow => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 270);

	public static bool operator ==(ConfigTSummonElementParams a, ConfigTSummonElementParams b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigTSummonElementParams a, ConfigTSummonElementParams b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigTSummonElementParams? a, ConfigTSummonElementParams? b)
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

	public static bool operator !=(ConfigTSummonElementParams? a, ConfigTSummonElementParams? b)
	{
		return !(a == b);
	}
}
