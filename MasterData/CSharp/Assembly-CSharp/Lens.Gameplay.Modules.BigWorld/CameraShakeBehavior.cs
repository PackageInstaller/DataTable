using System.Collections.Generic;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class CameraShakeBehavior : SkillBehaviorBase
{
	private enum CameraShakeType
	{
		Random,
		Custom,
		NoiseProfiler
	}

	private ConfigCameraShakeBehaviorData m_data;

	private EntityHandle m_entity;

	private MyVector3 m_offset = MyVector3.zero;

	private MyFloat m_amplitude = 1;

	private MyFloat m_frequency = 1;

	private MyFloat m_duration;

	private bool m_flag;

	private CameraShakeType m_shakeType;

	private List<MyVector3> m_rotationList = new List<MyVector3>(1);

	private List<MyVector3> m_offsetList = new List<MyVector3>(1);

	private List<MyVector3> m_frameDataInfoList = new List<MyVector3>(1);

	private int m_shakeIndex = -1;

	private int m_fadeOut;

	private bool m_start;

	private MyVector3 m_posAmpParam;

	private MyVector3 m_posFreParam;

	private MyVector3 m_rotAmpParam;

	private MyVector3 m_rotFreParam;

	private ISkillBehavior _skillBehaviorImplementation;

	public override string behaviorName { get; set; } = "CameraShakeBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_rotationList.Clear();
		m_offsetList.Clear();
		m_frameDataInfoList.Clear();
		m_data = data.ReadAs<ConfigCameraShakeBehaviorData>();
		m_entity = unit;
		m_shakeIndex = -1;
	}

	public override void Start()
	{
		base.Start();
		if (m_entity.GetEntity<AliveEntity>() is MonsterEntity monsterEntity && monsterEntity.GetMonsterScene() == EEntityScene.BattlePerform)
		{
			return;
		}
		m_start = false;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || (controllingEntity.GetEntity<AliveEntity>().data.entityId != m_entity.GetEntity<AliveEntity>().data.entityId && m_flag))
		{
			return;
		}
		m_start = true;
		if (m_shakeType == CameraShakeType.Random || m_shakeType == CameraShakeType.NoiseProfiler)
		{
			MyFloat myFloat = m_duration;
			if (myFloat < 0)
			{
				myFloat = (float)m_data.frameCount * TimeManager.fixedDeltaTime;
			}
			CameraShakeData cameraShakeData = default;
			cameraShakeData.amplitudeGain = m_amplitude;
			cameraShakeData.frequencyGain = m_frequency;
			cameraShakeData.offset = m_offset;
			cameraShakeData.time = myFloat;
			cameraShakeData.fadeOut = m_fadeOut / 1000.ToFloat();
			cameraShakeData.posFreParam = m_posFreParam;
			cameraShakeData.posAmpParam = m_posAmpParam;
			cameraShakeData.rotFreParam = m_rotFreParam;
			cameraShakeData.rotAmpParam = m_rotAmpParam;
			cameraShakeData.isRandom = false;
			cameraShakeData.m_dampingTime = 0;
			cameraShakeData.type = (int)m_shakeType;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		((ISkillBehavior)this).isStart = false;
		m_rotationList.Clear();
		m_offsetList.Clear();
		m_frameDataInfoList.Clear();
	}
}
