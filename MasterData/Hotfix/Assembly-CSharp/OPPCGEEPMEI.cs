using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class OPPCGEEPMEI : global::CNKJFNHAEPF<AKLBDCPCEBK>, FLLIIPINAPP
{
	private JMALHBGEEFF LLJCPFAOEFJ;

	private Dictionary<uint, JMALHBGEEFF> JAOMNEJNMEK = new Dictionary<uint, JMALHBGEEFF>();

	private List<JMALHBGEEFF> LBOONNKCBAA = new List<JMALHBGEEFF>();

	private GameObject FJJLJGDJCFK;

	private AJKNCHEJGEA PCBIPEEHJKO;

	private AJKNCHEJGEA LDMEAKMGGII;

	private KMNDPCDJMGO CPBNHCPFLKH;

	private Dictionary<int, AELBHPAPJCH> CLGDNFDFKIK = new Dictionary<int, AELBHPAPJCH>();

	private Dictionary<uint, LAPLDLINECG> MMHPNIGNIMN = new Dictionary<uint, LAPLDLINECG>();

	private float JLDMAGOLFAG = 0.2f;

	private float IBLHNJIPPFF;

	public void HMPKMFMFLEH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is FPPBKMKHCGN { LHLFAGFGPJG: var key } fPPBKMKHCGN))
		{
			return;
		}
		if (MMHPNIGNIMN.TryGetValue(key, out var value))
		{
			value.PIHKNKOGBBH(fPPBKMKHCGN);
			return;
		}
		int num = -1;
		LAPLDLINECG lAPLDLINECG = null;
		foreach (KeyValuePair<uint, LAPLDLINECG> item in MMHPNIGNIMN)
		{
			if (!item.Value.KJGDJCAJPIL)
			{
				num = (int)item.Key;
				lAPLDLINECG = item.Value;
				break;
			}
		}
		if (lAPLDLINECG == null)
		{
			lAPLDLINECG = new LAPLDLINECG();
			lAPLDLINECG.BIPHEMFGAFD(FJJLJGDJCFK, AJEIKDPGGEK.POBCDCMOKCN);
		}
		MMHPNIGNIMN.set_Item(key, lAPLDLINECG);
		lAPLDLINECG.PIHKNKOGBBH(fPPBKMKHCGN);
		if (num != -1)
		{
			MMHPNIGNIMN.Remove((uint)num);
		}
	}

	public void KEPCFEKAHOD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000038u, BNEFKCJOACM);
		Singleton<MessageSystemEx>.Instance.AddListener(1000086u, BFGNHNEDCMP);
		Singleton<MessageSystemEx>.Instance.AddListener(1000083u, LDJJHGDOFDM);
		Singleton<MessageSystemEx>.Instance.AddListener(1000085u, MOCCFAIBKOD);
		Singleton<MessageSystemEx>.Instance.AddListener(1000049u, GCIALGEOMLP);
		Singleton<MessageSystemEx>.Instance.AddListener(1000050u, PIKKIOOAKAB);
		Singleton<MessageSystemEx>.Instance.AddListener(2000051u, GNAPHIFOFGM);
		Singleton<MessageSystemEx>.Instance.AddListener(2000053u, MEPIDICENFF);
		Singleton<MessageSystemEx>.Instance.AddListener(2000052u, HDKLOGKOANF);
		Singleton<MessageSystemEx>.Instance.AddListener(1000051u, HMPKMFMFLEH);
		Singleton<MessageSystemEx>.Instance.AddListener(1000052u, DGOOEJMGPEF);
	}

	public void IDEDHPLLMMC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000038u, BNEFKCJOACM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000086u, BFGNHNEDCMP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000083u, LDJJHGDOFDM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000085u, MOCCFAIBKOD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000049u, GCIALGEOMLP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000050u, PIKKIOOAKAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000051u, GNAPHIFOFGM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000053u, MEPIDICENFF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000052u, HDKLOGKOANF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000051u, HMPKMFMFLEH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000052u, DGOOEJMGPEF);
	}

	public void DGOOEJMGPEF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is FPPBKMKHCGN fPPBKMKHCGN && MMHPNIGNIMN.TryGetValue(fPPBKMKHCGN.LHLFAGFGPJG, out var value))
		{
			value.ICIIPEMJMDK();
		}
	}

	private void KKKCGFODNEC(float EBJKNHPFAMB)
	{
		PCBIPEEHJKO?.OFCHJEBIIKP();
		PCBIPEEHJKO = null;
		LDMEAKMGGII?.OFCHJEBIIKP();
		LDMEAKMGGII = null;
		AJEIKDPGGEK.FFFOGBPJLBP.FillAmount = EBJKNHPFAMB;
		AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Animator>("mAni_Root").gameObject.SetActive(value: false);
		AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Animator>("mAni_Root").gameObject.SetActive(value: true);
		AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Image>("mImg_Icon").transform.parent.gameObject.SetActive(value: true);
		FPMCGHHDJCP fPMCGHHDJCP = BADMHDJFNBB.NJDAHKKCOKB.DMCKKKIGELD.NOGKGCKDMEL.FEIMHDHNKPF;
		if (fPMCGHHDJCP != null)
		{
			AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Image>("mImg_Icon").sprite = fPMCGHHDJCP.HMFEOHIHKHC();
		}
		AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Image>("mImg_Bg").color = OGHFECDKBND.JPDCCPKBBJJ("EFEFEF");
		AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Text>("mText_Progress").text = LKPKEOCIFAI.FJHELPGOLFH(903342).EIMFKKINHMG.EFBNCCHMFCE;
	}

	public void IFEOEGOLKAI()
	{
		float pHLIBECGKMO = Time.deltaTime * DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM.AEGDKGKFIEC();
		CPBNHCPFLKH.Update(pHLIBECGKMO);
		IBLHNJIPPFF += Time.deltaTime;
		if (!(IBLHNJIPPFF <= JLDMAGOLFAG))
		{
			IBLHNJIPPFF = 0f;
			DDENIJADGMB();
		}
	}

	[CompilerGenerated]
	private void NNGKCKJNAMB(object BPHHALPPCME)
	{
		AGAKLCLLJEN.EHMDJBPDNHP(AJEIKDPGGEK.MDGHBPNAAEA, "FadeIn");
		AGAKLCLLJEN.CIAEDPEJOJI(AJEIKDPGGEK.MDGHBPNAAEA, "FadeOut");
		Animator jODIKCJCEIP = AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Animator>("mAni_Root");
		AGAKLCLLJEN.EHMDJBPDNHP(jODIKCJCEIP, "FadeIn");
		AGAKLCLLJEN.CIAEDPEJOJI(jODIKCJCEIP, "FadeOut");
		PCBIPEEHJKO = null;
	}

	private bool AELFGMHEEPA(int FNBGBDFPJJO, out AELBHPAPJCH OIAPNLFMIFI)
	{
		if (CLGDNFDFKIK.TryGetValue(FNBGBDFPJJO, out var value) && value.KJGDJCAJPIL)
		{
			OIAPNLFMIFI = value;
			return true;
		}
		OIAPNLFMIFI = null;
		return false;
	}

	[CompilerGenerated]
	private unsafe void LAILELDCDCP(object BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Invalid comparison between Unknown and F4
		//IL_0026: Invalid comparison between F8 and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[checked((sbyte)/*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0010: Stack underflow*/)[-1.20450518405887E-297])
		{
			/*Error: Invalid branch target*/;
		}
		if (!((float)/*Error near IL_0015: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0013: Stack underflow*/))
		{
			if ((int)/*Error near IL_001a: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (1.3322489799435274E+49 == 4.0)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0029: Stack underflow*/ >= /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void DDENIJADGMB()
	{
		foreach (KeyValuePair<int, AELBHPAPJCH> item in CLGDNFDFKIK)
		{
			AELBHPAPJCH value = item.Value;
			if (value.KJGDJCAJPIL)
			{
				value.BLNADMDHGNK();
			}
		}
		foreach (KeyValuePair<uint, LAPLDLINECG> item2 in MMHPNIGNIMN)
		{
			LAPLDLINECG value2 = item2.Value;
			if (value2.KJGDJCAJPIL)
			{
				value2.FADKNEGGNHE();
			}
		}
	}

	private unsafe void KEGFAIANMFM(bool HLJOCLGBCMH)
	{
		AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Image>("mImg_Icon").transform.parent.gameObject.SetActive(value: false);
		if (HLJOCLGBCMH)
		{
			AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Image>("mImg_Bg").color = new Color(206f / 255f, 72f / 255f, 72f / 255f);
			AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Text>("mText_Progress").text = LKPKEOCIFAI.FJHELPGOLFH(903341).EIMFKKINHMG.EFBNCCHMFCE;
			PCBIPEEHJKO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				AGAKLCLLJEN.EHMDJBPDNHP(AJEIKDPGGEK.MDGHBPNAAEA, "FadeIn");
				AGAKLCLLJEN.CIAEDPEJOJI(AJEIKDPGGEK.MDGHBPNAAEA, "FadeOut");
				Animator jODIKCJCEIP2 = AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Animator>("mAni_Root");
				AGAKLCLLJEN.EHMDJBPDNHP(jODIKCJCEIP2, "FadeIn");
				AGAKLCLLJEN.CIAEDPEJOJI(jODIKCJCEIP2, "FadeOut");
				PCBIPEEHJKO = null;
			});
			LDMEAKMGGII = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.17f, (object BPHHALPPCME) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_0010: Invalid comparison between Unknown and I4
				//IL_0013: Invalid comparison between Unknown and F4
				//IL_0026: Invalid comparison between F8 and I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[checked((sbyte)/*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0012: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0010: Stack underflow*/)[-1.20450518405887E-297])
				{
					/*Error: Invalid branch target*/;
				}
				if (!((float)/*Error near IL_0015: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0013: Stack underflow*/))
				{
					if ((int)/*Error near IL_001a: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (1.3322489799435274E+49 == 4.0)
					{
						/*Error: Invalid branch target*/;
					}
				}
				if (/*Error near IL_0029: Stack underflow*/ >= /*Error near IL_0029: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				/*Error: End of method reached without returning.*/;
			});
			return;
		}
		AGAKLCLLJEN.EHMDJBPDNHP(AJEIKDPGGEK.MDGHBPNAAEA, "FadeIn");
		AGAKLCLLJEN.CIAEDPEJOJI(AJEIKDPGGEK.MDGHBPNAAEA, "FadeOut");
		Animator jODIKCJCEIP = AJEIKDPGGEK.FJIJHIHLDEA.GMBACJEEACH<Animator>("mAni_Root");
		AGAKLCLLJEN.EHMDJBPDNHP(jODIKCJCEIP, "FadeIn");
		AGAKLCLLJEN.CIAEDPEJOJI(jODIKCJCEIP, "FadeOut");
		LDMEAKMGGII = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.17f, (object BPHHALPPCME) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_0013: Invalid comparison between Unknown and F4
			//IL_0026: Invalid comparison between F8 and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[checked((sbyte)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0012: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0010: Stack underflow*/)[-1.20450518405887E-297])
			{
				/*Error: Invalid branch target*/;
			}
			if (!((float)/*Error near IL_0015: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0013: Stack underflow*/))
			{
				if ((int)/*Error near IL_001a: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (1.3322489799435274E+49 == 4.0)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if (/*Error near IL_0029: Stack underflow*/ >= /*Error near IL_0029: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	public void LDJJHGDOFDM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
		{
			DLLKONOJOCH dLLKONOJOCH = (DLLKONOJOCH)IHIJNGMLPPK.NGKDJOAJPGD;
			CPBNHCPFLKH.FJCKNDEFDKB(dLLKONOJOCH.PHGBEILDNCE.AEGDKGKFIEC());
			if (dLLKONOJOCH.IHFGDHGIMHD(out var IHIJNGMLPPK2))
			{
				AJEIKDPGGEK.DFAJOCDCDOH(IHIJNGMLPPK2);
				AJEIKDPGGEK.HNLHJGAMCDG(IDJOLHPECMD: true);
			}
		}
		else
		{
			bool hLJOCLGBCMH = (bool)IHIJNGMLPPK.NGKDJOAJPGD;
			CPBNHCPFLKH.BNMIMODLHDJ(hLJOCLGBCMH);
		}
	}

	[CompilerGenerated]
	private unsafe void LGBAKANPHGD(object BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0013: Invalid comparison between Unknown and F4
		//IL_0026: Invalid comparison between F8 and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0004: Stack underflow*/)[checked((sbyte)/*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ > (int)((sbyte[])/*Error near IL_0010: Stack underflow*/)[-1.20450518405887E-297])
		{
			/*Error: Invalid branch target*/;
		}
		if (!((float)/*Error near IL_0015: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0013: Stack underflow*/))
		{
			if ((int)/*Error near IL_001a: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (1.3322489799435274E+49 == 4.0)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0029: Stack underflow*/ >= /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void HDKLOGKOANF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM;
		if (bDMBBEEBBJP != null)
		{
			IPDHDEGMIPC bLLHJBNHJEN = bDMBBEEBBJP.DIMLPEDMIBI.BLLHJBNHJEN;
			int fNBGBDFPJJO = Convert.ToInt32(bLLHJBNHJEN.LHLFAGFGPJG);
			if (AELFGMHEEPA(fNBGBDFPJJO, out var OIAPNLFMIFI))
			{
				OIAPNLFMIFI.CDGBJPIFIIN(AJEIKDPGGEK.POBCDCMOKCN);
				OIAPNLFMIFI.LCILEECGIGP();
			}
			bLLHJBNHJEN.KIPHNMDNMFL();
		}
	}

	public override void KHKKOIACPJF(ODBPJMAPHKG DMLAAAJAFLL)
	{
		KEPCFEKAHOD();
		CPBNHCPFLKH = new KMNDPCDJMGO(KKKCGFODNEC, KEGFAIANMFM, FGHJANELHIC, 0.17f);
		FJJLJGDJCFK = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>("Assets/_UI/Darkzone/DarkzoneExplodeTimeItem.prefab");
		if (DMLAAAJAFLL is EMIFBKGBNHI.AOFMLEIKJIB aOFMLEIKJIB && aOFMLEIKJIB.BLBAOLKJKLI.OJAABOLCFIE == NODFEJPDEFA.DzEthnic)
		{
			AJEIKDPGGEK.GMHLAAFMGDN();
		}
	}

	public void CKJFMHMGJDJ()
	{
		if (JAOMNEJNMEK == null)
		{
			return;
		}
		foreach (JMALHBGEEFF value in JAOMNEJNMEK.Values)
		{
			value.HEIOIBOCHLK();
		}
	}

	public void BFGNHNEDCMP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MONNJFEDIJJ(null);
		AJEIKDPGGEK.OMJDIKADBPJ.gameObject.SetActive(value: false);
	}

	public void MOCCFAIBKOD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AJEIKDPGGEK.OMJDIKADBPJ.gameObject.SetActive(value: true);
		if (JAOMNEJNMEK != null)
		{
			foreach (KeyValuePair<uint, JMALHBGEEFF> item in JAOMNEJNMEK)
			{
				JMALHBGEEFF value = item.Value;
				if (value.LCKAJMEMNGB && LLJCPFAOEFJ == null)
				{
					LLJCPFAOEFJ = value;
				}
				value.FCBNHDKJMLK();
			}
		}
		MONNJFEDIJJ(LLJCPFAOEFJ);
	}

	private void MEPIDICENFF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM;
		if (bDMBBEEBBJP != null)
		{
			IPDHDEGMIPC bLLHJBNHJEN = bDMBBEEBBJP.DIMLPEDMIBI.BLLHJBNHJEN;
			Singleton<MessageSystemEx>.Instance.SendMessage(1000049u, bLLHJBNHJEN);
			if (AELFGMHEEPA((int)bLLHJBNHJEN.LHLFAGFGPJG, out var OIAPNLFMIFI))
			{
				int lOKMLJIFKIO = ((DKMPBDOFJNA.NGKDJOAJPGD != null) ? Convert.ToInt32(DKMPBDOFJNA.NGKDJOAJPGD) : 0);
				OIAPNLFMIFI.CELPJKFHHEO(lOKMLJIFKIO);
			}
		}
	}

	private void GNAPHIFOFGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM;
		if (bDMBBEEBBJP == null)
		{
			return;
		}
		IPDHDEGMIPC bLLHJBNHJEN = bDMBBEEBBJP.DIMLPEDMIBI.BLLHJBNHJEN;
		Singleton<MessageSystemEx>.Instance.SendMessage(1000049u, bLLHJBNHJEN);
		if (!AELFGMHEEPA((int)bLLHJBNHJEN.LHLFAGFGPJG, out var OIAPNLFMIFI))
		{
			return;
		}
		OIAPNLFMIFI.CDGBJPIFIIN(AJEIKDPGGEK.OFMBPPGNLDD);
		if (bDMBBEEBBJP.JMJGDAGECHD(DevelopProperty.Hp) == 0)
		{
			OIAPNLFMIFI.GEFADJMIALN();
			return;
		}
		int lOKMLJIFKIO = -1;
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			lOKMLJIFKIO = Convert.ToInt32(DKMPBDOFJNA.NGKDJOAJPGD);
		}
		OIAPNLFMIFI.PEJJBDAHLHH(lOKMLJIFKIO);
	}

	private void FGHJANELHIC(float EBJKNHPFAMB)
	{
		AJEIKDPGGEK.FFFOGBPJLBP.FillAmount = EBJKNHPFAMB;
	}

	public void GCIALGEOMLP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is IPDHDEGMIPC iPDHDEGMIPC))
		{
			return;
		}
		int key = Convert.ToInt32(iPDHDEGMIPC.LHLFAGFGPJG);
		if (CLGDNFDFKIK.ContainsKey(key) && CLGDNFDFKIK.get_Item(key) != null)
		{
			CLGDNFDFKIK.get_Item(key).PIHKNKOGBBH(iPDHDEGMIPC);
			CLGDNFDFKIK.get_Item(key).FCHGPGONDMM(KGLHBNLBMMA: true);
			return;
		}
		int num = -1;
		AELBHPAPJCH aELBHPAPJCH = null;
		foreach (KeyValuePair<int, AELBHPAPJCH> item in CLGDNFDFKIK)
		{
			if (!item.Value.KJGDJCAJPIL)
			{
				num = item.Key;
				aELBHPAPJCH = item.Value;
				break;
			}
		}
		if (aELBHPAPJCH == null)
		{
			aELBHPAPJCH = new AELBHPAPJCH();
			aELBHPAPJCH.BIPHEMFGAFD(AJEIKDPGGEK.MINHDGPHJGC.gameObject, AJEIKDPGGEK.POBCDCMOKCN);
		}
		CLGDNFDFKIK.set_Item(key, aELBHPAPJCH);
		aELBHPAPJCH.PIHKNKOGBBH(iPDHDEGMIPC);
		if (num != -1)
		{
			CLGDNFDFKIK.Remove(num);
		}
		aELBHPAPJCH.FCHGPGONDMM(KGLHBNLBMMA: true);
	}

	private void BNEFKCJOACM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<FPMCGHHDJCP> list = (IHIJNGMLPPK.PGLIFEADPLM as ELHOCJCCOHO).FJCKKPPFOEF;
		foreach (JMALHBGEEFF value3 in JAOMNEJNMEK.Values)
		{
			value3.IICDKMLMEOI(EFDKDLOJPBC: false);
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			uint key = list.get_Item(i).BOBPDHAHFFL;
			JMALHBGEEFF value = null;
			if (JAOMNEJNMEK.TryGetValue(key, out value))
			{
				value.IICDKMLMEOI(EFDKDLOJPBC: true);
			}
			else
			{
				if (LBOONNKCBAA.Count > 0)
				{
					value = LBOONNKCBAA.get_Item(LBOONNKCBAA.Count - 1);
					LBOONNKCBAA.RemoveAt(LBOONNKCBAA.Count - 1);
				}
				else
				{
					value = new JMALHBGEEFF();
					value.BIPHEMFGAFD(AJEIKDPGGEK.BCOHOPEGAKM, this, AJEIKDPGGEK.NLNFPGCCLNB.gameObject);
				}
				JAOMNEJNMEK.set_Item(key, value);
				value.LLKKLGIOMMI(list.get_Item(i), AJEIKDPGGEK.OMJDIKADBPJ.gameObject.activeSelf, num);
			}
			num++;
		}
		List<uint> list2 = new List<uint>();
		int num2 = 0;
		JMALHBGEEFF hDGACMAHHEG = null;
		foreach (KeyValuePair<uint, JMALHBGEEFF> item in JAOMNEJNMEK)
		{
			uint key2 = item.Key;
			JMALHBGEEFF value2 = item.Value;
			if (value2.LCKAJMEMNGB)
			{
				num2++;
				if (num2 == 1)
				{
					hDGACMAHHEG = value2;
				}
			}
			else
			{
				value2.ENGADFKMDHK(AJEIKDPGGEK.OMJDIKADBPJ.gameObject.activeSelf);
				list2.Add(key2);
				LBOONNKCBAA.Add(value2);
			}
		}
		if (LLJCPFAOEFJ == null)
		{
			MONNJFEDIJJ(hDGACMAHHEG);
		}
		foreach (uint item2 in list2)
		{
			JAOMNEJNMEK.Remove(item2);
		}
	}

	public void MONNJFEDIJJ(JMALHBGEEFF HDGACMAHHEG)
	{
		bool activeSelf = AJEIKDPGGEK.OMJDIKADBPJ.gameObject.activeSelf;
		if (LLJCPFAOEFJ != null)
		{
			LLJCPFAOEFJ.MLOGMAKDOEA(BBIDFCCAKMM: false, activeSelf);
		}
		LLJCPFAOEFJ = HDGACMAHHEG;
		if (HDGACMAHHEG != null)
		{
			LLJCPFAOEFJ.MLOGMAKDOEA(BBIDFCCAKMM: true, activeSelf);
		}
	}

	public void PIKKIOOAKAB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is IPDHDEGMIPC iPDHDEGMIPC)
		{
			int key = Convert.ToInt32(iPDHDEGMIPC.LHLFAGFGPJG);
			if (CLGDNFDFKIK.ContainsKey(key) && CLGDNFDFKIK.get_Item(key) != null)
			{
				CLGDNFDFKIK.get_Item(key).ICIIPEMJMDK();
			}
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		IDEDHPLLMMC();
		if (CLGDNFDFKIK != null)
		{
			foreach (AELBHPAPJCH value in CLGDNFDFKIK.Values)
			{
				value?.MHEEICBDOEE();
			}
		}
		CLGDNFDFKIK = null;
		AJEIKDPGGEK.KNNJBABJPCL.PNIJEOPHBEE();
	}
}
