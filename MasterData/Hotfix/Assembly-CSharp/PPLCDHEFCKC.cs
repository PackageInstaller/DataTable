using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using StaticTable;
using UnityEngine;
using UnityEngine.Networking;

public class PPLCDHEFCKC
{
	[CompilerGenerated]
	private sealed class FEGOFFDNNIC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PPLCDHEFCKC _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE6*/;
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
				_ = ((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE6*/;
			}
		}

		[DebuggerHidden]
		public FEGOFFDNNIC(int _003C_003E1__state)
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
			PPLCDHEFCKC pPLCDHEFCKC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(pPLCDHEFCKC.GNKHDNLMHPF);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				pPLCDHEFCKC.CINGKCFMPDI = Time.time;
				pPLCDHEFCKC.AJIMGDGKOJN = UnityWebRequest.Get(pPLCDHEFCKC.ANFHFOIIBPL);
				HMNHECMGFEG hMNHECMGFEG = new HMNHECMGFEG(pPLCDHEFCKC.HBPEMOJAGEM);
				pPLCDHEFCKC.AJIMGDGKOJN.disposeDownloadHandlerOnDispose = true;
				pPLCDHEFCKC.AJIMGDGKOJN.SetRequestHeader("Range", "bytes=" + hMNHECMGFEG.JIBPIFMIOFI + "-");
				pPLCDHEFCKC.AJIMGDGKOJN.downloadHandler = hMNHECMGFEG;
				pPLCDHEFCKC.AJIMGDGKOJN.SendWebRequest();
				pPLCDHEFCKC.GGGNMCCEPCH();
				pPLCDHEFCKC.MLGJBEILLCI = INBFLIKIIPB.WebDownloading;
				pPLCDHEFCKC.HCHPLCEHKIB = BPEDFOCEFOI.None;
				return false;
			}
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

	private UnityWebRequest AJIMGDGKOJN;

	private string BGPMDHKPNOC = string.Empty;

	private string ANFHFOIIBPL = string.Empty;

	private string OOODAIMJLLB = string.Empty;

	private float MNCJPDAPBEK;

	private INBFLIKIIPB MLGJBEILLCI;

	private BPEDFOCEFOI HCHPLCEHKIB;

	private uint GABAMKFGKCC;

	private string LIEOAFBFGPB;

	public ulong JPNFFLIBLCK;

	public ulong DOGLNNKIMIB;

	public ulong FHDMNHLPEMC;

	private int GNKHDNLMHPF = 1;

	private bool CGJOFNJCIGH;

	private const int CDHHMEKOKEG = 1;

	private const int HLDMLHKEGND = 2;

	private List<ADLHCDHMKHD> AEADHCMIONF = new List<ADLHCDHMKHD>();

	public string NPKPEKBGICJ => BGPMDHKPNOC;

	public string GHBNLNCEDPB => ANFHFOIIBPL;

	public string HBPEMOJAGEM => OOODAIMJLLB;

	public string EHFJPPFOBPN => LIEOAFBFGPB;

	public INBFLIKIIPB DHFOMFHMEBM
	{
		get
		{
			return MLGJBEILLCI;
		}
		set
		{
			MLGJBEILLCI = value;
		}
	}

	public BPEDFOCEFOI NCCMBCGLMJE
	{
		get
		{
			return HCHPLCEHKIB;
		}
		set
		{
			HCHPLCEHKIB = value;
		}
	}

	public bool LNPOAOKGGAP => MLGJBEILLCI == INBFLIKIIPB.DownloadOK;

	public float CINGKCFMPDI
	{
		get
		{
			return MNCJPDAPBEK;
		}
		set
		{
			MNCJPDAPBEK = value;
		}
	}

	public bool PMONIKDOOBB => CGJOFNJCIGH;

	public UnityWebRequest NILHMBJNEEN => AJIMGDGKOJN;

	public PPLCDHEFCKC(string LJOKKHADJFE, string PHLNAIOKPBH, string CLGOIOEBBPA, ADLHCDHMKHD JJKNCOLEFOO, string FPNGHLDHEBM, bool HHCMOEJOBGL = false)
	{
		BGPMDHKPNOC = LJOKKHADJFE;
		ANFHFOIIBPL = PHLNAIOKPBH;
		OOODAIMJLLB = CLGOIOEBBPA;
		CGJOFNJCIGH = HHCMOEJOBGL;
		LIEOAFBFGPB = FPNGHLDHEBM;
		AEADHCMIONF.Add(JJKNCOLEFOO);
	}

	public PPLCDHEFCKC(string LJOKKHADJFE, string PHLNAIOKPBH, string CLGOIOEBBPA)
	{
		BGPMDHKPNOC = LJOKKHADJFE;
		ANFHFOIIBPL = PHLNAIOKPBH;
		OOODAIMJLLB = CLGOIOEBBPA;
	}

	private void NBGBMIPDIDN(object CDEPJCBIHMP)
	{
		bool flag = (bool)CDEPJCBIHMP;
		if (HCHPLCEHKIB != BPEDFOCEFOI.None || HCHPLCEHKIB != BPEDFOCEFOI.UserCancel)
		{
			if (AJIMGDGKOJN != null)
			{
				((HMNHECMGFEG)AJIMGDGKOJN.downloadHandler).PPDFDNHBAIB();
				AJIMGDGKOJN.Dispose();
			}
			if (flag)
			{
				KBEBLHEANKM.MJDJGCKFIPP(HBPEMOJAGEM.Replace('\\', '/') + ".temp");
				FHDMNHLPEMC = 0uL;
			}
			GameRoot.Instance.StartCoroutineSys(EMOKGCBCMIF());
		}
	}

	public void FDPDAKJBCLF()
	{
		CINGKCFMPDI = Time.time;
		if (!Singleton<ResUpdateSys>.Instance.FGNFKLDIGFC)
		{
			KBEBLHEANKM.MJDJGCKFIPP(HBPEMOJAGEM.Replace('\\', '/') + ".temp");
		}
		AJIMGDGKOJN = UnityWebRequest.Get(ANFHFOIIBPL);
		HMNHECMGFEG hMNHECMGFEG = new HMNHECMGFEG(HBPEMOJAGEM);
		AJIMGDGKOJN.disposeDownloadHandlerOnDispose = true;
		if (Singleton<ResUpdateSys>.Instance.FGNFKLDIGFC)
		{
			AJIMGDGKOJN.SetRequestHeader("Range", "bytes=" + hMNHECMGFEG.JIBPIFMIOFI + "-");
		}
		else
		{
			AJIMGDGKOJN.SetRequestHeader("Range", "bytes=" + 0 + "-");
		}
		AJIMGDGKOJN.downloadHandler = hMNHECMGFEG;
		AJIMGDGKOJN.SendWebRequest();
	}

	public void EBBACCHKEJA()
	{
		BPNKIHNBAED();
		if (AJIMGDGKOJN != null)
		{
			AJIMGDGKOJN.Dispose();
			AJIMGDGKOJN = null;
		}
	}

	private void BPNKIHNBAED()
	{
		for (int i = 0; i < AEADHCMIONF.Count; i++)
		{
			if (AEADHCMIONF.get_Item(i) != null)
			{
				AEADHCMIONF.get_Item(i)(this);
			}
		}
	}

	public void IMKCCGCHCCH(bool AJMCDJOOPKJ = false)
	{
		if (GABAMKFGKCC % 2 == 0)
		{
			MessageBox.DIMKFNBFIAD(LanguageDataManager.Instance.GetLanguageStringContent(13L), LanguageDataManager.Instance.GetLanguageStringContent(105L), AJMCDJOOPKJ, NBGBMIPDIDN, null, 0, KACPKCJKEIC: false);
		}
		else
		{
			NBGBMIPDIDN(AJMCDJOOPKJ);
		}
	}

	public void MEBMDNBBBGB(ADLHCDHMKHD JJKNCOLEFOO)
	{
		AEADHCMIONF.Add(JJKNCOLEFOO);
	}

	public PPLCDHEFCKC()
	{
	}

	private void GGGNMCCEPCH()
	{
		GABAMKFGKCC++;
		GNKHDNLMHPF++;
		GNKHDNLMHPF = Mathf.Min(2, GNKHDNLMHPF);
	}

	[IteratorStateMachine(typeof(FEGOFFDNNIC))]
	private IEnumerator EMOKGCBCMIF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FEGOFFDNNIC(0)
		{
			_003C_003E4__this = this
		};
	}

	public void HAIMJFLIDBP(ADLHCDHMKHD HIAABKEDIIE)
	{
		AEADHCMIONF.Insert(0, HIAABKEDIIE);
	}
}
