using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class SharePanelController : APanelController
{
	private MonoSharePanelController monoData;

	private CanvasGroup _bgCanvasGroup;

	private CanvasGroup _rootCanvasGroup;

	private UserHeadItemView _headItem;

	private RawImage _screenShotImage;

	private RawImage _qrCodeImage;

	private RectTransform _captureAreaTrans;

	private RectTransform _resultAreaTrans;

	private RectTransform _screenShotImageTrans;

	private ShareDataAnalyticsType _shareDataAnalyticsType;

	private string _contentId;

	private bool _saved;

	private Queue<int> _socialMediaIDs = new Queue<int>();

	private Texture2D _rawTexture;

	private Texture2D _resultTexture;

	private string _screenCaptureHandle;

	protected override void OnOpen()
	{
		SharePanelData sharePanelData = (SharePanelData)Data;
		_shareDataAnalyticsType = sharePanelData.ShareType;
		_contentId = sharePanelData.ContentId;
		_bgCanvasGroup = monoData.goBg.GetComponent<CanvasGroup>();
		_rootCanvasGroup = monoData.goRoot.GetComponent<CanvasGroup>();
		_headItem = monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		_screenShotImage = monoData.goScreenShot.GetComponent<RawImage>();
		_qrCodeImage = monoData.transQRCode.GetComponent<RawImage>();
		_captureAreaTrans = monoData.goCaptureArea.transform as RectTransform;
		_resultAreaTrans = monoData.goResultArea.transform as RectTransform;
		_screenShotImageTrans = _screenShotImage.rectTransform;
		_bgCanvasGroup.alpha = 0f;
		_rootCanvasGroup.alpha = 0f;
		_screenCaptureHandle = MonoSingleton<ScreenCaptureManager>.Instance.RequestScreenCapture(OnRawScreenCaptureCompleted);
		Signals.Get<ShareSucceedSignal>().AddListener(OnShareSucceed);
	}

	protected override void OnClose()
	{
		Signals.Get<ShareSucceedSignal>().RemoveListener(OnShareSucceed);
		if (_socialMediaIDs.Count > 0)
		{
			while (_socialMediaIDs.Count > 0)
			{
				int socialMediaId = _socialMediaIDs.Dequeue();
				ShareManager.OnSharePanelClosed(_shareDataAnalyticsType, _contentId, _saved, shareSucceed: true, socialMediaId);
			}
		}
		else
		{
			ShareManager.OnSharePanelClosed(_shareDataAnalyticsType, _contentId, _saved, shareSucceed: false, 0);
		}
		if (!string.IsNullOrEmpty(_screenCaptureHandle))
		{
			MonoSingleton<ScreenCaptureManager>.Instance.CancelScreenCapture(_screenCaptureHandle);
		}
		CleanTextureResults();
	}

	protected override void OnShow()
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		_headItem.Refresh(model.UserData.head.headId, model.UserData.head.frameId);
		monoData.txtUIDNum.SetText(model.RoleId.ToString());
		monoData.txtPlayerName.SetText(model.RoleName);
		_qrCodeImage.texture = MonoSingleton<ShareManager>.Instance.ShareQRCodeTexture;
	}

	protected override void OnHide()
	{
	}

	private void OnRawScreenCaptureCompleted(Texture2D result)
	{
		_rawTexture = result;
		_screenShotImage.texture = _rawTexture;
		_bgCanvasGroup.alpha = 1f;
		_rootCanvasGroup.alpha = 1f;
		Rect rect = _resultAreaTrans.rect;
		float num = rect.width / rect.height;
		float num2 = (float)result.width / (float)result.height;
		_screenShotImageTrans.sizeDelta = ((num > num2) ? new Vector2(rect.height * num2, rect.height) : new Vector2(rect.width, rect.width / num2));
		Rect screenRect = UIUtils.GetScreenRect(_captureAreaTrans);
		_screenCaptureHandle = MonoSingleton<ScreenCaptureManager>.Instance.RequestScreenCapture(OnResultScreenCaptureCompleted, screenRect);
	}

	private void OnResultScreenCaptureCompleted(Texture2D result)
	{
		_resultTexture = result;
		monoData.GetComponentInChildren<UIBlurStatic>().DoStartEffect();
		_screenCaptureHandle = null;
	}

	private void OnShareSucceed(int socialMediaID)
	{
		_socialMediaIDs.Enqueue(socialMediaID);
		ModelFacade4Lobby.GetModel<ModelTask>()?.Req_ShareGame();
	}

	private void OnBtnSaveClick()
	{
		if (!(_resultTexture == null))
		{
			_saved = true;
			ShareManager.SavePNGToMediaStore(_resultTexture);
		}
	}

	private void OnBtnFaceBookClick()
	{
		if (!(_resultTexture == null))
		{
			MonoSingleton<ShareManager>.Instance.Share(5, _resultTexture);
		}
	}

	private void OnBtnInstagramClick()
	{
		if (!(_resultTexture == null))
		{
			MonoSingleton<ShareManager>.Instance.Share(4, _resultTexture);
		}
	}

	private void OnBtnLineClick()
	{
		if (!(_resultTexture == null))
		{
			MonoSingleton<ShareManager>.Instance.Share(6, _resultTexture);
		}
	}

	private void OnBtnCloseClick()
	{
		Close();
	}

	private void CleanTextureResults()
	{
		if (_rawTexture != null)
		{
			Object.DestroyImmediate(_rawTexture);
			_rawTexture = null;
		}
		if (_resultTexture != null)
		{
			Object.DestroyImmediate(_resultTexture);
			_resultTexture = null;
		}
		_screenShotImage.texture = null;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSharePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnSave.onClick.AddListener(OnBtnSaveClick);
		monoData.btnFaceBook.onClick.AddListener(OnBtnFaceBookClick);
		monoData.btnInstagram.onClick.AddListener(OnBtnInstagramClick);
		monoData.btnLine.onClick.AddListener(OnBtnLineClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnSave.onClick.RemoveListener(OnBtnSaveClick);
		monoData.btnFaceBook.onClick.RemoveListener(OnBtnFaceBookClick);
		monoData.btnInstagram.onClick.RemoveListener(OnBtnInstagramClick);
		monoData.btnLine.onClick.RemoveListener(OnBtnLineClick);
	}
}
