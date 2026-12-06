using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ENFNPEFHEFF : CLLPPPOHJCM
{
	[CompilerGenerated]
	private sealed class GMJDCENILND : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ENFNPEFHEFF _003C_003E4__this;

		public uint safeCount;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0003: Unknown opcode: 0xAE*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0003: Unknown opcode: 0xAE*/;
			}
		}

		[DebuggerHidden]
		public GMJDCENILND(int _003C_003E1__state)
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
			ENFNPEFHEFF eNFNPEFHEFF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (eNFNPEFHEFF.JILALONNJLE == null)
				{
					return false;
				}
				goto IL_004a;
			case 1:
				_003C_003E1__state = -1;
				goto IL_004a;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_00fb;
				}
				IL_004a:
				if (eNFNPEFHEFF.JILALONNJLE != null && eNFNPEFHEFF.JILALONNJLE.PPLFOJFOEFD != null && !eNFNPEFHEFF.JILALONNJLE.PPLFOJFOEFD.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.Die.ToString()) && --safeCount != 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount == 0)
				{
					UnityEngine.Debug.LogError(eNFNPEFHEFF.JILALONNJLE.JLJJLHALGAD.name + "  播放死亡动画错误");
					break;
				}
				goto IL_00fb;
				IL_00fb:
				if (eNFNPEFHEFF.JILALONNJLE != null && eNFNPEFHEFF.JILALONNJLE.PPLFOJFOEFD != null && eNFNPEFHEFF.JILALONNJLE.PPLFOJFOEFD.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.Die.ToString()) && !(eNFNPEFHEFF.JILALONNJLE.PPLFOJFOEFD.KANFNBPGIFB().normalizedTime > 0.9f))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			if (eNFNPEFHEFF.DLDBBPBFGFI?.AEMIODFJKKJ is FKIJHJBGOOL fKIJHJBGOOL)
			{
				fKIJHJBGOOL.PDNFCHDDDBL(eNFNPEFHEFF.AEMIODFJKKJ);
			}
			eNFNPEFHEFF.AEMIODFJKKJ?.GCOIBHGFMOC();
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
	private OMHLKPAOINB LOJKNMKOPLM__BackingField;

	[CompilerGenerated]
	private MLGCBFDMNPA HGMDICBGEGP__BackingField;

	[CompilerGenerated]
	private uint LACMHJLBJEG__BackingField;

	[CompilerGenerated]
	private uint AAKPPHGNMDH__BackingField;

	[CompilerGenerated]
	private BPLKCNALLEI IGFACIHNPMN__BackingField;

	[CompilerGenerated]
	private FEAOJHGABFL EAAKCCPJALE__BackingField;

	[CompilerGenerated]
	private NDFEHLFMKEE FKGKGLCIBNF__BackingField;

	[CompilerGenerated]
	private bool OBEFEAIGDBM__BackingField;

	[CompilerGenerated]
	private readonly int ICKIBIFGHLF__BackingField;

	[CompilerGenerated]
	private readonly long BMPOFLDHALK__BackingField;

	public ENCNFDNCNNN JILALONNJLE => AEMIODFJKKJ;

	public OMHLKPAOINB AEMIODFJKKJ
	{
		[CompilerGenerated]
		get
		{
			return LOJKNMKOPLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOJKNMKOPLM__BackingField = value;
		}
	}

	public MLGCBFDMNPA IMGJCKONECM
	{
		[CompilerGenerated]
		get
		{
			return HGMDICBGEGP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGMDICBGEGP__BackingField = value;
		}
	}

	public uint MCGAGLHLLPG
	{
		[CompilerGenerated]
		get
		{
			return LACMHJLBJEG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LACMHJLBJEG__BackingField = value;
		}
	}

	public uint GKJNNOMCFBD
	{
		[CompilerGenerated]
		get
		{
			return AAKPPHGNMDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AAKPPHGNMDH__BackingField = value;
		}
	}

	public BPLKCNALLEI MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public FEAOJHGABFL DLDBBPBFGFI
	{
		[CompilerGenerated]
		get
		{
			return EAAKCCPJALE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EAAKCCPJALE__BackingField = value;
		}
	}

	public NDFEHLFMKEE NDFEHLFMKEE
	{
		[CompilerGenerated]
		get
		{
			return FKGKGLCIBNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FKGKGLCIBNF__BackingField = value;
		}
	}

	public bool LADOMFNPHAO
	{
		[CompilerGenerated]
		get
		{
			return OBEFEAIGDBM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBEFEAIGDBM__BackingField = value;
		}
	}

	public int FOJAPDMNOAP
	{
		[CompilerGenerated]
		get
		{
			return ICKIBIFGHLF__BackingField;
		}
	}

	public long OLGAMPAGFCE
	{
		[CompilerGenerated]
		get
		{
			return BMPOFLDHALK__BackingField;
		}
	}

	public virtual void BJEFENMMFLC(bool JMIBAFKJDJF)
	{
		AEMIODFJKKJ.FPNPPHIPMGF(JMIBAFKJDJF);
	}

	[IteratorStateMachine(typeof(GMJDCENILND))]
	private IEnumerator EBALLFAKBFN(uint CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GMJDCENILND(0)
		{
			_003C_003E4__this = this,
			safeCount = CNIFMIEAJAD
		};
	}

	public virtual void DPFICIBAILK(OMHLKPAOINB FPGEFLMBLHH)
	{
		AEMIODFJKKJ = FPGEFLMBLHH;
	}

	public ENFNPEFHEFF(MLGCBFDMNPA LBAGFFMFJLC, uint CCHKHABFNNM, uint MJJHOAAFOBG, FEAOJHGABFL OLIOHPIGCIM, long FDNLLFPJDHD, int KHHMKPDJKPG)
	{
		IMGJCKONECM = LBAGFFMFJLC;
		MCGAGLHLLPG = CCHKHABFNNM;
		GKJNNOMCFBD = MJJHOAAFOBG;
		MDOEPDEILIN = LKPKEOCIFAI.PIHOGHIPNFI.GetDataById(CCHKHABFNNM);
		BMPOFLDHALK__BackingField = FDNLLFPJDHD;
		DLDBBPBFGFI = OLIOHPIGCIM;
		string[] array = MDOEPDEILIN.DMOKBOFPHFC.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				NDFEHLFMKEE |= (NDFEHLFMKEE)result;
			}
		}
		ICKIBIFGHLF__BackingField = KHHMKPDJKPG;
		LADOMFNPHAO = false;
	}

	public virtual void DHBMJMFFEKP()
	{
		if (!LADOMFNPHAO)
		{
			JILALONNJLE.PPLFOJFOEFD.CIAEDPEJOJI("Die");
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(EBALLFAKBFN(100u));
			LADOMFNPHAO = true;
		}
	}
}
