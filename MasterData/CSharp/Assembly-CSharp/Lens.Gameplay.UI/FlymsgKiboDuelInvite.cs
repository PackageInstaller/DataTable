using System.Text;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.PriorityQueue;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class FlymsgKiboDuelInvite : FlymsgModule
{
	private sealed class InviteInputGuard
	{
		public void Register()
		{
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, IgnoreKey);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, IgnoreKey);
		}

		public async UniTask ReleaseAsync()
		{
			do
			{
				await UniTask.NextFrame(PlayerLoopTiming.LastPostLateUpdate);
			}
			while (InputManager.GetKey("UI/MainLeftMsgKeyY") || InputManager.GetKey("UI/MainLeftMsgKeyN") || InputManager.GetKey("GamepadUI/GamepadUI_Option_Down") || InputManager.GetKey("GamepadUI/GamepadUI_Select_Down") || InputManager.GetKey("MainInput/MainBack") || InputManager.GetKey("MainInput/MainOpenMap"));
			if (!(InputManager.PlayerInput == null))
			{
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, IgnoreKey);
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, IgnoreKey);
			}
		}

		private void IgnoreKey(bool isPress)
		{
		}
	}

	private float C_INVITE_ACCEPT = 30f;

	private float m_leftTime;

	private bool m_isPlayEndAnim;

	private bool m_hasResponsed;

	private bool m_isClosed;

	private bool m_hideTimerValid;

	private const float C_HIDE_ANIM_TIMEOUT = 0.5f;

	private TimerComponent m_TimerComponent;

	private readonly FlymsgPlayProvider m_flymsgPlayChecker = new FlymsgPlayProvider(null);

	private string C_CONTENT_FORMAT = TDWordsTable.GetValue("residual_code_pageacceptinvite_01");

	private string m_txtName;

	protected MultiAcceptData acceptData;

	private TweenerCore<float, float, FloatOptions> m_Tweener;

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

	private LTextMeshProUGUI m_TxtConnct;

	private LImage m_imgConnect;

	private LImage m_acceptIconPc;

	private LImage m_rejectIconPc;

	private RectTransform m_acceptIconGamepad;

	private RectTransform m_rejectIconGamepad;

	private object m_acceptIconConfig = new object();

	private object m_rejectIconConfig = new object();

	private const string ACCEPT_GAMEPAD_KEY = "GamepadUI_Option";

	private const string REJECT_GAMEPAD_KEY = "GamepadUI_Select";

	private InviteInputGuard m_inputGuard;

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	private void InitStaticUI()
	{
		m_TxtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_TxtContent = bind.GetComponent<LTextMeshProUGUI>("txt_content");
		m_TxtAccept = bind.GetComponent<LTextMeshProUGUI>("txt_accept");
		m_TxtReject = bind.GetComponent<LTextMeshProUGUI>("txt_reject");
		m_BtnAccept = bind.GetComponent<LButton>("btn_accept");
		m_BtnCancel = bind.GetComponent<LButton>("btn_cancel");
		m_ImgLoading = bind.GetComponent<LImage>("img_loading");
		m_animPlay = bind.GetComponent<LAnimation>("anim_playAnimation");
		m_HeadPic = AddModule<ModuleHeadPic, GameObject>(this, bind.GetComponent<RectTransform>("cellHeadPic")?.gameObject);
		m_root = bind.GetComponent<RectTransform>("root")?.gameObject;
		m_yes = bind.GetComponent<RectTransform>("key_yes")?.gameObject;
		m_no = bind.GetComponent<RectTransform>("key_no")?.gameObject;
		m_TxtConnct = bind.GetComponent<LTextMeshProUGUI>("txt_connct");
		m_imgConnect = bind.GetComponent<LImage>("imgconnct");
		m_acceptIconPc = bind.GetComponent<LImage>("acceptIcon_pc");
		m_rejectIconPc = bind.GetComponent<LImage>("rejectIcon_pc");
		m_acceptIconGamepad = bind.GetComponent<RectTransform>("acceptIcon_gamepad");
		m_rejectIconGamepad = bind.GetComponent<RectTransform>("rejectIcon_gamepad");
		if (m_TxtConnct == null)
		{
			MJLog.LogError("UI，初始化 m_TxtConnct UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_imgConnect == null)
		{
			MJLog.LogError("UI，初始化 m_imgConnect UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_acceptIconPc == null)
		{
			MJLog.LogError("UI，初始化 m_acceptIconPc UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_rejectIconPc == null)
		{
			MJLog.LogError("UI，初始化 m_rejectIconPc UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_acceptIconGamepad == null)
		{
			MJLog.LogError("UI，初始化 m_acceptIconGamepad UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_rejectIconGamepad == null)
		{
			MJLog.LogError("UI，初始化 m_rejectIconGamepad UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_yes == null)
		{
			MJLog.LogError("UI，初始化 m_yes UI bind失败，UI总节点名字 {0}", gameObject.name);
		}
		if (m_no == null)
		{
			MJLog.LogError("UI，初始化 m_no UI bind失败，UI总节点名字 {0}", gameObject.name);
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
		m_acceptIconPc = null;
		m_rejectIconPc = null;
		m_acceptIconGamepad = null;
		m_rejectIconGamepad = null;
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

	public override void OnOpen()
	{
		base.OnOpen();
		showFunc();
	}

	public override void Destroy()
	{
		ClearSelf();
		base.Destroy();
	}

	private void ClearSelf()
	{
		m_isClosed = true;
		m_hideTimerValid = false;
		UIManager.UnregisterEvent(EUIStatus.ReqOpen, OnUIPageReqOpen);
		removeAcceptListener(AcceptCallback);
		removeCancelListener(CancelCallback);
		ClearStaticUI();
		m_animPlay.onEnd.RemoveListener(OnAnimEnd);
		m_Tweener?.Kill();
		m_TimerComponent.RemoveTimer("MultiInvite");
		if (m_TimerComponent.FindTimer("openSlider"))
		{
			m_TimerComponent.RemoveTimer("openSlider");
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", m_acceptIconConfig);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", m_rejectIconConfig);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_TouchPad, OnTouchPad);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Option, OnOption);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, CancelShort);
		if (m_inputGuard != null)
		{
			m_inputGuard.ReleaseAsync().Forget();
			m_inputGuard = null;
		}
	}

	protected override void SetData(object data)
	{
		if (data is MultiAcceptData multiAcceptData)
		{
			acceptData = multiAcceptData;
		}
	}

	private void showFunc()
	{
		if (m_root == null)
		{
			InitStaticUI();
		}
		SetAcceptListener(AcceptCallback);
		SetCancelListener(CancelCallback);
		if (m_inputGuard == null)
		{
			m_inputGuard = new InviteInputGuard();
			m_inputGuard.Register();
		}
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, CancelShort);
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_14_Invite_Received");
		m_isPlayEndAnim = false;
		m_hasResponsed = false;
		m_isClosed = false;
		m_hideTimerValid = false;
		m_animPlay.onEnd.RemoveListener(OnAnimEnd);
		m_animPlay.onEnd.AddListener(OnAnimEnd);
		RefreshIconActive();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (m_acceptIconGamepad != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", m_acceptIconConfig, "GamepadUI_Option", 5, m_acceptIconGamepad, Vector3.zero, 1f);
		}
		if (m_rejectIconGamepad != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", m_rejectIconConfig, "GamepadUI_Select", 5, m_rejectIconGamepad, Vector3.zero, 1f);
		}
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_TouchPad, OnTouchPad);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Option, OnOption);
		if (name == "kiboDuelInvite_flyMsg")
		{
			UIManager.RegisterEvent(EUIStatus.ReqOpen, OnUIPageReqOpen);
		}
	}

	private void OnUIPageReqOpen(EUIStatus status, VarList args)
	{
		if (m_isClosed)
		{
			return;
		}
		switch (args.GetString(0))
		{
		default:
			if (m_flymsgPlayChecker.CheckEnable(name))
			{
				break;
			}
			goto case "pageGachaShow";
		case "pageGachaShow":
		case "pageGachaResult":
		case "pageMusicGame":
			AzurWorld.FlymsgManager.PauseFlymsg(uuid);
			break;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!TryCloseDuringHomeCaress())
		{
			m_leftTime = C_INVITE_ACCEPT - (Time.realtimeSinceStartup - acceptData.TickTime);
			if (m_leftTime <= 0f)
			{
				ClearSelf();
				CloseFlymsg();
			}
			else
			{
				m_HeadPic.SetHeadPic((ulong)acceptData.InvitedPlayerId, AfterLoader);
			}
		}
	}

	private bool TryCloseDuringHomeCaress()
	{
		if (!IsBlockedByHomeCaress())
		{
			return false;
		}
		CloseSelfFlymsg();
		return true;
	}

	private bool IsBlockedByHomeCaress()
	{
		HomeModule_Caress caressModule = AzurWorld.HomeMgr.CaressModule;
		if (name == "kiboDuelInvite_flyMsg" && caressModule.InHomeScene)
		{
			return caressModule.IsInCaressing();
		}
		return false;
	}

	public override void OnClose()
	{
		ClearSelf();
	}

	public override bool ShouldEnqueueOnPause()
	{
		if (name == "kiboDuelInvite_flyMsg")
		{
			return false;
		}
		if (m_hasResponsed)
		{
			return false;
		}
		if (base.ShouldEnqueueOnPause())
		{
			return AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg(EFlyMsgLimitType.KiboDuel);
		}
		return false;
	}

	private void AcceptShort(bool isPress)
	{
		if (CanRespondInvite())
		{
			AcceptCallback();
		}
	}

	private void CancelShort(bool isPress)
	{
		if (CanRespondInvite())
		{
			CancelCallback();
		}
	}

	private bool CanRespondInvite()
	{
		if (m_isClosed || m_hasResponsed || status != EUIStatus.Showed || m_root == null || !m_root.activeInHierarchy || IsBlockedByHomeCaress())
		{
			return false;
		}
		if (name == "kiboDuelInvite_flyMsg")
		{
			if (AzurWorld.MusicGameMgr.IsPlaying || AzurWorld.PlayableUnitMgr.IsAnyPlayableRunning())
			{
				return false;
			}
			Camera uiCamera = CameraManager.uiCamera;
			if (uiCamera != null && (uiCamera.cullingMask & (1 << gameObject.layer)) == 0)
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void AcceptCallback()
	{
		if (CanRespondInvite())
		{
			if (!AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg(EFlyMsgLimitType.KiboDuel))
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
				return;
			}
			if (!AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanResponseMultiFlyMsg())
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
				return;
			}
			if (!FunctionJumpManager.Instance.Open(50001))
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_tip_dungeon_accept_error_full_2"));
				FunctionJumpManager.Instance.Close(50001);
				return;
			}
			UIManager.BackToRoot();
			LSharedCommonAlert.Shared.Close(null);
			StoreManager.GetStore<KiboArenaStore>().ReqAcceptPlayer((uint)acceptData.TeamId, acceptData.DungeonId, isAccepted: true, acceptData.InvitedPlayerId);
			PlayAnimHide();
		}
	}

	protected virtual void CancelCallback()
	{
		if (CanRespondInvite())
		{
			UIManager.BackToRoot();
			LSharedCommonAlert.Shared.Close(null);
			StoreManager.GetStore<KiboArenaStore>().ReqAcceptPlayer((uint)acceptData.TeamId, acceptData.DungeonId, isAccepted: false, acceptData.InvitedPlayerId);
			PlayAnimHide();
		}
	}

	private void RefreshView(string PlayerName, string Title, ulong PlayerId, Color color, string SmallTitle)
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
		m_ImgLoading.fillAmount = m_leftTime / C_INVITE_ACCEPT;
		m_TimerComponent.AddTimer("MultiInvite", CloseCallBack, 1f);
		m_Tweener?.Kill();
		m_Tweener = DOTween.To(() => m_ImgLoading.fillAmount, (float x) =>
		{
			m_ImgLoading.fillAmount = x;
		}, 0f, m_leftTime).SetEase(Ease.Linear);
		AudioManager.Play("Play_SFX_System_HUD_General_Hint_L");
	}

	private void AfterLoader()
	{
		if (!m_isClosed && !TryCloseDuringHomeCaress())
		{
			RefreshView(acceptData.InvitedPlayerName, acceptData.Title, (uint)acceptData.InvitedPlayerId, acceptData.TitleColor, acceptData.SmallTitle);
		}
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

	protected void PlayAnimHide()
	{
		if (!m_isClosed && !m_isPlayEndAnim)
		{
			m_isPlayEndAnim = true;
			m_hasResponsed = true;
			m_isClosed = false;
			m_animPlay.playAnimation = "anim_cellicon_commonlefttips_hide";
			m_hideTimerValid = true;
			TimerMgr.instance.Once(OnHideAnimTimeout, 0.5f, "Flymsg");
		}
	}

	private void OnHideAnimTimeout(float deltaTime)
	{
		if (m_hideTimerValid)
		{
			m_hideTimerValid = false;
			m_isPlayEndAnim = false;
			if (!(m_root == null))
			{
				CloseSelfFlymsg();
			}
		}
	}

	private void OnAnimEnd(string animName)
	{
		m_isPlayEndAnim = false;
		m_hideTimerValid = false;
		CloseSelfFlymsg();
	}

	private void CloseSelfFlymsg()
	{
		if (!m_isClosed)
		{
			m_isClosed = true;
			CloseFlymsg();
		}
	}

	private void InitMultiPlatform()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_TxtAccept.fontSize = 25f;
			m_TxtReject.fontSize = 25f;
		}
		RefreshIconActive();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshIconActive();
	}

	private void RefreshIconActive()
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		bool active = AppConfigManager.IsPcPlatformForUI && !isEnableGamePad;
		m_yes?.SetActive(active);
		m_no?.SetActive(active);
		m_acceptIconPc?.gameObject.SetActive(active);
		m_rejectIconPc?.gameObject.SetActive(active);
		m_acceptIconGamepad?.gameObject.SetActive(isEnableGamePad);
		m_rejectIconGamepad?.gameObject.SetActive(isEnableGamePad);
	}

	private void OnTouchPad(bool isPressed)
	{
		if (CanRespondInvite())
		{
			CancelCallback();
		}
	}

	private void OnOption(bool isPressed)
	{
		if (CanRespondInvite())
		{
			AcceptCallback();
		}
	}
}
