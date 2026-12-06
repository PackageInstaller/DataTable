using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class MNNJGFGPHPK : global::MMAJNENNFBA<MNNJGFGPHPK>, ACBEAAFHCDL
{
	private sealed class GLIOFMHDPAN : global::JMOPPNCAMMC<BACMKIGPCMD>
	{
		private readonly HKKDEAABFDK AFIFFIHBMCI;

		private BACMKIGPCMD KLOGPOEBPNN;

		private float AMBHKNMEEOP;

		public Action<GLIOFMHDPAN> PPJGCJHKKLF;

		public Action<GLIOFMHDPAN, byte[]> LGKJJODMIKG;

		public Action<GLIOFMHDPAN, string> AMJAHIMGEHF;

		public Action<GLIOFMHDPAN, uint, int> EIMNMLFAINH;

		public BACMKIGPCMD LKENPCMGGMN => KLOGPOEBPNN;

		public float IMEJIFAKFHK => AMBHKNMEEOP;

		public void NPDMGKJOMDO()
		{
			AFIFFIHBMCI.BKMAEFCMMJP += CPIDMBKFGEB;
			AFIFFIHBMCI.LHANIHCOFEB += HNPCAGFBFOC;
			AFIFFIHBMCI.OBOBMPGDMHN += GEGFNEOAAMD;
		}

		public void GGMBBFPLMHH()
		{
			AFIFFIHBMCI.Reset();
			KLOGPOEBPNN = null;
			AMBHKNMEEOP = 0f;
		}

		private void GEGFNEOAAMD(object KLEKEKBHFIK, MPPFCMCKEIN ILCDDLDDHCM)
		{
			AMBHKNMEEOP = 0f;
			EIMNMLFAINH?.Invoke(this, ILCDDLDDHCM.KIHBECLLEMO, ILCDDLDDHCM.FBJFCGMJFHK);
		}

		private void CPIDMBKFGEB(object KLEKEKBHFIK, MFFNEKLJLGA ILCDDLDDHCM)
		{
			AFIFFIHBMCI.Reset();
			KLOGPOEBPNN.OFCHBADIANN = BAIPMIPGKME.Done;
			if (LGKJJODMIKG != null)
			{
				LGKJJODMIKG(this, ILCDDLDDHCM.NLALIOIGHMO());
			}
			KLOGPOEBPNN.JKPOJKJHLAM = true;
		}

		public void KDJGOAOGOLM()
		{
			GGMBBFPLMHH();
			AFIFFIHBMCI.BKMAEFCMMJP -= CPIDMBKFGEB;
			AFIFFIHBMCI.LHANIHCOFEB -= HNPCAGFBFOC;
			AFIFFIHBMCI.OBOBMPGDMHN -= GEGFNEOAAMD;
		}

		public GCDOLADALPJ Start(BACMKIGPCMD CALAGKJPPDG)
		{
			if (CALAGKJPPDG == null)
			{
				throw new Exception("Task is invalid.");
			}
			KLOGPOEBPNN = CALAGKJPPDG;
			KLOGPOEBPNN.OFCHBADIANN = BAIPMIPGKME.Doing;
			if (PPJGCJHKKLF != null)
			{
				PPJGCJHKKLF(this);
			}
			byte[] array = KLOGPOEBPNN.CNAFKBDHPAI();
			if (array == null)
			{
				AFIFFIHBMCI.KNENHEMPCIB(KLOGPOEBPNN.JFKMFDBMPPB, KLOGPOEBPNN.CEGOMBCLFEM);
			}
			else
			{
				AFIFFIHBMCI.KNENHEMPCIB(KLOGPOEBPNN.JFKMFDBMPPB, array, KLOGPOEBPNN.CEGOMBCLFEM);
			}
			AMBHKNMEEOP = 0f;
			return GCDOLADALPJ.CanResume;
		}

		private void HNPCAGFBFOC(object KLEKEKBHFIK, DCFJHOKFGGF ILCDDLDDHCM)
		{
			AFIFFIHBMCI.Reset();
			KLOGPOEBPNN.OFCHBADIANN = BAIPMIPGKME.Error;
			if (AMJAHIMGEHF != null)
			{
				AMJAHIMGEHF(this, ILCDDLDDHCM.HLJNMHALGDL);
			}
			KLOGPOEBPNN.JKPOJKJHLAM = true;
		}

		public GLIOFMHDPAN(HKKDEAABFDK GGOLINFGBGN)
		{
			if (GGOLINFGBGN == null)
			{
				throw new Exception("Web request agent helper is invalid.");
			}
			AFIFFIHBMCI = GGOLINFGBGN;
			KLOGPOEBPNN = null;
			AMBHKNMEEOP = 0f;
			PPJGCJHKKLF = null;
			LGKJJODMIKG = null;
			AMJAHIMGEHF = null;
		}

		public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
		{
			if (KLOGPOEBPNN.OFCHBADIANN == BAIPMIPGKME.Doing)
			{
				AMBHKNMEEOP += AANEOANGHGB;
				if (AMBHKNMEEOP >= KLOGPOEBPNN.EGGNJHAPOBA)
				{
					DCFJHOKFGGF dCFJHOKFGGF = DCFJHOKFGGF.CPHAJOBJLKL("Timeout");
					HNPCAGFBFOC(this, dCFJHOKFGGF);
					global::CBJBMMNFNCJ<DCFJHOKFGGF>.ReleaseGlobal(dCFJHOKFGGF);
				}
			}
		}
	}

	private sealed class BACMKIGPCMD : AANOKGAHDPC
	{
		private static int KBFLFMFOJDA;

		private BAIPMIPGKME GKDNDEJBHCE;

		private string DBPNFGDHLGJ;

		private byte[] EBKKGAELPNG;

		private float DMPFIDGLKLD;

		public BAIPMIPGKME OFCHBADIANN
		{
			get
			{
				return GKDNDEJBHCE;
			}
			set
			{
				GKDNDEJBHCE = value;
			}
		}

		public unsafe string JFKMFDBMPPB
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(ushort*)(nint)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		public float EGGNJHAPOBA => DMPFIDGLKLD;

		public unsafe override string CBKAMNBKFLA
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(ushort*)(nint)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override void Clear()
		{
			base.Clear();
			GKDNDEJBHCE = BAIPMIPGKME.Todo;
			DBPNFGDHLGJ = null;
			EBKKGAELPNG = null;
			DMPFIDGLKLD = 0f;
		}

		public BACMKIGPCMD()
		{
			GKDNDEJBHCE = BAIPMIPGKME.Todo;
			DBPNFGDHLGJ = null;
			EBKKGAELPNG = null;
			DMPFIDGLKLD = 0f;
		}

		public byte[] CNAFKBDHPAI()
		{
			return EBKKGAELPNG;
		}

		public static BACMKIGPCMD CPHAJOBJLKL(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA, int OFEAMDIDEMG, float INPHPHODBMF, object LCHDHKPOFMB)
		{
			BACMKIGPCMD bACMKIGPCMD = global::CBJBMMNFNCJ<BACMKIGPCMD>.BPNNBLKPKGL();
			bACMKIGPCMD.NPDMGKJOMDO(++KBFLFMFOJDA, LCHEENAAGGA, OFEAMDIDEMG, LCHDHKPOFMB);
			bACMKIGPCMD.DBPNFGDHLGJ = JMOINLNKJOK;
			bACMKIGPCMD.EBKKGAELPNG = MMJFFFDOFFC;
			bACMKIGPCMD.DMPFIDGLKLD = INPHPHODBMF;
			return bACMKIGPCMD;
		}
	}

	private enum BAIPMIPGKME : byte
	{
		Todo,
		Doing,
		Done,
		Error
	}

	private readonly global::FHEBPJKPDNP<BACMKIGPCMD> KBCHMPNNCGD;

	private float DMPFIDGLKLD;

	private EventHandler<AFKOHANFLDJ> BHNICNFEIGL;

	private EventHandler<CNNEIADNGKN> KHHPCFMBPEL;

	private EventHandler<EGHPGMEADBO> BLFKCBJIPNH;

	private EventHandler<IJFCMINCCBP> IGCGFGMHEEB;

	public int CCHACPDJAHA => KBCHMPNNCGD.CCHACPDJAHA;

	public int NEBELKGMPEN => KBCHMPNNCGD.NEBELKGMPEN;

	public int CNJBKOHPDLE => KBCHMPNNCGD.CNJBKOHPDLE;

	public int EDJCOFCECBL => KBCHMPNNCGD.EDJCOFCECBL;

	public float EGGNJHAPOBA
	{
		get
		{
			return DMPFIDGLKLD;
		}
		set
		{
			DMPFIDGLKLD = value;
		}
	}

	public event EventHandler<AFKOHANFLDJ> ICMHIIHNHBM
	{
		add
		{
			BHNICNFEIGL = (EventHandler<AFKOHANFLDJ>)Delegate.Combine(BHNICNFEIGL, value);
		}
		remove
		{
			BHNICNFEIGL = (EventHandler<AFKOHANFLDJ>)Delegate.Remove(BHNICNFEIGL, value);
		}
	}

	public event EventHandler<CNNEIADNGKN> BIIAAFGOPAA
	{
		add
		{
			KHHPCFMBPEL = (EventHandler<CNNEIADNGKN>)Delegate.Combine(KHHPCFMBPEL, value);
		}
		remove
		{
			KHHPCFMBPEL = (EventHandler<CNNEIADNGKN>)Delegate.Remove(KHHPCFMBPEL, value);
		}
	}

	public event EventHandler<EGHPGMEADBO> DNIDCIOMFAL
	{
		add
		{
			BLFKCBJIPNH = (EventHandler<EGHPGMEADBO>)Delegate.Combine(BLFKCBJIPNH, value);
		}
		remove
		{
			BLFKCBJIPNH = (EventHandler<EGHPGMEADBO>)Delegate.Remove(BLFKCBJIPNH, value);
		}
	}

	public event EventHandler<IJFCMINCCBP> BEHIFLHGNPC
	{
		add
		{
			IGCGFGMHEEB = (EventHandler<IJFCMINCCBP>)Delegate.Combine(IGCGFGMHEEB, value);
		}
		remove
		{
			IGCGFGMHEEB = (EventHandler<IJFCMINCCBP>)Delegate.Remove(IGCGFGMHEEB, value);
		}
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, LCHEENAAGGA, OFEAMDIDEMG, null);
	}

	internal void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		KBCHMPNNCGD.Update(LPEDLCHNPJK, AANEOANGHGB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, 0, LCHDHKPOFMB);
	}

	public AEMBFNBBPAN[] DKKJPLMHLNJ()
	{
		return KBCHMPNNCGD.EHLEFKCKCFL();
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, OFEAMDIDEMG, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, LCHEENAAGGA, 0, null);
	}

	private void OCECFJJMMNL(GLIOFMHDPAN KLEKEKBHFIK, string MMIMCGDGAMJ)
	{
		if (BLFKCBJIPNH != null)
		{
			EGHPGMEADBO eGHPGMEADBO = EGHPGMEADBO.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.JFKMFDBMPPB, MMIMCGDGAMJ, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			BLFKCBJIPNH(this, eGHPGMEADBO);
			global::CBJBMMNFNCJ<EGHPGMEADBO>.ReleaseGlobal(eGHPGMEADBO);
		}
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		KDJGOAOGOLM();
	}

	private void GMHCIHNMNIB(GLIOFMHDPAN KLEKEKBHFIK, uint CJKIMHCCNEJ, int FMIFGLEMNOL)
	{
		if (IGCGFGMHEEB != null)
		{
			IJFCMINCCBP iJFCMINCCBP = IJFCMINCCBP.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.JFKMFDBMPPB, CJKIMHCCNEJ, FMIFGLEMNOL, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			IGCGFGMHEEB(this, iJFCMINCCBP);
			global::CBJBMMNFNCJ<IJFCMINCCBP>.ReleaseGlobal(iJFCMINCCBP);
		}
	}

	public AEMBFNBBPAN JGJBLKEFAMK(int NGKNEEBMAAD)
	{
		return KBCHMPNNCGD.LOPKELKDMIC(NGKNEEBMAAD);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		if (string.IsNullOrEmpty(JMOINLNKJOK))
		{
			throw new Exception("Web request uri is invalid.");
		}
		if (CCHACPDJAHA <= 0)
		{
			throw new Exception("You must add web request agent first.");
		}
		BACMKIGPCMD bACMKIGPCMD = BACMKIGPCMD.CPHAJOBJLKL(JMOINLNKJOK, MMJFFFDOFFC, LCHEENAAGGA, OFEAMDIDEMG, DMPFIDGLKLD, LCHDHKPOFMB);
		KBCHMPNNCGD.HELKFDBANBP(bACMKIGPCMD);
		return bACMKIGPCMD.ADKKCCMNPCJ;
	}

	public void DKKJPLMHLNJ(List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		KBCHMPNNCGD.EHLEFKCKCFL(JNPKKNPHAOK);
	}

	public int MBBGGOCEFCB()
	{
		return KBCHMPNNCGD.PBDLLOJCFCK();
	}

	public MNNJGFGPHPK()
	{
		KBCHMPNNCGD = new global::FHEBPJKPDNP<BACMKIGPCMD>();
		DMPFIDGLKLD = 30f;
		BHNICNFEIGL = null;
		KHHPCFMBPEL = null;
		BLFKCBJIPNH = null;
		IGCGFGMHEEB = null;
	}

	private void ACAGNPBMBOM(GLIOFMHDPAN KLEKEKBHFIK, byte[] NKAPCIKDIIG)
	{
		if (KHHPCFMBPEL != null)
		{
			CNNEIADNGKN cNNEIADNGKN = CNNEIADNGKN.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.JFKMFDBMPPB, NKAPCIKDIIG, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			KHHPCFMBPEL(this, cNNEIADNGKN);
			global::CBJBMMNFNCJ<CNNEIADNGKN>.ReleaseGlobal(cNNEIADNGKN);
		}
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, LCHEENAAGGA, 0, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, 0, LCHDHKPOFMB);
	}

	public bool PLHFDFHLNMF(int NGKNEEBMAAD)
	{
		return KBCHMPNNCGD.BKBJEAIKDHC(NGKNEEBMAAD);
	}

	public void GJJIABNCKDK(HKKDEAABFDK GGOLINFGBGN)
	{
		GLIOFMHDPAN gLIOFMHDPAN = new GLIOFMHDPAN(GGOLINFGBGN);
		gLIOFMHDPAN.PPJGCJHKKLF = (Action<GLIOFMHDPAN>)Delegate.Combine(gLIOFMHDPAN.PPJGCJHKKLF, new Action<GLIOFMHDPAN>(BODJHDOFBBL));
		gLIOFMHDPAN.LGKJJODMIKG = (Action<GLIOFMHDPAN, byte[]>)Delegate.Combine(gLIOFMHDPAN.LGKJJODMIKG, new Action<GLIOFMHDPAN, byte[]>(ACAGNPBMBOM));
		gLIOFMHDPAN.AMJAHIMGEHF = (Action<GLIOFMHDPAN, string>)Delegate.Combine(gLIOFMHDPAN.AMJAHIMGEHF, new Action<GLIOFMHDPAN, string>(OCECFJJMMNL));
		gLIOFMHDPAN.EIMNMLFAINH = (Action<GLIOFMHDPAN, uint, int>)Delegate.Combine(gLIOFMHDPAN.EIMNMLFAINH, new Action<GLIOFMHDPAN, uint, int>(GMHCIHNMNIB));
		KBCHMPNNCGD.OPLAECLMDKP(gLIOFMHDPAN);
	}

	private void BODJHDOFBBL(GLIOFMHDPAN KLEKEKBHFIK)
	{
		if (BHNICNFEIGL != null)
		{
			AFKOHANFLDJ aFKOHANFLDJ = AFKOHANFLDJ.CPHAJOBJLKL(KLEKEKBHFIK.LKENPCMGGMN.ADKKCCMNPCJ, KLEKEKBHFIK.LKENPCMGGMN.JFKMFDBMPPB, KLEKEKBHFIK.LKENPCMGGMN.CEGOMBCLFEM);
			BHNICNFEIGL(this, aFKOHANFLDJ);
			global::CBJBMMNFNCJ<AFKOHANFLDJ>.ReleaseGlobal(aFKOHANFLDJ);
		}
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, LCHEENAAGGA, 0, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, OFEAMDIDEMG, null);
	}

	public AEMBFNBBPAN[] OCKNJOPOKGD(string LCHEENAAGGA)
	{
		return KBCHMPNNCGD.AHDIOGBBOHK(LCHEENAAGGA);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA, int OFEAMDIDEMG)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, LCHEENAAGGA, OFEAMDIDEMG, null);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, 0, null);
	}

	public void DKKJPLMHLNJ(string LCHEENAAGGA, List<AEMBFNBBPAN> JNPKKNPHAOK)
	{
		KBCHMPNNCGD.AHDIOGBBOHK(LCHEENAAGGA, JNPKKNPHAOK);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC, string LCHEENAAGGA, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, LCHEENAAGGA, 0, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, byte[] MMJFFFDOFFC)
	{
		return MNANNKNEGLP(JMOINLNKJOK, MMJFFFDOFFC, null, 0, null);
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		Update(Time.deltaTime, Time.unscaledDeltaTime);
	}

	internal void KDJGOAOGOLM()
	{
		KBCHMPNNCGD.KDJGOAOGOLM();
	}

	public int MFNEDKBNKAC(string LCHEENAAGGA)
	{
		return KBCHMPNNCGD.JDOKDMGBLAC(LCHEENAAGGA);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, null, OFEAMDIDEMG, LCHDHKPOFMB);
	}

	public int MNANNKNEGLP(string JMOINLNKJOK, string LCHEENAAGGA, int OFEAMDIDEMG, object LCHDHKPOFMB)
	{
		return MNANNKNEGLP(JMOINLNKJOK, null, LCHEENAAGGA, OFEAMDIDEMG, LCHDHKPOFMB);
	}
}
