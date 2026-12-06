using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPCJGBJJCPG
{
	private class JBCHKFKCFPF : GHIOJLFKHME
	{
		private static Dictionary<int, int> NEOKKOOPEAO = new Dictionary<int, int>();

		private PPCJGBJJCPG HMLNIPJIOED;

		private List<List<uint>> LNMFBBADBNL;

		private List<uint> NPJDPHKOPBE;

		private List<DNNNMMFBFAI> JGBKDGIANMN = new List<DNNNMMFBFAI>();

		private AAINJJBBNDM NHAKCFPMDAF;

		public int PLOJGEPEHHL => LNMFBBADBNL.Count;

		public void CADMIGPKNIM()
		{
		}

		private void NFENBNCLNCP(AAINJJBBNDM IAODALOHIHI)
		{
			for (int i = 0; i < PLOJGEPEHHL; i++)
			{
				if (i >= LNMFBBADBNL.Count)
				{
					continue;
				}
				List<uint> list = LNMFBBADBNL.get_Item(i);
				if (list.Count > 0)
				{
					bool flag = false;
					for (int j = 0; j < list.Count; j++)
					{
						if ((Singleton<MGAKAMGODCN>.Instance.KNDNHHNOGIO(list.get_Item(j)) || Singleton<MGAKAMGODCN>.Instance.LHFLOLMCGLG(list.get_Item(j), null, null, HIHEFJJNAHF: true)) && IJEJOMJEOPC(list.get_Item(j)))
						{
							flag = true;
							break;
						}
					}
					bool flag2 = HMLNIPJIOED.LNOMGOGKFOA(list);
					HMLNIPJIOED.ONECOEMFMBH.get_Item(i).OHCIPMJEGKO(flag2 | flag);
				}
				else
				{
					HMLNIPJIOED.ONECOEMFMBH.get_Item(i).OHCIPMJEGKO(KGLHBNLBMMA: false);
				}
			}
		}

		private void DJPICCOBCEJ(int LMOJOLOLOCJ)
		{
			List<uint> nPJDPHKOPBE = NPJDPHKOPBE;
			if (nPJDPHKOPBE.Count > LMOJOLOLOCJ)
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(nPJDPHKOPBE.get_Item(LMOJOLOLOCJ));
				if (dataById == null)
				{
					dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(nPJDPHKOPBE.get_Item(0));
				}
				if (!IJEJOMJEOPC(dataById.IHCHOJFOAAJ))
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(103050));
					return;
				}
				Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG = dataById.IHCHOJFOAAJ;
				Singleton<MGAKAMGODCN>.Instance.JBKGPCBHHIM(1);
				NFENBNCLNCP(dataById);
				APGJKEMDMFI((int)dataById.IHCHOJFOAAJ);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(210010));
			}
		}

		public void OLLMAJKIDEB(int JFDBEBMJNEE, KKDKOCEFJLE GBHEEMBOAEC)
		{
			List<uint> list = LNMFBBADBNL.get_Item(JFDBEBMJNEE);
			if (list.Count > 0)
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(list.get_Item(0));
				GBHEEMBOAEC.MEGBENKDIPG(JPKBLHJDOAI.MEKONCAOKFG(dataById.DDBPIHKDGCM));
				GBHEEMBOAEC.LBDECFBMOMD(DOPNDNCHIAB: true);
				GBHEEMBOAEC.LLJEFMEACHK("Main/Battle/PastEvent/ActivityChapter");
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Battle/PastEvent/ActivityChapter");
			}
			else
			{
				GBHEEMBOAEC.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(103207));
				GBHEEMBOAEC.LBDECFBMOMD(DOPNDNCHIAB: false);
				GBHEEMBOAEC.OHCIPMJEGKO(KGLHBNLBMMA: false);
			}
		}

		private void APGJKEMDMFI(int JBNLGMDCFFI)
		{
			IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(5L);
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
			int num = 1;
			for (int i = 0; i < dataById.GILKJABBCCK.Count; i++)
			{
				if (dataById.GILKJABBCCK[i] == JBNLGMDCFFI)
				{
					num = (int)dataById.FCOKPLKDGLF[i];
					break;
				}
			}
			if (!NEOKKOOPEAO.ContainsKey(num))
			{
				DALANANJKPD dataById3 = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(num);
				KCGABDGICPG dataById4 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById3.FOPMADAGIDE[0], ignoreEmpty: true);
				long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				FIIHKPPPKLA dataById5 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.PFINJNBFBFG, ignoreEmpty: true);
				if (dataById5 != null && num2 >= dataById5.PJGLDKEOBNI && num2 < dataById5.DPNEGCDHJHI)
				{
					MFNFLIEADHP dataById6 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById4.FNFIJGALEAC, ignoreEmpty: true);
					FHDOAHMDBEJ.JFPNPECLGFM lCHDHKPOFMB = new FHDOAHMDBEJ.JFPNPECLGFM(OBIFHDEBLBB: true, dataById2.PFINJNBFBFG, (uint)num, dataById6);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChapterPanel, lCHDHKPOFMB);
				}
			}
		}

		public void FJCKNDEFDKB()
		{
			HMLNIPJIOED.OBGCMINBANM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		private bool IJEJOMJEOPC(uint JBNLGMDCFFI)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI);
			bool result = false;
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ, ignoreEmpty: true);
			if (dataById2 != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById2.PJGLDKEOBNI && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById2.DPNEGCDHJHI)
			{
				result = true;
			}
			return result;
		}

		public void GCOIBHGFMOC()
		{
			HMLNIPJIOED.DPBCLNJDKKG.FNDPOPNPFMI = null;
			HMLNIPJIOED.DPBCLNJDKKG.PLPAJEHLGFB = null;
		}

		public void BNMIMODLHDJ()
		{
			HMLNIPJIOED.OBGCMINBANM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		public void HNFDMIENHJF(int JFDBEBMJNEE)
		{
			NPJDPHKOPBE = LNMFBBADBNL.get_Item(JFDBEBMJNEE);
			if (NPJDPHKOPBE.Count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(270016));
				return;
			}
			NHAKCFPMDAF = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(NPJDPHKOPBE.get_Item(0));
			if (Singleton<MGAKAMGODCN>.Instance.MGIJMDIGAME != 0)
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(Singleton<MGAKAMGODCN>.Instance.MGIJMDIGAME, ignoreEmpty: true);
				if (NHAKCFPMDAF.OAKHFBNLBDF == dataById.OAKHFBNLBDF)
				{
					NHAKCFPMDAF = dataById;
				}
			}
			NFENBNCLNCP(NHAKCFPMDAF);
			int cCFNJIAIHMB = Mathf.Max(4, NPJDPHKOPBE.Count);
			if (HHAPOIFGEMN.NCICHELCNFC())
			{
				cCFNJIAIHMB = 1;
			}
			HMLNIPJIOED.DPBCLNJDKKG.FHFAPLPACHG(cCFNJIAIHMB);
			HMLNIPJIOED.DPBCLNJDKKG.OOBMAFNFHCM();
			HMLNIPJIOED.DPBCLNJDKKG.HDEDIAFPEKN(0);
			HMLNIPJIOED.DPBCLNJDKKG.HCGEOCMKBIB();
		}

		public JBCHKFKCFPF(PPCJGBJJCPG BBMNEBPFMPL)
		{
			HMLNIPJIOED = BBMNEBPFMPL;
			LPGHBBNLIFA();
		}

		private void LDFADJLOHDF(LoopGridViewItem OIAPNLFMIFI)
		{
			DNNNMMFBFAI dNNNMMFBFAI = new DNNNMMFBFAI(OIAPNLFMIFI.transform);
			JGBKDGIANMN.Add(dNNNMMFBFAI);
			OIAPNLFMIFI.DMLAAAJAFLL = dNNNMMFBFAI;
			dNNNMMFBFAI.BIAOPJMJOEO(DJPICCOBCEJ);
		}

		private void LPGHBBNLIFA()
		{
			HMLNIPJIOED.DPBCLNJDKKG.FNDPOPNPFMI = LDFADJLOHDF;
			HMLNIPJIOED.DPBCLNJDKKG.PLPAJEHLGFB = BPNHBNNHAGH;
			LNMFBBADBNL = LNHELKLNKFA.IGIJFCAMENK();
		}

		private void BPNHBNNHAGH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
		{
			if (!(OIAPNLFMIFI.DMLAAAJAFLL is DNNNMMFBFAI dNNNMMFBFAI))
			{
				return;
			}
			dNNNMMFBFAI.OIFFPFCMLCE($"{JFDBEBMJNEE + 1:00}");
			if (JFDBEBMJNEE < NPJDPHKOPBE.Count)
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(NPJDPHKOPBE.get_Item(JFDBEBMJNEE));
				bool flag = false;
				FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ, ignoreEmpty: true);
				if (dataById2 != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById2.PJGLDKEOBNI && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById2.DPNEGCDHJHI)
				{
					flag = true;
				}
				if (flag)
				{
					for (int i = 0; i < dataById.AKJFLNJEBCF.Count; i++)
					{
						if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.AKJFLNJEBCF[i]))
						{
							flag = false;
							break;
						}
					}
				}
				dNNNMMFBFAI.PKBKGFGNFBL(dataById, !flag, NHAKCFPMDAF, JFDBEBMJNEE);
				dNNNMMFBFAI.JDOPPIJILLP(flag && Singleton<MGAKAMGODCN>.Instance.KPMIPLLDNIL(dataById.JCBIJCJMMHJ, dataById.IHCHOJFOAAJ));
			}
			else
			{
				dNNNMMFBFAI.GGMBBFPLMHH(JFDBEBMJNEE);
			}
		}
	}

	private interface GHIOJLFKHME
	{
		int PLOJGEPEHHL { get; }

		void HNFDMIENHJF(int JFDBEBMJNEE);

		void FJCKNDEFDKB();

		void BNMIMODLHDJ();

		void CADMIGPKNIM();

		void GCOIBHGFMOC();

		void OLLMAJKIDEB(int JFDBEBMJNEE, KKDKOCEFJLE GBHEEMBOAEC);
	}

	private class KPOELLMEGLM : GHIOJLFKHME
	{
		private static uint GENMPAJKHPB = 0u;

		private static Dictionary<uint, int> EMEPDIHNFMH = new Dictionary<uint, int>
		{
			{ 1u, 655001 },
			{ 2u, 655002 }
		};

		private static Dictionary<uint, string> OGBJILHIJCK = new Dictionary<uint, string>
		{
			{ 1u, "Img_Branch_ChrChallenge_2" },
			{ 2u, "Img_Branch_ChrChallenge_1" }
		};

		private PPCJGBJJCPG HMLNIPJIOED;

		private List<KHJCKAEIBGJ> KFMNMGDAEKE;

		private Dictionary<uint, uint> OEMMPLCEBDA = new Dictionary<uint, uint>();

		private int AFAIAHOHDHJ = -1;

		private List<uint> PMCHLKJGHLP = new List<uint>();

		public int PLOJGEPEHHL => KFMNMGDAEKE.Count;

		private void OGBFJLHNIBP(GameObject ILBHDFODPJI)
		{
			NGCHAJCANOD.FPDDFMJAHLN lCHDHKPOFMB = new NGCHAJCANOD.FPDDFMJAHLN
			{
				ILGBDNIJIBM = KFMNMGDAEKE.get_Item(AFAIAHOHDHJ).NLCEOGLCJCH
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPastActivityAchievementPanel, lCHDHKPOFMB);
		}

		public void BNMIMODLHDJ()
		{
			HMLNIPJIOED.MEGLBOIBCOC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		private void LPGHBBNLIFA()
		{
			KFMNMGDAEKE = LKPKEOCIFAI.PMFGEMHKDJF.GetList();
			KFMNMGDAEKE.Sort((KHJCKAEIBGJ l, KHJCKAEIBGJ r) => l.NLCEOGLCJCH.CompareTo(r.NLCEOGLCJCH));
			HMLNIPJIOED.ODHBCHFBNMC.FNDPOPNPFMI = MLGCMECEJEL;
			HMLNIPJIOED.ODHBCHFBNMC.PLPAJEHLGFB = JHJAMDLPNMJ;
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(HMLNIPJIOED.KDEMAJJJEIA);
			buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Combine(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(OGBFJLHNIBP));
		}

		public KPOELLMEGLM(PPCJGBJJCPG BBMNEBPFMPL)
		{
			HMLNIPJIOED = BBMNEBPFMPL;
			LPGHBBNLIFA();
		}

		public void CADMIGPKNIM()
		{
			PFHBPFJNJOI(GENMPAJKHPB);
		}

		public void GCOIBHGFMOC()
		{
			HMLNIPJIOED.ODHBCHFBNMC.FNDPOPNPFMI = null;
			HMLNIPJIOED.ODHBCHFBNMC.PLPAJEHLGFB = null;
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(HMLNIPJIOED.KDEMAJJJEIA);
			buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Remove(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(OGBFJLHNIBP));
			ECHANFPKJCK(AFAIAHOHDHJ);
		}

		private void MLGCMECEJEL(LoopGridViewItem OIAPNLFMIFI)
		{
			KCBCJNFLHMD kCBCJNFLHMD = (KCBCJNFLHMD)(OIAPNLFMIFI.DMLAAAJAFLL = new KCBCJNFLHMD(OIAPNLFMIFI.transform));
			kCBCJNFLHMD.JHMPJCBCGLM(CFHIPHDPNFF);
		}

		private void JHJAMDLPNMJ(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
		{
			if (OIAPNLFMIFI.DMLAAAJAFLL is KCBCJNFLHMD kCBCJNFLHMD)
			{
				kCBCJNFLHMD.PKBKGFGNFBL(PMCHLKJGHLP.get_Item(JFDBEBMJNEE));
				kCBCJNFLHMD.LIECKMJFODD(Singleton<IFJDJAGJNEB>.Instance.HPIBHMKLOAG(PMCHLKJGHLP.get_Item(JFDBEBMJNEE)));
				if (OGBJILHIJCK.TryGetValue(KFMNMGDAEKE.get_Item(AFAIAHOHDHJ).NLCEOGLCJCH, out var value))
				{
					kCBCJNFLHMD.HACMGHNIMIE(APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/BattleIndexBg", value));
				}
			}
		}

		private void ECHANFPKJCK(int JFDBEBMJNEE)
		{
			if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < KFMNMGDAEKE.Count)
			{
				for (int i = 0; i < KFMNMGDAEKE.get_Item(JFDBEBMJNEE).BJHIGAPDGBP.Count; i++)
				{
					Singleton<IFJDJAGJNEB>.Instance.PFKMCJFHFIP(KFMNMGDAEKE.get_Item(JFDBEBMJNEE).BJHIGAPDGBP[i]);
				}
			}
		}

		private void PFHBPFJNJOI(uint IHCHOJFOAAJ)
		{
			int jFDBEBMJNEE = 0;
			for (int i = 0; i < PMCHLKJGHLP.Count; i++)
			{
				if (PMCHLKJGHLP.get_Item(i) == IHCHOJFOAAJ)
				{
					jFDBEBMJNEE = i;
					break;
				}
			}
			HMLNIPJIOED.ODHBCHFBNMC.CHMBEHKCGJE(jFDBEBMJNEE);
		}

		private void CFHIPHDPNFF(uint IHCHOJFOAAJ)
		{
			CMBFPNALIKG dataById = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(IHCHOJFOAAJ);
			OEMMPLCEBDA.set_Item(KFMNMGDAEKE.get_Item(AFAIAHOHDHJ).NLCEOGLCJCH, IHCHOJFOAAJ);
			if (dataById.PAPJDGEPNMB == 1)
			{
				EEMGOEADEHD eEMGOEADEHD = new EEMGOEADEHD
				{
					HADLJHNHFNC = dataById.FCOKPLKDGLF,
					BMPLGGHLLKL = IHCHOJFOAAJ
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrChallengeMainBPanel, eEMGOEADEHD);
			}
			else if (dataById.PAPJDGEPNMB == 2)
			{
				EEMGOEADEHD eEMGOEADEHD2 = new EEMGOEADEHD
				{
					HADLJHNHFNC = dataById.FCOKPLKDGLF,
					BMPLGGHLLKL = IHCHOJFOAAJ
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrChallengeMainPanel, eEMGOEADEHD2);
			}
			ECHANFPKJCK(AFAIAHOHDHJ);
			GENMPAJKHPB = IHCHOJFOAAJ;
		}

		public void FJCKNDEFDKB()
		{
			HMLNIPJIOED.MEGLBOIBCOC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public void HNFDMIENHJF(int JFDBEBMJNEE)
		{
			if (AFAIAHOHDHJ >= 0 && AFAIAHOHDHJ < KFMNMGDAEKE.Count)
			{
				int index = (int)(HMLNIPJIOED.ODHBCHFBNMC.PMJBFFBCHJI * (float)(PMCHLKJGHLP.Count - 1));
				OEMMPLCEBDA.set_Item(KFMNMGDAEKE.get_Item(AFAIAHOHDHJ).NLCEOGLCJCH, PMCHLKJGHLP.get_Item(index));
				ECHANFPKJCK(AFAIAHOHDHJ);
			}
			AFAIAHOHDHJ = JFDBEBMJNEE;
			PMCHLKJGHLP.Clear();
			PMCHLKJGHLP.AddRange(KFMNMGDAEKE.get_Item(AFAIAHOHDHJ).BJHIGAPDGBP);
			PMCHLKJGHLP.Sort((uint l, uint r) =>
			{
				CMBFPNALIKG dataById4 = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(l);
				CMBFPNALIKG dataById5 = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(r);
				return -dataById4.HDLBLNMJEIF.CompareTo(dataById5.HDLBLNMJEIF);
			});
			HMLNIPJIOED.ODHBCHFBNMC.FHFAPLPACHG(PMCHLKJGHLP.Count);
			HMLNIPJIOED.ODHBCHFBNMC.OOBMAFNFHCM();
			if (OEMMPLCEBDA.TryGetValue(KFMNMGDAEKE.get_Item(AFAIAHOHDHJ).NLCEOGLCJCH, out var value))
			{
				PFHBPFJNJOI(value);
			}
			else
			{
				HMLNIPJIOED.ODHBCHFBNMC.CHMBEHKCGJE(0);
			}
			HMLNIPJIOED.ODHBCHFBNMC.HCGEOCMKBIB();
			int num = 0;
			int num2 = 0;
			for (int num3 = 0; num3 < PMCHLKJGHLP.Count; num3++)
			{
				CMBFPNALIKG dataById = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(PMCHLKJGHLP.get_Item(num3));
				OKMGEHFELJB dataById2 = LKPKEOCIFAI.KCHHLMOHPOM.GetDataById(dataById.FCOKPLKDGLF);
				if (dataById2 == null)
				{
					continue;
				}
				RepeatedField<uint> repeatedField = dataById2.IDKCAJBPGAD;
				for (int num4 = 0; num4 < repeatedField.Count; num4++)
				{
					uint num5 = repeatedField[num4];
					HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num5);
					OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num5);
					if (dataById3.EODFAJBFABI.Count > 0)
					{
						num += (int)oJKLJBHFLLF.IFLDLMDLHID;
						num2 += dataById3.EODFAJBFABI.Count;
						continue;
					}
					if (oJKLJBHFLLF.IGAHIEELFOG > 0)
					{
						num++;
					}
					num2++;
				}
			}
			int num6 = ((num2 > 0) ? (num * 100 / num2) : 0);
			HMLNIPJIOED.AMFPGGLMNAH.text = HOMJKCMHFCE.OEFJKLGKDEC(655004, num6);
			HMLNIPJIOED.AGOKBDPADPF.fillAmount = (float)num6 / 100f;
			HMLNIPJIOED.GLKDLHCHEIK.Rewind();
			HMLNIPJIOED.GLKDLHCHEIK.Play();
			UIRedPointWatcher.FNHOIPPPNIL(HMLNIPJIOED.KDEMAJJJEIA.transform.Find("Root/Trans_RedPoint"), DIMDDAKHCEB.JBLGPBCFJFH(KFMNMGDAEKE.get_Item(AFAIAHOHDHJ).NLCEOGLCJCH));
		}

		public void OLLMAJKIDEB(int JFDBEBMJNEE, KKDKOCEFJLE GBHEEMBOAEC)
		{
			uint num = KFMNMGDAEKE.get_Item(JFDBEBMJNEE).NLCEOGLCJCH;
			GBHEEMBOAEC.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(EMEPDIHNFMH.get_Item(num)));
			GBHEEMBOAEC.LBDECFBMOMD(DOPNDNCHIAB: true);
			GBHEEMBOAEC.LLJEFMEACHK(DIMDDAKHCEB.BDJKEFIIEMC(num));
		}
	}

	public List<KKDKOCEFJLE> ONECOEMFMBH = new List<KKDKOCEFJLE>();

	public int MMNKMDNMDCA = -1;

	private Dictionary<uint, bool> FJKLGDGIKAF;

	private AAINJJBBNDM IAODALOHIHI;

	private List<GHIOJLFKHME> MIHNBDFDCCD;

	private GHIOJLFKHME CEBCBOCIBMN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HFGHFMJGDEH;

	private ScrollListChild FBINIAKODIG;

	private RectTransform OBGCMINBANM;

	private RectTransform MEGLBOIBCOC;

	private SuperGridScrollerController DPBCLNJDKKG;

	private SuperGridScrollerController ODHBCHFBNMC;

	private Text AMFPGGLMNAH;

	private Image AGOKBDPADPF;

	private Animation GLKDLHCHEIK;

	private Button KDEMAJJJEIA;

	private void NKMKAMAAGBN(GHIOJLFKHME DGMCLCNDLJD, int MKEMAJFGGCH)
	{
		for (int i = 0; i < DGMCLCNDLJD.PLOJGEPEHHL; i++)
		{
			KKDKOCEFJLE kKDKOCEFJLE = null;
			if (i + MKEMAJFGGCH < ONECOEMFMBH.Count)
			{
				kKDKOCEFJLE = ONECOEMFMBH.get_Item(i + MKEMAJFGGCH);
			}
			else
			{
				kKDKOCEFJLE = new KKDKOCEFJLE(FBINIAKODIG.JBJILGPFMHJ());
				kKDKOCEFJLE.BAHDPAGAJBN(i + MKEMAJFGGCH, OICBBCENBPF);
				ONECOEMFMBH.Add(kKDKOCEFJLE);
			}
			kKDKOCEFJLE.AGHHMENBCAK(IDJOLHPECMD: true);
			DGMCLCNDLJD.OLLMAJKIDEB(i, kKDKOCEFJLE);
		}
	}

	private void LPEMFECFDKJ(int PCHDAEBJACK = 0)
	{
		int num = 0;
		for (int i = 0; i < MIHNBDFDCCD.Count; i++)
		{
			NKMKAMAAGBN(MIHNBDFDCCD.get_Item(i), num);
			num += MIHNBDFDCCD.get_Item(i).PLOJGEPEHHL;
		}
		HNFDMIENHJF(PCHDAEBJACK);
	}

	public PPCJGBJJCPG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MMNKMDNMDCA = -1;
		BECGLGNGOJH();
		CMKBEIDNBFJ();
		LPEMFECFDKJ();
	}

	public void FALCDMCOLAO()
	{
	}

	private void HNFDMIENHJF(int JFDBEBMJNEE)
	{
		LAPJKEEMGFK(JFDBEBMJNEE);
		for (int i = 0; i < MIHNBDFDCCD.Count; i++)
		{
			GHIOJLFKHME gHIOJLFKHME = MIHNBDFDCCD.get_Item(i);
			if (JFDBEBMJNEE < 0)
			{
				gHIOJLFKHME.BNMIMODLHDJ();
			}
			else if (JFDBEBMJNEE < MIHNBDFDCCD.get_Item(i).PLOJGEPEHHL)
			{
				gHIOJLFKHME.FJCKNDEFDKB();
				gHIOJLFKHME.HNFDMIENHJF(JFDBEBMJNEE);
				CEBCBOCIBMN = gHIOJLFKHME;
				JFDBEBMJNEE = -1;
			}
			else
			{
				gHIOJLFKHME.BNMIMODLHDJ();
				JFDBEBMJNEE -= gHIOJLFKHME.PLOJGEPEHHL;
			}
		}
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < ONECOEMFMBH.Count; i++)
		{
			UnityEngine.Object.Destroy(ONECOEMFMBH.get_Item(i).IIOABMACGMK.gameObject);
		}
		for (int j = 0; j < MIHNBDFDCCD.Count; j++)
		{
			MIHNBDFDCCD.get_Item(j).GCOIBHGFMOC();
		}
		MIHNBDFDCCD.Clear();
		ONECOEMFMBH.Clear();
		MMNKMDNMDCA = -1;
	}

	private bool LNOMGOGKFOA(List<uint> CJNGNFKPNBF)
	{
		bool flag = Singleton<MGAKAMGODCN>.Instance.PHLCHDNBAPN() < 0;
		if (flag)
		{
			return flag;
		}
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(CJNGNFKPNBF.get_Item(i));
			bool flag2 = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(dataById.IHCHOJFOAAJ) != 0;
			if (flag2)
			{
				return flag2;
			}
			AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(dataById.PLGKAFHKBCB, 2u);
			bool flag3 = Singleton<MGAKAMGODCN>.Instance.ONBAMADCPKL(aAINJJBBNDM.BJHIGAPDGBP) == -1 && aAINJJBBNDM.NLCEOGLCJCH != 3;
			if (flag3)
			{
				return flag3;
			}
			bool flag4 = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(aAINJJBBNDM.IHCHOJFOAAJ) != 0;
			if (flag4)
			{
				return flag4;
			}
		}
		return false;
	}

	public void CADMIGPKNIM()
	{
		CMKBEIDNBFJ();
		LPEMFECFDKJ(Singleton<MGAKAMGODCN>.Instance.AKBNDGNOHLH);
		CEBCBOCIBMN.CADMIGPKNIM();
	}

	private void CMKBEIDNBFJ()
	{
		FJKLGDGIKAF = new Dictionary<uint, bool>();
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(5L);
		if (dataById == null || dataById.GILKJABBCCK.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < dataById.GILKJABBCCK.Count; i++)
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.GILKJABBCCK[i]);
			if (dataById2 == null)
			{
				continue;
			}
			List<AAINJJBBNDM> list = dataById2.BIPPGFMJDIN();
			for (int j = 0; j < list.Count; j++)
			{
				AAINJJBBNDM aAINJJBBNDM = list.get_Item(j);
				FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(aAINJJBBNDM.JCBIJCJMMHJ, ignoreEmpty: true);
				FJKLGDGIKAF.set_Item(aAINJJBBNDM.IHCHOJFOAAJ, true);
				if (dataById3 != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById3.PJGLDKEOBNI && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById3.DPNEGCDHJHI)
				{
					FJKLGDGIKAF.set_Item(aAINJJBBNDM.IHCHOJFOAAJ, false);
				}
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BECGLGNGOJH()
	{
		MIHNBDFDCCD = new List<GHIOJLFKHME>();
		MIHNBDFDCCD.Add(new JBCHKFKCFPF(this));
		MIHNBDFDCCD.Add(new KPOELLMEGLM(this));
	}

	private void LAPJKEEMGFK(int JFDBEBMJNEE)
	{
		if (MMNKMDNMDCA != JFDBEBMJNEE)
		{
			MMNKMDNMDCA = JFDBEBMJNEE;
			for (int i = 0; i < ONECOEMFMBH.Count; i++)
			{
				ONECOEMFMBH.get_Item(i).HHHDLJNKFDF(JFDBEBMJNEE != i);
			}
		}
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		Singleton<MGAKAMGODCN>.Instance.AKBNDGNOHLH = JFDBEBMJNEE;
		HNFDMIENHJF(JFDBEBMJNEE);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		FBINIAKODIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_Tab");
		OBGCMINBANM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PastChapterRoot");
		MEGLBOIBCOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PastStagesRoot");
		DPBCLNJDKKG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_PastChapter");
		ODHBCHFBNMC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_PastStages");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		GLKDLHCHEIK = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAni_PastStages");
		KDEMAJJJEIA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_StagesTask");
	}

	private void OICBBCENBPF(int LMOJOLOLOCJ)
	{
		JANJCJEIHJC(LMOJOLOLOCJ);
	}
}
