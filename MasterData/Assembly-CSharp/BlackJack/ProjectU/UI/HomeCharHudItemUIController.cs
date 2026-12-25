using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeCharHudItemUIController : UIControllerBase
{
	public Vector3 m_lastposition;

	public float m_lerptimer;

	private static float s_FarScale = 0.82f;

	public HomeCharActor m_owner;

	public HomeMainUITask m_belongTask;

	private ConfigDataHomeCharPopMsg m_confCharMsg;

	public int m_refreshPopMsgIdx;

	public float m_refreshPopMsgTimer;

	public bool m_bShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_objChatPopMsg;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChatPopMsg;

	public int CharId
	{
		get
		{
			if (m_owner != null)
			{
				return m_owner.CharId;
			}
			return 0;
		}
	}

	public void Init(HomeCharActor p1, HomeMainUITask p2)
	{
		m_owner = p1;
		m_belongTask = p2;
		if (m_owner != null)
		{
			m_confCharMsg = ConfigDataLoader.Instance.GetConfigDataHomeCharPopMsg(m_owner.CharId);
		}
		gameObject.SetActiveSafely(p2: false);
		UpdateRectTransform(0f);
	}

	public void ShowDefRandomPopMsg()
	{
		if (!(m_refreshPopMsgTimer > 0f) || !(m_refreshPopMsgTimer < 1f))
		{
			m_refreshPopMsgTimer = 0f;
			if (!(m_owner == null) && m_confCharMsg != null && m_confCharMsg.DefRandomDialogueID.Count > 0)
			{
				m_refreshPopMsgIdx++;
				m_refreshPopMsgIdx %= m_confCharMsg.DefRandomDialogueID.Count;
				ShowPopMsg(m_confCharMsg.DefRandomDialogueID.get_Item(m_refreshPopMsgIdx));
			}
		}
	}

	public void ShowClickMsg()
	{
		if (!(m_owner == null) && !m_bShow && (!(m_refreshPopMsgTimer > 0f) || !(m_refreshPopMsgTimer < 1f)))
		{
			m_refreshPopMsgTimer = 0f;
			if (m_confCharMsg != null && m_confCharMsg.ClickDialogueID.Count > 0)
			{
				m_refreshPopMsgIdx++;
				m_refreshPopMsgIdx %= m_confCharMsg.ClickDialogueID.Count;
				ShowPopMsg(m_confCharMsg.ClickDialogueID.get_Item(m_refreshPopMsgIdx));
			}
		}
	}

	public void HidePopMsg()
	{
		m_objChatPopMsg.SetActiveSafely(p2: false);
		m_refreshPopMsgTimer = 0f;
		m_bShow = false;
	}

	public void Tick(float p1)
	{
		if (m_owner == null)
		{
			return;
		}
		UpdateRectTransform(p1);
		if (m_objChatPopMsg.activeSelf)
		{
			m_refreshPopMsgTimer += Time.deltaTime;
			if (m_refreshPopMsgTimer > 5f)
			{
				HidePopMsg();
			}
		}
	}

	private void ShowPopMsg(int p1, Dictionary<string, string> p2 = null)
	{
		ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1);
		if (configDataDialogueInfo == null)
		{
			return;
		}
		CommonUIStateController component = m_objChatPopMsg.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Show");
		}
		else
		{
			m_objChatPopMsg.SetActiveSafely(p2: true);
		}
		if (p2 == null)
		{
			m_txtChatPopMsg.text = ConfigDataUtils._0024Shb(configDataDialogueInfo.WordsStrKey);
		}
		else
		{
			string text = ConfigDataUtils._0024Shb(configDataDialogueInfo.WordsStrKey);
			foreach (KeyValuePair<string, string> item in p2)
			{
				text = text.Replace(item.Key, item.Value);
			}
			m_txtChatPopMsg.text = text;
		}
		if (!string.IsNullOrEmpty(configDataDialogueInfo.Voice))
		{
			AudioPlayUtility.PlaySpeechSound(configDataDialogueInfo.Voice);
		}
		m_bShow = true;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void UpdateRectTransform(float p1)
	{
		if (m_owner == null || m_owner.HudRoot() == null)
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
				float sqrMagnitude = (m_lastposition - m_owner.HudRoot().position).sqrMagnitude;
				if (sqrMagnitude > num2)
				{
					if (sqrMagnitude > num)
					{
						m_lerptimer = 0.2f;
					}
					vector = Vector3.Lerp(m_lastposition, m_owner.HudRoot().position, 0.2f);
					m_lerptimer -= p1;
				}
				else
				{
					m_lerptimer = 0f;
					vector = m_owner.HudRoot().position;
				}
			}
			else
			{
				vector = m_lastposition;
				Vector3 vector2 = m_lastposition - m_owner.HudRoot().position;
				vector2.x = (vector2.z = 0f);
				if (vector2.sqrMagnitude > num)
				{
					m_lerptimer = 0.2f;
					m_owner.UpdateCollider();
				}
			}
		}
		else
		{
			vector = m_owner.HudRoot().position;
		}
		m_lastposition = vector;
		Vector3 position = m_belongTask.GetCampCamera().WorldToViewportPoint(vector);
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			Vector3 vector3 = componentInParent.ViewportToWorldPoint(position);
			if (Vector3.SqrMagnitude(gameObject.transform.position - vector3) > 1E-05f)
			{
				gameObject.transform.position = vector3;
			}
			if (Math.Abs(vector3.z) > 7f)
			{
				gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, new Vector3(s_FarScale, s_FarScale, 1f), 0.1f);
			}
			else
			{
				gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, Vector3.one, 0.1f);
			}
			if ((double)position.x > 0.85)
			{
				m_objChatPopMsg.transform.localScale = new Vector3(-1f, 1f, 1f);
				m_txtChatPopMsg.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				m_objChatPopMsg.transform.localScale = Vector3.one;
				m_txtChatPopMsg.transform.localScale = Vector3.one;
			}
		}
	}
}
