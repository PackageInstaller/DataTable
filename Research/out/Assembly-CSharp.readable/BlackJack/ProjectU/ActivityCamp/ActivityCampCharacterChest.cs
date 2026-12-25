using System.Collections;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampCharacterChest : ActivityCampCharacter
{
	public float m_fRefreshTimer;

	public static string s_strUILockName = "ActivityCampCharacterChest";

	public bool m_bcharState;

	public int m_icharStateSwitch = -1;

	public GameObject m_NoticeHud;

	public Vector3 m_lastposition;

	public float m_lerptimer;

	private bool bUpdateNoticeHudImm;

	protected override void Initial()
	{
		base.Initial();
		CinemachineVirtualCamera componentInChildren = ChrObj.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
		}
		RefreshState(p1: true);
		UpdateNoticeHud(0f);
	}

	public void SetHud(GameObject p1)
	{
		m_NoticeHud = p1;
		RefreshState(p1: true);
	}

	public override void OnInteraction()
	{
		if (!ActivityCampMapTask.Instance.CanInteractionWithScene(p1: true))
		{
			return;
		}
		if (m_availableOpes.Count > 0)
		{
			base.OnInteraction();
			return;
		}
		if (!XianJianCollectionUITask.CanOpenFunc(OperationalActivityType.OperationalActivityType_XianJian))
		{
			base.OnInteraction();
			return;
		}
		CinemachineVirtualCamera componentInChildren = ChrObj.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = true;
		}
		m_chrParent.StartCoroutine(OnenUICoroutine());
	}

	private IEnumerator OnenUICoroutine()
	{
		UIManager.Instance.GlobalUIInputEnable("ActivityCamp", p2: false);
		ActivityCampMapTask.Instance.LockInteraction(p1: true);
		PlayAnimation("Open");
		yield return new WaitForSeconds(0.5f);
		OpenUI();
		yield return new WaitForSeconds(0.5f);
		PlayAnimation("Idle");
		ActivityCampMapTask.Instance.LockInteraction(p1: false);
		UIManager.Instance.GlobalUIInputEnable("ActivityCamp", p2: true);
	}

	public void OpenUI()
	{
		XianJianCollectionUITask.StartUITask(null, OperationalActivityType.OperationalActivityType_XianJian);
	}

	public bool CheckHasTriggerContent()
	{
		if (PlayerContext == null)
		{
			return false;
		}
		if (PlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (!XianJianCollectionUITask.CanOpenFunc(OperationalActivityType.OperationalActivityType_XianJian))
		{
			return false;
		}
		return XianJianCollectionUITask.HasNewCollection(OperationalActivityType.OperationalActivityType_XianJian);
	}

	public override void Update(float p1)
	{
		base.Update(p1);
		m_fRefreshTimer += p1;
		if (m_fRefreshTimer > 5f)
		{
			RefreshState(p1: false);
			m_fRefreshTimer = 0f;
		}
		UpdateNoticeHud(p1);
	}

	public void UpdateNoticeHud(float p1)
	{
		if (m_NoticeHud == null || ActivityCampMapTask.Instance == null || ActivityCampMapTask.Instance.CampCamera == null)
		{
			if (p1 == 0f)
			{
				bUpdateNoticeHudImm = true;
			}
		}
		else
		{
			if (!m_NoticeHud.gameObject.activeSelf || HudRoot == null)
			{
				return;
			}
			Vector3 vector;
			if (p1 != 0f && !bUpdateNoticeHudImm)
			{
				float num = 0.02f;
				float num2 = 0.001f;
				if (m_lerptimer > 0f)
				{
					float sqrMagnitude = (m_lastposition - HudRoot.position).sqrMagnitude;
					if (sqrMagnitude > num2)
					{
						if (sqrMagnitude > num)
						{
							m_lerptimer = 0.2f;
						}
						vector = Vector3.Lerp(m_lastposition, HudRoot.position, 0.2f);
						m_lerptimer -= p1;
					}
					else
					{
						m_lerptimer = 0f;
						vector = HudRoot.position;
					}
				}
				else
				{
					vector = m_lastposition;
					Vector3 vector2 = m_lastposition - HudRoot.position;
					vector2.x = (vector2.z = 0f);
					if (vector2.sqrMagnitude > num)
					{
						m_lerptimer = 0.2f;
						UpdateCollider();
					}
				}
			}
			else
			{
				vector = HudRoot.position;
				UpdateCollider();
				bUpdateNoticeHudImm = false;
			}
			m_lastposition = vector;
			Vector3 position = ActivityCampMapTask.Instance.CampCamera.WorldToViewportPoint(vector);
			Camera componentInParent = m_NoticeHud.GetComponentInParent<Camera>();
			if (!(componentInParent == null))
			{
				Vector3 vector3 = componentInParent.ViewportToWorldPoint(position);
				if (Vector3.SqrMagnitude(m_NoticeHud.transform.position - vector3) > 1E-05f)
				{
					m_NoticeHud.transform.position = vector3;
				}
			}
		}
	}

	public void RefreshState(bool p1)
	{
		if (!(m_NoticeHud == null))
		{
			bool activeSelf = m_NoticeHud.activeSelf;
			bool flag = CheckHasTriggerContent();
			m_NoticeHud.SetActiveSafely(flag);
			if (!activeSelf & flag)
			{
				bUpdateNoticeHudImm = true;
			}
		}
	}
}
