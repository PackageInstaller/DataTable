using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageNestCoopReadyInvite")]
public class PageNestCoopReadyInvite : Page
{
	private const string TXT_DESC = "Txt_Desc";

	private const string TXT_TIP = "Txt_TIP";

	private const string BTN_CANCEL = "Btn_Cancel";

	private const string BTN_ACCEPT = "Btn_Accept";

	private const string GO_CANCEL = "Go_Cancel";

	private const string GO_ACCEPT = "Go_Accept";

	private const string FILL_AMOUNT = "Fill_Amount";

	private const string IMG_HEAD = "Img_Head";

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtTip;

	private LButtonBinderWrap<UnityAction> m_btnCancel;

	private LButtonBinderWrap<UnityAction> m_btnAccept;

	private GameObjectBinderWrapBool m_goCancel;

	private GameObjectBinderWrapBool m_goAccept;

	private LImageBinderWrap<string> m_fillAmount;

	private LImageBinderWrap<string> m_imgHead;

	private Action m_onCancel;

	private Action m_onAccept;

	private bool m_isShowEnd;

	private LImage m_ImgLoading;

	private TimerComponent m_TimerComponent;

	private float m_Time;

	private TweenerCore<float, float, FloatOptions> m_Tweener;

	private Texture2D m_tmpHeadTex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("Txt_Desc", bind);
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("Txt_TIP", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("Btn_Cancel", bind);
		m_btnAccept = new LButtonBinderWrap<UnityAction>("Btn_Accept", bind);
		m_goCancel = new GameObjectBinderWrapBool("Go_Cancel", bind);
		m_goAccept = new GameObjectBinderWrapBool("Go_Accept", bind);
		m_fillAmount = new LImageBinderWrap<string>("Fill_Amount", bind);
		m_imgHead = new LImageBinderWrap<string>("Img_Head", bind);
	}

	public override void Created()
	{
		m_ImgLoading = bind.Get<LImage>("Fill_Amount");
		m_TimerComponent = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
		if (options is NestInviteData nestInviteData)
		{
			RefreshTip(nestInviteData.Desc);
			RefreshDesc(TDWordsTable.GetValue("nestcoop_invite_ready_text1"));
			m_onCancel = nestInviteData.OnCancel;
			m_onAccept = nestInviteData.OnAccept;
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, OnCancelShort);
			if (AppConfigManager.IsPcPlatformForUI)
			{
				ShowCancel(show: true);
				ShowAccept(show: true);
			}
			else
			{
				ShowCancel(show: false);
				ShowAccept(show: false);
			}
			m_TimerComponent.AddTimerOnce("NestDealy", StartTweener, 0.5f);
			m_Time = TDGameTable.GetData("NESTCOOP_WINDOW_TIME_PREPAREINVITE").intVal;
			if (m_Time <= 0f)
			{
				m_Time = nestInviteData.Time;
			}
			LuaShitManager.L_PlayerDisplayStore.DoFunc<int, Action<string, Texture2D>, bool>("loadHeadPicByPlayerId", (int)nestInviteData.PlayerId, OnTextureLoadFinished);
		}
	}

	public override void OnClose()
	{
		UnregisterEvents();
		m_isShowEnd = false;
		m_Tweener.Kill();
		m_Tweener = null;
		m_TimerComponent.RemoveTimer("NestInvite");
		m_TimerComponent.RemoveTimer("NestDealy");
		m_TimerComponent = null;
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, AcceptShort);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, OnCancelShort);
		base.OnClose();
	}

	private void RegisterEvents()
	{
		bind.Get<LButton>("Btn_Cancel")?.onClick.AddListener(OnCancel);
		bind.Get<LButton>("Btn_Accept")?.onClick.AddListener(OnAccept);
	}

	private void UnregisterEvents()
	{
		bind.Get<LButton>("Btn_Cancel")?.onClick.RemoveListener(OnCancel);
		bind.Get<LButton>("Btn_Accept")?.onClick.RemoveListener(OnAccept);
	}

	private void CloseCallBack(float deltaTime)
	{
		UIManager.Close<PageNestCoopReadyInvite>();
	}

	private bool IsCanOpen()
	{
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		if (proxyType == EWorldType.Dungeon || proxyType == EWorldType.NestCoop || proxyType == EWorldType.MultiDungeon || proxyType == EWorldType.Home || proxyType == EWorldType.HomeBase)
		{
			return false;
		}
		return true;
	}

	private void StartTweener(float deltaTime)
	{
		if (options is NestInviteData)
		{
			m_Tweener = DOTween.To(() => 1f, (float x) =>
			{
				SetFillAmount(x);
			}, 0f, m_Time).SetEase(Ease.Linear);
		}
		m_TimerComponent.AddTimerOnce("NestInvite", CloseCallBack, m_Time);
	}

	private void AcceptShort(bool isPress)
	{
		OnAccept();
	}

	private void OnCancelShort(bool isPress)
	{
		OnCancel();
	}

	private void OnCancel()
	{
		if (!m_isShowEnd)
		{
			m_isShowEnd = true;
			m_onCancel?.Invoke();
			UIManager.Close<PageNestCoopReadyInvite>();
		}
	}

	private void OnAccept()
	{
		if (m_isShowEnd)
		{
			return;
		}
		m_isShowEnd = true;
		if (AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg())
		{
			if (AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanResponseMultiFlyMsg())
			{
				m_onAccept?.Invoke();
			}
		}
		else
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
		}
		UIManager.Close<PageNestCoopReadyInvite>();
	}

	private void RefreshDesc(string desc)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Desc");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.text = desc;
		}
		else
		{
			MJLog.LogError("pageNestCoopReadyInvite prefab上找不到 Txt_Desc", ELogModule.NestCoop);
		}
	}

	private void RefreshTip(string tip)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_TIP");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.text = tip;
		}
		else
		{
			MJLog.LogError("pageNestCoopReadyInvite prefab上找不到 Txt_TIP", ELogModule.NestCoop);
		}
	}

	private void ShowCancel(bool show)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Cancel");
		if (gameObject != null)
		{
			gameObject.SetActive(show);
		}
		else
		{
			MJLog.LogError("pageNestCoopReadyInvite prefab上找不到 Go_Cancel", ELogModule.NestCoop);
		}
	}

	private void ShowAccept(bool show)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Accept");
		if (gameObject != null)
		{
			gameObject.SetActive(show);
		}
		else
		{
			MJLog.LogError("pageNestCoopReadyInvite prefab上找不到 Go_Accept", ELogModule.NestCoop);
		}
	}

	private void SetFillAmount(float amount)
	{
		LImage lImage = bind.Get<LImage>("Fill_Amount");
		if (lImage != null)
		{
			lImage.fillAmount = amount;
		}
	}

	private void SetHeadImage(Sprite sprite)
	{
		LImage lImage = bind.Get<LImage>("Img_Head");
		if (lImage != null)
		{
			lImage.sprite = sprite;
		}
		else
		{
			MJLog.LogError("pageNestCoopReadyInvite prefab上找不到 Img_Head", ELogModule.NestCoop);
		}
	}

	private void OnTextureLoadFinished(string iconStr, Texture2D texture)
	{
		LImage lImage = bind.Get<LImage>("Img_Head");
		if (lImage == null)
		{
			return;
		}
		if (iconStr != null)
		{
			lImage.LoadSprite(iconStr, isAtlas: false);
		}
		else if (texture != null)
		{
			if (m_tmpHeadTex != null)
			{
				PhotoManager.ReleaseTexture(m_tmpHeadTex);
				m_tmpHeadTex = null;
			}
			if (SetHeadSprite(texture))
			{
				m_tmpHeadTex = texture;
			}
			else
			{
				PhotoManager.ReleaseTexture(texture);
			}
		}
	}

	private bool SetHeadSprite(Texture2D tex)
	{
		LImage lImage = bind.Get<LImage>("Img_Head");
		if (lImage == null)
		{
			return false;
		}
		if (lImage != null)
		{
			Rect rect = new Rect(0f, 0f, tex.width, tex.height);
			Vector2 pivot = Vector2.one * 0.5f;
			lImage.sprite = Sprite.Create(tex, rect, pivot);
			return true;
		}
		return false;
	}
}
