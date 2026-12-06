using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class IPDHDEGMIPC : KJHCBGLKHPJ, IAOOPEPOJDO, KJKCOMAABEA
{
	public enum GLOGFBOLDGL
	{
		None,
		ShowIconAndCd,
		NotShowUseIcon,
		ShowAll
	}

	private static uint FFJDHOPBHAB;

	[CompilerGenerated]
	private uint ICEAHIIDAJF__BackingField;

	[CompilerGenerated]
	private BDMBBEEBBJP GNHCMGBLKCJ__BackingField;

	private int AGJFLBMADJA = -1;

	private bool GCKKNMIPLKB;

	private bool HIOKKHCMBOF;

	private uint NCKJEFLCKJB;

	private float CBJMBGJMGIC;

	private int EBIIFENCKDE;

	public uint LHLFAGFGPJG
	{
		[CompilerGenerated]
		get
		{
			return ICEAHIIDAJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICEAHIIDAJF__BackingField = value;
		}
	}

	public BDMBBEEBBJP MAOHHLJACDI
	{
		[CompilerGenerated]
		get
		{
			return GNHCMGBLKCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNHCMGBLKCJ__BackingField = value;
		}
	}

	public uint MLAKGGOKLHP()
	{
		return NCKJEFLCKJB;
	}

	public Sprite JFCBMLFGLAM()
	{
		if (KNOHAFAPDHF.EAAILGLBIIC(MAOHHLJACDI))
		{
			return APCFNMEIDEM.GAAKIGODILO("BtnDarkzone/Icon_Darkzone_Minigame");
		}
		return APCFNMEIDEM.GAAKIGODILO(MAOHHLJACDI.EECLMFDFDOC.IOJKEEMPOOA.LPMCEFCPOFN);
	}

	public void KIPHNMDNMFL()
	{
		if (GCKKNMIPLKB && NCKJEFLCKJB != 0 && !HIOKKHCMBOF)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000049u, this);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000050u, this);
		}
	}

	public void KHDONKCMHDL(bool KGLHBNLBMMA)
	{
		FCHGPGONDMM(KGLHBNLBMMA);
	}

	private void BPIBHGLKHHE(bool MOBMOGDPKIL)
	{
		if (MOBMOGDPKIL != HIOKKHCMBOF)
		{
			HIOKKHCMBOF = MOBMOGDPKIL;
			KIPHNMDNMFL();
		}
	}

	public float BKFLHOJEIKM()
	{
		return CBJMBGJMGIC;
	}

	private void GGIGJGFFMEG(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.StateChange:
		{
			int dCNCKLOKFJM = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			LPPAJJGAGKC(dCNCKLOKFJM);
			break;
		}
		case GNGCBBDALLC.Visible:
		{
			bool kGLHBNLBMMA = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			FCHGPGONDMM(kGLHBNLBMMA);
			break;
		}
		case GNGCBBDALLC.RefreshPickTimes:
		{
			uint iNBEPFFJIJG = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			FKLDFEAANNH(iNBEPFFJIJG);
			break;
		}
		case GNGCBBDALLC.SetPickCd:
			IDPPJAEDFKG(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.SetIsCovered:
			BPIBHGLKHHE(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		}
	}

	void IAOOPEPOJDO.PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GGIGJGFFMEG
		this.GGIGJGFFMEG(ref IPGDKGJKDNO);
	}

	public bool KDOJLCIGJEJ()
	{
		return MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.MEPIDPKEKLH > 0;
	}

	private void IDPPJAEDFKG(float DJDIEELCCBG)
	{
		CBJMBGJMGIC = DJDIEELCCBG;
	}

	public override void Init()
	{
	}

	public IPDHDEGMIPC()
	{
		LHLFAGFGPJG = FFJDHOPBHAB++;
	}

	private void AEJOHPBNAPP()
	{
		uint num = MAOHHLJACDI.EECLMFDFDOC.IOJKEEMPOOA?.IPHIGCPAMGO ?? 0;
		if (num != 0)
		{
			KNOHAFAPDHF.AKANNKFBMOI(num);
		}
	}

	public (int, int) IAJLNAIHPDC()
	{
		int num = MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.MEPIDPKEKLH;
		return (num - EBIIFENCKDE, num);
	}

	public IPDHDEGMIPC PIHKNKOGBBH(BDMBBEEBBJP CLIKMHMGOEF)
	{
		MAOHHLJACDI = CLIKMHMGOEF;
		return this;
	}

	public bool ECMAOKJHGOH()
	{
		return CBJMBGJMGIC > 0f;
	}

	private void LPPAJJGAGKC(int DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM != AGJFLBMADJA)
		{
			MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.NBCPOGFDLMM.TryGetValue((uint)DCNCKLOKFJM, out var value);
			MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.AFKIMPKFFBF.TryGetValue((uint)DCNCKLOKFJM, out var value2);
			MEIGKFFGNAO.KFDEAKDODAO.KPOBJBNKLJP(MAOHHLJACDI, value2 == 1);
			NCKJEFLCKJB = value;
			AGJFLBMADJA = DCNCKLOKFJM;
			KIPHNMDNMFL();
			AEJOHPBNAPP();
		}
	}

	public (int, int) CMGLPEBHCHE()
	{
		int[] array = MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.DGOEGEPCMFB;
		if (array == null || array.Length == 0)
		{
			return (MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.IMIELNBDNDD, 0);
		}
		return (MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.IMIELNBDNDD, MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.DGOEGEPCMFB[0]);
	}

	private void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA != GCKKNMIPLKB)
		{
			GCKKNMIPLKB = KGLHBNLBMMA;
			KIPHNMDNMFL();
		}
	}

	private void BNBBELHDDJH(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (CBJMBGJMGIC > 0f)
		{
			CBJMBGJMGIC -= fix64.EPKDOJLJKKD(PHLIBECGKMO, FFABEPFMOEI).AEGDKGKFIEC();
		}
	}

	void KJKCOMAABEA.GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BNBBELHDDJH
		this.BNBBELHDDJH(PHLIBECGKMO, FFABEPFMOEI);
	}

	public override void Destroy()
	{
		if (GCKKNMIPLKB && NCKJEFLCKJB != 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000050u, this);
		}
	}

	private void FKLDFEAANNH(uint INBEPFFJIJG)
	{
		EBIIFENCKDE = (int)INBEPFFJIJG;
		if (MAOHHLJACDI.EECLMFDFDOC.OMONPKEONDC.GCAFKBOONMI(INBEPFFJIJG, out var DJDIEELCCBG))
		{
			CBJMBGJMGIC = DJDIEELCCBG;
		}
	}
}
