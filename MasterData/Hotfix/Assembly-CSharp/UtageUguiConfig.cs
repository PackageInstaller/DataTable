using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiConfig")]
public class UtageUguiConfig : UguiView
{
	[Serializable]
	protected class TagedMasterVolumSliders
	{
		public string tag = "";

		public Slider volumeSlider;
	}

	[CompilerGenerated]
	private sealed class HMFFAHOLGOO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiConfig _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB1*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB1*/;
			}
		}

		[DebuggerHidden]
		public HMFFAHOLGOO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			UtageUguiConfig utageUguiConfig = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			if (utageUguiConfig.AFCNKFAELJK.IsWaitBootLoading)
			{
				return false;
			}
			utageUguiConfig.KEDLFDLOLCB();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	protected AdvEngine engine;

	[SerializeField]
	protected UtageUguiTitle title;

	[SerializeField]
	protected Toggle checkFullscreen;

	[SerializeField]
	protected Toggle checkMouseWheel;

	[SerializeField]
	protected Toggle checkSkipUnread;

	[SerializeField]
	protected Toggle checkStopSkipInSelection;

	[SerializeField]
	protected Toggle checkHideMessageWindowOnPlyaingVoice;

	[SerializeField]
	protected Slider sliderMessageSpeed;

	[SerializeField]
	protected Slider sliderMessageSpeedRead;

	[SerializeField]
	protected Slider sliderAutoBrPageSpeed;

	[SerializeField]
	protected Slider sliderMessageWindowTransparency;

	[SerializeField]
	protected Slider sliderSoundMasterVolume;

	[SerializeField]
	protected Slider sliderBgmVolume;

	[SerializeField]
	protected Slider sliderSeVolume;

	[SerializeField]
	protected Slider sliderAmbienceVolume;

	[SerializeField]
	protected Slider sliderVoiceVolume;

	[SerializeField]
	protected UguiToggleGroupIndexed radioButtonsVoiceStopType;

	[SerializeField]
	protected List<TagedMasterVolumSliders> tagedMasterVolumSliders;

	protected bool PKMOINEKCNC;

	public AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	protected virtual AdvConfig AKFBPHIKGDJ => AFCNKFAELJK.Config;

	public virtual float GAJAIDHHDLI
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.MessageSpeed = value;
			}
		}
	}

	public virtual float JJNGEFJMIEK
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.MessageSpeedRead = value;
			}
		}
	}

	public virtual float BMMCGACLJCG
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.AutoBrPageSpeed = value;
			}
		}
	}

	public virtual float JBGLOLBKLNC
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.MessageWindowTransparency = value;
			}
		}
	}

	public virtual float BAKFDJNGJGD
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.SoundMasterVolume = value;
			}
		}
	}

	public virtual float GHAMIEBONEH
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.BgmVolume = value;
			}
		}
	}

	public virtual float AICEEICIHIC
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.SeVolume = value;
			}
		}
	}

	public virtual float OAJELCGKMLO
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.AmbienceVolume = value;
			}
		}
	}

	public virtual float IEGCKKOFBMJ
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.VoiceVolume = value;
			}
		}
	}

	public virtual bool MMIHBAKGIFJ
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.IsFullScreen = value;
			}
		}
	}

	public virtual bool AFEDEJNAEJO
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.IsMouseWheelSendMessage = value;
			}
		}
	}

	public virtual bool IICELMMHJHB
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.IsEffect = value;
			}
		}
	}

	public virtual bool GAJBLPFFKON
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.IsSkipUnread = value;
			}
		}
	}

	public virtual bool HGOJKOGFLFJ
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.IsStopSkipInSelection = value;
			}
		}
	}

	public virtual bool KGBLFFAICDJ
	{
		set
		{
			if (HPIFEMHEEMJ)
			{
				AKFBPHIKGDJ.HideMessageWindowOnPlayingVoice = value;
			}
		}
	}

	public virtual bool HPIFEMHEEMJ
	{
		get
		{
			return PKMOINEKCNC;
		}
		set
		{
			PKMOINEKCNC = value;
		}
	}

	protected virtual void Update()
	{
		if (PKMOINEKCNC && InputUtil.IsMouseRightButtonDown())
		{
			Back();
		}
	}

	protected virtual void KEDLFDLOLCB()
	{
		PKMOINEKCNC = false;
		if ((bool)checkFullscreen)
		{
			checkFullscreen.isOn = AKFBPHIKGDJ.IsFullScreen;
		}
		if ((bool)checkMouseWheel)
		{
			checkMouseWheel.isOn = AKFBPHIKGDJ.IsMouseWheelSendMessage;
		}
		if ((bool)checkSkipUnread)
		{
			checkSkipUnread.isOn = AKFBPHIKGDJ.IsSkipUnread;
		}
		if ((bool)checkStopSkipInSelection)
		{
			checkStopSkipInSelection.isOn = AKFBPHIKGDJ.IsStopSkipInSelection;
		}
		if ((bool)checkHideMessageWindowOnPlyaingVoice)
		{
			checkHideMessageWindowOnPlyaingVoice.isOn = AKFBPHIKGDJ.HideMessageWindowOnPlayingVoice;
		}
		if ((bool)sliderMessageSpeed)
		{
			sliderMessageSpeed.value = AKFBPHIKGDJ.MessageSpeed;
		}
		if ((bool)sliderMessageSpeedRead)
		{
			sliderMessageSpeedRead.value = AKFBPHIKGDJ.MessageSpeedRead;
		}
		if ((bool)sliderAutoBrPageSpeed)
		{
			sliderAutoBrPageSpeed.value = AKFBPHIKGDJ.AutoBrPageSpeed;
		}
		if ((bool)sliderMessageWindowTransparency)
		{
			sliderMessageWindowTransparency.value = AKFBPHIKGDJ.MessageWindowTransparency;
		}
		if ((bool)sliderSoundMasterVolume)
		{
			sliderSoundMasterVolume.value = AKFBPHIKGDJ.SoundMasterVolume;
		}
		if ((bool)sliderBgmVolume)
		{
			sliderBgmVolume.value = AKFBPHIKGDJ.BgmVolume;
		}
		if ((bool)sliderSeVolume)
		{
			sliderSeVolume.value = AKFBPHIKGDJ.SeVolume;
		}
		if ((bool)sliderAmbienceVolume)
		{
			sliderAmbienceVolume.value = AKFBPHIKGDJ.AmbienceVolume;
		}
		if ((bool)sliderVoiceVolume)
		{
			sliderVoiceVolume.value = AKFBPHIKGDJ.VoiceVolume;
		}
		if ((bool)radioButtonsVoiceStopType)
		{
			radioButtonsVoiceStopType.CurrentIndex = (int)AKFBPHIKGDJ.VoiceStopType;
		}
		foreach (TagedMasterVolumSliders tagedMasterVolumSlider in tagedMasterVolumSliders)
		{
			if (!string.IsNullOrEmpty(tagedMasterVolumSlider.tag) && !(tagedMasterVolumSlider.volumeSlider == null) && AKFBPHIKGDJ.TryGetTaggedMasterVolume(tagedMasterVolumSlider.tag, out var volume))
			{
				tagedMasterVolumSlider.volumeSlider.value = volume;
			}
		}
		if (!UtageToolKit.IsPlatformStandAloneOrEditor())
		{
			if ((bool)checkFullscreen)
			{
				checkFullscreen.gameObject.SetActive(value: false);
			}
			if (Application.platform != RuntimePlatform.WebGLPlayer && (bool)checkMouseWheel)
			{
				checkMouseWheel.gameObject.SetActive(value: false);
			}
		}
		PKMOINEKCNC = true;
	}

	public virtual void LMLABBGANDJ(string LCHEENAAGGA, float IMBDBDFDNLH)
	{
		if (HPIFEMHEEMJ)
		{
			AKFBPHIKGDJ.SetTaggedMasterVolume(LCHEENAAGGA, IMBDBDFDNLH);
		}
	}

	[IteratorStateMachine(typeof(HMFFAHOLGOO))]
	protected virtual IEnumerator HJFHKCIKDHG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HMFFAHOLGOO(0)
		{
			_003C_003E4__this = this
		};
	}

	public virtual void EOGEGOJEODK()
	{
		AFCNKFAELJK.EndScenario();
		Close();
		title.Open();
	}

	public virtual void JKHDDIKAOFI()
	{
		if (HPIFEMHEEMJ)
		{
			AKFBPHIKGDJ.InitDefaultAll();
			KEDLFDLOLCB();
		}
	}

	public override void Close()
	{
		AFCNKFAELJK.WriteSystemData();
		base.Close();
	}

	protected virtual void EBEDBEBLEND()
	{
		PKMOINEKCNC = false;
		if (AFCNKFAELJK.SaveManager.Type != AdvSaveManager.SaveType.SavePoint)
		{
			AFCNKFAELJK.SaveManager.ClearCaptureTexture();
		}
		StartCoroutine(HJFHKCIKDHG());
	}

	public UtageUguiConfig()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (float)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void MEIBDDPCBKG(int JFDBEBMJNEE)
	{
		if (HPIFEMHEEMJ)
		{
			AKFBPHIKGDJ.VoiceStopType = (VoiceStopType)JFDBEBMJNEE;
		}
	}
}
