using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiSaveLoad")]
public class UtageUguiSaveLoad : UguiView
{
	[CompilerGenerated]
	private sealed class FAKONAKDAMK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiSaveLoad _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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

		[DebuggerHidden]
		public FAKONAKDAMK(int _003C_003E1__state)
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
			UtageUguiSaveLoad utageUguiSaveLoad = _003C_003E4__this;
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
			if (utageUguiSaveLoad.AFCNKFAELJK.IsWaitBootLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			AdvSaveManager saveManager = utageUguiSaveLoad.AFCNKFAELJK.SaveManager;
			saveManager.ReadAllSaveData();
			List<AdvSaveData> list = new List<AdvSaveData>();
			if (saveManager.IsAutoSave)
			{
				list.Add(saveManager.AutoSaveData);
			}
			list.AddRange(saveManager.SaveDataList);
			utageUguiSaveLoad.CBLCNGMBOAK = list;
			utageUguiSaveLoad.gridPage.Init(utageUguiSaveLoad.CBLCNGMBOAK.Count, utageUguiSaveLoad.DNBMOBLPPLB);
			utageUguiSaveLoad.gridPage.CreateItems(utageUguiSaveLoad.FKEFNBLDBNH);
			utageUguiSaveLoad.PKMOINEKCNC = true;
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
	private sealed class EDGCADCDDNM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiSaveLoad _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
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

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ < checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/))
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

		[DebuggerHidden]
		public EDGCADCDDNM(int _003C_003E1__state)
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
			UtageUguiSaveLoad utageUguiSaveLoad = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				utageUguiSaveLoad.StoreAndChangeCanvasGroupInput(isActive: false);
				_003C_003E2__current = new WaitForSeconds(utageUguiSaveLoad.waitTimeOnLoad);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				utageUguiSaveLoad.RestoreCanvasGroupInput();
				utageUguiSaveLoad.Close();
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

	[SerializeField]
	protected UguiGridPage gridPage;

	protected List<AdvSaveData> CBLCNGMBOAK;

	[SerializeField]
	protected AdvEngine engine;

	public UtageUguiMainGame mainGame;

	public GameObject saveRoot;

	public GameObject loadRoot;

	public float waitTimeOnLoad;

	protected bool CPIKHNDNKLI;

	protected bool PKMOINEKCNC;

	protected int FKEFNBLDBNH;

	public virtual AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	protected virtual void EBEDBEBLEND()
	{
		PKMOINEKCNC = false;
		gridPage.ClearItems();
		StartCoroutine(HJFHKCIKDHG());
	}

	protected virtual void DNBMOBLPPLB(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		UtageUguiSaveLoadItem component = PJIBLJBPEAO.GetComponent<UtageUguiSaveLoadItem>();
		AdvSaveData dMLAAAJAFLL = CBLCNGMBOAK.get_Item(JFDBEBMJNEE);
		component.LPGHBBNLIFA(dMLAAAJAFLL, EEADMCGNGEA, JFDBEBMJNEE, CPIKHNDNKLI);
	}

	public virtual void BALAHDKDCIG(UguiView NLAPLMOGJLC)
	{
		CPIKHNDNKLI = true;
		saveRoot.SetActive(value: true);
		loadRoot.SetActive(value: false);
		Open(NLAPLMOGJLC);
	}

	public virtual void EEADMCGNGEA(UtageUguiSaveLoadItem OIAPNLFMIFI)
	{
		if (CPIKHNDNKLI)
		{
			AFCNKFAELJK.WriteSaveData(OIAPNLFMIFI.MDOEPDEILIN);
			OIAPNLFMIFI.OOBMAFNFHCM(CPIKHNDNKLI: true);
		}
		else if (OIAPNLFMIFI.MDOEPDEILIN.IsSaved)
		{
			if (waitTimeOnLoad <= 0f)
			{
				Close();
				mainGame.KPKIGKBOKOC(OIAPNLFMIFI.MDOEPDEILIN);
			}
			else
			{
				mainGame.KPKIGKBOKOC(OIAPNLFMIFI.MDOEPDEILIN);
				StartCoroutine(NELOKLCODIC(OIAPNLFMIFI));
			}
		}
	}

	protected virtual void FALCDMCOLAO()
	{
		FKEFNBLDBNH = gridPage.CurrentPage;
		gridPage.ClearItems();
	}

	public virtual void IKHOBEDPLAH(UguiView NLAPLMOGJLC)
	{
		CPIKHNDNKLI = false;
		saveRoot.SetActive(value: false);
		loadRoot.SetActive(value: true);
		Open(NLAPLMOGJLC);
	}

	protected virtual void Update()
	{
		if (PKMOINEKCNC && InputUtil.IsMouseRightButtonDown())
		{
			Back();
		}
	}

	[IteratorStateMachine(typeof(EDGCADCDDNM))]
	private IEnumerator NELOKLCODIC(UtageUguiSaveLoadItem OIAPNLFMIFI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EDGCADCDDNM(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(FAKONAKDAMK))]
	protected virtual IEnumerator HJFHKCIKDHG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FAKONAKDAMK(0)
		{
			_003C_003E4__this = this
		};
	}

	public UtageUguiSaveLoad()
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
}
