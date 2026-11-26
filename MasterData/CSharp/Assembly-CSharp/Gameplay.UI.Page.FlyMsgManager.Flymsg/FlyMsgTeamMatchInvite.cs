using System.Text;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.UI.Page.FlyMsgManager.Flymsg;

public class FlyMsgTeamMatchInvite : FlymsgModule
{
	private float C_INVITE_ACCEPT = 30f;

	private float m_leftTime;

	private bool m_isPlayEndAnim;

	private TimerComponent m_TimerComponent;

	private string C_CONTENT_FORMAT = TDWordsTable.GetValue("residual_code_pageacceptinvite_01");

	private string m_txtName;

	private TeamMatchInviteData acceptData;

	private TweenerCore<float, float, FloatOptions> m_Tweener;

	private bool m_hasReq;

	private LTextMeshProUGUI m_TxtName;

	private LTextMeshProUGUI m_TxtContent;

	private LTextMeshProUGUI m_TimeContent;

	private LButton m_BtnAccept;

	private LButton m_BtnCancel;

	private LImage m_ImgLoading;

	private ModuleHeadPic m_HeadPic;

	private LAnimation m_animPlay;

	private LTextMeshProUGUI m_TxtAccept;

	private LTextMeshProUGUI m_TxtReject;

	private GameObject m_root;

	private GameObject m_yes;

	private GameObject m_no;

	private LImage m_acceptIcon;

	private LImage m_rejectIcon;

	private LTextMeshProUGUI m_TxtConnct;

	private LImage m_imgConnect;

	private TeamMatchStore m_teamMatchStore => StoreManager.GetStore<TeamMatchStore>();

	private void InitStaticUI()
	{
		m_TxtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_TxtContent = bind.GetComponent<LTextMeshProUGUI>("txt_content");
		m_TxtAccept = bind.GetComponent<LTextMeshProUGUI>("txt_accept");
		m_TxtReject = bind.GetComponent<LTextMeshProUGUI>("txt_rejiect");
		m_BtnAccept = bind.GetComponent<LButton>("btn_accept");
		m_BtnCancel = bind.GetComponent<LButton>("btn_cancel");
		m_ImgLoading = bind.GetComponent<LImage>("img_loading");
		m_animPlay = bind.GetComponent<LAnimation>("anim_playAnimation");
		m_HeadPic = AddModule<ModuleHeadPic, GameObject>(this, bind.GetComponent<RectTransform>("cellHeadPic")?.gameObject);
		m_root = bind.GetComponent<RectTransform>("root")?.gameObject;
		m_yes = bind.GetComponent<RectTransform>("key_yes")?.gameObject;
		m_no = bind.GetComponent<RectTransform>("key_no")?.gameObject;
		m_acceptIcon = bind.GetComponent<LImage>("accept_icon");
		m_rejectIcon = bind.GetComponent<LImage>("reject_icon");
		m_TxtConnct = bind.GetComponent<LTextMeshProUGUI>("txt_connct");
		m_imgConnect = bind.GetComponent<LImage>("imgconnct");
		if (m_TxtConnct == null)
		{
			MJLog.LogError("UI，初始化 m_TxtConnct UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_imgConnect == null)
		{
			MJLog.LogError("UI，初始化 m_imgConnect UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_yes == null)
		{
			MJLog.LogError("UI，初始化 m_yes UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_no == null)
		{
			MJLog.LogError("UI，初始化 m_no UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_acceptIcon == null)
		{
			MJLog.LogError("UI，初始化 accept_icon UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_rejectIcon == null)
		{
			MJLog.LogError("UI，初始化 reject_icon UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_root == null)
		{
			MJLog.LogError("UI，初始化 root UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_HeadPic == null)
		{
			MJLog.LogError("UI，初始化 cellHeadPic UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_ImgLoading == null)
		{
			MJLog.LogError("UI，初始化 img_loading UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_TxtName == null)
		{
			MJLog.LogError("UI，初始化 txt_name UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_TxtContent == null)
		{
			MJLog.LogError("UI，初始化 txt_content UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_TxtAccept == null)
		{
			MJLog.LogError("UI，初始化 m_TxtAccept UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_TxtReject == null)
		{
			MJLog.LogError("UI，初始化 m_TxtReject UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_BtnAccept == null)
		{
			MJLog.LogError("UI，初始化 btn_accept UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_BtnCancel == null)
		{
			MJLog.LogError("UI，初始化 btn_cancel UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
	}

	private void ClearStaticUI()
	{
		m_TxtName = null;
		m_TxtContent = null;
		m_TxtAccept = null;
		m_TxtReject = null;
		m_BtnAccept = null;
		m_BtnCancel = null;
		m_root = null;
		m_ImgLoading = null;
	}

	private void SetTxtName(string name, Color color)
	{
		if (!string.IsNullOrEmpty(name) && m_TxtName != null)
		{
			m_TxtName.text = name;
			m_TxtName.color = color;
		}
	}

	private void SetSmallTitle(string title)
	{
		if (!string.IsNullOrEmpty(title) && m_TxtConnct != null)
		{
			m_TxtConnct.text = title;
		}
	}

	private void SetSmallTitleColor(Color color)
	{
		if (m_TxtConnct != null)
		{
			m_imgConnect.color = color;
		}
	}

	private void SetTxtContent(string content)
	{
		if (!string.IsNullOrEmpty(content) && m_TxtContent != null)
		{
			m_TxtContent.text = content;
		}
	}

	private void SetAcceptListener(UnityAction listener)
	{
		m_BtnAccept?.onClick.AddListener(listener);
	}

	public void removeAcceptListener(UnityAction listener)
	{
		m_BtnAccept?.onClick.RemoveListener(listener);
	}

	private void SetCancelListener(UnityAction listener)
	{
		m_BtnCancel?.onClick.AddListener(listener);
	}

	public void removeCancelListener(UnityAction listener)
	{
		m_BtnCancel?.onClick.RemoveListener(listener);
	}

	public override void Created()
	{
		base.Created();
		m_TimerComponent = AddComponent<TimerComponent>();
		InitStaticUI();
		InitMultiPlatform();
		m_root?.SetActive(value: false);
	}

	protected override void SetData(object data)
	{
		if (data is TeamMatchInviteData teamMatchInviteData)
		{
			acceptData = teamMatchInviteData;
		}
	}

	public override bool ShouldEnqueueOnPause()
	{
		if (base.ShouldEnqueueOnPause())
		{
			return AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg();
		}
		return false;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_leftTime = C_INVITE_ACCEPT - (Time.realtimeSinceStartup - acceptData.TickTime);
		if (m_leftTime <= 0f)
		{
			CloseFlymsg();
			return;
		}
		m_HeadPic.SetHeadPic(acceptData.InvitePlayerId, AfterLoader);
		OnControlSchemeChange(null);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (m_root == null)
		{
			InitStaticUI();
		}
		m_root?.SetActive(value: false);
		SetAcceptListener(AcceptCallback);
		SetCancelListener(CancelCallback);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, CancelShort);
		m_animPlay.onEnd.AddListener(OnAnimEnd);
		AddShortKeyFlags();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RefreshShortKeyActive();
	}

	public override void OnClose()
	{
		removeAcceptListener(AcceptCallback);
		removeCancelListener(CancelCallback);
		ClearStaticUI();
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, CancelShort);
		m_animPlay.onEnd.RemoveListener(OnAnimEnd);
		m_Tweener.Kill();
		m_TimerComponent.RemoveTimer("MultiInvite");
		if (m_TimerComponent.FindTimer("openSlider"))
		{
			m_TimerComponent.RemoveTimer("openSlider");
		}
		base.OnClose();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void AcceptShort(bool isPress)
	{
		if (status == EUIStatus.Showed && (isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.EleftMsgKeyY)))
		{
			AcceptCallback();
		}
	}

	private void CancelShort(bool isPress)
	{
		if (status == EUIStatus.Showed && (isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.EleftMsgKeyN)))
		{
			CancelCallback();
		}
	}

	private void AcceptCallback()
	{
		if (!AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
			return;
		}
		if (!AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanResponseMultiFlyMsg())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
			return;
		}
		TeamMatchStore store = StoreManager.GetStore<TeamMatchStore>();
		if (store != null && store.Beh.IsCreateSTeamed())
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_pageMultiDungeonEntry_03"));
			return;
		}
		PageMultipleTeam page = UIManager.GetPage<PageMultipleTeam>("PageMultipleTeam");
		if (page == null || page.SystemType != acceptData.SystemId)
		{
			UIManager.BackToRoot();
		}
		LSharedCommonAlert.Shared.Close(null);
		if (!m_hasReq)
		{
			m_teamMatchStore.req_ResponseInviteJoin(accept: true, acceptData.TeamId);
			m_hasReq = true;
			PlayAnimHide();
		}
	}

	private void CancelCallback()
	{
		if (!m_hasReq)
		{
			m_teamMatchStore.req_ResponseInviteJoin(accept: false, acceptData.TeamId);
			m_hasReq = true;
			PlayAnimHide();
		}
	}

	private void RefreshView(string PlayerName, int DungeonId, string Title, ulong PlayerId, Color color, string SmallTitle)
	{
		m_root?.SetActive(value: true);
		m_txtName = PlayerName;
		SetTxtName(Title, color);
		SetSmallTitleColor(color);
		SetSmallTitle(SmallTitle);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(C_CONTENT_FORMAT, m_txtName, (int)m_leftTime);
		string txtContent = InsertBreakByWidth(stringBuilder.ToString(), m_TxtContent, 317f);
		SetTxtContent(txtContent);
		m_leftTime--;
		if (m_TimerComponent.FindTimer("openSlider"))
		{
			m_TimerComponent.RemoveTimer("openSlider");
		}
		m_TimerComponent.AddTimerOnce("openSlider", (float deltaTime) =>
		{
			if (m_ImgLoading == null || m_TimerComponent == null)
			{
				MJLog.LogError("flymsgTeamMatchInvite timer error, m_ImgLoading is null {0}, m_TimerComponent is null {1}", m_ImgLoading == null, m_TimerComponent == null);
				CloseFlymsg();
			}
			else
			{
				m_ImgLoading.fillAmount = m_leftTime / C_INVITE_ACCEPT;
				if (m_TimerComponent.FindTimer("MultiInvite"))
				{
					m_TimerComponent.RemoveTimer("MultiInvite");
				}
				m_TimerComponent.AddTimer("MultiInvite", CloseCallBack, 1f);
				m_Tweener = DOTween.To(() => m_ImgLoading.fillAmount, (float x) =>
				{
					m_ImgLoading.fillAmount = x;
				}, 0f, m_leftTime).SetEase(Ease.Linear);
			}
		}, 1f);
		AudioManager.Play("Play_SFX_System_HUD_General_Hint_L");
	}

	private void AfterLoader()
	{
		RefreshView(acceptData.InvitePlayerName, acceptData.DungeonId, acceptData.Title, acceptData.InvitePlayerId, acceptData.TitleColor, acceptData.SmallTitle);
	}

	private void CloseCallBack(float time)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(C_CONTENT_FORMAT, m_txtName, (int)m_leftTime);
		string txtContent = InsertBreakByWidth(stringBuilder.ToString(), m_TxtContent, 317f);
		SetTxtContent(txtContent);
		m_leftTime--;
		if (m_leftTime <= 0f)
		{
			PlayAnimHide();
			m_TimerComponent.RemoveTimer("MultiInvite");
		}
	}

	private string InsertBreakByWidth(string input, LTextMeshProUGUI tmp, float maxLineWidth)
	{
		if (string.IsNullOrEmpty(input) || tmp == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		float num = 0f;
		TMP_FontAsset font = tmp.font;
		float num2 = tmp.fontSize / (float)font.faceInfo.pointSize;
		bool flag = false;
		for (int i = 0; i < input.Length; i++)
		{
			char c = input.get_Chars(i);
			switch (c)
			{
			case '<':
				flag = true;
				stringBuilder.Append(c);
				continue;
			case '>':
				flag = false;
				stringBuilder.Append(c);
				continue;
			}
			if (!flag && font.characterLookupTable.TryGetValue(c, out var value))
			{
				float num3 = value.glyph.metrics.horizontalAdvance * num2;
				if (num + num3 > maxLineWidth)
				{
					stringBuilder.Append("<br>");
					num = 0f;
				}
				num += num3;
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	private void PlayAnimHide()
	{
		if (!m_isPlayEndAnim)
		{
			m_isPlayEndAnim = true;
			m_animPlay.playAnimation = "anim_cellicon_commonlefttips_hide";
		}
	}

	private void OnAnimEnd(string animName)
	{
		m_isPlayEndAnim = false;
		CloseFlymsg();
	}

	private void InitMultiPlatform()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_TxtAccept.fontSize = 25f;
			m_TxtReject.fontSize = 25f;
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		bool active = AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad;
		m_yes?.SetActive(active);
		m_no?.SetActive(active);
		RefreshShortKeyActive();
	}

	private void AddShortKeyFlags()
	{
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainLeftMsgKeyY", 5, m_BtnAccept.transform as RectTransform, new Vector3(-53.89f, 0.75f, 0f), 1f, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainLeftMsgKeyN", 5, m_BtnCancel.transform as RectTransform, new Vector3(-14.89f, 5.13f, 0f), 1f, LuaCallMode.Self);
	}

	private void RefreshShortKeyActive()
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, "MainLeftMsgKeyY", isEnableGamePad, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, "MainLeftMsgKeyN", isEnableGamePad, LuaCallMode.Self);
	}
}
