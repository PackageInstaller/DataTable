using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class SelfColliderKeyFrameBehavior : SkillBehaviorBase
{
	private struct KeyFrameData
	{
		public int frame;

		public MyVector3 position;

		public MyVector3 size;

		public MyFloat angle;
	}

	private int m_firstFrame;

	private List<KeyFrameData> m_keyFrameData = new List<KeyFrameData>(2);

	private EntityHandle m_entity;

	private ConfigSelfColliderKeyFrameBehaviorData m_data;

	private int m_entityId;

	private bool m_needRevert;

	private int m_selectIndex;

	private int currentFrame;

	private MyVector2 m_size;

	private MyVector3 m_center;

	private MyFloat m_radius;

	private MyFloat m_height;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "SelfColliderKeyFrameBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigSelfColliderKeyFrameBehaviorData>();
		m_entityId = entity.GetEntity<AliveEntity>().data.entityId;
		m_selectIndex = m_data.customInts[0];
		m_needRevert = m_data.customInts[1] == 1;
		int count = m_data.customFloats.Count;
		m_keyFrameData = new List<KeyFrameData>();
		for (int i = 0; i < count; i++)
		{
			m_keyFrameData.Add(new KeyFrameData
			{
				frame = m_data.customInts[2 + i],
				angle = m_data.customFloats[i],
				position = m_data.customVector3s[i],
				size = m_data.customVector3s[i + count]
			});
		}
		m_firstFrame = m_keyFrameData.get_Item(0).frame;
		currentFrame = 0;
		TDBaseTable<TDUnitTable, TDUnit, int>.GetData(IdUtility.GetUnitId(entity.GetEntity<AliveEntity>().data));
	}

	public override void Start()
	{
		base.Start();
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		frame -= ((ISkillBehavior)this).startFrame;
		currentFrame = frame;
		if (frame < 0 || frame < m_firstFrame)
		{
			return;
		}
		MyVector3 currentPosition = GetCurrentPosition(frame);
		MyVector3 currentSize = GetCurrentSize(frame);
		if (m_selectIndex < m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders.Count)
		{
			BaseData.CollisionProperty.Collider value = m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders.get_Item(m_selectIndex);
			if (value.colliderType == EColliderType.Circle)
			{
				value.center = m_center + currentPosition;
				value.height = m_height * currentSize.y;
				value.radius = m_radius * currentSize.x;
			}
			else
			{
				value.center = m_center + currentPosition;
				value.height = m_height * currentSize.y;
				value.size = m_size * currentSize.x;
			}
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders.set_Item(m_selectIndex, value);
			MyFloat colliderHeight = CollisionUtility.GetColliderHeight(m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders);
			MyFloat colliderRadius = CollisionUtility.GetColliderRadius(m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders);
			MyVector2 colliderSize = CollisionUtility.GetColliderSize(m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetHeight(colliderHeight);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetRadius(colliderRadius);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetSize(colliderSize);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetRvoRadius(MyMath.Min(colliderSize.x, colliderSize.y) / 2);
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		if (m_needRevert && m_selectIndex < m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders.Count)
		{
			BaseData.CollisionProperty.Collider value = m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders.get_Item(m_selectIndex);
			if (value.colliderType == EColliderType.Circle)
			{
				value.center = m_center;
				value.height = m_height;
				value.radius = m_radius;
			}
			else
			{
				value.center = m_center;
				value.height = m_height;
				value.size = m_size;
			}
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders.set_Item(m_selectIndex, value);
			MyFloat colliderHeight = CollisionUtility.GetColliderHeight(m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders);
			MyFloat colliderRadius = CollisionUtility.GetColliderRadius(m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders);
			MyVector2 colliderSize = CollisionUtility.GetColliderSize(m_entity.GetEntity<AliveEntity>().data.collisionProperty.colliders);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetHeight(colliderHeight);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetRadius(colliderRadius);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetSize(colliderSize);
			m_entity.GetEntity<AliveEntity>().data.collisionProperty.SetRvoRadius(MyMath.Min(colliderSize.x, colliderSize.y) / 2);
		}
	}

	public MyVector3 GetCurrentPosition(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData.get_Item(0).position;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData.get_Item(i).frame && frame < m_keyFrameData.get_Item(i + 1).frame)
			{
				break;
			}
		}
		List<KeyFrameData> keyFrameData = m_keyFrameData;
		if (frame >= keyFrameData.get_Item(keyFrameData.Count - 1).frame)
		{
			List<KeyFrameData> keyFrameData2 = m_keyFrameData;
			return keyFrameData2.get_Item(keyFrameData2.Count - 1).position;
		}
		int frame2 = m_keyFrameData.get_Item(num).frame;
		int frame3 = m_keyFrameData.get_Item(num + 1).frame;
		MyVector3 position = m_keyFrameData.get_Item(num).position;
		MyVector3 position2 = m_keyFrameData.get_Item(num + 1).position;
		return MyVector3.Lerp(position, position2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyVector3 GetCurrentSize(int frame)
	{
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData.get_Item(0).size;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData.get_Item(i).frame && frame < m_keyFrameData.get_Item(i + 1).frame)
			{
				break;
			}
		}
		List<KeyFrameData> keyFrameData = m_keyFrameData;
		if (frame >= keyFrameData.get_Item(keyFrameData.Count - 1).frame)
		{
			List<KeyFrameData> keyFrameData2 = m_keyFrameData;
			return keyFrameData2.get_Item(keyFrameData2.Count - 1).size;
		}
		int frame2 = m_keyFrameData.get_Item(num).frame;
		int frame3 = m_keyFrameData.get_Item(num + 1).frame;
		MyVector3 size = m_keyFrameData.get_Item(num).size;
		MyVector3 size2 = m_keyFrameData.get_Item(num + 1).size;
		return MyVector3.Lerp(size, size2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
	}
}
