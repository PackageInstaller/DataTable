using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using LogEngine;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DThread : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MMDBDJJBKGK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DThread _003C_003E4__this;

		public List<AVG3DCommandBase> mergeCommands;

		public string pageId;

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
				checked
				{
					_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xB2*/;
				}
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
				checked
				{
					_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xB2*/;
				}
			}
		}

		[DebuggerHidden]
		public MMDBDJJBKGK(int _003C_003E1__state)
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
			AVG3DThread aVG3DThread = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_0214;
			}
			_003C_003E1__state = -1;
			if (aVG3DThread.AFCNKFAELJK == null)
			{
				aVG3DThread.OLBGECEENCE();
				return false;
			}
			if (mergeCommands == null)
			{
				mergeCommands = new List<AVG3DCommandBase>();
			}
			aVG3DThread.GCKEKIHDCJN = true;
			aVG3DThread.KLCGGHHIPHJ();
			if (pageId == "")
			{
				aVG3DThread.COFPLPEDNFG = aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.CCFPDLPLAAL;
			}
			else if (pageId == "END")
			{
				aVG3DThread.COFPLPEDNFG = null;
			}
			else
			{
				aVG3DThread.COFPLPEDNFG = aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.DGBPBNDJKID(pageId);
			}
			if (aVG3DThread.COFPLPEDNFG == null)
			{
				aVG3DThread.OLBGECEENCE();
				return false;
			}
			if (aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null && aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.MetaData.PJJCLNLNNAD(JLDANEKNAAH: true);
				aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JLIHDNLNNME(JLDANEKNAAH: true);
			}
			aVG3DThread.COFPLPEDNFG.PEHPPFLMAMF();
			aVG3DThread.count = 0u;
			goto IL_02c8;
			IL_02c8:
			if (aVG3DThread.COFPLPEDNFG != null)
			{
				LoggerHelper.Info("[AVG3D] CoStartPage current Page Id: " + aVG3DThread.COFPLPEDNFG.JIHMJKMMILL);
				aVG3DThread.FHOINIPDFLF.NIJCKENBIHJ();
				if (aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
				{
					aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.MetaData.KKANCHCDGGO(aVG3DThread.COFPLPEDNFG.JIHMJKMMILL);
				}
				aVG3DThread.count++;
				aVG3DThread.AFCNKFAELJK.HFHHKHIGFJG.OLLCIOFNGHK(aVG3DThread.COFPLPEDNFG);
				if (aVG3DThread.FJIFILIKACO != null)
				{
					aVG3DThread.StopCoroutine(aVG3DThread.FJIFILIKACO);
					aVG3DThread.FJIFILIKACO = null;
				}
				aVG3DThread.COFPLPEDNFG.OMMOKPELCOM(mergeCommands);
				aVG3DThread.FJIFILIKACO = aVG3DThread.StartCoroutine(aVG3DThread.JMPIPKFMHJL(aVG3DThread.COFPLPEDNFG));
				if (aVG3DThread.FJIFILIKACO != null)
				{
					_003C_003E2__current = aVG3DThread.FJIFILIKACO;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0214;
			}
			aVG3DThread.OLBGECEENCE();
			return false;
			IL_0214:
			aVG3DThread.IBNOCFAPICP = null;
			aVG3DThread.AFCNKFAELJK.HFHHKHIGFJG.AJDOBNKHDIJ();
			aVG3DThread.LPEGGCCNIFM();
			if (aVG3DThread.DCHOLNDDFOF)
			{
				if (aVG3DThread.KMBPEBMHKDL.NKJEJJMOLDA)
				{
					aVG3DThread.OJAGMAGBNPK();
					return false;
				}
				if (aVG3DThread.FHOINIPDFLF.IGBHOCONEEK)
				{
					aVG3DThread.CNEDIGNMFCA();
					return false;
				}
				aVG3DThread.OLBGECEENCE();
				return false;
			}
			if (aVG3DThread.KMBPEBMHKDL.FICNCHNALLI(aVG3DThread.COFPLPEDNFG))
			{
				aVG3DThread.COFPLPEDNFG = aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.ALCAADMMEOM(aVG3DThread.KMBPEBMHKDL.LGIIHILLIEG());
			}
			else
			{
				aVG3DThread.COFPLPEDNFG = aVG3DThread.AFCNKFAELJK.IBLHFEPPAHI.ALCAADMMEOM(aVG3DThread.COFPLPEDNFG);
			}
			mergeCommands.Clear();
			goto IL_02c8;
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
	private sealed class GCOKEFICPCN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DCHOHJHIGOA pageData;

		public AVG3DThread _003C_003E4__this;

		private bool _003Cpaused_003E5__2;

		private int _003Cindex_003E5__3;

		private MHBKGGJEDMD _003Ccommand_003E5__4;

		private List<MHBKGGJEDMD> _003CrunningCommandList_003E5__5;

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
		public GCOKEFICPCN(int _003C_003E1__state)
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
			AVG3DThread aVG3DThread = _003C_003E4__this;
			Exception ex;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cpaused_003E5__2 = false;
				_003Cindex_003E5__3 = 0;
				_003Ccommand_003E5__4 = pageData.OJANPENPPFK(_003Cindex_003E5__3);
				_003CrunningCommandList_003E5__5 = aVG3DThread.PDFFELDOPBC(pageData);
				goto IL_02ae;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00c5;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0182;
			case 3:
				_003C_003E1__state = -1;
				goto IL_027b;
			case 4:
				_003C_003E1__state = -1;
				goto IL_027b;
			case 5:
				_003C_003E1__state = -1;
				break;
			case 6:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_02ae:
				if (_003Ccommand_003E5__4 != null)
				{
					if (aVG3DThread.COFPLPEDNFG == null)
					{
						aVG3DThread.OLBGECEENCE();
						return false;
					}
					if (aVG3DThread.COFPLPEDNFG.NOGGJKBDKPP != null && aVG3DThread.COFPLPEDNFG.NOGGJKBDKPP.Count > 0)
					{
						goto IL_00c5;
					}
					goto IL_00dd;
				}
				if (aVG3DThread.COFPLPEDNFG != null && aVG3DThread.COFPLPEDNFG.NOGGJKBDKPP != null && aVG3DThread.COFPLPEDNFG.NOGGJKBDKPP.Count == 0)
				{
					aVG3DThread.AFCNKFAELJK.MLJFNPFHCPC(AVG3DEngine.HHLNPOJHFGN.FirstPage);
				}
				aVG3DThread.MIOIPPFOFEG = true;
				break;
				IL_00dd:
				if (_003Ccommand_003E5__4 is MLAFDGOEEII)
				{
					_003Ccommand_003E5__4 = pageData.OJANPENPPFK(++_003Cindex_003E5__3);
				}
				else
				{
					if (!_003Ccommand_003E5__4.NCNLOGIKHPB)
					{
						aVG3DThread.IBNOCFAPICP = _003Ccommand_003E5__4;
						_003Ccommand_003E5__4.HCNACLAIJAB(aVG3DThread.AFCNKFAELJK);
						goto IL_0182;
					}
					_003Ccommand_003E5__4 = pageData.OJANPENPPFK(++_003Cindex_003E5__3);
				}
				goto IL_02ae;
				IL_0182:
				if (!_003Ccommand_003E5__4.PIPFPHLHFGG())
				{
					aVG3DThread.CEGLHPJPGDC = true;
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				aVG3DThread.CEGLHPJPGDC = false;
				_003Ccommand_003E5__4.PLICMPDKOLA = aVG3DThread;
				ex = null;
				try
				{
					_003Ccommand_003E5__4.MLPLHOKHBLE(aVG3DThread.AFCNKFAELJK);
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
				if (ex != null)
				{
					LoggerHelper.Error("[AVG3D] DoCommand caughtException: Message : " + ex.Message + ", StackTrace : " + ex.StackTrace + ".");
					aVG3DThread.OLBGECEENCE();
					return false;
				}
				if (_003Ccommand_003E5__4 is AJIKGMOBLJE)
				{
					if (aVG3DThread.KABEFJGNOMD.IBLHFEPPAHI.MetaData.LELAJMIKFCK > 0f)
					{
						_003C_003E2__current = new WaitForSeconds(aVG3DThread.KABEFJGNOMD.IBLHFEPPAHI.MetaData.LELAJMIKFCK);
						_003C_003E1__state = 3;
						return true;
					}
					_003C_003E2__current = new WaitForSeconds(AVG3DMessageWindowManager.ChangeWindowSec);
					_003C_003E1__state = 4;
					return true;
				}
				goto IL_027b;
				IL_00c5:
				if (!aVG3DThread.COFPLPEDNFG.NOGGJKBDKPP.get_Item(0).PIPFPHLHFGG())
				{
					aVG3DThread.CEGLHPJPGDC = true;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00dd;
				IL_027b:
				_003CrunningCommandList_003E5__5.Add(_003Ccommand_003E5__4);
				_003Ccommand_003E5__4 = pageData.OJANPENPPFK(++_003Cindex_003E5__3);
				goto IL_02ae;
			}
			if (_003CrunningCommandList_003E5__5.Count > 0)
			{
				if (aVG3DThread.KGPFOFCPCGI)
				{
					if (!_003Cpaused_003E5__2)
					{
						foreach (MHBKGGJEDMD item in _003CrunningCommandList_003E5__5)
						{
							item.FANBMNGPLKC(aVG3DThread.KABEFJGNOMD);
						}
						_003Cpaused_003E5__2 = true;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 5;
					return true;
				}
				if (_003Cpaused_003E5__2)
				{
					foreach (MHBKGGJEDMD item2 in _003CrunningCommandList_003E5__5)
					{
						item2.EKELMLFAEFL(aVG3DThread.KABEFJGNOMD);
					}
					_003Cpaused_003E5__2 = false;
				}
				if (aVG3DThread.DCHOLNDDFOF)
				{
					foreach (MHBKGGJEDMD item3 in _003CrunningCommandList_003E5__5)
					{
						item3.OIABGGFHNCL();
					}
					return false;
				}
				List<MHBKGGJEDMD> list = new List<MHBKGGJEDMD>();
				foreach (MHBKGGJEDMD item4 in _003CrunningCommandList_003E5__5)
				{
					if (!item4.KOKDAPHLDLA(aVG3DThread.AFCNKFAELJK))
					{
						item4.OIABGGFHNCL();
						item4.PLICMPDKOLA = null;
						list.Add(item4);
					}
				}
				foreach (MHBKGGJEDMD item5 in list)
				{
					_003CrunningCommandList_003E5__5.Remove(item5);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 6;
				return true;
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

	private HEFIKEHGAOK AOOMMHFGJNM = new HEFIKEHGAOK();

	private CECNNCPPNOC HLIHNLONJBE;

	private CKLPIAHBPMB OCOPEKKBANO;

	private IOANJPAJHJL PFAOCMCGDEE;

	private FAIPENMBKLM IBNGMIFDEDE;

	private DNJMPMJOCIO IHCINGCDLIN;

	private LBGCDADEOOH DBPOEAMDAMN;

	private MJNFGHDICHC MNIMDNKJLOB;

	private DFLNDCFBFED PDGHLOHMHHK;

	private KAPNMPEJIFB OFIDFBFKJPN;

	private DPJBIADICNA HJIMFNGMLBO;

	private ABIMFILCNOE KFHPLNBEIDH;

	private MHBKGGJEDMD IBNOCFAPICP;

	private AVG3DEngine KABEFJGNOMD;

	[CompilerGenerated]
	private bool OLGAAPIMHIK__BackingField;

	[CompilerGenerated]
	private bool JOFJIJJPMBP__BackingField;

	[CompilerGenerated]
	private bool NAHHOJNJKON__BackingField;

	[CompilerGenerated]
	private bool EKOHNIBCPIP__BackingField;

	[SerializeField]
	private uint count;

	[SerializeField]
	public List<string> pageCommandName = new List<string>();

	private DCHOHJHIGOA COFPLPEDNFG;

	private Coroutine ENHGCILEHFD;

	private Coroutine FJIFILIKACO;

	private Coroutine LKGLGGAPFOI;

	internal HEFIKEHGAOK KMBPEBMHKDL => AOOMMHFGJNM;

	public CECNNCPPNOC FHOINIPDFLF => HLIHNLONJBE;

	public CKLPIAHBPMB POMFMHDNKKC => OCOPEKKBANO;

	public IOANJPAJHJL PBCKKPKCLNN => PFAOCMCGDEE;

	public FAIPENMBKLM KPNDAJHJCOC => IBNGMIFDEDE;

	public DNJMPMJOCIO AHOLKABINKB => IHCINGCDLIN;

	public LBGCDADEOOH MFDFDGMINPK => DBPOEAMDAMN;

	public MJNFGHDICHC HJMAHEDMJIC => MNIMDNKJLOB;

	public DFLNDCFBFED HAKKAGBEFBJ => PDGHLOHMHHK;

	public KAPNMPEJIFB IKENELFKNCL => OFIDFBFKJPN;

	public DPJBIADICNA GAACADEONCI => HJIMFNGMLBO;

	public ABIMFILCNOE KMMGGEAHPJL => KFHPLNBEIDH;

	public MHBKGGJEDMD FLGLAIAINMN => IBNOCFAPICP;

	internal AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public bool CEGLHPJPGDC
	{
		[CompilerGenerated]
		get
		{
			return OLGAAPIMHIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLGAAPIMHIK__BackingField = value;
		}
	}

	public bool GCKEKIHDCJN
	{
		[CompilerGenerated]
		get
		{
			return JOFJIJJPMBP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOFJIJJPMBP__BackingField = value;
		}
	}

	public bool KGPFOFCPCGI
	{
		[CompilerGenerated]
		get
		{
			return NAHHOJNJKON__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NAHHOJNJKON__BackingField = value;
		}
	}

	public bool MIOIPPFOFEG
	{
		[CompilerGenerated]
		get
		{
			return EKOHNIBCPIP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EKOHNIBCPIP__BackingField = value;
		}
	}

	public DCHOHJHIGOA HPLPHLEFEFM => COFPLPEDNFG;

	private bool DCHOLNDDFOF
	{
		get
		{
			if (GCKEKIHDCJN && !KMBPEBMHKDL.NKJEJJMOLDA)
			{
				return FHOINIPDFLF.IGBHOCONEEK;
			}
			return true;
		}
	}

	internal void PEHPPFLMAMF()
	{
		BKLIDMJPHMG();
	}

	internal void IEPMNALEEIN()
	{
		HLIHNLONJBE = new CECNNCPPNOC(KABEFJGNOMD);
		OCOPEKKBANO = new CKLPIAHBPMB(KABEFJGNOMD);
		PFAOCMCGDEE = new IOANJPAJHJL(KABEFJGNOMD);
		IBNGMIFDEDE = new FAIPENMBKLM(KABEFJGNOMD);
		IHCINGCDLIN = new DNJMPMJOCIO(KABEFJGNOMD);
		DBPOEAMDAMN = new LBGCDADEOOH(KABEFJGNOMD);
		MNIMDNKJLOB = new MJNFGHDICHC(KABEFJGNOMD);
		PDGHLOHMHHK = new DFLNDCFBFED(KABEFJGNOMD);
		OFIDFBFKJPN = new KAPNMPEJIFB(KABEFJGNOMD);
		HJIMFNGMLBO = new DPJBIADICNA(KABEFJGNOMD);
		KFHPLNBEIDH = new ABIMFILCNOE(KABEFJGNOMD);
	}

	internal void LPGHBBNLIFA(AVG3DEngine JFEALCBKNHN, string LOFOELMBDBM)
	{
		KABEFJGNOMD = JFEALCBKNHN;
		IEPMNALEEIN();
	}

	internal void NIJCKENBIHJ()
	{
		GCKEKIHDCJN = false;
		KGPFOFCPCGI = false;
		MIOIPPFOFEG = false;
		pageCommandName.Clear();
		CIPLLLFLFCP();
		COFPLPEDNFG = null;
		StopAllCoroutines();
	}

	internal void OJGAHENAIIK()
	{
		KGPFOFCPCGI = true;
	}

	internal void OGBHLMJFDBG(string DDDBJCFCICI)
	{
		APPAFAHPIMD();
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
		{
			AFCNKFAELJK.IBLHFEPPAHI.MetaData.JGEMIIMACGC();
		}
		if (ENHGCILEHFD != null)
		{
			StopCoroutine(ENHGCILEHFD);
			ENHGCILEHFD = null;
		}
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData != null && AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE != "")
		{
			LoggerHelper.Info("AVG3D Engine.DataManager.MetaData.StartPageId = " + AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE);
			List<AVG3DCommandBase> eIAFFFGJBLK = MGHLGGAJPDC(AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE, BNJHHDPHBBG: true);
			ENHGCILEHFD = StartCoroutine(CAFLAOGJHOK(AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE, eIAFFFGJBLK));
			if (AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE = "";
			}
		}
		else
		{
			ENHGCILEHFD = StartCoroutine(CAFLAOGJHOK(DDDBJCFCICI));
		}
	}

	internal void MPKAPMFAOAK()
	{
		PHOJNLFIEKB();
	}

	private void LIMJMEDMKOO()
	{
		if (ENHGCILEHFD != null)
		{
			StopCoroutine(ENHGCILEHFD);
			ENHGCILEHFD = null;
		}
		if (FJIFILIKACO != null)
		{
			StopCoroutine(FJIFILIKACO);
			FJIFILIKACO = null;
		}
	}

	public void OJAGMAGBNPK()
	{
		if (AOOMMHFGJNM.CPKOKLBKPPO)
		{
			EMOJDADKHLJ();
		}
		else
		{
			CAEOJJOPNLA();
		}
	}

	public void OLBGECEENCE()
	{
		if (GCKEKIHDCJN)
		{
			GCKEKIHDCJN = false;
			AFCNKFAELJK.MPKAPMFAOAK();
		}
	}

	private void LPEGGCCNIFM()
	{
		IBNGMIFDEDE.NIJCKENBIHJ();
	}

	private void KLCGGHHIPHJ()
	{
		CEGLHPJPGDC = false;
		AOOMMHFGJNM.IACOCDIDOEE();
		FHOINIPDFLF.NIJCKENBIHJ();
		KABEFJGNOMD.BOMPOBOAJCD();
		KABEFJGNOMD.AKCBLNDDJFG();
		if (!(AFCNKFAELJK == null) && AFCNKFAELJK.EEIOAOJHJIA != null)
		{
			AFCNKFAELJK.EEIOAOJHJIA.KLCGGHHIPHJ();
		}
	}

	public void MKLDEHJEHIM()
	{
		OLBGECEENCE();
	}

	private void CNEDIGNMFCA()
	{
		LIMJMEDMKOO();
		MGJMALEICBM();
		FHOINIPDFLF.GKAFILOIFGL();
		if (COFPLPEDNFG == null)
		{
			OLBGECEENCE();
			return;
		}
		string text = FHOINIPDFLF.GFDDOPKABIG(COFPLPEDNFG);
		LoggerHelper.Info("AVG3D SkipToPage targetSkipPage = " + text);
		if (text == "PLOT_END")
		{
			OLBGECEENCE();
		}
		else if (!(text == ""))
		{
			List<AVG3DCommandBase> eIAFFFGJBLK = MGHLGGAJPDC(text);
			ENHGCILEHFD = StartCoroutine(CAFLAOGJHOK(text, eIAFFFGJBLK));
		}
	}

	public void HBNICFJMNEM()
	{
		GCKEKIHDCJN = false;
		AFCNKFAELJK.MPKAPMFAOAK();
	}

	private void OnDestroy()
	{
	}

	public bool IOBKEGAGLCC()
	{
		if (HLIHNLONJBE == null)
		{
			return false;
		}
		if (OCOPEKKBANO == null)
		{
			return false;
		}
		if (PFAOCMCGDEE == null)
		{
			return false;
		}
		if (IBNGMIFDEDE == null)
		{
			return false;
		}
		if (IHCINGCDLIN == null)
		{
			return false;
		}
		if (DBPOEAMDAMN == null)
		{
			return false;
		}
		if (MNIMDNKJLOB == null)
		{
			return false;
		}
		if (PDGHLOHMHHK == null)
		{
			return false;
		}
		if (OFIDFBFKJPN == null)
		{
			return false;
		}
		if (HJIMFNGMLBO == null)
		{
			return false;
		}
		if (KFHPLNBEIDH == null)
		{
			return false;
		}
		return true;
	}

	internal void BKLIDMJPHMG()
	{
		HLIHNLONJBE.PEHPPFLMAMF();
	}

	internal void FPINJMMEOEO()
	{
		KGPFOFCPCGI = false;
	}

	public bool LNLPHNDMEGJ(MHBKGGJEDMD IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO != null)
		{
			return IBNOCFAPICP == IPGDKGJKDNO;
		}
		return false;
	}

	private void CAEOJJOPNLA()
	{
		LIMJMEDMKOO();
		MGJMALEICBM();
		string text = AFCNKFAELJK.IBLHFEPPAHI.DIBHOIJBFCC(COFPLPEDNFG, KMBPEBMHKDL.MJLOJFKOEED);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Info("[AVG3D] JumpToPageSelection end thread: page " + COFPLPEDNFG?.JIHMJKMMILL + " " + $"has no next page for selection {KMBPEBMHKDL.MJLOJFKOEED}.");
			OLBGECEENCE();
			return;
		}
		if (ENHGCILEHFD != null)
		{
			StopCoroutine(ENHGCILEHFD);
			ENHGCILEHFD = null;
		}
		ENHGCILEHFD = StartCoroutine(CAFLAOGJHOK(text));
	}

	internal void CIPLLLFLFCP()
	{
		AOOMMHFGJNM.NIJCKENBIHJ();
		HLIHNLONJBE.NIJCKENBIHJ();
		OCOPEKKBANO.NIJCKENBIHJ();
		PFAOCMCGDEE.NIJCKENBIHJ();
		IBNGMIFDEDE.NIJCKENBIHJ();
		IHCINGCDLIN.NIJCKENBIHJ();
		DBPOEAMDAMN.NIJCKENBIHJ();
		MNIMDNKJLOB.NIJCKENBIHJ();
		PDGHLOHMHHK.NIJCKENBIHJ();
		OFIDFBFKJPN.NIJCKENBIHJ();
	}

	private List<MHBKGGJEDMD> PDFFELDOPBC(DCHOHJHIGOA JPOCADNPBHI)
	{
		LKGLGGAPFOI = StartCoroutine(KABEFJGNOMD?.MIAELJHKMCK?.LDLFOGLCEPN(this, COFPLPEDNFG.NOGGJKBDKPP));
		foreach (LADCIFILPNO item in JPOCADNPBHI.IAOKKHJFLDN)
		{
			item.JGAIIGPCKLJ(KABEFJGNOMD);
		}
		foreach (PBKLEJOJONF item2 in JPOCADNPBHI.EEDFKFOELHH)
		{
			item2.PNAPCHMKMPJ(KABEFJGNOMD);
		}
		using (List<BCFLKLNMPLN>.Enumerator enumerator3 = JPOCADNPBHI.NJHNMAFCMBC.GetEnumerator())
		{
			if (enumerator3.MoveNext())
			{
				enumerator3.Current.IDELALHLBFE(KABEFJGNOMD);
			}
		}
		foreach (JCPLOHLCGEC item3 in JPOCADNPBHI.NNMHEAJELFJ)
		{
			item3.IDELALHLBFE(KABEFJGNOMD);
		}
		foreach (MPFMECINJGE item4 in JPOCADNPBHI.ACDBJBDPJKF)
		{
			item4.IDELALHLBFE(KABEFJGNOMD);
		}
		foreach (IJDIALNPNKO item5 in JPOCADNPBHI.DILEIAMHINL)
		{
			item5.IDELALHLBFE(KABEFJGNOMD);
		}
		foreach (MEDFFMBMCOJ item6 in JPOCADNPBHI.CKGMNJMOHGO)
		{
			item6.IDELALHLBFE(KABEFJGNOMD);
		}
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData.FOPAOAMGKIC == "CookBuff" && AFCNKFAELJK.IBLHFEPPAHI.CCFPDLPLAAL.JIHMJKMMILL == JPOCADNPBHI.JIHMJKMMILL)
		{
			foreach (GMEMOILEAHI item7 in JPOCADNPBHI.JDPLFNFJOGO)
			{
				item7.IDELALHLBFE(KABEFJGNOMD);
			}
		}
		List<MHBKGGJEDMD> list = new List<MHBKGGJEDMD>();
		foreach (MLAFDGOEEII item8 in COFPLPEDNFG.NOGGJKBDKPP)
		{
			if (KABEFJGNOMD.IBLHFEPPAHI.MetaData.FOPAOAMGKIC == "CookBuff" || KABEFJGNOMD.IBLHFEPPAHI.MetaData.FOPAOAMGKIC == "CafeBuff")
			{
				list.Add(item8);
			}
		}
		return list;
	}

	private void APPAFAHPIMD()
	{
		PBCKKPKCLNN.GNHCIMDMLIC(CDAAFPJNHEM: true);
	}

	private List<AVG3DCommandBase> MGHLGGAJPDC(string LOCJIFHCAPD, bool BNJHHDPHBBG = false)
	{
		if (COFPLPEDNFG == null)
		{
			COFPLPEDNFG = AFCNKFAELJK.IBLHFEPPAHI.CCFPDLPLAAL;
		}
		if (ENHGCILEHFD != null)
		{
			StopCoroutine(ENHGCILEHFD);
			ENHGCILEHFD = null;
		}
		List<AVG3DCommandBase> list = new List<AVG3DCommandBase>();
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
		{
			list = IEKODKAAHKE.ONHBJHPGLLG(AFCNKFAELJK.IBLHFEPPAHI.MetaData.JANLOIPDOJK, COFPLPEDNFG.JIHMJKMMILL, LOCJIFHCAPD, BNJHHDPHBBG, AFCNKFAELJK.IBLHFEPPAHI.MetaData.GHLKLCGPOGA, AFCNKFAELJK.IBLHFEPPAHI.MetaData.EGBPHDEFJBI);
		}
		bool flag = false;
		foreach (AVG3DCommandBase item in list)
		{
			if (item is AVG3DCommand_Timeline)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			LKGLGGAPFOI = StartCoroutine(KABEFJGNOMD?.MIAELJHKMCK?.OIKCPCODBCC(this));
		}
		return list;
	}

	private void EMOJDADKHLJ()
	{
		List<BIMHIAPDNGO.CGOOJLLCNAG> list = KABEFJGNOMD.IBLHFEPPAHI.MetaData.PHOIJBLDBPC;
		if (AOOMMHFGJNM.MJLOJFKOEED >= list.Count)
		{
			LoggerHelper.Error($"[AVG3D] JumpToFunctionalSelection OnSelected Error Label: {AOOMMHFGJNM.MJLOJFKOEED}, Count:{list.Count}");
			return;
		}
		LoggerHelper.Info($"[AVG3D] JumpToFunctionalSelection OnSelected Label: {AOOMMHFGJNM.MJLOJFKOEED}, " + "Name: " + list.get_Item(AOOMMHFGJNM.MJLOJFKOEED).JCKKEMPFJOB);
		if (list.get_Item(AOOMMHFGJNM.MJLOJFKOEED).BAPDIFPPHLH)
		{
			KABEFJGNOMD.IBLHFEPPAHI.MetaData.NLFDFDNALFF++;
		}
		list.get_Item(AOOMMHFGJNM.MJLOJFKOEED).LDIGECBNBIM();
	}

	private void MGJMALEICBM()
	{
		if (LKGLGGAPFOI != null)
		{
			StopCoroutine(LKGLGGAPFOI);
			LKGLGGAPFOI = null;
		}
	}

	public void IEHFFCNJKLJ(string DDDBJCFCICI)
	{
		LIMJMEDMKOO();
		MGJMALEICBM();
		string jAHCDHJCNAE = AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE;
		if (ENHGCILEHFD != null)
		{
			StopCoroutine(ENHGCILEHFD);
			ENHGCILEHFD = null;
		}
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData != null && AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE != "")
		{
			LoggerHelper.Info("AVG3D StartContinuousPage Engine.DataManager.MetaData.StartPageId = " + AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE);
			List<AVG3DCommandBase> eIAFFFGJBLK = MGHLGGAJPDC(AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE, BNJHHDPHBBG: true);
			ENHGCILEHFD = StartCoroutine(CAFLAOGJHOK(AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE, eIAFFFGJBLK));
			AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAHCDHJCNAE = "";
		}
		else
		{
			ENHGCILEHFD = StartCoroutine(CAFLAOGJHOK(jAHCDHJCNAE));
		}
	}

	internal void PHOJNLFIEKB()
	{
		PDGHLOHMHHK.MPKAPMFAOAK();
		HJIMFNGMLBO.MPKAPMFAOAK();
		KFHPLNBEIDH.MPKAPMFAOAK();
	}

	[IteratorStateMachine(typeof(MMDBDJJBKGK))]
	private IEnumerator CAFLAOGJHOK(string DDDBJCFCICI, List<AVG3DCommandBase> EIAFFFGJBLK = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MMDBDJJBKGK(0)
		{
			_003C_003E4__this = this,
			pageId = DDDBJCFCICI,
			mergeCommands = EIAFFFGJBLK
		};
	}

	[IteratorStateMachine(typeof(GCOKEFICPCN))]
	private IEnumerator JMPIPKFMHJL(DCHOHJHIGOA JPOCADNPBHI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GCOKEFICPCN(0)
		{
			_003C_003E4__this = this,
			pageData = JPOCADNPBHI
		};
	}
}
