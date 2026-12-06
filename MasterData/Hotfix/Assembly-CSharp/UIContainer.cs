using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UIContainer : UICommonContainer
{
	[SerializeField]
	private bool onAwakeInit;

	[SerializeField]
	private int hintId;

	private Button ILBHDFODPJI;

	private Action OCAOKECFOJH;

	public bool ChangeAllIcon;

	[SerializeField]
	private Sprite icon;

	[CompilerGenerated]
	private bool DAAMBNGHJCO__BackingField;

	public bool enableSoundController;

	public int soundID;

	public int toggleOnID;

	public int toggleOffID;

	public int pressID;

	public int eventClickID;

	[SerializeField]
	private bool enableTips;

	public ButtonTipsHelper.KPCINCKICDN tipsType = ButtonTipsHelper.KPCINCKICDN.PPT;

	public int tipsTitle;

	public int tipsId;

	public int MOMEFAKPFBL => hintId;

	public new GameObject HFMJBAMEBMN
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0002: ldloc 0 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool GHLGOHAFBLD
	{
		[CompilerGenerated]
		get
		{
			return DAAMBNGHJCO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DAAMBNGHJCO__BackingField = value;
		}
	}

	public Button JMMBMPEOOIA()
	{
		return ILBHDFODPJI;
	}

	public void MHLFEFBFICI(string EFBNCCHMFCE)
	{
		if (!(KNACCEJCOMG == null))
		{
			UITemplate component = KNACCEJCOMG.GetComponent<UITemplate>();
			if (!(component == null) && component.Texts.Length != 0 && EFBNCCHMFCE != null && (bool)component.Texts[0])
			{
				component.Texts[0].text = EFBNCCHMFCE;
			}
		}
	}

	public void MHLFEFBFICI(uint KFHKDLHKMLC)
	{
		if (KNACCEJCOMG == null)
		{
			return;
		}
		UITemplate component = KNACCEJCOMG.GetComponent<UITemplate>();
		if (!(component == null) && LKPKEOCIFAI.GJBEGBIIAGH != null)
		{
			LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(KFHKDLHKMLC, ignoreEmpty: true);
			if (component.Texts.Length != 0 && dataById != null && (bool)component.Texts[0])
			{
				component.Texts[0].text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
			}
		}
	}

	protected new void OnEnable()
	{
	}

	public Button BAELAHFIHKD()
	{
		if (GHLGOHAFBLD)
		{
			return ILBHDFODPJI;
		}
		if (prefab == null)
		{
			return null;
		}
		LKIABHJKILA();
		KNACCEJCOMG = UnityEngine.Object.Instantiate(prefab, transform);
		KNACCEJCOMG.name = "Btn_Content";
		UITemplate component = KNACCEJCOMG.GetComponent<UITemplate>();
		if ((bool)component)
		{
			if (component.Images.Length != 0)
			{
				if (ChangeAllIcon)
				{
					Image[] images = component.Images;
					for (int i = 0; i < images.Length; i++)
					{
						images[i].sprite = icon;
					}
				}
				else if ((bool)component.Images[0])
				{
					component.Images[0].sprite = icon;
				}
			}
			if (LKPKEOCIFAI.GJBEGBIIAGH != null)
			{
				LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(hintId, ignoreEmpty: true);
				if (component.Texts.Length != 0 && dataById != null && (bool)component.Texts[0])
				{
					component.Texts[0].text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
				}
			}
		}
		if (enableSoundController)
		{
			ButtonSoundController buttonSoundController = KNACCEJCOMG.GetComponent<ButtonSoundController>();
			if (buttonSoundController == null)
			{
				buttonSoundController = KNACCEJCOMG.AddComponent<ButtonSoundController>();
			}
			buttonSoundController.soundID = soundID;
			buttonSoundController.toggleOnID = toggleOnID;
			buttonSoundController.toggleOffID = toggleOffID;
			buttonSoundController.pressID = pressID;
			buttonSoundController.eventClickID = eventClickID;
		}
		if (enableTips)
		{
			ButtonTipsHelper buttonTipsHelper = KNACCEJCOMG.GetComponent<ButtonTipsHelper>();
			if (buttonTipsHelper == null)
			{
				buttonTipsHelper = KNACCEJCOMG.AddComponent<ButtonTipsHelper>();
			}
			buttonTipsHelper.mTipsType = tipsType;
			buttonTipsHelper.id = tipsId;
			buttonTipsHelper.title = tipsTitle;
		}
		GHLGOHAFBLD = true;
		ILBHDFODPJI = KNACCEJCOMG.transform.GetComponentInChildren<Button>();
		if (ILBHDFODPJI == null && !KNACCEJCOMG.TryGetComponent<Button>(out ILBHDFODPJI))
		{
			ILBHDFODPJI = KNACCEJCOMG.AddComponent<Button>();
		}
		if (ILBHDFODPJI != null)
		{
			OCAOKECFOJH?.Invoke();
		}
		return ILBHDFODPJI;
	}

	public void IAAPBIINIEO(Action DKJNGFFHMDI)
	{
		OCAOKECFOJH = DKJNGFFHMDI;
	}

	private void LKIABHJKILA()
	{
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Transform child = transform.GetChild(num);
			if (child.name.Equals("Btn_Content"))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(child.gameObject);
				}
			}
		}
	}

	protected void Awake()
	{
		if (onAwakeInit)
		{
			BAELAHFIHKD();
		}
	}
}
