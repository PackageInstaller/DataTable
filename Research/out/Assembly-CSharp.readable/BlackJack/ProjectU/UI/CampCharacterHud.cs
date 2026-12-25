using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampCharacterHud : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private bool bUpdateImm;

	private static float s_FarScale = 0.82f;

	public bool m_bShow;

	public CampCharacter m_owner;

	public int m_refreshPopMsgIdx;

	public float m_refreshPopMsgTimer;

	public int m_interactPopMsgIdx;

	public int m_interactPopRadMsgIdx;

	public float m_showstarttimer;

	public Vector3 m_lastposition;

	public float m_lerptimer;

	public GameObject m_CurShowHudObj;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mainRoot;

	[AutoBind("./MainRoot/Master", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgMaster;

	[AutoBind("./MainRoot/Branch", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgBranch;

	[AutoBind("./MainRoot/Chat", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgChat;

	[AutoBind("./MainRoot/Ask", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgAsk;

	[AutoBind("./MainRoot/Think", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgThink;

	[AutoBind("./MainRoot/Shrine", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgShrine;

	[AutoBind("./MainRoot/Shrine_1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgShrineBonus;

	[AutoBind("./MainRoot/Shrine_2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgShrineWait;

	[AutoBind("./MainRoot/DreamSeal", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgDreamSeal;

	[AutoBind("./MainRoot/Question", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgQuestion;

	[AutoBind("./MainRoot/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgShrineAccBonus;

	[AutoBind("./ChatPopMsg/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtChatPopMsg;

	[AutoBind("./ChatPopMsg", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_objChatPopMsg;

	[AutoBind("./Hint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_focusObj;

	[AutoBind("./MainRoot/Food", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgFood;

	[AutoBind("./MainRoot/Food_1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgFood1;

	[AutoBind("./MainRoot/Food/Shrine_4/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_foodItemImage;

	[AutoBind("./MainRoot/Food/Shrine_4/Progress_Bg/Progress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_foodItemProgress;

	public CampCharacter Owner => m_owner;

	public bool NeedShowPopMsg
	{
		get
		{
			if (HasShowPopMsg)
			{
				return m_bShow;
			}
			return false;
		}
	}

	public bool HasShowPopMsg
	{
		get
		{
			if (m_owner != null && m_owner.OperationConf == null)
			{
				if (m_owner.PopMsgs == null || m_owner.PopMsgs.Count <= 0)
				{
					if (m_owner.InteractPopMsgs != null)
					{
						return m_owner.InteractPopMsgs.Count > 0;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_imgMaster.SetActiveSafely(p2: true);
		m_imgBranch.SetActiveSafely(p2: true);
		m_imgChat.SetActiveSafely(p2: true);
		m_imgAsk.SetActiveSafely(p2: true);
		m_imgThink.SetActiveSafely(p2: true);
		m_imgFood.SetActiveSafely(p2: true);
		m_imgFood1.SetActiveSafely(p2: true);
		m_imgShrine.SetActiveSafely(p2: true);
		m_imgShrineBonus.SetActiveSafely(p2: true);
		m_imgShrineWait.SetActiveSafely(p2: true);
		m_imgDreamSeal.SetActiveSafely(p2: true);
		m_imgQuestion.SetActiveSafely(p2: true);
		m_imgShrineAccBonus.SetActiveSafely(p2: true);
		if (m_focusObj != null)
		{
			m_focusObj.SetActiveSafely(p2: true);
		}
	}

	public void ShowChr(CampCharacter p1)
	{
		m_owner = p1;
		m_owner.Hud = this;
		m_bShow = false;
		UpdateDialogHud();
	}

	public void StartShow(bool p1)
	{
		if (p1)
		{
			m_showstarttimer = UnityEngine.Random.Range(0f, 1f) + 0.5f;
			m_mainRoot.SetActiveSafely(p2: true);
			if (m_CurShowHudObj != null)
			{
				m_CurShowHudObj.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_showstarttimer = 0f;
			if (!m_mainRoot.activeSelf)
			{
				m_mainRoot.SetActiveSafely(p2: true);
				if (m_CurShowHudObj != null)
				{
					m_CurShowHudObj.SetActiveSafely(p2: false);
				}
				m_showstarttimer = UnityEngine.Random.Range(0f, 0.6f) + 0.3f;
			}
			else if (m_CurShowHudObj != null)
			{
				m_CurShowHudObj.SetActiveSafely(p2: true);
				CommonUIStateController component = m_CurShowHudObj.GetComponent<CommonUIStateController>();
				if (component != null && component.GetUIStateDescByName("Standby") != null)
				{
					component.SetToUIStateExtra("Standby");
				}
			}
		}
		m_bShow = true;
		bUpdateImm = false;
		UpdateRectTransform(0f);
	}

	public void RefreshPositionImmediately()
	{
		if (m_owner != null)
		{
			m_lerptimer = 0f;
			bUpdateImm = true;
			UpdateRectTransform(0f);
		}
	}

	public void ShowInteractPopMsg()
	{
		m_objChatPopMsg.GetComponent<CommonUIStateController>();
		if (m_refreshPopMsgTimer > 0f && m_refreshPopMsgTimer < 1f)
		{
			return;
		}
		m_refreshPopMsgTimer = 0f;
		if (m_owner != null)
		{
			if (m_owner.PopMsgs != null && m_owner.PopMsgs.Count > 0)
			{
				m_interactPopRadMsgIdx++;
				m_interactPopRadMsgIdx %= m_owner.PopMsgs.Count;
				ShowPopMsg(m_owner.PopMsgs.get_Item(m_interactPopRadMsgIdx));
			}
			else if (m_owner.InteractPopMsgs != null && m_owner.InteractPopMsgs.Count > 0)
			{
				m_interactPopMsgIdx++;
				m_interactPopMsgIdx %= m_owner.InteractPopMsgs.Count;
				ShowPopMsg(m_owner.InteractPopMsgs.get_Item(m_interactPopMsgIdx).DialogueID);
			}
		}
	}

	public void ShowDefRandomPopMsg()
	{
		m_objChatPopMsg.GetComponent<CommonUIStateController>();
		if (!(m_refreshPopMsgTimer > 0f) || !(m_refreshPopMsgTimer < 1f))
		{
			m_refreshPopMsgTimer = 0f;
			if (m_owner != null && m_owner.PopMsgs != null && m_owner.PopMsgs.Count > 0)
			{
				m_refreshPopMsgIdx++;
				m_refreshPopMsgIdx %= m_owner.PopMsgs.Count;
				ShowPopMsg(m_owner.PopMsgs.get_Item(m_refreshPopMsgIdx));
			}
		}
	}

	public void HidePopMsg()
	{
		CommonUIStateController component = m_objChatPopMsg.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Close");
		}
		else
		{
			m_objChatPopMsg.SetActiveSafely(p2: false);
		}
		UpdateDialogHud();
		StartShow(p1: false);
		m_refreshPopMsgTimer = 0f;
	}

	public void Show(bool p1)
	{
		m_bShow = p1;
		m_mainRoot.SetActiveSafely(p1);
	}

	public void UpdateDialogHud()
	{
		m_imgMaster.SetActiveSafely(p2: false);
		m_imgBranch.SetActiveSafely(p2: false);
		m_imgChat.SetActiveSafely(p2: false);
		m_imgAsk.SetActiveSafely(p2: false);
		m_imgThink.SetActiveSafely(p2: false);
		m_imgFood.SetActiveSafely(p2: false);
		m_imgFood1.SetActiveSafely(p2: false);
		m_imgShrine.SetActiveSafely(p2: false);
		m_imgShrineBonus.SetActiveSafely(p2: false);
		m_imgShrineWait.SetActiveSafely(p2: false);
		m_imgDreamSeal.SetActiveSafely(p2: false);
		m_imgQuestion.SetActiveSafely(p2: false);
		m_imgShrineAccBonus.SetActiveSafely(p2: false);
		if (m_focusObj != null)
		{
			m_focusObj.SetActiveSafely(p2: false);
		}
		m_CurShowHudObj = null;
		if (m_owner is CampCharacterFood)
		{
			UpdateFoodHud();
		}
		if (m_CurShowHudObj == null && m_owner.OperationConf != null)
		{
			Debug.LogWarning("UpdateDialogHud:" + m_owner.CharacterID + " " + m_owner.OperationConf.ShowType);
			switch (m_owner.OperationConf.ShowType)
			{
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Master:
				m_CurShowHudObj = m_imgMaster;
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Branch:
				m_CurShowHudObj = m_imgBranch;
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Think:
				m_CurShowHudObj = m_imgThink;
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Ask:
				m_CurShowHudObj = m_imgAsk;
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Chat:
				m_CurShowHudObj = m_imgChat;
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Quest:
				m_CurShowHudObj = m_imgQuestion;
				break;
			}
		}
		if (m_CurShowHudObj == null)
		{
			if (m_owner is CampCharacterShrine)
			{
				CampCharacterShrine campCharacterShrine = m_owner as CampCharacterShrine;
				if (campCharacterShrine.m_curState == ShrineState.Work)
				{
					m_CurShowHudObj = m_imgShrine;
				}
				else if (campCharacterShrine.m_curState == ShrineState.DailyReward)
				{
					m_CurShowHudObj = m_imgShrineBonus;
				}
				else if (campCharacterShrine.m_curState == ShrineState.Demand)
				{
					m_CurShowHudObj = m_imgShrineWait;
				}
				else if (campCharacterShrine.m_curState == ShrineState.AccumulateReward)
				{
					m_CurShowHudObj = m_imgShrineAccBonus;
				}
			}
			else if (m_owner is CampCharacterDreamSeal && (m_owner as CampCharacterDreamSeal).ActiveState)
			{
				m_CurShowHudObj = m_imgDreamSeal;
			}
		}
		m_owner.OnCurShowHudChange();
		CommonUIStateController component = m_objChatPopMsg.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra("Close", p2: true);
		}
		else
		{
			m_objChatPopMsg.SetActiveSafely(p2: false);
		}
	}

	public void UpdateFoodHud()
	{
		if (!(m_owner is CampCharacterFood))
		{
			return;
		}
		CommonUIStateController component = m_imgFood.GetComponent<CommonUIStateController>();
		if (component == null)
		{
			return;
		}
		if (CampMapTask.HasFoodToEat)
		{
			m_CurShowHudObj = m_imgFood;
			component.SetToUIStateExtra("FoodGroup");
		}
		else
		{
			if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint, p2: false))
			{
				return;
			}
			m_CurShowHudObj = m_imgFood;
			if (GameStaticVar.gamePlayer._0024Cud() == null || GameStaticVar.gamePlayer._0024Cud().AppointInfoId == 0)
			{
				component.SetToUIStateExtra("HintGroup");
				return;
			}
			component.SetToUIStateExtra("WaitGroup");
			AppointUtils.GetAppointImage(out var p);
			AppointUtils.GetAppointPercent(out var p2);
			m_foodItemProgress.fillAmount = p2;
			if (!string.IsNullOrEmpty(p))
			{
				m_foodItemImage.sprite = AssetUtility.GetSprite(p);
			}
			bool flag = GameStaticVar.gamePlayer._0024Cud().State == AppointState.Complete && p2 < 1f;
			component.SetToUIStateExtra(flag ? "Full" : "WaitGroup");
		}
	}

	private void UpdateRectTransform(float p1)
	{
		if (CampMapTask.Instance == null || CampMapTask.Instance.CampCamera == null)
		{
			if (p1 == 0f)
			{
				bUpdateImm = true;
			}
		}
		else
		{
			if (m_owner.HudRoot == null)
			{
				return;
			}
			Vector3 vector;
			if (p1 != 0f && !bUpdateImm)
			{
				float num = 0.02f;
				float num2 = 0.001f;
				if (m_lerptimer > 0f)
				{
					float sqrMagnitude = (m_lastposition - m_owner.HudRoot.position).sqrMagnitude;
					if (sqrMagnitude > num2)
					{
						if (sqrMagnitude > num)
						{
							m_lerptimer = 0.2f;
						}
						vector = Vector3.Lerp(m_lastposition, m_owner.HudRoot.position, 0.2f);
						m_lerptimer -= p1;
					}
					else
					{
						m_lerptimer = 0f;
						vector = m_owner.HudRoot.position;
					}
				}
				else
				{
					vector = m_lastposition;
					Vector3 vector2 = m_lastposition - m_owner.HudRoot.position;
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
				vector = m_owner.HudRoot.position;
				m_owner.UpdateCollider();
				bUpdateImm = false;
			}
			m_lastposition = vector;
			Vector3 position = CampMapTask.Instance.CampCamera.WorldToViewportPoint(vector);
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
		m_mainRoot.SetActiveSafely(p2: false);
	}

	private void ShowPopMsg(string p1, Dictionary<string, string> p2 = null)
	{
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
			m_txtChatPopMsg.text = p1;
		}
		else
		{
			foreach (KeyValuePair<string, string> item in p2)
			{
				p1 = p1.Replace(item.Key, item.Value);
			}
			m_txtChatPopMsg.text = p1;
		}
		m_mainRoot.SetActiveSafely(p2: false);
	}

	public void ShowCustomPopMsg(int p1, Dictionary<string, string> p2)
	{
		m_refreshPopMsgTimer = 0f;
		ShowPopMsg(p1, p2);
	}

	public void ShowCustomPopMsg(string p1, Dictionary<string, string> p2)
	{
		m_refreshPopMsgTimer = 0f;
		ShowPopMsg(p1, p2);
	}

	public void ShowFocusState(bool p1)
	{
		if (m_focusObj != null)
		{
			m_focusObj.SetActiveSafely(p1);
		}
	}

	protected void LateUpdate()
	{
		if (m_owner == null || !m_bShow)
		{
			return;
		}
		UpdateRectTransform(Time.deltaTime);
		if (m_showstarttimer > 0f)
		{
			m_showstarttimer -= Time.deltaTime;
			if (!(m_showstarttimer <= 0f))
			{
				return;
			}
			UpdateRectTransform(0f);
			if (!(m_CurShowHudObj != null))
			{
				return;
			}
			CommonUIStateController uistate = m_CurShowHudObj.GetComponent<CommonUIStateController>();
			if (uistate != null && uistate.GetUIStateDescByName("Show") != null)
			{
				uistate.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
				{
					uistate.SetToUIStateExtra("Standby");
				});
				m_CurShowHudObj.SetActiveSafely(p2: true);
			}
			m_CurShowHudObj.SetActiveSafely(p2: true);
		}
		else if (m_objChatPopMsg.activeSelf)
		{
			m_refreshPopMsgTimer += Time.deltaTime;
			if (m_refreshPopMsgTimer > 5f)
			{
				HidePopMsg();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	public void OnPointerClick(PointerEventData p1)
	{
		Debug.Log("OnClickHud");
		if (m_owner != null)
		{
			m_owner.OnInteraction();
		}
	}
}
