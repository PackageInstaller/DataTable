using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class GuideOperationIntroducePanelController : APanelController
{
	private MonoGuideOperationIntroducePanelController monoData;

	private UIImageCarousel _imageCarousel;

	private string OpenPanelAudio = "play_ui_entertype_big";

	private string ClosePanelAudio = "play_ui_entertype_big";

	public float DelayCloseTime = 5f;

	private float curTime;

	protected override void OnOpen()
	{
		AddUpdate();
		Signals.Get<GuideOperationIntroduceDataSignal>().AddListener(RefreshOperationData);
		AudioManager.Instance.PostVFXEvent(OpenPanelAudio);
	}

	protected override void OnClose()
	{
		Signals.Get<GuideOperationIntroduceDataSignal>().RemoveListener(RefreshOperationData);
		_imageCarousel?.StopPlaying();
		_imageCarousel = null;
		AudioManager.Instance.PostVFXEvent(ClosePanelAudio);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		curTime += Time.deltaTime;
		if (DelayCloseTime <= curTime)
		{
			curTime = 0f;
			monoData.btnClose.gameObject.SetActive(value: true);
			monoData.txtHint.gameObject.SetActive(value: true);
			monoData.txtHintDelay.gameObject.SetActive(value: false);
			RemoveUpdate();
		}
		else
		{
			monoData.btnClose.gameObject.SetActive(value: false);
			monoData.txtHint.gameObject.SetActive(value: false);
			monoData.txtHintDelay.gameObject.SetActive(value: true);
			UITextMeshPro component = monoData.txtHintDelay.GetComponent<UITextMeshPro>();
			string language = LocalizationManager.Instance.GetLanguage(33454uL);
			int num = (int)curTime;
			component.text = string.Format(language, DelayCloseTime - (float)num);
		}
	}

	private void RefreshOperationData(GuideOperationIntroduceParameterData data)
	{
		if ((object)_imageCarousel == null)
		{
			_imageCarousel = monoData.rawimgOperationIcon.GetComponent<UIImageCarousel>();
		}
		_imageCarousel?.SetIconList(data.iconList);
		_imageCarousel?.InitAndPlay();
		monoData.txtTitle.SetText(data.titleId);
		monoData.txtTips.SetText(data.tipsId);
	}

	private void OnBtnClose()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideOperationIntroducePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnClose);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnClose);
	}
}
