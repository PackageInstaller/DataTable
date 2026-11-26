using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

public class LineEffectGroup : MonoBehaviour
{
	public enum EUpdateMode
	{
		MonoUpdate,
		Manual
	}

	[SerializeField]
	[Name("起点", 0)]
	private Transform[] m_StartPos;

	[SerializeField]
	[Name("终点", 0)]
	private Transform[] m_EndPos;

	[SerializeField]
	[Name("定点", 0)]
	private Transform[] m_StaticPos;

	public EUpdateMode updateMode;

	private AttachInfo m_StartAttachInfo;

	private AttachInfo m_EndAttachInfo;

	private Transform m_StartAttachedBone;

	private Transform m_EndAttachedBone;

	private float m_StaticPointPosLerp = 0.5f;

	private float m_StaticPointPosY = 2f;

	private bool startFollowHero;

	private bool endFollowHero;

	public void SetstartPos(AttachInfo info, bool followHero)
	{
		m_StartAttachInfo = info;
		if (string.IsNullOrEmpty(m_StartAttachInfo.boneName))
		{
			m_StartAttachedBone = info.Target;
		}
		else
		{
			m_StartAttachedBone = info.Target.FindInChildrenTransform(m_StartAttachInfo.boneName, includeHidden: true);
		}
		startFollowHero = followHero;
	}

	public void SetEndPos(AttachInfo info, bool followHero)
	{
		m_EndAttachInfo = info;
		if (string.IsNullOrEmpty(m_EndAttachInfo.boneName))
		{
			m_EndAttachedBone = info.Target;
		}
		else
		{
			m_EndAttachedBone = info.Target.FindInChildrenTransform(m_EndAttachInfo.boneName, includeHidden: true);
		}
		endFollowHero = followHero;
	}

	public void SetStaticPos(float lerp, float y)
	{
		m_StaticPointPosLerp = lerp;
		m_StaticPointPosY = y;
	}

	private void Update()
	{
		if (updateMode == EUpdateMode.MonoUpdate)
		{
			Tick(Time.deltaTime);
		}
	}

	public void Tick(float deltaTime)
	{
		Entity entity = EntityManager.ControllingHeroEntity.entity;
		if (entity != null)
		{
			Transform rawTransform = entity.transform.GetRawTransform();
			if (startFollowHero && rawTransform != m_StartAttachInfo.Target)
			{
				m_StartAttachInfo.Target = rawTransform;
				if (string.IsNullOrEmpty(m_StartAttachInfo.boneName))
				{
					m_StartAttachedBone = m_StartAttachInfo.Target;
				}
				else
				{
					m_StartAttachedBone = m_StartAttachInfo.Target.FindInChildrenTransform(m_StartAttachInfo.boneName, includeHidden: true);
				}
			}
			if (endFollowHero && rawTransform != m_EndAttachInfo.Target)
			{
				m_EndAttachInfo.Target = rawTransform;
				if (string.IsNullOrEmpty(m_EndAttachInfo.boneName))
				{
					m_EndAttachedBone = m_EndAttachInfo.Target;
				}
				else
				{
					m_EndAttachedBone = m_EndAttachInfo.Target.FindInChildrenTransform(m_EndAttachInfo.boneName, includeHidden: true);
				}
			}
		}
		if (m_StartAttachedBone != null)
		{
			Transform[] startPos = m_StartPos;
			for (int i = 0; i < startPos.Length; i++)
			{
				startPos[i].position = m_StartAttachedBone.position + m_StartAttachInfo.PosOffset;
			}
		}
		if (m_EndAttachedBone != null)
		{
			Transform[] startPos = m_EndPos;
			for (int i = 0; i < startPos.Length; i++)
			{
				startPos[i].position = m_EndAttachedBone.position + m_EndAttachInfo.PosOffset;
			}
		}
		for (int j = 0; j < m_StaticPos.Length; j++)
		{
			float x = Mathf.Lerp(m_StartPos[j].position.x, m_EndPos[j].position.x, m_StaticPointPosLerp);
			float y = m_StaticPointPosY + Mathf.Lerp(m_StartPos[j].position.y, m_EndPos[j].position.y, 0.5f);
			float z = Mathf.Lerp(m_StartPos[j].position.z, m_EndPos[j].position.z, m_StaticPointPosLerp);
			m_StaticPos[j].position = new Vector3(x, y, z);
		}
	}
}
