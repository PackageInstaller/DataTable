using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigSummonBehaviorData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 226;

	public Hash128Key fingerprint => new Hash128Key(5769624271179318953uL, 13193146162187928833uL);

	public MyVector3 rotOffset => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public Vector3 summonEffectOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 24);

	public Vector3 summonEffectScale => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 36);

	public Vector3 itemHpBarOffset => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 48);

	public VString mediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 60);

	public string mediaPackName => mediaPackNameVS.value;

	public VString dieEffectMediaPackVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 64);

	public string dieEffectMediaPack => dieEffectMediaPackVS.value;

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 68);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public VString effectPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 72);

	public string effectPath => effectPathVS.value;

	public VString dieStateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 76);

	public string dieStateName => dieStateNameVS.value;

	public VString recordPositionIndexVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 80);

	public string recordPositionIndex => recordPositionIndexVS.value;

	public ConfigArray<MyVector3> spawnVector3s => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 84);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 88);

	public ConfigArray<MyVector3> attributeData => AzurConfigReadHelper.ReadArray<MyVector3>(_pointerOffset, 92);

	public DeadStateArgs.EEffectStageType dieEffectStageType => (DeadStateArgs.EEffectStageType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 96);

	public ESummonCountType summonCountType => (ESummonCountType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 100);

	public ESummonInheritTargetType summonInheritTargetType => (ESummonInheritTargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public ESummonInheritType summonInheritType => (ESummonInheritType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public ESummonPointType summonPointType => (ESummonPointType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public ESummonPositionType summonPositionType => (ESummonPositionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public ESummonedEntityType summonEntityType => (ESummonedEntityType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int dieFadeDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public int summonDelayTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 152);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 156);

	public int summonUnitId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 160);

	public int dieWithChangeHeroSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 164);

	public int summonLifeTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 168);

	public int summonCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 172);

	public int summonTotalMaxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 176);

	public int dieOutTimeSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 180);

	public int dieOutMaxCountSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 184);

	public int summonLevel => AzurConfigReadHelper.ReadInt32(_pointerOffset, 188);

	public int dieWithOwnerSkill => AzurConfigReadHelper.ReadInt32(_pointerOffset, 192);

	public float yOffset => AzurConfigReadHelper.ReadSingle(_pointerOffset, 196);

	public float capsuleHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 200);

	public float capsuleRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 204);

	public bool yAxisRotFreeze => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 208);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 209);

	public bool isCombo => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 210);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 211);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 212);

	public bool dieWithOwner => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 213);

	public bool dieWithOutBattle => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 214);

	public bool dieWithChangeHero => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 215);

	public bool useFindPoint => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 216);

	public bool itemUseHpBar => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 217);

	public bool needSummonLevel => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 218);

	public bool followOwnerControl => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 219);

	public bool customDieEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 220);

	public bool isSkillBornShow => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 221);

	public bool ground => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 222);

	public bool xAxisRotFreeze => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 223);

	public bool zAxisRotFreeze => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 224);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 225);

	public static bool operator ==(ConfigSummonBehaviorData a, ConfigSummonBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSummonBehaviorData a, ConfigSummonBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSummonBehaviorData? a, ConfigSummonBehaviorData? b)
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

	public static bool operator !=(ConfigSummonBehaviorData? a, ConfigSummonBehaviorData? b)
	{
		return !(a == b);
	}
}
