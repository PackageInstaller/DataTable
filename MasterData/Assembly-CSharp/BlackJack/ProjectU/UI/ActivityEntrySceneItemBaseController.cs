using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class ActivityEntrySceneItemBaseController : UIControllerBase
{
	private GameObject m_bindObject;

	public float m_lerptimer;

	public const float M_const_lerp_time = 0.2f;

	public Vector3 m_lastposition;

	private bool bUpdateImm;

	public virtual void UpdateItemPos(float p1, Camera p2, GameObject p3, float p4)
	{
		m_bindObject = p3;
		if (!m_bindObject)
		{
			return;
		}
		Vector3 vector;
		if (p1 != 0f)
		{
			float num = 0.02f;
			float num2 = 0.001f;
			if (m_lerptimer > 0f)
			{
				float sqrMagnitude = (m_lastposition - m_bindObject.transform.position).sqrMagnitude;
				if (sqrMagnitude > num2)
				{
					if (sqrMagnitude > num)
					{
						m_lerptimer = 0.2f;
					}
					vector = Vector3.Lerp(m_lastposition, m_bindObject.transform.position, 0.2f);
					m_lerptimer -= p1;
				}
				else
				{
					m_lerptimer = 0f;
					vector = m_bindObject.transform.position;
				}
			}
			else
			{
				vector = m_lastposition;
				Vector3 vector2 = m_lastposition - m_bindObject.transform.position;
				vector2.x = (vector2.z = 0f);
				if (vector2.sqrMagnitude > num)
				{
					m_lerptimer = 0.2f;
				}
			}
		}
		else
		{
			vector = m_bindObject.transform.position;
			bUpdateImm = false;
		}
		m_lastposition = vector;
		Vector3 position = p2.WorldToViewportPoint(vector);
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			Vector3 vector3 = componentInParent.ViewportToWorldPoint(position);
			if (Vector3.SqrMagnitude(gameObject.transform.position - vector3) > 1E-05f)
			{
				gameObject.transform.position = vector3;
			}
		}
	}
}
