using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiLoadWait")]
public class UtageUguiLoadWait : UguiView
{
	protected enum CMJEALODHEG
	{
		Start,
		Downloding,
		DownlodFinished
	}

	protected enum PEPGDELJBPH
	{
		Default,
		Boot,
		ChapterDownload
	}

	[CompilerGenerated]
	private sealed class MENGJLCLIAE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiLoadWait _003C_003E4__this;

		private int _003CmaxCountDownLoad_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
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
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public MENGJLCLIAE(int _003C_003E1__state)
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
			UtageUguiLoadWait utageUguiLoadWait = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CmaxCountDownLoad_003E5__2 = 0;
				int num2 = 0;
				utageUguiLoadWait.loadingBarRoot.SetActive(value: true);
				utageUguiLoadWait.loadingBar.fillAmount = 0f;
				utageUguiLoadWait.textMain.text = LanguageSystemText.LocalizeText(SystemText.Downloading);
				utageUguiLoadWait.textCount.text = string.Format(LanguageSystemText.LocalizeText(SystemText.DownloadCount), 0, 1);
				goto IL_00bf;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00bf;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				{
					_003C_003E1__state = -1;
					int num2 = AssetFileManager.CountDownloading();
					_003CmaxCountDownLoad_003E5__2 = Mathf.Max(_003CmaxCountDownLoad_003E5__2, num2);
					int num3 = _003CmaxCountDownLoad_003E5__2 - num2;
					utageUguiLoadWait.textCount.text = string.Format(LanguageSystemText.LocalizeText(SystemText.DownloadCount), num3, _003CmaxCountDownLoad_003E5__2);
					if (_003CmaxCountDownLoad_003E5__2 > 0)
					{
						utageUguiLoadWait.loadingBar.fillAmount = 1f * (float)(_003CmaxCountDownLoad_003E5__2 - num2) / (float)_003CmaxCountDownLoad_003E5__2;
					}
					break;
				}
				IL_00bf:
				if (utageUguiLoadWait.AFCNKFAELJK.IsWaitBootLoading)
				{
					if (utageUguiLoadWait.GFNJKEABLFD.IsLoadErrorOnAwake)
					{
						utageUguiLoadWait.GFNJKEABLFD.IsLoadErrorOnAwake = false;
						utageUguiLoadWait.PFMCCNOBOCL();
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (!AssetFileManager.IsDownloadEnd())
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			}
			utageUguiLoadWait.loadingBarRoot.gameObject.SetActive(value: false);
			utageUguiLoadWait.OBOONDNMPED(CMJEALODHEG.DownlodFinished);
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
	protected AdvEngineStarter starter;

	public bool isAutoCacheFileLoad;

	public UtageUguiTitle title;

	public string bootSceneName;

	public GameObject buttonSkip;

	public GameObject buttonBack;

	public GameObject buttonDownload;

	public GameObject loadingBarRoot;

	public Image loadingBar;

	public Text textMain;

	public Text textCount;

	[SerializeField]
	protected OpenDialogEvent onOpenDialog;

	[CompilerGenerated]
	private CMJEALODHEG AMBPEJGDNIK__BackingField;

	[CompilerGenerated]
	private PEPGDELJBPH KIKOPJDOBAC__BackingField;

	[CompilerGenerated]
	private bool FKJHDMMEPDG__BackingField;

	public AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public AdvEngineStarter GFNJKEABLFD => LHNGKALMHLN.ENMIJANAJOB(this, ref starter);

	public virtual OpenDialogEvent IHEJFFFBNNA
	{
		get
		{
			if (onOpenDialog.GetPersistentEventCount() == 0 && SystemUi.GetInstance() != null)
			{
				onOpenDialog.RemoveAllListeners();
				onOpenDialog.AddListener(SystemUi.GetInstance().OpenDialog);
			}
			return onOpenDialog;
		}
		set
		{
			onOpenDialog = value;
		}
	}

	protected virtual CMJEALODHEG LNIBOOHEIAD
	{
		[CompilerGenerated]
		get
		{
			return AMBPEJGDNIK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AMBPEJGDNIK__BackingField = value;
		}
	}

	protected virtual PEPGDELJBPH NKANEIGAGJG
	{
		[CompilerGenerated]
		get
		{
			return KIKOPJDOBAC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KIKOPJDOBAC__BackingField = value;
		}
	}

	protected virtual bool DJCMGFLANGG
	{
		[CompilerGenerated]
		get
		{
			return FKJHDMMEPDG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FKJHDMMEPDG__BackingField = value;
		}
	}

	public virtual void CHOJJPLHFFF()
	{
		AssetFileManager.GetInstance().AssetBundleInfoManager.DeleteAllCache();
		if (string.IsNullOrEmpty(bootSceneName))
		{
			WrapperUnityVersion.LoadScene(0);
		}
		else
		{
			WrapperUnityVersion.LoadScene(bootSceneName);
		}
	}

	public virtual void OJCPMKGIFKM()
	{
		NKANEIGAGJG = PEPGDELJBPH.ChapterDownload;
		Open();
	}

	protected virtual void OBOONDNMPED(CMJEALODHEG DCNCKLOKFJM)
	{
		LNIBOOHEIAD = DCNCKLOKFJM;
		switch (DCNCKLOKFJM)
		{
		case CMJEALODHEG.Start:
			buttonDownload.SetActive(value: true);
			loadingBarRoot.SetActive(value: false);
			textMain.text = "";
			textCount.text = "";
			IENHLPDCIGA();
			break;
		case CMJEALODHEG.Downloding:
			buttonDownload.SetActive(value: false);
			StartCoroutine(PKOIBNLNHEE());
			break;
		case CMJEALODHEG.DownlodFinished:
			CPBMNOHGBKN();
			break;
		}
	}

	protected virtual void PFMCCNOBOCL()
	{
		if (isAutoCacheFileLoad && !DJCMGFLANGG)
		{
			DJCMGFLANGG = true;
			StartCoroutine(GFNJKEABLFD.LoadEngineAsyncFromCacheManifest(PFMCCNOBOCL));
			return;
		}
		string arg = LanguageSystemText.LocalizeText(SystemText.WarningNotOnline);
		List<ButtonEventInfo> arg2 = new List<ButtonEventInfo>
		{
			new ButtonEventInfo(LanguageSystemText.LocalizeText(SystemText.Yes), () =>
			{
				StartCoroutine(GFNJKEABLFD.LoadEngineAsyncFromCacheManifest(PFMCCNOBOCL));
			}),
			new ButtonEventInfo(LanguageSystemText.LocalizeText(SystemText.Retry), () =>
			{
				StartCoroutine(GFNJKEABLFD.LoadEngineAsync(PFMCCNOBOCL));
			})
		};
		IHEJFFFBNNA.Invoke(arg, arg2);
	}

	protected virtual void IENHLPDCIGA()
	{
		StartCoroutine(GFNJKEABLFD.LoadEngineAsync(PFMCCNOBOCL));
		OBOONDNMPED(CMJEALODHEG.Downloding);
	}

	public virtual void OEJCBBMJHLG()
	{
		Close();
		title.Open();
	}

	[IteratorStateMachine(typeof(MENGJLCLIAE))]
	protected virtual IEnumerator PKOIBNLNHEE()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MENGJLCLIAE(0)
		{
			_003C_003E4__this = this
		};
	}

	public UtageUguiLoadWait()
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

	[CompilerGenerated]
	private void IFIHAHACJGH()
	{
		StartCoroutine(GFNJKEABLFD.LoadEngineAsyncFromCacheManifest(PFMCCNOBOCL));
	}

	protected virtual void CPBMNOHGBKN()
	{
		switch (NKANEIGAGJG)
		{
		case PEPGDELJBPH.Boot:
			Close();
			title.Open();
			break;
		case PEPGDELJBPH.Default:
			buttonDownload.SetActive(value: false);
			loadingBarRoot.SetActive(value: false);
			textMain.text = LanguageSystemText.LocalizeText(SystemText.DownloadFinished);
			textCount.text = "";
			break;
		case PEPGDELJBPH.ChapterDownload:
			Close();
			break;
		}
	}

	protected bool FLOJNIMBNGA()
	{
		return Application.internetReachability switch
		{
			NetworkReachability.NotReachable => true, 
			_ => false, 
		};
	}

	protected virtual void FALCDMCOLAO()
	{
		NKANEIGAGJG = PEPGDELJBPH.Default;
	}

	public virtual void ALPOBPNGPCJ()
	{
		NKANEIGAGJG = PEPGDELJBPH.Boot;
		Open();
	}

	protected virtual void EBEDBEBLEND()
	{
		switch (NKANEIGAGJG)
		{
		case PEPGDELJBPH.Boot:
			if ((bool)buttonBack)
			{
				buttonBack.SetActive(value: false);
			}
			if ((bool)buttonSkip)
			{
				buttonSkip.SetActive(value: true);
			}
			if ((bool)buttonDownload)
			{
				buttonDownload.SetActive(value: true);
			}
			break;
		case PEPGDELJBPH.Default:
			if ((bool)buttonBack)
			{
				buttonBack.SetActive(value: true);
			}
			if ((bool)buttonSkip)
			{
				buttonSkip.SetActive(value: false);
			}
			if ((bool)buttonDownload)
			{
				buttonDownload.SetActive(value: true);
			}
			break;
		case PEPGDELJBPH.ChapterDownload:
			if ((bool)buttonBack)
			{
				buttonBack.SetActive(value: false);
			}
			if ((bool)buttonSkip)
			{
				buttonSkip.SetActive(value: false);
			}
			if ((bool)buttonDownload)
			{
				buttonDownload.SetActive(value: false);
			}
			break;
		}
		if (!GFNJKEABLFD.IsLoadStart)
		{
			OBOONDNMPED(CMJEALODHEG.Start);
		}
		else
		{
			OBOONDNMPED(CMJEALODHEG.Downloding);
		}
	}

	[CompilerGenerated]
	private void HHMPKOHAFOE()
	{
		StartCoroutine(GFNJKEABLFD.LoadEngineAsync(PFMCCNOBOCL));
	}
}
