using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace AVG3DSystem;

public class AVG3DUguiBacklogManager : MonoBehaviour
{
	public enum CMCICGNMKDN
	{
		MessageWindow,
		FullScreenText
	}

	[CompilerGenerated]
	private sealed class MENAHDIFLMI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DUguiBacklogManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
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
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public MENAHDIFLMI(int _003C_003E1__state)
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
			AVG3DUguiBacklogManager aVG3DUguiBacklogManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!aVG3DUguiBacklogManager.CHKAFKFPHIC.gameObject.activeInHierarchy)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			aVG3DUguiBacklogManager.CHKAFKFPHIC.LMBDJDNOIFM();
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
	private CMCICGNMKDN type;

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	private AVG3DUguiListView listView;

	public bool isCloseScrollWheelDown;

	private UIFadeOutHelper EFKKCJDPFEK;

	private GrabScreen DAKBCONMIJH;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private CMCICGNMKDN NLCEOGLCJCH => type;

	public AVG3DUguiListView CHKAFKFPHIC => listView;

	protected AVG3DBacklogManager JNPKJNOJHMP => engine.JNPKJNOJHMP;

	public virtual bool CPFDFBDLDFF => gameObject.activeSelf;

	protected virtual void GDOPAMPNMIM()
	{
		CHKAFKFPHIC.OKPBBFCEMIP(FAALMOIFKAC, JNPKJNOJHMP.OIODMFDJHFN.Count, CPCCCGIOLPO);
	}

	[IteratorStateMachine(typeof(MENAHDIFLMI))]
	private IEnumerator ELJBEGGFCNM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MENAHDIFLMI(0)
		{
			_003C_003E4__this = this
		};
	}

	[CompilerGenerated]
	private void DJFDJPECCNE()
	{
		if (DAKBCONMIJH != null)
		{
			DAKBCONMIJH.EGINPECIHKM(MCHCBNJDIDL: false);
		}
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
		}
		engine.EEIOAOJHJIA.OJGPLPGIMMC();
		engine.CAEHMHJDEHC.OFCHBADIANN = AVG3DUguiManager.OFJFAOGFNBD.Default;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = gameObject.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected virtual void KOEODCJFJFN()
	{
		ENGADFKMDHK();
	}

	protected virtual void Update()
	{
		if (LKAIIFMLDBO.BGJGBEOBAIM() || DJMPPMFLICP() || LKAIIFMLDBO.KDHNADBOLKC())
		{
			KOEODCJFJFN();
		}
		foreach (ELBANEMMBKH item in CHKAFKFPHIC.OLDCFFCHHMK)
		{
			item?.KHAECMJLOBC();
		}
	}

	private void Awake()
	{
		EFKKCJDPFEK = transform.Find("Root").GetComponent<UIFadeOutHelper>();
		DAKBCONMIJH = transform.Find("Root").GetComponent<GrabScreen>();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = OGCJOOKHKPE;
	}

	public void OGCJOOKHKPE(GameObject PJIBLJBPEAO)
	{
		KOEODCJFJFN();
	}

	protected virtual void CPCCCGIOLPO(ELBANEMMBKH PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		JAGEOLPKACM jAGEOLPKACM = null;
		if (JFDBEBMJNEE >= JNPKJNOJHMP.OIODMFDJHFN.Count)
		{
			jAGEOLPKACM = new JAGEOLPKACM();
			jAGEOLPKACM.AKHINCPIMIJ(new JAGEOLPKACM.KPDKNBKNDDK(". . . . . .  . . . . . .", CGHPPHEPHGK: true));
		}
		else
		{
			jAGEOLPKACM = JNPKJNOJHMP.OIODMFDJHFN.get_Item(JFDBEBMJNEE);
		}
		PJIBLJBPEAO.LPGHBBNLIFA(engine, jAGEOLPKACM, listView);
	}

	public AVG3DUguiBacklogManager()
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

	public virtual void NIJCKENBIHJ()
	{
		if (CHKAFKFPHIC != null)
		{
			CHKAFKFPHIC.IBHCOAFOJMJ();
		}
		if (gameObject.activeSelf)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
			engine.EEIOAOJHJIA.HHBIKEHCDKD();
		}
	}

	public virtual void ENGADFKMDHK()
	{
		if (CHKAFKFPHIC != null)
		{
			CHKAFKFPHIC.IBHCOAFOJMJ();
		}
		if (!gameObject.activeSelf)
		{
			return;
		}
		EFKKCJDPFEK.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
		{
			if (DAKBCONMIJH != null)
			{
				DAKBCONMIJH.EGINPECIHKM(MCHCBNJDIDL: false);
			}
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
			engine.EEIOAOJHJIA.OJGPLPGIMMC();
			engine.CAEHMHJDEHC.OFCHBADIANN = AVG3DUguiManager.OFJFAOGFNBD.Default;
		});
	}

	protected virtual bool DJMPPMFLICP()
	{
		if (isCloseScrollWheelDown && LKAIIFMLDBO.HPGDEBKGOBG())
		{
			Scrollbar verticalScrollbar = CHKAFKFPHIC.JCDPLPCPPDA.verticalScrollbar;
			if ((bool)verticalScrollbar)
			{
				return verticalScrollbar.value <= 0f;
			}
		}
		return false;
	}

	public virtual void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
		CMCICGNMKDN cMCICGNMKDN = NLCEOGLCJCH;
		if (cMCICGNMKDN != CMCICGNMKDN.MessageWindow && cMCICGNMKDN == CMCICGNMKDN.FullScreenText)
		{
			GDOPAMPNMIM();
		}
		else
		{
			KKPEAPBLGMP();
		}
		if (engine.HFHHKHIGFJG.CLHDGOPDAPO)
		{
			engine.HFHHKHIGFJG.IMDDCDJCNMI();
		}
	}

	protected virtual void KKPEAPBLGMP()
	{
		if (!engine.HFHHKHIGFJG.MHBBGOKNFCH)
		{
			CHKAFKFPHIC.OKPBBFCEMIP(FAALMOIFKAC, JNPKJNOJHMP.OIODMFDJHFN.Count + 1, CPCCCGIOLPO);
		}
		else
		{
			CHKAFKFPHIC.OKPBBFCEMIP(FAALMOIFKAC, JNPKJNOJHMP.OIODMFDJHFN.Count, CPCCCGIOLPO);
		}
		StartCoroutine(ELJBEGGFCNM());
	}
}
