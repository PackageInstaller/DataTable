using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboDuelInviteWaiting")]
public class PageKiboDuelInviteWaiting : Page, IEscSystem, IUISystem
{
	protected const string TEXT_TITLE = "text_title";

	protected const string TEXT_CONTENT = "text_content";

	protected const string BTN_CANCEL = "btn_cancel";

	protected const string IMG_FILL_AMOUNT = "img_fillAmount";

	protected const string ACTIVE_BTN_ACCEPT = "active_btnAccept";

	protected const string ACTIVE_LINE = "active_line";

	protected const string BTN_ACCEPT = "btn_accept";

	protected const string BTN_TXT_LEFT = "btn_txtLeft";

	protected const string BTN_TXT_RIGHT = "btn_txtRight";

	protected LTextMeshProUGUIBinderWrap<string> m_textTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_textContent;

	protected LButtonBinderWrap<UnityAction> m_btnCancel;

	protected LImageBinderWrapFloat m_imgFillAmount;

	protected GameObjectBinderWrapBool m_activeBtnAccept;

	protected GameObjectBinderWrapBool m_activeLine;

	protected LButtonBinderWrap<UnityAction> m_btnAccept;

	protected GameObjectBinderWrapBool m_btnTxtLeft;

	protected GameObjectBinderWrapBool m_btnTxtRight;

	protected const string CELL_HEAD_PIC = "cellHeadPic";

	protected const string CONTENT_LEFT = "contentLeft";

	protected const string RECT_BTN_CANCEL = "rect_btnCancel";

	protected RectTransform m_cellHeadPic;

	protected LayoutElement m_contentLeft;

	protected RectTransform m_rectBtnCancel;

	private ModuleHeadPic m_HeadPic;

	protected int m_playerId;

	private TimerComponent m_TimerComponent;

	private float C_INVITE_ACCEPT = 30f;

	private TweenerCore<float, float, FloatOptions> m_Tweener;

	private float m_leftTime;

	protected int m_showMode = 1;

	private LuaFunction m_onClickAccept;

	private LuaFunction m_onClickCancel;

	private readonly Vector2 NoHasAcceptAnchorPosition = new Vector2(5f, 0f);

	private readonly Vector2 HasAcceptAnchorPosition = new Vector2(0f, 0f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellHeadPic = bind.GetComponent<RectTransform>("cellHeadPic");
		m_contentLeft = bind.GetComponent<LayoutElement>("contentLeft");
		m_rectBtnCancel = bind.GetComponent<RectTransform>("rect_btnCancel");
		m_textTitle = new LTextMeshProUGUIBinderWrap<string>("text_title", bind);
		m_textContent = new LTextMeshProUGUIBinderWrap<string>("text_content", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btn_cancel", bind);
		m_imgFillAmount = new LImageBinderWrapFloat("img_fillAmount", bind);
		m_activeBtnAccept = new GameObjectBinderWrapBool("active_btnAccept", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_btnAccept = new LButtonBinderWrap<UnityAction>("btn_accept", bind);
		m_btnTxtLeft = new GameObjectBinderWrapBool("btn_txtLeft", bind);
		m_btnTxtRight = new GameObjectBinderWrapBool("btn_txtRight", bind);
	}

	public override void Created()
	{
		m_HeadPic = AddModule<ModuleHeadPic, GameObject>(this, m_cellHeadPic?.gameObject);
		if (m_HeadPic == null)
		{
			MJLog.LogError("ModuleHeadPic模块初始化失败");
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_TimerComponent = AddComponent<TimerComponent>();
		m_btnCancel.Add = OnClick_CancelInvite;
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, CancelShort);
		m_btnAccept.Add = OnClick_Accept;
		if (options is LuaUIOptions luaUIOptions)
		{
			m_playerId = luaUIOptions.Get<int>("playerId");
			m_HeadPic.SetHeadPic((ulong)m_playerId, AfterLoader);
			m_textTitle.Value = luaUIOptions.Get<string>("title");
			m_textContent.Value = luaUIOptions.Get<string>("content");
			m_showMode = luaUIOptions.Get<int>("showMode");
			m_onClickAccept = luaUIOptions.Get<LuaFunction>("acceptAction");
			m_onClickCancel = luaUIOptions.Get<LuaFunction>("cancelAction");
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_btnTxtLeft.Value = false;
			m_btnTxtRight.Value = false;
		}
		RefreshShowMode();
		m_leftTime = C_INVITE_ACCEPT;
		m_imgFillAmount.Value = m_leftTime / C_INVITE_ACCEPT;
		m_TimerComponent.AddTimer("MultiInvite", CloseCallBack, 1f);
		m_Tweener = DOTween.To(() => m_imgFillAmount.Value, (float x) =>
		{
			m_imgFillAmount.Value = x;
		}, 0f, m_leftTime).SetEase(Ease.Linear);
	}

	private void CloseCallBack(float time)
	{
		m_leftTime--;
		if (m_leftTime <= 0f)
		{
			m_TimerComponent.RemoveTimer("MultiInvite");
			if (m_showMode == 2)
			{
				string value = TDWordsTable.GetValue("ui_kiboDuel_18");
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
			}
			UIManager.Close(name);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnHide()
	{
	}

	public override void OnClose()
	{
		m_btnCancel.Remove = OnClick_CancelInvite;
		m_btnAccept.Remove = OnClick_Accept;
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, CancelShort);
		m_Tweener.Kill();
		m_TimerComponent.RemoveTimer("MultiInvite");
		if (m_TimerComponent.FindTimer("openSlider"))
		{
			m_TimerComponent.RemoveTimer("openSlider");
		}
		m_TimerComponent.ClearTimer();
		m_onClickAccept?.Dispose();
		m_onClickAccept = null;
		m_onClickCancel?.Dispose();
		m_onClickCancel = null;
		base.OnClose();
	}

	public void OnEsc()
	{
		EscHandle();
	}

	private void EscHandle()
	{
		OnClick_CancelInvite();
	}

	protected virtual void OnClick_CancelInvite()
	{
		switch (m_showMode)
		{
		case 3:
			if (m_onClickCancel != null)
			{
				m_onClickCancel.Action();
			}
			break;
		case 4:
			if (m_onClickCancel != null)
			{
				m_onClickCancel.Action();
			}
			break;
		case 2:
			StoreManager.GetStore<KiboArenaStore>().CancelReqInvitePlayer(m_playerId);
			UIManager.Close(name);
			break;
		}
	}

	protected virtual void OnClick_Accept()
	{
		if (m_showMode == 4 && m_onClickAccept != null)
		{
			m_onClickAccept.Action();
		}
	}

	private void AfterLoader()
	{
	}

	private void AcceptShort(bool isPress)
	{
		OnClick_Accept();
	}

	private void CancelShort(bool isPress)
	{
		OnClick_CancelInvite();
	}

	private void RefreshShowMode()
	{
		switch (m_showMode)
		{
		case 1:
			m_activeBtnAccept.Value = true;
			m_activeLine.Value = true;
			m_contentLeft.ignoreLayout = true;
			m_rectBtnCancel.anchoredPosition = HasAcceptAnchorPosition;
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_13_Invite_Send");
			break;
		case 2:
			m_activeBtnAccept.Value = false;
			m_activeLine.Value = false;
			m_contentLeft.ignoreLayout = false;
			m_rectBtnCancel.anchoredPosition = NoHasAcceptAnchorPosition;
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_13_Invite_Send");
			break;
		case 3:
			m_activeBtnAccept.Value = false;
			m_activeLine.Value = false;
			m_contentLeft.ignoreLayout = false;
			m_rectBtnCancel.anchoredPosition = NoHasAcceptAnchorPosition;
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_13_Invite_Send");
			break;
		default:
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_14_Invite_Received");
			break;
		}
	}
}
