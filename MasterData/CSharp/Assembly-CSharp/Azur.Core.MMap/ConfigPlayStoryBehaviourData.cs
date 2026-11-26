using Azur.Core.Collection;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigPlayStoryBehaviourData : IAzurConfig, IConfigSkillBehaviorData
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

	public int bodySize => 83;

	public Hash128Key fingerprint => new Hash128Key(3365802773615813436uL, 17086202176496034998uL);

	public Vector3 position => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 0);

	public Vector3 eulerAngle => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 12);

	public VString behaviorIndexStrVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 24);

	public string behaviorIndexStr => behaviorIndexStrVS.value;

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 28);

	public WorldConst.BattleStoryPlayCenterType CenterType => (WorldConst.BattleStoryPlayCenterType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 32);

	public TrackTargetExecutionEnvironment targetExecutionEnvironment => (TrackTargetExecutionEnvironment)AzurConfigReadHelper.ReadInt32(_pointerOffset, 36);

	public int storyID => AzurConfigReadHelper.ReadInt32(_pointerOffset, 40);

	public int frameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 44);

	public int startFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 48);

	public int behaviorIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 52);

	public int timelineGroupIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int behaviorGroupId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int monsterIdx => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int worldMapId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public int independentSkillGroup => AzurConfigReadHelper.ReadInt32(_pointerOffset, 72);

	public bool useMonsterRotation => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 76);

	public bool isMainControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 77);

	public bool isPageMaskElapse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 78);

	public bool isFormationControlBehavior => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 79);

	public bool isContinuous => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 80);

	public bool independentUse => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 81);

	public bool runOnRemote => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 82);

	public static bool operator ==(ConfigPlayStoryBehaviourData a, ConfigPlayStoryBehaviourData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigPlayStoryBehaviourData a, ConfigPlayStoryBehaviourData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigPlayStoryBehaviourData? a, ConfigPlayStoryBehaviourData? b)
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

	public static bool operator !=(ConfigPlayStoryBehaviourData? a, ConfigPlayStoryBehaviourData? b)
	{
		return !(a == b);
	}
}
