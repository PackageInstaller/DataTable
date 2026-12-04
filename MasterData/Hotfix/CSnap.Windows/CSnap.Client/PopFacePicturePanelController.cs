#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class PopFacePicturePanelController : APanelController
{
	private MonoPopFacePicturePanelController monoData;

	private ModelFacePicture _modelFacePicture;

	private FacePictureInfo _showInfo;

	private CanvasGroup _canvasGrpFaceImage;

	protected override void OnOpen()
	{
		if (_modelFacePicture == null)
		{
			_modelFacePicture = ModelFacade4Lobby.GetModel<ModelFacePicture>();
		}
		if (_canvasGrpFaceImage == null)
		{
			_canvasGrpFaceImage = monoData.rawimgFaceImage.GetComponent<CanvasGroup>();
		}
		monoData.toggleSkip.isOn = false;
		monoData.toggleSkip.onValueChanged.AddListener(OnToggleValueChanged);
		if (Data == null)
		{
			SetShowFaceImage(isShow: false);
			return;
		}
		if (Data == null)
		{
			CSnapLogInstance.Error("出现了不可能的情况1。界面触发保底");
			SetShowFaceImage(isShow: false);
			return;
		}
		FacePictureUIParamData facePictureUIParamData = (FacePictureUIParamData)Data;
		_showInfo = facePictureUIParamData.data;
		if (_showInfo == null || _showInfo.Id == 0)
		{
			CSnapLogInstance.Error("出现了不可能的情况2。界面触发保底");
			SetShowFaceImage(isShow: false);
		}
		else
		{
			PopShow();
			_modelFacePicture.SaveFacePictureState(_showInfo.Id);
		}
	}

	protected override void OnClose()
	{
		_showInfo = null;
		monoData.toggleSkip.onValueChanged.RemoveListener(OnToggleValueChanged);
	}

	private void PopShow()
	{
		_modelFacePicture.LookFacePictureInfo(_showInfo);
		SetShowFaceImage(isShow: false);
		int cacheId = _showInfo.Id;
		_modelFacePicture.GetTextureByUrl(_showInfo.Image, (bool result, Texture2D tex) =>
		{
			if (_showInfo != null && _showInfo.Id == cacheId && !(monoData == null) && !(monoData.rawimgFaceImage.gameObject == null))
			{
				SetShowFaceImage(result);
				if (result)
				{
					monoData.rawimgFaceImage.texture = tex;
					monoData.rawimgFaceImage.SetNativeSize();
				}
			}
		});
	}

	private void SetShowFaceImage(bool isShow)
	{
		_canvasGrpFaceImage.alpha = (isShow ? 1 : 0);
	}

	private void OnToggleValueChanged(bool isOn)
	{
		_modelFacePicture.SaveFacePictureFuncState(!isOn);
	}

	private void OnBtnGotoClick()
	{
		NavigateController.Instance.DoNavigateByCustom((ENavigate)_showInfo.JumpType, _showInfo.JumpId, _showInfo.JumpId2);
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPopFacePicturePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGoto.onClick.AddListener(OnBtnGotoClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGoto.onClick.RemoveListener(OnBtnGotoClick);
	}
}
