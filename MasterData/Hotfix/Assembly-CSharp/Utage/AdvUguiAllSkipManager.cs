using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiAllSkipManager")]
public class AdvUguiAllSkipManager : MonoBehaviour
{
	[SerializeField]
	protected AdvEngine engine;

	[SerializeField]
	private Text title;

	[SerializeField]
	private Text content;

	[SerializeField]
	private Button confirm;

	[SerializeField]
	private Button cancel;

	private Button mBtn_Cancel;

	private Button mBtn_Confirm;

	private Text mText_Title;

	private Text mText_Content;

	protected UIFadeOutHelper m_FadeOutHelper;

	public AdvGamepadInputBinding GamepadInput;

	private void Awake()
	{
		LuaBindingNew component = transform.gameObject.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			mBtn_Cancel = component.GMBACJEEACH<Button>("mBtn_Cancel");
			mBtn_Confirm = component.GMBACJEEACH<Button>("mBtn_Confirm");
			mText_Title = component.GMBACJEEACH<Text>("mText_Title");
			mText_Content = component.GMBACJEEACH<Text>("mText_Content");
			m_FadeOutHelper = component.GMBACJEEACH<UIFadeOutHelper>("mUIFadeOutHelper_Root");
		}
		else
		{
			m_FadeOutHelper = transform.Find("Root").GetComponent<UIFadeOutHelper>();
			mBtn_Cancel = cancel;
			mBtn_Confirm = confirm;
			mText_Title = title;
			mText_Content = content;
		}
		mBtn_Cancel.onClick.AddListener(Back);
		mBtn_Confirm.onClick.AddListener(Skip);
	}

	protected void Skip()
	{
		if (!gameObject.activeSelf)
		{
			return;
		}
		m_FadeOutHelper.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
		{
			AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
			IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
			if (iONHDDLBOPP != null)
			{
				iONHDDLBOPP.ECACHAFPGOH = true;
			}
		});
	}

	public virtual void Close()
	{
		if (!gameObject.activeSelf)
		{
			return;
		}
		if (GamepadInput != null)
		{
			GamepadInput.enabled = false;
		}
		m_FadeOutHelper.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
		{
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
			engine.SoundManager.ResumeGroups(new string[2] { "Se", "Voice" });
			AdvEngineController.IMEHFOJFKKB.BOMPOBOAJCD();
			AdvGraphicObject[] componentsInChildren = engine.GraphicManager.GetComponentsInChildren<AdvGraphicObject>();
			foreach (AdvGraphicObject advGraphicObject in componentsInChildren)
			{
				if (advGraphicObject.FadeTimer.IsDelayWaiting)
				{
					advGraphicObject.FadeTimer.Resume();
				}
			}
		});
	}

	public virtual void Open()
	{
		IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
		JAFFCABNAIL dataById = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(iONHDDLBOPP?.PGOIBKFGLIA ?? 0, ignoreEmpty: true);
		if (string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.FOLBFGGBDAM)))
		{
			return;
		}
		gameObject.SetActive(value: true);
		if (GamepadInput != null)
		{
			GamepadInput.ShowButtons(show: true);
		}
		engine.SoundManager.PauseGroups(new string[2] { "Se", "Voice" });
		AdvGraphicObject[] componentsInChildren = engine.GraphicManager.GetComponentsInChildren<AdvGraphicObject>();
		foreach (AdvGraphicObject advGraphicObject in componentsInChildren)
		{
			if (advGraphicObject.FadeTimer.IsDelayWaiting)
			{
				advGraphicObject.FadeTimer.PauseOrSkip();
			}
		}
		if (dataById != null)
		{
			mText_Title.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			mText_Content.text = dataById.FOLBFGGBDAM.EFBNCCHMFCE;
		}
	}

	public void OnTapBack()
	{
		Back();
	}

	protected virtual void Update()
	{
		if (InputUtil.IsMouseRightButtonDown())
		{
			Back();
		}
	}

	protected virtual void Back()
	{
		Close();
		if ((bool)engine)
		{
			engine.UiManager.Status = AdvUiManager.UiStatus.Default;
		}
	}

	public AdvUguiAllSkipManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
