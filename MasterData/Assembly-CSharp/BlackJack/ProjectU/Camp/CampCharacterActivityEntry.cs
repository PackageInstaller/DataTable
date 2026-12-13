using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharacterActivityEntry : CampCharacter
{
	public float m_fRefreshTimer;

	public bool m_bcharState;

	public int m_icharStateSwitch = -1;

	public GameObject m_NoticeHud;

	public Vector3 m_lastposition;

	public float m_lerptimer;

	private bool bUpdateNoticeHudImm;

	public override List<int> PopMsgs => null;

	public void CreateByParamSetting(CharacterSlotParamSetting _1)
	{
	}

	public override void OnInteraction()
	{
		if (CampMapTask.Instance.IsTimelineEnd())
		{
			EnterActivity(null);
		}
	}

	public void SetHud(GameObject _1)
	{
		FestivalUtility.UpdateRedPoint();
		m_NoticeHud = _1;
		m_NoticeHud.SetActiveSafely(_1: true);
		RefreshState(_1: true);
		ButtonEx component = m_NoticeHud.GetComponent<ButtonEx>();
		if (component != null)
		{
			component.OnClick.RemoveAllListeners();
			component.OnClick.AddListener(OnInteraction);
		}
		UpdateNoticeHud(0f);
	}

	public static bool IsSpringFestivalActivityOpen(bool _1)
	{
		bool flag = OperateActivityUIUtil.IsActivityOpen(GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_SpringFestival));
		if (!flag & _1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		return flag;
	}

	public static void EnterActivity(UIIntent _1, Action _1 = null)
	{
		if (IsSpringFestivalActivityOpen(_1: true))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_SpringFestival);
			ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0).P2);
			if (((configDataSpringFestivalInfo != null) ? configDataSpringFestivalInfo.UITaskName : "").Equals("FestivalSpUITask"))
			{
				FestivalSpUITask.StartUITask(_1, _1);
			}
			else
			{
				FestivalUITask.StartUITaskWithNet(_1, _1);
			}
		}
	}

	public override void Update(float _1)
	{
		base.Update(_1);
		m_fRefreshTimer += _1;
		if (m_fRefreshTimer > 5f)
		{
			RefreshState(_1: false);
			m_fRefreshTimer = 0f;
		}
	}

	public override void LateUpdate(float _1)
	{
		base.LateUpdate(_1);
		UpdateNoticeHud(_1);
	}

	public void UpdateNoticeHud(float _1)
	{
		if (m_NoticeHud == null || CampMapTask.Instance == null || CampMapTask.Instance.CampCamera == null)
		{
			if (_1 == 0f)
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
			if (_1 != 0f && !bUpdateNoticeHudImm)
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
						m_lerptimer -= _1;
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
			Vector3 position = CampMapTask.Instance.CampCamera.WorldToViewportPoint(vector);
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

	public void RefreshState(bool _1)
	{
		_ = m_NoticeHud == null;
	}

	public override void Sleep()
	{
		if (!(m_NoticeHud == null))
		{
			m_NoticeHud.SetActiveSafely(_1: false);
		}
	}
}
