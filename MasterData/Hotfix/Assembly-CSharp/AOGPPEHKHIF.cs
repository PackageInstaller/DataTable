using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;

public class AOGPPEHKHIF
{
	public const int NPDJGHMDJEF = 3;

	public uint BJHIGAPDGBP;

	public uint FKAJGHEDAHC;

	public uint CKAMNIGDBJH;

	public uint LMDNLBCMGBO;

	public uint HJAMBANEMFE;

	public uint MMLHFJHBGHG;

	public uint GHBJHGBHFGE;

	public int FGJNLDPGLHB;

	public int ODKBLGEPPDD;

	public AFNLIALJFKH CBJAMPFONMK;

	[CompilerGenerated]
	private EFHJODEABLN JOGELHBJIBP__BackingField;

	[CompilerGenerated]
	private HKOGKDLBHCO FPCHDHMCPGE__BackingField;

	[CompilerGenerated]
	private uint KBNAGAJMLEM__BackingField;

	public PCODPEIDJAH GOIGHHDIENL;

	public uint MGHHIKEPMBM;

	public bool FOPDLABIJEF;

	public GLHJJIHKCFG FOMGNDJKJIO;

	public LKMMKJBBGOL IDGDKDPFHBM;

	public EFHJODEABLN GOOJKACKHMK
	{
		[CompilerGenerated]
		get
		{
			return JOGELHBJIBP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOGELHBJIBP__BackingField = value;
		}
	}

	public HKOGKDLBHCO CAPOIBMIJAF
	{
		[CompilerGenerated]
		get
		{
			return FPCHDHMCPGE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FPCHDHMCPGE__BackingField = value;
		}
	}

	public uint BBJIGIOGIJH
	{
		[CompilerGenerated]
		get
		{
			return KBNAGAJMLEM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBNAGAJMLEM__BackingField = value;
		}
	}

	public bool BDFCKFKNCJN => MGHHIKEPMBM != 0;

	private void MNKLPJELGHC(uint LCNCFIPHIMH)
	{
		if (LCNCFIPHIMH == 0)
		{
			return;
		}
		KMNNAKMEPGJ dataById = LKPKEOCIFAI.MGADKEJCHOL.GetDataById(LCNCFIPHIMH, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById.FCFNFICPODI;
		uint num = ((repeatedField.Count > 0) ? repeatedField[0] : 0u);
		uint num2 = ((repeatedField.Count > 1) ? repeatedField[1] : 0u);
		string text = dataById.CNELBGOCMON;
		if (num != 0 || num2 != 0 || !string.IsNullOrEmpty(text))
		{
			CBJAMPFONMK = CBJAMPFONMK.Clone();
			if (num != 0)
			{
				CBJAMPFONMK.IACOPKOGMPA.Clear();
				CBJAMPFONMK.IACOPKOGMPA.Add(num);
			}
			if (num2 != 0)
			{
				CBJAMPFONMK.PINCLEFNGPK = num2;
			}
			if (!string.IsNullOrEmpty(text))
			{
				CBJAMPFONMK.JFGNMHNPJJB = text;
			}
		}
	}

	public void GFBIOAGGJKO(MEIPFEEBMBE KMGKMBGJOCK, NJEDNGHNLKB FFKIALMFGOP)
	{
		if (PABELFHAFMA.NGMCCKJNFLA(KMGKMBGJOCK, out var EMIODLNLOAI))
		{
			if (GOOJKACKHMK == null)
			{
				GOOJKACKHMK = new EFHJODEABLN();
			}
			if (GOOJKACKHMK.JDHPLLHFJOB == null)
			{
				GOOJKACKHMK.JDHPLLHFJOB = new RepeatedField<NJEDNGHNLKB>();
			}
			while (GOOJKACKHMK.JDHPLLHFJOB.Count <= EMIODLNLOAI)
			{
				GOOJKACKHMK.JDHPLLHFJOB.Add(new NJEDNGHNLKB());
			}
			NJEDNGHNLKB nJEDNGHNLKB = FFKIALMFGOP ?? new NJEDNGHNLKB();
			GOOJKACKHMK.JDHPLLHFJOB[EMIODLNLOAI] = nJEDNGHNLKB;
			CAPOIBMIJAF?.HHCCPINIOMA?.HILECNFGDIM(KMGKMBGJOCK, nJEDNGHNLKB.LPPNHNIELOA);
		}
	}

	public NJEDNGHNLKB PABGLILHIAN()
	{
		RepeatedField<NJEDNGHNLKB> repeatedField = FOMGNDJKJIO?.ACIDBBLGGGK;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return null;
		}
		ulong num = FOMGNDJKJIO.AEAECEAGPED;
		if (num != 0L)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i] != null && repeatedField[i].MEGFONCMLPG == num)
				{
					return repeatedField[i];
				}
			}
			LoggerHelper.Error($"[DarKovGun] CurWeaponUuid={num} 未在 Weapons 中命中，回退首把武器 gunId={BJHIGAPDGBP}");
		}
		return repeatedField[0];
	}

	public void AFKHHJDJPMI(IEnumerable<NJEDNGHNLKB> BIMGEECDFKM)
	{
		if (FOMGNDJKJIO == null || BIMGEECDFKM == null)
		{
			return;
		}
		RepeatedField<NJEDNGHNLKB> repeatedField = FOMGNDJKJIO.ACIDBBLGGGK;
		foreach (NJEDNGHNLKB item in BIMGEECDFKM)
		{
			if (item == null)
			{
				continue;
			}
			int num = -1;
			if (item.MEGFONCMLPG != 0L)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					if (repeatedField[i] != null && repeatedField[i].MEGFONCMLPG == item.MEGFONCMLPG)
					{
						num = i;
						break;
					}
				}
			}
			if (num >= 0)
			{
				repeatedField[num] = item;
			}
			else
			{
				repeatedField.Add(item);
			}
		}
	}

	public static uint GLBGLPMLFDM(uint BOHJCMEPBHO, uint CNBGJHOCGCP)
	{
		OOEDOMCFFAM oOEDOMCFFAM = HOMJKCMHFCE.IOBCAFADCGJ(BOHJCMEPBHO);
		if (oOEDOMCFFAM != null)
		{
			return oOEDOMCFFAM.DHHOFLAJEIH;
		}
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(CNBGJHOCGCP);
		if (pCODPEIDJAH == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.BLIPAEEMCPF(pCODPEIDJAH.DGPPOOEPCPP)?.DMNKAJIIKHO ?? 0;
	}

	public void PKBKGFGNFBL(GLHJJIHKCFG AHIMLLJCLLP)
	{
		if (AHIMLLJCLLP == null)
		{
			LoggerHelper.Error("[DarKovGun] SetData 传入 null");
			return;
		}
		BJHIGAPDGBP = AHIMLLJCLLP.BJHIGAPDGBP;
		FKAJGHEDAHC = BJHIGAPDGBP;
		CKAMNIGDBJH = AHIMLLJCLLP.GEHDGIPELJC;
		HJAMBANEMFE = AHIMLLJCLLP.HJAMBANEMFE;
		LMDNLBCMGBO = AHIMLLJCLLP.LMDNLBCMGBO;
		FOMGNDJKJIO = AHIMLLJCLLP;
		GOIGHHDIENL = HOMJKCMHFCE.JCJLGIDCOMG(FKAJGHEDAHC);
		IDGDKDPFHBM = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(FKAJGHEDAHC);
		MMLHFJHBGHG = GLBGLPMLFDM(LMDNLBCMGBO, FKAJGHEDAHC);
		BBJIGIOGIJH = Singleton<LOFJLNJOJHC>.Instance.GIBEMKIODHE(AHIMLLJCLLP.CNOHFKPNGPH);
		MGHHIKEPMBM = AHIMLLJCLLP.MGHHIKEPMBM;
		FOPDLABIJEF = AHIMLLJCLLP.DOEIPOANGPK == MMPNBIDKICL.Trial;
		GNGENFLFHJH(PABGLILHIAN(), FOMGNDJKJIO.PPBLDKLONID);
	}

	public uint BOPGMOADCOO()
	{
		if (FOMGNDJKJIO.GEHDGIPELJC != 0)
		{
			uint num = 0u;
			for (int i = 1; i <= FOMGNDJKJIO.GEHDGIPELJC; i++)
			{
				uint num2 = (uint)(FOMGNDJKJIO.BJHIGAPDGBP * 100 + i);
				OFILAKCDFLK dataById = LKPKEOCIFAI.DFIIBJCBHNH.GetDataById(num2);
				if (dataById != null && dataById.NOBCKOBEGNG != 0)
				{
					num = dataById.NOBCKOBEGNG;
				}
			}
			if (num != 0)
			{
				return num;
			}
		}
		return IDGDKDPFHBM.PAICNDDONKG;
	}

	public bool ACPHGFIIECM(ulong EBPECFDFKJL)
	{
		if (FOMGNDJKJIO == null || FOMGNDJKJIO.AEAECEAGPED == EBPECFDFKJL)
		{
			return false;
		}
		FOMGNDJKJIO.AEAECEAGPED = EBPECFDFKJL;
		GNGENFLFHJH(PABGLILHIAN(), FOMGNDJKJIO.PPBLDKLONID);
		return true;
	}

	public void GNGENFLFHJH(NJEDNGHNLKB NMLJBJBIFMG, RepeatedField<NJEDNGHNLKB> LGKFKGOODHI)
	{
		if (NMLJBJBIFMG == null)
		{
			return;
		}
		HEKAMPMHNIM hEKAMPMHNIM = NMLJBJBIFMG.PEHCALJNMGF;
		FGJNLDPGLHB = (int)(((float?)hEKAMPMHNIM?.FGJNLDPGLHB * FMKAKHAGAKA.KJAJPNBIDKD) ?? 0f);
		ODKBLGEPPDD = (int)(((float?)hEKAMPMHNIM?.ODKBLGEPPDD * FMKAKHAGAKA.KJAJPNBIDKD) ?? 0f);
		uint num = 0u;
		if (LKPKEOCIFAI.AAADHKPKHFM.GetDataById(NMLJBJBIFMG.LPPNHNIELOA) == null)
		{
			num = IDGDKDPFHBM.LAPDNOAAILM;
			LoggerHelper.Error($"[DarKovGun] 找不到 EsItem cfgId={NMLJBJBIFMG.LPPNHNIELOA} 走默认配置");
		}
		else
		{
			num = NMLJBJBIFMG.LPPNHNIELOA;
		}
		CBJAMPFONMK = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(num);
		if (CBJAMPFONMK == null)
		{
			LoggerHelper.Error($"[DarKovGun] 找不到 DarkovGunConfigData id={num}");
			return;
		}
		uint num2 = MHJIIPMGNOD.EKKGGPFIOBK(CBJAMPFONMK.BJHIGAPDGBP, FOMGNDJKJIO?.CMNLKANEFNO ?? 0);
		MNKLPJELGHC(num2);
		GHBJHGBHFGE = CBJAMPFONMK.BJHIGAPDGBP;
		GOOJKACKHMK = new EFHJODEABLN();
		EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA(GHBJHGBHFGE);
		if (eJNIMGOPKGL != null)
		{
			GOOJKACKHMK.HGMCBKNLAEM = new HGMCBKNLAEM(eJNIMGOPKGL.BJHIGAPDGBP, null, null, num2 != 0, num2);
		}
		GOOJKACKHMK.JDHPLLHFJOB = LGKFKGOODHI;
		CAPOIBMIJAF = HKOGKDLBHCO.CPHAJOBJLKL(FKAJGHEDAHC, CBJAMPFONMK, FOMGNDJKJIO.PHLPGAHHLCH, FOMGNDJKJIO.OKPIFHHGFAN, LGKFKGOODHI);
	}

	public uint JLBOABEIDLM()
	{
		if (FOMGNDJKJIO.GEHDGIPELJC != 0)
		{
			uint num = 0u;
			for (int i = 1; i <= FOMGNDJKJIO.GEHDGIPELJC; i++)
			{
				uint num2 = (uint)(FOMGNDJKJIO.BJHIGAPDGBP * 100 + i);
				OFILAKCDFLK dataById = LKPKEOCIFAI.DFIIBJCBHNH.GetDataById(num2);
				if (dataById != null && dataById.IFICJHIFNCH != 0)
				{
					num = dataById.IFICJHIFNCH;
				}
			}
			if (num != 0)
			{
				return num;
			}
		}
		return IDGDKDPFHBM.KNBHFLHNPHF;
	}

	public bool CKFLHHDEGKC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public AOGPPEHKHIF()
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
