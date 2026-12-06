using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MLNJAECFJGK : NNADPDJJFJG
{
	private class ODHADFKHFFN
	{
		public string KBHINHFJEOM;

		public ODHADFKHFFN()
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
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class HIIAKDAHABJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MLNJAECFJGK _003C_003E4__this;

		public int page;

		public string label;

		public ACBGLJFICDH returnToCommand;

		public bool skipPageHeaer;

		private GLHPMIEFPGK _003CcurrentLabelData_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA8*/;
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
				/*Error near IL_0002: Unknown opcode: 0xA8*/;
			}
		}

		[DebuggerHidden]
		public HIIAKDAHABJ(int _003C_003E1__state)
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
			MLNJAECFJGK mLNJAECFJGK = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00fb;
			}
			_003C_003E1__state = -1;
			mLNJAECFJGK.GCKEKIHDCJN = true;
			mLNJAECFJGK.MGKOCFFIBMG = false;
			mLNJAECFJGK.KLCGGHHIPHJ();
			if (page < 0)
			{
				page = 0;
			}
			mLNJAECFJGK.ALHMDFPAKAM();
			_003CcurrentLabelData_003E5__2 = mLNJAECFJGK.AFCNKFAELJK.BFAPICJOPOP.HIMKIFNNACK(label);
			if (_003CcurrentLabelData_003E5__2 == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("label = " + label + "  找不到对应的剧情数据");
			}
			goto IL_01c9;
			IL_00fb:
			mLNJAECFJGK.IBNOCFAPICP = null;
			returnToCommand = null;
			skipPageHeaer = false;
			if (mLNJAECFJGK.EPFEHACFCNB)
			{
				mLNJAECFJGK.AFCNKFAELJK.HFHHKHIGFJG.AJDOBNKHDIJ();
			}
			if (mLNJAECFJGK.DCHOLNDDFOF)
			{
				if (mLNJAECFJGK.EPFEHACFCNB && mLNJAECFJGK.EIDEFAGHKBK.PBJELICJLHJ)
				{
					mLNJAECFJGK.EIDEFAGHKBK.OODENAPCINN();
					return false;
				}
				if (mLNJAECFJGK.KMBPEBMHKDL.FMOMKOFFIJG)
				{
					mLNJAECFJGK.OJAGMAGBNPK();
					return false;
				}
				mLNJAECFJGK.OLBGECEENCE();
				return false;
			}
			MMKGLALANDI mMKGLALANDI = _003CcurrentLabelData_003E5__2.FEFKBIIKACO(++page);
			goto IL_018f;
			IL_01c9:
			if (_003CcurrentLabelData_003E5__2 != null)
			{
				mMKGLALANDI = _003CcurrentLabelData_003E5__2.FEFKBIIKACO(page);
				goto IL_018f;
			}
			mLNJAECFJGK.OLBGECEENCE();
			return false;
			IL_018f:
			if (mMKGLALANDI != null)
			{
				if (mLNJAECFJGK.EPFEHACFCNB)
				{
					mLNJAECFJGK.AFCNKFAELJK.HFHHKHIGFJG.OLLCIOFNGHK(mMKGLALANDI);
				}
				Coroutine coroutine = mLNJAECFJGK.IKHAPCFFJFC(mLNJAECFJGK.JMPIPKFMHJL(_003CcurrentLabelData_003E5__2, mMKGLALANDI, returnToCommand, skipPageHeaer));
				if (coroutine != null)
				{
					_003C_003E2__current = coroutine;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00fb;
			}
			mLNJAECFJGK.GIBBPJOLHDH.ENDEEADGHGI = false;
			_003CcurrentLabelData_003E5__2 = mLNJAECFJGK.AFCNKFAELJK.BFAPICJOPOP.FPHIBFGBKCO(_003CcurrentLabelData_003E5__2.MCJDABPMAJE);
			page = 0;
			goto IL_01c9;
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
	private sealed class DLDBFDGEHPI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool skipPageHeaer;

		public MMKGLALANDI pageData;

		public ACBGLJFICDH returnToCommand;

		public MLNJAECFJGK _003C_003E4__this;

		private int _003Cindex_003E5__2;

		private ACBGLJFICDH _003Ccommand_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0005: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] > (int)/*Error near IL_0003: ldarg 53 (out-of-bounds)*/)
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
				//IL_0005: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] > (int)/*Error near IL_0003: ldarg 53 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public DLDBFDGEHPI(int _003C_003E1__state)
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
			MLNJAECFJGK mLNJAECFJGK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cindex_003E5__2 = (skipPageHeaer ? pageData.GNHAFDCPGJI : 0);
				_003Ccommand_003E5__3 = pageData.OJANPENPPFK(_003Cindex_003E5__2);
				if (returnToCommand != null)
				{
					while (_003Ccommand_003E5__3 != returnToCommand)
					{
						_003Ccommand_003E5__3 = pageData.OJANPENPPFK(++_003Cindex_003E5__2);
					}
				}
				if (mLNJAECFJGK.GIBBPJOLHDH.ENDEEADGHGI)
				{
					_003Cindex_003E5__2 = pageData.PLIJECPEEAH(_003Cindex_003E5__2);
					_003Ccommand_003E5__3 = pageData.OJANPENPPFK(_003Cindex_003E5__2);
				}
				if (mLNJAECFJGK.IECEHFJPNME() && pageData.NMMMCJHDPAK)
				{
					mLNJAECFJGK.MGKOCFFIBMG = false;
					mLNJAECFJGK.AFCNKFAELJK.AHFLEIOBIHL.EJIMHALMPBD(mLNJAECFJGK.AFCNKFAELJK);
				}
				mLNJAECFJGK.BKJHNAGNNHC();
				goto IL_02e4;
			case 1:
				_003C_003E1__state = -1;
				goto IL_01fc;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0209;
				}
				IL_02e4:
				while (true)
				{
					if (_003Ccommand_003E5__3 != null)
					{
						if (!mLNJAECFJGK.GIBBPJOLHDH.DLOLIGEEFOB(_003Ccommand_003E5__3))
						{
							break;
						}
						_003Ccommand_003E5__3.GCOIBHGFMOC();
						_003Ccommand_003E5__3 = pageData.OJANPENPPFK(++_003Cindex_003E5__2);
						continue;
					}
					return false;
				}
				mLNJAECFJGK.IBNOCFAPICP = _003Ccommand_003E5__3;
				if (mLNJAECFJGK.MGDNKFCHAHO() && pageData.MGDNKFCHAHO(_003Ccommand_003E5__3))
				{
					mLNJAECFJGK.MGKOCFFIBMG = true;
					mLNJAECFJGK.AFCNKFAELJK.AHFLEIOBIHL.EJIMHALMPBD(mLNJAECFJGK.AFCNKFAELJK);
					mLNJAECFJGK.BKJHNAGNNHC();
				}
				mLNJAECFJGK.CEGLHPJPGDC = false;
				_003Ccommand_003E5__3.PLICMPDKOLA = mLNJAECFJGK;
				mLNJAECFJGK.EIDEFAGHKBK.JKOOHHGKOPC.KPOBJBNKLJP(_003Ccommand_003E5__3);
				_003Ccommand_003E5__3.HCILPMKOLJN(mLNJAECFJGK.AFCNKFAELJK);
				_003Ccommand_003E5__3.PLICMPDKOLA = null;
				goto IL_01fc;
				IL_01fc:
				if (mLNJAECFJGK.EIDEFAGHKBK.KGPFOFCPCGI)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0209;
				IL_0209:
				_003Ccommand_003E5__3.PLICMPDKOLA = mLNJAECFJGK;
				mLNJAECFJGK.EIDEFAGHKBK.IBKKAJCDODE.KPOBJBNKLJP(_003Ccommand_003E5__3);
				if (_003Ccommand_003E5__3.KOKDAPHLDLA(mLNJAECFJGK.AFCNKFAELJK))
				{
					mLNJAECFJGK.EIDEFAGHKBK.HKKIFBFCDMC.KPOBJBNKLJP(_003Ccommand_003E5__3);
					_003Ccommand_003E5__3.PLICMPDKOLA = null;
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003Ccommand_003E5__3.PLICMPDKOLA = mLNJAECFJGK;
				mLNJAECFJGK.EIDEFAGHKBK.PCLLJFOLAKA.KPOBJBNKLJP(_003Ccommand_003E5__3);
				_003Ccommand_003E5__3.PLICMPDKOLA = null;
				mLNJAECFJGK.AFCNKFAELJK.CAEHMHJDEHC.JPHPDBJFEHG = false;
				if (mLNJAECFJGK.DCHOLNDDFOF)
				{
					return false;
				}
				_003Ccommand_003E5__3 = pageData.OJANPENPPFK(++_003Cindex_003E5__2);
				goto IL_02e4;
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

	private List<IEnumerator> FKBDJLHMFBJ = new List<IEnumerator>();

	[CompilerGenerated]
	private string KGEIIBMBBEC__BackingField;

	[CompilerGenerated]
	private bool NLNDCDCFEPH__BackingField;

	[CompilerGenerated]
	private bool OLGAAPIMHIK__BackingField;

	[CompilerGenerated]
	private bool JOFJIJJPMBP__BackingField;

	[CompilerGenerated]
	private readonly IIOOCGPIHPI KJMMPLLCNBJ__BackingField = new IIOOCGPIHPI();

	[CompilerGenerated]
	private readonly OIICDMLNADP PILHEBLAPHN__BackingField = new OIICDMLNADP();

	[CompilerGenerated]
	private readonly NGGEOGHOAMJ DHHLDNKJBEO__BackingField = new NGGEOGHOAMJ();

	[CompilerGenerated]
	private MLNJAECFJGK GGOFDNIFJGK__BackingField;

	private List<MLNJAECFJGK> BOBAAFKJDCD = new List<MLNJAECFJGK>();

	private ACBGLJFICDH IBNOCFAPICP;

	[CompilerGenerated]
	private bool CFECOGECGAA__BackingField;

	[CompilerGenerated]
	private DALAMIBLIBM MMEGAPLCGDJ__BackingField;

	private List<ODHADFKHFFN> FMNNKJAMNKA = new List<ODHADFKHFFN>();

	[CompilerGenerated]
	private string DEIDDJDECBN__BackingField;

	public string MFACCDAHCPP
	{
		[CompilerGenerated]
		get
		{
			return KGEIIBMBBEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KGEIIBMBBEC__BackingField = value;
		}
	}

	public bool EPFEHACFCNB
	{
		[CompilerGenerated]
		get
		{
			return NLNDCDCFEPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLNDCDCFEPH__BackingField = value;
		}
	}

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

	public bool GHIFNFNDBEN
	{
		get
		{
			if (CEGLHPJPGDC)
			{
				return true;
			}
			foreach (MLNJAECFJGK item in OKFPIANHMAL)
			{
				if (item.CEGLHPJPGDC)
				{
					return true;
				}
			}
			return false;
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
		private set
		{
			JOFJIJJPMBP__BackingField = value;
		}
	}

	internal IIOOCGPIHPI GIBBPJOLHDH
	{
		[CompilerGenerated]
		get
		{
			return KJMMPLLCNBJ__BackingField;
		}
	}

	internal OIICDMLNADP KMBPEBMHKDL
	{
		[CompilerGenerated]
		get
		{
			return PILHEBLAPHN__BackingField;
		}
	}

	internal NGGEOGHOAMJ FBEGKAFPJPJ
	{
		[CompilerGenerated]
		get
		{
			return DHHLDNKJBEO__BackingField;
		}
	}

	internal MLNJAECFJGK POGIGEJCOPC
	{
		[CompilerGenerated]
		get
		{
			return GGOFDNIFJGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGOFDNIFJGK__BackingField = value;
		}
	}

	private List<MLNJAECFJGK> OKFPIANHMAL => BOBAAFKJDCD;

	public ACBGLJFICDH FLGLAIAINMN => IBNOCFAPICP;

	internal bool MGKOCFFIBMG
	{
		[CompilerGenerated]
		get
		{
			return CFECOGECGAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CFECOGECGAA__BackingField = value;
		}
	}

	internal DALAMIBLIBM EIDEFAGHKBK
	{
		[CompilerGenerated]
		get
		{
			return MMEGAPLCGDJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MMEGAPLCGDJ__BackingField = value;
		}
	}

	internal new KFLHJODDAMO AFCNKFAELJK => EIDEFAGHKBK.AFCNKFAELJK;

	private string FFFMMAMKKCP
	{
		[CompilerGenerated]
		get
		{
			return DEIDDJDECBN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DEIDDJDECBN__BackingField = value;
		}
	}

	private bool DCHOLNDDFOF
	{
		get
		{
			if (GCKEKIHDCJN && !KMBPEBMHKDL.FMOMKOFFIJG)
			{
				if (EPFEHACFCNB)
				{
					return EIDEFAGHKBK.PBJELICJLHJ;
				}
				return false;
			}
			return true;
		}
	}

	internal void OGBHLMJFDBG(string NKBLLIDEIHL, int LHKIBIICEFP, bool KANBJGBNAPK)
	{
		IKHAPCFFJFC(CAFLAOGJHOK(NKBLLIDEIHL, LHKIBIICEFP, null, KANBJGBNAPK));
	}

	internal void KGELACCAJAB(string LOFOELMBDBM)
	{
		foreach (MLNJAECFJGK item in OKFPIANHMAL)
		{
			if (item != null && item.MFACCDAHCPP == LOFOELMBDBM)
			{
				item.FLKHFKCODLD();
			}
		}
	}

	private void OJAGMAGBNPK()
	{
		if (KMBPEBMHKDL.KCOPAIOAEKE != null)
		{
			PIMHHLPOMLJ pIMHHLPOMLJ = KMBPEBMHKDL.KCOPAIOAEKE;
			this.IGBAKPAJDDM(CAFLAOGJHOK(pIMHHLPOMLJ.FKDDIOJKLCE, pIMHHLPOMLJ.HDCLAICCBGA, pIMHHLPOMLJ.DMCGBENIDPB, KANBJGBNAPK: false));
		}
		else
		{
			this.IGBAKPAJDDM(CAFLAOGJHOK(KMBPEBMHKDL.MJLOJFKOEED, 0, null, KANBJGBNAPK: false));
		}
	}

	internal void FLKHFKCODLD()
	{
		NIJCKENBIHJ();
		Destroy();
	}

	public bool LNLPHNDMEGJ(ACBGLJFICDH IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO != null)
		{
			return IBNOCFAPICP == IPGDKGJKDNO;
		}
		return false;
	}

	internal bool MGDNKFCHAHO()
	{
		if (!EPFEHACFCNB)
		{
			return false;
		}
		if (AFCNKFAELJK.ONPAKOOHDIE)
		{
			return false;
		}
		if (FBEGKAFPJPJ.EBJAOEJNLKB)
		{
			return false;
		}
		_ = OKFPIANHMAL.Count;
		_ = 0;
		return false;
	}

	internal void NIJCKENBIHJ()
	{
		GCKEKIHDCJN = false;
		FFFMMAMKKCP = "";
		FMNNKJAMNKA.Clear();
		ABLAGOFEKFK();
		KLCGGHHIPHJ();
		FBEGKAFPJPJ.NIJCKENBIHJ();
		KMBPEBMHKDL.NIJCKENBIHJ();
		if (FKBDJLHMFBJ == null)
		{
			return;
		}
		foreach (IEnumerator item in FKBDJLHMFBJ)
		{
			GOHGCAKMIGL.OMLLIAFNJAH(item);
		}
		FKBDJLHMFBJ.Clear();
	}

	internal bool IECEHFJPNME()
	{
		if (!EPFEHACFCNB)
		{
			return false;
		}
		if (AFCNKFAELJK.ONPAKOOHDIE)
		{
			return false;
		}
		switch (AFCNKFAELJK.AHFLEIOBIHL.NLCEOGLCJCH)
		{
		case BNCJLEOOJHL.JELBPNCNKBL.Default:
			return true;
		case BNCJLEOOJHL.JELBPNCNKBL.SavePoint:
			if (AFCNKFAELJK.HFHHKHIGFJG.PHNLHPGCGAO == 0)
			{
				return AFCNKFAELJK.HFHHKHIGFJG.EAOMKDJPILG.NAMJIOACIPK.NOJLHCAFLIE;
			}
			return false;
		default:
			return false;
		}
	}

	internal void GPFFECBEIGC(string NKBLLIDEIHL)
	{
		MLNJAECFJGK mLNJAECFJGK = new MLNJAECFJGK();
		mLNJAECFJGK.LPGHBBNLIFA(EIDEFAGHKBK, NKBLLIDEIHL, this);
		OKFPIANHMAL.Add(mLNJAECFJGK);
		mLNJAECFJGK.OGBHLMJFDBG(NKBLLIDEIHL, 0, KANBJGBNAPK: false);
	}

	internal bool PAMMNPODDDH(string LOFOELMBDBM)
	{
		foreach (MLNJAECFJGK item in OKFPIANHMAL)
		{
			if (item != null && item.MFACCDAHCPP == LOFOELMBDBM)
			{
				return item.GCKEKIHDCJN;
			}
		}
		return false;
	}

	private new void Destroy()
	{
		ABLAGOFEKFK();
		if (POGIGEJCOPC != null)
		{
			POGIGEJCOPC.OKFPIANHMAL.Remove(this);
		}
	}

	private void KLCGGHHIPHJ()
	{
		CEGLHPJPGDC = false;
		KMBPEBMHKDL.IACOCDIDOEE();
		GIBBPJOLHDH.KLCGGHHIPHJ();
	}

	internal void AJHLHGAICCI(string HDLNCPJAOIH, bool IEBGLLGEABH)
	{
		FFFMMAMKKCP = (IEBGLLGEABH ? HDLNCPJAOIH : "");
	}

	internal void ABLAGOFEKFK()
	{
		foreach (MLNJAECFJGK item in OKFPIANHMAL)
		{
			item.Destroy();
		}
		OKFPIANHMAL.Clear();
	}

	internal bool GMOBMPOICDH(string HDLNCPJAOIH)
	{
		return FFFMMAMKKCP == HDLNCPJAOIH;
	}

	private void ALHMDFPAKAM()
	{
		if (!EPFEHACFCNB || FMNNKJAMNKA.Count <= 0)
		{
			return;
		}
		if (!AFCNKFAELJK.AHFLEIOBIHL.IKEABAAGKLA)
		{
			FMNNKJAMNKA.Clear();
			return;
		}
		foreach (ODHADFKHFFN item in FMNNKJAMNKA)
		{
			GPFFECBEIGC(item.KBHINHFJEOM);
		}
		FMNNKJAMNKA.Clear();
	}

	[IteratorStateMachine(typeof(DLDBFDGEHPI))]
	private IEnumerator JMPIPKFMHJL(GLHPMIEFPGK CLJPFPHLGJE, MMKGLALANDI JPOCADNPBHI, ACBGLJFICDH HMLLMDNHIHI, bool KANBJGBNAPK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DLDBFDGEHPI(0)
		{
			_003C_003E4__this = this,
			pageData = JPOCADNPBHI,
			returnToCommand = HMLLMDNHIHI,
			skipPageHeaer = KANBJGBNAPK
		};
	}

	private void OLBGECEENCE()
	{
		GCKEKIHDCJN = false;
		if (EPFEHACFCNB)
		{
			EIDEFAGHKBK.OODENAPCINN();
		}
		else
		{
			Destroy();
		}
	}

	private void BKJHNAGNNHC()
	{
		if (AFCNKFAELJK.DDFILLABJKL.IGFFFALGBAD)
		{
			AFCNKFAELJK.DDFILLABJKL.IGFFFALGBAD = false;
			AFCNKFAELJK.LNHDEEGHNNJ.KKOFLOEDLCF();
		}
	}

	public Coroutine IKHAPCFFJFC(IEnumerator EEPBANFOHEC)
	{
		Coroutine result = GOHGCAKMIGL.IKHAPCFFJFC(EEPBANFOHEC);
		FKBDJLHMFBJ.Add(EEPBANFOHEC);
		return result;
	}

	internal void LPGHBBNLIFA(DALAMIBLIBM PAKDBBFGHNF, string LOFOELMBDBM, MLNJAECFJGK NMMILDIJDLE)
	{
		EIDEFAGHKBK = PAKDBBFGHNF;
		MFACCDAHCPP = LOFOELMBDBM;
		POGIGEJCOPC = NMMILDIJDLE;
		EPFEHACFCNB = NMMILDIJDLE == null;
	}

	[IteratorStateMachine(typeof(HIIAKDAHABJ))]
	private IEnumerator CAFLAOGJHOK(string NKBLLIDEIHL, int LHKIBIICEFP, ACBGLJFICDH HMLLMDNHIHI, bool KANBJGBNAPK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HIIAKDAHABJ(0)
		{
			_003C_003E4__this = this,
			label = NKBLLIDEIHL,
			page = LHKIBIICEFP,
			returnToCommand = HMLLMDNHIHI,
			skipPageHeaer = KANBJGBNAPK
		};
	}
}
