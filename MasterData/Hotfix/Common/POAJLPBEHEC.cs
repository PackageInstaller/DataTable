using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class POAJLPBEHEC : AGJJAJMOEEO, ADBLGNPIBCJ
{
	public class AOEOBEJBLCF : AGJJAJMOEEO, ADBLGNPIBCJ
	{
		public int LPBCBJKHPJJ;

		public List<HHGJMHKEKEK> CJGGMGEDAPJ = new List<HHGJMHKEKEK>();

		public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
		{
			KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<AMNOBOFAJBG>(ICHKEFEMKFB), MLJAAIOBKGA);
		}

		public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
		{
			LPBCBJKHPJJ = 0;
			HNHBCCDGDDP.CNCPCIANMPM<List<HHGJMHKEKEK>, HHGJMHKEKEK>(CJGGMGEDAPJ);
			CJGGMGEDAPJ = null;
		}

		public AMNOBOFAJBG MFNNKAEFIEJ(EEOOCJKKFLF MLJAAIOBKGA)
		{
			return new AMNOBOFAJBG
			{
				LPBCBJKHPJJ = LPBCBJKHPJJ,
				CJGGMGEDAPJ = MLJAAIOBKGA.JFMHLCOKBOA(CJGGMGEDAPJ)
			};
		}

		public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
		{
			OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
			if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
			{
				MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
				MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, MFNNKAEFIEJ(MLJAAIOBKGA));
				MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
			}
		}

		protected void KDDHKNKGMEJ(in AMNOBOFAJBG FOOKPLJOEIM, EEOOCJKKFLF MLJAAIOBKGA)
		{
			LPBCBJKHPJJ = FOOKPLJOEIM.LPBCBJKHPJJ;
			List<HHGJMHKEKEK> cJGGMGEDAPJ = MLJAAIOBKGA.HMAHCAJJIFG<List<HHGJMHKEKEK>, HHGJMHKEKEK>(FOOKPLJOEIM.CJGGMGEDAPJ);
			CJGGMGEDAPJ = cJGGMGEDAPJ;
		}
	}

	public struct AMNOBOFAJBG
	{
		public int LPBCBJKHPJJ;

		public OGLGGHCHOLG CJGGMGEDAPJ;
	}

	[CompilerGenerated]
	private sealed class AKNPKADKKJI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public POAJLPBEHEC _003C_003E4__this;

		private int _003Cstep_003E5__2;

		private AOEOBEJBLCF _003CstepGrid_003E5__3;

		private int _003Cg_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			}
		}

		[DebuggerHidden]
		public AKNPKADKKJI(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			POAJLPBEHEC pOAJLPBEHEC = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				pOAJLPBEHEC.DOLMOACKCPK.Restart();
				goto IL_00b7;
			}
			_003C_003E1__state = -1;
			pOAJLPBEHEC.DOLMOACKCPK.Restart();
			pOAJLPBEHEC.PEFPIKNIMCM();
			_003Cstep_003E5__2 = 0;
			pOAJLPBEHEC.IAHFIDDJOAH(pOAJLPBEHEC.KMHLOHBCCGE, _003Cstep_003E5__2);
			_003CstepGrid_003E5__3 = pOAJLPBEHEC.JNNBANBJJLF.get_Item(_003Cstep_003E5__2++);
			goto IL_0139;
			IL_0154:
			pOAJLPBEHEC.DOLMOACKCPK.Stop();
			return false;
			IL_00e9:
			if (_003Cg_003E5__4 < _003CstepGrid_003E5__3.LPBCBJKHPJJ)
			{
				if (pOAJLPBEHEC.DOLMOACKCPK.ElapsedMilliseconds > 7)
				{
					pOAJLPBEHEC.DOLMOACKCPK.Stop();
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00b7;
			}
			_003CstepGrid_003E5__3 = pOAJLPBEHEC.JNNBANBJJLF.get_Item(_003Cstep_003E5__2);
			int num2;
			if (pOAJLPBEHEC.MEEPOEPILKD != pOAJLPBEHEC.GOGIDFFPGGE.Count)
			{
				num2 = _003Cstep_003E5__2 + 1;
				_003Cstep_003E5__2 = num2;
				goto IL_0139;
			}
			goto IL_0154;
			IL_0139:
			if (fix64.EADCAHOAADH(fix64.MEKONCAOKFG(_003Cstep_003E5__2), pOAJLPBEHEC.PEOKNHPKIKC))
			{
				_003Cg_003E5__4 = 0;
				goto IL_00e9;
			}
			goto IL_0154;
			IL_00b7:
			pOAJLPBEHEC.IAHFIDDJOAH(_003CstepGrid_003E5__3.CJGGMGEDAPJ.get_Item(_003Cg_003E5__4), _003Cstep_003E5__2);
			num2 = _003Cg_003E5__4 + 1;
			_003Cg_003E5__4 = num2;
			goto IL_00e9;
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
	private sealed class COKGDIAPEIJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PHDNKNBCDJM moveParams;

		public POAJLPBEHEC _003C_003E4__this;

		public Action callback;

		private int _003CmaxWaitTime_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((uint[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Invalid branch target*/;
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
				_ = ((uint[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public COKGDIAPEIJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			POAJLPBEHEC pOAJLPBEHEC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CmaxWaitTime_003E5__2 = 100;
				goto IL_0082;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0082;
			case 2:
				{
					_003C_003E1__state = -1;
					pOAJLPBEHEC.LBBFEDFAIMC(moveParams.JJFJOECBHPM);
					pOAJLPBEHEC.PEIIHHEHLEM();
					pOAJLPBEHEC.FEACAPLPOLJ = false;
					callback?.Invoke();
					return false;
				}
				IL_0082:
				if (pOAJLPBEHEC.FEACAPLPOLJ && _003CmaxWaitTime_003E5__2 > 0)
				{
					_003CmaxWaitTime_003E5__2--;
					if (_003CmaxWaitTime_003E5__2 <= 0)
					{
						NKPCJIMOOLG.HCACLDKOOCC($"{moveParams.GGCNAAFDMME} 异步寻路等待超时！！！");
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (pOAJLPBEHEC.JPCDKDEOKMG.Equals(moveParams) && pOAJLPBEHEC.GANAFGHLGHF == pOAJLPBEHEC.PKFBHGIBLAH.IAFJDOGNNLM && pOAJLPBEHEC.CEHFKKFKLJO == pOAJLPBEHEC.NFONACBDMKK.IAFJDOGNNLM && pOAJLPBEHEC.JJJNOLEJPAI == pOAJLPBEHEC.DNIBPLFMOLF.IAFJDOGNNLM)
				{
					callback?.Invoke();
					return false;
				}
				pOAJLPBEHEC.JPCDKDEOKMG = moveParams;
				pOAJLPBEHEC.GANAFGHLGHF = pOAJLPBEHEC.PKFBHGIBLAH.IAFJDOGNNLM;
				pOAJLPBEHEC.CEHFKKFKLJO = pOAJLPBEHEC.NFONACBDMKK.IAFJDOGNNLM;
				pOAJLPBEHEC.JJJNOLEJPAI = pOAJLPBEHEC.DNIBPLFMOLF.IAFJDOGNNLM;
				pOAJLPBEHEC.FEACAPLPOLJ = true;
				pOAJLPBEHEC.BELNNNLCFCL.Clear();
				for (int i = 0; i < pOAJLPBEHEC.JNNBANBJJLF.Count; i++)
				{
					pOAJLPBEHEC.JNNBANBJJLF.get_Item(i).LPBCBJKHPJJ = 0;
				}
				if (fix64.EADCAHOAADH(pOAJLPBEHEC.PEOKNHPKIKC, fix64.MEKONCAOKFG(0)))
				{
					pOAJLPBEHEC.FEACAPLPOLJ = false;
					callback?.Invoke();
					return false;
				}
				for (int j = pOAJLPBEHEC.JNNBANBJJLF.Count; j <= fix64.BJOMNPPFKNI(pOAJLPBEHEC.PEOKNHPKIKC); j++)
				{
					pOAJLPBEHEC.JNNBANBJJLF.Add(new AOEOBEJBLCF());
				}
				_003C_003E2__current = pOAJLPBEHEC.HANPDPBBJEI();
				_003C_003E1__state = 2;
				return true;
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

	private const int KKBKNLAMMLN = 1;

	private OHJHLHKNINP INEFBANLOMK;

	private CCNHLBBPHCM PKFBHGIBLAH;

	private HCEJBJJELAC DNIBPLFMOLF;

	private PJMCJFAEDFP NFONACBDMKK;

	private Dictionary<uint, int> GOGIDFFPGGE = new Dictionary<uint, int>();

	public List<uint> PDDOOPDDALL = new List<uint>();

	private PHDNKNBCDJM JPCDKDEOKMG;

	private int GANAFGHLGHF = -1;

	private int CEHFKKFKLJO = -1;

	private int JJJNOLEJPAI = -1;

	[CompilerGenerated]
	private bool MOJDEBLNOJG__BackingField;

	public List<AOEOBEJBLCF> JNNBANBJJLF = new List<AOEOBEJBLCF>();

	private HHGJMHKEKEK KMHLOHBCCGE = new HHGJMHKEKEK();

	private List<uint> NPMNKIOECMB = new List<uint>();

	private int MEEPOEPILKD;

	[CompilerGenerated]
	private Dictionary<uint, HHGJMHKEKEK> DCJNBOEDBFP__BackingField = new Dictionary<uint, HHGJMHKEKEK>();

	[AKKEFECJKHH]
	private Stopwatch DOLMOACKCPK = new Stopwatch();

	public bool FEACAPLPOLJ
	{
		[CompilerGenerated]
		get
		{
			return MOJDEBLNOJG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MOJDEBLNOJG__BackingField = value;
		}
	}

	public fix64 PEOKNHPKIKC => JPCDKDEOKMG.PEOKNHPKIKC;

	public bool ELMHOFAELAA => JPCDKDEOKMG.LBHIOOGDMHL != null;

	public fix64 JGAHHLEDMDA => PEOKNHPKIKC;

	public NCNLJOAEJGK JBMIENNAJBM => JPCDKDEOKMG.OGCNGGFPIIO;

	public Dictionary<uint, HHGJMHKEKEK> BELNNNLCFCL
	{
		[CompilerGenerated]
		get
		{
			return DCJNBOEDBFP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DCJNBOEDBFP__BackingField = value;
		}
	}

	public POAJLPBEHEC()
	{
	}

	public void OFMLPKPJIEJ(IList<uint> JNPKKNPHAOK, fix64 DPMJPOOHALF)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, HHGJMHKEKEK> item in BELNNNLCFCL)
		{
			if (fix64.EADCAHOAADH(item.Value.FMHPFHDCEMH, DPMJPOOHALF))
			{
				JNPKKNPHAOK.Add(item.Key);
			}
		}
		if (!JNPKKNPHAOK.Contains(JPCDKDEOKMG.OGCNGGFPIIO.GPNEDNDNELJ))
		{
			JNPKKNPHAOK.Add(JPCDKDEOKMG.OGCNGGFPIIO.GPNEDNDNELJ);
		}
	}

	protected void KDDHKNKGMEJ(in CAGBHOOODGB BIIOHNPCMOE, EEOOCJKKFLF MLJAAIOBKGA)
	{
		INEFBANLOMK = MLJAAIOBKGA.DIIELFEDCEA<OHJHLHKNINP>(BIIOHNPCMOE.INEFBANLOMK);
		PKFBHGIBLAH = MLJAAIOBKGA.DIIELFEDCEA<CCNHLBBPHCM>(BIIOHNPCMOE.PKFBHGIBLAH);
		DNIBPLFMOLF = MLJAAIOBKGA.DIIELFEDCEA<HCEJBJJELAC>(BIIOHNPCMOE.DNIBPLFMOLF);
		NFONACBDMKK = MLJAAIOBKGA.DIIELFEDCEA<PJMCJFAEDFP>(BIIOHNPCMOE.NFONACBDMKK);
		Dictionary<uint, int> gOGIDFFPGGE = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, int>, uint, int>(BIIOHNPCMOE.GOGIDFFPGGE);
		GOGIDFFPGGE = gOGIDFFPGGE;
		List<uint> pDDOOPDDALL = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(BIIOHNPCMOE.PDDOOPDDALL);
		PDDOOPDDALL = pDDOOPDDALL;
		GANAFGHLGHF = BIIOHNPCMOE.GANAFGHLGHF;
		CEHFKKFKLJO = BIIOHNPCMOE.CEHFKKFKLJO;
		JJJNOLEJPAI = BIIOHNPCMOE.JJJNOLEJPAI;
		FEACAPLPOLJ = BIIOHNPCMOE.FEACAPLPOLJ;
		List<AOEOBEJBLCF> jNNBANBJJLF = MLJAAIOBKGA.HMAHCAJJIFG<List<AOEOBEJBLCF>, AOEOBEJBLCF>(BIIOHNPCMOE.JNNBANBJJLF);
		JNNBANBJJLF = jNNBANBJJLF;
		KMHLOHBCCGE = MLJAAIOBKGA.DIIELFEDCEA<HHGJMHKEKEK>(BIIOHNPCMOE.KMHLOHBCCGE);
		List<uint> nPMNKIOECMB = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(BIIOHNPCMOE.NPMNKIOECMB);
		NPMNKIOECMB = nPMNKIOECMB;
		MEEPOEPILKD = BIIOHNPCMOE.MEEPOEPILKD;
		Dictionary<uint, HHGJMHKEKEK> iMBDBDFDNLH = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, HHGJMHKEKEK>, uint, HHGJMHKEKEK>(BIIOHNPCMOE.BELNNNLCFCL);
		BELNNNLCFCL = iMBDBDFDNLH;
	}

	private void IAHFIDDJOAH(HHGJMHKEKEK NMMILDIJDLE, int CLJAGNNBCDP)
	{
		foreach (uint item in NPMNKIOECMB)
		{
			if (JPCDAPGPDBK(NMMILDIJDLE, item, CLJAGNNBCDP) && !GOGIDFFPGGE.ContainsKey(item))
			{
				GOGIDFFPGGE.Add(item, CLJAGNNBCDP);
			}
		}
		if (CLJAGNNBCDP != 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item2 in GOGIDFFPGGE)
		{
			NPMNKIOECMB.Remove(item2.Key);
		}
	}

	private void PEFPIKNIMCM()
	{
		NPMNKIOECMB.Clear();
		GOGIDFFPGGE.Clear();
		PDDOOPDDALL.Clear();
		int num = CGEMHMDNGBH.ECFJNJHLJDG(0, fix64.BJOMNPPFKNI(PEOKNHPKIKC));
		NCNLJOAEJGK oGCNGGFPIIO = JPCDKDEOKMG.OGCNGGFPIIO;
		ushort num2 = (ushort)CGEMHMDNGBH.ECFJNJHLJDG(oGCNGGFPIIO.HMAFMFPMMAA - num, NFONACBDMKK.OCOKJBLDFFD);
		ushort num3 = (ushort)CGEMHMDNGBH.OLCCKIFEKOG(oGCNGGFPIIO.HMAFMFPMMAA + num, NFONACBDMKK.KCEBGBAJOJJ);
		ushort num4 = (ushort)CGEMHMDNGBH.ECFJNJHLJDG(oGCNGGFPIIO.PDJKLHDPGMC - num, NFONACBDMKK.BEMNKOPKJAG);
		ushort num5 = (ushort)CGEMHMDNGBH.OLCCKIFEKOG(oGCNGGFPIIO.PDJKLHDPGMC + num, NFONACBDMKK.AFLNLPINBHC);
		for (ushort num6 = num2; num6 <= num3; num6++)
		{
			for (ushort num7 = num4; num7 <= num5; num7++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = NFONACBDMKK.KOABAJHAPNJ(num6, num7);
				if (nCNLJOAEJGK != null && !nCNLJOAEJGK.PPOPJHJABOH && (!DNIBPLFMOLF.PNHJJGEINKO(nCNLJOAEJGK.GPNEDNDNELJ, out var PDDNCBMGJHJ) || (PDDNCBMGJHJ.MJKKDIJGFNA & JPCDKDEOKMG.MJKKDIJGFNA) != 0))
				{
					if ((!JPCDKDEOKMG.HOEKEBDLMBA && PKFBHGIBLAH.LMGDJNALIML(nCNLJOAEJGK.GPNEDNDNELJ, FEIGEFKHBMM.GIDOKNDIBFL(JPCDKDEOKMG.HPMLIOLJFFH))) || (INEFBANLOMK != null && INEFBANLOMK.FFMEKDMOGKK(nCNLJOAEJGK.GPNEDNDNELJ)))
					{
						if (fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG(OEOECJDKKGM.MKPBIDFIDEH(num6, num7, oGCNGGFPIIO.HMAFMFPMMAA, oGCNGGFPIIO.PDJKLHDPGMC)), JGAHHLEDMDA))
						{
							PDDOOPDDALL.Add(nCNLJOAEJGK.GPNEDNDNELJ);
						}
					}
					else
					{
						NPMNKIOECMB.Add(nCNLJOAEJGK.GPNEDNDNELJ);
					}
				}
			}
		}
		MEEPOEPILKD = NPMNKIOECMB.Count;
		KMHLOHBCCGE.BEPDNMEENHG(null, oGCNGGFPIIO, fix64.MEKONCAOKFG(0), fix64.MEKONCAOKFG(0));
	}

	private void PEIIHHEHLEM()
	{
		if ((JPCDKDEOKMG.ILAIDCFCGCI & PJEKEGFHHOC.eNotHighLand) == 0 || JPCDKDEOKMG.OGCNGGFPIIO.BEKHOLNEJPB)
		{
			return;
		}
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		list.Clear();
		list.AddRange(BELNNNLCFCL.Keys);
		foreach (uint item in list)
		{
			if (NFONACBDMKK.EFNOKNLJFLE(item).BEKHOLNEJPB)
			{
				BELNNNLCFCL.Remove(item);
			}
		}
	}

	private void LBBFEDFAIMC(KKKHLGEPPEJ PGOMGCJDPLJ)
	{
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		list.Clear();
		list.AddRange(BELNNNLCFCL.Keys);
		foreach (uint item in list)
		{
			NCNLJOAEJGK jCMPGFFGENB = NFONACBDMKK.EFNOKNLJFLE(item);
			if (OEOECJDKKGM.OGFDACPGMLG(DNIBPLFMOLF, jCMPGFFGENB, PGOMGCJDPLJ))
			{
				BELNNNLCFCL.Remove(item);
			}
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<CAGBHOOODGB>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	private HHGJMHKEKEK GOCDADCPHMG(AOEOBEJBLCF PPGBBNHFLHI, HHGJMHKEKEK NMMILDIJDLE, NCNLJOAEJGK AGHEHNKDHKH, fix64 FMHPFHDCEMH, fix64 PMFKFOGCPOK)
	{
		if (PPGBBNHFLHI.CJGGMGEDAPJ.Count <= PPGBBNHFLHI.LPBCBJKHPJJ)
		{
			PPGBBNHFLHI.CJGGMGEDAPJ.Add(new HHGJMHKEKEK());
		}
		HHGJMHKEKEK hHGJMHKEKEK = PPGBBNHFLHI.CJGGMGEDAPJ.get_Item(PPGBBNHFLHI.LPBCBJKHPJJ);
		hHGJMHKEKEK.BEPDNMEENHG(NMMILDIJDLE, AGHEHNKDHKH, FMHPFHDCEMH, PMFKFOGCPOK);
		PPGBBNHFLHI.LPBCBJKHPJJ++;
		return hHGJMHKEKEK;
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		DNIBPLFMOLF = null;
		NFONACBDMKK = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, int>, uint, int>(GOGIDFFPGGE);
		GOGIDFFPGGE = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(PDDOOPDDALL);
		PDDOOPDDALL = null;
		GANAFGHLGHF = 0;
		CEHFKKFKLJO = 0;
		JJJNOLEJPAI = 0;
		FEACAPLPOLJ = false;
		HNHBCCDGDDP.CNCPCIANMPM<List<AOEOBEJBLCF>, AOEOBEJBLCF>(JNNBANBJJLF);
		JNNBANBJJLF = null;
		HNHBCCDGDDP.OHBIFCKAMBO(KMHLOHBCCGE);
		KMHLOHBCCGE = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(NPMNKIOECMB);
		NPMNKIOECMB = null;
		MEEPOEPILKD = 0;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, HHGJMHKEKEK>, uint, HHGJMHKEKEK>(BELNNNLCFCL);
		BELNNNLCFCL = null;
	}

	public void OALGMGBINGB()
	{
		FEACAPLPOLJ = false;
		JPCDKDEOKMG = default;
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, NELFFJOIBLI(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	private bool JPCDAPGPDBK(HHGJMHKEKEK NMMILDIJDLE, uint KNFCPOGJHGF, int CLJAGNNBCDP)
	{
		if (JPCDKDEOKMG.OGCNGGFPIIO.GPNEDNDNELJ == KNFCPOGJHGF)
		{
			return false;
		}
		NCNLJOAEJGK nCNLJOAEJGK = NFONACBDMKK.EFNOKNLJFLE(KNFCPOGJHGF);
		if (nCNLJOAEJGK == null || nCNLJOAEJGK.PPOPJHJABOH)
		{
			return false;
		}
		fix64 mDLJCPCEJCM = NMMILDIJDLE.FMHPFHDCEMH;
		fix64 fix65 = NMMILDIJDLE.PMFKFOGCPOK;
		mDLJCPCEJCM = fix64.PFGINIDOEPH(mDLJCPCEJCM, fix64.MEKONCAOKFG(OEOECJDKKGM.MKPBIDFIDEH(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, NMMILDIJDLE.JCMPGFFGENB.HMAFMFPMMAA, NMMILDIJDLE.JCMPGFFGENB.PDJKLHDPGMC)));
		if (fix64.FNCJFNAMCBH(mDLJCPCEJCM, JGAHHLEDMDA))
		{
			return false;
		}
		AOEOBEJBLCF pPGBBNHFLHI = JNNBANBJJLF.get_Item(CLJAGNNBCDP);
		bool flag = BELNNNLCFCL.TryGetValue(KNFCPOGJHGF, out var value);
		if (flag && fix64.EMJMCILLGIE(fix64.PFGINIDOEPH(mDLJCPCEJCM, fix65), fix64.PFGINIDOEPH(value.FMHPFHDCEMH, value.PMFKFOGCPOK)))
		{
			if (fix64.GJFPPBMKEJA(mDLJCPCEJCM, value.FMHPFHDCEMH) && PJPAPMHGELF(NMMILDIJDLE.JCMPGFFGENB, nCNLJOAEJGK, out var FMHPFHDCEMH, out var PMFKFOGCPOK))
			{
				mDLJCPCEJCM = fix64.PFGINIDOEPH(mDLJCPCEJCM, FMHPFHDCEMH);
				fix65 = fix64.PFGINIDOEPH(fix65, PMFKFOGCPOK);
				BELNNNLCFCL.set_Item(nCNLJOAEJGK.GPNEDNDNELJ, GOCDADCPHMG(pPGBBNHFLHI, NMMILDIJDLE, nCNLJOAEJGK, mDLJCPCEJCM, fix65));
			}
			return false;
		}
		if (!PJPAPMHGELF(NMMILDIJDLE.JCMPGFFGENB, nCNLJOAEJGK, out var FMHPFHDCEMH2, out var PMFKFOGCPOK2))
		{
			return false;
		}
		mDLJCPCEJCM = fix64.PFGINIDOEPH(mDLJCPCEJCM, FMHPFHDCEMH2);
		fix65 = fix64.PFGINIDOEPH(fix65, PMFKFOGCPOK2);
		if (fix64.FNCJFNAMCBH(mDLJCPCEJCM, JGAHHLEDMDA))
		{
			return false;
		}
		if (flag && fix64.EMJMCILLGIE(fix64.PFGINIDOEPH(mDLJCPCEJCM, fix65), fix64.PFGINIDOEPH(value.FMHPFHDCEMH, value.PMFKFOGCPOK)))
		{
			if (fix64.GJFPPBMKEJA(mDLJCPCEJCM, value.FMHPFHDCEMH))
			{
				BELNNNLCFCL.set_Item(nCNLJOAEJGK.GPNEDNDNELJ, GOCDADCPHMG(pPGBBNHFLHI, NMMILDIJDLE, nCNLJOAEJGK, mDLJCPCEJCM, fix65));
			}
			return false;
		}
		HHGJMHKEKEK value2 = GOCDADCPHMG(pPGBBNHFLHI, NMMILDIJDLE, nCNLJOAEJGK, mDLJCPCEJCM, fix65);
		if (flag)
		{
			BELNNNLCFCL.set_Item(nCNLJOAEJGK.GPNEDNDNELJ, value2);
		}
		else
		{
			BELNNNLCFCL.Add(nCNLJOAEJGK.GPNEDNDNELJ, value2);
		}
		return true;
	}

	public bool PJLHPPADOPP(uint IHCHOJFOAAJ)
	{
		return BELNNNLCFCL.ContainsKey(IHCHOJFOAAJ);
	}

	public void KAADKPBLKAM(PHDNKNBCDJM HIKFOFOOKDP)
	{
		if (FEACAPLPOLJ)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"{HIKFOFOOKDP.GGCNAAFDMME} 检测一个执行中的寻路计算！！！");
		}
		if (JPCDKDEOKMG.Equals(HIKFOFOOKDP) && GANAFGHLGHF == PKFBHGIBLAH.IAFJDOGNNLM && CEHFKKFKLJO == NFONACBDMKK.IAFJDOGNNLM && JJJNOLEJPAI == DNIBPLFMOLF.IAFJDOGNNLM)
		{
			return;
		}
		JPCDKDEOKMG = HIKFOFOOKDP;
		GANAFGHLGHF = PKFBHGIBLAH.IAFJDOGNNLM;
		CEHFKKFKLJO = NFONACBDMKK.IAFJDOGNNLM;
		JJJNOLEJPAI = DNIBPLFMOLF.IAFJDOGNNLM;
		BELNNNLCFCL.Clear();
		for (int i = 0; i < JNNBANBJJLF.Count; i++)
		{
			JNNBANBJJLF.get_Item(i).LPBCBJKHPJJ = 0;
		}
		if (fix64.EADCAHOAADH(PEOKNHPKIKC, fix64.MEKONCAOKFG(0)))
		{
			PEFPIKNIMCM();
			return;
		}
		FEACAPLPOLJ = true;
		for (int j = JNNBANBJJLF.Count; j <= fix64.BJOMNPPFKNI(PEOKNHPKIKC); j++)
		{
			JNNBANBJJLF.Add(new AOEOBEJBLCF());
		}
		IAHFIDDJOAH();
		LBBFEDFAIMC(HIKFOFOOKDP.JJFJOECBHPM);
		PEIIHHEHLEM();
		FEACAPLPOLJ = false;
	}

	[IteratorStateMachine(typeof(AKNPKADKKJI))]
	private IEnumerator HANPDPBBJEI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AKNPKADKKJI(0)
		{
			_003C_003E4__this = this
		};
	}

	public CAGBHOOODGB NELFFJOIBLI(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new CAGBHOOODGB
		{
			INEFBANLOMK = MLJAAIOBKGA.DCNPFJFDNCK(INEFBANLOMK),
			PKFBHGIBLAH = MLJAAIOBKGA.DCNPFJFDNCK(PKFBHGIBLAH),
			DNIBPLFMOLF = MLJAAIOBKGA.DCNPFJFDNCK(DNIBPLFMOLF),
			NFONACBDMKK = MLJAAIOBKGA.DCNPFJFDNCK(NFONACBDMKK),
			GOGIDFFPGGE = MLJAAIOBKGA.LCFLIKEAFNJ(GOGIDFFPGGE),
			PDDOOPDDALL = MLJAAIOBKGA.JFMHLCOKBOA(PDDOOPDDALL),
			GANAFGHLGHF = GANAFGHLGHF,
			CEHFKKFKLJO = CEHFKKFKLJO,
			JJJNOLEJPAI = JJJNOLEJPAI,
			FEACAPLPOLJ = FEACAPLPOLJ,
			JNNBANBJJLF = MLJAAIOBKGA.JFMHLCOKBOA(JNNBANBJJLF),
			KMHLOHBCCGE = MLJAAIOBKGA.DCNPFJFDNCK(KMHLOHBCCGE),
			NPMNKIOECMB = MLJAAIOBKGA.JFMHLCOKBOA(NPMNKIOECMB),
			MEEPOEPILKD = MEEPOEPILKD,
			BELNNNLCFCL = MLJAAIOBKGA.LCFLIKEAFNJ(BELNNNLCFCL)
		};
	}

	private void IAHFIDDJOAH()
	{
		PEFPIKNIMCM();
		int i = 0;
		IAHFIDDJOAH(KMHLOHBCCGE, i);
		AOEOBEJBLCF aOEOBEJBLCF = JNNBANBJJLF.get_Item(i++);
		for (; fix64.EADCAHOAADH(fix64.MEKONCAOKFG(i), PEOKNHPKIKC); i++)
		{
			for (int j = 0; j < aOEOBEJBLCF.LPBCBJKHPJJ; j++)
			{
				IAHFIDDJOAH(aOEOBEJBLCF.CJGGMGEDAPJ.get_Item(j), i);
			}
			aOEOBEJBLCF = JNNBANBJJLF.get_Item(i);
			if (MEEPOEPILKD == GOGIDFFPGGE.Count)
			{
				break;
			}
		}
	}

	public void JOFMBOLFMAG(IList<uint> JNPKKNPHAOK)
	{
		OFMLPKPJIEJ(JNPKKNPHAOK, PEOKNHPKIKC);
	}

	private bool PJPAPMHGELF(NCNLJOAEJGK JAPHEFGPPJP, NCNLJOAEJGK AGHEHNKDHKH, out fix64 FMHPFHDCEMH, out fix64 PMFKFOGCPOK)
	{
		return OEOECJDKKGM.LFNNAHNIDJI(JAPHEFGPPJP, AGHEHNKDHKH, JPCDKDEOKMG, NFONACBDMKK, PKFBHGIBLAH, INEFBANLOMK, DNIBPLFMOLF, out FMHPFHDCEMH, out PMFKFOGCPOK, KHHCHMDKBJC: false, JDCHLECILDJ: false, JPCDKDEOKMG.OGCNGGFPIIO.BEKHOLNEJPB);
	}

	[IteratorStateMachine(typeof(COKGDIAPEIJ))]
	public IEnumerator MGNHCGLNFEK(PHDNKNBCDJM HIKFOFOOKDP, Action JJKNCOLEFOO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new COKGDIAPEIJ(0)
		{
			_003C_003E4__this = this,
			moveParams = HIKFOFOOKDP,
			callback = JJKNCOLEFOO
		};
	}

	public POAJLPBEHEC(PJMCJFAEDFP MCFCFONAKIL, OHJHLHKNINP OJKFMPJFNOO, CCNHLBBPHCM DBIAIFGFHBD, HCEJBJJELAC IODBNOAGLBD)
	{
		INEFBANLOMK = OJKFMPJFNOO;
		NFONACBDMKK = MCFCFONAKIL;
		PKFBHGIBLAH = DBIAIFGFHBD;
		DNIBPLFMOLF = IODBNOAGLBD;
	}

	public bool AJNLBAPOCCC(uint IHCHOJFOAAJ, ref LOFFNBDMICK LAMKPHALNFA)
	{
		if (LAMKPHALNFA == null || !PJLHPPADOPP(IHCHOJFOAAJ))
		{
			return false;
		}
		BELNNNLCFCL.get_Item(IHCHOJFOAAJ).AJNLBAPOCCC(ref LAMKPHALNFA, PEOKNHPKIKC);
		return true;
	}
}
