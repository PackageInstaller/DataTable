using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

namespace UI.MultiPlatform;

[Serializable]
public class UIEventSwitchElement
{
	protected Color mSingleColor = new Color(1f, 0.51f, 0f);

	protected Color mPluralColor = new Color(0f, 0.93f, 1f);

	public string Description;

	public GameObject Mobile;

	public GameObject PC;

	public GameObject NS;

	public GameObject PS;

	private bool mIsGeted;

	private Color mColor;

	private Color JNAOEIEMMII()
	{
		if (mIsGeted)
		{
			return mColor;
		}
		int num = Singleton<CGGKCEHIHCH>.Instance.NDGEHHBGMIO();
		ref Color reference = ref mColor;
		Color color;
		if (num == -1)
		{
			color = mSingleColor;
		}
		else
		{
			color = ((num % 2 == 0) ? mPluralColor : mSingleColor);
		}
		reference = color;
		mIsGeted = true;
		return mColor;
	}

	private void OHJGPKBOBME(bool ECHPONAECLP, bool ELLLMPMEFNP, bool APBNKGDCGNO, bool BCPCDILGAGH)
	{
		Mobile.SetActive(ECHPONAECLP);
		PC.SetActive(BCPCDILGAGH);
		NS.SetActive(APBNKGDCGNO);
		PS.SetActive(ELLLMPMEFNP);
		KHAOEIGGEMK(ECHPONAECLP, ELLLMPMEFNP, APBNKGDCGNO, BCPCDILGAGH);
	}

	private void KHAOEIGGEMK(bool ECHPONAECLP, bool ELLLMPMEFNP, bool APBNKGDCGNO, bool BCPCDILGAGH)
	{
		GameObject gameObject = null;
		if (ECHPONAECLP)
		{
			gameObject = Mobile;
		}
		else if (BCPCDILGAGH)
		{
			gameObject = PC;
		}
		else if (APBNKGDCGNO)
		{
			gameObject = NS;
		}
		else if (ELLLMPMEFNP)
		{
			gameObject = PS;
		}
		if (Mobile == null)
		{
			Debug.LogError("多平台按钮事件替换错误,没有参照的Mobile物体参照");
		}
		else
		{
			if (!(gameObject != null))
			{
				return;
			}
			EventTriggerListener component = Mobile.GetComponent<EventTriggerListener>();
			if (component != null)
			{
				EventTriggerListener.GMBACJEEACH(gameObject).onClick = component.onClick;
				return;
			}
			ButtonEventTriggerListener component2 = Mobile.GetComponent<ButtonEventTriggerListener>();
			if (component2 != null)
			{
				ButtonEventTriggerListener.GMBACJEEACH(gameObject).onClick = component2.onClick;
				return;
			}
			Button component3 = Mobile.GetComponent<Button>();
			Button component4 = gameObject.GetComponent<Button>();
			if (component3 != null && component4 != null)
			{
				component4.onClick = component3.onClick;
			}
		}
	}

	public void GGKJCGLJEKO(JNPNBDMGFKB.JEJPLLIPMBJ NNFMDDGKCDD)
	{
		switch (NNFMDDGKCDD)
		{
		case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
			OHJGPKBOBME(ECHPONAECLP: true, ELLLMPMEFNP: false, APBNKGDCGNO: false, BCPCDILGAGH: false);
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
			OHJGPKBOBME(ECHPONAECLP: false, ELLLMPMEFNP: true, APBNKGDCGNO: false, BCPCDILGAGH: false);
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch:
			OHJGPKBOBME(ECHPONAECLP: false, ELLLMPMEFNP: false, APBNKGDCGNO: true, BCPCDILGAGH: false);
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
			OHJGPKBOBME(ECHPONAECLP: false, ELLLMPMEFNP: false, APBNKGDCGNO: false, BCPCDILGAGH: true);
			break;
		}
	}
}
