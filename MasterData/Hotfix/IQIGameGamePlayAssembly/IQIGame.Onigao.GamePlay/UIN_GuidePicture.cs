using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuidePicture : UIBaseNode
{
	protected class UIB_UIN_GuidePicture
	{
		public RectTransform imageRect { get; protected set; }

		public ExRawImage rawImage { get; protected set; }

		public ExCanvas pictureGuideCanvas { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("imageRect", out var value);
			imageRect = value;
			__binding.TryGetVariableValue<ExRawImage>("rawImage", out var value2);
			rawImage = value2;
			__binding.TryGetVariableValue<ExCanvas>("pictureGuideCanvas", out var value3);
			pictureGuideCanvas = value3;
		}
	}

	private uint _delayShowTimer;

	private uint _delayCloseTimer;

	private GameObject targetObject;

	private int guideId { get; set; }

	private int guideSubId { get; set; }

	private GuideStepPictureTemplateData templateData { get; set; }

	protected UIB_UIN_GuidePicture ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuidePicture();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		ui.pictureGuideCanvas.UpdateSortingOrderByParent();
		DelayCloseImage().Forget();
	}

	protected override void OnHide()
	{
		StopShowTimer();
		StopCloseTimer();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private async UniTask DelayCloseImage()
	{
		StopCloseTimer();
		if (templateData.closeTime > 0)
		{
			try
			{
				_delayCloseTimer = ManagerCenter.Timer.StartOneTimer(templateData.closeTime);
				await _delayCloseTimer.AwaitTimer();
			}
			catch (Exception)
			{
			}
			_delayCloseTimer = 0u;
			Hide();
		}
	}

	private async UniTask LoadImage()
	{
		string texturePath = PathConstant.GetTexturePath(templateData.picturePath);
		ExRawImage rawImage = ui.rawImage;
		rawImage.texture = await resLoader.LoadABAssetAwait<Texture2D>(texturePath);
		ui.rawImage.SetActive(isActive: false);
	}

	private void SetImageSize()
	{
		Vector2 sizeDelta = new Vector2(templateData.width, templateData.height);
		ui.imageRect.sizeDelta = sizeDelta;
	}

	private void SetPosition()
	{
		Vector3 vector = new Vector3(templateData.offsetX, templateData.offsetY, 0f);
		ui.imageRect.anchoredPosition = vector;
	}

	private async UniTask ShowImage()
	{
		StopShowTimer();
		if (templateData.startTime > 0)
		{
			try
			{
				_delayShowTimer = ManagerCenter.Timer.StartOneTimer(templateData.startTime);
				await _delayShowTimer.AwaitTimer();
			}
			catch (Exception)
			{
			}
			_delayShowTimer = 0u;
		}
		ui.rawImage.SetActive(isActive: true);
	}

	public async UniTaskVoid Show(int guideId, int guideSubId, GuideStepPictureTemplateData templateData)
	{
		this.guideId = guideId;
		this.guideSubId = guideSubId;
		this.templateData = templateData;
		try
		{
			targetObject = await Singleton<GuideModule>.Instance.FindTargetObject(templateData.templateType, templateData.guidePath);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (Exception ex2)
		{
			LogGame.LogError($"引导图片显示失败: {ex2.Message}，引导ID: {guideId},引导子ID: {guideSubId}");
			return;
		}
		await LoadImage();
		SetImageSize();
		SetPosition();
		Show();
		await ShowImage();
	}

	private void StopShowTimer()
	{
		if (_delayShowTimer != 0)
		{
			_delayShowTimer.StopTimer();
			_delayShowTimer = 0u;
		}
	}

	private void StopCloseTimer()
	{
		if (_delayCloseTimer != 0)
		{
			_delayCloseTimer.StopTimer();
			_delayCloseTimer = 0u;
		}
	}
}
