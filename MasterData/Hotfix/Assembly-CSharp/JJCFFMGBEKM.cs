using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JJCFFMGBEKM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BJIBPKGMOME
	{
		public JJCFFMGBEKM _003C_003E4__this;

		public uint subModuleId;

		public bool isEnd_ExtraActivity;

		public bool isEnd_AchieveTask;

		public bool isEnd_ExchangeShop;

		internal void PKPCFJOHCJP(GameObject go)
		{
			if (_003C_003E4__this.MBBHPHKIIBH(subModuleId) == 2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!_003C_003E4__this.GJNGIKLFGHC())
			{
				_003C_003E4__this.NFBLHMMHMHK();
			}
			else
			{
				if (_003C_003E4__this.MHGMCHFCNEC == null || CPCHHGOFGPK.NADKMOPHAHO())
				{
					return;
				}
				CPCHHGOFGPK.HLOBHDPCLOL();
				uint kDABBICNPDJ = _003C_003E4__this.MHGMCHFCNEC.BJHIGAPDGBP;
				uint num = subModuleId;
				uint num2 = _003C_003E4__this.DDBKPCHLJDC.BJHIGAPDGBP;
				if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(kDABBICNPDJ, num, out var KNPGPGKIGOM, out var PAPJDGEPNMB))
				{
					uint value;
					if ((PAPJDGEPNMB & 2) != 0)
					{
						if (_003C_003E4__this.LNMMGEBFIAF != null)
						{
							string format = HOMJKCMHFCE.OHCJMPDJEOL(271122, num2, 1u, _003C_003E4__this.LNMMGEBFIAF.PAPJDGEPNMB);
							string arg = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
							PDOCNHDPILG.DLPJCGHFIBL(string.Format(format, arg));
						}
					}
					else if ((PAPJDGEPNMB & 4) != 0)
					{
						if (_003C_003E4__this.LNMMGEBFIAF != null)
						{
							string format2 = HOMJKCMHFCE.OHCJMPDJEOL(271123, num2, 1u, _003C_003E4__this.LNMMGEBFIAF.PAPJDGEPNMB);
							string arg2 = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
							PDOCNHDPILG.DLPJCGHFIBL(string.Format(format2, arg2));
						}
					}
					else if ((PAPJDGEPNMB & 1) != 0 && _003C_003E4__this.LNMMGEBFIAF.ADMDOAHIKJH.TryGetValue(num, out value))
					{
						IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(value);
						if (dataById != null)
						{
							PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
						}
					}
				}
				else
				{
					Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(kDABBICNPDJ, num);
					_003C_003E4__this.JMIMJLGFKGJ();
					Singleton<FDBHFFLALCK>.Instance.MLGLFNIOIHF(kDABBICNPDJ, num, num2);
				}
			}
		}

		internal void LHOFHHDFOAK(GameObject go)
		{
			if ((_003C_003E4__this.MBBHPHKIIBH(11001u) == 2) | isEnd_ExchangeShop)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!_003C_003E4__this.GJNGIKLFGHC())
			{
				_003C_003E4__this.NFBLHMMHMHK();
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				DNOFCDJCLLM.NDIKHDHNOHK nDIKHDHNOHK = new DNOFCDJCLLM.NDIKHDHNOHK
				{
					BBADBPKMNDA = _003C_003E4__this.BBADBPKMNDA,
					BHEKHDICDFL = true
				};
				if (_003C_003E4__this.LNMMGEBFIAF != null && _003C_003E4__this.LNMMGEBFIAF.JFGMAJNDNND.TryGetValue(11001u, out var value))
				{
					nDIKHDHNOHK.DLPNOHGPCCJ = (int)value;
				}
				else
				{
					nDIKHDHNOHK.DLPNOHGPCCJ = EJOLJOPPKKH.ActivityExchange.GetHashCode();
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStoreExchangePanel, nDIKHDHNOHK);
			}
		}

		internal void ALHLNBKFNDI(GameObject go)
		{
			if ((_003C_003E4__this.MBBHPHKIIBH(3001u) == 2) | isEnd_ExtraActivity)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!_003C_003E4__this.GJNGIKLFGHC())
			{
				_003C_003E4__this.NFBLHMMHMHK();
			}
			else if (_003C_003E4__this.MHGMCHFCNEC != null && !CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				AEDMANNPPBB.CDCALLDLHBI lCHDHKPOFMB = new AEDMANNPPBB.CDCALLDLHBI(_003C_003E4__this.BBADBPKMNDA, _003C_003E4__this.MHGMCHFCNEC.IHCHOJFOAAJ);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemePreheatPanel, lCHDHKPOFMB);
			}
		}

		internal void JEHOBKBIOON(GameObject go)
		{
			if ((_003C_003E4__this.MBBHPHKIIBH(11002u) == 2) | isEnd_AchieveTask)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!_003C_003E4__this.GJNGIKLFGHC())
			{
				_003C_003E4__this.NFBLHMMHMHK();
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				uint bOMMPOGHGMC = Singleton<MGAKAMGODCN>.Instance.DGIPNOEPILJ(_003C_003E4__this.BBADBPKMNDA, PAOHBBIKMBI.MainTask);
				if (!_003C_003E4__this.LNMMGEBFIAF.HOADMGEFGNP.TryGetValue(11002u, out var value))
				{
					value = _003C_003E4__this.LLKBPDMLDIB.IHCHOJFOAAJ;
				}
				KJENFMDMCBJ.HHJGKOMGPAM lCHDHKPOFMB = new KJENFMDMCBJ.HHJGKOMGPAM(bOMMPOGHGMC, value);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBAchievementPanel, lCHDHKPOFMB);
			}
		}

		public BJIBPKGMOME()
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

	private List<Text> LFOIHIPBHHL = new List<Text>();

	private List<LANLKNFDMKP> HMJEBGCBKHD = new List<LANLKNFDMKP>();

	public uint BBADBPKMNDA = 4001u;

	private DALANANJKPD DDBKPCHLJDC;

	private KCGABDGICPG LCKIJLBGJKO;

	private KCGABDGICPG MHGMCHFCNEC;

	private MFNFLIEADHP LNMMGEBFIAF;

	private AAINJJBBNDM FFGPCKNOICB;

	private AAINJJBBNDM DLFKIBNMIEO;

	private AAINJJBBNDM PFDCCGKELDP;

	private JMKANCCDBEM DFPGOIADINN;

	private string HJNJKKJPINC = "";

	private FIIHKPPPKLA LLKBPDMLDIB;

	private FIIHKPPPKLA NDBFPGHPEOK;

	private AJKNCHEJGEA AJKMACMPLPH;

	private int HCCFOHLOPNL;

	private readonly List<CNIHEGJDDHA> AELPKJJDEGP = new List<CNIHEGJDDHA>();

	private Dictionary<uint, uint> DFBDKKJLEBI = new Dictionary<uint, uint>();

	private Dictionary<uint, bool> LNDPGKGBJLC = new Dictionary<uint, bool>();

	private BGODNKHEFPJ EHIGMGOAPPP;

	private BGODNKHEFPJ MLJOHKMFJLB;

	private BGODNKHEFPJ NNIOIEDFNDP;

	private BGODNKHEFPJ ELCAJCFAOLD;

	private bool FFKFONAMEED;

	private uint AEGNFJNAPIH;

	private AJKNCHEJGEA PEKEFNBJNHJ;

	private static uint NHNKMBPDIMJ = 5u;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private Text MDPHBEDHNFI;

	private Text BENCIODCELI;

	private GFButton ODMAPHHAGMC;

	private Text KNIMJPBAKCP;

	private RectTransform FANECPIEJEH;

	private Text KMKIPFEEPPL;

	private RectTransform DFOHAOMJPJG;

	private Text PJINCOKOLNJ;

	private GFButton BMFLGJDEFJK;

	private Text HGBHFDJBHJM;

	private RectTransform NLKBFAMJGGD;

	private Text ADFMHJACLBH;

	private RectTransform JJBPPLLKIFJ;

	private Text DCPJCGIPJPO;

	private GFButton OHNCCLNPKLH;

	private Text PEDIPHJIJFI;

	private RectTransform MNLGNCINJFB;

	private Text NEDEEFGPMMH;

	private RectTransform PFFGHALBNKH;

	private Text MBENNEHJCKO;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform KEHGLNKGCKO;

	private RectTransform LEBCAPJDMBO;

	private RectTransform IHNLHFLKGJA;

	private RectTransform CKNJAGNBJPH;

	private ScrollListChild KMEOOOJCPNE;

	private ScrollListChild FAEOMBFAMOM;

	private ScrollListChild MCHDKNNBENF;

	private ScrollListChild BGEHGOPNEIN;

	private Image GBPKIOJKBPO;

	private Image GEJDEBKKECA;

	private Image KBJIHANLOPA;

	private Image KOOCLOOAHJL;

	private Image LNGDKHALIPN;

	private Image DIAPNHPGNKD;

	private Image JEEKKLCGABF;

	private Image KGKOPIEMAFF;

	private Image EFEGNMHMMLE;

	private Image ADNBNCHADCC;

	private Image CINPFFBDKPC;

	private Image DEHMAFFINHG;

	private Image HBKHFIPNLJI;

	private Image DMHMLGJNFDN;

	private RectTransform AKBKPCAODFF;

	private Text KGHBPKJPODO;

	private Image ELCLGJDMBID;

	private Text OCABBCMFDJA;

	private Image HONKAOLEAIA;

	private Image ECMBAMKELPG;

	private Outline FLLDLIIFMMB;

	private Outline IOPKHAFNLHH;

	private Outline DCOOCJIPDBO;

	private Outline ONELPOEELOJ;

	private void FLBPBGIMDEG()
	{
		if (LNMMGEBFIAF == null)
		{
			return;
		}
		bool flag = false;
		LNDPGKGBJLC.Clear();
		foreach (KeyValuePair<uint, uint> item in LNMMGEBFIAF.JFGMAJNDNND)
		{
			if (item.Key == 2002)
			{
				PFDCCGKELDP = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item.Value, ignoreEmpty: true);
				if (PFDCCGKELDP == null)
				{
					continue;
				}
				bool flag2 = JOOBFFIAAOM(PFDCCGKELDP.JCBIJCJMMHJ);
				flag = GLCDGAJLAEF(PFDCCGKELDP.AKJFLNJEBCF);
				float num = 0f;
				if (flag2 & flag)
				{
					LNDPGKGBJLC.set_Item(3u, true);
					FANECPIEJEH.gameObject.SetActive(value: false);
					DFOHAOMJPJG.gameObject.SetActive(value: true);
					if (PFDCCGKELDP.INJMNEOMHJB.Count > 0)
					{
						int num2 = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(PFDCCGKELDP.IHCHOJFOAAJ);
						uint num3 = PFDCCGKELDP.INJMNEOMHJB[PFDCCGKELDP.INJMNEOMHJB.Count - 1];
						num = math.floor(num2 / num3 * 100);
					}
					else
					{
						AELPKJJDEGP.Clear();
						AELPKJJDEGP.AddRange(HOMJKCMHFCE.DDIKJJEAFPH(PFDCCGKELDP.IHCHOJFOAAJ, EPDPIGGHLGA: false));
						float num4 = 0f;
						for (int i = 0; i < AELPKJJDEGP.Count; i++)
						{
							if (Singleton<MGAKAMGODCN>.Instance.OFLBACIGMDO(PFDCCGKELDP.JCBIJCJMMHJ, AELPKJJDEGP.get_Item(i).IHCHOJFOAAJ))
							{
								num4++;
							}
						}
						num = math.floor(num4 / (float)AELPKJJDEGP.Count * 100f);
					}
					if (num >= 100f)
					{
						LANLKNFDMKP lANLKNFDMKP = HMJEBGCBKHD.get_Item(17);
						if (lANLKNFDMKP != null)
						{
							PJINCOKOLNJ.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP.NHIJNFCHPLL), 100);
							if (!string.IsNullOrEmpty(lANLKNFDMKP.DEMILDDLMBN))
							{
								PJINCOKOLNJ.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP.DEMILDDLMBN);
							}
						}
					}
					else
					{
						LANLKNFDMKP lANLKNFDMKP2 = HMJEBGCBKHD.get_Item(16);
						PJINCOKOLNJ.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP2.NHIJNFCHPLL), num);
						if (!string.IsNullOrEmpty(lANLKNFDMKP2.DEMILDDLMBN))
						{
							PJINCOKOLNJ.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP2.DEMILDDLMBN);
						}
					}
					continue;
				}
				FANECPIEJEH.gameObject.SetActive(value: true);
				DFOHAOMJPJG.gameObject.SetActive(value: false);
				if (CGBMBPCAHFI(PFDCCGKELDP.JCBIJCJMMHJ))
				{
					LFOIHIPBHHL.get_Item(10).text = HOMJKCMHFCE.OEFJKLGKDEC(210008);
					LANLKNFDMKP lANLKNFDMKP3 = HMJEBGCBKHD.get_Item(17);
					if (lANLKNFDMKP3 != null && !string.IsNullOrEmpty(lANLKNFDMKP3.DEMILDDLMBN))
					{
						LFOIHIPBHHL.get_Item(10).color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP3.DEMILDDLMBN);
					}
					DEHMAFFINHG.gameObject.SetActive(value: false);
				}
			}
			else if (item.Key == 2003)
			{
				FFGPCKNOICB = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item.Value, ignoreEmpty: true);
				if (FFGPCKNOICB == null)
				{
					continue;
				}
				AKBKPCAODFF.gameObject.JMHGAPHAOEO(FFGPCKNOICB.IPHJBJOICJD == 1);
				bool flag3 = JOOBFFIAAOM(FFGPCKNOICB.JCBIJCJMMHJ);
				flag = GLCDGAJLAEF(FFGPCKNOICB.AKJFLNJEBCF);
				if (flag3 & flag)
				{
					LNDPGKGBJLC.set_Item(1u, true);
					MNLGNCINJFB.gameObject.SetActive(value: false);
					PFFGHALBNKH.gameObject.SetActive(value: true);
					float num5 = 0f;
					if (FFGPCKNOICB.INJMNEOMHJB.Count > 0)
					{
						num5 = math.floor(Singleton<ANLAMDLLMCM>.Instance.LDNINLKLOLP(FFGPCKNOICB.IHCHOJFOAAJ) * 100f);
					}
					else
					{
						AELPKJJDEGP.Clear();
						AELPKJJDEGP.AddRange(HOMJKCMHFCE.DDIKJJEAFPH(FFGPCKNOICB.IHCHOJFOAAJ, EPDPIGGHLGA: false));
						float num6 = 0f;
						for (int j = 0; j < AELPKJJDEGP.Count; j++)
						{
							if (Singleton<MGAKAMGODCN>.Instance.OFLBACIGMDO(FFGPCKNOICB.JCBIJCJMMHJ, AELPKJJDEGP.get_Item(j).IHCHOJFOAAJ))
							{
								num6++;
							}
						}
						num5 = math.floor(num6 / (float)AELPKJJDEGP.Count * 100f);
					}
					if (num5 >= 100f)
					{
						LANLKNFDMKP lANLKNFDMKP4 = HMJEBGCBKHD.get_Item(13);
						if (lANLKNFDMKP4 != null)
						{
							MBENNEHJCKO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP4.NHIJNFCHPLL), 100);
							if (!string.IsNullOrEmpty(lANLKNFDMKP4.DEMILDDLMBN))
							{
								MBENNEHJCKO.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP4.DEMILDDLMBN);
							}
						}
					}
					else
					{
						LANLKNFDMKP lANLKNFDMKP5 = HMJEBGCBKHD.get_Item(12);
						MBENNEHJCKO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP5.NHIJNFCHPLL), num5);
						if (!string.IsNullOrEmpty(lANLKNFDMKP5.DEMILDDLMBN))
						{
							MBENNEHJCKO.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP5.DEMILDDLMBN);
						}
					}
					continue;
				}
				MNLGNCINJFB.gameObject.SetActive(value: true);
				PFFGHALBNKH.gameObject.SetActive(value: false);
				if (CGBMBPCAHFI(FFGPCKNOICB.JCBIJCJMMHJ))
				{
					LFOIHIPBHHL.get_Item(6).text = HOMJKCMHFCE.OEFJKLGKDEC(210008);
					LANLKNFDMKP lANLKNFDMKP6 = HMJEBGCBKHD.get_Item(13);
					if (lANLKNFDMKP6 != null && !string.IsNullOrEmpty(lANLKNFDMKP6.DEMILDDLMBN))
					{
						LFOIHIPBHHL.get_Item(6).color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP6.DEMILDDLMBN);
					}
					DMHMLGJNFDN.gameObject.SetActive(value: false);
				}
			}
			else
			{
				if (item.Key != 2004)
				{
					continue;
				}
				DLFKIBNMIEO = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item.Value, ignoreEmpty: true);
				if (DLFKIBNMIEO == null)
				{
					continue;
				}
				bool flag4 = JOOBFFIAAOM(DLFKIBNMIEO.JCBIJCJMMHJ);
				flag = GLCDGAJLAEF(DLFKIBNMIEO.AKJFLNJEBCF);
				if (flag4 & flag)
				{
					LNDPGKGBJLC.set_Item(2u, true);
					NLKBFAMJGGD.gameObject.SetActive(value: false);
					JJBPPLLKIFJ.gameObject.SetActive(value: true);
					float num7 = 0f;
					if (DLFKIBNMIEO.INJMNEOMHJB.Count > 0)
					{
						int num8 = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(DLFKIBNMIEO.IHCHOJFOAAJ);
						uint num9 = DLFKIBNMIEO.INJMNEOMHJB[DLFKIBNMIEO.INJMNEOMHJB.Count - 1];
						num7 = math.floor((float)num8 / (float)num9 * 100f);
					}
					else
					{
						AELPKJJDEGP.Clear();
						AELPKJJDEGP.AddRange(HOMJKCMHFCE.DDIKJJEAFPH(DLFKIBNMIEO.IHCHOJFOAAJ, EPDPIGGHLGA: false));
						float num10 = 0f;
						for (int k = 0; k < AELPKJJDEGP.Count; k++)
						{
							if (Singleton<MGAKAMGODCN>.Instance.OFLBACIGMDO(DLFKIBNMIEO.JCBIJCJMMHJ, AELPKJJDEGP.get_Item(k).IHCHOJFOAAJ))
							{
								num10++;
							}
						}
						num7 = math.floor(num10 / (float)AELPKJJDEGP.Count * 100f);
					}
					if (num7 >= 100f)
					{
						LANLKNFDMKP lANLKNFDMKP7 = HMJEBGCBKHD.get_Item(15);
						if (lANLKNFDMKP7 != null)
						{
							DCPJCGIPJPO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP7.NHIJNFCHPLL), 100);
							if (!string.IsNullOrEmpty(lANLKNFDMKP7.DEMILDDLMBN))
							{
								DCPJCGIPJPO.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP7.DEMILDDLMBN);
							}
						}
					}
					else
					{
						LANLKNFDMKP lANLKNFDMKP8 = HMJEBGCBKHD.get_Item(14);
						DCPJCGIPJPO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP8.NHIJNFCHPLL), num7);
						if (!string.IsNullOrEmpty(lANLKNFDMKP8.DEMILDDLMBN))
						{
							DCPJCGIPJPO.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP8.DEMILDDLMBN);
						}
					}
					continue;
				}
				NLKBFAMJGGD.gameObject.SetActive(value: true);
				JJBPPLLKIFJ.gameObject.SetActive(value: false);
				if (CGBMBPCAHFI(DLFKIBNMIEO.JCBIJCJMMHJ))
				{
					LFOIHIPBHHL.get_Item(8).text = HOMJKCMHFCE.OEFJKLGKDEC(210008);
					LANLKNFDMKP lANLKNFDMKP9 = HMJEBGCBKHD.get_Item(15);
					if (lANLKNFDMKP9 != null && !string.IsNullOrEmpty(lANLKNFDMKP9.DEMILDDLMBN))
					{
						LFOIHIPBHHL.get_Item(8).color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP9.DEMILDDLMBN);
					}
					HBKHFIPNLJI.gameObject.SetActive(value: false);
				}
			}
		}
	}

	private void FGNFHCANPFC()
	{
		if (FFGPCKNOICB != null)
		{
			bool flag = Singleton<MGAKAMGODCN>.Instance.LHFLOLMCGLG(FFGPCKNOICB.IHCHOJFOAAJ, LCKIJLBGJKO, LNMMGEBFIAF);
			bool flag2 = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(FFGPCKNOICB.IHCHOJFOAAJ) != 0;
			CKNJAGNBJPH.gameObject.BOCNBCKMHOI(flag || (LNDPGKGBJLC.ContainsKey(1u) && MBBHPHKIIBH(2003u) == 1 && (flag2 || Singleton<MGAKAMGODCN>.Instance.ONBAMADCPKL(FFGPCKNOICB.IHCHOJFOAAJ) == -1)));
		}
	}

	[CompilerGenerated]
	private void MAAHCKLKKOA(object MDLJCPCEJCM)
	{
		if (LNMMGEBFIAF.BHOIKAIOJIH == 3)
		{
			EEFBHLHFMCB();
		}
		else if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= LLKBPDMLDIB.COCEFBFAFOA())
		{
			EEFBHLHFMCB();
			NFBLHMMHMHK();
		}
	}

	private uint MBBHPHKIIBH(uint HOGCFNNGDGE)
	{
		if (DFBDKKJLEBI.ContainsKey(HOGCFNNGDGE))
		{
			return DFBDKKJLEBI.get_Item(HOGCFNNGDGE);
		}
		return 1u;
	}

	private bool GJNGIKLFGHC()
	{
		if (LLKBPDMLDIB == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= LLKBPDMLDIB.EFEEKGFGNAF())
		{
			return num < LLKBPDMLDIB.COCEFBFAFOA();
		}
		return false;
	}

	private void LOAAPEHPAML()
	{
		if (DLFKIBNMIEO != null)
		{
			bool flag = Singleton<FDBHFFLALCK>.Instance.EGKOIPLPCNN(MHGMCHFCNEC.BJHIGAPDGBP, 2004u, CCFOGINKHGI: true, OAEFANHMKGK: false);
			IHNLHFLKGJA.gameObject.BOCNBCKMHOI((LNDPGKGBJLC.ContainsKey(2u) && MBBHPHKIIBH(2004u) == 1) & flag);
		}
	}

	private void JMIMJLGFKGJ()
	{
		MFGLPIFMIGD();
		PAEEJMPBEAN();
		LOAAPEHPAML();
		FGNFHCANPFC();
		LLMJEAGCLHA();
		LEOOEHDOJJH();
	}

	private void IDJFLOAMICM()
	{
		KEBGBDJEGAA();
		JGBNOOOGJGC();
		AOOOCJFIEGM();
		JBPKCCPHNCO();
		JMIMJLGFKGJ();
		if (LNMMGEBFIAF == null)
		{
			return;
		}
		long num = long.MaxValue;
		long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (KeyValuePair<uint, uint> item in LNMMGEBFIAF.HOADMGEFGNP)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item.Value);
			if (dataById == null)
			{
				continue;
			}
			if (num2 < dataById.EFEEKGFGNAF())
			{
				long num3 = dataById.EFEEKGFGNAF() - num2;
				if (num > num3)
				{
					num = num3;
				}
			}
			else if (num2 < dataById.COCEFBFAFOA())
			{
				long num4 = dataById.COCEFBFAFOA() - num2;
				if (num > num4)
				{
					num = num4;
				}
			}
		}
		if (LLKBPDMLDIB != null)
		{
			if (num2 < LLKBPDMLDIB.EFEEKGFGNAF())
			{
				long num5 = LLKBPDMLDIB.EFEEKGFGNAF() - num2;
				if (num > num5)
				{
					num = num5;
				}
			}
			else if (num2 < LLKBPDMLDIB.COCEFBFAFOA())
			{
				long num6 = LLKBPDMLDIB.COCEFBFAFOA() - num2;
				if (num > num6)
				{
					num = num6;
				}
			}
		}
		if (num != long.MaxValue)
		{
			DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL((uint)num2);
			uint num7 = 0u;
			num7 = ((dateTime.Hour < NHNKMBPDIMJ) ? (NJLJGIPKOMP.CMICHFAEINJ() + NHNKMBPDIMJ * 3600) : (NJLJGIPKOMP.MLKPLLMDONJ() + NHNKMBPDIMJ * 3600));
			long num8 = num7 - num2;
			if (num > num8)
			{
				num = num8;
			}
		}
		if (num != long.MaxValue)
		{
			num++;
			PEKEFNBJNHJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPHHALPPCME) =>
			{
				IDJFLOAMICM();
			});
		}
	}

	private bool JOOBFFIAAOM(uint OAENJCJJELG)
	{
		if (OAENJCJJELG == 0)
		{
			return true;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= dataById.EFEEKGFGNAF())
		{
			return num < dataById.COCEFBFAFOA();
		}
		return false;
	}

	private void MFGLPIFMIGD()
	{
		uint bOMMPOGHGMC = Singleton<MGAKAMGODCN>.Instance.DGIPNOEPILJ(BBADBPKMNDA, PAOHBBIKMBI.MainTask);
		bool flag = Singleton<MGAKAMGODCN>.Instance.DKOLPJCAEKI(bOMMPOGHGMC);
		MLJOHKMFJLB.LIECKMJFODD((MBBHPHKIIBH(11002u) == 1) & flag);
	}

	private void LLMJEAGCLHA()
	{
		if (LCKIJLBGJKO != null)
		{
			NNIOIEDFNDP.LIECKMJFODD(NNIOIEDFNDP.LEDEDIKLPPG() && MBBHPHKIIBH(3001u) == 1 && Singleton<FDBHFFLALCK>.Instance.FJFFEFJBBGC(LCKIJLBGJKO.IHCHOJFOAAJ));
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JBPKCCPHNCO()
	{
		if (HMJEBGCBKHD == null || HMJEBGCBKHD.Count == 0)
		{
			return;
		}
		for (int i = 0; i < LFOIHIPBHHL.Count; i++)
		{
			LANLKNFDMKP lANLKNFDMKP = HMJEBGCBKHD.get_Item(i);
			if (lANLKNFDMKP != null)
			{
				if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP.NHIJNFCHPLL)))
				{
					LFOIHIPBHHL.get_Item(i).text = JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP.NHIJNFCHPLL);
				}
				if (!string.IsNullOrEmpty(lANLKNFDMKP.DEMILDDLMBN))
				{
					LFOIHIPBHHL.get_Item(i).color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP.DEMILDDLMBN);
				}
			}
		}
		ABOJIDLPCPA(FLLDLIIFMMB, 27);
		ABOJIDLPCPA(IOPKHAFNLHH, 28);
		ABOJIDLPCPA(DCOOCJIPDBO, 29);
		ABOJIDLPCPA(ONELPOEELOJ, 30);
		FLBPBGIMDEG();
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityThemeBMainPanel);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		OHNCCLNPKLH.interactable = MBBHPHKIIBH(2003u) < 3;
		MHCKECCEIAH.DCCGIKDBLPO(OHNCCLNPKLH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (MBBHPHKIIBH(2003u) == 2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!GJNGIKLFGHC())
			{
				NFBLHMMHMHK();
			}
			else if (GLCDGAJLAEF(FFGPCKNOICB.AKJFLNJEBCF, CKNCOAIPHIN: true))
			{
				LOICJOANIAJ();
			}
		};
		BMFLGJDEFJK.interactable = MBBHPHKIIBH(2004u) < 3;
		MHCKECCEIAH.DCCGIKDBLPO(BMFLGJDEFJK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (MBBHPHKIIBH(2004u) == 2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!GJNGIKLFGHC())
			{
				NFBLHMMHMHK();
			}
			else if (GLCDGAJLAEF(DLFKIBNMIEO.AKJFLNJEBCF, CKNCOAIPHIN: true))
			{
				HFIHIHKFJEF();
			}
		};
		ODMAPHHAGMC.interactable = MBBHPHKIIBH(2002u) < 3;
		MHCKECCEIAH.DCCGIKDBLPO(ODMAPHHAGMC).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (MBBHPHKIIBH(2002u) == 2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!GJNGIKLFGHC())
			{
				NFBLHMMHMHK();
			}
			else if (GLCDGAJLAEF(PFDCCGKELDP.AKJFLNJEBCF, CKNCOAIPHIN: true))
			{
				GKJFCHDCGHK();
			}
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		ODMAPHHAGMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Challenge");
		KNIMJPBAKCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Challenge");
		FANECPIEJEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChallengeLocked");
		KMKIPFEEPPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChallengeLocked");
		DFOHAOMJPJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Progress");
		PJINCOKOLNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChallengeProgress");
		BMFLGJDEFJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hard");
		HGBHFDJBHJM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hard");
		NLKBFAMJGGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HardLocked");
		ADFMHJACLBH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardLocked");
		JJBPPLLKIFJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Progress1");
		DCPJCGIPJPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardProgress");
		OHNCCLNPKLH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chapter");
		PEDIPHJIJFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chapter");
		MNLGNCINJFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChapterLocked");
		NEDEEFGPMMH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterLocked");
		PFFGHALBNKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Progress2");
		MBENNEHJCKO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterProgress");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		LEBCAPJDMBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ChallengeRedPoint");
		IHNLHFLKGJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_HardRedPoint");
		CKNJAGNBJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_NormalRedPoint");
		KMEOOOJCPNE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_4");
		FAEOMBFAMOM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_3");
		MCHDKNNBENF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_2");
		BGEHGOPNEIN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_1");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		KBJIHANLOPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg1");
		KOOCLOOAHJL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg2");
		LNGDKHALIPN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg3");
		DIAPNHPGNKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HL");
		JEEKKLCGABF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HL1");
		KGKOPIEMAFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HL2");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		ADNBNCHADCC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo1");
		CINPFFBDKPC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo2");
		DEHMAFFINHG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Lock");
		HBKHFIPNLJI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Lock1");
		DMHMLGJNFDN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Lock2");
		AKBKPCAODFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mental");
		KGHBPKJPODO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Mental");
		ELCLGJDMBID = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Mental");
		OCABBCMFDJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeMain");
		HONKAOLEAIA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TimeMainBg");
		ECMBAMKELPG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DetailDot");
		FLLDLIIFMMB = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutLine_Describe");
		IOPKHAFNLHH = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutLine_Chanllenge");
		DCOOCJIPDBO = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutLine_Hard");
		ONELPOEELOJ = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutLine_Chapter");
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (LCKIJLBGJKO != null)
		{
			Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(BBADBPKMNDA, LCKIJLBGJKO.IHCHOJFOAAJ);
		}
		JMIMJLGFKGJ();
		if (DFPGOIADINN != null)
		{
			DFPGOIADINN.AGHHMENBCAK(IDJOLHPECMD: false);
			DFPGOIADINN.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		KEBGBDJEGAA();
		JGBNOOOGJGC();
		OGPDEKJBIMI();
		AOOOCJFIEGM();
		JBPKCCPHNCO();
		BPEFHFJKFGH();
		OKPJBELFMCG();
	}

	private void HNLPDGOJDPH()
	{
		if (BGEHGOPNEIN.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(BGEHGOPNEIN.transform.GetChild(0).gameObject);
			EHIGMGOAPPP = null;
		}
		if (MCHDKNNBENF.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(MCHDKNNBENF.transform.GetChild(0).gameObject);
			MLJOHKMFJLB = null;
		}
		if (FAEOMBFAMOM.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(FAEOMBFAMOM.transform.GetChild(0).gameObject);
			NNIOIEDFNDP = null;
		}
		if (KMEOOOJCPNE.transform.childCount > 0)
		{
			UnityEngine.Object.Destroy(KMEOOOJCPNE.transform.GetChild(0).gameObject);
			ELCAJCFAOLD = null;
		}
	}

	private void AOOOCJFIEGM()
	{
		LFOIHIPBHHL.Clear();
		LFOIHIPBHHL.Add(MDPHBEDHNFI);
		LFOIHIPBHHL.Add(BENCIODCELI);
		LFOIHIPBHHL.Add(NNIOIEDFNDP.GHANPBPAOJN());
		LFOIHIPBHHL.Add(MLJOHKMFJLB.GHANPBPAOJN());
		LFOIHIPBHHL.Add(EHIGMGOAPPP.GHANPBPAOJN());
		LFOIHIPBHHL.Add(PEDIPHJIJFI);
		LFOIHIPBHHL.Add(NEDEEFGPMMH);
		LFOIHIPBHHL.Add(HGBHFDJBHJM);
		LFOIHIPBHHL.Add(ADFMHJACLBH);
		LFOIHIPBHHL.Add(KNIMJPBAKCP);
		LFOIHIPBHHL.Add(KMKIPFEEPPL);
	}

	private bool GLCDGAJLAEF(RepeatedField<uint> NLPEONEILLN, bool CKNCOAIPHIN = false)
	{
		if (NLPEONEILLN.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < NLPEONEILLN.Length; i++)
		{
			if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(NLPEONEILLN[i]))
			{
				continue;
			}
			if (CKNCOAIPHIN)
			{
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(NLPEONEILLN[i], ignoreEmpty: true);
				if (dataById != null && !string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC)))
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC));
				}
			}
			return false;
		}
		return true;
	}

	private void GKJFCHDCGHK()
	{
		if (PFDCCGKELDP == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		int num = Singleton<MGAKAMGODCN>.Instance.JOOBFFIAAOM(PFDCCGKELDP.PFINJNBFBFG, out var GHCHGFLLMFF);
		if (num == -1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OHCJMPDJEOL(271122, BBADBPKMNDA, 1u, LNMMGEBFIAF.PAPJDGEPNMB), GHCHGFLLMFF));
			return;
		}
		string text = MHCKECCEIAH.DDJAFONMJDC(PFDCCGKELDP.AKJFLNJEBCF);
		if (text.Length > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(text);
			return;
		}
		LNMMGEBFIAF.CBLNPKPJJLD.TryGetValue(2002u, out var value);
		if (value == 2 || value == 3)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		if (num == 1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		LNMMGEBFIAF.JFGMAJNDNND.TryGetValue(2002u, out var value2);
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(value2);
		if (dataById == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(MHGMCHFCNEC.BJHIGAPDGBP, 2002u);
		PMNLBNJDBDB.LMPOGDFLNBF lCHDHKPOFMB = new PMNLBNJDBDB.LMPOGDFLNBF(0, value2, dataById.PFINJNBFBFG, BBADBPKMNDA);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChallengePanel, lCHDHKPOFMB);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		FFKFONAMEED = false;
		EEFBHLHFMCB();
		if (DFPGOIADINN != null)
		{
			DFPGOIADINN.GEOMLFGOEAD();
		}
	}

	public JJCFFMGBEKM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		BBADBPKMNDA = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void EEFBHLHFMCB()
	{
		if (AJKMACMPLPH != null)
		{
			AJKMACMPLPH.OFCHJEBIIKP();
			AJKMACMPLPH = null;
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		if (CEHPAIFMFEJ)
		{
			OKPJBELFMCG();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFKFONAMEED = false;
		EEFBHLHFMCB();
		if (PEKEFNBJNHJ != null)
		{
			PEKEFNBJNHJ.OFCHJEBIIKP();
			PEKEFNBJNHJ = null;
		}
		HNLPDGOJDPH();
		DFPGOIADINN?.MHEEICBDOEE();
		DFPGOIADINN = null;
	}

	public void ONJLICENMKO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint num = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		if (num == FFGPCKNOICB.IHCHOJFOAAJ)
		{
			if (GLCDGAJLAEF(FFGPCKNOICB.AKJFLNJEBCF))
			{
				LNDPGKGBJLC.set_Item(1u, true);
				LANLKNFDMKP lANLKNFDMKP = HMJEBGCBKHD.get_Item(12);
				MBENNEHJCKO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP.NHIJNFCHPLL), 0);
				if (!string.IsNullOrEmpty(lANLKNFDMKP.DEMILDDLMBN))
				{
					MBENNEHJCKO.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP.DEMILDDLMBN);
				}
			}
			MNLGNCINJFB.gameObject.SetActive(value: false);
			PFFGHALBNKH.gameObject.SetActive(value: true);
			FGNFHCANPFC();
		}
		else if (num == DLFKIBNMIEO.IHCHOJFOAAJ)
		{
			if (GLCDGAJLAEF(DLFKIBNMIEO.AKJFLNJEBCF))
			{
				LNDPGKGBJLC.set_Item(2u, true);
				LANLKNFDMKP lANLKNFDMKP2 = HMJEBGCBKHD.get_Item(14);
				DCPJCGIPJPO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP2.NHIJNFCHPLL), 0);
				if (!string.IsNullOrEmpty(lANLKNFDMKP2.DEMILDDLMBN))
				{
					DCPJCGIPJPO.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP2.DEMILDDLMBN);
				}
			}
			NLKBFAMJGGD.gameObject.SetActive(value: false);
			JJBPPLLKIFJ.gameObject.SetActive(value: true);
			LOAAPEHPAML();
		}
		else if (num == PFDCCGKELDP.IHCHOJFOAAJ)
		{
			if (GLCDGAJLAEF(PFDCCGKELDP.AKJFLNJEBCF))
			{
				LNDPGKGBJLC.set_Item(3u, true);
				LANLKNFDMKP lANLKNFDMKP3 = HMJEBGCBKHD.get_Item(16);
				if (lANLKNFDMKP3 != null)
				{
					PJINCOKOLNJ.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(lANLKNFDMKP3.NHIJNFCHPLL), 0);
					if (!string.IsNullOrEmpty(lANLKNFDMKP3.DEMILDDLMBN))
					{
						PJINCOKOLNJ.color = BJELBPNBMGF.JPDCCPKBBJJ(lANLKNFDMKP3.DEMILDDLMBN);
					}
				}
				FANECPIEJEH.gameObject.SetActive(value: false);
				DFOHAOMJPJG.gameObject.SetActive(value: true);
			}
			PAEEJMPBEAN();
		}
		JBPKCCPHNCO();
	}

	private void KEBGBDJEGAA()
	{
		HMJEBGCBKHD = Singleton<MGAKAMGODCN>.Instance.BHPBJNFAEHL(BBADBPKMNDA);
		if (HMJEBGCBKHD.get_Item(11) != null && HMJEBGCBKHD.get_Item(11).DEMILDDLMBN != "")
		{
			AEAEMNGPIFA.color = BJELBPNBMGF.JPDCCPKBBJJ(HMJEBGCBKHD.get_Item(11).DEMILDDLMBN);
			if (NDBFPGHPEOK != null)
			{
				OCABBCMFDJA.color = BJELBPNBMGF.JPDCCPKBBJJ(HMJEBGCBKHD.get_Item(26).DEMILDDLMBN);
			}
		}
		if (HMJEBGCBKHD.Count > 26 && HMJEBGCBKHD.get_Item(26).DEMILDDLMBN != "")
		{
			KGHBPKJPODO.color = BJELBPNBMGF.JPDCCPKBBJJ(HMJEBGCBKHD.get_Item(26).DEMILDDLMBN);
		}
		if (DDBKPCHLJDC == null)
		{
			return;
		}
		string arg = DKPKAKAEJLO.ODOGCFLNIEM(LLKBPDMLDIB.COCEFBFAFOA()).ToString("yyyy.MM.dd/HH:mm");
		if (NDBFPGHPEOK != null)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(NDBFPGHPEOK.COCEFBFAFOA());
			AEAEMNGPIFA.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(HMJEBGCBKHD.get_Item(11).NHIJNFCHPLL), arg);
			OCABBCMFDJA.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(HMJEBGCBKHD.get_Item(26).NHIJNFCHPLL), dateTime.ToString("yyyy.MM.dd/HH:mm"));
		}
		else
		{
			AEAEMNGPIFA.text = "";
			OCABBCMFDJA.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(HMJEBGCBKHD.get_Item(11).NHIJNFCHPLL), arg);
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < DDBKPCHLJDC.FOPMADAGIDE.Count; i++)
		{
			KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(DDBKPCHLJDC.FOPMADAGIDE[i], ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ, ignoreEmpty: true);
			if (dataById2 == null || num < dataById2.EFEEKGFGNAF() || num >= dataById2.COCEFBFAFOA())
			{
				continue;
			}
			MHGMCHFCNEC = dataById;
			LNMMGEBFIAF = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC, ignoreEmpty: true);
			if (LNMMGEBFIAF == null)
			{
				break;
			}
			DFBDKKJLEBI.Clear();
			{
				foreach (KeyValuePair<uint, uint> item in LNMMGEBFIAF.CBLNPKPJJLD)
				{
					DFBDKKJLEBI.set_Item(item.Key, item.Value);
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void MIOMEBNLELI(GameObject PJIBLJBPEAO)
	{
		if (MBBHPHKIIBH(2002u) == 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
		}
		else if (!GJNGIKLFGHC())
		{
			NFBLHMMHMHK();
		}
		else if (GLCDGAJLAEF(PFDCCGKELDP.AKJFLNJEBCF, CKNCOAIPHIN: true))
		{
			GKJFCHDCGHK();
		}
	}

	[CompilerGenerated]
	private void OJCFFEKJEBG(GameObject PJIBLJBPEAO)
	{
		if (MBBHPHKIIBH(2004u) == 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
		}
		else if (!GJNGIKLFGHC())
		{
			NFBLHMMHMHK();
		}
		else if (GLCDGAJLAEF(DLFKIBNMIEO.AKJFLNJEBCF, CKNCOAIPHIN: true))
		{
			HFIHIHKFJEF();
		}
	}

	[CompilerGenerated]
	private void BAFLJBDMFIO(object ACCGGGPIHAM)
	{
		FFKFONAMEED = false;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityThemeBMainPanel);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MLMKNPCIAIB(1910u, ONJLICENMKO);
		MLMKNPCIAIB(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, EDKKFGOPADF);
		Singleton<MGAKAMGODCN>.Instance.BBKJLDMDLAG = BBADBPKMNDA;
		MPCNKJNKGOL();
		LCFLKAMFOBN();
		OGPDEKJBIMI();
		FJNHIPFPBME();
		IDJFLOAMICM();
		BPEFHFJKFGH();
	}

	[CompilerGenerated]
	private void NMKFAONAKEM(GameObject PJIBLJBPEAO)
	{
		if (MBBHPHKIIBH(2003u) == 2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
		}
		else if (!GJNGIKLFGHC())
		{
			NFBLHMMHMHK();
		}
		else if (GLCDGAJLAEF(FFGPCKNOICB.AKJFLNJEBCF, CKNCOAIPHIN: true))
		{
			LOICJOANIAJ();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JMIMJLGFKGJ();
		OKPJBELFMCG();
	}

	private void HFIHIHKFJEF()
	{
		if (DLFKIBNMIEO == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		int num = Singleton<MGAKAMGODCN>.Instance.JOOBFFIAAOM(DLFKIBNMIEO.PFINJNBFBFG, out var GHCHGFLLMFF);
		if (num == -1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OHCJMPDJEOL(271122, BBADBPKMNDA, 1u, LNMMGEBFIAF.PAPJDGEPNMB), GHCHGFLLMFF));
			return;
		}
		string text = MHCKECCEIAH.DDJAFONMJDC(DLFKIBNMIEO.AKJFLNJEBCF);
		if (text.Length > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(text);
			return;
		}
		LNMMGEBFIAF.CBLNPKPJJLD.TryGetValue(2002u, out var value);
		if (value == 2 || value == 3)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
		}
		else if (num == 1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
		}
		else
		{
			KCBFGEINABP(LNMMGEBFIAF.JFGMAJNDNND[2004u], MHGMCHFCNEC.IHCHOJFOAAJ, BBADBPKMNDA, LNMMGEBFIAF.IHCHOJFOAAJ);
		}
	}

	private void LCFLKAMFOBN()
	{
		if (DDBKPCHLJDC != null)
		{
			Color color = ((DDBKPCHLJDC.IAFOPLPHIDP == 1) ? "C9C8CE".AHNBGHIEPGF() : "1A2C33".AHNBGHIEPGF());
			Image component = OMBLGEKENFA.transform.Find("IconNor").GetComponent<Image>();
			Image component2 = EOEFCKDNDBN.transform.Find("IconNor").GetComponent<Image>();
			component.color = color;
			component2.color = color;
		}
	}

	private void OGPDEKJBIMI()
	{
		if (KEHGLNKGCKO.childCount == 0 && HJNJKKJPINC != "")
		{
			string oICLNGFHCKK = $"ActivityTheme_B/Bg/{HJNJKKJPINC}/ActivityThemeBMainPanelBg.prefab";
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false);
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, KEHGLNKGCKO);
				DFPGOIADINN = new JMKANCCDBEM(gameObject2.transform);
			}
		}
	}

	private void MPCNKJNKGOL()
	{
		DDBKPCHLJDC = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA);
		LCKIJLBGJKO = Singleton<MGAKAMGODCN>.Instance.LLMDBLIPCGK(BBADBPKMNDA);
		HJNJKKJPINC = Singleton<MGAKAMGODCN>.Instance.GDCAOPLKHAH(BBADBPKMNDA);
		if (LCKIJLBGJKO != null)
		{
			LLKBPDMLDIB = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(LCKIJLBGJKO.JCBIJCJMMHJ);
			if (LCKIJLBGJKO.ADDDNOBGJDJ != 0)
			{
				NDBFPGHPEOK = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(LCKIJLBGJKO.ADDDNOBGJDJ);
			}
			Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(BBADBPKMNDA, LCKIJLBGJKO.IHCHOJFOAAJ);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void LEOOEHDOJJH()
	{
		if (AEGNFJNAPIH != 0)
		{
			bool flag = Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(LCKIJLBGJKO.IHCHOJFOAAJ, AEGNFJNAPIH);
			ELCAJCFAOLD.LIECKMJFODD(ELCAJCFAOLD.LEDEDIKLPPG() & flag);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public static void KCBFGEINABP(uint JBNLGMDCFFI, uint KDABBICNPDJ, uint BBADBPKMNDA, uint BOCEKKAKHEI, bool ADGCCLLCBMP = false)
	{
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIActivityThemeBChapterPanel))
		{
			Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(KDABBICNPDJ, 2004u);
			Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG = JBNLGMDCFFI;
			Singleton<MGAKAMGODCN>.Instance.AEJLEAOBOGJ((int)JBNLGMDCFFI, 2);
			MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(BOCEKKAKHEI, ignoreEmpty: true);
			FHDOAHMDBEJ.JFPNPECLGFM lCHDHKPOFMB = new FHDOAHMDBEJ.JFPNPECLGFM(ADGCCLLCBMP, BBADBPKMNDA, dataById);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChapterPanel, lCHDHKPOFMB);
		}
	}

	private void BPEFHFJKFGH()
	{
		if (!(HJNJKKJPINC != ""))
		{
			return;
		}
		string cLPIBAHMDDP = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_Deco3";
		GBPKIOJKBPO.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP);
		string cLPIBAHMDDP2 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_Deco1";
		GEJDEBKKECA.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP2);
		string cLPIBAHMDDP3 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_ChallengeBg";
		KBJIHANLOPA.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP3);
		string cLPIBAHMDDP4 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_HardBg";
		KOOCLOOAHJL.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP4);
		string cLPIBAHMDDP5 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_NormalBg";
		LNGDKHALIPN.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP5);
		string cLPIBAHMDDP6 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_ChallengeHL";
		DIAPNHPGNKD.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP6);
		string cLPIBAHMDDP7 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_HardHL";
		JEEKKLCGABF.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP7);
		string cLPIBAHMDDP8 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_NormalHL";
		KGKOPIEMAFF.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP8);
		string cLPIBAHMDDP9 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_ChallengeLogo";
		EFEGNMHMMLE.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP9);
		string cLPIBAHMDDP10 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_HardLogo";
		ADNBNCHADCC.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP10);
		string cLPIBAHMDDP11 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_NormalLogo";
		CINPFFBDKPC.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP11);
		string cLPIBAHMDDP12 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Icon_ActivityThemeBMainPanel_Lock";
		DEHMAFFINHG.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP12);
		HBKHFIPNLJI.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP12);
		DMHMLGJNFDN.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP12);
		string cLPIBAHMDDP13 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_Deco2";
		string cLPIBAHMDDP14 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_Dot";
		HONKAOLEAIA.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP13);
		ECMBAMKELPG.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP14);
		bool flag = false;
		if (MHGMCHFCNEC != null)
		{
			MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(MHGMCHFCNEC.FNFIJGALEAC);
			if (dataById != null && dataById.IHKPHLFBMKJ.TryGetValue(2001u, out var value))
			{
				AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(value);
				if (dataById2 != null && dataById2.IPHJBJOICJD != 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				string cLPIBAHMDDP15 = $"ActivityTheme_B/{HJNJKKJPINC}/Main/Img_ActivityThemeBMainPanel_Mental";
				ELCLGJDMBID.sprite = APCFNMEIDEM.LHHLGGJCKKN(cLPIBAHMDDP15);
			}
		}
		ELCLGJDMBID.KJKHOEOBEPE(flag);
	}

	private void JGBNOOOGJGC()
	{
		BJIBPKGMOME CS_0024_003C_003E8__locals48 = new BJIBPKGMOME();
		CS_0024_003C_003E8__locals48._003C_003E4__this = this;
		bool flag = LNMMGEBFIAF.BHOIKAIOJIH == 3;
		CS_0024_003C_003E8__locals48.subModuleId = 0u;
		foreach (KeyValuePair<uint, uint> item in LNMMGEBFIAF.CMPFLCGJGOL)
		{
			CS_0024_003C_003E8__locals48.subModuleId = item.Key;
		}
		KMEOOOJCPNE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (ELCAJCFAOLD == null)
		{
			LHNGKALMHLN.FEGOPPKBHKH(KMEOOOJCPNE.transform);
		}
		if (CS_0024_003C_003E8__locals48.subModuleId != 0)
		{
			KMEOOOJCPNE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			AEGNFJNAPIH = CS_0024_003C_003E8__locals48.subModuleId;
			if (ELCAJCFAOLD == null)
			{
				ELCAJCFAOLD = new BGODNKHEFPJ(KMEOOOJCPNE.GHHMGPGKEBD());
			}
			ELCAJCFAOLD.JCDBOJLIDBB(BBADBPKMNDA, "Icon_ActivityThemeBMainPanel_Other");
			LNMMGEBFIAF.HOADMGEFGNP.TryGetValue(CS_0024_003C_003E8__locals48.subModuleId, out var value);
			bool lFAFCNAEHPO = !JOOBFFIAAOM(value) || (flag && MBBHPHKIIBH(CS_0024_003C_003E8__locals48.subModuleId) != 1);
			ELCAJCFAOLD.FIPFFCNEBHL(lFAFCNAEHPO);
			if (HMJEBGCBKHD.Count > 25 && HMJEBGCBKHD.get_Item(25).DEMILDDLMBN != "")
			{
				ELCAJCFAOLD.GHANPBPAOJN().color = BJELBPNBMGF.JPDCCPKBBJJ(HMJEBGCBKHD.get_Item(25).DEMILDDLMBN);
				ELCAJCFAOLD.GHANPBPAOJN().text = JPKBLHJDOAI.MEKONCAOKFG(HMJEBGCBKHD.get_Item(25).NHIJNFCHPLL);
			}
			MHCKECCEIAH.DCCGIKDBLPO(ELCAJCFAOLD.MJLBLFMILPK()).onClick = (GameObject go) =>
			{
				if (CS_0024_003C_003E8__locals48._003C_003E4__this.MBBHPHKIIBH(CS_0024_003C_003E8__locals48.subModuleId) == 2)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
				}
				else if (!CS_0024_003C_003E8__locals48._003C_003E4__this.GJNGIKLFGHC())
				{
					CS_0024_003C_003E8__locals48._003C_003E4__this.NFBLHMMHMHK();
				}
				else if (CS_0024_003C_003E8__locals48._003C_003E4__this.MHGMCHFCNEC != null && !CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					uint kDABBICNPDJ = CS_0024_003C_003E8__locals48._003C_003E4__this.MHGMCHFCNEC.BJHIGAPDGBP;
					uint num = CS_0024_003C_003E8__locals48.subModuleId;
					uint num2 = CS_0024_003C_003E8__locals48._003C_003E4__this.DDBKPCHLJDC.BJHIGAPDGBP;
					if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(kDABBICNPDJ, num, out var KNPGPGKIGOM, out var PAPJDGEPNMB))
					{
						uint value3;
						if ((PAPJDGEPNMB & 2) != 0)
						{
							if (CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF != null)
							{
								string format = HOMJKCMHFCE.OHCJMPDJEOL(271122, num2, 1u, CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF.PAPJDGEPNMB);
								string arg = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
								PDOCNHDPILG.DLPJCGHFIBL(string.Format(format, arg));
							}
						}
						else if ((PAPJDGEPNMB & 4) != 0)
						{
							if (CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF != null)
							{
								string format2 = HOMJKCMHFCE.OHCJMPDJEOL(271123, num2, 1u, CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF.PAPJDGEPNMB);
								string arg2 = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
								PDOCNHDPILG.DLPJCGHFIBL(string.Format(format2, arg2));
							}
						}
						else if ((PAPJDGEPNMB & 1) != 0 && CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF.ADMDOAHIKJH.TryGetValue(num, out value3))
						{
							IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(value3);
							if (dataById != null)
							{
								PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
							}
						}
					}
					else
					{
						Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(kDABBICNPDJ, num);
						CS_0024_003C_003E8__locals48._003C_003E4__this.JMIMJLGFKGJ();
						Singleton<FDBHFFLALCK>.Instance.MLGLFNIOIHF(kDABBICNPDJ, num, num2);
					}
				}
			};
		}
		if (EHIGMGOAPPP == null)
		{
			EHIGMGOAPPP = new BGODNKHEFPJ(BGEHGOPNEIN.GHHMGPGKEBD());
		}
		EHIGMGOAPPP.JCDBOJLIDBB(BBADBPKMNDA, "Icon_ActivityThemeBMainPanel_Store");
		CS_0024_003C_003E8__locals48.isEnd_ExchangeShop = flag && MBBHPHKIIBH(11001u) != 1;
		EHIGMGOAPPP.FIPFFCNEBHL(CS_0024_003C_003E8__locals48.isEnd_ExchangeShop);
		if (MLJOHKMFJLB == null)
		{
			MLJOHKMFJLB = new BGODNKHEFPJ(MCHDKNNBENF.GHHMGPGKEBD());
		}
		MLJOHKMFJLB.JCDBOJLIDBB(BBADBPKMNDA, "Icon_ActivityThemeBMainPanel_AchievementQuest");
		CS_0024_003C_003E8__locals48.isEnd_AchieveTask = flag && MBBHPHKIIBH(11002u) != 1;
		MLJOHKMFJLB.FIPFFCNEBHL(CS_0024_003C_003E8__locals48.isEnd_AchieveTask);
		if (NNIOIEDFNDP == null)
		{
			NNIOIEDFNDP = new BGODNKHEFPJ(FAEOMBFAMOM.GHHMGPGKEBD());
		}
		NNIOIEDFNDP.JCDBOJLIDBB(BBADBPKMNDA, "Icon_ActivityThemeBMainPanel_ActivityQuest");
		LNMMGEBFIAF.HOADMGEFGNP.TryGetValue(3001u, out var value2);
		bool flag2 = JOOBFFIAAOM(value2);
		CS_0024_003C_003E8__locals48.isEnd_ExtraActivity = !flag2 || (flag && MBBHPHKIIBH(3001u) != 1);
		NNIOIEDFNDP.FIPFFCNEBHL(CS_0024_003C_003E8__locals48.isEnd_ExtraActivity);
		MHCKECCEIAH.DCCGIKDBLPO(NNIOIEDFNDP.MJLBLFMILPK()).onClick = (GameObject go) =>
		{
			if ((CS_0024_003C_003E8__locals48._003C_003E4__this.MBBHPHKIIBH(3001u) == 2) | CS_0024_003C_003E8__locals48.isEnd_ExtraActivity)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!CS_0024_003C_003E8__locals48._003C_003E4__this.GJNGIKLFGHC())
			{
				CS_0024_003C_003E8__locals48._003C_003E4__this.NFBLHMMHMHK();
			}
			else if (CS_0024_003C_003E8__locals48._003C_003E4__this.MHGMCHFCNEC != null && !CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				AEDMANNPPBB.CDCALLDLHBI lCHDHKPOFMB = new AEDMANNPPBB.CDCALLDLHBI(CS_0024_003C_003E8__locals48._003C_003E4__this.BBADBPKMNDA, CS_0024_003C_003E8__locals48._003C_003E4__this.MHGMCHFCNEC.IHCHOJFOAAJ);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemePreheatPanel, lCHDHKPOFMB);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(MLJOHKMFJLB.MJLBLFMILPK()).onClick = (GameObject go) =>
		{
			if ((CS_0024_003C_003E8__locals48._003C_003E4__this.MBBHPHKIIBH(11002u) == 2) | CS_0024_003C_003E8__locals48.isEnd_AchieveTask)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!CS_0024_003C_003E8__locals48._003C_003E4__this.GJNGIKLFGHC())
			{
				CS_0024_003C_003E8__locals48._003C_003E4__this.NFBLHMMHMHK();
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				uint bOMMPOGHGMC = Singleton<MGAKAMGODCN>.Instance.DGIPNOEPILJ(CS_0024_003C_003E8__locals48._003C_003E4__this.BBADBPKMNDA, PAOHBBIKMBI.MainTask);
				if (!CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF.HOADMGEFGNP.TryGetValue(11002u, out var value3))
				{
					value3 = CS_0024_003C_003E8__locals48._003C_003E4__this.LLKBPDMLDIB.IHCHOJFOAAJ;
				}
				KJENFMDMCBJ.HHJGKOMGPAM lCHDHKPOFMB = new KJENFMDMCBJ.HHJGKOMGPAM(bOMMPOGHGMC, value3);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBAchievementPanel, lCHDHKPOFMB);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(EHIGMGOAPPP.MJLBLFMILPK()).onClick = (GameObject go) =>
		{
			if ((CS_0024_003C_003E8__locals48._003C_003E4__this.MBBHPHKIIBH(11001u) == 2) | CS_0024_003C_003E8__locals48.isEnd_ExchangeShop)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else if (!CS_0024_003C_003E8__locals48._003C_003E4__this.GJNGIKLFGHC())
			{
				CS_0024_003C_003E8__locals48._003C_003E4__this.NFBLHMMHMHK();
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				DNOFCDJCLLM.NDIKHDHNOHK nDIKHDHNOHK = new DNOFCDJCLLM.NDIKHDHNOHK
				{
					BBADBPKMNDA = CS_0024_003C_003E8__locals48._003C_003E4__this.BBADBPKMNDA,
					BHEKHDICDFL = true
				};
				if (CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF != null && CS_0024_003C_003E8__locals48._003C_003E4__this.LNMMGEBFIAF.JFGMAJNDNND.TryGetValue(11001u, out var value3))
				{
					nDIKHDHNOHK.DLPNOHGPCCJ = (int)value3;
				}
				else
				{
					nDIKHDHNOHK.DLPNOHGPCCJ = EJOLJOPPKKH.ActivityExchange.GetHashCode();
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStoreExchangePanel, nDIKHDHNOHK);
			}
		};
		EHIGMGOAPPP.LIECKMJFODD(JPCEOHBHHGJ: false);
	}

	private void EDKKFGOPADF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JGBNOOOGJGC();
		JBPKCCPHNCO();
		JMIMJLGFKGJ();
	}

	private void JHFGNMKEANC(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			AGEJJEAHINA.BGHHJMKEFMD lCHDHKPOFMB = new AGEJJEAHINA.BGHHJMKEFMD(DDBKPCHLJDC.BJHIGAPDGBP, MHGMCHFCNEC.BJHIGAPDGBP);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootEnterPanel, lCHDHKPOFMB);
		}
	}

	private void ABOJIDLPCPA(Outline CPBDFJINNJL, int JFDBEBMJNEE)
	{
		if (HMJEBGCBKHD.Count >= JFDBEBMJNEE + 1)
		{
			Color effectColor = BJELBPNBMGF.JPDCCPKBBJJ(HMJEBGCBKHD.get_Item(JFDBEBMJNEE).DEMILDDLMBN);
			effectColor.a = CPBDFJINNJL.effectColor.a;
			CPBDFJINNJL.effectColor = effectColor;
		}
	}

	private void OKPJBELFMCG()
	{
		EEFBHLHFMCB();
		if (LLKBPDMLDIB == null)
		{
			return;
		}
		HCCFOHLOPNL = (int)(LLKBPDMLDIB.COCEFBFAFOA() - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (HCCFOHLOPNL <= 0 || LNMMGEBFIAF.BHOIKAIOJIH == 3)
		{
			return;
		}
		AJKMACMPLPH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object MDLJCPCEJCM) =>
		{
			if (LNMMGEBFIAF.BHOIKAIOJIH == 3)
			{
				EEFBHLHFMCB();
			}
			else if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= LLKBPDMLDIB.COCEFBFAFOA())
			{
				EEFBHLHFMCB();
				NFBLHMMHMHK();
			}
		}, null, HCCFOHLOPNL);
	}

	private void NFBLHMMHMHK()
	{
		if (!FFKFONAMEED)
		{
			FFKFONAMEED = true;
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(270144), (object ACCGGGPIHAM) =>
			{
				FFKFONAMEED = false;
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityThemeBMainPanel);
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
	}

	[CompilerGenerated]
	private void ONFMDOPLECH(object BPHHALPPCME)
	{
		IDJFLOAMICM();
	}

	private bool CGBMBPCAHFI(uint OAENJCJJELG)
	{
		if (OAENJCJJELG == 0)
		{
			return true;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.COCEFBFAFOA();
	}

	private void LOICJOANIAJ()
	{
		if (FFGPCKNOICB == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		if (LLKBPDMLDIB == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		int num = Singleton<MGAKAMGODCN>.Instance.JOOBFFIAAOM(FFGPCKNOICB.PFINJNBFBFG, out var GHCHGFLLMFF);
		if (num == -1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OHCJMPDJEOL(271122, BBADBPKMNDA, 1u, LNMMGEBFIAF.PAPJDGEPNMB), GHCHGFLLMFF));
			return;
		}
		string text = MHCKECCEIAH.DDJAFONMJDC(FFGPCKNOICB.AKJFLNJEBCF);
		if (text.Length > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(text);
			return;
		}
		LNMMGEBFIAF.CBLNPKPJJLD.TryGetValue(2002u, out var value);
		if (value == 2 || value == 3)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		if (num == 1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(MHGMCHFCNEC.BJHIGAPDGBP, 2003u);
		Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG = LNMMGEBFIAF.JFGMAJNDNND[2003u];
		Singleton<MGAKAMGODCN>.Instance.AEJLEAOBOGJ((int)Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG, 1);
		FHDOAHMDBEJ.JFPNPECLGFM lCHDHKPOFMB = new FHDOAHMDBEJ.JFPNPECLGFM(OBIFHDEBLBB: false, LLKBPDMLDIB.IHCHOJFOAAJ, BBADBPKMNDA, LNMMGEBFIAF);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChapterPanel, lCHDHKPOFMB);
	}

	private void PAEEJMPBEAN()
	{
		if (PFDCCGKELDP != null)
		{
			bool flag = Singleton<MGAKAMGODCN>.Instance.PCJLOLDIPKF(PFDCCGKELDP.IHCHOJFOAAJ);
			LEBCAPJDMBO.gameObject.BOCNBCKMHOI(LNDPGKGBJLC.ContainsKey(3u) && MBBHPHKIIBH(2002u) == 1 && ((Singleton<MGAKAMGODCN>.Instance.ONBAMADCPKL(PFDCCGKELDP.IHCHOJFOAAJ) == -1) | flag));
		}
	}
}
