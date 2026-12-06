using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ServiceAgreementDailogCtrl : HotBehaviour
{
	public RawImage Mask;

	public Text Title;

	public TextMeshProUGUI ServiceAgreement;

	public ScrollRect Scroll;

	public GameObject Form;

	public GameObject OnClickBotton;

	public GameObject UnclickableBotton;

	private CallBackBool _OnClickButton;

	private bool isReadOver;

	public override void Update()
	{
		if (Scroll.verticalNormalizedPosition < 0.01f)
		{
			isReadOver = true;
			OnClickBotton.SetActive(value: true);
			UnclickableBotton.SetActive(value: false);
		}
	}

	private void OnEnable()
	{
		Scroll.verticalNormalizedPosition = 1f;
	}

	public static void GetDialog(string title, string desc, CallBackBool OnClickButton = null, bool isShowForm = false, bool isContentUser = false)
	{
		TraditionalChineseLoginSceneCtrl.inst.ServiceAgreementDailog.GetHotComponent<ServiceAgreementDailogCtrl>().Init(title, desc, OnClickButton, isShowForm, isContentUser);
	}

	private void Init(string title, string desc, CallBackBool OnClickButton, bool isShowForm = false, bool isContentUser = false)
	{
		if (isShowForm)
		{
			Form.SetActive(value: true);
		}
		else
		{
			Form.SetActive(value: false);
		}
		_OnClickButton = OnClickButton;
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		Title.text = title;
		ServiceAgreement.text = desc;
		ServiceAgreement.rectTransform.sizeDelta = new Vector2(ServiceAgreement.rectTransform.sizeDelta.x, ServiceAgreement.preferredHeight + 1f);
		OnClickBotton.SetActive(value: false);
		UnclickableBotton.SetActive(value: true);
		if (isContentUser)
		{
			isReadOver = true;
			OnClickBotton.SetActive(value: true);
			UnclickableBotton.SetActive(value: false);
		}
		else
		{
			isReadOver = false;
			OnClickBotton.SetActive(value: false);
			UnclickableBotton.SetActive(value: true);
		}
	}

	public void OnClickButton()
	{
		if (_OnClickButton != null)
		{
			_OnClickButton(isReadOver);
		}
	}
}
