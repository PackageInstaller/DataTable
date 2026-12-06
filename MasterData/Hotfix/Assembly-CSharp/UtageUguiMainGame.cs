using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiMainGame")]
public class UtageUguiMainGame : UguiView
{
	protected enum IHKPNENKJAN
	{
		Default,
		Start,
		Load,
		SceneGallery,
		StartLabel
	}

	[CompilerGenerated]
	private sealed class FDKFEEOPKCP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiMainGame _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public FDKFEEOPKCP(int _003C_003E1__state)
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
			UtageUguiMainGame utageUguiMainGame = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (utageUguiMainGame.AFCNKFAELJK.IsWaitBootLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			switch (utageUguiMainGame.FKKPKNOPAKG)
			{
			case IHKPNENKJAN.Default:
				utageUguiMainGame.AFCNKFAELJK.UiManager.Open();
				break;
			case IHKPNENKJAN.Start:
				utageUguiMainGame.AFCNKFAELJK.StartGame();
				break;
			case IHKPNENKJAN.Load:
				utageUguiMainGame.AFCNKFAELJK.OpenLoadGame(utageUguiMainGame.ICGOLPLKOIH);
				break;
			case IHKPNENKJAN.SceneGallery:
				utageUguiMainGame.AFCNKFAELJK.StartSceneGallery(utageUguiMainGame.GCIJEDLMMLL);
				break;
			case IHKPNENKJAN.StartLabel:
				utageUguiMainGame.AFCNKFAELJK.StartGame(utageUguiMainGame.GCIJEDLMMLL);
				break;
			}
			utageUguiMainGame.LAHMJEEPAAI();
			utageUguiMainGame.ICGOLPLKOIH = null;
			utageUguiMainGame.AFCNKFAELJK.Config.IsSkip = false;
			utageUguiMainGame.PKMOINEKCNC = true;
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

	[CompilerGenerated]
	private sealed class PIPDPKALIFH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiMainGame _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC9*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC9*/;
			}
		}

		[DebuggerHidden]
		public PIPDPKALIFH(int _003C_003E1__state)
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
			UtageUguiMainGame utageUguiMainGame = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				utageUguiMainGame.AFCNKFAELJK.SaveManager.CaptureTexture = utageUguiMainGame.LDBNDMDGMMM();
				return false;
			}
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

	[CompilerGenerated]
	private sealed class DLBIKDFFLKO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiMainGame _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCC*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCC*/;
			}
		}

		[DebuggerHidden]
		public DLBIKDFFLKO(int _003C_003E1__state)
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
			UtageUguiMainGame utageUguiMainGame = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (utageUguiMainGame.AFCNKFAELJK.SaveManager.Type != AdvSaveManager.SaveType.SavePoint)
				{
					_003C_003E2__current = new WaitForEndOfFrame();
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				utageUguiMainGame.AFCNKFAELJK.SaveManager.CaptureTexture = utageUguiMainGame.LDBNDMDGMMM();
				break;
			}
			utageUguiMainGame.Close();
			utageUguiMainGame.saveLoad.BALAHDKDCIG(utageUguiMainGame);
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

	[CompilerGenerated]
	private sealed class BHAHLCJJOLK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiMainGame _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCF*/;
			}
		}

		[DebuggerHidden]
		public BHAHLCJJOLK(int _003C_003E1__state)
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
			UtageUguiMainGame utageUguiMainGame = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (utageUguiMainGame.AFCNKFAELJK.SaveManager.Type != AdvSaveManager.SaveType.SavePoint)
				{
					_003C_003E2__current = new WaitForEndOfFrame();
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				utageUguiMainGame.AFCNKFAELJK.SaveManager.CaptureTexture = utageUguiMainGame.LDBNDMDGMMM();
				break;
			}
			utageUguiMainGame.AFCNKFAELJK.QuickSave();
			if (utageUguiMainGame.AFCNKFAELJK.SaveManager.Type != AdvSaveManager.SaveType.SavePoint)
			{
				utageUguiMainGame.AFCNKFAELJK.SaveManager.ClearCaptureTexture();
			}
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
	protected LetterBoxCamera letterBoxCamera;

	public UtageUguiTitle title;

	public UtageUguiConfig config;

	public UtageUguiSaveLoad saveLoad;

	public UtageUguiGallery gallery;

	public GameObject buttons;

	public Toggle checkSkip;

	public Toggle checkAuto;

	protected IHKPNENKJAN FKKPKNOPAKG;

	protected AdvSaveData ICGOLPLKOIH;

	protected bool PKMOINEKCNC;

	protected string GCIJEDLMMLL;

	public virtual AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public virtual LetterBoxCamera DMOEDEDAFGH => LHNGKALMHLN.ENMIJANAJOB(this, ref letterBoxCamera);

	public virtual void MOIEFFDDDCD()
	{
		LAHMJEEPAAI();
		FKKPKNOPAKG = IHKPNENKJAN.Start;
		Open();
	}

	public virtual void KDFJCMDHLPA()
	{
		if (!AFCNKFAELJK.IsSceneGallery)
		{
			AFCNKFAELJK.Config.IsSkip = false;
			AFCNKFAELJK.QuickLoad();
		}
	}

	[CompilerGenerated]
	private void FIMFIHGLECN(AdvPage LHKIBIICEFP)
	{
		LKFKLBIMBAF(LHKIBIICEFP);
	}

	protected virtual void Update()
	{
		if (!PKMOINEKCNC)
		{
			return;
		}
		if ((bool)SystemUi.GetInstance())
		{
			if (AFCNKFAELJK.IsLoading)
			{
				SystemUi.GetInstance().StartIndicator(this);
			}
			else
			{
				SystemUi.GetInstance().StopIndicator(this);
			}
		}
		if (AFCNKFAELJK.IsEndScenario)
		{
			Close();
			if (AFCNKFAELJK.IsSceneGallery)
			{
				gallery.Open();
			}
			else
			{
				title.Open(this);
			}
		}
	}

	public virtual void KPKIGKBOKOC(AdvSaveData ICGOLPLKOIH)
	{
		LAHMJEEPAAI();
		FKKPKNOPAKG = IHKPNENKJAN.Load;
		this.ICGOLPLKOIH = ICGOLPLKOIH;
		Open();
	}

	[IteratorStateMachine(typeof(FDKFEEOPKCP))]
	protected virtual IEnumerator HJFHKCIKDHG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FDKFEEOPKCP(0)
		{
			_003C_003E4__this = this
		};
	}

	public virtual void IKKHDGGPOMO()
	{
		if (!AFCNKFAELJK.IsSceneGallery)
		{
			AFCNKFAELJK.Config.IsSkip = false;
			StartCoroutine(MPMFHCAECMC());
		}
	}

	public virtual void LLNDGBKLPKA(string NKBLLIDEIHL)
	{
		LAHMJEEPAAI();
		FKKPKNOPAKG = IHKPNENKJAN.StartLabel;
		GCIJEDLMMLL = NKBLLIDEIHL;
		Open();
	}

	[IteratorStateMachine(typeof(DLBIKDFFLKO))]
	protected virtual IEnumerator FFMDPPPOJNI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DLBIKDFFLKO(0)
		{
			_003C_003E4__this = this
		};
	}

	protected virtual void EBEDBEBLEND()
	{
		if (AFCNKFAELJK.SaveManager.Type != AdvSaveManager.SaveType.SavePoint)
		{
			AFCNKFAELJK.SaveManager.ClearCaptureTexture();
		}
		StartCoroutine(HJFHKCIKDHG());
	}

	public virtual void IBPCCNGLIAB()
	{
		if (!AFCNKFAELJK.IsSceneGallery)
		{
			Close();
			saveLoad.IKHOBEDPLAH(this);
		}
	}

	public virtual void ECPIINKIICN(bool JNFINIOCLBP)
	{
		AFCNKFAELJK.Config.IsAutoBrPage = JNFINIOCLBP;
	}

	protected virtual void LAHMJEEPAAI()
	{
		FKKPKNOPAKG = IHKPNENKJAN.Default;
		PKMOINEKCNC = false;
		ICGOLPLKOIH = null;
	}

	[IteratorStateMachine(typeof(BHAHLCJJOLK))]
	protected virtual IEnumerator MPMFHCAECMC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BHAHLCJJOLK(0)
		{
			_003C_003E4__this = this
		};
	}

	protected virtual void LKFKLBIMBAF(AdvPage LHKIBIICEFP)
	{
		if (AFCNKFAELJK.SaveManager.Type == AdvSaveManager.SaveType.SavePoint && LHKIBIICEFP.IsSavePoint)
		{
			UnityEngine.Debug.Log("Capture");
			StartCoroutine(AMNPNDHFJBM());
		}
	}

	public UtageUguiMainGame()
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

	[IteratorStateMachine(typeof(PIPDPKALIFH))]
	protected virtual IEnumerator AMNPNDHFJBM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PIPDPKALIFH(0)
		{
			_003C_003E4__this = this
		};
	}

	public virtual void ONPEDPMPGKL()
	{
		Close();
		config.Open(this);
	}

	public override void Close()
	{
		base.Close();
		AFCNKFAELJK.UiManager.Close();
		AFCNKFAELJK.Config.IsSkip = false;
	}

	public virtual void OEJCBBMJHLG(bool JNFINIOCLBP)
	{
		AFCNKFAELJK.Config.IsSkip = JNFINIOCLBP;
	}

	protected virtual void LateUpdate()
	{
		buttons.SetActive(AFCNKFAELJK.UiManager.IsShowingMenuButton && AFCNKFAELJK.UiManager.Status == AdvUiManager.UiStatus.Default);
		if ((bool)checkSkip && checkSkip.isOn != AFCNKFAELJK.Config.IsSkip)
		{
			checkSkip.isOn = AFCNKFAELJK.Config.IsSkip;
		}
		if ((bool)checkAuto && checkAuto.isOn != AFCNKFAELJK.Config.IsAutoBrPage)
		{
			checkAuto.isOn = AFCNKFAELJK.Config.IsAutoBrPage;
		}
	}

	public virtual void LDLPCACFGIE()
	{
		if (!AFCNKFAELJK.IsSceneGallery)
		{
			StartCoroutine(FFMDPPPOJNI());
		}
	}

	protected virtual void Awake()
	{
		AFCNKFAELJK.Page.OnEndText.AddListener((AdvPage LHKIBIICEFP) =>
		{
			LKFKLBIMBAF(LHKIBIICEFP);
		});
	}

	protected virtual Texture2D LDBNDMDGMMM()
	{
		Rect rect = DMOEDEDAFGH.CachedCamera.rect;
		int num = Mathf.CeilToInt(rect.x * (float)Screen.width);
		int num2 = Mathf.CeilToInt(rect.y * (float)Screen.height);
		int num3 = Mathf.FloorToInt(rect.width * (float)Screen.width);
		int num4 = Mathf.FloorToInt(rect.height * (float)Screen.height);
		return UtageToolKit.CaptureScreen(new Rect(num, num2, num3, num4));
	}

	public virtual void IEGBGGNPHOM(string GCIJEDLMMLL)
	{
		LAHMJEEPAAI();
		FKKPKNOPAKG = IHKPNENKJAN.SceneGallery;
		this.GCIJEDLMMLL = GCIJEDLMMLL;
		Open();
	}
}
