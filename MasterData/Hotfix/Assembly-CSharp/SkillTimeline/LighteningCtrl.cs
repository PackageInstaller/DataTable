using System;
using LogEngine;
using UnityEngine;

namespace SkillTimeline;

public class LighteningCtrl : MonoBehaviour
{
	[Serializable]
	public struct TransformPair
	{
		public Transform start;

		public Transform end;
	}

	[SerializeField]
	private Transform m_StartTrans;

	[SerializeField]
	private Transform m_EndTrans;

	[SerializeField]
	private Transform m_ParticleTrans;

	private bool ILMKMGIGPCJ = true;

	private Vector3 JPJHGNCMDOP;

	[SerializeField]
	private TransformPair m_BindLogicTransform;

	private void Update()
	{
		if (ILMKMGIGPCJ && !(m_BindLogicTransform.start == null) && !(m_BindLogicTransform.end == null))
		{
			KCCECNFJBOP(m_BindLogicTransform.start.position, m_BindLogicTransform.end.position);
		}
	}

	private void Awake()
	{
		ILMKMGIGPCJ = true;
		if (m_StartTrans == null || m_EndTrans == null)
		{
			LoggerHelper.Error(gameObject.name + " LighteningCtrl 组件设置错误");
			ILMKMGIGPCJ = false;
		}
		else if (m_ParticleTrans != null)
		{
			JPJHGNCMDOP = m_ParticleTrans.localScale;
		}
	}

	public void KCCECNFJBOP(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		if (ILMKMGIGPCJ)
		{
			m_StartTrans.position = CONEILLICCH;
			m_EndTrans.position = JCECOLIPJCB;
			if (m_ParticleTrans != null)
			{
				m_ParticleTrans.transform.position = (CONEILLICCH + JCECOLIPJCB) / 2f;
				m_ParticleTrans.transform.forward = CONEILLICCH - JCECOLIPJCB;
				float z = Vector3.Distance(CONEILLICCH, JCECOLIPJCB);
				JPJHGNCMDOP.z = z;
				m_ParticleTrans.localScale = JPJHGNCMDOP;
			}
		}
	}

	public void IAEDOJFGINB(Transform CONEILLICCH, Transform JCECOLIPJCB)
	{
		m_BindLogicTransform = new TransformPair
		{
			start = CONEILLICCH,
			end = JCECOLIPJCB
		};
	}
}
