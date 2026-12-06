using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class KMGAMKPNMOB : Singleton<KMGAMKPNMOB>
{
	public enum CNCBCDIAFPK
	{
		UseOnlyItem,
		UseBoth,
		DoNotUse
	}

	public enum PLIILEOILEA
	{
		OnAutoOff,
		OnPrepare,
		OnAutoStart,
		OnStartBattle,
		OnAutoBattling,
		OnBattleWin,
		OnBattleFailed,
		OnBattleRetry,
		OnAutoEnd,
		OnAutoError
	}

	public enum EFDLOENLMBP
	{
		Default,
		BattleFailed,
		ReachLimit,
		OutOfStamina
	}

	[CompilerGenerated]
	private sealed class MBDPMDIKLFP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KMGAMKPNMOB _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xFA*/;
			}
		}

		[DebuggerHidden]
		public MBDPMDIKLFP(int _003C_003E1__state)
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
			KMGAMKPNMOB kMGAMKPNMOB = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				kMGAMKPNMOB.GMJCOBHLOAP = EFDLOENLMBP.Default;
				break;
			case 1:
				_003C_003E1__state = -1;
				switch (kMGAMKPNMOB.IHGNGPJLMLN)
				{
				case PLIILEOILEA.OnAutoStart:
					kMGAMKPNMOB.CMCIDCFOCOI = true;
					kMGAMKPNMOB.IHGNGPJLMLN = PLIILEOILEA.OnPrepare;
					goto end_IL_000f;
				case PLIILEOILEA.OnPrepare:
					break;
				case PLIILEOILEA.OnStartBattle:
					kMGAMKPNMOB.IHGNGPJLMLN = PLIILEOILEA.OnAutoBattling;
					goto end_IL_000f;
				case PLIILEOILEA.OnBattleWin:
					kMGAMKPNMOB.MBCBKKEEFGP++;
					if (kMGAMKPNMOB.DCJDNEILKJB && kMGAMKPNMOB.GIEIHHFDKLD())
					{
						kMGAMKPNMOB.FKHJIDMPMFB(1f);
						kMGAMKPNMOB.IHGNGPJLMLN = PLIILEOILEA.OnBattleRetry;
					}
					else
					{
						kMGAMKPNMOB.IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
					}
					kMGAMKPNMOB.NIKKIFOKLAP();
					kMGAMKPNMOB.LFPEIAIADCF();
					goto end_IL_000f;
				case PLIILEOILEA.OnBattleFailed:
					kMGAMKPNMOB.PFFOLLKLNFL++;
					if (kMGAMKPNMOB.DCJDNEILKJB && kMGAMKPNMOB.ALPDBEFDNAG && kMGAMKPNMOB.GIEIHHFDKLD())
					{
						kMGAMKPNMOB.FKHJIDMPMFB(1f);
						kMGAMKPNMOB.IHGNGPJLMLN = PLIILEOILEA.OnBattleRetry;
					}
					else
					{
						if (!kMGAMKPNMOB.ALPDBEFDNAG)
						{
							kMGAMKPNMOB.GMJCOBHLOAP = EFDLOENLMBP.BattleFailed;
						}
						kMGAMKPNMOB.IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
					}
					kMGAMKPNMOB.NIKKIFOKLAP();
					kMGAMKPNMOB.LFPEIAIADCF();
					goto end_IL_000f;
				case PLIILEOILEA.OnAutoError:
					LoggerHelper.Error("挂机异常,将自动结束挂机");
					kMGAMKPNMOB.IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
					goto end_IL_000f;
				case PLIILEOILEA.OnAutoEnd:
					kMGAMKPNMOB.NIKKIFOKLAP();
					kMGAMKPNMOB.HIEEPMPIBJD();
					goto end_IL_000f;
				default:
					goto end_IL_000f;
				}
				kMGAMKPNMOB.CMCIDCFOCOI = true;
				goto IL_00c6;
			case 2:
				_003C_003E1__state = -1;
				goto IL_00c6;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0119;
				}
				IL_00c6:
				if (!kMGAMKPNMOB.AFNBEBCIMLN() && kMGAMKPNMOB.IHGNGPJLMLN != PLIILEOILEA.OnAutoEnd)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (kMGAMKPNMOB.IHGNGPJLMLN == PLIILEOILEA.OnAutoEnd)
				{
					if (kMGAMKPNMOB.MLKJPDJJIIL != null)
					{
						kMGAMKPNMOB.MLKJPDJJIIL();
						kMGAMKPNMOB.MLKJPDJJIIL = null;
					}
					break;
				}
				goto IL_0119;
				IL_0119:
				if (!kMGAMKPNMOB.BLJIPMABLJN())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				kMGAMKPNMOB.DLFDCFMJJLA();
				break;
				end_IL_000f:
				break;
			}
			if (kMGAMKPNMOB.IHGNGPJLMLN != PLIILEOILEA.OnAutoOff)
			{
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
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

	private List<OBLKDALNBPJ> PKPDMCAHJMA = new List<OBLKDALNBPJ>();

	private Dictionary<long, NPEGFDMBDHP> COONHDNBBIH = new Dictionary<long, NPEGFDMBDHP>();

	private AGPHDKHPAJJ OPFKFPHCKDA = new AGPHDKHPAJJ();

	private PLIILEOILEA IHGNGPJLMLN;

	private CNCBCDIAFPK MMBBKOMEDKI;

	private EFDLOENLMBP GMJCOBHLOAP;

	private bool ALPDBEFDNAG = true;

	private bool FAMGBBPJAMF;

	private int BMDDHPHCMHL = 1;

	private uint CPICGLPNDOC;

	private bool CMCIDCFOCOI;

	private uint MBCBKKEEFGP;

	private uint PFFOLLKLNFL;

	private HNOIJIAPLAD HCAAMLNOKJA;

	private PHKICOOEBGF[] FFELMELBGOM;

	private Action LHIAFBNEJEF;

	private HLACNAGOBOE AIDAPBOPHHK;

	private Action MLKJPDJJIIL;

	private bool BAMPOANFPJJ;

	public bool DPOBAPIJHKJ
	{
		get
		{
			return ALPDBEFDNAG;
		}
		set
		{
			ALPDBEFDNAG = value;
		}
	}

	public CNCBCDIAFPK OBMEDNANBKC
	{
		get
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/+ ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
		set
		{
			MMBBKOMEDKI = value;
		}
	}

	public int BIIPNKDMOMH
	{
		get
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/+ ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public EFDLOENLMBP FHJBHONCIAP => GMJCOBHLOAP;

	public bool HIBPGKKOJNF
	{
		get
		{
			return FAMGBBPJAMF;
		}
		set
		{
			FAMGBBPJAMF = value;
		}
	}

	public bool JCFIAPDFKLH => CMCIDCFOCOI;

	public PLIILEOILEA DOPNCIPADBF
	{
		get
		{
			return IHGNGPJLMLN;
		}
		set
		{
			IHGNGPJLMLN = value;
		}
	}

	public int GOOADDEEPBN
	{
		get
		{
			return BMDDHPHCMHL;
		}
		set
		{
			BMDDHPHCMHL = Mathf.Clamp(value, 1, 999);
		}
	}

	public uint GJFLLELDKIK => CPICGLPNDOC;

	public uint FHEHLCEPIAE => MBCBKKEEFGP;

	public uint MDNHENKEPON => PFFOLLKLNFL;

	public List<OBLKDALNBPJ> BAAFFGEDLBK => PKPDMCAHJMA;

	public bool KIPDHHFIKDG => IHGNGPJLMLN == PLIILEOILEA.OnPrepare;

	public AGPHDKHPAJJ OCMLNBLEIBA => OPFKFPHCKDA;

	public string FBNEJLIDGPP => FHJBHONCIAP switch
	{
		EFDLOENLMBP.BattleFailed => "战斗失败", 
		EFDLOENLMBP.ReachLimit => "已重复执行" + GOOADDEEPBN + "次", 
		EFDLOENLMBP.OutOfStamina => "体力不足", 
		_ => "战斗已被停止", 
	};

	public bool DCJDNEILKJB
	{
		get
		{
			if (!CMCIDCFOCOI)
			{
				IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
				return false;
			}
			if (FAMGBBPJAMF && CPICGLPNDOC >= BMDDHPHCMHL)
			{
				GMJCOBHLOAP = EFDLOENLMBP.ReachLimit;
				return false;
			}
			return true;
		}
	}

	private void BLOOJGKNGDJ(IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL)
	{
		COONHDNBBIH.Clear();
		foreach (PHKICOOEBGF item in MJBCLIGOCKL)
		{
			NPEGFDMBDHP nPEGFDMBDHP = new NPEGFDMBDHP();
			nPEGFDMBDHP.MPCNKJNKGOL(item.KOPEKKOAHAD);
			COONHDNBBIH.set_Item(item.KOPEKKOAHAD, nPEGFDMBDHP);
		}
	}

	private void LFPEIAIADCF()
	{
		foreach (KeyValuePair<long, NPEGFDMBDHP> item in COONHDNBBIH)
		{
			item.Value.CNOJEBGJKCK();
		}
	}

	private void LDOCIKCBAEP(object BLBAOLKJKLI)
	{
		if (IHGNGPJLMLN != PLIILEOILEA.OnAutoEnd && IHGNGPJLMLN != PLIILEOILEA.OnAutoOff)
		{
			IHGNGPJLMLN = PLIILEOILEA.OnPrepare;
		}
	}

	private bool GIEIHHFDKLD()
	{
		if (HCAAMLNOKJA.JNELCBJGAKC > BNGMAKOMKFF.HGFLMPLBCBD(101u))
		{
			if (MMBBKOMEDKI == CNCBCDIAFPK.DoNotUse)
			{
				GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
				return false;
			}
			int iHCHOJFOAAJ = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[0];
			double num = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)iHCHOJFOAAJ).LJIKGLFJAPD;
			int num2 = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(8u);
			if (MMBBKOMEDKI == CNCBCDIAFPK.UseOnlyItem && num > (double)num2)
			{
				GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
				return false;
			}
			if (MMBBKOMEDKI == CNCBCDIAFPK.UseOnlyItem && num > (double)num2)
			{
				iHCHOJFOAAJ = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[1];
				num = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)iHCHOJFOAAJ).LJIKGLFJAPD;
				num2 = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(1u);
				if (num > (double)num2)
				{
					GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
					return false;
				}
			}
		}
		return true;
	}

	public void CBKLBBICCOO(PHKICOOEBGF[] MJBCLIGOCKL)
	{
		if (AIDAPBOPHHK != null)
		{
			AIDAPBOPHHK.DJIOFOCGBIM(MJBCLIGOCKL, null);
		}
	}

	public bool INJMEIFFPBO()
	{
		if (!ALPDBEFDNAG)
		{
			GMJCOBHLOAP = EFDLOENLMBP.BattleFailed;
			IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
			return false;
		}
		return true;
	}

	private unsafe void KOLHJJKAOMD(int FBALCCPOKGO)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected Obj, but got I
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((Array)checked((nint)/*Error near IL_0003: Stack underflow*/)).LongLength;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ < /*Error near IL_0014: Stack underflow*/% /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ <= /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_001d: Stack underflow*/ <= (/*Error near IL_001b: Stack underflow*/ & (long)unchecked((uint)(*(short*)(nint)/*Error near IL_0019: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void FNMGCNLAMAL()
	{
	}

	[IteratorStateMachine(typeof(MBDPMDIKLFP))]
	public IEnumerator PEFCLAIPPBE()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MBDPMDIKLFP(0)
		{
			_003C_003E4__this = this
		};
	}

	[Obsolete("此方法当前版本已作废，之后会移除")]
	private bool OGLOKFKJOHO()
	{
		return true;
	}

	public bool PPDCBHLDMGC(HNOIJIAPLAD DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			LoggerHelper.Error("参数为空!");
			return false;
		}
		if (DMLAAAJAFLL.OLPLGBLGLOI == 0)
		{
			return false;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(DMLAAAJAFLL.IHCHOJFOAAJ, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF == null)
		{
			return false;
		}
		if (DMLAAAJAFLL.OLPLGBLGLOI == 1)
		{
			return oJKLJBHFLLF.IGAHIEELFOG > 0;
		}
		if (DMLAAAJAFLL.OLPLGBLGLOI == 2)
		{
			return oJKLJBHFLLF.IFLDLMDLHID == 3;
		}
		return false;
	}

	private void NIKKIFOKLAP()
	{
		OPFKFPHCKDA.CNOJEBGJKCK();
	}

	public void DADBDECEDAK(HLACNAGOBOE BKAAJALFCPE, Action ECEEOMFCHKE)
	{
		AIDAPBOPHHK = BKAAJALFCPE;
		MLKJPDJJIIL = ECEEOMFCHKE;
	}

	private void HIEEPMPIBJD()
	{
		IHGNGPJLMLN = PLIILEOILEA.OnAutoOff;
		PKPDMCAHJMA.Clear();
		COONHDNBBIH.Clear();
		OPFKFPHCKDA.NIJCKENBIHJ();
		CPICGLPNDOC = 0u;
		MBCBKKEEFGP = 0u;
		PFFOLLKLNFL = 0u;
		CMCIDCFOCOI = false;
		ALPDBEFDNAG = true;
		FAMGBBPJAMF = false;
		FFELMELBGOM = null;
		HCAAMLNOKJA = null;
		AIDAPBOPHHK = null;
	}

	private void LDCBJOONJLA()
	{
		int iHCHOJFOAAJ = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[0];
		double num = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)iHCHOJFOAAJ).LJIKGLFJAPD;
		int num2 = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(8u);
		if (MMBBKOMEDKI == CNCBCDIAFPK.UseOnlyItem)
		{
			if (num > (double)num2)
			{
				ELNJMEECEAN(-1000002);
				IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
				GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK((uint)LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[0], 1u, ELNJMEECEAN);
			}
		}
		else if (MMBBKOMEDKI == CNCBCDIAFPK.UseBoth)
		{
			if (num > (double)num2)
			{
				iHCHOJFOAAJ = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[1];
				num = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)iHCHOJFOAAJ).LJIKGLFJAPD;
				num2 = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(1u);
				if (num > (double)num2)
				{
					ELNJMEECEAN(-1000002);
					IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
					GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
				}
				else
				{
					Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK((uint)LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[1], 1u, KOLHJJKAOMD);
				}
			}
			else
			{
				Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK((uint)LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[0], 1u, ELNJMEECEAN);
			}
		}
		else
		{
			IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
			GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
			BAMPOANFPJJ = false;
		}
	}

	public void DLFDCFMJJLA()
	{
	}

	public void FKHJIDMPMFB(float EPDBMNNLAAB)
	{
		if (LHIAFBNEJEF != null)
		{
			LHIAFBNEJEF();
			LHIAFBNEJEF = null;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EPDBMNNLAAB, LDOCIKCBAEP);
	}

	public void KMDOACPHMJL(OBLKDALNBPJ KHODIPABKJM)
	{
		foreach (OBLKDALNBPJ item in PKPDMCAHJMA)
		{
			if (item.HFECNFHCGGM == KHODIPABKJM.HFECNFHCGGM && KHODIPABKJM.IMIEJBJMMJP == item.IMIEJBJMMJP && item.FOJAOKKJJPJ == KHODIPABKJM.FOJAOKKJJPJ && item.ABKBJNOANEB == KHODIPABKJM.ABKBJNOANEB)
			{
				item.MBDABOECGJH += KHODIPABKJM.MBDABOECGJH;
				return;
			}
		}
		PKPDMCAHJMA.Add(KHODIPABKJM);
	}

	private unsafe void ELNJMEECEAN(int FBALCCPOKGO)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected Obj, but got I
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((Array)checked((nint)/*Error near IL_0003: Stack underflow*/)).LongLength;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ < /*Error near IL_0014: Stack underflow*/% /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ <= /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_001d: Stack underflow*/ <= (/*Error near IL_001b: Stack underflow*/ & (long)unchecked((uint)(*(short*)(nint)/*Error near IL_0019: Stack underflow*/))))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool NHKMGCNECKG(HNOIJIAPLAD DMLAAAJAFLL)
	{
		if (!DMLAAAJAFLL.CDNMGOFJLJB)
		{
			return false;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(DMLAAAJAFLL.IHCHOJFOAAJ, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF == null)
		{
			return false;
		}
		return oJKLJBHFLLF.IGAHIEELFOG > 0;
	}

	public bool LGKFAIMMIJG()
	{
		if (HCAAMLNOKJA.JNELCBJGAKC <= BNGMAKOMKFF.HGFLMPLBCBD(101u))
		{
			return true;
		}
		int iHCHOJFOAAJ = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[0];
		double num = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)iHCHOJFOAAJ).LJIKGLFJAPD;
		int num2 = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(8u);
		if (MMBBKOMEDKI == CNCBCDIAFPK.UseOnlyItem)
		{
			if (num > (double)num2)
			{
				ELNJMEECEAN(-1000002);
				IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
				GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
				return false;
			}
			return true;
		}
		if (MMBBKOMEDKI == CNCBCDIAFPK.UseBoth)
		{
			if (num > (double)num2)
			{
				iHCHOJFOAAJ = LKPKEOCIFAI.NFHGNKKDPII.PDPANCLMKOA[1];
				num = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)iHCHOJFOAAJ).LJIKGLFJAPD;
				num2 = Singleton<EEDEOLNDCFF>.Instance.MCIMNHJEICE(1u);
				if (num > (double)num2)
				{
					ELNJMEECEAN(-1000002);
					IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
					GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
					return false;
				}
				return true;
			}
			return true;
		}
		IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
		GMJCOBHLOAP = EFDLOENLMBP.OutOfStamina;
		return false;
	}

	public void EIIOLEOFKAJ()
	{
		IHGNGPJLMLN = PLIILEOILEA.OnAutoEnd;
		CMCIDCFOCOI = false;
		Singleton<OGNDAJIEOHA>.Instance.JEPIDOGOOKG(StageSide.Player1, FMDHHEJLPML: false);
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<MessageSystemEx>.Instance.SendMessage(20u, StageSide.Player1, Singleton<OGNDAJIEOHA>.Instance.DPCHHDNPKLJ(StageSide.Player1));
	}

	private bool AFNBEBCIMLN()
	{
		if (HCAAMLNOKJA.JNELCBJGAKC > BNGMAKOMKFF.HGFLMPLBCBD(101u))
		{
			if (!BAMPOANFPJJ)
			{
				BAMPOANFPJJ = true;
				LDCBJOONJLA();
			}
			return false;
		}
		return true;
	}

	private bool BLJIPMABLJN()
	{
		if (AIDAPBOPHHK != null)
		{
			AIDAPBOPHHK.DJIOFOCGBIM(FFELMELBGOM, null);
			AIDAPBOPHHK = null;
			IHGNGPJLMLN = PLIILEOILEA.OnStartBattle;
			CPICGLPNDOC++;
			return true;
		}
		return false;
	}

	public bool ILPAPPFMHLL(HNOIJIAPLAD DMLAAAJAFLL)
	{
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(DMLAAAJAFLL.IHCHOJFOAAJ, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF == null)
		{
			return false;
		}
		return DMLAAAJAFLL.EODFAJBFABI.Count == oJKLJBHFLLF.IFLDLMDLHID;
	}

	public void GHFAJMCKPAK(HNOIJIAPLAD PLIAKPIMEOB, IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL, HLACNAGOBOE BKAAJALFCPE)
	{
		PKPDMCAHJMA.Clear();
		OPFKFPHCKDA.MPCNKJNKGOL(0L);
		HCAAMLNOKJA = PLIAKPIMEOB;
		FFELMELBGOM = MJBCLIGOCKL.ToArray();
		IHGNGPJLMLN = PLIILEOILEA.OnAutoStart;
		BLOOJGKNGDJ(MJBCLIGOCKL);
		DADBDECEDAK(BKAAJALFCPE, null);
		if (!OGLOKFKJOHO())
		{
			Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(PLIAKPIMEOB);
		}
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(PEFCLAIPPBE(), PNIGEEBGDNO: true);
	}

	public void AEDFFJKBICC(bool OMLFDMBPECE, Action PJOEPJLIBJB)
	{
		if (OMLFDMBPECE)
		{
			IHGNGPJLMLN = PLIILEOILEA.OnBattleWin;
		}
		else
		{
			IHGNGPJLMLN = PLIILEOILEA.OnBattleFailed;
		}
		LHIAFBNEJEF = PJOEPJLIBJB;
	}
}
