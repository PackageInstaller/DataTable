using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ShareChooseUICtrl : UIControllerBase
{
	private int ShareType = -1;

	public Texture2D ShareTex;

	private List<ConfigDataCharacterInfo> m_HeroList;

	private ShareUIController m_shareUICtrl;

	public bool m_bAutoSaveMode;

	public ShareCardTenUICtrl m_shareTenCardUICtrl;

	public Action onShareEnd;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgBack;

	[AutoBind("./ButtonGroup/WeiboButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShareWb;

	[AutoBind("./ButtonGroup/WeChatButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShareWC;

	[AutoBind("./ButtonGroup/FriendButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShareFriend;

	[AutoBind("./ButtonGroup/QQButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShareQQ;

	[AutoBind("./ButtonGroup/QQSpaceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShareQQSpace;

	[AutoBind("./ButtonGroup/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSave;

	[AutoBind("./CutScene/SceneDummy/CutSceneImage", AutoBindAttribute.InitState.NotInit, false)]
	public RawImage m_cutsceneImg;

	[AutoBind("./CutScene", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_objCutScene;

	[AutoBind("./ShareUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shareprefabRoot;

	[AutoBind("./ShareCardTenUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shareprefabCardTenRoot;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_shareUICtrl = GameObjectUtility.AddControllerToGameObject<ShareUIController>(m_shareprefabRoot);
		m_shareTenCardUICtrl = GameObjectUtility.AddControllerToGameObject<ShareCardTenUICtrl>(m_shareprefabCardTenRoot);
		m_btnSave.onClick.AddListener(OnSave);
	}

	public void OnSave()
	{
		try
		{
			PDSDK.Instance.doSaveImageToPhotoLibrary(SDKHelper.ShareImagePath);
			string arg = Application.dataPath + "/Screenshots";
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PCSaveSucceed), arg));
		}
		catch
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveFailed);
		}
	}

	public UIProcess CreateShowUIProcess()
	{
		m_shareprefabRoot.SetActiveSafely(p2: false);
		m_buttonGroup.SetActiveSafely(p2: false);
		m_btnBack.SetActiveSafely(p2: false);
		m_shareTenCardUICtrl.Hide();
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: true);
			p1(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Close", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: false);
			p1(obj: false);
		});
	}

	public void Show(Action p1, Action p2, List<ConfigDataCharacterInfo> p3 = null)
	{
		m_HeroList = p3;
		if (m_HeroList != null)
		{
			ShareType = 0;
			m_shareTenCardUICtrl.Show(m_HeroList, () =>
			{
				StartCoroutine(BeginShare(p1, p2));
			});
		}
		else
		{
			ShareType = -1;
			m_shareTenCardUICtrl.Hide();
			StartCoroutine(BeginShare(p1, p2));
		}
	}

	public override void Clear()
	{
		base.Clear();
		ShareTex = null;
	}

	public void Show(Action p1, Action p2, ConfigDataCharacterInfo p3)
	{
		m_HeroList = null;
		ShareType = 2;
		m_shareTenCardUICtrl.Hide();
		m_shareUICtrl.ShowHeroCfg(p3);
		StartCoroutine(BeginShare(p1, p2));
	}

	public void Show(Action p1, Action p2)
	{
		m_HeroList = null;
		ShareType = -1;
		m_shareTenCardUICtrl.Hide();
		StartCoroutine(BeginShare(p1, p2));
	}

	public void OnCaptureBefore()
	{
		m_btnBack.SetActiveSafely(p2: false);
		m_shareprefabRoot.SetActiveSafely(p2: true);
		m_shareUICtrl.Show(ShareType);
		m_buttonGroup.SetActiveSafely(p2: false);
		m_objCutScene.SetActiveSafely(p2: false);
		m_imgBack.SetActiveSafely(p2: false);
		Singleton<TouchEffectSystem>.Instance.SetActive(p1: false);
		CommonUITask.Instance.m_mainCtrl.m_noticeGameObject.SetActiveSafely(p2: false);
	}

	public void OnCaptureAfter()
	{
		Singleton<TouchEffectSystem>.Instance.SetActive(p1: true);
		m_imgBack.SetActiveSafely(p2: true);
		m_objCutScene.SetActiveSafely(p2: true);
		if (!m_bAutoSaveMode)
		{
			m_buttonGroup.SetActiveSafely(p2: true);
		}
		m_shareprefabRoot.SetActiveSafely(p2: false);
		m_btnBack.SetActiveSafely(p2: true);
		if (m_HeroList != null)
		{
			m_shareTenCardUICtrl.Hide();
		}
	}

	private IEnumerator BeginShare(Action p1, Action p2)
	{
		p1?.Invoke();
		yield return 1;
		if (m_HeroList != null)
		{
			yield return new WaitForSeconds(0.5f);
		}
		OnCaptureBefore();
		yield return new WaitForEndOfFrame();
		Texture2D texture2D = ScreenCapture.CaptureScreenshotAsTexture();
		if (ShareTex == null)
		{
			ShareTex = new Texture2D(texture2D.width, texture2D.height, TextureFormat.RGBA32, mipChain: false);
		}
		else if (ShareTex.width != texture2D.width || ShareTex.height != texture2D.height)
		{
			UnityEngine.Object.Destroy(ShareTex);
			ShareTex = new Texture2D(texture2D.width, texture2D.height, TextureFormat.RGBA32, mipChain: false);
		}
		Color[] pixels = texture2D.GetPixels();
		for (int i = 0; i < pixels.Length; i++)
		{
			pixels[i] = new Color(pixels[i].r, pixels[i].g, pixels[i].b, 1f);
		}
		ShareTex.SetPixels(pixels);
		ShareTex.Apply();
		OnCaptureAfter();
		p2?.Invoke();
		m_cutsceneImg.texture = ShareTex;
		Texture2D texture2D2 = CommonUtility.ResizeTexture(ShareTex, CommonUtility.ImageFilterMode.Average, 150f / (float)ShareTex.width);
		string shareImagePath = SDKHelper.ShareImagePath;
		string shareThumbImagePath = SDKHelper.ShareThumbImagePath;
		if (ShareTex.width > 1920)
		{
			ShareTex = CommonUtility.ResizeTexture(ShareTex, CommonUtility.ImageFilterMode.Average, 1920f / (float)ShareTex.width);
		}
		File.WriteAllBytes(shareImagePath, ShareTex.EncodeToJPG(100));
		File.WriteAllBytes(shareThumbImagePath, texture2D2.EncodeToJPG(100));
		UnityEngine.Object.Destroy(texture2D);
		UnityEngine.Object.Destroy(texture2D2);
		if (onShareEnd != null)
		{
			onShareEnd();
		}
	}
}
