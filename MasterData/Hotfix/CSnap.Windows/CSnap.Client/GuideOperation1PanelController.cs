using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class GuideOperation1PanelController : APanelController
{
	private MonoGuideOperation1PanelController monoData;

	public float DelayCloseTime = 3f;

	private float curTime;

	protected override void OnOpen()
	{
		AddUpdate();
		Signals.Get<GuideNormalParamSignal>().AddListener(ShowContent);
		monoData.goRoot.GetComponent<Animation>()?.Play("Ani_GuideOperation1PanelController_Hand_Idle");
	}

	protected override void OnClose()
	{
		Signals.Get<GuideNormalParamSignal>().RemoveListener(ShowContent);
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

	private void ShowContent(int param)
	{
		monoData.goEffctL.SetActive(param == 1);
		monoData.goHighCircleL.SetActive(param == 1);
		monoData.goEffctR.SetActive(param != 1);
		monoData.goHighCircleR.SetActive(param != 1);
		monoData.txtTips.SetText((ulong)((param == 1) ? 33348 : 33349));
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideOperation1PanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
