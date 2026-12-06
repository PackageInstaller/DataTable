using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using GF2.Battle.Meta;
using GF2.Data;
using GF2.FixedMath;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNOIKLMHKHD
{
	private class EDFLNCHBDMJ
	{
		public struct IJAHPKNKNDH
		{
			public uint JGHOMMNALCB;

			public uint CMIJCFHPPEM;

			public uint KFDJDIHPHNJ;
		}

		private class LABHEJOJLEM
		{
			public GNOIKLMHKHD OEDKFDEJBOP;

			private Transform IIHMKDNGOAA;

			private Text ALMMPFIOPIG;

			private Text GDHGEMNKJBC;

			private Text MDAFFBKLJLD;

			private GameObject BKANLOJNPCJ;

			private CanvasGroup MNEOFADJMDJ;

			private Animator OKFLJFIDGIM;

			public Transform MEEDMDMIPFM => IIHMKDNGOAA;

			public void IPFLEELCCJC(bool JMIBAFKJDJF)
			{
				MNEOFADJMDJ.alpha = (JMIBAFKJDJF ? 1 : 0);
			}

			private void LPGHBBNLIFA()
			{
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				ALMMPFIOPIG = component.GMBACJEEACH<Text>("mText_Name");
				GDHGEMNKJBC = component.GMBACJEEACH<Text>("mText_Info");
				MDAFFBKLJLD = component.GMBACJEEACH<Text>("mText_Num");
				BKANLOJNPCJ = component.GMBACJEEACH<Transform>("mTrans_Line").gameObject;
				MNEOFADJMDJ = BKANLOJNPCJ.GetComponent<CanvasGroup>();
				OKFLJFIDGIM = IIHMKDNGOAA.GetComponent<Animator>();
			}

			public LABHEJOJLEM(Transform IIHMKDNGOAA, GNOIKLMHKHD AICPCBCHAFD)
			{
				this.IIHMKDNGOAA = IIHMKDNGOAA;
				OEDKFDEJBOP = AICPCBCHAFD;
				LPGHBBNLIFA();
			}

			public void PKBKGFGNFBL(IJAHPKNKNDH OIAPNLFMIFI, bool MOBNFABGCLI)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(OIAPNLFMIFI.CMIJCFHPPEM);
				if (dataById != null)
				{
					ALMMPFIOPIG.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				}
				DHNPOBCKALI dataById2 = LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(OIAPNLFMIFI.KFDJDIHPHNJ);
				if (dataById2 != null)
				{
					GDHGEMNKJBC.text = dataById2.HKEDGKKJJJN.EFBNCCHMFCE;
				}
				MDAFFBKLJLD.text = OIAPNLFMIFI.JGHOMMNALCB.ToString();
				OKFLJFIDGIM.HHPJPPAPFEG("Bool", MOBNFABGCLI);
			}
		}

		[CompilerGenerated]
		private sealed class ICCHPAALHIC
		{
			public JPFDABOIMFF curTeam;

			public JABKANNGELA primalGunData;

			public EDFLNCHBDMJ _003C_003E4__this;

			internal void CHAGHEBJPFD(object obj)
			{
				curTeam.NDHMMAOAIGH.HPPAFMDLCNE(primalGunData);
				curTeam.NDHMMAOAIGH.GCAJCAIMMKM(curTeam.NDHMMAOAIGH, curTeam.DPCKILMDLDD, _003C_003E4__this.GFBIILCJGEK.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				_003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}

			public ICCHPAALHIC()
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

		public GNOIKLMHKHD OEDKFDEJBOP;

		private NPFDGADPDPA IIHMKDNGOAA;

		private IICHMKNFKGC IIFFPDCJOJJ;

		private COBCMAMFFNC GFBIILCJGEK;

		private List<LABHEJOJLEM> OFJKJKKKONM = new List<LABHEJOJLEM>();

		private Text MMACMFAFNKK;

		private Transform NPFEDHFPJLK;

		private Transform KKAIMPNNAAA;

		private Text ECMBBPGCOMH;

		private Transform COAIHBDKOAB;

		private Image ADBMNADOLAN;

		private Text DAFGLEAALNA;

		private Transform CKOJACELIFI;

		private Button DDEOABANBJP;

		private Transform GNPGOPHJAFL;

		private Transform MNPFLMBDKEK;

		private ScrollRect LCEDOOCNOGD;

		private Transform JNJGFMJKPNC;

		private GameObject AOEKDJEGFPJ;

		private List<IJAHPKNKNDH> OIDPLKLOPHH = new List<IJAHPKNKNDH>();

		private bool AGPAGCKGKOO;

		private Transform DCODCACGAAB;

		private Button FMKDOMIFHGO;

		private Transform INGKAPJMPCL;

		private Text KPPJMBJHOID;

		private void KNNAMIDAABA()
		{
			if (GFBIILCJGEK == null || !GFBIILCJGEK.HJGOHFIHMLA() || !Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				DCODCACGAAB.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			bool jLDANEKNAAH = false;
			if (Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				foreach (GGABKPMIJAH item in jPFDABOIMFF.PEMGGLMMMJE)
				{
					if (item.MKBACBHADCP && item.IHCHOJFOAAJ == GFBIILCJGEK.ILPBKBJOJJO)
					{
						jLDANEKNAAH = true;
					}
				}
			}
			DCODCACGAAB.KJKHOEOBEPE(jLDANEKNAAH);
		}

		public void PKBKGFGNFBL(COBCMAMFFNC MIOMIMFHMJI)
		{
			GFBIILCJGEK = MIOMIMFHMJI;
			IIFFPDCJOJJ = MIOMIMFHMJI?.GCIOIBPMONH;
			NGANOFOECID();
			KNNAMIDAABA();
			FJCKNDEFDKB();
		}

		private void DAOFHAAOEHN(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if (AGPAGCKGKOO)
			{
				JCKIOLHOAJA();
				AGPAGCKGKOO = false;
			}
		}

		public void EPNNNCCGOGF()
		{
			foreach (LABHEJOJLEM item in OFJKJKKKONM)
			{
				item.MEEDMDMIPFM.gameObject.SetActive(value: false);
			}
		}

		public void GCOIBHGFMOC()
		{
			OIDPLKLOPHH.Clear();
			foreach (LABHEJOJLEM item in OFJKJKKKONM)
			{
				UnityEngine.Object.Destroy(item.MEEDMDMIPFM.gameObject);
			}
			Singleton<MessageSystemEx>.Instance.AddListener(101215u, DAOFHAAOEHN);
		}

		private LABHEJOJLEM EPLNCAIBAKN(int LMOJOLOLOCJ)
		{
			LABHEJOJLEM lABHEJOJLEM = null;
			if (OFJKJKKKONM.Count <= LMOJOLOLOCJ)
			{
				lABHEJOJLEM = new LABHEJOJLEM(UnityEngine.Object.Instantiate(AOEKDJEGFPJ.transform, GNPGOPHJAFL.transform), OEDKFDEJBOP);
				OFJKJKKKONM.Add(lABHEJOJLEM);
			}
			else
			{
				lABHEJOJLEM = OFJKJKKKONM.get_Item(LMOJOLOLOCJ);
			}
			return lABHEJOJLEM;
		}

		private void JOLABLNNLPK()
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		}

		public EDFLNCHBDMJ(NPFDGADPDPA IIHMKDNGOAA, GNOIKLMHKHD AICPCBCHAFD)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			OEDKFDEJBOP = AICPCBCHAFD;
			LuaBindingNew component = IIHMKDNGOAA.AGONIMAACBA.GetComponent<LuaBindingNew>();
			CKOJACELIFI = component.GMBACJEEACH<Transform>("mBtnChange");
			DDEOABANBJP = CKOJACELIFI.GetComponent<UIContainer>().BAELAHFIHKD();
			DDEOABANBJP.onClick.RemoveAllListeners();
			DDEOABANBJP.onClick.AddListener(MPFJKKAMMKN);
			GNPGOPHJAFL = component.GMBACJEEACH<Transform>("mGrpInfoContent");
			MNPFLMBDKEK = component.GMBACJEEACH<Transform>("mGrpList");
			LCEDOOCNOGD = MNPFLMBDKEK.GetComponent<ScrollRect>();
			JNJGFMJKPNC = component.GMBACJEEACH<Transform>("mGrpEmpty");
			AOEKDJEGFPJ = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("CombatAIListItem.prefab", MOAEJIFDJCF: false);
			DCODCACGAAB = component.GMBACJEEACH<Transform>("mTransRec");
			FMKDOMIFHGO = component.GMBACJEEACH<Button>("mBtnRec");
			INGKAPJMPCL = component.GMBACJEEACH<Transform>("mGrpTitle");
			KPPJMBJHOID = component.GMBACJEEACH<Text>("mTextTitle");
			FMKDOMIFHGO.onClick.RemoveAllListeners();
			FMKDOMIFHGO.onClick.AddListener(BBBNDMOMMLP);
			Singleton<MessageSystemEx>.Instance.AddListener(101215u, DAOFHAAOEHN);
		}

		private void OOBMAFNFHCM()
		{
			if (IIFFPDCJOJJ != null && IIFFPDCJOJJ.EOGOGNBFFAG != null)
			{
				_ = IIFFPDCJOJJ.NLMMHHLJCED;
				uint num = IIFFPDCJOJJ.NLMMHHLJCED & 0xFF;
				OIDPLKLOPHH.Clear();
				uint num2 = 1u;
				if (IIFFPDCJOJJ.EOGOGNBFFAG.Count > 0 && IIFFPDCJOJJ.EOGOGNBFFAG.TryGetValue(num, out var value))
				{
					foreach (MLMMPABNOGP item2 in value.PCADMFCELAG)
					{
						if (item2.LPCOIPPACDF())
						{
							IJAHPKNKNDH item = new IJAHPKNKNDH
							{
								CMIJCFHPPEM = MGBILBPFPJF.BOEJKPDMCBH(item2),
								KFDJDIHPHNJ = item2.GBLJBBBJGDH(),
								JGHOMMNALCB = num2
							};
							num2++;
							OIDPLKLOPHH.Add(item);
						}
					}
				}
				EPNNNCCGOGF();
				if (OIDPLKLOPHH.Count == 0)
				{
					MNPFLMBDKEK.KJKHOEOBEPE(JLDANEKNAAH: false);
					JNJGFMJKPNC.KJKHOEOBEPE(JLDANEKNAAH: true);
					INGKAPJMPCL.KJKHOEOBEPE(JLDANEKNAAH: false);
					return;
				}
				MNPFLMBDKEK.KJKHOEOBEPE(JLDANEKNAAH: true);
				JNJGFMJKPNC.KJKHOEOBEPE(JLDANEKNAAH: false);
				int num3 = -1;
				if (GFBIILCJGEK != null && GFBIILCJGEK.OBIFKEOGCFF())
				{
					num3 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.FGCKOIFMBFB.INNFKJGBLEA(GFBIILCJGEK.BJHIGAPDGBP);
				}
				for (int i = 0; i < OIDPLKLOPHH.Count; i++)
				{
					LABHEJOJLEM lABHEJOJLEM = EPLNCAIBAKN(i);
					Transform transform = lABHEJOJLEM.MEEDMDMIPFM;
					if ((object)transform != null)
					{
						transform.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
					}
					lABHEJOJLEM.PKBKGFGNFBL(MOBNFABGCLI: (num == 3) & (num3 % OIDPLKLOPHH.Count == i), OIAPNLFMIFI: OIDPLKLOPHH.get_Item(i));
				}
				if (LCEDOOCNOGD != null)
				{
					LCEDOOCNOGD.verticalNormalizedPosition = 1f;
				}
				INGKAPJMPCL.KJKHOEOBEPE(num > 1);
				switch (num)
				{
				case 2u:
					KPPJMBJHOID.text = HOMJKCMHFCE.OEFJKLGKDEC(580071);
					break;
				case 3u:
					KPPJMBJHOID.text = HOMJKCMHFCE.OEFJKLGKDEC(580070);
					break;
				}
			}
			else
			{
				MNPFLMBDKEK.KJKHOEOBEPE(JLDANEKNAAH: false);
				INGKAPJMPCL.KJKHOEOBEPE(JLDANEKNAAH: false);
				JNJGFMJKPNC.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}

		public void FJCKNDEFDKB()
		{
			OOBMAFNFHCM();
		}

		private void MPFJKKAMMKN()
		{
			if (GFBIILCJGEK is BLBFPDKPFPM bLBFPDKPFPM)
			{
				Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = false;
				MGBILBPFPJF.PNEEKJLPBCF(bLBFPDKPFPM.EOICOPLMKAL, IIFFPDCJOJJ, Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE, MFMKGKBINAF, () =>
				{
					_ = 3;
					/*Error near IL_0001: Unknown opcode: 0xF9*/;
				}, JOLABLNNLPK);
				AGPAGCKGKOO = true;
			}
		}

		private void BBBNDMOMMLP()
		{
			ICCHPAALHIC CS_0024_003C_003E8__locals13 = new ICCHPAALHIC();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.curTeam = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			if (CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH?.DEHPDKDDMCN(GFBIILCJGEK.ILPBKBJOJJO) == null)
			{
				UnityEngine.Debug.LogError("无法找到预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + GFBIILCJGEK.ILPBKBJOJJO);
				return;
			}
			CS_0024_003C_003E8__locals13.primalGunData = CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD.DEHPDKDDMCN(GFBIILCJGEK.ILPBKBJOJJO);
			if (CS_0024_003C_003E8__locals13.primalGunData == null)
			{
				UnityEngine.Debug.LogError("无法找到原始预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + GFBIILCJGEK.ILPBKBJOJJO);
				return;
			}
			MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620035L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
			{
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.HPPAFMDLCNE(CS_0024_003C_003E8__locals13.primalGunData);
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.GCAJCAIMMKM(CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH, CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD, CS_0024_003C_003E8__locals13._003C_003E4__this.GFBIILCJGEK.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				CS_0024_003C_003E8__locals13._003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}

		public void PJEFMMNCFNP()
		{
			if (OFJKJKKKONM == null)
			{
				return;
			}
			int num = 0;
			foreach (LABHEJOJLEM item in OFJKJKKKONM)
			{
				if (item.MEEDMDMIPFM.gameObject.activeSelf)
				{
					num++;
				}
			}
			for (int num2 = OFJKJKKKONM.Count - 1; num2 >= 0; num2--)
			{
				OFJKJKKKONM.get_Item(num2).IPFLEELCCJC(num2 < num - 1);
			}
		}

		private void JCKIOLHOAJA()
		{
			KNNAMIDAABA();
			Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = true;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.MNMDFEKCDNE != null)
			{
				Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.MNMDFEKCDNE.enabled = true;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101214u, false);
			Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
		}

		private void NGANOFOECID()
		{
			CKOJACELIFI.KJKHOEOBEPE(GFBIILCJGEK != null && GFBIILCJGEK.HJGOHFIHMLA() && Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
		}

		private void MFMKGKBINAF(IICHMKNFKGC LHLNGPHLMOB)
		{
			JABKANNGELA jABKANNGELA = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML().NDHMMAOAIGH?.DEHPDKDDMCN(GFBIILCJGEK.ILPBKBJOJJO);
			if (jABKANNGELA == null)
			{
				UnityEngine.Debug.LogError("无法找到预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + GFBIILCJGEK.ILPBKBJOJJO);
			}
			else
			{
				jABKANNGELA.NCCLKIHCLEC(LHLNGPHLMOB);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
			}
		}
	}

	private class AKHHECCGCEO
	{
		private GNOIKLMHKHD OEDKFDEJBOP;

		private Transform NBDCJEFOPML;

		private Image HOFCDIINLMJ;

		private Text NDNDGGLBMJD;

		private Text AHBOGDECKPF;

		private Text AKEBCMHHLOM;

		private TextFit MOOFEGMNJDH;

		private Image FFECDOLFDMO;

		private GameObject MJNBAAAOAFE;

		private UIRichText AHKDAJPHIKF;

		private static readonly string FKHAGALLAID = "{0}\n<color=#3191AB>{1}</color>";

		private void BEIEHCFFIOJ(FPJOLKOMCBK OCHPJOOGPJG, COBCMAMFFNC MIOMIMFHMJI)
		{
			if (OCHPJOOGPJG.KGHCBLOMOJM.JNKJGPLPKNN.EFBNCCHMFCE.Length > 0)
			{
				List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				MIOMIMFHMJI.MFNGMIFBKOF(list);
				list.Clear();
				EEEDIEHKNPC.BuffDetailInfo buffDetailInfo = new EEEDIEHKNPC.BuffDetailInfo(OCHPJOOGPJG.KGHCBLOMOJM.BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(OCHPJOOGPJG.KGHCBLOMOJM.MOLMKCBPIAH), OCHPJOOGPJG.KGHCBLOMOJM.JNKJGPLPKNN.EFBNCCHMFCE, null, GKHIJJPDAGD: false, MIOMIMFHMJI.LMDLIHCOCKI(), list, MIOMIMFHMJI.HPMLIOLJFFH, 0u, MIOMIMFHMJI.BJHIGAPDGBP);
				global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
				string buffDetailDes = buffDetailInfo.BuffDetailDes;
				string text = KLJDJEMPGEE(OCHPJOOGPJG);
				if (MFOJJCADFLK.FNGCCMMKDEK(text))
				{
					AHKDAJPHIKF.text = buffDetailDes ?? "";
				}
				else
				{
					text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80237), text);
					AHKDAJPHIKF.text = string.Format(FKHAGALLAID, buffDetailDes, text);
				}
				AHKDAJPHIKF.gameObject.SetActive(value: true);
			}
			else
			{
				AHKDAJPHIKF.gameObject.SetActive(value: false);
			}
		}

		public AKHHECCGCEO(Transform PPJGFEAOAKE, GNOIKLMHKHD AICPCBCHAFD)
		{
			OEDKFDEJBOP = AICPCBCHAFD;
			NBDCJEFOPML = PPJGFEAOAKE;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			HOFCDIINLMJ = component.GMBACJEEACH<Image>("mIcon");
			NDNDGGLBMJD = component.GMBACJEEACH<Text>("mTxtName");
			AHBOGDECKPF = component.GMBACJEEACH<Text>("mTxtNum");
			AKEBCMHHLOM = component.GMBACJEEACH<Text>("mTxtRound");
			MOOFEGMNJDH = component.GMBACJEEACH<TextFit>("mTxtChange");
			FFECDOLFDMO = component.GMBACJEEACH<Image>("mImBg");
			MJNBAAAOAFE = component.GMBACJEEACH<Transform>("mImgLine").gameObject;
			AHKDAJPHIKF = component.GMBACJEEACH<UIRichText>("mRichTxtDes");
			AHKDAJPHIKF.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
		}

		public void BJHPBLFPKOF(bool JLDANEKNAAH)
		{
			MJNBAAAOAFE.SetActive(JLDANEKNAAH);
		}

		public void PKBKGFGNFBL(FPJOLKOMCBK OCHPJOOGPJG, string CGALDEHFCFK, COBCMAMFFNC MIOMIMFHMJI, bool KCOIACPNJFB = false)
		{
			HOFCDIINLMJ.sprite = APCFNMEIDEM.EDNEPIAHFOO(OCHPJOOGPJG.KGHCBLOMOJM.LOKLNIFDLHI);
			NDNDGGLBMJD.text = JPKBLHJDOAI.MEKONCAOKFG(OCHPJOOGPJG.KGHCBLOMOJM.LOFOELMBDBM);
			AHBOGDECKPF.text = OCHPJOOGPJG.NGPABPFGPOL.ToString();
			float num = Mathf.Ceil(OCHPJOOGPJG.ECPHDCOPOIK / OCHPJOOGPJG.OOFNHKBPKHK.PEGAOEDGLLN);
			string text = ((OCHPJOOGPJG.ECPHDCOPOIK > 0) ? num.ToString() : HOMJKCMHFCE.OEFJKLGKDEC(80060));
			if (KCOIACPNJFB && OCHPJOOGPJG.ECPHDCOPOIK > 99)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(80060);
			}
			AKEBCMHHLOM.text = text;
			BEIEHCFFIOJ(OCHPJOOGPJG, MIOMIMFHMJI);
			if (!string.IsNullOrEmpty(CGALDEHFCFK))
			{
				MOOFEGMNJDH.gameObject.SetActive(value: true);
				FFECDOLFDMO.gameObject.SetActive(value: true);
				MOOFEGMNJDH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903490), CGALDEHFCFK);
			}
			else
			{
				MOOFEGMNJDH.gameObject.SetActive(value: false);
				FFECDOLFDMO.gameObject.SetActive(value: false);
			}
		}

		private static string KLJDJEMPGEE(FPJOLKOMCBK OCHPJOOGPJG)
		{
			string result = string.Empty;
			if (!OCHPJOOGPJG.KGHCBLOMOJM.LMAGCBEJANF)
			{
				return result;
			}
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(OCHPJOOGPJG.OLGAMPAGFCE);
			if (gEDOJPFMCMG is HPHKNEEAIHA hPHKNEEAIHA)
			{
				result = hPHKNEEAIHA.HHKDFLPHHAJ.IAELMNIGCLG;
			}
			else if (gEDOJPFMCMG is BALGKLDJEIK bALGKLDJEIK && !bALGKLDJEIK.HNOBDDMAMNP.ABNKINHJJGO)
			{
				if (bALGKLDJEIK.CAHMGKCBHIH is HPHKNEEAIHA hPHKNEEAIHA2)
				{
					result = hPHKNEEAIHA2.HHKDFLPHHAJ.IAELMNIGCLG;
				}
				else
				{
					result = ((bALGKLDJEIK.CAHMGKCBHIH == null) ? bALGKLDJEIK.BOJNNPENBGF.HEAKDELLBPK : bALGKLDJEIK.CAHMGKCBHIH.BOJNNPENBGF.HEAKDELLBPK);
				}
			}
			else if (gEDOJPFMCMG is HCMEGELGGDA { NLCEOGLCJCH: not FEEBKCEFLHH.eGod })
			{
				result = gEDOJPFMCMG.BOJNNPENBGF.HEAKDELLBPK;
			}
			if (gEDOJPFMCMG == null)
			{
				DGBHFPIMCAC dGBHFPIMCAC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.HCLHDBKIEJN.LBGDDGJAOBL(OCHPJOOGPJG.OLGAMPAGFCE);
				if (dGBHFPIMCAC != null)
				{
					GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(dGBHFPIMCAC.OLGAMPAGFCE);
					if (gEDOJPFMCMG2 is HPHKNEEAIHA hPHKNEEAIHA3)
					{
						result = hPHKNEEAIHA3.HHKDFLPHHAJ.IAELMNIGCLG;
					}
					else if (!(gEDOJPFMCMG2 is AKFJNFHECHA))
					{
						result = gEDOJPFMCMG2?.BOJNNPENBGF.HEAKDELLBPK;
					}
				}
			}
			return result;
		}

		private void OMLDKCBODBK(string OBGGDNDAEMK, PointerEventData ADALLBJPIBL)
		{
			if (OBGGDNDAEMK != null && OBGGDNDAEMK.Length > 0)
			{
				OEDKFDEJBOP.MFKDPNIAFKE(OBGGDNDAEMK);
			}
		}

		public void FPNPPHIPMGF(bool IMBDBDFDNLH)
		{
			NBDCJEFOPML.gameObject.SetActive(IMBDBDFDNLH);
		}

		public void PKBKGFGNFBL(KCNALCBOMGF.OIMNMOCEGBN OCHPJOOGPJG, string CGALDEHFCFK)
		{
			AMOLJFDNBBA aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(OCHPJOOGPJG.MCECGOJNAPA);
			EAEGOBPPEJE eAEGOBPPEJE = LKPKEOCIFAI.OOPEALBMGJO(OCHPJOOGPJG.MCECGOJNAPA);
			HOFCDIINLMJ.sprite = APCFNMEIDEM.EDNEPIAHFOO(aMOLJFDNBBA.LOKLNIFDLHI);
			NDNDGGLBMJD.text = JPKBLHJDOAI.MEKONCAOKFG(aMOLJFDNBBA.LOFOELMBDBM);
			AHBOGDECKPF.text = OCHPJOOGPJG.NGPABPFGPOL.ToString();
			float num = Mathf.Ceil(OCHPJOOGPJG.LLGLOFCNJBC / eAEGOBPPEJE.PEGAOEDGLLN);
			string text = ((OCHPJOOGPJG.LLGLOFCNJBC != 0) ? num.ToString() : HOMJKCMHFCE.OEFJKLGKDEC(80060));
			AKEBCMHHLOM.text = text;
			if (aMOLJFDNBBA.JNKJGPLPKNN.EFBNCCHMFCE.Length > 0)
			{
				AHKDAJPHIKF.text = aMOLJFDNBBA.JNKJGPLPKNN.EFBNCCHMFCE ?? "";
				AHKDAJPHIKF.gameObject.SetActive(value: true);
			}
			else
			{
				AHKDAJPHIKF.gameObject.SetActive(value: false);
			}
			if (!string.IsNullOrEmpty(CGALDEHFCFK))
			{
				MOOFEGMNJDH.gameObject.SetActive(value: true);
				FFECDOLFDMO.gameObject.SetActive(value: true);
				MOOFEGMNJDH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903490), CGALDEHFCFK);
			}
			else
			{
				MOOFEGMNJDH.gameObject.SetActive(value: false);
				FFECDOLFDMO.gameObject.SetActive(value: false);
			}
		}

		public void PKBKGFGNFBL(FPJOLKOMCBK OCHPJOOGPJG)
		{
			HOFCDIINLMJ.sprite = APCFNMEIDEM.EDNEPIAHFOO(OCHPJOOGPJG.KGHCBLOMOJM.LOKLNIFDLHI);
			NDNDGGLBMJD.text = JPKBLHJDOAI.MEKONCAOKFG(OCHPJOOGPJG.KGHCBLOMOJM.LOFOELMBDBM);
			AHBOGDECKPF.text = OCHPJOOGPJG.NGPABPFGPOL.ToString();
			float num = Mathf.Ceil(OCHPJOOGPJG.ECPHDCOPOIK / OCHPJOOGPJG.OOFNHKBPKHK.PEGAOEDGLLN);
			string text = ((OCHPJOOGPJG.ECPHDCOPOIK > 0) ? num.ToString() : HOMJKCMHFCE.OEFJKLGKDEC(80060));
			AKEBCMHHLOM.text = text;
			if (OCHPJOOGPJG.KGHCBLOMOJM.JNKJGPLPKNN.EFBNCCHMFCE.Length > 0)
			{
				AHKDAJPHIKF.text = OCHPJOOGPJG.KGHCBLOMOJM.JNKJGPLPKNN.EFBNCCHMFCE ?? "";
				AHKDAJPHIKF.gameObject.SetActive(value: true);
			}
			else
			{
				AHKDAJPHIKF.gameObject.SetActive(value: false);
			}
			MOOFEGMNJDH.gameObject.SetActive(value: false);
			FFECDOLFDMO.gameObject.SetActive(value: false);
		}
	}

	private class EEDEEBFKEOJ
	{
		private Transform CGALHNDBCOK;

		private Text BFDCBJEGKCB;

		private Image FCCGBJJMIJM;

		public void HEFNMPNECFI(OFGOLGMIBEG JBCELGIHLDJ)
		{
			if (JBCELGIHLDJ.BJHIGAPDGBP == 0)
			{
				FPNPPHIPMGF(JMIBAFKJDJF: false);
				return;
			}
			FPNPPHIPMGF(JMIBAFKJDJF: true);
			if (JBCELGIHLDJ.DLGPCKOHPFI == AMEELOFALDJ.Element)
			{
				MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(JBCELGIHLDJ.BJHIGAPDGBP);
				if (dataById != null)
				{
					BFDCBJEGKCB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
					FCCGBJJMIJM.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_S");
				}
			}
			else if (JBCELGIHLDJ.DLGPCKOHPFI == AMEELOFALDJ.Weapon)
			{
				GCHJFNAHLGD dataById2 = LKPKEOCIFAI.CGCALBCGELM.GetDataById(JBCELGIHLDJ.BJHIGAPDGBP);
				if (dataById2 != null)
				{
					BFDCBJEGKCB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM);
					FCCGBJJMIJM.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_Weakpoint");
				}
			}
		}

		public EEDEEBFKEOJ(Transform PPJGFEAOAKE)
		{
			CGALHNDBCOK = PPJGFEAOAKE;
			LuaBindingNew component = CGALHNDBCOK.GetComponent<LuaBindingNew>();
			BFDCBJEGKCB = component.GMBACJEEACH<Text>("mElementTextName");
			FCCGBJJMIJM = component.GMBACJEEACH<Image>("mElementImg");
			FPNPPHIPMGF(JMIBAFKJDJF: true);
		}

		public void FPNPPHIPMGF(bool JMIBAFKJDJF)
		{
			CGALHNDBCOK.gameObject.SetActive(JMIBAFKJDJF);
		}
	}

	private class DJGDHKBBDHI
	{
		public Transform NBDCJEFOPML;

		private Text AAJGLLPOAPG;

		private Text HHCLHAGDPAI;

		public void PKBKGFGNFBL(int BOPMJMKNKKM)
		{
			LBJPEKAOIOD dataById = LKPKEOCIFAI.PNAOBMAGJLO.GetDataById(BOPMJMKNKKM);
			AAJGLLPOAPG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BJCDJCJFPNF);
			HHCLHAGDPAI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.DINPPPAHJCF);
		}

		public DJGDHKBBDHI(Transform PPJGFEAOAKE)
		{
			NBDCJEFOPML = PPJGFEAOAKE;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			AAJGLLPOAPG = component.GMBACJEEACH<Text>("Text_SkillName");
			HHCLHAGDPAI = component.GMBACJEEACH<Text>("Text_Description");
		}

		public void FPNPPHIPMGF(bool IMBDBDFDNLH)
		{
			NBDCJEFOPML.gameObject.SetActive(IMBDBDFDNLH);
		}
	}

	public class LKMBAAAJICA
	{
		private NPFDGADPDPA CICFIDPHPJN;

		private GNOIKLMHKHD OEDKFDEJBOP;

		private NAPPJDCEJHE PFPKPDAKJMK;

		private string AKNHKADHGJC;

		public LKMBAAAJICA(NPFDGADPDPA BKMIBLCAJDA, GNOIKLMHKHD IIHMKDNGOAA)
		{
			CICFIDPHPJN = BKMIBLCAJDA;
			OEDKFDEJBOP = IIHMKDNGOAA;
		}

		public void FJCKNDEFDKB(string OBGGDNDAEMK, GFPSNavigableGrid KKBDMFGHDJI)
		{
			if (PFPKPDAKJMK == null)
			{
				PFPKPDAKJMK = new NAPPJDCEJHE(UnityEngine.Object.Instantiate(CICFIDPHPJN.CCLILOGAEJD.childItem, CICFIDPHPJN.IGHNGNGNJGH, worldPositionStays: false));
			}
			if (OBGGDNDAEMK == AKNHKADHGJC && !NCLIFGJMABN.HMPIAHGAOHN())
			{
				AKNHKADHGJC = null;
				PFPKPDAKJMK.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			else
			{
				AKNHKADHGJC = OBGGDNDAEMK;
				PFPKPDAKJMK.NEPDCPHDPAO(OBGGDNDAEMK, KKBDMFGHDJI);
				PFPKPDAKJMK.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}

		public void FPNPPHIPMGF(bool IMBDBDFDNLH)
		{
			PFPKPDAKJMK.AGHHMENBCAK(IMBDBDFDNLH);
			if (!IMBDBDFDNLH)
			{
				AKNHKADHGJC = null;
			}
		}
	}

	public class NAPPJDCEJHE
	{
		public Transform IIOABMACGMK;

		private LuaBindingNew EBPOFLJGDIC;

		private RectTransform HFGHFMJGDEH;

		private RectTransform ABDAKAGFPMD;

		private RectTransform EHHBDGAEGMA;

		private GFPSNavigableGrid HPDBJKGJCGO;

		private GFPSScrollInput MJLKMAGICLB;

		private HIDInputBindMainPage MDNDDCOEMMB;

		private List<MCFEGOAOCMP> OOCBGKIJIFC;

		public void MHEEICBDOEE()
		{
		}

		public NAPPJDCEJHE(Transform IIHMKDNGOAA)
		{
			IIOABMACGMK = IIHMKDNGOAA;
			EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
			ABDAKAGFPMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HyperlinkInfoItem");
			EHHBDGAEGMA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPs_Close");
		}

		public void AGHHMENBCAK(bool IDJOLHPECMD)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
			Singleton<MessageSystemEx>.Instance.SendMessage(110016u, IDJOLHPECMD);
		}

		private void FALCDMCOLAO()
		{
			if (HPDBJKGJCGO != null)
			{
				HPDBJKGJCGO.EBIKHOOHOCH();
				HPDBJKGJCGO.ILLIIPANEOH();
			}
			if (MJLKMAGICLB != null)
			{
				MJLKMAGICLB.enabled = true;
			}
			AGHHMENBCAK(IDJOLHPECMD: false);
		}

		public void NEPDCPHDPAO(string CADIHAFMLIN, GFPSNavigableGrid KKBDMFGHDJI)
		{
			HPDBJKGJCGO = KKBDMFGHDJI;
			if (KKBDMFGHDJI != null)
			{
				MJLKMAGICLB = KKBDMFGHDJI.GetComponent<GFPSScrollInput>();
				MJLKMAGICLB.enabled = false;
			}
			EEEDIEHKNPC.BuffDetailInfo gIHDGNHMCCC = CIGNDCKJLMF.OOANHDIFNIF<EEEDIEHKNPC.BuffDetailInfo>(Convert.FromBase64String(CADIHAFMLIN));
			OOCBGKIJIFC = new List<MCFEGOAOCMP>();
			HNPDKPBBNJF.ABABFFDGNDJ(HFGHFMJGDEH, ECACABAAFDJ: false);
			if (EHHBDGAEGMA != null)
			{
				EBPOFLJGDIC.GGIKAPJFCNL<HIDInputBindPage>();
				EBPOFLJGDIC.MBCEAGGPGOL(EHHBDGAEGMA);
				EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, EHHBDGAEGMA, FALCDMCOLAO);
			}
			int CCFNJIAIHMB = 0;
			ELJDKKKMBPP(gIHDGNHMCCC, ref CCFNJIAIHMB);
		}

		public void ELJDKKKMBPP(EEEDIEHKNPC.BuffDetailInfo GIHDGNHMCCC, ref int CCFNJIAIHMB)
		{
			List<EEEDIEHKNPC.BuffDetailInfo> exBuffInfos = GIHDGNHMCCC.ExBuffInfos;
			for (int i = 0; i < exBuffInfos.Count + 1; i++)
			{
				EEEDIEHKNPC.BuffDetailInfo buffDetailInfo;
				if (i == 0 && CCFNJIAIHMB == 0)
				{
					buffDetailInfo = GIHDGNHMCCC;
				}
				else
				{
					if (i == 0)
					{
						continue;
					}
					buffDetailInfo = exBuffInfos.get_Item(i - 1);
				}
				if (!string.IsNullOrEmpty(buffDetailInfo.BuffSimpleDetailDes) && (i == 0 || !buffDetailInfo.IsDuplicate))
				{
					Transform transform = ((HFGHFMJGDEH.childCount <= CCFNJIAIHMB) ? UnityEngine.Object.Instantiate(ABDAKAGFPMD, HFGHFMJGDEH, worldPositionStays: false) : HFGHFMJGDEH.GetChild(CCFNJIAIHMB));
					CCFNJIAIHMB++;
					transform.KJKHOEOBEPE(JLDANEKNAAH: true);
					MCFEGOAOCMP mCFEGOAOCMP = new MCFEGOAOCMP(transform);
					mCFEGOAOCMP.PKBKGFGNFBL(buffDetailInfo.Name, buffDetailInfo.BuffSimpleDetailDes);
					OOCBGKIJIFC.Add(mCFEGOAOCMP);
					if (buffDetailInfo.ExBuffInfos.Count != 0 && i != 0)
					{
						ELJDKKKMBPP(buffDetailInfo, ref CCFNJIAIHMB);
					}
				}
			}
		}
	}

	public class MCFEGOAOCMP
	{
		public Transform IIOABMACGMK;

		private LuaBindingNew EBPOFLJGDIC;

		private Text DCLHIBHKHKB;

		private Text BENCIODCELI;

		public void PKBKGFGNFBL(string LOFOELMBDBM, string CKDEHPPKOEB)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM;
			BENCIODCELI.text = CKDEHPPKOEB;
		}

		public MCFEGOAOCMP(Transform IIHMKDNGOAA)
		{
			IIOABMACGMK = IIHMKDNGOAA;
			EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
			BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		}

		public void MHEEICBDOEE()
		{
		}

		public void AGHHMENBCAK(bool IDJOLHPECMD)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	private class PCMBDEGLKLC
	{
		private DevelopProperty KEGLEGMIMBA;

		[CompilerGenerated]
		private readonly bool IMGDHLEKIOH__BackingField;

		private Transform CGALHNDBCOK;

		private Image BKOIDJAIBMC;

		private Text HEKKHOILICA;

		private Transform LOILIBCDHNN;

		private Image OHKBAIKBJNN;

		private Image PNCODCLEEOB;

		private Text AGJPLNGDACD;

		public DevelopProperty HDCHGNJBKCA => KEGLEGMIMBA;

		public bool GKOMBKJDDLB
		{
			[CompilerGenerated]
			get
			{
				return IMGDHLEKIOH__BackingField;
			}
		}

		private void BDHHAKJPNLA(int IMBDBDFDNLH, int ECPEOJKNEBC, int HPNKMKGEAKL, MOJCOEKONEI LAJJNFHNLGF = MOJCOEKONEI.NoChange)
		{
			if (IMBDBDFDNLH >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AGJPLNGDACD.text = string.Format("<color=#f0af14>{0}{1}</color>", "?/", "?");
					break;
				case MOJCOEKONEI.Reduce:
					AGJPLNGDACD.text = string.Format("<color=#FF5E41>{0}{1}</color>", "?/", "?");
					break;
				default:
					AGJPLNGDACD.text = "?/?";
					break;
				}
			}
			else if (ECPEOJKNEBC >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AGJPLNGDACD.text = string.Format("<color=#f0af14>{0}/{1}</color>", IMBDBDFDNLH, "?");
					break;
				case MOJCOEKONEI.Reduce:
					AGJPLNGDACD.text = string.Format("<color=#FF5E41>{0}/{1}</color>", IMBDBDFDNLH, "?");
					break;
				default:
					AGJPLNGDACD.text = IMBDBDFDNLH + "/?";
					break;
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AGJPLNGDACD.text = $"<color=#f0af14>{IMBDBDFDNLH}/{ECPEOJKNEBC}</color>";
					break;
				case MOJCOEKONEI.Reduce:
					AGJPLNGDACD.text = $"<color=#FF5E41>{IMBDBDFDNLH}/{ECPEOJKNEBC}</color>";
					break;
				default:
					AGJPLNGDACD.text = IMBDBDFDNLH + "/" + ECPEOJKNEBC;
					break;
				}
			}
		}

		public void HEFNMPNECFI(DevelopProperty NKDPKJDDACC, int IMBDBDFDNLH, int ILDEBEKHMED, bool ANOKGNMIBBO, int EMGOLGOGIHC, MOJCOEKONEI LAJJNFHNLGF = MOJCOEKONEI.NoChange, bool ADPIKAACAEF = false, bool OJGNFEAGMNM = false)
		{
			FPNPPHIPMGF(JMIBAFKJDJF: true);
			KEGLEGMIMBA = NKDPKJDDACC;
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(NKDPKJDDACC.ToString());
			HEKKHOILICA.text = JPKBLHJDOAI.MEKONCAOKFG(dOJMNCEFIOO.JNBNDPLPCHO);
			BKOIDJAIBMC.sprite = APCFNMEIDEM.LJKFCBPIPDA(dOJMNCEFIOO.HJANMMINPGN);
			bool flag = dOJMNCEFIOO.LHDBHFGNLEJ == 1;
			if (dOJMNCEFIOO.HCJDMJHGCJL)
			{
				ColorUtility.TryParseHtmlString("#F26C1C", out var color);
				BKOIDJAIBMC.color = color;
				HEKKHOILICA.color = color;
				AGJPLNGDACD.color = color;
			}
			if (OJGNFEAGMNM)
			{
				IMBDBDFDNLH = -IMBDBDFDNLH;
			}
			if (NKDPKJDDACC == DevelopProperty.Hit)
			{
				IMBDBDFDNLH += 1000;
			}
			if (NKDPKJDDACC == DevelopProperty.ShieldArmor && IMBDBDFDNLH < 0)
			{
				IMBDBDFDNLH = 0;
			}
			AGJPLNGDACD.text = (flag ? IMBDBDFDNLH.ToString() : (((float)IMBDBDFDNLH * 0.1f).ToString("F1") + "%"));
			AGJPLNGDACD.color = Color.white;
			if (IMBDBDFDNLH >= 1000000)
			{
				AGJPLNGDACD.text = "?";
			}
			if (NKDPKJDDACC != DevelopProperty.MaxShieldHp && NKDPKJDDACC != DevelopProperty.ShieldHp && NKDPKJDDACC == DevelopProperty.MaxAp)
			{
				AGJPLNGDACD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80351), Mathf.Floor(IMBDBDFDNLH / 100));
			}
			LOILIBCDHNN.gameObject.SetActive(value: false);
			if (ILDEBEKHMED != 0)
			{
				if (EMGOLGOGIHC < ILDEBEKHMED)
				{
					LOILIBCDHNN.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: true);
					PNCODCLEEOB.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#f0af14", out var color2);
					OHKBAIKBJNN.color = color2;
				}
				else if (EMGOLGOGIHC > ILDEBEKHMED)
				{
					LOILIBCDHNN.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: false);
					PNCODCLEEOB.gameObject.SetActive(value: true);
					ColorUtility.TryParseHtmlString("#FF5E41", out var color3);
					PNCODCLEEOB.color = color3;
				}
				else
				{
					OHKBAIKBJNN.gameObject.SetActive(value: false);
					PNCODCLEEOB.gameObject.SetActive(value: false);
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
				{
					LOILIBCDHNN.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: true);
					PNCODCLEEOB.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#f0af14", out var color5);
					AGJPLNGDACD.text = $"<color=#f0af14>{AGJPLNGDACD.text}</color>";
					OHKBAIKBJNN.color = color5;
					break;
				}
				case MOJCOEKONEI.Reduce:
				{
					LOILIBCDHNN.gameObject.SetActive(value: true);
					PNCODCLEEOB.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#FF5E41", out var color4);
					AGJPLNGDACD.text = $"<color=#FF5E41>{AGJPLNGDACD.text}</color>";
					PNCODCLEEOB.color = color4;
					break;
				}
				}
			}
			if (ILDEBEKHMED != 0)
			{
				int eCPEOJKNEBC = ((ILDEBEKHMED != 0) ? ILDEBEKHMED : IMBDBDFDNLH);
				EADBCFNNKFK(IMBDBDFDNLH, eCPEOJKNEBC, EMGOLGOGIHC, LAJJNFHNLGF);
			}
			if (ADPIKAACAEF && ILDEBEKHMED != 0)
			{
				BDHHAKJPNLA(IMBDBDFDNLH, ILDEBEKHMED, EMGOLGOGIHC, LAJJNFHNLGF);
			}
		}

		public void FPNPPHIPMGF(bool JMIBAFKJDJF)
		{
			if (CGALHNDBCOK.gameObject.activeSelf != JMIBAFKJDJF)
			{
				CGALHNDBCOK.gameObject.SetActive(JMIBAFKJDJF);
			}
		}

		private void EADBCFNNKFK(int IMBDBDFDNLH, int ECPEOJKNEBC, int HPNKMKGEAKL, MOJCOEKONEI LAJJNFHNLGF = MOJCOEKONEI.NoChange)
		{
			LAJJNFHNLGF = ((ECPEOJKNEBC < HPNKMKGEAKL) ? MOJCOEKONEI.Reduce : ((ECPEOJKNEBC > HPNKMKGEAKL) ? MOJCOEKONEI.Add : MOJCOEKONEI.NoChange));
			if (IMBDBDFDNLH >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AGJPLNGDACD.text = string.Format("{0}<color=#f0af14>{1}</color>", "?/", "?");
					break;
				case MOJCOEKONEI.Reduce:
					AGJPLNGDACD.text = string.Format("{0}<color=#FF5E41>{1}</color>", "?/", "?");
					break;
				default:
					AGJPLNGDACD.text = "?/?";
					break;
				}
			}
			else if (ECPEOJKNEBC >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AGJPLNGDACD.text = string.Format("{0}<color=#f0af14>{1}</color>", IMBDBDFDNLH + "/", "?");
					break;
				case MOJCOEKONEI.Reduce:
					AGJPLNGDACD.text = string.Format("{0}<color=#FF5E41>{1}</color>", IMBDBDFDNLH + "/", "?");
					break;
				default:
					AGJPLNGDACD.text = IMBDBDFDNLH + "/?";
					break;
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AGJPLNGDACD.text = $"{IMBDBDFDNLH}/<color=#f0af14>{ECPEOJKNEBC}</color>";
					break;
				case MOJCOEKONEI.Reduce:
					AGJPLNGDACD.text = $"{IMBDBDFDNLH}/<color=#FF5E41>{ECPEOJKNEBC}</color>";
					break;
				default:
					AGJPLNGDACD.text = IMBDBDFDNLH + "/" + ECPEOJKNEBC;
					break;
				}
			}
		}

		public PCMBDEGLKLC(Transform PPJGFEAOAKE)
		{
			CGALHNDBCOK = PPJGFEAOAKE;
			LuaBindingNew component = CGALHNDBCOK.GetComponent<LuaBindingNew>();
			BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImgIcon");
			HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
			LOILIBCDHNN = component.GMBACJEEACH<Transform>("mTransState");
			OHKBAIKBJNN = component.GMBACJEEACH<Image>("mImageStateUp");
			PNCODCLEEOB = component.GMBACJEEACH<Image>("mImageStateDown");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			FPNPPHIPMGF(JMIBAFKJDJF: true);
		}

		public void GGDJNBLADFD()
		{
		}
	}

	private class ACLGDDEMOKG
	{
		private class HPILJAAKFKO
		{
			public GNOIKLMHKHD OEDKFDEJBOP;

			private Transform IIHMKDNGOAA;

			private Text ALMMPFIOPIG;

			private UIRichText GDHGEMNKJBC;

			private LKABKKBJFDM OEGBPIJOFNH;

			private GameObject BKANLOJNPCJ;

			private CanvasGroup MNEOFADJMDJ;

			private GFPSNavigableGrid HPDBJKGJCGO;

			public Transform MEEDMDMIPFM => IIHMKDNGOAA;

			public void IPFLEELCCJC(bool JMIBAFKJDJF)
			{
				BKANLOJNPCJ?.SetActive(JMIBAFKJDJF);
				if (JMIBAFKJDJF && MNEOFADJMDJ != null && BKANLOJNPCJ != null)
				{
					BKANLOJNPCJ.transform.localScale = Vector3.one;
					MNEOFADJMDJ.alpha = 1f;
				}
			}

			private void LPGHBBNLIFA()
			{
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				ALMMPFIOPIG = component.GMBACJEEACH<Text>("mText_SkillName");
				GDHGEMNKJBC = component.GMBACJEEACH<UIRichText>("mText_Describe");
				BKANLOJNPCJ = IIHMKDNGOAA.LMJLCJPLEBA("ImgLine");
				MNEOFADJMDJ = BKANLOJNPCJ.GetComponent<CanvasGroup>();
				GDHGEMNKJBC.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
			}

			public void PKBKGFGNFBL(LKABKKBJFDM JFPPCMCIJDH)
			{
				OEGBPIJOFNH = JFPPCMCIJDH;
				uint num = OEGBPIJOFNH.BOEJKPDMCBH;
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
				if (dataById != null)
				{
					string text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.BJHIGAPDGBP);
					ALMMPFIOPIG.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
					GDHGEMNKJBC.text = text;
				}
				else
				{
					ALMMPFIOPIG.text = string.Empty;
					GDHGEMNKJBC.text = string.Empty;
				}
			}

			public HPILJAAKFKO(Transform IIHMKDNGOAA, GNOIKLMHKHD AICPCBCHAFD)
			{
				this.IIHMKDNGOAA = IIHMKDNGOAA;
				OEDKFDEJBOP = AICPCBCHAFD;
				HPDBJKGJCGO = AICPCBCHAFD.CICFIDPHPJN.KCEBNMMEIML.GetComponentInChildren<GFPSNavigableGrid>();
				LPGHBBNLIFA();
			}

			private void OMLDKCBODBK(string OBGGDNDAEMK, PointerEventData ADALLBJPIBL)
			{
				if (OBGGDNDAEMK != null && OBGGDNDAEMK.Length > 0)
				{
					OEDKFDEJBOP.MFKDPNIAFKE(OBGGDNDAEMK, HPDBJKGJCGO);
				}
			}
		}

		[CompilerGenerated]
		private sealed class FHENCODAFHD
		{
			public JPFDABOIMFF curTeam;

			public JABKANNGELA primalGunData;

			public ACLGDDEMOKG _003C_003E4__this;

			public FHENCODAFHD()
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

			internal void IENOGPDLKJI(object obj)
			{
				curTeam.NDHMMAOAIGH.HPPAFMDLCNE(primalGunData);
				curTeam.NDHMMAOAIGH.GCAJCAIMMKM(curTeam.NDHMMAOAIGH, curTeam.DPCKILMDLDD, _003C_003E4__this.GFBIILCJGEK.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				_003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}
		}

		public GNOIKLMHKHD OEDKFDEJBOP;

		private NPFDGADPDPA IIHMKDNGOAA;

		private DKNLBJLDEBP ONNMFICFHCN;

		private COBCMAMFFNC GFBIILCJGEK;

		private List<HPILJAAKFKO> OFJKJKKKONM = new List<HPILJAAKFKO>();

		private Text MMACMFAFNKK;

		private Transform NPFEDHFPJLK;

		private Transform KKAIMPNNAAA;

		private Text HEKKHOILICA;

		private Text NJDIDDLNFPM;

		private Text AGJPLNGDACD;

		private Text ECMBBPGCOMH;

		private Transform COAIHBDKOAB;

		private Image ADBMNADOLAN;

		private Text DAFGLEAALNA;

		private Transform OFHBAFLEMAB;

		private Transform ENLPFCMDMAE;

		private Transform LGIAKODCOOP;

		private Button HIHBAKOHFCF;

		private Button MCOAJHNKAKH;

		private Transform GNPGOPHJAFL;

		private Transform DBMODIKLLKI;

		private Transform MNPFLMBDKEK;

		private Transform JNJGFMJKPNC;

		private Transform ADAOBHLBDOE;

		private Text JFAIPKNAAPN;

		private void NAKCDBDPKPN()
		{
			ENLPFCMDMAE.KJKHOEOBEPE(GFBIILCJGEK != null && GFBIILCJGEK.DKNLBJLDEBP != null && GFBIILCJGEK.HJGOHFIHMLA() && Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
		}

		public void PJEFMMNCFNP()
		{
			if (OFJKJKKKONM == null)
			{
				return;
			}
			int num = 0;
			foreach (HPILJAAKFKO item in OFJKJKKKONM)
			{
				if (item.MEEDMDMIPFM.gameObject.activeSelf)
				{
					num++;
				}
			}
			for (int num2 = OFJKJKKKONM.Count - 1; num2 >= 0; num2--)
			{
				OFJKJKKKONM.get_Item(num2).IPFLEELCCJC(num2 < num - 1);
			}
		}

		[CompilerGenerated]
		private void BPGHCKLADJD()
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.MNMDFEKCDNE != null)
			{
				Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.MNMDFEKCDNE.enabled = false;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101214u, true, ONNMFICFHCN);
		}

		public void FJCKNDEFDKB()
		{
			OOBMAFNFHCM();
		}

		private void KNNAMIDAABA()
		{
			if (GFBIILCJGEK == null || !GFBIILCJGEK.HJGOHFIHMLA() || !Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				LGIAKODCOOP.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			bool jLDANEKNAAH = false;
			if (Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				foreach (GGABKPMIJAH item in jPFDABOIMFF.PEMGGLMMMJE)
				{
					if (item.MKBACBHADCP && item.IHCHOJFOAAJ == GFBIILCJGEK.ILPBKBJOJJO)
					{
						jLDANEKNAAH = true;
					}
				}
			}
			LGIAKODCOOP.KJKHOEOBEPE(jLDANEKNAAH);
		}

		private void CCACAKBKHCJ(NDHMMAOAIGH GBBGJIHLGHK)
		{
			Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = true;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.MNMDFEKCDNE != null)
			{
				Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.MNMDFEKCDNE.enabled = true;
			}
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			Singleton<MessageSystemEx>.Instance.SendMessage(101214u, false, ONNMFICFHCN);
			if (GBBGJIHLGHK == null)
			{
				return;
			}
			JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			NDHMMAOAIGH nDHMMAOAIGH = NDHMMAOAIGH.CFNAOEAFCEB(GBBGJIHLGHK);
			int num = jPFDABOIMFF.NDHMMAOAIGH.HKBCLHLLPBK();
			for (int i = 0; i < num; i++)
			{
				JABKANNGELA jABKANNGELA = jPFDABOIMFF.NDHMMAOAIGH.POAEDOKBCBL(i);
				if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0 && nDHMMAOAIGH.DEHPDKDDMCN(jABKANNGELA.OMPKIALFHKL) != null)
				{
					nDHMMAOAIGH.DEHPDKDDMCN(jABKANNGELA.OMPKIALFHKL).BOKBCDPJFLL(jABKANNGELA.MKBACBHADCP);
				}
			}
			jPFDABOIMFF.NDHMMAOAIGH = nDHMMAOAIGH;
			Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
			KNNAMIDAABA();
			Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
		}

		private HPILJAAKFKO HJEOKOMLBOI(int LMOJOLOLOCJ)
		{
			HPILJAAKFKO hPILJAAKFKO = null;
			if (OFJKJKKKONM.Count <= LMOJOLOLOCJ)
			{
				hPILJAAKFKO = ((LMOJOLOLOCJ != 0) ? new HPILJAAKFKO(UnityEngine.Object.Instantiate(DBMODIKLLKI, GNPGOPHJAFL.parent), OEDKFDEJBOP) : new HPILJAAKFKO(DBMODIKLLKI, OEDKFDEJBOP));
				OFJKJKKKONM.Add(hPILJAAKFKO);
			}
			else
			{
				hPILJAAKFKO = OFJKJKKKONM.get_Item(LMOJOLOLOCJ);
			}
			return hPILJAAKFKO;
		}

		public void PKBKGFGNFBL(COBCMAMFFNC MIOMIMFHMJI)
		{
			GFBIILCJGEK = MIOMIMFHMJI;
			ONNMFICFHCN = MIOMIMFHMJI?.DKNLBJLDEBP;
			FJCKNDEFDKB();
			NAKCDBDPKPN();
			KNNAMIDAABA();
		}

		public void GCOIBHGFMOC()
		{
			foreach (HPILJAAKFKO item in OFJKJKKKONM)
			{
				UnityEngine.Object.Destroy(item.MEEDMDMIPFM.gameObject);
			}
		}

		public void EPNNNCCGOGF()
		{
			foreach (HPILJAAKFKO item in OFJKJKKKONM)
			{
				item.MEEDMDMIPFM.gameObject.SetActive(value: false);
			}
		}

		private void HNMCPPFFJBM()
		{
			NDHMMAOAIGH aMOIIDJFOIF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML().NDHMMAOAIGH;
			PDALJIJKOCI.DPJAJKGAKNJ lCHDHKPOFMB = new PDALJIJKOCI.DPJAJKGAKNJ
			{
				OMPKIALFHKL = GFBIILCJGEK.ILPBKBJOJJO,
				AMOIIDJFOIF = aMOIIDJFOIF,
				FLENMJFHPKK = CCACAKBKHCJ
			};
			Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = false;
			Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			Singleton<KOOODOBOGBA>.Instance.DHNPNKKOGKK(LODPNJFOIBN.RemouldCoreMainBattlePanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, () =>
			{
				if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.MNMDFEKCDNE != null)
				{
					Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.MNMDFEKCDNE.enabled = false;
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(101214u, true, ONNMFICFHCN);
			});
		}

		private void CPIMFPNBLLI()
		{
			FHENCODAFHD CS_0024_003C_003E8__locals13 = new FHENCODAFHD();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.curTeam = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			if (CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH?.DEHPDKDDMCN(GFBIILCJGEK.ILPBKBJOJJO) == null)
			{
				UnityEngine.Debug.LogError("无法找到预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + GFBIILCJGEK.ILPBKBJOJJO);
				return;
			}
			CS_0024_003C_003E8__locals13.primalGunData = CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD.DEHPDKDDMCN(GFBIILCJGEK.ILPBKBJOJJO);
			if (CS_0024_003C_003E8__locals13.primalGunData == null)
			{
				UnityEngine.Debug.LogError("无法找到原始预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + GFBIILCJGEK.ILPBKBJOJJO);
				return;
			}
			MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620035L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
			{
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.HPPAFMDLCNE(CS_0024_003C_003E8__locals13.primalGunData);
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.GCAJCAIMMKM(CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH, CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD, CS_0024_003C_003E8__locals13._003C_003E4__this.GFBIILCJGEK.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				CS_0024_003C_003E8__locals13._003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}

		public void OOBMAFNFHCM()
		{
			if (GFBIILCJGEK.GEKEBBMFKJH)
			{
				HAGAKAADOFL hAGAKAADOFL = GFBIILCJGEK.BJOJANPAOPB;
				if (hAGAKAADOFL == null || hAGAKAADOFL.NMBMEJJPIKH != 0)
				{
					EPNNNCCGOGF();
					int num = GFBIILCJGEK.BJOJANPAOPB.NMBMEJJPIKH;
					if (num < 0)
					{
						num = (int)GFBIILCJGEK.GOIGHHDIENL.BCFPNALHMNP[0];
					}
					LAGPCGHMOKH dataById = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(num);
					HEKKHOILICA.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
					NJDIDDLNFPM.KJKHOEOBEPE(GFBIILCJGEK.BJOJANPAOPB.MBNJGCDPOKK != 0);
					if (GFBIILCJGEK.BJOJANPAOPB.MBNJGCDPOKK != 0)
					{
						NJDIDDLNFPM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), GFBIILCJGEK.BJOJANPAOPB.MBNJGCDPOKK.ToString());
					}
					int num2 = 0;
					int num3 = 0;
					List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
					list.Add(dataById.NKKEFCJNGJJ);
					list.Add(dataById.CNCKBLJDCCM);
					list.Add(dataById.EMPPKNHJFGL);
					list.Add(dataById.HMLCNBHLMBP);
					list.Add(dataById.CHPBIJOBICN);
					list.Add(dataById.IKLHENIIDDH);
					num3 = list.Count;
					for (int i = 0; i < list.Count; i++)
					{
						if (i < GFBIILCJGEK.BJOJANPAOPB.MNLPICDHLLA)
						{
							uint num4 = list.get_Item(i);
							HPILJAAKFKO hPILJAAKFKO = HJEOKOMLBOI(i);
							LKABKKBJFDM dataById2 = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(num4);
							hPILJAAKFKO.PKBKGFGNFBL(dataById2);
							Transform transform = hPILJAAKFKO.MEEDMDMIPFM;
							if ((object)transform != null)
							{
								transform.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
							}
							num2++;
						}
					}
					AGJPLNGDACD.text = $"{LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(398004L).NHIJNFCHPLL.EFBNCCHMFCE} {num2}/{num3}";
					MNPFLMBDKEK.gameObject.SetActive(num2 > 0);
					JNJGFMJKPNC.gameObject.SetActive(num2 == 0);
					ADAOBHLBDOE.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
					global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
					if (JFAIPKNAAPN != null)
					{
						JFAIPKNAAPN.text = HOMJKCMHFCE.OEFJKLGKDEC(398044);
					}
					return;
				}
			}
			if (ONNMFICFHCN == null)
			{
				MNPFLMBDKEK.gameObject.SetActive(value: false);
				JNJGFMJKPNC.gameObject.SetActive(value: true);
				ADAOBHLBDOE.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
				if (JFAIPKNAAPN != null)
				{
					if (!GFBIILCJGEK.GEKEBBMFKJH)
					{
						JFAIPKNAAPN.text = HOMJKCMHFCE.OEFJKLGKDEC(398052);
					}
					else
					{
						JFAIPKNAAPN.text = HOMJKCMHFCE.OEFJKLGKDEC(398044);
					}
				}
				return;
			}
			EPNNNCCGOGF();
			HEKKHOILICA.text = ONNMFICFHCN.MOLMKCBPIAH;
			NJDIDDLNFPM.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), ONNMFICFHCN.PMIPILNEJPJ);
			int num5 = 0;
			int num6 = 0;
			List<uint> list2 = ONNMFICFHCN.FODADNJLKHO();
			num6 = list2.Count;
			foreach (uint item in list2)
			{
				if (ONNMFICFHCN.NGJGJMJNEJB(item) == ALPIPCJHNHH.Finish)
				{
					HPILJAAKFKO hPILJAAKFKO2 = HJEOKOMLBOI(num5);
					LKABKKBJFDM dataById3 = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(item);
					hPILJAAKFKO2.PKBKGFGNFBL(dataById3);
					Transform transform2 = hPILJAAKFKO2.MEEDMDMIPFM;
					if ((object)transform2 != null)
					{
						transform2.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
					}
					num5++;
				}
			}
			AGJPLNGDACD.text = $"{LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(398004L).NHIJNFCHPLL.EFBNCCHMFCE} {num5}/{num6}";
			MNPFLMBDKEK.gameObject.SetActive(num5 > 0);
			JNJGFMJKPNC.gameObject.SetActive(num5 == 0);
			ADAOBHLBDOE.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (JFAIPKNAAPN != null)
			{
				JFAIPKNAAPN.text = HOMJKCMHFCE.OEFJKLGKDEC(398044);
			}
		}

		public ACLGDDEMOKG(NPFDGADPDPA IIHMKDNGOAA, GNOIKLMHKHD AICPCBCHAFD)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			OEDKFDEJBOP = AICPCBCHAFD;
			LuaBindingNew component = IIHMKDNGOAA.KCEBNMMEIML.GetComponent<LuaBindingNew>();
			OFHBAFLEMAB = component.GMBACJEEACH<Transform>("mTransPatternAction");
			ENLPFCMDMAE = component.GMBACJEEACH<Transform>("mBtnPatternChange");
			LGIAKODCOOP = component.GMBACJEEACH<Transform>("mTransPatterntRev");
			HIHBAKOHFCF = component.GMBACJEEACH<Button>("mBtnPatterntRev");
			JFAIPKNAAPN = component.GMBACJEEACH<Text>("mTextEmpty");
			OFHBAFLEMAB.gameObject.SetActive(Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
			MCOAJHNKAKH = ENLPFCMDMAE.GetComponent<UIContainer>().BAELAHFIHKD();
			MCOAJHNKAKH.onClick.RemoveAllListeners();
			MCOAJHNKAKH.onClick.AddListener(HNMCPPFFJBM);
			HIHBAKOHFCF.onClick.RemoveAllListeners();
			HIHBAKOHFCF.onClick.AddListener(CPIMFPNBLLI);
			HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
			NJDIDDLNFPM = component.GMBACJEEACH<Text>("mTextLevel");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			GNPGOPHJAFL = component.GMBACJEEACH<Transform>("mGrpInfoList");
			DBMODIKLLKI = component.GMBACJEEACH<Transform>("mGrpPatternInfoItem");
			MNPFLMBDKEK = component.GMBACJEEACH<Transform>("mGrpList");
			ADAOBHLBDOE = component.GMBACJEEACH<Transform>("mGrpName");
			JNJGFMJKPNC = component.GMBACJEEACH<Transform>("mGrpEmpty");
		}
	}

	private class MGLGLBNKPOD
	{
		private DevelopProperty KEGLEGMIMBA;

		private Transform CGALHNDBCOK;

		private Text AAJGLLPOAPG;

		private Text AAKMPLNKGHO;

		private Image BDNBENKDDPF;

		private Image OHKBAIKBJNN;

		private Image PNCODCLEEOB;

		private Transform LBNKNMGPCOF;

		private Transform EOBHELMIIEL;

		public void FPNPPHIPMGF(bool JMIBAFKJDJF)
		{
			CGALHNDBCOK.gameObject.SetActive(JMIBAFKJDJF);
		}

		private void EADBCFNNKFK(int IMBDBDFDNLH, int ECPEOJKNEBC, int HPNKMKGEAKL, MOJCOEKONEI LAJJNFHNLGF = MOJCOEKONEI.NoChange)
		{
			LAJJNFHNLGF = ((ECPEOJKNEBC < HPNKMKGEAKL) ? MOJCOEKONEI.Reduce : ((ECPEOJKNEBC > HPNKMKGEAKL) ? MOJCOEKONEI.Add : MOJCOEKONEI.NoChange));
			if (IMBDBDFDNLH >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AAKMPLNKGHO.text = string.Format("{0}<color=#f0af14>{1}</color>", "?/", "?");
					break;
				case MOJCOEKONEI.Reduce:
					AAKMPLNKGHO.text = string.Format("{0}<color=#FF5E41>{1}</color>", "?/", "?");
					break;
				default:
					AAKMPLNKGHO.text = "?/?";
					break;
				}
			}
			else if (ECPEOJKNEBC >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AAKMPLNKGHO.text = string.Format("{0}<color=#f0af14>{1}</color>", IMBDBDFDNLH + "/", "?");
					break;
				case MOJCOEKONEI.Reduce:
					AAKMPLNKGHO.text = string.Format("{0}<color=#FF5E41>{1}</color>", IMBDBDFDNLH + "/", "?");
					break;
				default:
					AAKMPLNKGHO.text = IMBDBDFDNLH + "/?";
					break;
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AAKMPLNKGHO.text = $"{IMBDBDFDNLH}/<color=#f0af14>{ECPEOJKNEBC}</color>";
					break;
				case MOJCOEKONEI.Reduce:
					AAKMPLNKGHO.text = $"{IMBDBDFDNLH}/<color=#FF5E41>{ECPEOJKNEBC}</color>";
					break;
				default:
					AAKMPLNKGHO.text = IMBDBDFDNLH + "/" + ECPEOJKNEBC;
					break;
				}
			}
		}

		public MGLGLBNKPOD(Transform PPJGFEAOAKE)
		{
			CGALHNDBCOK = PPJGFEAOAKE;
			LuaBindingNew component = CGALHNDBCOK.GetComponent<LuaBindingNew>();
			AAJGLLPOAPG = component.GMBACJEEACH<Text>("m_NameText");
			AAKMPLNKGHO = component.GMBACJEEACH<Text>("m_ValueText");
			BDNBENKDDPF = component.GMBACJEEACH<Image>("m_IconImage");
			OHKBAIKBJNN = component.GMBACJEEACH<Image>("m_ImageStateUp");
			PNCODCLEEOB = component.GMBACJEEACH<Image>("m_ImageStateDown");
			LBNKNMGPCOF = component.GMBACJEEACH<Transform>("m_TransStateIcon");
			EOBHELMIIEL = component.GMBACJEEACH<Transform>("m_Animator");
			FPNPPHIPMGF(JMIBAFKJDJF: true);
		}

		private void BDHHAKJPNLA(int IMBDBDFDNLH, int ECPEOJKNEBC, int HPNKMKGEAKL, MOJCOEKONEI LAJJNFHNLGF = MOJCOEKONEI.NoChange)
		{
			if (IMBDBDFDNLH >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AAKMPLNKGHO.text = string.Format("<color=#f0af14>{0}{1}</color>", "?/", "?");
					break;
				case MOJCOEKONEI.Reduce:
					AAKMPLNKGHO.text = string.Format("<color=#FF5E41>{0}{1}</color>", "?/", "?");
					break;
				default:
					AAKMPLNKGHO.text = "?/?";
					break;
				}
			}
			else if (ECPEOJKNEBC >= 1000000)
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AAKMPLNKGHO.text = string.Format("<color=#f0af14>{0}/{1}</color>", IMBDBDFDNLH, "?");
					break;
				case MOJCOEKONEI.Reduce:
					AAKMPLNKGHO.text = string.Format("<color=#FF5E41>{0}/{1}</color>", IMBDBDFDNLH, "?");
					break;
				default:
					AAKMPLNKGHO.text = IMBDBDFDNLH + "/?";
					break;
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
					AAKMPLNKGHO.text = $"<color=#f0af14>{IMBDBDFDNLH}/{ECPEOJKNEBC}</color>";
					break;
				case MOJCOEKONEI.Reduce:
					AAKMPLNKGHO.text = $"<color=#FF5E41>{IMBDBDFDNLH}/{ECPEOJKNEBC}</color>";
					break;
				default:
					AAKMPLNKGHO.text = IMBDBDFDNLH + "/" + ECPEOJKNEBC;
					break;
				}
			}
		}

		public void HEFNMPNECFI(DevelopProperty NKDPKJDDACC, int IMBDBDFDNLH, int ILDEBEKHMED, bool ANOKGNMIBBO, int EMGOLGOGIHC, MOJCOEKONEI LAJJNFHNLGF = MOJCOEKONEI.NoChange, bool ADPIKAACAEF = false, bool OJGNFEAGMNM = false)
		{
			KEGLEGMIMBA = NKDPKJDDACC;
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(NKDPKJDDACC.ToString());
			AAJGLLPOAPG.text = JPKBLHJDOAI.MEKONCAOKFG(dOJMNCEFIOO.JNBNDPLPCHO);
			BDNBENKDDPF.sprite = APCFNMEIDEM.LJKFCBPIPDA(dOJMNCEFIOO.HJANMMINPGN);
			bool flag = dOJMNCEFIOO.LHDBHFGNLEJ == 1;
			if (dOJMNCEFIOO.HCJDMJHGCJL)
			{
				ColorUtility.TryParseHtmlString("#F26C1C", out var _);
			}
			if (OJGNFEAGMNM)
			{
				IMBDBDFDNLH = -IMBDBDFDNLH;
			}
			if (NKDPKJDDACC == DevelopProperty.Hit)
			{
				IMBDBDFDNLH += 1000;
			}
			if (NKDPKJDDACC == DevelopProperty.ShieldArmor && IMBDBDFDNLH < 0)
			{
				IMBDBDFDNLH = 0;
			}
			AAKMPLNKGHO.text = (flag ? IMBDBDFDNLH.ToString() : (((float)IMBDBDFDNLH * 0.1f).ToString("F1") + "%"));
			if (IMBDBDFDNLH >= 1000000)
			{
				AAKMPLNKGHO.text = "?";
			}
			if (NKDPKJDDACC != DevelopProperty.MaxShieldHp && NKDPKJDDACC != DevelopProperty.ShieldHp && NKDPKJDDACC == DevelopProperty.MaxAp)
			{
				AAKMPLNKGHO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80351), Mathf.Floor(IMBDBDFDNLH / 100));
			}
			LBNKNMGPCOF.gameObject.SetActive(value: false);
			if (ILDEBEKHMED != 0)
			{
				if (EMGOLGOGIHC < ILDEBEKHMED)
				{
					LBNKNMGPCOF.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: true);
					PNCODCLEEOB.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#f0af14", out var color2);
					OHKBAIKBJNN.color = color2;
				}
				else if (EMGOLGOGIHC > ILDEBEKHMED)
				{
					LBNKNMGPCOF.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: false);
					PNCODCLEEOB.gameObject.SetActive(value: true);
					ColorUtility.TryParseHtmlString("#FF5E41", out var color3);
					PNCODCLEEOB.color = color3;
				}
				else
				{
					OHKBAIKBJNN.gameObject.SetActive(value: false);
					PNCODCLEEOB.gameObject.SetActive(value: false);
				}
			}
			else
			{
				switch (LAJJNFHNLGF)
				{
				case MOJCOEKONEI.Add:
				{
					LBNKNMGPCOF.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: true);
					PNCODCLEEOB.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#f0af14", out var color5);
					AAKMPLNKGHO.text = $"<color=#f0af14>{AAKMPLNKGHO.text}</color>";
					OHKBAIKBJNN.color = color5;
					break;
				}
				case MOJCOEKONEI.Reduce:
				{
					LBNKNMGPCOF.gameObject.SetActive(value: true);
					PNCODCLEEOB.gameObject.SetActive(value: true);
					OHKBAIKBJNN.gameObject.SetActive(value: false);
					ColorUtility.TryParseHtmlString("#FF5E41", out var color4);
					AAKMPLNKGHO.text = $"<color=#FF5E41>{AAKMPLNKGHO.text}</color>";
					PNCODCLEEOB.color = color4;
					break;
				}
				}
			}
			if (ILDEBEKHMED != 0)
			{
				int eCPEOJKNEBC = ((ILDEBEKHMED != 0) ? ILDEBEKHMED : IMBDBDFDNLH);
				EADBCFNNKFK(IMBDBDFDNLH, eCPEOJKNEBC, EMGOLGOGIHC, LAJJNFHNLGF);
			}
			if (ADPIKAACAEF && ILDEBEKHMED != 0)
			{
				BDHHAKJPNLA(IMBDBDFDNLH, ILDEBEKHMED, EMGOLGOGIHC, LAJJNFHNLGF);
			}
		}
	}

	public enum LOEGBKLJABD
	{
		BattleRole,
		Embattle
	}

	public enum MGEPBFBKIBI
	{
		Role,
		Enemy
	}

	public enum MBBIGOJMNDB
	{
		Gun = 1,
		Enemy,
		Summon,
		RobotEnemy
	}

	public abstract class COBCMAMFFNC
	{
		[CompilerGenerated]
		private sealed class NMCFAFEFOPB
		{
			public uint talentId;

			internal bool CCCFJLDKCHI(LIKMPOPPMKE data)
			{
				return data.BGIIHANHGMD == talentId;
			}

			public NMCFAFEFOPB()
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

		public LOEGBKLJABD KGMNBKDBELI;

		public MGEPBFBKIBI NFGHLODJOFO;

		public MBBIGOJMNDB ANPKPFOAIGD = MBBIGOJMNDB.Gun;

		protected uint GFAPAMANJPJ = 1u;

		public List<HACBJAAAFPE> IIMKFKMGBDF = new List<HACBJAAAFPE>(5);

		public List<LIKMPOPPMKE> BDNHLEDMFHP = new List<LIKMPOPPMKE>();

		[CompilerGenerated]
		private string OOKBHNHKFFN__BackingField;

		[CompilerGenerated]
		private string JFGNAMIJDGH__BackingField;

		[CompilerGenerated]
		private string GOBPNFEPIAK__BackingField;

		[CompilerGenerated]
		private string BKNPMDJGFKL__BackingField;

		public bool GEKEBBMFKJH;

		public int HIHOPLBLHGM;

		public ulong FJLPDJOIEAI;

		public ulong JIHLMKLGILI;

		public IGCNNBMKLBP IGCNNBMKLBP;

		public string MOLMKCBPIAH
		{
			[CompilerGenerated]
			get
			{
				return OOKBHNHKFFN__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				OOKBHNHKFFN__BackingField = value;
			}
		}

		public string BFBADFOJAOI
		{
			[CompilerGenerated]
			get
			{
				return JFGNAMIJDGH__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				JFGNAMIJDGH__BackingField = value;
			}
		}

		public string NMNNDHHFFIC
		{
			[CompilerGenerated]
			get
			{
				return GOBPNFEPIAK__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				GOBPNFEPIAK__BackingField = value;
			}
		}

		public string CBLHHMLLKCE
		{
			[CompilerGenerated]
			get
			{
				return BKNPMDJGFKL__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				BKNPMDJGFKL__BackingField = value;
			}
		}

		public abstract int FNLEFMLEHNK { get; }

		public abstract int BOLNHJPCGLC { get; }

		public abstract int OEOOIJHDHDH { get; }

		public abstract int JDBNIGNNNPL { get; }

		public abstract int LPPJEECNJOG { get; }

		public abstract int BDILEKECPDO { get; }

		public abstract StageSide HPMLIOLJFFH { get; }

		public virtual uint AENAHKGIEBP => GFAPAMANJPJ;

		public abstract int ODMCKCCDIFL { get; }

		public abstract List<int> EFGPFIDHMIO { get; }

		public abstract List<int> JFNKIECOFIL { get; }

		public abstract CEAEFDODDFO AFALBEJNOGK { get; }

		public abstract PCODPEIDJAH GOIGHHDIENL { get; }

		public abstract HHKDFLPHHAJ LCJGEJKPIFD { get; }

		public abstract KIGIFPPMDJM DBAHPPGCFBH { get; }

		public abstract CCLIEPEBJPB GOOJKACKHMK { get; }

		public abstract DKNLBJLDEBP DKNLBJLDEBP { get; }

		public abstract IICHMKNFKGC GCIOIBPMONH { get; }

		public abstract GEDOJPFMCMG HCMEGELGGDA { get; }

		public abstract HAGAKAADOFL BJOJANPAOPB { get; }

		public abstract uint ILPBKBJOJJO { get; }

		public abstract int GCKKBKIHPHM { get; }

		public abstract List<KCNALCBOMGF.OIMNMOCEGBN> AAGHBJMBLHK { get; }

		public virtual long BJHIGAPDGBP => 0L;

		public virtual bool MCBFGPKKHKC()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected void ABFIEOADAGP(List<uint> FBKEOILLGCB)
		{
			if (FBKEOILLGCB == null)
			{
				FBKEOILLGCB = new List<uint>();
			}
			FBKEOILLGCB.Clear();
			foreach (LIKMPOPPMKE item in BDNHLEDMFHP)
			{
				if (item.AMIKNFPPBIH == null)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item2 in item.AMIKNFPPBIH)
				{
					if (!FBKEOILLGCB.Contains(item2.Value))
					{
						FBKEOILLGCB.Add(item2.Value);
					}
				}
			}
		}

		public virtual uint LMDLIHCOCKI()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected void KOKFHKMGAHF(CEAEFDODDFO AHIMLLJCLLP, List<LIKMPOPPMKE> AHGKMPMNELP)
		{
			if (AHIMLLJCLLP == null || AHGKMPMNELP == null)
			{
				return;
			}
			foreach (uint item5 in AHIMLLJCLLP.FIBMEDLEBAH)
			{
				NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item5, ignoreEmpty: true);
				if (dataById != null && dataById.BCLPJLOHLBP != 0)
				{
					LIKMPOPPMKE item = new LIKMPOPPMKE(dataById.BCLPJLOHLBP);
					AHGKMPMNELP.Add(item);
				}
			}
			foreach (uint item6 in AHIMLLJCLLP.IPBAKPFEIOL)
			{
				NDODIDCKCDK dataById2 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item6, ignoreEmpty: true);
				if (dataById2 != null && dataById2.BCLPJLOHLBP != 0)
				{
					LIKMPOPPMKE item2 = new LIKMPOPPMKE(dataById2.BCLPJLOHLBP);
					AHGKMPMNELP.Add(item2);
				}
			}
			foreach (uint item7 in AHIMLLJCLLP.FMJKKLNJBLA)
			{
				NDODIDCKCDK dataById3 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item7, ignoreEmpty: true);
				if (dataById3 == null || dataById3.BCLPJLOHLBP == 0)
				{
					continue;
				}
				if (!Singleton<IPOOJMGOLIE>.Instance.KDCDMMDJDBH(item7))
				{
					LIKMPOPPMKE item3 = new LIKMPOPPMKE(dataById3.BCLPJLOHLBP);
					AHGKMPMNELP.Add(item3);
					continue;
				}
				Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
				dictionary.Add(0u, dataById3.BCLPJLOHLBP);
				NCPGKEIOPNM dataById4 = LKPKEOCIFAI.HCBLIEJJDLD.GetDataById(item7, ignoreEmpty: true);
				if (dataById4 != null)
				{
					new List<FDNCKJIPEBA>();
					foreach (uint item8 in dataById4.BJHIGAPDGBP)
					{
						FDNCKJIPEBA dataById5 = LKPKEOCIFAI.OPEOJLNNACI.GetDataById(item8);
						if (HOMJKCMHFCE.LCKCNCHCODK(item8, HOMJKCMHFCE.AMIMOHLAOML.SpTalentKey) && dataById5.JJDBINEHHEK <= AHIMLLJCLLP.LPFHIBEHGEA)
						{
							dictionary.set_Item(dataById5.JJDBINEHHEK, dataById5.BCLPJLOHLBP);
						}
					}
				}
				LIKMPOPPMKE item4 = new LIKMPOPPMKE(item7, AODAJENKGLL.Sp, MNIPBEGICCN: true, dictionary);
				AHGKMPMNELP.Add(item4);
			}
		}

		public virtual int OCADDOIJBGM(PFFAKNLBFMI PAOHFLALJNF)
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual bool PFJKODCBAAN()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public bool OBIFKEOGCFF()
		{
			return KGMNBKDBELI == LOEGBKLJABD.BattleRole;
		}

		public virtual void MFNGMIFBKOF(List<uint> DNBGBAGEJLG)
		{
		}

		public virtual bool ANBLIFNAPOH()
		{
			if (HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && !GEKEBBMFKJH && ANPKPFOAIGD == MBBIGOJMNDB.Gun)
			{
				return FJLPDJOIEAI == 0;
			}
			return false;
		}

		protected void HENNHNIGIKB(RepeatedField<uint> FBKEOILLGCB, List<LIKMPOPPMKE> ADHHDOEHCBH)
		{
			if (ADHHDOEHCBH == null || FBKEOILLGCB == null)
			{
				return;
			}
			foreach (uint item2 in FBKEOILLGCB)
			{
				NMCFAFEFOPB CS_0024_003C_003E8__locals9 = new NMCFAFEFOPB();
				MGLKIEKFGIE dataById = LKPKEOCIFAI.LCONOMEHDLD.GetDataById(item2, ignoreEmpty: true);
				CS_0024_003C_003E8__locals9.talentId = ((dataById != null && dataById.MEHKCJEJPLI?.Length > 0) ? dataById.MEHKCJEJPLI[0] : 0u);
				if (CS_0024_003C_003E8__locals9.talentId == 0)
				{
					CS_0024_003C_003E8__locals9.talentId = LKPKEOCIFAI.NLAODJBMLNK.GetDataById(item2, ignoreEmpty: true)?.JFIFEFPEBFB ?? 0;
				}
				if (CS_0024_003C_003E8__locals9.talentId == 0 || !Singleton<IPOOJMGOLIE>.Instance.KDCDMMDJDBH(CS_0024_003C_003E8__locals9.talentId))
				{
					LIKMPOPPMKE item = new LIKMPOPPMKE(item2);
					ADHHDOEHCBH.Add(item);
					continue;
				}
				LIKMPOPPMKE lIKMPOPPMKE = ADHHDOEHCBH.Find((LIKMPOPPMKE data) => data.BGIIHANHGMD == CS_0024_003C_003E8__locals9.talentId);
				if (lIKMPOPPMKE == null)
				{
					ADHHDOEHCBH.Add(lIKMPOPPMKE = new LIKMPOPPMKE(CS_0024_003C_003E8__locals9.talentId, AODAJENKGLL.Sp, MNIPBEGICCN: true, null));
				}
				NDODIDCKCDK dataById2 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(CS_0024_003C_003E8__locals9.talentId, ignoreEmpty: true);
				if (dataById2 != null && dataById2.BCLPJLOHLBP == item2)
				{
					lIKMPOPPMKE.KKMCJIOGIAO(0u, item2);
				}
				NCPGKEIOPNM dataById3 = LKPKEOCIFAI.HCBLIEJJDLD.GetDataById(CS_0024_003C_003E8__locals9.talentId, ignoreEmpty: true);
				if (dataById3 == null)
				{
					continue;
				}
				new List<FDNCKJIPEBA>();
				foreach (uint item3 in dataById3.BJHIGAPDGBP)
				{
					FDNCKJIPEBA dataById4 = LKPKEOCIFAI.OPEOJLNNACI.GetDataById(item3);
					if (HOMJKCMHFCE.LCKCNCHCODK(item3, HOMJKCMHFCE.AMIMOHLAOML.SpTalentKey) && dataById4.BCLPJLOHLBP == item2)
					{
						lIKMPOPPMKE.KKMCJIOGIAO(dataById4.JJDBINEHHEK, item2);
					}
				}
			}
		}

		public List<int> BPFEGBLBAOL(string JBCELGIHLDJ)
		{
			string[] array = JBCELGIHLDJ.Split(',');
			List<int> list = new List<int>(array.Length);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!(text == string.Empty) && int.TryParse(text, out var result) && result != 0)
				{
					list.Add(result);
				}
			}
			return list;
		}

		public virtual bool HJGOHFIHMLA()
		{
			if (JLIGOKLHPOP() && HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && !GEKEBBMFKJH)
			{
				return ANPKPFOAIGD == MBBIGOJMNDB.Gun;
			}
			return false;
		}

		protected void JJPGNMNLICG(List<HACBJAAAFPE> JPFCMHEDDEJ, uint KDLOGDNAJHF, bool BMFPEGIEJLN = false, bool OEJGDMDLELF = false)
		{
			if (KDLOGDNAJHF == 0)
			{
				return;
			}
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(KDLOGDNAJHF);
			if (dataById != null)
			{
				int lMAJOIJDLBO = 0;
				if (GOOJKACKHMK != null)
				{
					lMAJOIJDLBO = GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM;
				}
				if (LCJGEJKPIFD != null && HCMEGELGGDA is HPHKNEEAIHA hPHKNEEAIHA)
				{
					lMAJOIJDLBO = hPHKNEEAIHA.HHKDFLPHHAJ.GCKKBKIHPHM;
				}
				JPFCMHEDDEJ.Add(new HACBJAAAFPE(dataById, BMFPEGIEJLN, AFALBEJNOGK, lMAJOIJDLBO, OEJGDMDLELF));
			}
		}

		public virtual SpecialTargetTag HBFLNEOMCDP()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public bool JLIGOKLHPOP()
		{
			return KGMNBKDBELI == LOEGBKLJABD.Embattle;
		}

		public abstract int KCDNHHPGFJC(DevelopProperty ADDHGEFIMJO, bool GMBJCDEDILC = false);
	}

	public class CFFDLLPMILC : COBCMAMFFNC
	{
		private GEDOJPFMCMG CBIJMMCFJHF;

		private PCODPEIDJAH MJIOEDAMNJH;

		private HHKDFLPHHAJ BPMPDIGMPAK;

		private KIGIFPPMDJM PDBDEFPCMHD;

		private HFJGCOAAHHK LGDLNLFOKAD;

		private CCLIEPEBJPB EDCIGNLFJCC;

		private HGMCBKNLAEM NOICGNGNGDI;

		private HAGAKAADOFL MBIDOGHOAPD;

		private DKNLBJLDEBP ONNMFICFHCN;

		private CEAEFDODDFO DHANAGEHHOM;

		private EOICOPLMKAL EPKCNLCKBAA;

		private int CFCIEBKJCEJ = -1;

		private List<uint> EANFPCCCBFF = new List<uint>();

		public override int FNLEFMLEHNK => CBIJMMCFJHF.FNLEFMLEHNK;

		public override int BOLNHJPCGLC => CBIJMMCFJHF.BOLNHJPCGLC;

		public override int OEOOIJHDHDH => CBIJMMCFJHF.OEOOIJHDHDH;

		public override int JDBNIGNNNPL => CBIJMMCFJHF.KFEFKPKMNBF;

		public override int LPPJEECNJOG => CBIJMMCFJHF.ANALHNPJFKJ;

		public override int BDILEKECPDO => CBIJMMCFJHF.BDILEKECPDO;

		public override StageSide HPMLIOLJFFH => CBIJMMCFJHF.HPMLIOLJFFH;

		public override int ODMCKCCDIFL
		{
			get
			{
				if (CFCIEBKJCEJ == -1)
				{
					GEDOJPFMCMG gEDOJPFMCMG = CBIJMMCFJHF;
					if (CBIJMMCFJHF is OIHCGDHOFOO oIHCGDHOFOO)
					{
						if (oIHCGDHOFOO.KJHHMPMPNLN is IMIPKEGHHMP { EIJECAKIIIM: JJEJBKMAGPH.Preset } iMIPKEGHHMP)
						{
							CFCIEBKJCEJ = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK(iMIPKEGHHMP.OEJKOIFFFEK);
							return CFCIEBKJCEJ;
						}
						gEDOJPFMCMG = oIHCGDHOFOO.KJHHMPMPNLN;
					}
					if (gEDOJPFMCMG is IMIPKEGHHMP iMIPKEGHHMP2 && HPMLIOLJFFH == StageSide.Player1)
					{
						if (FJLPDJOIEAI == 0L && iMIPKEGHHMP2.BOFNDDFNGMD != 0)
						{
							NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC((int)(iMIPKEGHHMP2.BOFNDDFNGMD - 1));
							if (nDHMMAOAIGH == null)
							{
								LoggerHelper.Error("编队获取失败 " + iMIPKEGHHMP2.BOFNDDFNGMD);
								CFCIEBKJCEJ = 0;
							}
							else
							{
								JABKANNGELA jABKANNGELA = nDHMMAOAIGH.DEHPDKDDMCN((uint)iMIPKEGHHMP2.MCGAGLHLLPG);
								if (jABKANNGELA == null)
								{
									LoggerHelper.Error("编队获取失败 " + iMIPKEGHHMP2.MCGAGLHLLPG);
								}
								else
								{
									EOICOPLMKAL eOICOPLMKAL = EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA);
									CFCIEBKJCEJ = eOICOPLMKAL.IHEAEIAIEAK;
								}
							}
						}
						else
						{
							CFCIEBKJCEJ = Singleton<JPNCPBHPNLA>.Instance.BDFLCJKHCDF(AFALBEJNOGK.BJHIGAPDGBP, FJLPDJOIEAI, iMIPKEGHHMP2.BOFNDDFNGMD);
						}
					}
					else if (gEDOJPFMCMG is IMIPKEGHHMP && HPMLIOLJFFH != StageSide.Player1)
					{
						if (EPKCNLCKBAA == null)
						{
							EPKCNLCKBAA = new EOICOPLMKAL();
							EPKCNLCKBAA.PKBKGFGNFBL(DHANAGEHHOM);
						}
						CFCIEBKJCEJ = Singleton<JPNCPBHPNLA>.Instance.ECDCOJJMMFD(EPKCNLCKBAA);
					}
					else
					{
						CFCIEBKJCEJ = 0;
					}
				}
				return CFCIEBKJCEJ;
			}
		}

		public override PCODPEIDJAH GOIGHHDIENL => MJIOEDAMNJH;

		public override HHKDFLPHHAJ LCJGEJKPIFD => BPMPDIGMPAK;

		public override KIGIFPPMDJM DBAHPPGCFBH => PDBDEFPCMHD;

		public override DKNLBJLDEBP DKNLBJLDEBP => ONNMFICFHCN;

		public override IICHMKNFKGC GCIOIBPMONH => DHANAGEHHOM?.HEBPKOOKFJM;

		public override CCLIEPEBJPB GOOJKACKHMK => EDCIGNLFJCC;

		public override List<int> EFGPFIDHMIO
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return BPFEGBLBAOL(MJIOEDAMNJH.EFGPFIDHMIO);
				}
				if (CBIJMMCFJHF is MJDGGFCLNLM mJDGGFCLNLM && BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.EOKLMPJCMEM(mJDGGFCLNLM.DEGIHLKPONG, BPMPDIGMPAK.HGEGEFAMNJP);
				}
				if (CBIJMMCFJHF is JLHMKBPLDGB jLHMKBPLDGB && BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.EOKLMPJCMEM(jLHMKBPLDGB.DEGIHLKPONG, BPMPDIGMPAK.HGEGEFAMNJP);
				}
				if (CBIJMMCFJHF is OAPGPFCGHPA oAPGPFCGHPA && BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.EOKLMPJCMEM(oAPGPFCGHPA.DEGIHLKPONG, BPMPDIGMPAK.HGEGEFAMNJP);
				}
				if (CBIJMMCFJHF is OIHCGDHOFOO oIHCGDHOFOO)
				{
					List<int> list = new List<int>(2);
					CICBDNJLIBA.LCKBDCGFPHC(oIHCGDHOFOO.PGFHGNNBODG, list);
					return list;
				}
				if (LGDLNLFOKAD != null)
				{
					return BPFEGBLBAOL(LGDLNLFOKAD.EFGPFIDHMIO);
				}
				return null;
			}
		}

		public override List<int> JFNKIECOFIL
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(MJIOEDAMNJH.PEMGFIPJFAB);
				}
				if (CBIJMMCFJHF is MJDGGFCLNLM mJDGGFCLNLM && BPMPDIGMPAK != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(BPMPDIGMPAK.PDNOKILHGOI(mJDGGFCLNLM.DEGIHLKPONG, -1, BPMPDIGMPAK.HGEGEFAMNJP));
				}
				if (CBIJMMCFJHF is JLHMKBPLDGB jLHMKBPLDGB && BPMPDIGMPAK != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(BPMPDIGMPAK.PDNOKILHGOI(jLHMKBPLDGB.DEGIHLKPONG, -1, BPMPDIGMPAK.HGEGEFAMNJP));
				}
				if (CBIJMMCFJHF is OAPGPFCGHPA oAPGPFCGHPA && BPMPDIGMPAK != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(BPMPDIGMPAK.PDNOKILHGOI(oAPGPFCGHPA.DEGIHLKPONG, -1, BPMPDIGMPAK.HGEGEFAMNJP));
				}
				if (CBIJMMCFJHF is OIHCGDHOFOO oIHCGDHOFOO)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(oIHCGDHOFOO.KGBBPAOIJAE);
				}
				if (LGDLNLFOKAD != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(LGDLNLFOKAD.PEMGFIPJFAB);
				}
				return null;
			}
		}

		public override CEAEFDODDFO AFALBEJNOGK => DHANAGEHHOM;

		public override GEDOJPFMCMG HCMEGELGGDA => CBIJMMCFJHF;

		public override HAGAKAADOFL BJOJANPAOPB => MBIDOGHOAPD;

		public override uint ILPBKBJOJJO
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return MJIOEDAMNJH.BJHIGAPDGBP;
				}
				if (BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.BJHIGAPDGBP;
				}
				if (LGDLNLFOKAD != null)
				{
					return LGDLNLFOKAD.BJHIGAPDGBP;
				}
				if (PDBDEFPCMHD != null)
				{
					return PDBDEFPCMHD.BJHIGAPDGBP;
				}
				return 0u;
			}
		}

		public override int GCKKBKIHPHM
		{
			get
			{
				if (BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.GCKKBKIHPHM;
				}
				if (GOOJKACKHMK != null && GOOJKACKHMK.JKBFIAPPDKF != null)
				{
					return GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM;
				}
				return 0;
			}
		}

		public override List<KCNALCBOMGF.OIMNMOCEGBN> AAGHBJMBLHK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override long BJHIGAPDGBP => CBIJMMCFJHF.GPNEDNDNELJ;

		public override int OCADDOIJBGM(PFFAKNLBFMI PAOHFLALJNF)
		{
			int IMBDBDFDNLH = 0;
			CBIJMMCFJHF.GPJCCEENAEL(PAOHFLALJNF, out IMBDBDFDNLH, Unique.MEKONCAOKFG(0L), Unique.MEKONCAOKFG(0L));
			return IMBDBDFDNLH;
		}

		public override void MFNGMIFBKOF(List<uint> DNBGBAGEJLG)
		{
			ABFIEOADAGP(DNBGBAGEJLG);
		}

		private void LPGHBBNLIFA()
		{
			KGMNBKDBELI = LOEGBKLJABD.BattleRole;
			if (CBIJMMCFJHF is IMIPKEGHHMP iMIPKEGHHMP)
			{
				GEKEBBMFKJH = iMIPKEGHHMP.EIJECAKIIIM == JJEJBKMAGPH.Preset;
				HIHOPLBLHGM = iMIPKEGHHMP.OEJKOIFFFEK;
				MBIDOGHOAPD = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM, ignoreEmpty: true);
				DHANAGEHHOM = iMIPKEGHHMP.FOIFPEFLIJN;
				MJIOEDAMNJH = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(iMIPKEGHHMP.MCGAGLHLLPG);
				NFGHLODJOFO = MGEPBFBKIBI.Role;
				ANPKPFOAIGD = MBBIGOJMNDB.Gun;
				if (iMIPKEGHHMP.PEKEJOKLNKD != null && ONNMFICFHCN == null)
				{
					ONNMFICFHCN = new DKNLBJLDEBP((uint)iMIPKEGHHMP.MCGAGLHLLPG, iMIPKEGHHMP.PEKEJOKLNKD.CHENDFHAIIL);
					ONNMFICFHCN.OPPBBJJBKJM(iMIPKEGHHMP.PEKEJOKLNKD.KHPLPJKICCD);
				}
			}
			else if (CBIJMMCFJHF is HPHKNEEAIHA)
			{
				HPHKNEEAIHA hPHKNEEAIHA = CBIJMMCFJHF as HPHKNEEAIHA;
				BPMPDIGMPAK = hPHKNEEAIHA.HHKDFLPHHAJ;
				if (hPHKNEEAIHA.MGHHIKEPMBM != 0)
				{
					NFGHLODJOFO = MGEPBFBKIBI.Role;
					GEKEBBMFKJH = true;
					HIHOPLBLHGM = (int)hPHKNEEAIHA.MGHHIKEPMBM;
					MBIDOGHOAPD = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM, ignoreEmpty: true);
				}
				else
				{
					NFGHLODJOFO = MGEPBFBKIBI.Enemy;
				}
				ANPKPFOAIGD = MBBIGOJMNDB.Enemy;
				GFAPAMANJPJ = BPMPDIGMPAK.AENAHKGIEBP;
			}
			else if (CBIJMMCFJHF is BALGKLDJEIK)
			{
				BALGKLDJEIK bALGKLDJEIK = CBIJMMCFJHF as BALGKLDJEIK;
				LGDLNLFOKAD = bALGKLDJEIK.HNOBDDMAMNP;
				NFGHLODJOFO = MGEPBFBKIBI.Enemy;
				ANPKPFOAIGD = MBBIGOJMNDB.Summon;
			}
			else if (CBIJMMCFJHF is OIHCGDHOFOO)
			{
				OIHCGDHOFOO oIHCGDHOFOO = CBIJMMCFJHF as OIHCGDHOFOO;
				if (oIHCGDHOFOO.KJHHMPMPNLN is IMIPKEGHHMP iMIPKEGHHMP2)
				{
					DHANAGEHHOM = iMIPKEGHHMP2.FOIFPEFLIJN;
					if (oIHCGDHOFOO.PEKEJOKLNKD != null && ONNMFICFHCN == null)
					{
						ONNMFICFHCN = new DKNLBJLDEBP((uint)iMIPKEGHHMP2.MCGAGLHLLPG, oIHCGDHOFOO.PEKEJOKLNKD.CHENDFHAIIL);
						ONNMFICFHCN.OPPBBJJBKJM(oIHCGDHOFOO.PEKEJOKLNKD.KHPLPJKICCD);
					}
					NFGHLODJOFO = MGEPBFBKIBI.Role;
					ANPKPFOAIGD = MBBIGOJMNDB.Gun;
				}
				else if (oIHCGDHOFOO.KJHHMPMPNLN is BALGKLDJEIK)
				{
					NFGHLODJOFO = MGEPBFBKIBI.Enemy;
					ANPKPFOAIGD = MBBIGOJMNDB.Summon;
				}
				else if (oIHCGDHOFOO.KJHHMPMPNLN is HPHKNEEAIHA hPHKNEEAIHA2)
				{
					BPMPDIGMPAK = hPHKNEEAIHA2.HHKDFLPHHAJ;
					if (hPHKNEEAIHA2.MGHHIKEPMBM != 0)
					{
						NFGHLODJOFO = MGEPBFBKIBI.Role;
					}
					else
					{
						NFGHLODJOFO = MGEPBFBKIBI.Enemy;
					}
					ANPKPFOAIGD = MBBIGOJMNDB.Enemy;
				}
			}
			GIPMDINICKO();
			HABHCMHFGCM();
			JNIDGMHHNAE();
		}

		private void GIPMDINICKO()
		{
			if (CBIJMMCFJHF is IMIPKEGHHMP)
			{
				IMIPKEGHHMP iMIPKEGHHMP = CBIJMMCFJHF as IMIPKEGHHMP;
				if (iMIPKEGHHMP.EIJECAKIIIM == JJEJBKMAGPH.Preset)
				{
					EDCIGNLFJCC = new CCLIEPEBJPB(iMIPKEGHHMP.GOOJKACKHMK.HOHEFNPLCLH, iMIPKEGHHMP.DDOHNMDHHDA);
				}
				else
				{
					EDCIGNLFJCC = new CCLIEPEBJPB(iMIPKEGHHMP.GOOJKACKHMK);
					EDCIGNLFJCC.KOPEKKOAHAD = iMIPKEGHHMP.GOOJKACKHMK.OMPKIALFHKL;
				}
				NOICGNGNGDI = iMIPKEGHHMP.GOOJKACKHMK;
			}
			else if (CBIJMMCFJHF is OIHCGDHOFOO oIHCGDHOFOO)
			{
				if (oIHCGDHOFOO.KJHHMPMPNLN is IMIPKEGHHMP { EIJECAKIIIM: JJEJBKMAGPH.Preset } iMIPKEGHHMP2)
				{
					EDCIGNLFJCC = new CCLIEPEBJPB(iMIPKEGHHMP2.GOOJKACKHMK.HOHEFNPLCLH, iMIPKEGHHMP2.DDOHNMDHHDA);
				}
				else if (oIHCGDHOFOO.KJHHMPMPNLN.GOOJKACKHMK != null && oIHCGDHOFOO.KJHHMPMPNLN.GOOJKACKHMK.HOHEFNPLCLH != 0)
				{
					EDCIGNLFJCC = new CCLIEPEBJPB(oIHCGDHOFOO.KJHHMPMPNLN.GOOJKACKHMK);
					EDCIGNLFJCC.KOPEKKOAHAD = oIHCGDHOFOO.KJHHMPMPNLN.GOOJKACKHMK.OMPKIALFHKL;
				}
			}
			else if (CBIJMMCFJHF is HPHKNEEAIHA { MGHHIKEPMBM: >0u } hPHKNEEAIHA)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(hPHKNEEAIHA.MGHHIKEPMBM);
				EDCIGNLFJCC = new CCLIEPEBJPB(dataById.FBCJAAKEGHB, dataById);
			}
		}

		private void JNIDGMHHNAE()
		{
			BDNHLEDMFHP.Clear();
			if (CBIJMMCFJHF is IMIPKEGHHMP iMIPKEGHHMP)
			{
				if (MBIDOGHOAPD != null)
				{
					HENNHNIGIKB(MBIDOGHOAPD.NBIMFGMFIPK, BDNHLEDMFHP);
				}
				else
				{
					KOKFHKMGAHF(iMIPKEGHHMP.FOIFPEFLIJN, BDNHLEDMFHP);
				}
			}
			else if (CBIJMMCFJHF is OIHCGDHOFOO oIHCGDHOFOO)
			{
				if (!(oIHCGDHOFOO.KJHHMPMPNLN is IMIPKEGHHMP iMIPKEGHHMP2))
				{
					RepeatedField<uint> repeatedField = new RepeatedField<uint>();
					{
						foreach (KeyValuePair<MEMLGCCABGF, List<HKGPJAKNMDP>> item in oIHCGDHOFOO.FKNECFABDCI)
						{
							if (item.Value == null)
							{
								continue;
							}
							foreach (HKGPJAKNMDP item2 in item.Value)
							{
								if (item2.DFIOIAHINGN())
								{
									repeatedField.Add(item2.IMMLAELBCLA);
								}
							}
							HENNHNIGIKB(repeatedField, BDNHLEDMFHP);
						}
						return;
					}
				}
				KOKFHKMGAHF(iMIPKEGHHMP2.FOIFPEFLIJN, BDNHLEDMFHP);
			}
			else if (CBIJMMCFJHF is HPHKNEEAIHA { MGHHIKEPMBM: >0u } hPHKNEEAIHA)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(hPHKNEEAIHA.MGHHIKEPMBM);
				HENNHNIGIKB(dataById.NBIMFGMFIPK, BDNHLEDMFHP);
			}
		}

		public override SpecialTargetTag HBFLNEOMCDP()
		{
			if (CBIJMMCFJHF is MJDGGFCLNLM { HPMLIOLJFFH: StageSide.NAN } mJDGGFCLNLM)
			{
				IHNKINEJEML iHNKINEJEML = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.NKGFNBPBCGI<IHNKINEJEML>();
				List<NBMLPMNPIMG> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.BPNNBLKPKGL();
				iHNKINEJEML?.DDEJBEKOHCL((uint)mJDGGFCLNLM.MBKFGKEGDKO, ref PLDNADKNAIA);
				foreach (NBMLPMNPIMG item in PLDNADKNAIA)
				{
					if (item.HPMLIOLJFFH == (int)mJDGGFCLNLM.HPMLIOLJFFH)
					{
						return (SpecialTargetTag)item.AOONHPOCBBJ;
					}
				}
				global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.ReleaseGlobal(PLDNADKNAIA);
			}
			return SpecialTargetTag.NONE;
		}

		public override int KCDNHHPGFJC(DevelopProperty ADDHGEFIMJO, bool GMBJCDEDILC = false)
		{
			return CBIJMMCFJHF.MDOEPDEILIN.JOKJKBCBJAG(ADDHGEFIMJO, GMBJCDEDILC);
		}

		public override bool PFJKODCBAAN()
		{
			if (CBIJMMCFJHF is MJDGGFCLNLM mJDGGFCLNLM)
			{
				return mJDGGFCLNLM.OPBFJDLPIAP;
			}
			return false;
		}

		public override uint LMDLIHCOCKI()
		{
			if (CBIJMMCFJHF is IMIPKEGHHMP iMIPKEGHHMP)
			{
				return iMIPKEGHHMP.OIPFDKCAJGA;
			}
			return 0u;
		}

		public CFFDLLPMILC(GEDOJPFMCMG MJCGECFOFLP)
		{
			CBIJMMCFJHF = MJCGECFOFLP;
			MOLMKCBPIAH = MJCGECFOFLP.BOJNNPENBGF.HEAKDELLBPK;
			BFBADFOJAOI = MJCGECFOFLP.BOJNNPENBGF.BFBADFOJAOI;
			NMNNDHHFFIC = MJCGECFOFLP.BOJNNPENBGF.NMNNDHHFFIC;
			CBLHHMLLKCE = MJCGECFOFLP.CBLHHMLLKCE.ToString();
			FJLPDJOIEAI = MJCGECFOFLP.IPNFGGCODCH;
			if (MJCGECFOFLP is IMIPKEGHHMP iMIPKEGHHMP)
			{
				JIHLMKLGILI = iMIPKEGHHMP.JIHLMKLGILI;
			}
			LPGHBBNLIFA();
		}

		private void HABHCMHFGCM()
		{
			if (CBIJMMCFJHF is IMIPKEGHHMP)
			{
				IIMKFKMGBDF.Clear();
				HKGPJAKNMDP hKGPJAKNMDP = CBIJMMCFJHF.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill);
				if (hKGPJAKNMDP != null)
				{
					JJPGNMNLICG(IIMKFKMGBDF, hKGPJAKNMDP.IMMLAELBCLA, BMFPEGIEJLN: true);
				}
				HKGPJAKNMDP hKGPJAKNMDP2 = CBIJMMCFJHF.PMLGOPCMMLM(JBIKOJNGKIP.SuperSkill);
				if (hKGPJAKNMDP2 != null)
				{
					JJPGNMNLICG(IIMKFKMGBDF, hKGPJAKNMDP2.IMMLAELBCLA);
				}
				HKGPJAKNMDP hKGPJAKNMDP3 = CBIJMMCFJHF.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill);
				if (hKGPJAKNMDP3 != null)
				{
					JJPGNMNLICG(IIMKFKMGBDF, hKGPJAKNMDP3.IMMLAELBCLA);
				}
				HKGPJAKNMDP hKGPJAKNMDP4 = CBIJMMCFJHF.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill2);
				if (hKGPJAKNMDP4 != null)
				{
					JJPGNMNLICG(IIMKFKMGBDF, hKGPJAKNMDP4.IMMLAELBCLA);
				}
				HKGPJAKNMDP hKGPJAKNMDP5 = CBIJMMCFJHF.PMLGOPCMMLM(JBIKOJNGKIP.Passive);
				if (hKGPJAKNMDP5 != null)
				{
					JJPGNMNLICG(IIMKFKMGBDF, hKGPJAKNMDP5.IMMLAELBCLA);
				}
				List<HKGPJAKNMDP> list = CBIJMMCFJHF.PGKOIBGBNNC(MEMLGCCABGF.SpecialSkill);
				if (list != null)
				{
					foreach (HKGPJAKNMDP item in list)
					{
						JJPGNMNLICG(IIMKFKMGBDF, item.IMMLAELBCLA);
					}
				}
				IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
				{
					int num = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
					return (num != 0) ? num : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
				});
				return;
			}
			if (CBIJMMCFJHF is MJDGGFCLNLM || CBIJMMCFJHF is JLHMKBPLDGB || CBIJMMCFJHF is OAPGPFCGHPA)
			{
				IIMKFKMGBDF.Clear();
				EANFPCCCBFF.Clear();
				if (BPMPDIGMPAK != null && BPMPDIGMPAK.IHEGMBKHFLJ != null)
				{
					foreach (uint item2 in BPMPDIGMPAK.IHEGMBKHFLJ)
					{
						EANFPCCCBFF.Add(item2);
						JJPGNMNLICG(IIMKFKMGBDF, item2, BMFPEGIEJLN: false, OEJGDMDLELF: true);
					}
				}
				foreach (HKGPJAKNMDP item3 in CBIJMMCFJHF.OCJLCBGAEFH())
				{
					if (FKMFKJHEBJL.OKHOICOHOCK(CBIJMMCFJHF, item3.OHJJNCNJCCN.BJHIGAPDGBP) && !EANFPCCCBFF.Contains(item3.OHJJNCNJCCN.BJHIGAPDGBP))
					{
						JJPGNMNLICG(IIMKFKMGBDF, item3.OHJJNCNJCCN.BJHIGAPDGBP);
					}
				}
				IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
				{
					//IL_0052: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						return checked((short)/*Error near IL_0003: Stack underflow*/);
					}
					if ((int)/*Error near IL_0054: Stack underflow*/ > 4)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 7;
					/*Error near IL_0055: Read out of bounds.*/;
				});
				return;
			}
			if (CBIJMMCFJHF is BALGKLDJEIK)
			{
				IIMKFKMGBDF.Clear();
				foreach (HKGPJAKNMDP item4 in CBIJMMCFJHF.OCJLCBGAEFH())
				{
					if (FKMFKJHEBJL.OKHOICOHOCK(CBIJMMCFJHF, item4.OHJJNCNJCCN.BJHIGAPDGBP))
					{
						JJPGNMNLICG(IIMKFKMGBDF, item4.OHJJNCNJCCN.BJHIGAPDGBP);
					}
				}
				IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
				{
					if (a.MDOEPDEILIN.MIPELPHMBBM && !b.MDOEPDEILIN.MIPELPHMBBM)
					{
						return 1;
					}
					if (!a.MDOEPDEILIN.MIPELPHMBBM && b.MDOEPDEILIN.MIPELPHMBBM)
					{
						return -1;
					}
					if (a.MDOEPDEILIN.FKMENEFHHNM && !b.MDOEPDEILIN.FKMENEFHHNM)
					{
						return -1;
					}
					if (!a.MDOEPDEILIN.FKMENEFHHNM && b.MDOEPDEILIN.FKMENEFHHNM)
					{
						return 1;
					}
					int num = a.MDOEPDEILIN.GEGFPOOFMCO.OMFMEJFDJAP - b.MDOEPDEILIN.GEGFPOOFMCO.OMFMEJFDJAP;
					return (num != 0) ? num : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
				});
				return;
			}
			if (CBIJMMCFJHF is OIHCGDHOFOO)
			{
				IIMKFKMGBDF.Clear();
				foreach (HKGPJAKNMDP item5 in CBIJMMCFJHF.OCJLCBGAEFH())
				{
					if (FKMFKJHEBJL.OKHOICOHOCK(CBIJMMCFJHF, item5.OHJJNCNJCCN.BJHIGAPDGBP))
					{
						JJPGNMNLICG(IIMKFKMGBDF, item5.OHJJNCNJCCN.BJHIGAPDGBP);
					}
				}
				IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
				{
					int num = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
					return (num != 0) ? num : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
				});
				return;
			}
			IIMKFKMGBDF.Clear();
			foreach (HKGPJAKNMDP item6 in CBIJMMCFJHF.OCJLCBGAEFH())
			{
				if (FKMFKJHEBJL.OKHOICOHOCK(CBIJMMCFJHF, item6.OHJJNCNJCCN.BJHIGAPDGBP))
				{
					JJPGNMNLICG(IIMKFKMGBDF, item6.OHJJNCNJCCN.BJHIGAPDGBP);
				}
			}
		}
	}

	public class KNGKPDDPNBK : COBCMAMFFNC
	{
		private KCNALCBOMGF.GCGBHHKAGEM DMCJILAEGOC;

		private HAGAKAADOFL NJHGFGJJAIL;

		private PCODPEIDJAH MJIOEDAMNJH;

		private DNBMAADLBOI OFKAECKPDPN;

		private uint MOHPEKJPAOP;

		private CCLIEPEBJPB EFFHJMDBPBN;

		private uint EEGAOJNOOBJ;

		private int CFCIEBKJCEJ = -1;

		public override int FNLEFMLEHNK
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				/*Error near IL_0003: Unknown opcode: 0xB2*/;
			}
		}

		public override int BOLNHJPCGLC
		{
			get
			{
				int iMBDBDFDNLH = LJHNNMEDAGO(MOHPEKJPAOP, EEGAOJNOOBJ, DevelopProperty.MaxHp, EEGAOJNOOBJ == 0);
				return KIIJPJMDIKO.AJJJKKMOHPK(DevelopProperty.MaxHp, iMBDBDFDNLH);
			}
		}

		public override int OEOOIJHDHDH
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override int JDBNIGNNNPL => LJHNNMEDAGO(MOHPEKJPAOP, EEGAOJNOOBJ, DevelopProperty.Potential, EEGAOJNOOBJ == 0);

		public override int LPPJEECNJOG => LJHNNMEDAGO(MOHPEKJPAOP, EEGAOJNOOBJ, DevelopProperty.MaxPotential, EEGAOJNOOBJ == 0);

		public override int BDILEKECPDO => LJHNNMEDAGO(MOHPEKJPAOP, EEGAOJNOOBJ, DevelopProperty.WillValue, EEGAOJNOOBJ == 0);

		public override StageSide HPMLIOLJFFH => StageSide.Player1;

		public override int ODMCKCCDIFL
		{
			get
			{
				if (CFCIEBKJCEJ == -1)
				{
					CFCIEBKJCEJ = DMCJILAEGOC.BDCDGEHFBAO;
				}
				return CFCIEBKJCEJ;
			}
		}

		public override CCLIEPEBJPB GOOJKACKHMK => EFFHJMDBPBN;

		public override DKNLBJLDEBP DKNLBJLDEBP
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override IICHMKNFKGC GCIOIBPMONH
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override List<int> EFGPFIDHMIO
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return BPFEGBLBAOL(MJIOEDAMNJH.EFGPFIDHMIO);
				}
				return null;
			}
		}

		public override List<int> JFNKIECOFIL
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(MJIOEDAMNJH.PEMGFIPJFAB);
				}
				return null;
			}
		}

		public override CEAEFDODDFO AFALBEJNOGK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override PCODPEIDJAH GOIGHHDIENL => MJIOEDAMNJH;

		public override HHKDFLPHHAJ LCJGEJKPIFD
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override KIGIFPPMDJM DBAHPPGCFBH
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override GEDOJPFMCMG HCMEGELGGDA
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override HAGAKAADOFL BJOJANPAOPB => NJHGFGJJAIL;

		public override uint ILPBKBJOJJO => MJIOEDAMNJH.BJHIGAPDGBP;

		public override int GCKKBKIHPHM
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB1*/;
			}
		}

		public override List<KCNALCBOMGF.OIMNMOCEGBN> AAGHBJMBLHK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public KNGKPDDPNBK(KCNALCBOMGF.GCGBHHKAGEM AHIMLLJCLLP)
		{
			DMCJILAEGOC = AHIMLLJCLLP;
			GEKEBBMFKJH = true;
			LPGHBBNLIFA();
		}

		public override int KCDNHHPGFJC(DevelopProperty ADDHGEFIMJO, bool GMBJCDEDILC = false)
		{
			return LJHNNMEDAGO(MOHPEKJPAOP, EEGAOJNOOBJ, ADDHGEFIMJO, EEGAOJNOOBJ == 0);
		}

		private void EFGCHEPNBNG()
		{
			BDNHLEDMFHP.Clear();
			HENNHNIGIKB(NJHGFGJJAIL.NBIMFGMFIPK, BDNHLEDMFHP);
		}

		private void LPGHBBNLIFA()
		{
			NFGHLODJOFO = MGEPBFBKIBI.Role;
			KGMNBKDBELI = LOEGBKLJABD.Embattle;
			ANPKPFOAIGD = MBBIGOJMNDB.Gun;
			NJHGFGJJAIL = DMCJILAEGOC.LKMLPPIFJDI;
			MJIOEDAMNJH = DMCJILAEGOC.OHOBGIGFMNL;
			HIHOPLBLHGM = (int)NJHGFGJJAIL.IHCHOJFOAAJ;
			FJLPDJOIEAI = DMCJILAEGOC.FJLPDJOIEAI;
			IGCNNBMKLBP = DMCJILAEGOC.IGCNNBMKLBP;
			MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(NJHGFGJJAIL.LOFOELMBDBM);
			if (MFOJJCADFLK.FNGCCMMKDEK(MOLMKCBPIAH))
			{
				MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(MJIOEDAMNJH.LOFOELMBDBM);
			}
			uint num = 0u;
			num = ((NJHGFGJJAIL.NFNNCOGKONI == 0) ? MJIOEDAMNJH.OKKOOLHAJIJ : NJHGFGJJAIL.LCGJGHODNLB);
			if (DMCJILAEGOC.BOHJCMEPBHO != 0)
			{
				num = DMCJILAEGOC.BOHJCMEPBHO;
			}
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
			if (dataById != null)
			{
				BFBADFOJAOI = dataById.FKDGELDHGHP;
			}
			else
			{
				BFBADFOJAOI = MJIOEDAMNJH.FKDGELDHGHP;
			}
			NMNNDHHFFIC = "Avatar";
			long num2 = 0L;
			bool flag = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.NBBFFJLIFIC ?? false;
			if (flag)
			{
				num2 = Math.Max((int)Singleton<AccountNetCmdHandler>.Instance.GetLevel(), NJHGFGJJAIL.CBLHHMLLKCE);
				CBLHHMLLKCE = num2.ToString();
			}
			else
			{
				num2 = NJHGFGJJAIL.JJDBINEHHEK;
				CBLHHMLLKCE = NJHGFGJJAIL.CBLHHMLLKCE.ToString();
			}
			OFKAECKPDPN = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(num2);
			if (NJHGFGJJAIL.FIIFNNPEIGF != 0)
			{
				if (flag)
				{
					DHCDOPJCPFN dataById2 = LKPKEOCIFAI.GEIHNOKHEJN.GetDataById(NJHGFGJJAIL.FIIFNNPEIGF);
					if (dataById2 != null)
					{
						uint num3 = dataById2.KCIPJFKDOHH;
						CFMCIDKJKGP dataById3 = LKPKEOCIFAI.BMINPONBGNN.GetDataById(num3);
						if (dataById3 != null)
						{
							foreach (uint item in dataById3.BJHIGAPDGBP)
							{
								DHCDOPJCPFN dataById4 = LKPKEOCIFAI.GEIHNOKHEJN.GetDataById(item);
								if (dataById4 != null && dataById4.JJDBINEHHEK == num2)
								{
									MOHPEKJPAOP = dataById4.BJHIGAPDGBP;
								}
							}
						}
					}
				}
				else
				{
					MOHPEKJPAOP = NJHGFGJJAIL.FIIFNNPEIGF;
				}
				EEGAOJNOOBJ = 0u;
			}
			else
			{
				MOHPEKJPAOP = MJIOEDAMNJH.FOFDDIEMHCJ;
				EEGAOJNOOBJ = OFKAECKPDPN.NJAPFKJDJBP;
			}
			EFFHJMDBPBN = new CCLIEPEBJPB(DMCJILAEGOC.EGPCDADEGAM.HOHEFNPLCLH, NJHGFGJJAIL);
			HABHCMHFGCM();
			EFGCHEPNBNG();
		}

		private void HABHCMHFGCM()
		{
			IIMKFKMGBDF.Clear();
			if (NJHGFGJJAIL.ONLJLGGCBPB)
			{
				JJPGNMNLICG(IIMKFKMGBDF, NJHGFGJJAIL.AGOHCPGMALE);
				foreach (uint item in NJHGFGJJAIL.GAJEDMENIHH)
				{
					JJPGNMNLICG(IIMKFKMGBDF, item);
				}
				foreach (uint item2 in NJHGFGJJAIL.HIJHJIIMHKA)
				{
					JJPGNMNLICG(IIMKFKMGBDF, item2);
				}
			}
			else
			{
				JJPGNMNLICG(IIMKFKMGBDF, MJIOEDAMNJH.AGOHCPGMALE);
				for (int i = 0; i <= NJHGFGJJAIL.MFEDIPDEJIO; i++)
				{
					if (i > MJIOEDAMNJH.MFEDIPDEJIO)
					{
						continue;
					}
					uint num = (uint)(MJIOEDAMNJH.MFEDIPDEJIO * 100 + i + 1);
					foreach (uint item3 in LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num).DOBLPHAOLEE)
					{
						HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item3);
						if (dataById == null)
						{
							continue;
						}
						int num2 = NGHAKMHBNEA(IIMKFKMGBDF, item3);
						if (num2 < 0)
						{
							JJPGNMNLICG(IIMKFKMGBDF, item3);
							continue;
						}
						int lMAJOIJDLBO = 0;
						if (GOOJKACKHMK != null)
						{
							lMAJOIJDLBO = GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM;
						}
						if (LCJGEJKPIFD != null && HCMEGELGGDA is HPHKNEEAIHA)
						{
							lMAJOIJDLBO = LCJGEJKPIFD.GCKKBKIHPHM;
						}
						IIMKFKMGBDF.set_Item(num2, new HACBJAAAFPE(dataById, BPLAIKECKJD: false, AFALBEJNOGK, lMAJOIJDLBO));
					}
				}
				uint num3 = MJIOEDAMNJH.MFEDIPDEJIO * 100 + NJHGFGJJAIL.MFEDIPDEJIO + 1;
				INANBOKMMBD dataById2 = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num3);
				if (dataById2 != null)
				{
					foreach (uint item4 in dataById2.FPONAHCDOLJ)
					{
						JJPGNMNLICG(IIMKFKMGBDF, item4);
					}
				}
			}
			IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
			{
				int num4 = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
				return (num4 != 0) ? num4 : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
			});
		}

		private int LJHNNMEDAGO(uint MOHPEKJPAOP, uint IBEPJNNHFHF, DevelopProperty PAPJDGEPNMB, bool IJHECKOLGMO)
		{
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			list.Clear();
			if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null)
			{
				Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.IHADKAGBEBF(list);
			}
			int result = KJPIAEMBNHH.FDAKBOHHNLM(MOHPEKJPAOP, IBEPJNNHFHF, PAPJDGEPNMB, IJHECKOLGMO, list);
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
			return result;
		}

		public override uint LMDLIHCOCKI()
		{
			return MJIOEDAMNJH.MFEDIPDEJIO * 100 + 1;
		}

		private int NGHAKMHBNEA(List<HACBJAAAFPE> AMFFBEFFJDH, uint CMIJCFHPPEM)
		{
			if (AMFFBEFFJDH == null)
			{
				return -1;
			}
			for (int i = 0; i < AMFFBEFFJDH.Count; i++)
			{
				if (AMFFBEFFJDH.get_Item(i).MDOEPDEILIN.BJHIGAPDGBP / 10 == CMIJCFHPPEM / 10)
				{
					return i;
				}
			}
			return -1;
		}

		public override void MFNGMIFBKOF(List<uint> DNBGBAGEJLG)
		{
			ABFIEOADAGP(DNBGBAGEJLG);
		}
	}

	protected static class KIIJPJMDIKO
	{
		public static int AJJJKKMOHPK(DevelopProperty EFKLPICPEEE, int IMBDBDFDNLH)
		{
			if (EFKLPICPEEE != DevelopProperty.MaxHp && EFKLPICPEEE != DevelopProperty.Hp)
			{
				return IMBDBDFDNLH;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB == null)
			{
				return IMBDBDFDNLH;
			}
			JEGLJFCKHAA dataById = LKPKEOCIFAI.CENIAKLNGIG.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB, ignoreEmpty: true);
			if (dataById != null && dataById.IHJNPOLLNOI != 0)
			{
				IMBDBDFDNLH = (IMBDBDFDNLH * dataById.IHJNPOLLNOI + 999) / 1000;
			}
			return IMBDBDFDNLH;
		}
	}

	public class BLBFPDKPFPM : COBCMAMFFNC
	{
		private KCNALCBOMGF.GCGBHHKAGEM DMCJILAEGOC;

		private PCODPEIDJAH MJIOEDAMNJH;

		private EOICOPLMKAL EPKCNLCKBAA;

		private CCLIEPEBJPB EDCIGNLFJCC;

		private PropertyData OIELGDCOMKE;

		private int CFCIEBKJCEJ = -1;

		private DKNLBJLDEBP FMADMAGJDCK;

		public EOICOPLMKAL EOICOPLMKAL => EPKCNLCKBAA;

		public override int FNLEFMLEHNK
		{
			get
			{
				if (DMCJILAEGOC.OBGILPKLFCB != null && DMCJILAEGOC.OBGILPKLFCB.NDLCNIDOGAJ >= 0)
				{
					if (DMCJILAEGOC.FEPEPHPEMFG > 0)
					{
						return Mathf.Min(DMCJILAEGOC.OBGILPKLFCB.NDLCNIDOGAJ, DMCJILAEGOC.FEPEPHPEMFG);
					}
					return DMCJILAEGOC.OBGILPKLFCB.NDLCNIDOGAJ;
				}
				if (DMCJILAEGOC.AKNFJHCHJON == IPJEBGDPLAL.InfiniteStage)
				{
					return DMCJILAEGOC.DFEOLOMNKLF;
				}
				int iMBDBDFDNLH = EPKCNLCKBAA.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
				return KIIJPJMDIKO.AJJJKKMOHPK(DevelopProperty.MaxHp, iMBDBDFDNLH);
			}
		}

		public override int BOLNHJPCGLC
		{
			get
			{
				if (DMCJILAEGOC.OBGILPKLFCB != null && DMCJILAEGOC.OBGILPKLFCB.BOLNHJPCGLC != 0)
				{
					return (int)DMCJILAEGOC.OBGILPKLFCB.BOLNHJPCGLC;
				}
				int iMBDBDFDNLH = EPKCNLCKBAA.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
				return KIIJPJMDIKO.AJJJKKMOHPK(DevelopProperty.MaxHp, iMBDBDFDNLH);
			}
		}

		public override int OEOOIJHDHDH
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override int JDBNIGNNNPL
		{
			get
			{
				if (DMCJILAEGOC.OBGILPKLFCB != null && DMCJILAEGOC.OBGILPKLFCB.KFEFKPKMNBF >= 0)
				{
					return DMCJILAEGOC.OBGILPKLFCB.KFEFKPKMNBF;
				}
				return EPKCNLCKBAA.PPABBJACPFG(DevelopProperty.Potential.OCIGKCMKFJN());
			}
		}

		public override int LPPJEECNJOG => OIELGDCOMKE.MaxPotential;

		public override int BDILEKECPDO
		{
			get
			{
				if (DMCJILAEGOC.OBGILPKLFCB != null && DMCJILAEGOC.OBGILPKLFCB.BDILEKECPDO >= 0)
				{
					return DMCJILAEGOC.OBGILPKLFCB.BDILEKECPDO;
				}
				return EPKCNLCKBAA.PPABBJACPFG(DevelopProperty.WillValue.OCIGKCMKFJN());
			}
		}

		public override StageSide HPMLIOLJFFH => StageSide.Player1;

		public override int ODMCKCCDIFL
		{
			get
			{
				if (CFCIEBKJCEJ == -1)
				{
					CFCIEBKJCEJ = DMCJILAEGOC.BDCDGEHFBAO;
				}
				return CFCIEBKJCEJ;
			}
		}

		public override CCLIEPEBJPB GOOJKACKHMK => EDCIGNLFJCC;

		public override DKNLBJLDEBP DKNLBJLDEBP => FMADMAGJDCK;

		public override List<int> EFGPFIDHMIO
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return BPFEGBLBAOL(MJIOEDAMNJH.EFGPFIDHMIO);
				}
				return null;
			}
		}

		public override List<int> JFNKIECOFIL
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(MJIOEDAMNJH.PEMGFIPJFAB);
				}
				return null;
			}
		}

		public override CEAEFDODDFO AFALBEJNOGK => EPKCNLCKBAA.DHANAGEHHOM;

		public override PCODPEIDJAH GOIGHHDIENL => MJIOEDAMNJH;

		public override HHKDFLPHHAJ LCJGEJKPIFD
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override KIGIFPPMDJM DBAHPPGCFBH
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override GEDOJPFMCMG HCMEGELGGDA
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override IICHMKNFKGC GCIOIBPMONH => EPKCNLCKBAA.DHANAGEHHOM?.HEBPKOOKFJM;

		public override HAGAKAADOFL BJOJANPAOPB
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override uint ILPBKBJOJJO => MJIOEDAMNJH.BJHIGAPDGBP;

		public override int GCKKBKIHPHM
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB1*/;
			}
		}

		public override List<KCNALCBOMGF.OIMNMOCEGBN> AAGHBJMBLHK => DMCJILAEGOC.OBGILPKLFCB?.LNACJKKBFCK;

		public BLBFPDKPFPM(KCNALCBOMGF.GCGBHHKAGEM AHIMLLJCLLP)
		{
			DMCJILAEGOC = AHIMLLJCLLP;
			LPGHBBNLIFA();
		}

		public override bool MCBFGPKKHKC()
		{
			return DMCJILAEGOC.OBGILPKLFCB != null;
		}

		private void KIDEHHDJNGJ()
		{
			BDNHLEDMFHP.Clear();
			KOKFHKMGAHF(EPKCNLCKBAA.DHANAGEHHOM, BDNHLEDMFHP);
		}

		public override void MFNGMIFBKOF(List<uint> DNBGBAGEJLG)
		{
			ABFIEOADAGP(DNBGBAGEJLG);
		}

		private void LPGHBBNLIFA()
		{
			NFGHLODJOFO = MGEPBFBKIBI.Role;
			KGMNBKDBELI = LOEGBKLJABD.Embattle;
			ANPKPFOAIGD = MBBIGOJMNDB.Gun;
			FJLPDJOIEAI = DMCJILAEGOC.FJLPDJOIEAI;
			EPKCNLCKBAA = DMCJILAEGOC.GGPDLNPIDDF;
			MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(EPKCNLCKBAA.GOPBIHCCKAD.LOFOELMBDBM);
			IGCNNBMKLBP = DMCJILAEGOC.IGCNNBMKLBP;
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DMCJILAEGOC.BOHJCMEPBHO);
			BFBADFOJAOI = dataById.FKDGELDHGHP;
			NMNNDHHFFIC = "Avatar";
			CBLHHMLLKCE = EPKCNLCKBAA.CBLHHMLLKCE.ToString();
			MJIOEDAMNJH = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(EPKCNLCKBAA.DHANAGEHHOM.BJHIGAPDGBP);
			OIELGDCOMKE = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(MJIOEDAMNJH.NJAPFKJDJBP);
			GIPMDINICKO();
			HABHCMHFGCM();
			CIOLNBFGEAE();
			KIDEHHDJNGJ();
		}

		private void HABHCMHFGCM()
		{
			IIMKFKMGBDF.Clear();
			JJPGNMNLICG(IIMKFKMGBDF, EPKCNLCKBAA.DMJJIOJFMPI.BJHIGAPDGBP, BMFPEGIEJLN: true);
			foreach (uint item in EPKCNLCKBAA.OLMGEKNINHE)
			{
				if (item != EPKCNLCKBAA.DMJJIOJFMPI.BJHIGAPDGBP)
				{
					JJPGNMNLICG(IIMKFKMGBDF, item);
				}
			}
			if (EPKCNLCKBAA.IHIJPLFHJGK != null)
			{
				foreach (uint item2 in EPKCNLCKBAA.IHIJPLFHJGK)
				{
					JJPGNMNLICG(IIMKFKMGBDF, item2);
				}
			}
			IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
			{
				int num = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
				return (num != 0) ? num : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
			});
		}

		public override bool HJGOHFIHMLA()
		{
			if (base.HJGOHFIHMLA() && DMCJILAEGOC != null)
			{
				return DMCJILAEGOC.FJLPDJOIEAI == 0;
			}
			return false;
		}

		public override uint LMDLIHCOCKI()
		{
			return EPKCNLCKBAA.KKEKLOFIBOE;
		}

		private void CIOLNBFGEAE()
		{
			if (FJLPDJOIEAI != 0 && FMADMAGJDCK == null)
			{
				if (EPKCNLCKBAA.DHANAGEHHOM?.ENEBFIJHPAE != null && EPKCNLCKBAA.DHANAGEHHOM.ENEBFIJHPAE.Count > 0)
				{
					FFEFCPKIPME fMIMJPGEAEL = EPKCNLCKBAA.DHANAGEHHOM.ENEBFIJHPAE[(int)EPKCNLCKBAA.DHANAGEHHOM.KPCCCBGCKFH];
					FMADMAGJDCK = new DKNLBJLDEBP(EPKCNLCKBAA.DHANAGEHHOM.BJHIGAPDGBP, fMIMJPGEAEL);
					FMADMAGJDCK.OPPBBJJBKJM(EPKCNLCKBAA.DHANAGEHHOM.JPDMBBLKAOK.AMMJLLGNEGC);
				}
			}
			else if (FJLPDJOIEAI == 0L)
			{
				FMADMAGJDCK = EPKCNLCKBAA.DKNLBJLDEBP;
				if (FMADMAGJDCK != null)
				{
					FMADMAGJDCK.EIFOJDNOELJ();
				}
			}
		}

		public override int KCDNHHPGFJC(DevelopProperty ADDHGEFIMJO, bool GMBJCDEDILC = false)
		{
			if (ADDHGEFIMJO == DevelopProperty.StartPotential && DMCJILAEGOC.OBGILPKLFCB != null && DMCJILAEGOC.OBGILPKLFCB.KFEFKPKMNBF >= 0)
			{
				return DMCJILAEGOC.OBGILPKLFCB.KFEFKPKMNBF;
			}
			return EPKCNLCKBAA.PPABBJACPFG(ADDHGEFIMJO.OCIGKCMKFJN());
		}

		private void GIPMDINICKO()
		{
			if (DMCJILAEGOC.GAMCGHEEOII != null && DMCJILAEGOC.GAMCGHEEOII.BJHIGAPDGBP != 0 && DMCJILAEGOC.FJLPDJOIEAI == 0)
			{
				EDCIGNLFJCC = new CCLIEPEBJPB(DMCJILAEGOC.GAMCGHEEOII);
				EDCIGNLFJCC.KOPEKKOAHAD = DMCJILAEGOC.GLMHFKJLMDP;
				if (DMCJILAEGOC.BNNAFAOJJNA != null)
				{
					RepeatedField<ulong> repeatedField = new RepeatedField<ulong>();
					foreach (PACDLCIAFCK item in DMCJILAEGOC.BNNAFAOJJNA)
					{
						if (item != null)
						{
							repeatedField.Add(item.IHCHOJFOAAJ);
						}
					}
					EDCIGNLFJCC.BNBJLPFBGNL(repeatedField);
				}
			}
			else
			{
				EDCIGNLFJCC = EPKCNLCKBAA.GOOJKACKHMK;
			}
			if (EDCIGNLFJCC == null)
			{
				EDCIGNLFJCC = new CCLIEPEBJPB(EPKCNLCKBAA.DHANAGEHHOM.JPDMBBLKAOK);
				EDCIGNLFJCC.KOPEKKOAHAD = EPKCNLCKBAA.OMPKIALFHKL;
			}
		}
	}

	public class PKFPFPFEEBP : COBCMAMFFNC
	{
		private HHKDFLPHHAJ BPMPDIGMPAK;

		private KIGIFPPMDJM PDBDEFPCMHD;

		private BJDMBPPFJHO PDPGDIBLIHO;

		private KCNALCBOMGF.HCNKHJLGEFJ JNJJOHILCNH;

		private StageSide PJKPCFDBIIG = StageSide.Player2;

		private int DEGIHLKPONG;

		private List<int> MMODJGHBOEL = new List<int>();

		private CCLIEPEBJPB EDCIGNLFJCC;

		private HPHKNEEAIHA LNPMKHJONMF;

		public HAGAKAADOFL MBIDOGHOAPD;

		[CompilerGenerated]
		private readonly int AMEOMGBLLPO__BackingField;

		public override int FNLEFMLEHNK
		{
			get
			{
				if (JNJJOHILCNH != null && JNJJOHILCNH.OBGILPKLFCB != null && JNJJOHILCNH.OBGILPKLFCB.OMEMJMPPMMG != 0)
				{
					return fix64.BJOMNPPFKNI(fix64.MEKONCAOKFG((float)PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.Hp, false) * ((float)JNJJOHILCNH.OBGILPKLFCB.OMEMJMPPMMG / 100f)));
				}
				return PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.Hp, false);
			}
		}

		public override int BOLNHJPCGLC => PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.MaxHp, false);

		public override int OEOOIJHDHDH
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override int JDBNIGNNNPL => PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.Potential, false);

		public override int LPPJEECNJOG => PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.MaxPotential, false);

		public override int BDILEKECPDO => PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.WillValue, false);

		public override StageSide HPMLIOLJFFH
		{
			get
			{
				if (BPMPDIGMPAK != null)
				{
					if (!BPMPDIGMPAK.LMBLGKEEBBH)
					{
						return PJKPCFDBIIG;
					}
					return StageSide.Player3;
				}
				return PJKPCFDBIIG;
			}
		}

		public override int ODMCKCCDIFL
		{
			[CompilerGenerated]
			get
			{
				return AMEOMGBLLPO__BackingField;
			}
		}

		public override List<int> EFGPFIDHMIO
		{
			get
			{
				if (BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.EOKLMPJCMEM(DEGIHLKPONG, BPMPDIGMPAK.HGEGEFAMNJP);
				}
				return null;
			}
		}

		public override List<int> JFNKIECOFIL
		{
			get
			{
				if (BPMPDIGMPAK != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(BPMPDIGMPAK.PDNOKILHGOI(DEGIHLKPONG, -1, BPMPDIGMPAK.HGEGEFAMNJP));
				}
				return null;
			}
		}

		public override PCODPEIDJAH GOIGHHDIENL
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override HHKDFLPHHAJ LCJGEJKPIFD => BPMPDIGMPAK;

		public override KIGIFPPMDJM DBAHPPGCFBH => PDBDEFPCMHD;

		public override CEAEFDODDFO AFALBEJNOGK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override CCLIEPEBJPB GOOJKACKHMK => EDCIGNLFJCC;

		public override DKNLBJLDEBP DKNLBJLDEBP
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override IICHMKNFKGC GCIOIBPMONH
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override GEDOJPFMCMG HCMEGELGGDA => JNJJOHILCNH?.IOJPEFJHEJM;

		public override HAGAKAADOFL BJOJANPAOPB => MBIDOGHOAPD;

		public override uint ILPBKBJOJJO
		{
			get
			{
				if (BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.BJHIGAPDGBP;
				}
				if (PDBDEFPCMHD != null)
				{
					return PDBDEFPCMHD.IHCHOJFOAAJ;
				}
				return 0u;
			}
		}

		public override int GCKKBKIHPHM
		{
			get
			{
				if (BPMPDIGMPAK != null)
				{
					return BPMPDIGMPAK.GCKKBKIHPHM;
				}
				if (GOOJKACKHMK != null && GOOJKACKHMK.JKBFIAPPDKF != null)
				{
					return GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM;
				}
				return 0;
			}
		}

		public override List<KCNALCBOMGF.OIMNMOCEGBN> AAGHBJMBLHK
		{
			get
			{
				if (JNJJOHILCNH != null && JNJJOHILCNH.OBGILPKLFCB != null)
				{
					return JNJJOHILCNH.OBGILPKLFCB.LNACJKKBFCK;
				}
				return null;
			}
		}

		public PKFPFPFEEBP(HPHKNEEAIHA MHOMGIADNBB, StageSide ECPLMNIMDGH, int JJDBINEHHEK, int AIGHFDINNGE = 0, KCNALCBOMGF.HCNKHJLGEFJ BADOOPDDPLB = null)
		{
			BPMPDIGMPAK = MHOMGIADNBB.HHKDFLPHHAJ;
			LNPMKHJONMF = MHOMGIADNBB;
			NFGHLODJOFO = MGEPBFBKIBI.Enemy;
			KGMNBKDBELI = LOEGBKLJABD.Embattle;
			ANPKPFOAIGD = MBBIGOJMNDB.Enemy;
			MOLMKCBPIAH = BPMPDIGMPAK.MOLMKCBPIAH;
			BFBADFOJAOI = BPMPDIGMPAK.NBAJHIOHHID;
			NMNNDHHFFIC = (BPMPDIGMPAK.OMBMBNHHFID ? "Avatar" : "Monster");
			CBLHHMLLKCE = JJDBINEHHEK.ToString();
			DEGIHLKPONG = AIGHFDINNGE;
			PJKPCFDBIIG = ECPLMNIMDGH;
			if (MHOMGIADNBB is FEAOJHGABFL fEAOJHGABFL)
			{
				PDPGDIBLIHO = fEAOJHGABFL.MDOEPDEILIN;
			}
			JNJJOHILCNH = BADOOPDDPLB;
			GFAPAMANJPJ = BPMPDIGMPAK.AENAHKGIEBP;
			if (MHOMGIADNBB.MGHHIKEPMBM != 0)
			{
				NFGHLODJOFO = MGEPBFBKIBI.Role;
				GEKEBBMFKJH = true;
				HIHOPLBLHGM = (int)MHOMGIADNBB.MGHHIKEPMBM;
				MBIDOGHOAPD = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
				EDCIGNLFJCC = new CCLIEPEBJPB(MBIDOGHOAPD.FBCJAAKEGHB, MBIDOGHOAPD);
			}
			else
			{
				NFGHLODJOFO = MGEPBFBKIBI.Enemy;
			}
			HABHCMHFGCM();
			KIDEHHDJNGJ();
		}

		public override int KCDNHHPGFJC(DevelopProperty ADDHGEFIMJO, bool GMBJCDEDILC = false)
		{
			return PDPGDIBLIHO.JOKJKBCBJAG(ADDHGEFIMJO, GMBJCDEDILC);
		}

		public override int OCADDOIJBGM(PFFAKNLBFMI PAOHFLALJNF)
		{
			int IMBDBDFDNLH = 0;
			if (LNPMKHJONMF is GEDOJPFMCMG gEDOJPFMCMG)
			{
				gEDOJPFMCMG.GPJCCEENAEL(PAOHFLALJNF, out IMBDBDFDNLH, Unique.MEKONCAOKFG(0L), Unique.MEKONCAOKFG(0L));
			}
			return IMBDBDFDNLH;
		}

		public PKFPFPFEEBP(KCNALCBOMGF.NFIPBFEBNPG MOFOMJJHKDO, int JJDBINEHHEK)
		{
			PDBDEFPCMHD = MOFOMJJHKDO.OHOBGIGFMNL;
			NFGHLODJOFO = MGEPBFBKIBI.Enemy;
			KGMNBKDBELI = LOEGBKLJABD.Embattle;
			ANPKPFOAIGD = MBBIGOJMNDB.RobotEnemy;
			MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(MOFOMJJHKDO.OHOBGIGFMNL.MOLMKCBPIAH);
			BFBADFOJAOI = MOFOMJJHKDO.OHOBGIGFMNL.NBAJHIOHHID;
			NMNNDHHFFIC = "Monster";
			CBLHHMLLKCE = JJDBINEHHEK.ToString();
		}

		private void HABHCMHFGCM()
		{
			IIMKFKMGBDF.Clear();
			MMODJGHBOEL.Clear();
			if (BPMPDIGMPAK.IHEGMBKHFLJ != null)
			{
				foreach (uint item in BPMPDIGMPAK.IHEGMBKHFLJ)
				{
					JJPGNMNLICG(IIMKFKMGBDF, item, BMFPEGIEJLN: false, OEJGDMDLELF: true);
				}
			}
			MMODJGHBOEL.Add((int)BPMPDIGMPAK.FJOOHIGDMOB);
			for (int i = 0; i < BPMPDIGMPAK.LCOIOMAKEDO.Count; i++)
			{
				MMODJGHBOEL.Add((int)BPMPDIGMPAK.LCOIOMAKEDO.get_Item(i));
			}
			MMODJGHBOEL.Add((int)BPMPDIGMPAK.DNMLOLFKAHF);
			for (int j = 0; j < BPMPDIGMPAK.HEENKKEOHHD.Count; j++)
			{
				MMODJGHBOEL.Add((int)BPMPDIGMPAK.HEENKKEOHHD.get_Item(j));
			}
			MMODJGHBOEL.Add((int)BPMPDIGMPAK.PPDNNMDMBMH);
			MMODJGHBOEL.Add((int)BPMPDIGMPAK.IDBEOJLBKAG);
			foreach (int item2 in MMODJGHBOEL)
			{
				if (FKMFKJHEBJL.OKHOICOHOCK(MMODJGHBOEL, (uint)item2, null))
				{
					if (item2 == BPMPDIGMPAK.FJOOHIGDMOB)
					{
						JJPGNMNLICG(IIMKFKMGBDF, (uint)item2, BMFPEGIEJLN: true);
					}
					else
					{
						JJPGNMNLICG(IIMKFKMGBDF, (uint)item2);
					}
				}
			}
			IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
			{
				//IL_0052: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					return checked((short)/*Error near IL_0003: Stack underflow*/);
				}
				if ((int)/*Error near IL_0054: Stack underflow*/ > 4)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7;
				/*Error near IL_0055: Read out of bounds.*/;
			});
		}

		private void IAIGDOBGAFC()
		{
			IIMKFKMGBDF.Clear();
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.AGOHCPGMALE, BMFPEGIEJLN: true);
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.IPDBNGPEPGA);
			for (int i = 0; i < PDBDEFPCMHD.FLJPPJJNHMC.Length; i++)
			{
				JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.FLJPPJJNHMC[i]);
			}
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.DNMLOLFKAHF);
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.HEENKKEOHHD);
			for (int j = 0; j < PDBDEFPCMHD.FLJPPJJNHMC.Length; j++)
			{
				JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.FLJPPJJNHMC[j]);
			}
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.CGGEECAOBGO);
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.GCPLFFLKGMH);
		}

		public override SpecialTargetTag HBFLNEOMCDP()
		{
			if (JNJJOHILCNH.IOJPEFJHEJM is MJDGGFCLNLM { BNFMIPDHKBK: 0 } mJDGGFCLNLM)
			{
				IHNKINEJEML iHNKINEJEML = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.NKGFNBPBCGI<IHNKINEJEML>();
				List<NBMLPMNPIMG> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.BPNNBLKPKGL();
				iHNKINEJEML?.DDEJBEKOHCL((uint)mJDGGFCLNLM.MBKFGKEGDKO, ref PLDNADKNAIA);
				foreach (NBMLPMNPIMG item in PLDNADKNAIA)
				{
					if (item.HPMLIOLJFFH == (int)mJDGGFCLNLM.HPMLIOLJFFH)
					{
						return (SpecialTargetTag)item.AOONHPOCBBJ;
					}
				}
				global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.ReleaseGlobal(PLDNADKNAIA);
			}
			return SpecialTargetTag.NONE;
		}

		public override void MFNGMIFBKOF(List<uint> DNBGBAGEJLG)
		{
			ABFIEOADAGP(DNBGBAGEJLG);
		}

		private void KIDEHHDJNGJ()
		{
			BDNHLEDMFHP.Clear();
			if (LNPMKHJONMF.MGHHIKEPMBM != 0)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(LNPMKHJONMF.MGHHIKEPMBM);
				HENNHNIGIKB(dataById.NBIMFGMFIPK, BDNHLEDMFHP);
			}
		}

		public override bool PFJKODCBAAN()
		{
			if (JNJJOHILCNH.IOJPEFJHEJM is MJDGGFCLNLM)
			{
				return JNJJOHILCNH.IOJPEFJHEJM.OPBFJDLPIAP;
			}
			return false;
		}
	}

	public class EGPKKPDBCEJ : COBCMAMFFNC
	{
		private KCNALCBOMGF.NFIPBFEBNPG MLMKFEMJLNM;

		private KIGIFPPMDJM PDBDEFPCMHD;

		private HCIIFJJBBEH PDPGDIBLIHO;

		private HHKDFLPHHAJ BPMPDIGMPAK;

		[CompilerGenerated]
		private readonly int AMEOMGBLLPO__BackingField;

		public unsafe override int FNLEFMLEHNK
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (*(byte*)(nint)/*Error near IL_0003: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: Read out of bounds.*/;
			}
		}

		public unsafe override int BOLNHJPCGLC
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (*(byte*)(nint)/*Error near IL_0003: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000a: Read out of bounds.*/;
			}
		}

		public override int OEOOIJHDHDH
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override int JDBNIGNNNPL => PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.Potential, false);

		public override int LPPJEECNJOG => PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.MaxPotential, false);

		public override int BDILEKECPDO => PDPGDIBLIHO.JOKJKBCBJAG(DevelopProperty.WillValue, false);

		public override StageSide HPMLIOLJFFH => MLMKFEMJLNM.HPMLIOLJFFH;

		public override int ODMCKCCDIFL
		{
			[CompilerGenerated]
			get
			{
				return AMEOMGBLLPO__BackingField;
			}
		}

		public override List<int> EFGPFIDHMIO
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override List<int> JFNKIECOFIL
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override PCODPEIDJAH GOIGHHDIENL
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override HHKDFLPHHAJ LCJGEJKPIFD => BPMPDIGMPAK;

		public override KIGIFPPMDJM DBAHPPGCFBH => PDBDEFPCMHD;

		public override CEAEFDODDFO AFALBEJNOGK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override CCLIEPEBJPB GOOJKACKHMK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override DKNLBJLDEBP DKNLBJLDEBP
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override IICHMKNFKGC GCIOIBPMONH
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override GEDOJPFMCMG HCMEGELGGDA
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override HAGAKAADOFL BJOJANPAOPB
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override uint ILPBKBJOJJO => PDBDEFPCMHD.BJHIGAPDGBP;

		public override List<KCNALCBOMGF.OIMNMOCEGBN> AAGHBJMBLHK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override int GCKKBKIHPHM
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB1*/;
			}
		}

		private void HABHCMHFGCM()
		{
			IIMKFKMGBDF.Clear();
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.AGOHCPGMALE, BMFPEGIEJLN: true);
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.IPDBNGPEPGA);
			for (int i = 0; i < DBAHPPGCFBH.FLJPPJJNHMC.Length; i++)
			{
				JJPGNMNLICG(IIMKFKMGBDF, DBAHPPGCFBH.FLJPPJJNHMC[i]);
			}
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.DNMLOLFKAHF);
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.HEENKKEOHHD);
			for (int j = 0; j < DBAHPPGCFBH.CEOEGBGOGGB.Length; j++)
			{
				JJPGNMNLICG(IIMKFKMGBDF, DBAHPPGCFBH.CEOEGBGOGGB[j]);
			}
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.CGGEECAOBGO);
			JJPGNMNLICG(IIMKFKMGBDF, PDBDEFPCMHD.GCPLFFLKGMH);
		}

		public EGPKKPDBCEJ(KCNALCBOMGF.NFIPBFEBNPG GABFJNBLAFK)
		{
			MLMKFEMJLNM = GABFJNBLAFK;
			PDBDEFPCMHD = MLMKFEMJLNM.OHOBGIGFMNL;
			BPMPDIGMPAK = new FEFOOLPNOHD();
			BPMPDIGMPAK.PKBKGFGNFBL(PDBDEFPCMHD, PDBDEFPCMHD.DNODFMAFGGN);
			NFGHLODJOFO = MGEPBFBKIBI.Enemy;
			KGMNBKDBELI = LOEGBKLJABD.Embattle;
			ANPKPFOAIGD = MBBIGOJMNDB.RobotEnemy;
			MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(PDBDEFPCMHD.MOLMKCBPIAH);
			BFBADFOJAOI = PDBDEFPCMHD.GECJANICDID;
			NMNNDHHFFIC = "Monster";
			CBLHHMLLKCE = GABFJNBLAFK.JJDBINEHHEK.ToString();
			PDPGDIBLIHO = new HCIIFJJBBEH(PDBDEFPCMHD.EOOJNLOIJMP, (uint)GABFJNBLAFK.JJDBINEHHEK);
			HABHCMHFGCM();
		}

		public override int KCDNHHPGFJC(DevelopProperty ADDHGEFIMJO, bool GMBJCDEDILC = false)
		{
			return PDPGDIBLIHO.JOKJKBCBJAG(ADDHGEFIMJO, false);
		}
	}

	public class NEFPPOAHIND : COBCMAMFFNC
	{
		private PCODPEIDJAH MJIOEDAMNJH;

		private EOICOPLMKAL EPKCNLCKBAA;

		private CCLIEPEBJPB EDCIGNLFJCC;

		private PropertyData OIELGDCOMKE;

		private int CFCIEBKJCEJ = -1;

		private DKNLBJLDEBP FMADMAGJDCK;

		public override int FNLEFMLEHNK
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				/*Error near IL_0003: Unknown opcode: 0xB2*/;
			}
		}

		public override int BOLNHJPCGLC
		{
			get
			{
				int iMBDBDFDNLH = EPKCNLCKBAA.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
				return KIIJPJMDIKO.AJJJKKMOHPK(DevelopProperty.MaxHp, iMBDBDFDNLH);
			}
		}

		public override int OEOOIJHDHDH
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override int JDBNIGNNNPL => EPKCNLCKBAA.PPABBJACPFG(DevelopProperty.Potential.OCIGKCMKFJN());

		public override int LPPJEECNJOG => OIELGDCOMKE.MaxPotential;

		public override int BDILEKECPDO => EPKCNLCKBAA.PPABBJACPFG(DevelopProperty.WillValue.OCIGKCMKFJN());

		public override StageSide HPMLIOLJFFH => StageSide.Player1;

		public override int ODMCKCCDIFL
		{
			get
			{
				if (CFCIEBKJCEJ == -1)
				{
					CFCIEBKJCEJ = EPKCNLCKBAA.IHEAEIAIEAK;
				}
				return CFCIEBKJCEJ;
			}
		}

		public override CCLIEPEBJPB GOOJKACKHMK => EDCIGNLFJCC;

		public override List<int> EFGPFIDHMIO
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return BPFEGBLBAOL(MJIOEDAMNJH.EFGPFIDHMIO);
				}
				return null;
			}
		}

		public override List<int> JFNKIECOFIL
		{
			get
			{
				if (MJIOEDAMNJH != null)
				{
					return FKMFKJHEBJL.IPPGDILDPGC(MJIOEDAMNJH.PEMGFIPJFAB);
				}
				return null;
			}
		}

		public override CEAEFDODDFO AFALBEJNOGK => EPKCNLCKBAA.DHANAGEHHOM;

		public override PCODPEIDJAH GOIGHHDIENL => MJIOEDAMNJH;

		public override HHKDFLPHHAJ LCJGEJKPIFD
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override DKNLBJLDEBP DKNLBJLDEBP => FMADMAGJDCK;

		public override IICHMKNFKGC GCIOIBPMONH => EPKCNLCKBAA.DHANAGEHHOM.HEBPKOOKFJM;

		public override KIGIFPPMDJM DBAHPPGCFBH
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override GEDOJPFMCMG HCMEGELGGDA
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override HAGAKAADOFL BJOJANPAOPB
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public override uint ILPBKBJOJJO => MJIOEDAMNJH.BJHIGAPDGBP;

		public override int GCKKBKIHPHM
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB1*/;
			}
		}

		public override List<KCNALCBOMGF.OIMNMOCEGBN> AAGHBJMBLHK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		private void CIOLNBFGEAE()
		{
			FMADMAGJDCK = EPKCNLCKBAA.DKNLBJLDEBP;
			if (FMADMAGJDCK != null)
			{
				FMADMAGJDCK.EIFOJDNOELJ();
			}
		}

		public override int KCDNHHPGFJC(DevelopProperty ADDHGEFIMJO, bool GMBJCDEDILC = false)
		{
			return EPKCNLCKBAA.PPABBJACPFG(ADDHGEFIMJO.OCIGKCMKFJN());
		}

		public override void MFNGMIFBKOF(List<uint> DNBGBAGEJLG)
		{
			ABFIEOADAGP(DNBGBAGEJLG);
		}

		private void HABHCMHFGCM()
		{
			IIMKFKMGBDF.Clear();
			JJPGNMNLICG(IIMKFKMGBDF, EPKCNLCKBAA.DMJJIOJFMPI.BJHIGAPDGBP, BMFPEGIEJLN: true);
			foreach (uint item in EPKCNLCKBAA.OLMGEKNINHE)
			{
				if (item != EPKCNLCKBAA.DMJJIOJFMPI.BJHIGAPDGBP)
				{
					JJPGNMNLICG(IIMKFKMGBDF, item);
				}
			}
			IIMKFKMGBDF.Sort((HACBJAAAFPE a, HACBJAAAFPE b) =>
			{
				int num = a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP;
				return (num != 0) ? num : ((int)(a.MDOEPDEILIN.BJHIGAPDGBP - b.MDOEPDEILIN.BJHIGAPDGBP));
			});
		}

		private void GIPMDINICKO()
		{
			EDCIGNLFJCC = EPKCNLCKBAA.GOOJKACKHMK;
			if (EDCIGNLFJCC == null)
			{
				EDCIGNLFJCC = new CCLIEPEBJPB(EPKCNLCKBAA.DHANAGEHHOM.JPDMBBLKAOK);
			}
		}

		public override bool HJGOHFIHMLA()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		private void LPGHBBNLIFA()
		{
			NFGHLODJOFO = MGEPBFBKIBI.Role;
			KGMNBKDBELI = LOEGBKLJABD.Embattle;
			ANPKPFOAIGD = MBBIGOJMNDB.Gun;
			MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(EPKCNLCKBAA.GOPBIHCCKAD.LOFOELMBDBM);
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(EPKCNLCKBAA.BOHJCMEPBHO);
			if (dataById != null)
			{
				BFBADFOJAOI = dataById.CLPIBAHMDDP;
			}
			else
			{
				BFBADFOJAOI = EPKCNLCKBAA.GOPBIHCCKAD.CLPIBAHMDDP;
			}
			NMNNDHHFFIC = "Avatar";
			CBLHHMLLKCE = EPKCNLCKBAA.CBLHHMLLKCE.ToString();
			MJIOEDAMNJH = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(EPKCNLCKBAA.DHANAGEHHOM.BJHIGAPDGBP);
			OIELGDCOMKE = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(MJIOEDAMNJH.NJAPFKJDJBP);
			GIPMDINICKO();
			HABHCMHFGCM();
			CIOLNBFGEAE();
			KIDEHHDJNGJ();
		}

		public NEFPPOAHIND(EOICOPLMKAL AHIMLLJCLLP)
		{
			EPKCNLCKBAA = AHIMLLJCLLP;
			LPGHBBNLIFA();
		}

		private void KIDEHHDJNGJ()
		{
			BDNHLEDMFHP.Clear();
			KOKFHKMGAHF(EPKCNLCKBAA.DHANAGEHHOM, BDNHLEDMFHP);
		}

		public override uint LMDLIHCOCKI()
		{
			return EPKCNLCKBAA.KKEKLOFIBOE;
		}

		public override bool ANBLIFNAPOH()
		{
			return true;
		}
	}

	internal class NKFCLMKLPDN
	{
		public static COBCMAMFFNC MGKKAEICGKB(GEDOJPFMCMG MJCGECFOFLP)
		{
			return new CFFDLLPMILC(MJCGECFOFLP);
		}

		public static COBCMAMFFNC MGKKAEICGKB(KCNALCBOMGF.GCGBHHKAGEM AHIMLLJCLLP)
		{
			if (AHIMLLJCLLP.LKMLPPIFJDI != null)
			{
				return new KNGKPDDPNBK(AHIMLLJCLLP);
			}
			return new BLBFPDKPFPM(AHIMLLJCLLP);
		}

		public static COBCMAMFFNC MGKKAEICGKB(HPHKNEEAIHA MHOMGIADNBB, StageSide ECPLMNIMDGH, int JJDBINEHHEK, int AIGHFDINNGE = 0, KCNALCBOMGF.HCNKHJLGEFJ BADOOPDDPLB = null)
		{
			return new PKFPFPFEEBP(MHOMGIADNBB, ECPLMNIMDGH, JJDBINEHHEK, AIGHFDINNGE, BADOOPDDPLB);
		}

		public NKFCLMKLPDN()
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

		public static COBCMAMFFNC MGKKAEICGKB(KCNALCBOMGF.NFIPBFEBNPG MHOMGIADNBB)
		{
			return new EGPKKPDBCEJ(MHOMGIADNBB);
		}

		public static COBCMAMFFNC MGKKAEICGKB(KCNALCBOMGF.NFIPBFEBNPG MHOMGIADNBB, int JJDBINEHHEK)
		{
			return new PKFPFPFEEBP(MHOMGIADNBB, JJDBINEHHEK);
		}

		public static COBCMAMFFNC MGKKAEICGKB(EOICOPLMKAL HFFBNOLPGEK)
		{
			return new NEFPPOAHIND(HFFBNOLPGEK);
		}
	}

	public class HACBJAAAFPE
	{
		public readonly HOOKCBGHHLC MDOEPDEILIN;

		public readonly uint LMFMNLLOOPJ;

		public readonly bool GJLCMMIDDGE;

		private CEAEFDODDFO DNCPDCJEAIG;

		private int DLMDBGGEANM;

		private bool KKKKJEBNGOP;

		public bool FNLGCMJABCJ
		{
			get
			{
				if (DNCPDCJEAIG == null || MDOEPDEILIN == null)
				{
					return true;
				}
				return Singleton<COMGBHKHDOF>.Instance.EDBLDCFNGPP(DNCPDCJEAIG.BJHIGAPDGBP, MDOEPDEILIN.IHCHOJFOAAJ);
			}
		}

		public int GCKKBKIHPHM => DLMDBGGEANM;

		public bool HDIMCKIIKAJ => KKKKJEBNGOP;

		public HACBJAAAFPE(HOOKCBGHHLC DMLAAAJAFLL, bool BPLAIKECKJD, CEAEFDODDFO AGFOOEIJDHF, int LMAJOIJDLBO = 0, bool OEJGDMDLELF = false)
		{
			MDOEPDEILIN = DMLAAAJAFLL;
			LMFMNLLOOPJ = DMLAAAJAFLL.LMFMNLLOOPJ;
			GJLCMMIDDGE = BPLAIKECKJD;
			DNCPDCJEAIG = AGFOOEIJDHF;
			DLMDBGGEANM = LMAJOIJDLBO;
			KKKKJEBNGOP = OEJGDMDLELF;
		}
	}

	public class LIKMPOPPMKE
	{
		[CompilerGenerated]
		private readonly AODAJENKGLL KLEGNJPPCDG__BackingField;

		[CompilerGenerated]
		private readonly uint GNHBHBFIIGH__BackingField;

		[CompilerGenerated]
		private readonly bool BAPDKKHFAFL__BackingField;

		[CompilerGenerated]
		private Dictionary<uint, uint> DKDKJGDCMOJ__BackingField;

		public AODAJENKGLL AODAJENKGLL
		{
			[CompilerGenerated]
			get
			{
				return KLEGNJPPCDG__BackingField;
			}
		}

		public uint BGIIHANHGMD
		{
			[CompilerGenerated]
			get
			{
				return GNHBHBFIIGH__BackingField;
			}
		}

		public bool NALIMGJJIGC
		{
			[CompilerGenerated]
			get
			{
				return BAPDKKHFAFL__BackingField;
			}
		}

		public Dictionary<uint, uint> AMIKNFPPBIH
		{
			[CompilerGenerated]
			get
			{
				return DKDKJGDCMOJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DKDKJGDCMOJ__BackingField = value;
			}
		}

		public LIKMPOPPMKE(uint CMIJCFHPPEM)
		{
			BAPDKKHFAFL__BackingField = false;
			AMIKNFPPBIH = new Dictionary<uint, uint>();
			AMIKNFPPBIH.set_Item(0u, CMIJCFHPPEM);
		}

		public void KKMCJIOGIAO(uint JJDBINEHHEK, uint CMIJCFHPPEM)
		{
			if (AMIKNFPPBIH == null)
			{
				AMIKNFPPBIH = new Dictionary<uint, uint>();
			}
			AMIKNFPPBIH.set_Item(JJDBINEHHEK, CMIJCFHPPEM);
		}

		public LIKMPOPPMKE(uint EGKGCKCLHHJ, AODAJENKGLL GEPMLNCEDIN, bool MNIPBEGICCN, Dictionary<uint, uint> FBBPFCBBFMI)
		{
			KLEGNJPPCDG__BackingField = GEPMLNCEDIN;
			GNHBHBFIIGH__BackingField = EGKGCKCLHHJ;
			BAPDKKHFAFL__BackingField = MNIPBEGICCN;
			AMIKNFPPBIH = FBBPFCBBFMI;
		}
	}

	public class EKOLPDHGCEM
	{
		public readonly GameObject LLJMDMEOLKJ;

		private GNOIKLMHKHD KECKBPHONND;

		private HACBJAAAFPE JAJDCPHMGPC;

		private GFButton ILPBKNNDELC;

		private Transform MECGNBLKDNB;

		private Image GBPHHNMFMHP;

		private Transform NOPPNEPJBNK;

		private Transform JPMDCECCAPA;

		private Transform FPIAGMCHEII;

		private Transform ELFEFIOPCAD;

		private Image PMEOOJGIODJ;

		private Transform IJMICHCPBPA;

		private Image DFCMLIEPLCH;

		private Transform JFANJIJFJFI;

		public EKOLPDHGCEM(GNOIKLMHKHD IIHMKDNGOAA, Transform PPJGFEAOAKE)
		{
			KECKBPHONND = IIHMKDNGOAA;
			LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			ILPBKNNDELC = component.GMBACJEEACH<GFButton>("mBtnSkill");
			MECGNBLKDNB = component.GMBACJEEACH<Transform>("mTransSkill");
			GBPHHNMFMHP = component.GMBACJEEACH<Image>("mImgSkill");
			NOPPNEPJBNK = component.GMBACJEEACH<Transform>("mTransNone");
			JPMDCECCAPA = component.GMBACJEEACH<Transform>("mTransSelected");
			JPMDCECCAPA.gameObject.SetActive(value: false);
			FPIAGMCHEII = component.GMBACJEEACH<Transform>("mTrans_ImgFrame");
			ELFEFIOPCAD = component.GMBACJEEACH<Transform>("mTrans_Element");
			PMEOOJGIODJ = component.GMBACJEEACH<Image>("mImg_Element");
			IJMICHCPBPA = component.GMBACJEEACH<Transform>("mTrans_WeaponElement");
			DFCMLIEPLCH = component.GMBACJEEACH<Image>("mImg_WeaponElement");
			JFANJIJFJFI = component.GMBACJEEACH<Transform>("mTrans_UniteUp");
			ILPBKNNDELC.onClick.AddListener(LFOBCGNGCPB);
		}

		private void LFOBCGNGCPB()
		{
			if (JAJDCPHMGPC != null && JAJDCPHMGPC.FNLGCMJABCJ)
			{
				KECKBPHONND.NFPFCHKNAKH(this, JAJDCPHMGPC);
			}
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			if (JAJDCPHMGPC == null)
			{
				JPMDCECCAPA.gameObject.SetActive(value: false);
			}
			else
			{
				JPMDCECCAPA.gameObject.SetActive(IMBDBDFDNLH);
			}
		}

		public void PKBKGFGNFBL(HACBJAAAFPE OAMIKBIBJNA)
		{
			FPNPPHIPMGF(ECACABAAFDJ: true);
			JAJDCPHMGPC = OAMIKBIBJNA;
			if (OAMIKBIBJNA != null && OAMIKBIBJNA.FNLGCMJABCJ)
			{
				HOOKCBGHHLC mDOEPDEILIN = OAMIKBIBJNA.MDOEPDEILIN;
				int num = FKMFKJHEBJL.LHLJLJLLGLG(mDOEPDEILIN.IHCHOJFOAAJ);
				ELFEFIOPCAD.gameObject.SetActive(num > 0);
				if (num > 0)
				{
					MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
					PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_Weakpoint");
				}
				FPIAGMCHEII.gameObject.SetActive(!mDOEPDEILIN.MIPELPHMBBM);
				ILPBKNNDELC.interactable = true;
				NOPPNEPJBNK.gameObject.SetActive(value: false);
				GBPHHNMFMHP.gameObject.SetActive(value: true);
				GBPHHNMFMHP.sprite = APCFNMEIDEM.CJBCCEIKJMB(OAMIKBIBJNA.MDOEPDEILIN.HJANMMINPGN, 0u);
				int num2 = FKMFKJHEBJL.CBKEMCLAKBG(mDOEPDEILIN.IHCHOJFOAAJ, OAMIKBIBJNA.GCKKBKIHPHM);
				IJMICHCPBPA.gameObject.SetActive(num2 > 0);
				if (num2 > 0)
				{
					GCHJFNAHLGD dataById2 = LKPKEOCIFAI.CGCALBCGELM.GetDataById(num2);
					if (dataById2 != null)
					{
						DFCMLIEPLCH.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_Weakpoint");
					}
				}
				JFANJIJFJFI.gameObject.SetActive(OAMIKBIBJNA.HDIMCKIIKAJ);
			}
			else
			{
				ELFEFIOPCAD.gameObject.SetActive(value: false);
				ILPBKNNDELC.interactable = false;
				NOPPNEPJBNK.gameObject.SetActive(value: true);
				GBPHHNMFMHP.gameObject.SetActive(value: false);
				IJMICHCPBPA.gameObject.SetActive(value: false);
				OCJHPGDFPFE(IMBDBDFDNLH: false);
				FPIAGMCHEII.gameObject.SetActive(value: false);
				JFANJIJFJFI.gameObject.SetActive(value: false);
			}
		}

		public void FPNPPHIPMGF(bool ECACABAAFDJ, bool GJNONNLBMBE = false)
		{
			if (!LLJMDMEOLKJ.activeSelf)
			{
				LLJMDMEOLKJ.SetActive(value: true);
			}
			if (GJNONNLBMBE && !ECACABAAFDJ)
			{
				LLJMDMEOLKJ.SetActive(value: false);
			}
		}
	}

	public class JONAPBGFOJH
	{
		public readonly GameObject LLJMDMEOLKJ;

		private NPFDGADPDPA CICFIDPHPJN;

		private GNOIKLMHKHD OEDKFDEJBOP;

		private bool DJAMJFNIMCG = true;

		private Transform CGALHNDBCOK;

		private Text JPPOIJGICHL;

		private Text MEPBLFAMDDH;

		private Text CODKLNBBDHB;

		private ScrollRect BHIFKJAJKLK;

		private Text EAHEAOIDOEJ;

		private Text OOGJGKHIBBD;

		private Text IDNGKFAHEKA;

		private Text KCINANOCFCM;

		private Text NEBDMKGBLOM;

		private Text LCBLLJLIDNL;

		private Transform CHKNIGLNLJA;

		private Image EKOOKPDFGON;

		private Text FLPFBIBLGBL;

		private Text PIMJEOCMKHB;

		private GFButton NGKCNDINBCP;

		private Text EFOKGPINLHH;

		private Text EFLCABPOMFN;

		private GridLayout[] GBHCHCNIKPJ = new GridLayout[3];

		private uint GFAPAMANJPJ = 1u;

		private HOOKCBGHHLC LKALAAJENMF;

		private string IKPAHPEBIEN = "";

		private string HPBLCLIMMHE = "";

		private Animator IJKLMKIKJAM;

		private GFPSNavigableGrid HPDBJKGJCGO;

		public List<GameObject> KIDBCBEBCOO = new List<GameObject>();

		private string[] CILDPFHNKHH = new string[5] { "f76b0c", "1f80e2", "f0af14", "cbe731", "4a4a4a" };

		private int[] CIPCGLMMJJH = new int[5] { 80202, 80203, 80204, 80205, 80049 };

		public JONAPBGFOJH(NPFDGADPDPA BKMIBLCAJDA, GNOIKLMHKHD IIHMKDNGOAA)
		{
			CICFIDPHPJN = BKMIBLCAJDA;
			CICFIDPHPJN.FCFNLHPLCLB.onClick.AddListener(MLPAADJLEPK);
			OEDKFDEJBOP = IIHMKDNGOAA;
			LuaBindingNew component = BKMIBLCAJDA.JOOJNOAKAME.GetComponent<LuaBindingNew>();
			GBHCHCNIKPJ[0] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_9x9");
			GBHCHCNIKPJ[1] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_17x17");
			GBHCHCNIKPJ[2] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_21x21");
			DJAMJFNIMCG = DOIAAKIFOEE.LBEADNHFGAP;
			CICFIDPHPJN.OPNOHLJHINC.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
			HPDBJKGJCGO = CICFIDPHPJN.IOEFNKOAPHO.GetComponentInChildren<GFPSNavigableGrid>();
		}

		public void GAFICLJDAFO(HACBJAAAFPE OAMIKBIBJNA, COBCMAMFFNC MIOMIMFHMJI, bool PAKENBFMBAL = true)
		{
			int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.NLCEOGLCJCH ?? 0;
			CICFIDPHPJN.IOEFNKOAPHO.gameObject.SetActive(value: true);
			LKALAAJENMF = OAMIKBIBJNA.MDOEPDEILIN;
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI;
			FKMFKJHEBJL.LJFFMCFOPHK(gEDOJPFMCMG, out var EJPEBFLLLEB);
			int mFEDIPDEJIO = (int)JJIHCAPFEHO.NJGGFEKFFDH(MIOMIMFHMJI.LMDLIHCOCKI());
			if ((MIOMIMFHMJI.NFGHLODJOFO == MGEPBFBKIBI.Role) & PAKENBFMBAL)
			{
				CICFIDPHPJN.BMKLKJDBMEK.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, mFEDIPDEJIO, EJPEBFLLLEB))) + " " + string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), LKALAAJENMF.ELDHIKJAECJ(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0, EJPEBFLLLEB)));
			}
			else
			{
				CICFIDPHPJN.BMKLKJDBMEK.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, mFEDIPDEJIO, EJPEBFLLLEB)));
			}
			CICFIDPHPJN.EAAHPNIPOJJ.gameObject.SetActive(value: false);
			CICFIDPHPJN.KINKHIFEBML.gameObject.SetActive(value: false);
			HOOKCBGHHLC lKALAAJENMF = LKALAAJENMF;
			int num = FKMFKJHEBJL.CIKNAPGFBME(MIOMIMFHMJI.ILPBKBJOJJO, LKALAAJENMF.IHCHOJFOAAJ);
			if (num != 0)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num);
				if (dataById != null)
				{
					lKALAAJENMF = dataById;
				}
			}
			int num2 = FKMFKJHEBJL.LHLJLJLLGLG(LKALAAJENMF.BJHIGAPDGBP, gEDOJPFMCMG, LKALAAJENMF.IICKLJABBIB(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(MIOMIMFHMJI.LMDLIHCOCKI()), EJPEBFLLLEB)).BJHIGAPDGBP);
			CICFIDPHPJN.EAAHPNIPOJJ.gameObject.SetActive(num2 != 0);
			if (num2 > 0)
			{
				MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num2);
				CICFIDPHPJN.EAAHPNIPOJJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_Weakpoint");
			}
			int num3 = FKMFKJHEBJL.CBKEMCLAKBG(LKALAAJENMF.BJHIGAPDGBP, MIOMIMFHMJI.GCKKBKIHPHM);
			CICFIDPHPJN.KINKHIFEBML.gameObject.SetActive(num3 != 0);
			if (num3 > 0)
			{
				GCHJFNAHLGD dataById3 = LKPKEOCIFAI.CGCALBCGELM.GetDataById(num3);
				CICFIDPHPJN.KINKHIFEBML.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById3.HJANMMINPGN + "_Weakpoint");
			}
			string text = FKMFKJHEBJL.KBGHPMDONAK(lKALAAJENMF, MIOMIMFHMJI.ILPBKBJOJJO, (int)MIOMIMFHMJI.ANPKPFOAIGD);
			if (!string.IsNullOrEmpty(text))
			{
				uint result = uint.MaxValue;
				if (uint.TryParse(text, out result) && result == 0)
				{
					CICFIDPHPJN.LBKDJOEPNLK.gameObject.SetActive(value: false);
				}
				else
				{
					CICFIDPHPJN.LBKDJOEPNLK.text = HOMJKCMHFCE.OEFJKLGKDEC(80344) + text;
					CICFIDPHPJN.LBKDJOEPNLK.gameObject.SetActive(value: true);
				}
			}
			else
			{
				CICFIDPHPJN.LBKDJOEPNLK.gameObject.SetActive(value: false);
			}
			if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.CPMAFHKJNGC(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(MIOMIMFHMJI.LMDLIHCOCKI()), EJPEBFLLLEB)))))
			{
				CICFIDPHPJN.MPLMHLELKPO.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.CPMAFHKJNGC(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(MIOMIMFHMJI.LMDLIHCOCKI()), EJPEBFLLLEB)));
				CICFIDPHPJN.MPLMHLELKPO.gameObject.SetActive(value: true);
			}
			else
			{
				CICFIDPHPJN.MPLMHLELKPO.gameObject.SetActive(value: false);
			}
			CICFIDPHPJN.FGNFCIILAAF.text = "";
			CICFIDPHPJN.INKFBOPDKHI.gameObject.SetActive(LKALAAJENMF.FNCNCBJOBGL != 0);
			CICFIDPHPJN.DLAJEJPHEAE.text = LKALAAJENMF.FNCNCBJOBGL.ToString();
			if (gEDOJPFMCMG != null)
			{
				if (gEDOJPFMCMG.KFEFKPKMNBF <= (int)LKALAAJENMF.MHPOBCKNJDL)
				{
					_ = gEDOJPFMCMG.KFEFKPKMNBF;
				}
				else
				{
					_ = LKALAAJENMF.MHPOBCKNJDL;
				}
				CICFIDPHPJN.JBFFOGLCIHO.text = $"{LKALAAJENMF.MHPOBCKNJDL}";
			}
			else
			{
				CICFIDPHPJN.JBFFOGLCIHO.text = LKALAAJENMF.OIANFKMHNNL.ToString();
			}
			bool flag = LKALAAJENMF.GNJALFFJDMC != 0;
			CICFIDPHPJN.LGPHPJBKLCO.text = LKALAAJENMF.GNJALFFJDMC.ToString();
			CICFIDPHPJN.MLLHLNMGJNH.gameObject.SetActive(flag);
			CICFIDPHPJN.BIFNFAOLLAE.gameObject.SetActive(!flag && LKALAAJENMF.OIANFKMHNNL != 0);
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			MIOMIMFHMJI.MFNGMIFBKOF(list);
			string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(LKALAAJENMF.BJHIGAPDGBP, PIICEPJKBHJ: false, MIOMIMFHMJI.LMDLIHCOCKI(), list, MIOMIMFHMJI.HPMLIOLJFFH, HDOJJLEPBFK: false, 0, EJPEBFLLLEB);
			string aHNGDJFGGCL2 = FKMFKJHEBJL.EFNLGEADBIC(LKALAAJENMF.BJHIGAPDGBP, PIICEPJKBHJ: true, 0u, null, StageSide.Player1, HDOJJLEPBFK: true, 0, EJPEBFLLLEB);
			EEEDIEHKNPC eEEDIEHKNPC = new EEEDIEHKNPC(MIOMIMFHMJI.LMDLIHCOCKI(), list, MIOMIMFHMJI.HPMLIOLJFFH, MIOMIMFHMJI.BJHIGAPDGBP);
			eEEDIEHKNPC.HFJKIOJDCEP(LKALAAJENMF.BJHIGAPDGBP);
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
			IKPAHPEBIEN = EOICOPLMKAL.JGDNDCLHBNO(LKALAAJENMF.BJHIGAPDGBP, aHNGDJFGGCL, eEEDIEHKNPC);
			HPBLCLIMMHE = EOICOPLMKAL.JGDNDCLHBNO(LKALAAJENMF.BJHIGAPDGBP, aHNGDJFGGCL2, eEEDIEHKNPC);
			JIIJABOAFEK();
			CICFIDPHPJN.CBJJCKPAKHJ.HHPJPPAPFEG("Bool", DJAMJFNIMCG);
			AJGBDHKNDPM.GGHAMHMPCJB(CICFIDPHPJN.KHCGIIDNHKG, MIOMIMFHMJI.AENAHKGIEBP, LKALAAJENMF, EFDIEAOEGJM: true, null, MIOMIMFHMJI.ILPBKBJOJJO);
			FKMFKJHEBJL.HAPICFANANA(CICFIDPHPJN.DJMDJIPOJBD, CICFIDPHPJN.OCBBCODEPGO, lKALAAJENMF, Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.NLCEOGLCJCH ?? 0, (int)MIOMIMFHMJI.LMDLIHCOCKI());
		}

		private void OMLDKCBODBK(string OBGGDNDAEMK, PointerEventData ADALLBJPIBL)
		{
			if (OBGGDNDAEMK != null && OBGGDNDAEMK.Length > 0)
			{
				OEDKFDEJBOP.MFKDPNIAFKE(OBGGDNDAEMK, HPDBJKGJCGO);
			}
		}

		public void NJJGCEIPKMG(uint MICLJJNHJEA)
		{
			GFAPAMANJPJ = MICLJJNHJEA;
		}

		private void MLPAADJLEPK()
		{
			DJAMJFNIMCG = !DJAMJFNIMCG;
			DOIAAKIFOEE.LBEADNHFGAP = DJAMJFNIMCG;
			CICFIDPHPJN.CBJJCKPAKHJ.HHPJPPAPFEG("Bool", DJAMJFNIMCG);
			JIIJABOAFEK();
		}

		private void JIIJABOAFEK()
		{
			string text = "";
			if (!DJAMJFNIMCG)
			{
				text = IKPAHPEBIEN;
				CICFIDPHPJN.AEAOKOLNOKM.text = HOMJKCMHFCE.OEFJKLGKDEC(901072);
			}
			else
			{
				text = HPBLCLIMMHE;
				CICFIDPHPJN.AEAOKOLNOKM.text = HOMJKCMHFCE.OEFJKLGKDEC(901071);
			}
			CICFIDPHPJN.OPNOHLJHINC.text = text;
		}

		public void GCOIBHGFMOC()
		{
			CICFIDPHPJN.FCFNLHPLCLB.onClick.RemoveListener(MLPAADJLEPK);
		}
	}

	private class NJKKHHEHPIJ
	{
		private class LINNHJMIDID
		{
			private class HCLFBJKAPBM
			{
				[CompilerGenerated]
				private readonly Transform EIJPCJIILFC__BackingField;

				[CompilerGenerated]
				private readonly LINNHJMIDID MKJLCLPLDFM__BackingField;

				private GFPSNavigableGrid HPDBJKGJCGO;

				private UIRichText KNFMGJPOLJL;

				private Text GBJIBGENKCK;

				public Transform MEEDMDMIPFM
				{
					[CompilerGenerated]
					get
					{
						return EIJPCJIILFC__BackingField;
					}
				}

				private LINNHJMIDID OGAHJJLDFAI
				{
					[CompilerGenerated]
					get
					{
						return MKJLCLPLDFM__BackingField;
					}
				}

				private void OMLDKCBODBK(string OBGGDNDAEMK, PointerEventData ADALLBJPIBL)
				{
					if (OBGGDNDAEMK != null && OBGGDNDAEMK.Length > 0)
					{
						OGAHJJLDFAI.OEDKFDEJBOP.MFKDPNIAFKE(OBGGDNDAEMK, HPDBJKGJCGO);
					}
				}

				public HCLFBJKAPBM(Transform IIHMKDNGOAA, LINNHJMIDID AGFOOEIJDHF)
				{
					EIJPCJIILFC__BackingField = IIHMKDNGOAA;
					LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
					component.GMBACJEEACH<Transform>("mTrans_No").KJKHOEOBEPE(JLDANEKNAAH: false);
					component.GMBACJEEACH<Transform>("mTrans_Activation").KJKHOEOBEPE(JLDANEKNAAH: true);
					KNFMGJPOLJL = component.GMBACJEEACH<UIRichText>("mUIRichText_Text_Info");
					GBJIBGENKCK = component.GMBACJEEACH<Text>("mText_Lv");
					component.GMBACJEEACH<Transform>("mTrans_GrpLine");
					MKJLCLPLDFM__BackingField = AGFOOEIJDHF;
					HPDBJKGJCGO = OGAHJJLDFAI.OEDKFDEJBOP.CICFIDPHPJN.MONKKGICLCA.GetComponentInChildren<GFPSNavigableGrid>();
					KNFMGJPOLJL.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
				}

				public void PKBKGFGNFBL(HOOKCBGHHLC LKALAAJENMF, uint JJDBINEHHEK, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1)
				{
					KNFMGJPOLJL.text = FKMFKJHEBJL.GCFGFDPMHFF(LKALAAJENMF.BJHIGAPDGBP, PIICEPJKBHJ: false, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH);
					GBJIBGENKCK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592001), (JJDBINEHHEK + 1).ToString());
				}
			}

			public GNOIKLMHKHD OEDKFDEJBOP;

			private Transform IIHMKDNGOAA;

			private Text ALMMPFIOPIG;

			private UIRichText GDHGEMNKJBC;

			private Image BKANLOJNPCJ;

			private CanvasGroup MNEOFADJMDJ;

			private ScrollListChild LNGAFIFKFOJ;

			private List<HCLFBJKAPBM> CIKOEHKNNJP = new List<HCLFBJKAPBM>();

			private GFPSNavigableGrid HPDBJKGJCGO;

			public Transform MEEDMDMIPFM => IIHMKDNGOAA;

			public void OOBMAFNFHCM()
			{
				IIHMKDNGOAA.gameObject.SetActive(value: true);
			}

			public LINNHJMIDID(Transform IIHMKDNGOAA, GNOIKLMHKHD AICPCBCHAFD)
			{
				this.IIHMKDNGOAA = IIHMKDNGOAA;
				OEDKFDEJBOP = AICPCBCHAFD;
				LPGHBBNLIFA();
				HPDBJKGJCGO = OEDKFDEJBOP.CICFIDPHPJN.MONKKGICLCA.GetComponentInChildren<GFPSNavigableGrid>();
			}

			public void PKBKGFGNFBL(LIKMPOPPMKE OFNPGFHPPAI, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1)
			{
				if (OFNPGFHPPAI != null && !OFNPGFHPPAI.NALIMGJJIGC && OFNPGFHPPAI.AMIKNFPPBIH.Count > 0)
				{
					LNGAFIFKFOJ.KJKHOEOBEPE(JLDANEKNAAH: false);
					GDHGEMNKJBC.KJKHOEOBEPE(JLDANEKNAAH: true);
					HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(OFNPGFHPPAI.AMIKNFPPBIH.get_Item(0u));
					string text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.BJHIGAPDGBP, PIICEPJKBHJ: false, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH);
					ALMMPFIOPIG.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
					GDHGEMNKJBC.text = text;
					return;
				}
				if (OFNPGFHPPAI != null && OFNPGFHPPAI.NALIMGJJIGC)
				{
					foreach (HCLFBJKAPBM item in CIKOEHKNNJP)
					{
						item.MEEDMDMIPFM.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					LNGAFIFKFOJ.KJKHOEOBEPE(JLDANEKNAAH: true);
					GDHGEMNKJBC.KJKHOEOBEPE(JLDANEKNAAH: false);
					NDODIDCKCDK dataById2 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(OFNPGFHPPAI.BGIIHANHGMD);
					if (dataById2 != null)
					{
						ALMMPFIOPIG.text = dataById2.BNPGJJJBJDO.EFBNCCHMFCE;
					}
					int num = 0;
					{
						foreach (KeyValuePair<uint, uint> item2 in OFNPGFHPPAI.AMIKNFPPBIH)
						{
							BOCNKCOEKGL(num, item2.Value, item2.Key, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH);
							num++;
						}
						return;
					}
				}
				ALMMPFIOPIG.text = string.Empty;
				GDHGEMNKJBC.text = string.Empty;
			}

			public void PKBKGFGNFBL(GCBPHKHPKBE IDEMJDODJOK)
			{
				ALMMPFIOPIG.text = JPKBLHJDOAI.MEKONCAOKFG(IDEMJDODJOK.MOLMKCBPIAH);
				GDHGEMNKJBC.text = FKMFKJHEBJL.GCFGFDPMHFF(IDEMJDODJOK.BJHIGAPDGBP);
			}

			private HCLFBJKAPBM BOCNKCOEKGL(int LMOJOLOLOCJ, uint CMIJCFHPPEM, uint JJDBINEHHEK, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1)
			{
				HCLFBJKAPBM hCLFBJKAPBM = null;
				if (CIKOEHKNNJP.Count <= LMOJOLOLOCJ)
				{
					hCLFBJKAPBM = new HCLFBJKAPBM(LNGAFIFKFOJ.AGKMMNILDEP(), this);
					CIKOEHKNNJP.Add(hCLFBJKAPBM);
				}
				else
				{
					hCLFBJKAPBM = CIKOEHKNNJP.get_Item(LMOJOLOLOCJ);
				}
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
				hCLFBJKAPBM.PKBKGFGNFBL(dataById, JJDBINEHHEK, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH);
				hCLFBJKAPBM.MEEDMDMIPFM.KJKHOEOBEPE(JLDANEKNAAH: true);
				return hCLFBJKAPBM;
			}

			public void IPFLEELCCJC(bool JMIBAFKJDJF)
			{
				BKANLOJNPCJ.KJKHOEOBEPE(JMIBAFKJDJF);
				if (JMIBAFKJDJF && MNEOFADJMDJ != null && BKANLOJNPCJ != null)
				{
					BKANLOJNPCJ.transform.localScale = Vector3.one;
					MNEOFADJMDJ.alpha = 1f;
				}
			}

			public void PKBKGFGNFBL(LBJPEKAOIOD OGANBENPGFE)
			{
				ALMMPFIOPIG.text = JPKBLHJDOAI.MEKONCAOKFG(OGANBENPGFE.BJCDJCJFPNF);
				GDHGEMNKJBC.text = JPKBLHJDOAI.MEKONCAOKFG(OGANBENPGFE.DINPPPAHJCF);
			}

			private void OMLDKCBODBK(string OBGGDNDAEMK, PointerEventData ADALLBJPIBL)
			{
				if (OBGGDNDAEMK != null && OBGGDNDAEMK.Length > 0)
				{
					OEDKFDEJBOP.MFKDPNIAFKE(OBGGDNDAEMK, HPDBJKGJCGO);
				}
			}

			public void PKBKGFGNFBL(string FGEANDDHBBM, string CKDEHPPKOEB)
			{
				ALMMPFIOPIG.text = FGEANDDHBBM;
				GDHGEMNKJBC.text = CKDEHPPKOEB;
			}

			private void LPGHBBNLIFA()
			{
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				ALMMPFIOPIG = component.GMBACJEEACH<Text>("mText_SkillName");
				GDHGEMNKJBC = component.GMBACJEEACH<UIRichText>("mText_Describe");
				BKANLOJNPCJ = component.GMBACJEEACH<Image>("mImgLine");
				MNEOFADJMDJ = BKANLOJNPCJ.GetComponent<CanvasGroup>();
				LNGAFIFKFOJ = component.GMBACJEEACH<ScrollListChild>("mTransLv");
				GDHGEMNKJBC.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
			}
		}

		[CompilerGenerated]
		private sealed class MPMFJDPBEIG
		{
			public JPFDABOIMFF curTeam;

			public JABKANNGELA primalGunData;

			public NJKKHHEHPIJ _003C_003E4__this;

			public MPMFJDPBEIG()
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

			internal void AEAEDNBLKAF(object obj)
			{
				curTeam.NDHMMAOAIGH.HPPAFMDLCNE(primalGunData);
				curTeam.NDHMMAOAIGH.GCAJCAIMMKM(curTeam.NDHMMAOAIGH, curTeam.DPCKILMDLDD, _003C_003E4__this.GFBIILCJGEK.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				_003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}
		}

		public GNOIKLMHKHD OEDKFDEJBOP;

		private NPFDGADPDPA IIHMKDNGOAA;

		private CEAEFDODDFO AHIMLLJCLLP;

		private StageSide ECPLMNIMDGH;

		private uint LNEABCGEHLO;

		private List<LIKMPOPPMKE> GOOJMDOMFLA;

		private List<uint> FMGPIGMAKNB;

		private COBCMAMFFNC GFBIILCJGEK;

		private List<LINNHJMIDID> OFJKJKKKONM = new List<LINNHJMIDID>();

		private Text MMACMFAFNKK;

		private Transform NPFEDHFPJLK;

		private Transform KKAIMPNNAAA;

		private Text CAEOKFGGKIA;

		private Text ECMBBPGCOMH;

		private Transform COAIHBDKOAB;

		private Image ADBMNADOLAN;

		private Text DAFGLEAALNA;

		private Transform BLGPGCBNEPJ;

		private Transform ONCGAHINIHI;

		private Transform NGPDEFPOCOP;

		private Button OBNJADNHDIM;

		private Button HKPFPFAAHAL;

		public void OOBMAFNFHCM()
		{
			bool flag = false;
			EPNNNCCGOGF();
			int num = 0;
			foreach (LIKMPOPPMKE item in GOOJMDOMFLA)
			{
				LINNHJMIDID lINNHJMIDID = HJEOKOMLBOI(num);
				lINNHJMIDID.PKBKGFGNFBL(item, LNEABCGEHLO, FMGPIGMAKNB, ECPLMNIMDGH);
				num++;
				flag = true;
				lINNHJMIDID.OOBMAFNFHCM();
			}
			IIHMKDNGOAA.HKMNILOIGFG.gameObject.SetActive(flag);
			IIHMKDNGOAA.PJLHAMOBKEE.gameObject.SetActive(!flag);
		}

		public void PJEFMMNCFNP()
		{
			if (OFJKJKKKONM == null)
			{
				return;
			}
			int num = 0;
			foreach (LINNHJMIDID item in OFJKJKKKONM)
			{
				if (item.MEEDMDMIPFM.gameObject.activeSelf)
				{
					num++;
				}
			}
			for (int num2 = OFJKJKKKONM.Count - 1; num2 >= 0; num2--)
			{
				OFJKJKKKONM.get_Item(num2).IPFLEELCCJC(num2 < num - 1);
			}
		}

		private LINNHJMIDID HJEOKOMLBOI(int LMOJOLOLOCJ)
		{
			LINNHJMIDID lINNHJMIDID = null;
			if (OFJKJKKKONM.Count <= LMOJOLOLOCJ)
			{
				lINNHJMIDID = new LINNHJMIDID(IIHMKDNGOAA.APAJHMDLHCB.AGKMMNILDEP(), OEDKFDEJBOP);
				OFJKJKKKONM.Add(lINNHJMIDID);
			}
			else
			{
				lINNHJMIDID = OFJKJKKKONM.get_Item(LMOJOLOLOCJ);
			}
			return lINNHJMIDID;
		}

		public void BFLKNNCPODD(HHKDFLPHHAJ MHOMGIADNBB)
		{
			EPNNNCCGOGF();
			GBNIEFMANKP dataById = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(MHOMGIADNBB.JCPNFEADALM, ignoreEmpty: true);
			if (dataById != null)
			{
				LINNHJMIDID lINNHJMIDID = HJEOKOMLBOI(0);
				lINNHJMIDID.PKBKGFGNFBL(dataById.MOLMKCBPIAH.EFBNCCHMFCE, dataById.LFGKLDPELDJ.EFBNCCHMFCE);
				lINNHJMIDID.OOBMAFNFHCM();
			}
			ODNFEKDPAEE dataById2 = LKPKEOCIFAI.KBFCCFEMJKH.GetDataById(MHOMGIADNBB.FJBAKNMHFBM, ignoreEmpty: true);
			if (dataById2 != null)
			{
				LINNHJMIDID lINNHJMIDID2 = HJEOKOMLBOI(1);
				lINNHJMIDID2.PKBKGFGNFBL(dataById2.PKODEHJJAIN.EFBNCCHMFCE, dataById2.ELIEFCODFFK.EFBNCCHMFCE);
				lINNHJMIDID2.OOBMAFNFHCM();
			}
			IIHMKDNGOAA.HKMNILOIGFG.gameObject.SetActive(value: true);
			IIHMKDNGOAA.PJLHAMOBKEE.gameObject.SetActive(value: false);
		}

		public void CEIGJMKAENM(KIGIFPPMDJM MOFOMJJHKDO)
		{
			EPNNNCCGOGF();
			GBNIEFMANKP dataById = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(MOFOMJJHKDO.JCPNFEADALM, ignoreEmpty: true);
			if (dataById != null)
			{
				LINNHJMIDID lINNHJMIDID = HJEOKOMLBOI(0);
				lINNHJMIDID.PKBKGFGNFBL(dataById.MOLMKCBPIAH.EFBNCCHMFCE, dataById.LFGKLDPELDJ.EFBNCCHMFCE);
				lINNHJMIDID.OOBMAFNFHCM();
			}
			ODNFEKDPAEE dataById2 = LKPKEOCIFAI.KBFCCFEMJKH.GetDataById(MOFOMJJHKDO.FJBAKNMHFBM, ignoreEmpty: true);
			if (dataById != null)
			{
				LINNHJMIDID lINNHJMIDID2 = HJEOKOMLBOI(1);
				lINNHJMIDID2.PKBKGFGNFBL(dataById2.PKODEHJJAIN.EFBNCCHMFCE, dataById2.ELIEFCODFFK.EFBNCCHMFCE);
				lINNHJMIDID2.OOBMAFNFHCM();
			}
			IIHMKDNGOAA.HKMNILOIGFG.gameObject.SetActive(value: true);
			IIHMKDNGOAA.PJLHAMOBKEE.gameObject.SetActive(value: false);
		}

		public void AGMGEFJLCJM(COBCMAMFFNC MIOMIMFHMJI)
		{
			GFBIILCJGEK = MIOMIMFHMJI;
			INFCPEFOKOM();
			KNNAMIDAABA();
		}

		public void ELJNLKPOMEG(KIGIFPPMDJM MOFOMJJHKDO)
		{
			EPNNNCCGOGF();
			for (int i = 0; i < MOFOMJJHKDO.ACAHCHMDFHE.Length; i++)
			{
				LINNHJMIDID lINNHJMIDID = HJEOKOMLBOI(i);
				lINNHJMIDID.PKBKGFGNFBL(LKPKEOCIFAI.PNAOBMAGJLO.GetDataById(MOFOMJJHKDO.ACAHCHMDFHE[i]));
				lINNHJMIDID.OOBMAFNFHCM();
			}
			IIHMKDNGOAA.HKMNILOIGFG.gameObject.SetActive(value: true);
			IIHMKDNGOAA.PJLHAMOBKEE.gameObject.SetActive(value: false);
		}

		public NJKKHHEHPIJ(NPFDGADPDPA IIHMKDNGOAA, GNOIKLMHKHD AICPCBCHAFD)
		{
			this.IIHMKDNGOAA = IIHMKDNGOAA;
			OEDKFDEJBOP = AICPCBCHAFD;
			LuaBindingNew component = IIHMKDNGOAA.MONKKGICLCA.GetComponent<LuaBindingNew>();
			BLGPGCBNEPJ = component.GMBACJEEACH<Transform>("mTransTalentAction");
			ONCGAHINIHI = component.GMBACJEEACH<Transform>("mBtnTalentChange");
			NGPDEFPOCOP = component.GMBACJEEACH<Transform>("mTransTalentRev");
			OBNJADNHDIM = component.GMBACJEEACH<Button>("mBtnTalentRev");
			BLGPGCBNEPJ.gameObject.SetActive(Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
			HKPFPFAAHAL = ONCGAHINIHI.GetComponent<UIContainer>().BAELAHFIHKD();
			HKPFPFAAHAL.onClick.RemoveAllListeners();
			HKPFPFAAHAL.onClick.AddListener(ANGJFABCNKA);
			OBNJADNHDIM.onClick.RemoveAllListeners();
			OBNJADNHDIM.onClick.AddListener(CHMJCCBAHBD);
		}

		public void FJCBEKEDNED(HHKDFLPHHAJ MHOMGIADNBB)
		{
			EPNNNCCGOGF();
			for (int i = 0; i < MHOMGIADNBB.EMEHIDIAAOD.Count; i++)
			{
				LINNHJMIDID lINNHJMIDID = HJEOKOMLBOI(i);
				lINNHJMIDID.PKBKGFGNFBL(LKPKEOCIFAI.PNAOBMAGJLO.GetDataById(MHOMGIADNBB.EMEHIDIAAOD.get_Item(i)));
				lINNHJMIDID.OOBMAFNFHCM();
			}
			IIHMKDNGOAA.HKMNILOIGFG.gameObject.SetActive(value: true);
			IIHMKDNGOAA.PJLHAMOBKEE.gameObject.SetActive(value: false);
		}

		private void KNNAMIDAABA()
		{
			if (GFBIILCJGEK == null || !GFBIILCJGEK.HJGOHFIHMLA() || !Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				NGPDEFPOCOP.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			bool jLDANEKNAAH = false;
			if (Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				foreach (GGABKPMIJAH item in jPFDABOIMFF.PEMGGLMMMJE)
				{
					if (item.MKBACBHADCP && item.IHCHOJFOAAJ == GFBIILCJGEK.ILPBKBJOJJO)
					{
						jLDANEKNAAH = true;
					}
				}
			}
			NGPDEFPOCOP.KJKHOEOBEPE(jLDANEKNAAH);
		}

		public void EPNNNCCGOGF()
		{
			foreach (LINNHJMIDID item in OFJKJKKKONM)
			{
				item.MEEDMDMIPFM.gameObject.SetActive(value: false);
			}
		}

		public void GCOIBHGFMOC()
		{
			foreach (LINNHJMIDID item in OFJKJKKKONM)
			{
				UnityEngine.Object.Destroy(item.MEEDMDMIPFM.gameObject);
			}
		}

		public void FJCKNDEFDKB()
		{
			OOBMAFNFHCM();
		}

		public void PKBKGFGNFBL(HAGAKAADOFL DMLAAAJAFLL, uint LNEABCGEHLO = 0u, List<LIKMPOPPMKE> PDBFCDBAIKA = null, List<uint> OPPAEPEPHHI = null, StageSide ECPLMNIMDGH = StageSide.Player1)
		{
			this.LNEABCGEHLO = LNEABCGEHLO;
			GOOJMDOMFLA = PDBFCDBAIKA;
			FMGPIGMAKNB = OPPAEPEPHHI;
			this.ECPLMNIMDGH = ECPLMNIMDGH;
			FJCKNDEFDKB();
		}

		private void INFCPEFOKOM()
		{
			ONCGAHINIHI.KJKHOEOBEPE(GFBIILCJGEK != null && GFBIILCJGEK.HJGOHFIHMLA() && Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
		}

		public void PKBKGFGNFBL(CEAEFDODDFO AHIMLLJCLLP, uint LNEABCGEHLO = 0u, List<LIKMPOPPMKE> PDBFCDBAIKA = null, List<uint> OPPAEPEPHHI = null, StageSide ECPLMNIMDGH = StageSide.Player1)
		{
			this.AHIMLLJCLLP = AHIMLLJCLLP;
			this.LNEABCGEHLO = LNEABCGEHLO;
			GOOJMDOMFLA = PDBFCDBAIKA;
			FMGPIGMAKNB = OPPAEPEPHHI;
			this.ECPLMNIMDGH = ECPLMNIMDGH;
			FJCKNDEFDKB();
		}

		private void CHMJCCBAHBD()
		{
			MPMFJDPBEIG CS_0024_003C_003E8__locals13 = new MPMFJDPBEIG();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.curTeam = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			if (CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH?.DEHPDKDDMCN(GFBIILCJGEK.ILPBKBJOJJO) == null)
			{
				UnityEngine.Debug.LogError("无法找到预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + GFBIILCJGEK.ILPBKBJOJJO);
				return;
			}
			CS_0024_003C_003E8__locals13.primalGunData = CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD.DEHPDKDDMCN(GFBIILCJGEK.ILPBKBJOJJO);
			if (CS_0024_003C_003E8__locals13.primalGunData == null)
			{
				UnityEngine.Debug.LogError("无法找到原始预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + GFBIILCJGEK.ILPBKBJOJJO);
				return;
			}
			MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620035L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
			{
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.HPPAFMDLCNE(CS_0024_003C_003E8__locals13.primalGunData);
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.GCAJCAIMMKM(CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH, CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD, CS_0024_003C_003E8__locals13._003C_003E4__this.GFBIILCJGEK.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				CS_0024_003C_003E8__locals13._003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}

		private void ANGJFABCNKA()
		{
			NDHMMAOAIGH jIKMODPDOFI = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML().NDHMMAOAIGH;
			CNHKAIGGCEJ.OMGKJKOIMBP lCHDHKPOFMB = new CNHKAIGGCEJ.OMGKJKOIMBP(AHIMLLJCLLP.BJHIGAPDGBP, jIKMODPDOFI, CNHKAIGGCEJ.BCFKPPDIGDJ.TalentKey, JLONGFKKJCA);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationBarrackDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}

		private void JLONGFKKJCA(JABKANNGELA HPAIIEKCBNN)
		{
			if (HPAIIEKCBNN != null)
			{
				JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
				IICHMKNFKGC LHLNGPHLMOB = HPAIIEKCBNN.GCIOIBPMONH;
				EOICOPLMKAL hFFBNOLPGEK = EOICOPLMKAL.HDKOLHJFODF(HPAIIEKCBNN);
				if (LHLNGPHLMOB != null && !MGBILBPFPJF.PPCOPKPBGPJ(hFFBNOLPGEK, LHLNGPHLMOB))
				{
					MGBILBPFPJF.IOCIJGEPBOH(hFFBNOLPGEK, ref LHLNGPHLMOB);
					HPAIIEKCBNN.NCCLKIHCLEC(LHLNGPHLMOB.Clone());
				}
				jPFDABOIMFF.NDHMMAOAIGH.HPPAFMDLCNE(HPAIIEKCBNN);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				KNNAMIDAABA();
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}
		}
	}

	public class BMBINPIKKFB
	{
		public class HAOBPCDLKAC
		{
			public GNOIKLMHKHD OEDKFDEJBOP;

			private UIRichText MIMGHGNCBCP;

			private GameObject EANLGNOHIBE;

			private GFPSNavigableGrid HPDBJKGJCGO;

			public HAOBPCDLKAC(Transform IIHMKDNGOAA, uint CMIJCFHPPEM, GNOIKLMHKHD AICPCBCHAFD)
			{
				OEDKFDEJBOP = AICPCBCHAFD;
				EANLGNOHIBE = IIHMKDNGOAA.gameObject;
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				MIMGHGNCBCP = component.GMBACJEEACH<UIRichText>("mText_Describe");
				PKBKGFGNFBL(CMIJCFHPPEM);
				MIMGHGNCBCP.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
				HPDBJKGJCGO = AICPCBCHAFD.CICFIDPHPJN.KMDCBDDIEAA.GetComponentInChildren<GFPSNavigableGrid>();
			}

			public void PKBKGFGNFBL(uint CMIJCFHPPEM)
			{
				MIMGHGNCBCP.text = FKMFKJHEBJL.GCFGFDPMHFF(CMIJCFHPPEM);
			}

			public void FPNPPHIPMGF(bool ECACABAAFDJ)
			{
				EANLGNOHIBE.SetActive(ECACABAAFDJ);
			}

			private void OMLDKCBODBK(string OBGGDNDAEMK, PointerEventData ADALLBJPIBL)
			{
				if (OBGGDNDAEMK != null && OBGGDNDAEMK.Length > 0)
				{
					OEDKFDEJBOP.MFKDPNIAFKE(OBGGDNDAEMK, HPDBJKGJCGO);
				}
			}
		}

		[CompilerGenerated]
		private sealed class EGKIBPIINAL
		{
			public JPFDABOIMFF curTeam;

			public JABKANNGELA primalGunData;

			public BMBINPIKKFB _003C_003E4__this;

			internal void LHPMJPLNELO(object obj)
			{
				curTeam.NDHMMAOAIGH.HPPAFMDLCNE(primalGunData);
				curTeam.NDHMMAOAIGH.GCAJCAIMMKM(curTeam.NDHMMAOAIGH, curTeam.DPCKILMDLDD, _003C_003E4__this.HOLJBCHDEPD.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				_003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}

			public EGKIBPIINAL()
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

		private GNOIKLMHKHD OEDKFDEJBOP;

		private Transform KMDCBDDIEAA;

		private Image PBPGHPKBJND;

		private Text GBIJAJIDOLH;

		private Text KMDDAAKFAPD;

		private Image ABMAMMCKOGH;

		private Transform HLEFOIOEDMO;

		private Transform KNKAJGPBJJK;

		private Text GFDFHPDGIBO;

		private Text FPNGFFMBDDF;

		private UIRichText INGBPMODFGM;

		private Transform ECKJPEMAEFK;

		private Text OKLKLCCDKDD;

		private Text NCGEMJKAPKJ;

		private UIRichText ELMHJLOMNPD;

		private Transform GJCFACJFJOI;

		private Image PPJNIBBHEDG;

		private Text ANGNKJBKPCL;

		private Text OCGEDOPGGAF;

		private UIRichText HGJLJMOFNPM;

		private Text NNBGKDOJILC;

		private Text HFGDKEBABIA;

		private Transform KCLKCNCCLJH;

		private Transform IKMIHCGKGEG;

		private Transform OINLOAICHMH;

		private Transform KMLKGIGCPHJ;

		private UIRichText FIHEIPKNGDK;

		private HOOKCBGHHLC LKALAAJENMF;

		private CCLIEPEBJPB APKCIOOAPCN;

		private string IKPAHPEBIEN = "";

		private List<HAOBPCDLKAC> JAMILANDBDC;

		private List<GameObject> KIFHFOLCCCB;

		private int OIGFAAAFOIP;

		private List<Image> ANOAHEHHNNL;

		private Transform PCCCCMBHJPJ;

		private Transform OABCGHIGPPL;

		private Transform OOIBLKCECIL;

		private Button PMINJBFADCC;

		private Button JMNKCJPKFGI;

		private COBCMAMFFNC HOLJBCHDEPD;

		private GFPSNavigableGrid HPDBJKGJCGO;

		private void KIACNLFMNHM()
		{
			OABCGHIGPPL.KJKHOEOBEPE(HOLJBCHDEPD != null && HOLJBCHDEPD.HJGOHFIHMLA() && Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
		}

		public void GAFICLJDAFO(COBCMAMFFNC MIOMIMFHMJI, CCLIEPEBJPB JPEAMCBKFNF)
		{
			if (MIOMIMFHMJI.NFGHLODJOFO != MGEPBFBKIBI.Role)
			{
				return;
			}
			HOLJBCHDEPD = MIOMIMFHMJI;
			foreach (Image item in ANOAHEHHNNL)
			{
				item?.gameObject?.SetActive(value: true);
			}
			ANOAHEHHNNL.Clear();
			if (JPEAMCBKFNF.ABNCCEFKMDP != 0)
			{
				PBPGHPKBJND.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + JPEAMCBKFNF.ABNCCEFKMDP + "_S");
			}
			else
			{
				PBPGHPKBJND.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + 1 + "_S");
			}
			ABMAMMCKOGH.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)JPEAMCBKFNF.IILPPJKCLIO);
			GBIJAJIDOLH.text = JPEAMCBKFNF.MOLMKCBPIAH;
			uint num = JPEAMCBKFNF.CBLHHMLLKCE;
			if (JPEAMCBKFNF.EKIFELLENKE != null)
			{
				if (JPEAMCBKFNF.EKIFELLENKE.DBPAPJMNOAH != 0)
				{
					num = JPEAMCBKFNF.EKIFELLENKE.DBPAPJMNOAH;
				}
				NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
				if (nLJMIDDLAFP != null && nLJMIDDLAFP.NBBFFJLIFIC)
				{
					num = Math.Max(Singleton<AccountNetCmdHandler>.Instance.GetLevel(), num);
				}
			}
			OINLOAICHMH.gameObject.SetActive(JPEAMCBKFNF.NOLGKKHIFOJ.IKKLAJMJNFA.Count > 0);
			for (int i = 0; i < JAMILANDBDC.Count; i++)
			{
				JAMILANDBDC.get_Item(i).FPNPPHIPMGF(i < JPEAMCBKFNF.NOLGKKHIFOJ.IKKLAJMJNFA.Count);
			}
			for (int j = 0; j < JPEAMCBKFNF.NOLGKKHIFOJ.IKKLAJMJNFA.Count; j++)
			{
				uint cMIJCFHPPEM = JPEAMCBKFNF.NOLGKKHIFOJ.IKKLAJMJNFA[j];
				if (JAMILANDBDC.Count < j + 1)
				{
					if (j == 0)
					{
						new HAOBPCDLKAC(OINLOAICHMH, cMIJCFHPPEM, OEDKFDEJBOP).FPNPPHIPMGF(ECACABAAFDJ: true);
						continue;
					}
					UnityEngine.Object.Instantiate(OINLOAICHMH, KMLKGIGCPHJ, worldPositionStays: true).SetSiblingIndex(OIGFAAAFOIP + j);
					new HAOBPCDLKAC(OINLOAICHMH, cMIJCFHPPEM, OEDKFDEJBOP).FPNPPHIPMGF(ECACABAAFDJ: true);
				}
				else
				{
					HAOBPCDLKAC hAOBPCDLKAC = JAMILANDBDC.get_Item(j);
					hAOBPCDLKAC.PKBKGFGNFBL(cMIJCFHPPEM);
					hAOBPCDLKAC.FPNPPHIPMGF(ECACABAAFDJ: true);
				}
			}
			KMDDAAKFAPD.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), num);
			bool flag = JPEAMCBKFNF.EKIFELLENKE == null;
			if (JPEAMCBKFNF.EKIFELLENKE != null && JPEAMCBKFNF.EKIFELLENKE.DENJBFMBJPE != 0)
			{
				flag = true;
			}
			if (flag && (JPEAMCBKFNF.MAGOEIHHBBM((uint)JPEAMCBKFNF.KOPEKKOAHAD) || (JPEAMCBKFNF.EKIFELLENKE != null && JPEAMCBKFNF.ABEEGMLFIFM != null)))
			{
				GCBPHKHPKBE gCBPHKHPKBE = JPEAMCBKFNF.ABEEGMLFIFM;
				KNKAJGPBJJK.gameObject.SetActive(value: true);
				GFDFHPDGIBO.text = JPKBLHJDOAI.MEKONCAOKFG(gCBPHKHPKBE.LOFOELMBDBM);
				INGBPMODFGM.text = FKMFKJHEBJL.GCFGFDPMHFF(gCBPHKHPKBE.IHCHOJFOAAJ);
				FPNGFFMBDDF.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), gCBPHKHPKBE.JJDBINEHHEK);
			}
			else
			{
				KNKAJGPBJJK.gameObject.SetActive(value: false);
			}
			HOOKCBGHHLC hOOKCBGHHLC = JPEAMCBKFNF.AMOOGBFOCCJ;
			if (hOOKCBGHHLC != null)
			{
				HLEFOIOEDMO.gameObject.SetActive(value: false);
				ECKJPEMAEFK.gameObject.SetActive(value: true);
				OKLKLCCDKDD.text = JPKBLHJDOAI.MEKONCAOKFG(hOOKCBGHHLC.LOFOELMBDBM);
				ELMHJLOMNPD.text = FKMFKJHEBJL.GCFGFDPMHFF(hOOKCBGHHLC.IHCHOJFOAAJ);
				NCGEMJKAPKJ.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), hOOKCBGHHLC.JJDBINEHHEK);
			}
			else
			{
				HLEFOIOEDMO.gameObject.SetActive(value: true);
				ECKJPEMAEFK.gameObject.SetActive(value: false);
			}
			GJCFACJFJOI.gameObject.SetActive(value: false);
			NNBGKDOJILC.text = JPKBLHJDOAI.MEKONCAOKFG(JPEAMCBKFNF.MDBLJLPALOK.LOFOELMBDBM);
			HFGDKEBABIA.text = JPKBLHJDOAI.MEKONCAOKFG(JPEAMCBKFNF.EHMICKMMKBJ.LOFOELMBDBM);
			IBPBDPBPJGM(JPEAMCBKFNF);
			Image[] componentsInChildren = KMLKGIGCPHJ.GetComponentsInChildren<Image>(includeInactive: true);
			foreach (Image image in componentsInChildren)
			{
				if (image.name.Equals("ImgLine"))
				{
					ANOAHEHHNNL.Add(image);
				}
			}
			for (int num2 = ANOAHEHHNNL.Count - 1; num2 >= 0; num2--)
			{
				Image image2 = ANOAHEHHNNL.get_Item(num2);
				if (image2.gameObject.activeInHierarchy)
				{
					image2.gameObject.SetActive(value: false);
					break;
				}
			}
			KIACNLFMNHM();
			KNNAMIDAABA();
		}

		private void ADBNFNFCJND(JABKANNGELA HPAIIEKCBNN)
		{
			if (HPAIIEKCBNN != null)
			{
				Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML().NDHMMAOAIGH.HPPAFMDLCNE(HPAIIEKCBNN);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				KNNAMIDAABA();
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}
		}

		public void GCOIBHGFMOC()
		{
			foreach (GameObject item in KIFHFOLCCCB)
			{
				UnityEngine.Object.Destroy(item);
			}
			KIFHFOLCCCB = null;
			JAMILANDBDC = null;
			ANOAHEHHNNL = null;
		}

		private void OMLDKCBODBK(string OBGGDNDAEMK, PointerEventData ADALLBJPIBL)
		{
			if (OBGGDNDAEMK != null && OBGGDNDAEMK.Length > 0)
			{
				OEDKFDEJBOP.MFKDPNIAFKE(OBGGDNDAEMK, HPDBJKGJCGO);
			}
		}

		public void GAFICLJDAFO(COBCMAMFFNC MIOMIMFHMJI, HGMCBKNLAEM JPEAMCBKFNF)
		{
		}

		private bool FPJELGMEBGJ(CCLIEPEBJPB JPEAMCBKFNF)
		{
			bool result = false;
			List<PACDLCIAFCK> list = JPEAMCBKFNF.GDKHHJGGEKA();
			if (list == null || list.Count == 0)
			{
				KCLKCNCCLJH.gameObject.SetActive(value: false);
			}
			else
			{
				result = true;
				PACDLCIAFCK pACDLCIAFCK = list.get_Item(0);
				MNBCNOONEKO mNBCNOONEKO = pACDLCIAFCK.CDLJAPOLIKM;
				CCLIEPEBJPB.DKGCGHDLDOM(ANGNKJBKPCL, mNBCNOONEKO, JPEAMCBKFNF);
				PPJNIBBHEDG.sprite = APCFNMEIDEM.FBMOGCADFJD(mNBCNOONEKO.HOLIGFLIEDK, LEMLBJJJKHP: false);
				HOOKCBGHHLC hOOKCBGHHLC = pACDLCIAFCK.FBDCIPCPDJB;
				string text = JPEAMCBKFNF.AGIJELEGHFM(hOOKCBGHHLC.BJHIGAPDGBP);
				HGJLJMOFNPM.text = text;
				KCLKCNCCLJH.gameObject.SetActive(value: true);
			}
			return result;
		}

		private void KNNAMIDAABA()
		{
			if (HOLJBCHDEPD == null || !HOLJBCHDEPD.HJGOHFIHMLA() || !Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				OOIBLKCECIL.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			bool flag = false;
			if (Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB)
			{
				foreach (GGABKPMIJAH item in jPFDABOIMFF.PEMGGLMMMJE)
				{
					if (item.MKBACBHADCP && item.IHCHOJFOAAJ == HOLJBCHDEPD.ILPBKBJOJJO)
					{
						flag = true;
					}
				}
			}
			OOIBLKCECIL.KJKHOEOBEPE((HOLJBCHDEPD.JLIGOKLHPOP() && !HOLJBCHDEPD.GEKEBBMFKJH) & flag);
		}

		private bool DANBDFCHMFB(CCLIEPEBJPB JPEAMCBKFNF)
		{
			bool result = false;
			if (JPEAMCBKFNF.EKIFELLENKE == null || JPEAMCBKFNF.EKIFELLENKE.PPADBOIDJJP == null)
			{
				KCLKCNCCLJH.gameObject.SetActive(value: false);
				return false;
			}
			string[] array = JPEAMCBKFNF.EKIFELLENKE.PPADBOIDJJP.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array.Length < 2)
			{
				return false;
			}
			int num = array[0].BGEHJPHGIKO();
			int num2 = array[1].BGEHJPHGIKO();
			MNBCNOONEKO dataById = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(num);
			if (dataById != null)
			{
				result = true;
				CCLIEPEBJPB.DKGCGHDLDOM(ANGNKJBKPCL, dataById, JPEAMCBKFNF);
				PPJNIBBHEDG.sprite = APCFNMEIDEM.FBMOGCADFJD(dataById.HOLIGFLIEDK, LEMLBJJJKHP: false);
				DFCCBHAKAFM dataById2 = LKPKEOCIFAI.DNBMFFEAHPA.GetDataById(num2);
				HOOKCBGHHLC dataById3 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(dataById2.APBCANINJON);
				HGJLJMOFNPM.text = JPEAMCBKFNF.AGIJELEGHFM(dataById3.BJHIGAPDGBP);
				KCLKCNCCLJH.gameObject.SetActive(value: true);
			}
			return result;
		}

		private void IBPBDPBPJGM(CCLIEPEBJPB JPEAMCBKFNF)
		{
			bool flag = FPJELGMEBGJ(JPEAMCBKFNF);
			bool flag2 = NLHIODOAGDN(JPEAMCBKFNF);
			bool flag3 = false;
			if (!flag)
			{
				flag3 = DANBDFCHMFB(JPEAMCBKFNF);
			}
			bool flag4 = flag | flag2 | flag3;
			if (GJCFACJFJOI.gameObject.activeSelf != flag4)
			{
				GJCFACJFJOI.gameObject.SetActive(flag4);
			}
		}

		public BMBINPIKKFB(Transform PPJGFEAOAKE, GNOIKLMHKHD AICPCBCHAFD)
		{
			OEDKFDEJBOP = AICPCBCHAFD;
			LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
			KMDCBDDIEAA = component.GMBACJEEACH<Transform>("mDesWeaponPanel");
			HPDBJKGJCGO = KMDCBDDIEAA.GetComponentInChildren<GFPSNavigableGrid>();
			PBPGHPKBJND = component.GMBACJEEACH<Image>("mDesWeaponImgBreakNum");
			GBIJAJIDOLH = component.GMBACJEEACH<Text>("mDesWeaponTextName");
			KMDDAAKFAPD = component.GMBACJEEACH<Text>("mDesWeaponTextLv");
			ABMAMMCKOGH = component.GMBACJEEACH<Image>("mDesWeaponImgQualityLine");
			HLEFOIOEDMO = component.GMBACJEEACH<Transform>("mDesWeaponEmptyCon");
			KNKAJGPBJJK = component.GMBACJEEACH<Transform>("mDesWeaponSpSkillCon");
			GFDFHPDGIBO = component.GMBACJEEACH<Text>("mDesWeaponSpSkillTextName");
			FPNGFFMBDDF = component.GMBACJEEACH<Text>("mDesWeaponSpSkillTextLv");
			INGBPMODFGM = component.GMBACJEEACH<UIRichText>("mDesWeaponSpSkillTextDes");
			ECKJPEMAEFK = component.GMBACJEEACH<Transform>("mDesWeaponSkillCon");
			OKLKLCCDKDD = component.GMBACJEEACH<Text>("mDesWeaponSkillTextName");
			NCGEMJKAPKJ = component.GMBACJEEACH<Text>("mDesWeaponSkillTextLv");
			ELMHJLOMNPD = component.GMBACJEEACH<UIRichText>("mDesWeaponSkillTextDes");
			GJCFACJFJOI = component.GMBACJEEACH<Transform>("mDesWeaponPartsCon");
			PPJNIBBHEDG = component.GMBACJEEACH<Image>("mDesWeaponPartsImgIcon");
			ANGNKJBKPCL = component.GMBACJEEACH<Text>("mDesWeaponPartsTextSkillName");
			OCGEDOPGGAF = component.GMBACJEEACH<Text>("mDesWeaponPartsTextLv");
			OCGEDOPGGAF.gameObject.SetActive(value: false);
			NNBGKDOJILC = component.GMBACJEEACH<Text>("mDesWeaponType1");
			HFGDKEBABIA = component.GMBACJEEACH<Text>("mDesWeaponType2");
			KCLKCNCCLJH = component.GMBACJEEACH<Transform>("mDesWeaponPartsGroupSkillCon");
			HGJLJMOFNPM = component.GMBACJEEACH<UIRichText>("mDesWeaponPartsTextDes");
			IKMIHCGKGEG = component.GMBACJEEACH<Transform>("mDesWeaponPartsProficiencyCon");
			OINLOAICHMH = component.GMBACJEEACH<Transform>("mGrpWeaponSpecific");
			KMLKGIGCPHJ = component.GMBACJEEACH<Transform>("mGrpWeaponSpecificContent");
			INGBPMODFGM.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
			ELMHJLOMNPD.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
			HGJLJMOFNPM.EDGMLECEGOB(OMLDKCBODBK, LMIFAPIKJAL: false);
			OIGFAAAFOIP = OINLOAICHMH.GetSiblingIndex();
			KIFHFOLCCCB = new List<GameObject>();
			JAMILANDBDC = new List<HAOBPCDLKAC>();
			ANOAHEHHNNL = new List<Image>();
			PCCCCMBHJPJ = component.GMBACJEEACH<Transform>("mTransWeaponAction");
			OABCGHIGPPL = component.GMBACJEEACH<Transform>("mBtnWeaponChange");
			OOIBLKCECIL = component.GMBACJEEACH<Transform>("mTransWeaponRev");
			PMINJBFADCC = component.GMBACJEEACH<Button>("mBtnWeaponRev");
			PCCCCMBHJPJ.gameObject.SetActive(Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
			JMNKCJPKFGI = OABCGHIGPPL.GetComponent<UIContainer>().BAELAHFIHKD();
			JMNKCJPKFGI.onClick.RemoveAllListeners();
			JMNKCJPKFGI.onClick.AddListener(AODNNIBHMFH);
			PMINJBFADCC.onClick.RemoveAllListeners();
			PMINJBFADCC.onClick.AddListener(NLBHKALAFAK);
		}

		private bool NLHIODOAGDN(CCLIEPEBJPB JPEAMCBKFNF)
		{
			IKMIHCGKGEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			return false;
		}

		private void NLBHKALAFAK()
		{
			EGKIBPIINAL CS_0024_003C_003E8__locals13 = new EGKIBPIINAL();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.curTeam = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			if (CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH?.DEHPDKDDMCN(HOLJBCHDEPD.ILPBKBJOJJO) == null)
			{
				UnityEngine.Debug.LogError("无法找到预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + HOLJBCHDEPD.ILPBKBJOJJO);
				return;
			}
			CS_0024_003C_003E8__locals13.primalGunData = CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD.DEHPDKDDMCN(HOLJBCHDEPD.ILPBKBJOJJO);
			if (CS_0024_003C_003E8__locals13.primalGunData == null)
			{
				UnityEngine.Debug.LogError("无法找到原始预编队配置" + Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE + "gun " + HOLJBCHDEPD.ILPBKBJOJJO);
				return;
			}
			MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620035L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
			{
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.HPPAFMDLCNE(CS_0024_003C_003E8__locals13.primalGunData);
				CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH.GCAJCAIMMKM(CS_0024_003C_003E8__locals13.curTeam.NDHMMAOAIGH, CS_0024_003C_003E8__locals13.curTeam.DPCKILMDLDD, CS_0024_003C_003E8__locals13._003C_003E4__this.HOLJBCHDEPD.ILPBKBJOJJO);
				Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
				CS_0024_003C_003E8__locals13._003C_003E4__this.KNNAMIDAABA();
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
				Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}

		private void AODNNIBHMFH()
		{
			NDHMMAOAIGH nDHMMAOAIGH = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML().NDHMMAOAIGH;
			int num = -1;
			for (int i = 0; i < nDHMMAOAIGH.HKBCLHLLPBK(); i++)
			{
				JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(i);
				if (jABKANNGELA.OMPKIALFHKL != 0 && jABKANNGELA.OMPKIALFHKL == HOLJBCHDEPD.GOIGHHDIENL.IHCHOJFOAAJ)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				UnityEngine.Debug.LogError("阵型中找不到对应人形ID " + HOLJBCHDEPD.GOIGHHDIENL.IHCHOJFOAAJ);
				return;
			}
			CNHKAIGGCEJ.OMGKJKOIMBP lCHDHKPOFMB = new CNHKAIGGCEJ.OMGKJKOIMBP(HOLJBCHDEPD.GOIGHHDIENL.IHCHOJFOAAJ, nDHMMAOAIGH, CNHKAIGGCEJ.BCFKPPDIGDJ.Weapon, ADBNFNFCJND);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationBarrackDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	private class AFFFHOBJHHL : CBMEDNOMADJ
	{
		private readonly FEAOJHGABFL JMNOHPANNLL;

		private HOOKCBGHHLC AGDCJHCAFFO;

		private int? GGCLOFGABAM;

		private bool BDAAAGKMKND;

		private string IHODADDOADL;

		public AFFFHOBJHHL(COBCMAMFFNC MIOMIMFHMJI)
		{
			JMNOHPANNLL = MIOMIMFHMJI.HCMEGELGGDA as FEAOJHGABFL;
		}

		public int MKDCCIFBIGJ()
		{
			if (GGCLOFGABAM.HasValue)
			{
				return GGCLOFGABAM.Value;
			}
			if (JMNOHPANNLL != null)
			{
				GGCLOFGABAM = JMNOHPANNLL.ADOPBBLOAFE.Length;
				return GGCLOFGABAM.Value;
			}
			if (PNHDIBOPBEL.KBIEFJDAOAF(AGDCJHCAFFO, out var PLDNADKNAIA))
			{
				GGCLOFGABAM = PLDNADKNAIA;
				return GGCLOFGABAM.Value;
			}
			GGCLOFGABAM = 0;
			return 0;
		}

		public void FGNKLCPJCOD(HOOKCBGHHLC MHGKHIDNPIH)
		{
			AGDCJHCAFFO = MHGKHIDNPIH;
		}

		public bool AOJLKMGGJCD()
		{
			return MKDCCIFBIGJ() > 0;
		}

		public int FJLFBIFFIEK()
		{
			/*Error: Invalid branch target*/;
		}

		public string DGELPIOAEFO()
		{
			if (BDAAAGKMKND)
			{
				return IHODADDOADL;
			}
			BDAAAGKMKND = true;
			if (JMNOHPANNLL != null)
			{
				IHODADDOADL = JMNOHPANNLL.FBMJKFNDLHH;
				return IHODADDOADL;
			}
			if (PNHDIBOPBEL.FBHPJKMJGOC(AGDCJHCAFFO, out var PLDNADKNAIA))
			{
				IHODADDOADL = PLDNADKNAIA;
				return IHODADDOADL;
			}
			IHODADDOADL = null;
			return IHODADDOADL;
		}

		public int AHIHKMIMBLO()
		{
			if (JMNOHPANNLL != null)
			{
				return JMNOHPANNLL.ENDLCOGKOPI();
			}
			return 0;
		}
	}

	public class PDMJOJIKOHE : CBMEDNOMADJ
	{
		private readonly COBCMAMFFNC OJILMFNMDMN;

		private bool? FKLHLBJCFDH;

		public bool AOJLKMGGJCD()
		{
			if (FKLHLBJCFDH.HasValue)
			{
				return FKLHLBJCFDH.Value;
			}
			if (OJILMFNMDMN.NFGHLODJOFO == MGEPBFBKIBI.Enemy && OJILMFNMDMN.LCJGEJKPIFD != null && !OJILMFNMDMN.LCJGEJKPIFD.HDLDOEDBAOM)
			{
				return false;
			}
			List<uint> list = LKPKEOCIFAI.CJBBBNEDPJE.CGBKKPPOBCA.ToList();
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(list.get_Item(1));
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG < 1 && (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB == null || Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ != list.get_Item(0)))
			{
				return false;
			}
			return true;
		}

		public int FJLFBIFFIEK()
		{
			return 1;
		}

		public string DGELPIOAEFO()
		{
			/*Error: Read out of bounds.*/;
		}

		public int AHIHKMIMBLO()
		{
			int result = OJILMFNMDMN.KCDNHHPGFJC(DevelopProperty.Potential);
			if (OJILMFNMDMN.KGMNBKDBELI == LOEGBKLJABD.Embattle)
			{
				result = OJILMFNMDMN.KCDNHHPGFJC(DevelopProperty.StartPotential);
			}
			return result;
		}

		public PDMJOJIKOHE(COBCMAMFFNC MIOMIMFHMJI)
		{
			OJILMFNMDMN = MIOMIMFHMJI;
		}

		public int MKDCCIFBIGJ()
		{
			return OJILMFNMDMN.KCDNHHPGFJC(DevelopProperty.MaxPotential);
		}
	}

	[CompilerGenerated]
	private sealed class JMAMCLIOHEM
	{
		public GNOIKLMHKHD _003C_003E4__this;

		public RectTransform layoutElementRect;

		public LayoutElement layoutElement1;

		public DOGetter<float> _003C_003E9__5;

		public DOSetter<float> _003C_003E9__6;

		public Action<object> _003C_003E9__7;

		internal void HIILEIBMHAO()
		{
			if ((_003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && _003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null && !_003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH) || _003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
			{
				_003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
				_003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			}
			else if (_003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null && _003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH)
			{
				_003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: true);
			}
			else if (_003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && _003C_003E4__this.GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Summon)
			{
				_003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
				_003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			}
			else if (_003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && _003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH != null && !_003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH.LMBLGKEEBBH)
			{
				_003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
				_003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			}
		}

		internal void IJAOMHKBLAH(float x)
		{
			layoutElement1.minHeight = x;
		}

		internal void JGEGIMJDIJN(object obj)
		{
			if (_003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
			{
				_003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			}
			else if (_003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null || _003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH != null)
			{
				_003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: true);
				_003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			}
			else if (_003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && _003C_003E4__this.GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Summon)
			{
				_003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
				_003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			}
			_003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(value: true);
		}

		internal float EMCNIJCKPNF()
		{
			return layoutElement1.minHeight;
		}

		public JMAMCLIOHEM()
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
	private sealed class MCINNMLKEBD
	{
		public LayoutElement layoutElement;

		public JMAMCLIOHEM CS_0024_003C_003E8__locals1;

		public DOGetter<float> _003C_003E9__2;

		public DOSetter<float> _003C_003E9__3;

		internal float NIJDCKGMFBL()
		{
			return layoutElement.minHeight;
		}

		public MCINNMLKEBD()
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

		internal void CNAHKNCELIA(float x)
		{
			layoutElement.minHeight = x;
		}

		internal void CLJHLLKILLI(object o)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.NJIJFLDIIFG?.Kill();
			CS_0024_003C_003E8__locals1._003C_003E4__this.NJIJFLDIIFG = DOTween.To(() => layoutElement.minHeight, (float x) =>
			{
				layoutElement.minHeight = x;
			}, 0f, 0.19f).SetEase(Ease.Linear).OnComplete(() =>
			{
				if ((CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null && !CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH) || CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
				}
				else if (CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null && CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: true);
				}
				else if (CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Summon)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
				}
				else if (CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH != null && !CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH.LMBLGKEEBBH)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class GEGJMCDJDMN
	{
		public RectTransform rectTransform;

		public JMAMCLIOHEM CS_0024_003C_003E8__locals2;

		internal void LIKIDDCKEPD(object o)
		{
			bool activeSelf = CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.activeSelf;
			CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(value: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(CS_0024_003C_003E8__locals2.layoutElementRect);
			float preferredHeight = LayoutUtility.GetPreferredHeight(rectTransform);
			CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(activeSelf);
			if (CS_0024_003C_003E8__locals2.layoutElement1.minHeight == preferredHeight)
			{
				return;
			}
			CS_0024_003C_003E8__locals2._003C_003E4__this.NJIJFLDIIFG?.Kill();
			CS_0024_003C_003E8__locals2._003C_003E4__this.NJIJFLDIIFG = DOTween.To(() => CS_0024_003C_003E8__locals2.layoutElement1.minHeight, (float x) =>
			{
				CS_0024_003C_003E8__locals2.layoutElement1.minHeight = x;
			}, preferredHeight, 0.19f).SetEase(Ease.Linear);
			if (CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.activeSelf)
			{
				return;
			}
			CS_0024_003C_003E8__locals2._003C_003E4__this.CIBEHNHPFAJ?.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals2._003C_003E4__this.CIBEHNHPFAJ?.CMDIPCEEPHO();
			CS_0024_003C_003E8__locals2._003C_003E4__this.CIBEHNHPFAJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.19f, (object obj) =>
			{
				if (CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
				{
					CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
				}
				else if (CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null || CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH != null)
				{
					CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: true);
					CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
				}
				else if (CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Summon)
				{
					CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
				}
				CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(value: true);
			});
		}

		public GEGJMCDJDMN()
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
	private sealed class LLJIGLPBOJB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GNOIKLMHKHD _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -1;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = -1;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public LLJIGLPBOJB(int _003C_003E1__state)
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
			GNOIKLMHKHD gNOIKLMHKHD = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				gNOIKLMHKHD.OHEALBOHPAA();
				return false;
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

	public Transform BFMOBEMDLCH;

	public Transform EALCAEJBKKA;

	public NPFDGADPDPA CICFIDPHPJN;

	public PDLBNMNJPBA CAIGCFLPBDO;

	public BKPIKILPGIM GNIDNNPCMOO;

	public COBCMAMFFNC GFBIILCJGEK;

	public CMNMBFLLOEL APAMHPKJICG;

	private float PEPCAHMCIOK;

	private AJKNCHEJGEA MNKCCMFCJHL;

	private GameObject AOEKDJEGFPJ;

	public Vector3 FHKKIFGHBJF;

	public Vector3 EJPOEOLJFJA = new Vector3(0f, 10000f, 0f);

	private List<GameObject> OGCGMIFHPBP = new List<GameObject>(6);

	private List<FPJOLKOMCBK> NKFHNFIOCKN;

	private List<uint> LODJHPJIBLA;

	private List<AKHHECCGCEO> NBCHCEMCHLF = new List<AKHHECCGCEO>();

	private List<OFGOLGMIBEG> OHHFMJEGEPJ = new List<OFGOLGMIBEG>();

	protected Transform HPGLJNPCEIH;

	protected Transform MNMAHCPEILI;

	private List<OICEEAPNEFF> CAAKOEGJEPM = new List<OICEEAPNEFF>(5);

	private List<EEDEEBFKEOJ> MOOCLPODIEF = new List<EEDEEBFKEOJ>();

	private List<MGLGLBNKPOD> DJJPMDMBGGL = new List<MGLGLBNKPOD>(6);

	private List<EKOLPDHGCEM> AKONPKJAHHB = new List<EKOLPDHGCEM>(6);

	private List<PCMBDEGLKLC> EILGPEMHCLN;

	private JONAPBGFOJH HDCNGNJNNNK;

	private LKMBAAAJICA NEFBHBDCKNK;

	private BMBINPIKKFB IEDFJJHMFIC;

	private NJKKHHEHPIJ NENGADHHIOK;

	private ACLGDDEMOKG AMCIBCIMAPE;

	private EDFLNCHBDMJ JEPAONMPHDG;

	private HACBJAAAFPE FJEANPFDBDC;

	private Material IFJKBLPNOPK;

	private Material FLAKABEIHBB;

	private Material GIHOKBIOGIP;

	private Material JNLBJBLOELP;

	private bool OJALDHNGLNG;

	private int NKNGAFBJNDP;

	private Tweener NJIJFLDIIFG;

	private AJKNCHEJGEA CIBEHNHPFAJ;

	private AJKNCHEJGEA FPFIAPHMOAI;

	private StringBuilder MMHOBPHJKMF = new StringBuilder(5);

	private (int type, int value) FDDPOJMEGPL;

	private (int type, int value) MEENPBCCDGI;

	private CBMEDNOMADJ DBBGFAOEPIL;

	private MBKIJMJLBMO ACOBHJDKMKO;

	private void GGEDABHECDO()
	{
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
		{
			CICFIDPHPJN.ACAPPCMMIGP.gameObject.SetActive(value: false);
			return;
		}
		HHKDFLPHHAJ hHKDFLPHHAJ = GFBIILCJGEK.LCJGEJKPIFD;
		if (hHKDFLPHHAJ == null)
		{
			KIGIFPPMDJM kIGIFPPMDJM = GFBIILCJGEK.DBAHPPGCFBH;
			if (kIGIFPPMDJM == null)
			{
				CICFIDPHPJN.ACAPPCMMIGP.gameObject.SetActive(value: false);
			}
			else if (kIGIFPPMDJM.EMEHIDIAAOD.Length > 0)
			{
				CICFIDPHPJN.ACAPPCMMIGP.gameObject.SetActive(value: true);
			}
			else
			{
				CICFIDPHPJN.ACAPPCMMIGP.gameObject.SetActive(value: false);
			}
		}
		else if (hHKDFLPHHAJ.EMEHIDIAAOD.Count > 0)
		{
			CICFIDPHPJN.ACAPPCMMIGP.gameObject.SetActive(value: true);
		}
		else
		{
			CICFIDPHPJN.ACAPPCMMIGP.gameObject.SetActive(value: false);
		}
	}

	private void HLGPNBLOHDO(uint GMNBFGOKNLO)
	{
		LAGPCGHMOKH dataById = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(GMNBFGOKNLO, ignoreEmpty: true);
		if (dataById != null && !MFOJJCADFLK.FNGCCMMKDEK(dataById.NMFLNBIBAJH))
		{
			Sprite iFECOKPIPNB = APCFNMEIDEM.CBCCOEEJCOB("Assets/_UI/" + dataById.KHBLLOBIMPO);
			CICFIDPHPJN.GNCBBBLOGDN.DMDCAAIMKDO(iFECOKPIPNB);
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			Transform child = CICFIDPHPJN.AIMJHMBDBJJ.GetChild(i);
			if (child == null)
			{
				continue;
			}
			Image image = BJELBPNBMGF.HFDJAMHIMAA<Image>(child, "Img_QualityColor");
			if (GFBIILCJGEK.DKNLBJLDEBP == null)
			{
				if (GFBIILCJGEK.GEKEBBMFKJH)
				{
					if (GFBIILCJGEK.BJOJANPAOPB != null && GFBIILCJGEK.BJOJANPAOPB.CHENDFHAIIL != 0)
					{
						child.KJKHOEOBEPE(JLDANEKNAAH: true);
						image.KJKHOEOBEPE(JLDANEKNAAH: true);
						if (GFBIILCJGEK.BJOJANPAOPB.EFGFGJOHPCH.Count > 0)
						{
							bool flag = GFBIILCJGEK.BJOJANPAOPB.EFGFGJOHPCH.Count > i && GFBIILCJGEK.BJOJANPAOPB.EFGFGJOHPCH[i] != 0;
							image.KJKHOEOBEPE(flag);
							if (flag)
							{
								image.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)GFBIILCJGEK.BJOJANPAOPB.EFGFGJOHPCH[i]);
							}
						}
						else
						{
							image.color = HOMJKCMHFCE.BNKHNBLJLLJ(5);
						}
						MMJCJHGDHGJ.DGGKOILCEBJ(image, 1f);
					}
					else
					{
						image.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
				else
				{
					child.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			else
			{
				child.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint num = GFBIILCJGEK.DKNLBJLDEBP.MABAEPJDINL(i);
				EHNIBHBBONK dataById2 = LKPKEOCIFAI.LDMGCJOJDPA.GetDataById(num, ignoreEmpty: true);
				image.KJKHOEOBEPE(dataById2 != null);
				if (dataById2 != null)
				{
					image.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById2.IILPPJKCLIO);
					MMJCJHGDHGJ.DGGKOILCEBJ(image, 1f);
				}
			}
		}
	}

	private void IFCBMGHHLOD()
	{
		KBOJJMPAFPE();
		GEDOJPFMCMG gEDOJPFMCMG = GFBIILCJGEK.HCMEGELGGDA;
		foreach (AKHHECCGCEO item in NBCHCEMCHLF)
		{
			item.FPNPPHIPMGF(IMBDBDFDNLH: false);
		}
		if (gEDOJPFMCMG == null && GFBIILCJGEK.AAGHBJMBLHK == null)
		{
			return;
		}
		int num = ((GFBIILCJGEK.AAGHBJMBLHK != null) ? GFBIILCJGEK.AAGHBJMBLHK.Count : 0);
		int num2 = gEDOJPFMCMG?.DIKIAIPKKEG.Count ?? 0;
		CICFIDPHPJN.AKBGBDPCHEN.gameObject.SetActive(num2 != 0 || num != 0);
		CICFIDPHPJN.IBACOHOLCHJ.gameObject.SetActive(num2 == 0 && num == 0);
		int num3 = 0;
		if (gEDOJPFMCMG != null)
		{
			List<FPJOLKOMCBK> list = new List<FPJOLKOMCBK>(gEDOJPFMCMG.DIKIAIPKKEG);
			list.Sort(CEAKIMAFMCE);
			foreach (FPJOLKOMCBK item2 in list)
			{
				if (!item2.LADOMFNPHAO && item2.KGHCBLOMOJM.KKPPGNAGBME)
				{
					AKHHECCGCEO aKHHECCGCEO = null;
					if (NBCHCEMCHLF.Count > num3)
					{
						aKHHECCGCEO = NBCHCEMCHLF.get_Item(num3);
						aKHHECCGCEO.FPNPPHIPMGF(IMBDBDFDNLH: true);
					}
					else
					{
						aKHHECCGCEO = new AKHHECCGCEO(UnityEngine.Object.Instantiate(CICFIDPHPJN.NHNBEFBFFCB.GetComponent<ScrollListChild>().childItem, CICFIDPHPJN.NHNBEFBFFCB, worldPositionStays: false).transform, this);
						NBCHCEMCHLF.Add(aKHHECCGCEO);
					}
					string cGALDEHFCFK = null;
					if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null)
					{
						_ = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB;
						_ = 34;
					}
					aKHHECCGCEO.PKBKGFGNFBL(item2, cGALDEHFCFK, GFBIILCJGEK);
					num3++;
				}
			}
		}
		if (GFBIILCJGEK.AAGHBJMBLHK != null)
		{
			foreach (KCNALCBOMGF.OIMNMOCEGBN item3 in GFBIILCJGEK.AAGHBJMBLHK)
			{
				AMOLJFDNBBA aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(item3.MCECGOJNAPA);
				if (aMOLJFDNBBA == null)
				{
					UnityEngine.Debug.LogError("buffPerformData is null Id : " + item3.MCECGOJNAPA);
				}
				else if (aMOLJFDNBBA.KKPPGNAGBME)
				{
					AKHHECCGCEO aKHHECCGCEO2 = null;
					if (NBCHCEMCHLF.Count > num3)
					{
						aKHHECCGCEO2 = NBCHCEMCHLF.get_Item(num3);
						aKHHECCGCEO2.FPNPPHIPMGF(IMBDBDFDNLH: true);
					}
					else
					{
						aKHHECCGCEO2 = new AKHHECCGCEO(UnityEngine.Object.Instantiate(CICFIDPHPJN.NHNBEFBFFCB.GetComponent<ScrollListChild>().childItem, CICFIDPHPJN.NHNBEFBFFCB, worldPositionStays: false).transform, this);
						NBCHCEMCHLF.Add(aKHHECCGCEO2);
					}
					string cGALDEHFCFK2 = null;
					if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null)
					{
						_ = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB;
						_ = 34;
					}
					aKHHECCGCEO2.PKBKGFGNFBL(item3, cGALDEHFCFK2);
					num3++;
				}
			}
		}
		for (int i = 0; i < NBCHCEMCHLF.Count; i++)
		{
			NBCHCEMCHLF.get_Item(i)?.BJHPBLFPKOF(i < num3 - 1);
		}
	}

	private void NGBDIAILFMJ(int INBEPFFJIJG)
	{
		for (int i = MOOCLPODIEF.Count; i < INBEPFFJIJG; i++)
		{
			Transform transform = null;
			transform = ((i != 0) ? UnityEngine.Object.Instantiate(CICFIDPHPJN.HLGKOBLPLNL.gameObject, CICFIDPHPJN.HLGKOBLPLNL.parent).transform : CICFIDPHPJN.HLGKOBLPLNL);
			EEDEEBFKEOJ item = new EEDEEBFKEOJ(transform);
			MOOCLPODIEF.Add(item);
		}
	}

	private void APMBJHGGJMO()
	{
		if (OGCGMIFHPBP.Count < 6)
		{
			OGCGMIFHPBP.Add(CICFIDPHPJN.CGIKGHEFCMJ.gameObject);
			for (int i = 0; i < 6; i++)
			{
				DKMCCMFDEKE(i);
			}
		}
	}

	private void CMPECGAKOGP(bool PDNLPMPHINF = false)
	{
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy)
		{
			if (GNIDNNPCMOO != BKPIKILPGIM.None && GNIDNNPCMOO == BKPIKILPGIM.Weapon)
			{
				GNIDNNPCMOO = BKPIKILPGIM.None;
			}
		}
		else if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
		{
			_ = GNIDNNPCMOO;
		}
		if (PDNLPMPHINF)
		{
			if (CAIGCFLPBDO == PDLBNMNJPBA.Des)
			{
				CAIGCFLPBDO = PDLBNMNJPBA.Detail;
			}
			if (CAIGCFLPBDO == PDLBNMNJPBA.InfoAndDes)
			{
				CAIGCFLPBDO = PDLBNMNJPBA.Info;
			}
			for (int i = 0; i < AKONPKJAHHB.Count; i++)
			{
				AKONPKJAHHB.get_Item(i).OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
			if (CAIGCFLPBDO == PDLBNMNJPBA.Info)
			{
				CICFIDPHPJN.PFAGJMJMGAI.HHPJPPAPFEG("Open", IMBDBDFDNLH: true, BOAGOHBBDAA: false);
			}
			else
			{
				CICFIDPHPJN.PFAGJMJMGAI.HHPJPPAPFEG("Open", IMBDBDFDNLH: false, BOAGOHBBDAA: false);
			}
		}
	}

	private void LLMMGJLJJMJ()
	{
		if (CAIGCFLPBDO != PDLBNMNJPBA.Des && (GNIDNNPCMOO != BKPIKILPGIM.Buff || CAIGCFLPBDO != PDLBNMNJPBA.InfoAndDes))
		{
			CNFGFKPNEGI(HAGLNLAFGNA: false);
			return;
		}
		CNFGFKPNEGI(HAGLNLAFGNA: true);
		CICFIDPHPJN.GHOOCAMPACP.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Attr);
		CICFIDPHPJN.IPJHFHPFHKI.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Buff);
		CICFIDPHPJN.IOEFNKOAPHO.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Skill);
		CICFIDPHPJN.KMDCBDDIEAA.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Weapon);
		CICFIDPHPJN.MONKKGICLCA.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Talent || GNIDNNPCMOO == BKPIKILPGIM.BattleType);
		CICFIDPHPJN.KCEBNMMEIML.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.RemouldCore);
		CICFIDPHPJN.AGONIMAACBA.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.AISetting);
		switch (GNIDNNPCMOO)
		{
		case BKPIKILPGIM.Attr:
			HBEGOBNNECL();
			break;
		case BKPIKILPGIM.Buff:
			if (Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA)
			{
				NPHIMAIBPDE();
			}
			else
			{
				IFCBMGHHLOD();
			}
			break;
		case BKPIKILPGIM.Skill:
			IFOPECAMMLO();
			break;
		case BKPIKILPGIM.Weapon:
			EDCEDIEADDM();
			break;
		case BKPIKILPGIM.Talent:
			ACKKICDOCIL();
			break;
		case BKPIKILPGIM.RemouldCore:
			GNEPCHKJDDA();
			break;
		case BKPIKILPGIM.AISetting:
			CPBBPKLKMLM();
			break;
		case BKPIKILPGIM.BattleType:
			COFHDDLJMOJ();
			break;
		default:
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: false);
			break;
		}
	}

	private void DIJDEHCNBAM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GFBIILCJGEK != null)
		{
			KDBGOGFBCFP();
		}
	}

	[IteratorStateMachine(typeof(LLJIGLPBOJB))]
	public IEnumerator HCBMGOFIGLH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LLJIGLPBOJB(0)
		{
			_003C_003E4__this = this
		};
	}

	private void GCMJIICMOOP(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAE*/;
	}

	private void AEGMIMIBJIM(bool IMBDBDFDNLH)
	{
		CICFIDPHPJN?.IGHNGNGNJGH?.gameObject.KJKHOEOBEPE(IMBDBDFDNLH);
		NEFBHBDCKNK?.FPNPPHIPMGF(IMBDBDFDNLH);
	}

	public void HBFOAGDOMGN(KCNALCBOMGF.NFIPBFEBNPG MOFOMJJHKDO, int JJDBINEHHEK)
	{
		COBCMAMFFNC iOJPEFJHEJM = NKFCLMKLPDN.MGKKAEICGKB(MOFOMJJHKDO, JJDBINEHHEK);
		KBGEIGGIFKN(iOJPEFJHEJM);
	}

	private void NGLHEHDOHBL(bool PDNLPMPHINF)
	{
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && GFBIILCJGEK.LCJGEJKPIFD != null && GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH)
		{
			KBPBHHJPIHK(PDNLPMPHINF);
			JPBPAOODLHN();
			if (GFBIILCJGEK.BOLNHJPCGLC > 0)
			{
				HPGFOIMBOID();
			}
			return;
		}
		HPGFOIMBOID();
		OENJGOMDGGL(GFBIILCJGEK.HPMLIOLJFFH);
		if (GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp) > 0)
		{
			int num = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp);
			float iMBDBDFDNLH = JCDJGMKHCPD.IPBGANNMLMA(num, GFBIILCJGEK.BOLNHJPCGLC);
			CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
			iMBDBDFDNLH = JCDJGMKHCPD.EAMKFKPCEBC(GFBIILCJGEK.OEOOIJHDHDH, num, GFBIILCJGEK.BOLNHJPCGLC);
			CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
			CICFIDPHPJN.HCDMMNFPLEA.gameObject.SetActive(value: true);
			CICFIDPHPJN.FNJDBOFOPJJ.gameObject.SetActive(value: true);
			CICFIDPHPJN.HOJODAFOKMO.gameObject.SetActive(value: true);
			CICFIDPHPJN.DGLOOKIBKNP.text = $"{GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp)}";
		}
		else
		{
			CICFIDPHPJN.HCDMMNFPLEA.gameObject.SetActive(value: false);
			CICFIDPHPJN.FNJDBOFOPJJ.gameObject.SetActive(value: false);
			CICFIDPHPJN.HOJODAFOKMO.gameObject.SetActive(value: false);
		}
		int num2 = 0;
		int num3 = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
		num2 = ((GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy || !GFBIILCJGEK.JLIGOKLHPOP() || GFBIILCJGEK.MCBFGPKKHKC()) ? GFBIILCJGEK.BDILEKECPDO : GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.MaxWillValue));
		CICFIDPHPJN.ODMBDLGCPOP.gameObject.SetActive(num2 == 0);
		CICFIDPHPJN.CDNKMCBAGOG.text = $"{num2}/{num3}";
		if (num2 == GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.MaxWillValue))
		{
			CICFIDPHPJN.IAJIHJHGMKC.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
		}
		else if (num2 == 0)
		{
			CICFIDPHPJN.IAJIHJHGMKC.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
		}
		else
		{
			CICFIDPHPJN.IAJIHJHGMKC.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
		}
		KBPBHHJPIHK(PDNLPMPHINF);
		JPBPAOODLHN();
	}

	private bool LBACENJGAEO(COBCMAMFFNC MIOMIMFHMJI, out HOOKCBGHHLC KMFLLDEAIFL)
	{
		KMFLLDEAIFL = null;
		if (MIOMIMFHMJI.HCMEGELGGDA is FEAOJHGABFL fEAOJHGABFL)
		{
			KMFLLDEAIFL = fEAOJHGABFL.CBACDKGIAOL;
			return KMFLLDEAIFL != null;
		}
		if (PNHDIBOPBEL.NIPCLKLDGOI(MIOMIMFHMJI.LMDLIHCOCKI(), out KMFLLDEAIFL))
		{
			return true;
		}
		return false;
	}

	public unsafe void KJNBDHHAMJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101221u, ECACABAAFDJ, CAIGCFLPBDO == PDLBNMNJPBA.Detail);
		Singleton<MessageSystemEx>.Instance.SendMessage(101224u, !ECACABAAFDJ);
		if (APAMHPKJICG == null)
		{
			APAMHPKJICG = new CMNMBFLLOEL(EALCAEJBKKA.gameObject, BNNFHJFCMOF: true, BLHHNLLNNJG: false, FHIGAIJOCBB: false, GDJPBAJDFAJ: true, PEBMGEOMOIK: false);
			EALCAEJBKKA.gameObject.SetActive(value: true);
		}
		if (ECACABAAFDJ)
		{
			APAMHPKJICG.FJCKNDEFDKB();
			Singleton<MessageSystemEx>.Instance.SendMessage(1391u, CAIGCFLPBDO == PDLBNMNJPBA.Detail);
		}
		else
		{
			APAMHPKJICG.AKPGFBCHOBE();
			AEGMIMIBJIM(IMBDBDFDNLH: false);
		}
		if (ECACABAAFDJ)
		{
			CICFIDPHPJN.FOAKIIGFGEJ.NKHPKKDCCLA("GrpAvatarInfoList_FadeOut", BOAGOHBBDAA: false);
			CICFIDPHPJN.FOAKIIGFGEJ.NKHPKKDCCLA("GrpAvatarInfoList_FadeIn", BOAGOHBBDAA: false);
			CICFIDPHPJN.FOAKIIGFGEJ.NPLHKJDDACM("GrpAvatarInfoList_FadeIn", BOAGOHBBDAA: false);
			if (GFBIILCJGEK != null)
			{
				PLECNJBFAAI();
			}
		}
		else
		{
			CICFIDPHPJN.FOAKIIGFGEJ.NKHPKKDCCLA("GrpAvatarInfoList_FadeIn", BOAGOHBBDAA: false);
			CICFIDPHPJN.FOAKIIGFGEJ.NKHPKKDCCLA("GrpAvatarInfoList_FadeOut", BOAGOHBBDAA: false);
			CICFIDPHPJN.FOAKIIGFGEJ.NPLHKJDDACM("GrpAvatarInfoList_FadeOut", BOAGOHBBDAA: false);
			if (CAIGCFLPBDO != PDLBNMNJPBA.Info)
			{
				CNFGFKPNEGI(HAGLNLAFGNA: false);
			}
		}
	}

	private void DEGHKIPLCEH(int INBEPFFJIJG)
	{
		if (INBEPFFJIJG <= 0)
		{
			return;
		}
		MNMAHCPEILI.gameObject.SetActive(value: true);
		int num = DBBGFAOEPIL.AHIHKMIMBLO();
		string iPNFNHOJNCN = DBBGFAOEPIL.DGELPIOAEFO();
		for (int i = 0; i < CAAKOEGJEPM.Count; i++)
		{
			OICEEAPNEFF oICEEAPNEFF = CAAKOEGJEPM.get_Item(i);
			bool flag = i < INBEPFFJIJG;
			oICEEAPNEFF.FPNPPHIPMGF(flag);
			if (flag)
			{
				oICEEAPNEFF.FBENHIABNON(iPNFNHOJNCN);
				if (i < num)
				{
					oICEEAPNEFF.LJCPCLAHIHL();
				}
				else
				{
					oICEEAPNEFF.IMIJOLCPFLM();
				}
			}
		}
	}

	private void OJGMBGKHEKL()
	{
		CICFIDPHPJN.GPDFKPNOIOF.onClick.AddListener(PNPHBGHPKII);
		CICFIDPHPJN.IAGEGINOOBB.onClick.AddListener(PNPHBGHPKII);
		CICFIDPHPJN.LLHEPFMJGFB.onClick.AddListener(OKAJMNHCGPG);
		CICFIDPHPJN.FMOEHCHANMI.onClick.AddListener(KHKGELGKLKL);
		CICFIDPHPJN.JEDDGENEKMC.onClick.AddListener(MJCEGBCJCIO);
		CICFIDPHPJN.JJAEFBBBBEJ.onClick.AddListener(PFKNEEHFKHH);
		CICFIDPHPJN.CKDMJLMCGEO.onClick.AddListener(DPINCGJHALG);
		CICFIDPHPJN.KFFNJJLFKME.onClick.AddListener(PFKNEEHFKHH);
		CICFIDPHPJN.IMIECNBLICI.onClick.AddListener(EGGDHKMMGPL);
		CICFIDPHPJN.LMGHPOJPJFI.onClick.AddListener(KJHCDJLOALB);
	}

	private void ACKKICDOCIL()
	{
		if (NENGADHHIOK == null)
		{
			NENGADHHIOK = new NJKKHHEHPIJ(CICFIDPHPJN, this);
		}
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
		{
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			GFBIILCJGEK.MFNGMIFBKOF(list);
			if (!GFBIILCJGEK.GEKEBBMFKJH)
			{
				NENGADHHIOK.PKBKGFGNFBL(GFBIILCJGEK.AFALBEJNOGK, GFBIILCJGEK.LMDLIHCOCKI(), GFBIILCJGEK.BDNHLEDMFHP, list, GFBIILCJGEK.HPMLIOLJFFH);
			}
			else
			{
				NENGADHHIOK.PKBKGFGNFBL(GFBIILCJGEK.BJOJANPAOPB, GFBIILCJGEK.LMDLIHCOCKI(), GFBIILCJGEK.BDNHLEDMFHP, list, GFBIILCJGEK.HPMLIOLJFFH);
			}
			NENGADHHIOK.PJEFMMNCFNP();
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		}
		else if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy)
		{
			if (GFBIILCJGEK.LCJGEJKPIFD == null)
			{
				NENGADHHIOK.ELJNLKPOMEG(GFBIILCJGEK.DBAHPPGCFBH);
			}
			else
			{
				NENGADHHIOK.FJCBEKEDNED(GFBIILCJGEK.LCJGEJKPIFD);
			}
			NENGADHHIOK.PJEFMMNCFNP();
		}
		NENGADHHIOK.AGMGEFJLCJM(GFBIILCJGEK);
	}

	private void FDDGDLIEKEG(int INBEPFFJIJG)
	{
		if (MNMAHCPEILI != null)
		{
			MNMAHCPEILI.gameObject.SetActive(INBEPFFJIJG != 0);
		}
		if (INBEPFFJIJG == 0)
		{
			return;
		}
		if (MNMAHCPEILI == null)
		{
			ScrollListChild component = CICFIDPHPJN.CLLBMEODEOP.GetComponent<ScrollListChild>();
			MNMAHCPEILI = UnityEngine.Object.Instantiate(component.childItem, CICFIDPHPJN.CLLBMEODEOP);
			LuaBindingNew component2 = MNMAHCPEILI.GetComponent<LuaBindingNew>();
			HPGLJNPCEIH = component2.GMBACJEEACH<Transform>("mTran_DeepChild");
			HPGLJNPCEIH.gameObject.SetActive(value: false);
		}
		if (INBEPFFJIJG <= CAAKOEGJEPM.Count)
		{
			return;
		}
		for (int i = 0; i < INBEPFFJIJG; i++)
		{
			if (CAAKOEGJEPM.Count < i + 1)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(HPGLJNPCEIH.gameObject, HPGLJNPCEIH.parent, worldPositionStays: false);
				gameObject.SetActive(value: true);
				OICEEAPNEFF oICEEAPNEFF = new OICEEAPNEFF(gameObject);
				oICEEAPNEFF.CILJCHFKLKB(DBBGFAOEPIL.FJLFBIFFIEK());
				CAAKOEGJEPM.Add(oICEEAPNEFF);
			}
		}
	}

	private void KBOJJMPAFPE()
	{
	}

	private void NJCDNBBIMFH(bool ECACABAAFDJ)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(CICFIDPHPJN.ECFELMAMLBL, ECACABAAFDJ);
		if (ECACABAAFDJ)
		{
			CICFIDPHPJN.ECFELMAMLBL.anchoredPosition = FHKKIFGHBJF;
		}
		else
		{
			CICFIDPHPJN.ECFELMAMLBL.anchoredPosition = EJPOEOLJFJA;
		}
	}

	public void HBFOAGDOMGN(GEDOJPFMCMG MJCGECFOFLP)
	{
		COBCMAMFFNC iOJPEFJHEJM = NKFCLMKLPDN.MGKKAEICGKB(MJCGECFOFLP);
		KBGEIGGIFKN(iOJPEFJHEJM);
	}

	private void CPBBPKLKMLM()
	{
		if (JEPAONMPHDG == null)
		{
			JEPAONMPHDG = new EDFLNCHBDMJ(CICFIDPHPJN, this);
		}
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
		{
			JEPAONMPHDG.PKBKGFGNFBL(GFBIILCJGEK);
			JEPAONMPHDG.PJEFMMNCFNP();
		}
	}

	public void OKAJMNHCGPG()
	{
		if (!NCLIFGJMABN.HMPIAHGAOHN() || GNIDNNPCMOO != BKPIKILPGIM.Attr)
		{
			if (CAIGCFLPBDO == PDLBNMNJPBA.Des && GNIDNNPCMOO == BKPIKILPGIM.Attr)
			{
				CICFIDPHPJN.NGKOMFGKOJI.gameObject.SetActive(value: false);
				CAIGCFLPBDO = PDLBNMNJPBA.Detail;
				GNIDNNPCMOO = BKPIKILPGIM.None;
			}
			else
			{
				KOMMABDJGEP();
				CICFIDPHPJN.NGKOMFGKOJI.gameObject.SetActive(value: true);
				CAIGCFLPBDO = PDLBNMNJPBA.Des;
				GNIDNNPCMOO = BKPIKILPGIM.Attr;
			}
			FJCKNDEFDKB();
		}
	}

	public void OENJGOMDGGL(StageSide FHPKDNAEBCJ)
	{
		string text = JCDJGMKHCPD.AKKLJJFFNLF(FHPKDNAEBCJ, GFBIILCJGEK.OBIFKEOGCFF());
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, color);
		string text2 = JCDJGMKHCPD.BPKBLOAJHHJ(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text2, out var color2);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.HJPJBCDOLFJ, color2);
		string text3 = JCDJGMKHCPD.EFFLKINKJME(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text3, out var color3);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.HJPJBCDOLFJ, color3);
	}

	private void COFHDDLJMOJ()
	{
		if (NENGADHHIOK == null)
		{
			NENGADHHIOK = new NJKKHHEHPIJ(CICFIDPHPJN, this);
		}
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy)
		{
			if (GFBIILCJGEK.LCJGEJKPIFD == null)
			{
				NENGADHHIOK.CEIGJMKAENM(GFBIILCJGEK.DBAHPPGCFBH);
			}
			else
			{
				NENGADHHIOK.BFLKNNCPODD(GFBIILCJGEK.LCJGEJKPIFD);
			}
			NENGADHHIOK.PJEFMMNCFNP();
		}
		NENGADHHIOK.AGMGEFJLCJM(GFBIILCJGEK);
	}

	private void KBPBHHJPIHK(bool PDNLPMPHINF)
	{
		CICFIDPHPJN.LGMILKLJBHN.gameObject.SetActive(value: false);
		CICFIDPHPJN.DPGDMOGNPPM.gameObject.SetActive(GFBIILCJGEK.NFGHLODJOFO != MGEPBFBKIBI.Role);
		if (PDNLPMPHINF)
		{
			ACOBHJDKMKO?.BNMIMODLHDJ();
			foreach (OICEEAPNEFF item in CAAKOEGJEPM)
			{
				item.FPNPPHIPMGF(ECACABAAFDJ: false);
			}
		}
		NLMFOLLAHIC PLDNADKNAIA = null;
		GEDOJPFMCMG iOJPEFJHEJM = null;
		if (GFBIILCJGEK.HCMEGELGGDA is HCMEGELGGDA { HDLNAJKJCCN: not false } hCMEGELGGDA)
		{
			PLDNADKNAIA = hCMEGELGGDA.FIFJBHHOPBL;
			iOJPEFJHEJM = hCMEGELGGDA;
		}
		else if (PPKFHGJFAMB.OFJJNAEHCGC(GFBIILCJGEK.LMDLIHCOCKI(), out PLDNADKNAIA))
		{
			iOJPEFJHEJM = GFBIILCJGEK.HCMEGELGGDA;
		}
		if (PLDNADKNAIA != null)
		{
			ACOBHJDKMKO?.FJCKNDEFDKB();
			BFNDKEFBLDI(PLDNADKNAIA, iOJPEFJHEJM);
			return;
		}
		bool flag = DBBGFAOEPIL.AOJLKMGGJCD();
		CICFIDPHPJN.CLLBMEODEOP.gameObject.SetActive(flag);
		if (flag)
		{
			int iNBEPFFJIJG = DBBGFAOEPIL.MKDCCIFBIGJ();
			FDDGDLIEKEG(iNBEPFFJIJG);
			DEGHKIPLCEH(iNBEPFFJIJG);
		}
	}

	private int COFEDLLPBKH(StageSide ECPLMNIMDGH)
	{
		switch (ECPLMNIMDGH)
		{
		case StageSide.Player1:
			NKNGAFBJNDP = 0;
			break;
		case StageSide.Player2:
			NKNGAFBJNDP = 1;
			break;
		case StageSide.Player3:
			NKNGAFBJNDP = 2;
			break;
		case StageSide.Player4:
			NKNGAFBJNDP = 3;
			break;
		}
		return NKNGAFBJNDP;
	}

	public void DPINCGJHALG()
	{
		if (GFBIILCJGEK.DKNLBJLDEBP == null && !GFBIILCJGEK.GEKEBBMFKJH && GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(398052L).NHIJNFCHPLL.EFBNCCHMFCE);
			return;
		}
		if (CAIGCFLPBDO == PDLBNMNJPBA.Des && GNIDNNPCMOO == BKPIKILPGIM.RemouldCore)
		{
			CICFIDPHPJN.MKCOFNDLDEF.KJKHOEOBEPE(JLDANEKNAAH: false);
			CAIGCFLPBDO = PDLBNMNJPBA.Detail;
			GNIDNNPCMOO = BKPIKILPGIM.None;
		}
		else
		{
			KOMMABDJGEP();
			CICFIDPHPJN.MKCOFNDLDEF.KJKHOEOBEPE(JLDANEKNAAH: true);
			CAIGCFLPBDO = PDLBNMNJPBA.Des;
			GNIDNNPCMOO = BKPIKILPGIM.RemouldCore;
		}
		FJCKNDEFDKB();
	}

	public unsafe void GDNFJFIMHDE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	[CompilerGenerated]
	private void FIIFIDLMJAJ(object BPHHALPPCME)
	{
		if (CICFIDPHPJN != null && CICFIDPHPJN.JOOJNOAKAME != null)
		{
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: false);
		}
		MNKCCMFCJHL = null;
	}

	private int CEAKIMAFMCE(FPJOLKOMCBK JPCOPJPNLCI, FPJOLKOMCBK MNBIFOMOPAC)
	{
		if (JPCOPJPNLCI.KGHCBLOMOJM.AOKPBPMMAFK > MNBIFOMOPAC.KGHCBLOMOJM.AOKPBPMMAFK)
		{
			return -1;
		}
		if (JPCOPJPNLCI.KGHCBLOMOJM.AOKPBPMMAFK < MNBIFOMOPAC.KGHCBLOMOJM.AOKPBPMMAFK)
		{
			return 1;
		}
		if (JPCOPJPNLCI.MCECGOJNAPA > MNBIFOMOPAC.MCECGOJNAPA)
		{
			return 1;
		}
		if (JPCOPJPNLCI.MCECGOJNAPA < MNBIFOMOPAC.MCECGOJNAPA)
		{
			return -1;
		}
		return 0;
	}

	private void PLECNJBFAAI(bool IGONEJFDAEL = true)
	{
		if (GFBIILCJGEK == null)
		{
			return;
		}
		if (GFBIILCJGEK.HCMEGELGGDA == null && GFBIILCJGEK.AAGHBJMBLHK == null)
		{
			NJCDNBBIMFH(ECACABAAFDJ: false);
			if (!(CICFIDPHPJN.AAILPBMHOCI == null))
			{
				CICFIDPHPJN.AAILPBMHOCI.NKHPKKDCCLA("FadeOut", BOAGOHBBDAA: false);
				CICFIDPHPJN.AAILPBMHOCI.NKHPKKDCCLA("FadeIn", BOAGOHBBDAA: false);
				CICFIDPHPJN.AAILPBMHOCI.NPLHKJDDACM("FadeOut", BOAGOHBBDAA: false);
			}
			return;
		}
		APMBJHGGJMO();
		GEDOJPFMCMG iOJPEFJHEJM = GFBIILCJGEK.HCMEGELGGDA;
		if (NKFHNFIOCKN == null)
		{
			NKFHNFIOCKN = new List<FPJOLKOMCBK>();
		}
		NKFHNFIOCKN.Clear();
		if (LODJHPJIBLA == null)
		{
			LODJHPJIBLA = new List<uint>();
		}
		LODJHPJIBLA.Clear();
		JOFKKDDLNMC(iOJPEFJHEJM);
		PHFPIPABFAD();
		GMOAJFLPIEH();
		NJCDNBBIMFH(NKFHNFIOCKN.Count != 0 || LODJHPJIBLA.Count != 0);
		if (IGONEJFDAEL && !(CICFIDPHPJN.AAILPBMHOCI == null))
		{
			CICFIDPHPJN.AAILPBMHOCI.NKHPKKDCCLA("FadeOut", BOAGOHBBDAA: false);
			CICFIDPHPJN.AAILPBMHOCI.NKHPKKDCCLA("FadeIn", BOAGOHBBDAA: false);
			CICFIDPHPJN.AAILPBMHOCI.NPLHKJDDACM("FadeIn", BOAGOHBBDAA: false);
		}
	}

	private void HNGCFMPDNJF(Material OLMDOLGNCOL, int LCHEENAAGGA, float IMBDBDFDNLH)
	{
		JCDJGMKHCPD.LCADCPBFPPK(OLMDOLGNCOL, LCHEENAAGGA, IMBDBDFDNLH);
	}

	public void MHEEICBDOEE()
	{
		BJPBFFOJCIN();
		for (int num = OGCGMIFHPBP.Count - 1; num >= 0; num--)
		{
			GameObject gameObject = OGCGMIFHPBP.get_Item(num);
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		OGCGMIFHPBP.Clear();
		OGCGMIFHPBP = null;
		NKFHNFIOCKN?.Clear();
		NKFHNFIOCKN = null;
		NBCHCEMCHLF?.Clear();
		NBCHCEMCHLF = null;
		for (int num2 = CAAKOEGJEPM.Count - 1; num2 >= 0; num2--)
		{
			CAAKOEGJEPM.get_Item(num2)?.NIJCKENBIHJ();
		}
		CAAKOEGJEPM.Clear();
		CAAKOEGJEPM = null;
		if (ACOBHJDKMKO != null)
		{
			ACOBHJDKMKO.NIJCKENBIHJ();
			ACOBHJDKMKO = null;
		}
		MOOCLPODIEF.Clear();
		MOOCLPODIEF = null;
		DJJPMDMBGGL.Clear();
		DJJPMDMBGGL = null;
		AKONPKJAHHB.Clear();
		AKONPKJAHHB = null;
		EILGPEMHCLN?.Clear();
		EILGPEMHCLN = null;
		CICFIDPHPJN = null;
		UnityEngine.Object.Destroy(EALCAEJBKKA.gameObject);
		EALCAEJBKKA = null;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(AOEKDJEGFPJ);
		AOEKDJEGFPJ = null;
		if (null != MNMAHCPEILI)
		{
			UnityEngine.Object.Destroy(MNMAHCPEILI.gameObject);
			MNMAHCPEILI = null;
		}
		NJIJFLDIIFG?.Kill();
		NJIJFLDIIFG = null;
		CIBEHNHPFAJ?.OFCHJEBIIKP();
		CIBEHNHPFAJ?.CMDIPCEEPHO();
		CIBEHNHPFAJ = null;
		FPFIAPHMOAI?.OFCHJEBIIKP();
		FPFIAPHMOAI?.CMDIPCEEPHO();
		FPFIAPHMOAI = null;
		IEDFJJHMFIC?.GCOIBHGFMOC();
		MMHOBPHJKMF.Clear();
		MMHOBPHJKMF = null;
	}

	public void HBFOAGDOMGN(KCNALCBOMGF.GCGBHHKAGEM AHIMLLJCLLP, bool OPKBIDNGAIF = true)
	{
		COBCMAMFFNC iOJPEFJHEJM = NKFCLMKLPDN.MGKKAEICGKB(AHIMLLJCLLP);
		KBGEIGGIFKN(iOJPEFJHEJM, OPKBIDNGAIF);
	}

	private void HPGFOIMBOID()
	{
		int num = GFBIILCJGEK.FNLEFMLEHNK;
		int num2 = GFBIILCJGEK.BOLNHJPCGLC;
		float iMBDBDFDNLH = (float)num * 1f / (float)num2;
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		string text = num.ToString();
		string text2 = num2.ToString();
		if (num >= 100000)
		{
			MMHOBPHJKMF.Clear();
			int num3 = num / 1000;
			MMHOBPHJKMF.Append(num3.ToString());
			MMHOBPHJKMF.Append("K");
			text = MMHOBPHJKMF.ToString();
		}
		if (num2 >= 100000)
		{
			MMHOBPHJKMF.Clear();
			int num4 = num2 / 1000;
			MMHOBPHJKMF.Append(num4.ToString());
			MMHOBPHJKMF.Append("K");
			text2 = MMHOBPHJKMF.ToString();
		}
		string text3 = ((num >= LKPKEOCIFAI.NFHGNKKDPII.IGEJGEMHMPO) ? "?" : text);
		string text4 = ((num2 >= LKPKEOCIFAI.NFHGNKKDPII.IGEJGEMHMPO) ? "?" : text2);
		CICFIDPHPJN.CFJPJEKMMFJ.text = "<color=#efefef>" + text3 + "</color>/" + text4;
	}

	private void AIMFPBFCENK(string OBGGDNDAEMK, GFPSNavigableGrid KKBDMFGHDJI)
	{
		if (NEFBHBDCKNK == null)
		{
			NEFBHBDCKNK = new LKMBAAAJICA(CICFIDPHPJN, this);
		}
		NEFBHBDCKNK.FJCKNDEFDKB(OBGGDNDAEMK, KKBDMFGHDJI);
	}

	private void BJPBFFOJCIN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(301029u, DIJDEHCNBAM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(604u, EAHOCDHNLBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(719u, BIMDEMFEINA);
	}

	public void OHFINPJHGHO()
	{
		CICFIDPHPJN.FOAKIIGFGEJ.Rebind();
		OHEALBOHPAA();
	}

	public void FCPBFKMHPKA(EOICOPLMKAL HFFBNOLPGEK)
	{
		COBCMAMFFNC iOJPEFJHEJM = NKFCLMKLPDN.MGKKAEICGKB(HFFBNOLPGEK);
		KBGEIGGIFKN(iOJPEFJHEJM);
	}

	private void LBLIKIHKFAD()
	{
		CCLIEPEBJPB cCLIEPEBJPB = GFBIILCJGEK.GOOJKACKHMK;
		CICFIDPHPJN.EJCJNBKOJOM.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)cCLIEPEBJPB.IILPPJKCLIO);
		MMJCJHGDHGJ.DGGKOILCEBJ(CICFIDPHPJN.EJCJNBKOJOM, 38f / 255f);
		CICFIDPHPJN.FCHFGEMLJAG.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)cCLIEPEBJPB.IILPPJKCLIO, CICFIDPHPJN.FCHFGEMLJAG.color.a);
		CICFIDPHPJN.BPAGCIHBBMJ.KJKHOEOBEPE(cCLIEPEBJPB.OLEDCHBCNBE);
		CICFIDPHPJN.LHGPMBNKKBE.sprite = APCFNMEIDEM.LHBOAKNAHIG(cCLIEPEBJPB.IJAPOAHAAJM);
		int num = cCLIEPEBJPB.HGMCBKNLAEM.JKBFIAPPDKF.GCKKBKIHPHM;
		OGPIJOIFLLB dataById = LKPKEOCIFAI.ILJEABDGMKE.GetDataById(num);
		CICFIDPHPJN.PNKNPFDBAEP.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.GPCAEFFCAME + "_Weakpoint");
		Transform eECELLHAJII = CICFIDPHPJN.EECELLHAJII;
		for (int i = 0; i < eECELLHAJII.childCount; i++)
		{
			GameObject gameObject = eECELLHAJII.GetChild(i).gameObject;
			gameObject.SetActive(i < cCLIEPEBJPB.HONDMKDLIFG.Count);
			MMJCJHGDHGJ.DGGKOILCEBJ(BJELBPNBMGF.HFDJAMHIMAA<Image>(gameObject.transform, "Img_QualityColor"), 0f);
			eECELLHAJII.gameObject.SetActive(value: false);
		}
		int num2 = 0;
		foreach (uint item in cCLIEPEBJPB.HONDMKDLIFG)
		{
			_ = item;
			GameObject gameObject2 = eECELLHAJII.GetChild(num2).gameObject;
			eECELLHAJII.gameObject.SetActive(value: true);
			if (num2 < eECELLHAJII.childCount && num2 < cCLIEPEBJPB.BNNAFAOJJNA.Count && cCLIEPEBJPB.BNNAFAOJJNA.get_Item(num2) != null)
			{
				Image image = BJELBPNBMGF.HFDJAMHIMAA<Image>(gameObject2.transform, "Img_QualityColor");
				PACDLCIAFCK pACDLCIAFCK = cCLIEPEBJPB.BNNAFAOJJNA.get_Item(num2);
				image.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL);
				MMJCJHGDHGJ.DGGKOILCEBJ(image, 1f);
			}
			num2++;
		}
		CICFIDPHPJN.EECELLHAJII.gameObject.SetActive(cCLIEPEBJPB.HONDMKDLIFG.Count > 0);
	}

	private void GEBJFIEAKKF()
	{
		if (GFBIILCJGEK.GOOJKACKHMK == null)
		{
			CICFIDPHPJN.AEMHCCKPMGO.gameObject.SetActive(value: false);
			return;
		}
		LBLIKIHKFAD();
		CICFIDPHPJN.AEMHCCKPMGO.gameObject.SetActive(value: true);
	}

	public void MJCEGBCJCIO()
	{
		if (NCLIFGJMABN.HMPIAHGAOHN() && GNIDNNPCMOO == BKPIKILPGIM.Buff)
		{
			return;
		}
		if (CAIGCFLPBDO == PDLBNMNJPBA.InfoAndDes)
		{
			CAIGCFLPBDO = PDLBNMNJPBA.Info;
			GNIDNNPCMOO = BKPIKILPGIM.None;
			CICFIDPHPJN.NJDKOKHKEGI.gameObject.SetActive(value: false);
		}
		else if (CAIGCFLPBDO == PDLBNMNJPBA.Des && GNIDNNPCMOO == BKPIKILPGIM.Buff)
		{
			CAIGCFLPBDO = PDLBNMNJPBA.Detail;
			GNIDNNPCMOO = BKPIKILPGIM.None;
			CICFIDPHPJN.NJDKOKHKEGI.gameObject.SetActive(value: false);
		}
		else
		{
			if (CAIGCFLPBDO == PDLBNMNJPBA.Info)
			{
				CAIGCFLPBDO = PDLBNMNJPBA.InfoAndDes;
			}
			else
			{
				CAIGCFLPBDO = PDLBNMNJPBA.Des;
			}
			KOMMABDJGEP();
			GNIDNNPCMOO = BKPIKILPGIM.Buff;
			CICFIDPHPJN.NJDKOKHKEGI.gameObject.SetActive(value: true);
		}
		FJCKNDEFDKB();
	}

	public void CBNHIAGIGNK()
	{
	}

	private void CNFGFKPNEGI(bool HAGLNLAFGNA)
	{
		if (MNKCCMFCJHL != null)
		{
			MNKCCMFCJHL.OFCHJEBIIKP();
		}
		if (HAGLNLAFGNA)
		{
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: true);
			CICFIDPHPJN.KHGAFLMCCJJ.NPLHKJDDACM("GrpDescribeLIst_FadeIn", BOAGOHBBDAA: false);
			return;
		}
		PEPCAHMCIOK = (float)HNPDKPBBNJF.JKJOPJLNFIP(CICFIDPHPJN.KHGAFLMCCJJ, "GrpDescribeLIst_FadeOut");
		if (PEPCAHMCIOK > 0f)
		{
			MNKCCMFCJHL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PEPCAHMCIOK, (object BPHHALPPCME) =>
			{
				if (CICFIDPHPJN != null && CICFIDPHPJN.JOOJNOAKAME != null)
				{
					CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: false);
				}
				MNKCCMFCJHL = null;
			});
		}
		else
		{
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: false);
		}
		CICFIDPHPJN.NJDKOKHKEGI.gameObject.SetActive(value: false);
	}

	private void IFOPECAMMLO()
	{
		if (HDCNGNJNNNK == null)
		{
			HDCNGNJNNNK = new JONAPBGFOJH(CICFIDPHPJN, this);
		}
		if (FJEANPFDBDC == null)
		{
			CAIGCFLPBDO = PDLBNMNJPBA.Detail;
			LLMMGJLJJMJ();
		}
		HDCNGNJNNNK.GAFICLJDAFO(FJEANPFDBDC, GFBIILCJGEK);
	}

	public void IEGIDPNGJOF()
	{
		Material material = UnityEngine.Object.Instantiate(CICFIDPHPJN.NJPHAAFOHND.GetComponent<Graphic>().material);
		CICFIDPHPJN.NJPHAAFOHND.GetComponent<Graphic>().material = material;
		IFJKBLPNOPK = material;
		CICFIDPHPJN.NJPHAAFOHND.gameObject.SetActive(value: true);
		Material material2 = UnityEngine.Object.Instantiate(CICFIDPHPJN.FNJDBOFOPJJ.GetComponent<Graphic>().material);
		CICFIDPHPJN.FNJDBOFOPJJ.GetComponent<Graphic>().material = material2;
		FLAKABEIHBB = material2;
		CICFIDPHPJN.FNJDBOFOPJJ.gameObject.SetActive(value: true);
		Material material3 = UnityEngine.Object.Instantiate(CICFIDPHPJN.HOJODAFOKMO.GetComponent<Graphic>().material);
		CICFIDPHPJN.HOJODAFOKMO.GetComponent<Graphic>().material = material3;
		GIHOKBIOGIP = material3;
		CICFIDPHPJN.HOJODAFOKMO.gameObject.SetActive(value: true);
		Material material4 = UnityEngine.Object.Instantiate(CICFIDPHPJN.DHLNHFOKKEJ.GetComponent<Graphic>().material);
		CICFIDPHPJN.DHLNHFOKKEJ.GetComponent<Graphic>().material = material4;
		JNLBJBLOELP = material4;
		HNGCFMPDNJF(material4, JCDJGMKHCPD.MHHFJCNEPAK, 2f);
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
		GCMJIICMOOP(FLAKABEIHBB, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Limit, 0f);
		GCMJIICMOOP(GIHOKBIOGIP, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Limit, 0f);
		GCMJIICMOOP(JNLBJBLOELP, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(JNLBJBLOELP, FOJGNLDHLAA.Limit, 0f);
	}

	public void NFPFCHKNAKH(EKOLPDHGCEM CPFFEEHGHPP, HACBJAAAFPE OAMIKBIBJNA)
	{
		if (NCLIFGJMABN.HMPIAHGAOHN() && FJEANPFDBDC == OAMIKBIBJNA && GNIDNNPCMOO == BKPIKILPGIM.Skill)
		{
			return;
		}
		foreach (EKOLPDHGCEM item in AKONPKJAHHB)
		{
			item.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
		if (FJEANPFDBDC == OAMIKBIBJNA)
		{
			CAIGCFLPBDO = PDLBNMNJPBA.Detail;
			GNIDNNPCMOO = BKPIKILPGIM.None;
			FJEANPFDBDC = null;
		}
		else
		{
			KOMMABDJGEP();
			CAIGCFLPBDO = PDLBNMNJPBA.Des;
			GNIDNNPCMOO = BKPIKILPGIM.Skill;
			FJEANPFDBDC = OAMIKBIBJNA;
			CPFFEEHGHPP.OCJHPGDFPFE(IMBDBDFDNLH: true);
		}
		FJCKNDEFDKB();
	}

	private void BIMDEMFEINA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GFBIILCJGEK != null && GFBIILCJGEK.JLIGOKLHPOP())
		{
			FMEBOBBJJOL();
		}
	}

	private void HJHFCLIFHKC()
	{
		CICFIDPHPJN.IMIECNBLICI.KJKHOEOBEPE(GFBIILCJGEK.ANBLIFNAPOH());
	}

	private void PGMBJDCICJF()
	{
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && GFBIILCJGEK.LCJGEJKPIFD != null && GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH)
		{
			CICFIDPHPJN.AEEKDLPCEME.gameObject.SetActive(value: false);
			return;
		}
		CICFIDPHPJN.AEEKDLPCEME.gameObject.SetActive(value: true);
		KEMBBAICPNH(6);
		List<DOJMNCEFIOO> list = new List<DOJMNCEFIOO>(6);
		int num = 6;
		List<DOJMNCEFIOO> list2 = FDGHCFBLJGJ();
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2.get_Item(i) != null)
			{
				DOJMNCEFIOO dOJMNCEFIOO = list2.get_Item(i);
				if (dOJMNCEFIOO.MHNOANBFGFD != 0)
				{
					if (dOJMNCEFIOO.LOKJHPHAIBF && GFBIILCJGEK.KCDNHHPGFJC(dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG()) == 0)
					{
						continue;
					}
					list.Add(dOJMNCEFIOO);
				}
			}
			if (list.Count >= num)
			{
				break;
			}
		}
		for (int j = 0; j < DJJPMDMBGGL.Count; j++)
		{
			if (list.Count > j)
			{
				DOJMNCEFIOO dOJMNCEFIOO2 = list.get_Item(j);
				bool flag = dOJMNCEFIOO2.HCJDMJHGCJL;
				int num2 = GFBIILCJGEK.KCDNHHPGFJC(dOJMNCEFIOO2.MGAHHAMNLIM.FGGNFGFHFCG());
				int iLDEBEKHMED = 0;
				int eMGOLGOGIHC = 0;
				if (flag)
				{
					DevelopProperty aDDHGEFIMJO = dOJMNCEFIOO2.MGAHHAMNLIM.FGGNFGFHFCG().EOAAEMDGJDP();
					iLDEBEKHMED = GFBIILCJGEK.KCDNHHPGFJC(aDDHGEFIMJO);
					eMGOLGOGIHC = GFBIILCJGEK.KCDNHHPGFJC(aDDHGEFIMJO, GMBJCDEDILC: true);
				}
				int num3 = GFBIILCJGEK.KCDNHHPGFJC(dOJMNCEFIOO2.MGAHHAMNLIM.FGGNFGFHFCG(), GMBJCDEDILC: true);
				MOJCOEKONEI mOJCOEKONEI = MOJCOEKONEI.NoChange;
				if (num3 > num2)
				{
					mOJCOEKONEI = MOJCOEKONEI.Reduce;
				}
				else if (num3 < num2)
				{
					mOJCOEKONEI = MOJCOEKONEI.Add;
				}
				bool flag2 = dOJMNCEFIOO2.NCGMCOEKDCM && (GFBIILCJGEK.OBIFKEOGCFF() || GFBIILCJGEK.HPMLIOLJFFH != StageSide.Player1);
				if (flag2)
				{
					switch (mOJCOEKONEI)
					{
					case MOJCOEKONEI.Reduce:
						mOJCOEKONEI = MOJCOEKONEI.Add;
						break;
					case MOJCOEKONEI.Add:
						mOJCOEKONEI = MOJCOEKONEI.Reduce;
						break;
					}
				}
				DJJPMDMBGGL.get_Item(j).HEFNMPNECFI(dOJMNCEFIOO2.MGAHHAMNLIM.FGGNFGFHFCG(), num2, iLDEBEKHMED, flag, eMGOLGOGIHC, mOJCOEKONEI, ADPIKAACAEF: false, flag2);
				DJJPMDMBGGL.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				DJJPMDMBGGL.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
		}
	}

	private void CEOAIAGKGJL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(301029u, DIJDEHCNBAM);
		Singleton<MessageSystemEx>.Instance.AddListener(604u, EAHOCDHNLBO);
		Singleton<MessageSystemEx>.Instance.AddListener(719u, BIMDEMFEINA);
	}

	private void OOBMAFNFHCM()
	{
	}

	private void GMOAJFLPIEH()
	{
		if (LODJHPJIBLA.Count == 0)
		{
			return;
		}
		for (int i = 0; i < LODJHPJIBLA.Count; i++)
		{
			int num = i + NKFHNFIOCKN.Count;
			if (num < LODJHPJIBLA.Count + NKFHNFIOCKN.Count)
			{
				if (num < BNGMAKOMKFF.MGJINJMKOOC)
				{
					GameObject gameObject = DKMCCMFDEKE(num);
					gameObject.transform.Find("Trans_None").gameObject.SetActive(value: false);
					if (!gameObject.activeSelf)
					{
						gameObject.SetActive(value: true);
					}
					Image component = gameObject.transform.Find("Img_Icon").GetComponent<Image>();
					uint num2 = LODJHPJIBLA.get_Item(i);
					AMOLJFDNBBA aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(num2);
					if (aMOLJFDNBBA != null)
					{
						component.sprite = APCFNMEIDEM.EDNEPIAHFOO(aMOLJFDNBBA.LOKLNIFDLHI);
					}
					LLCNGNOEMOF dataById = LKPKEOCIFAI.ENNDNPCPOGN.GetDataById(num2, ignoreEmpty: true);
					Transform transform = gameObject.transform.Find("GrpChangeIcon");
					if (transform != null)
					{
						transform.gameObject.SetActive(dataById != null || (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB == 34));
					}
				}
			}
			else
			{
				GameObject gameObject2 = OGCGMIFHPBP.get_Item(i);
				if (gameObject2.activeSelf)
				{
					gameObject2.SetActive(value: false);
				}
			}
		}
		for (int j = LODJHPJIBLA.Count + NKFHNFIOCKN.Count; j < OGCGMIFHPBP.Count; j++)
		{
			GameObject gameObject3 = OGCGMIFHPBP.get_Item(j);
			if (gameObject3.activeSelf)
			{
				gameObject3.SetActive(value: false);
			}
		}
	}

	private void GOGOCDPLPFB()
	{
		CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: false);
		KOMMABDJGEP();
	}

	public void EGGDHKMMGPL()
	{
		if (GFBIILCJGEK.GOIGHHDIENL != null && GFBIILCJGEK.GOIGHHDIENL.GJPJFAKLCNK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(580080L).NHIJNFCHPLL.EFBNCCHMFCE);
		}
		else if (!NCLIFGJMABN.HMPIAHGAOHN() || GNIDNNPCMOO != BKPIKILPGIM.AISetting)
		{
			if (CAIGCFLPBDO == PDLBNMNJPBA.Des && GNIDNNPCMOO == BKPIKILPGIM.AISetting)
			{
				CAIGCFLPBDO = PDLBNMNJPBA.Detail;
				GNIDNNPCMOO = BKPIKILPGIM.None;
			}
			else
			{
				KOMMABDJGEP();
				CAIGCFLPBDO = PDLBNMNJPBA.Des;
				GNIDNNPCMOO = BKPIKILPGIM.AISetting;
			}
			FJCKNDEFDKB();
		}
	}

	private void FMJEICOKCBM()
	{
		if (GFBIILCJGEK.GEKEBBMFKJH && GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
		{
			CICFIDPHPJN.ALGJKBBLHAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (GFBIILCJGEK.BJOJANPAOPB != null && GFBIILCJGEK.BJOJANPAOPB.CHENDFHAIIL != 0)
			{
				if (GFBIILCJGEK.BJOJANPAOPB.CHENDFHAIIL > 0)
				{
					HLGPNBLOHDO((uint)GFBIILCJGEK.BJOJANPAOPB.CHENDFHAIIL);
				}
				else
				{
					HLGPNBLOHDO(GFBIILCJGEK.GOIGHHDIENL.BCFPNALHMNP[0]);
				}
			}
			else
			{
				if (GFBIILCJGEK.GOIGHHDIENL?.BCFPNALHMNP != null)
				{
					PCODPEIDJAH pCODPEIDJAH = GFBIILCJGEK.GOIGHHDIENL;
					if (pCODPEIDJAH != null && pCODPEIDJAH.BCFPNALHMNP.Count > 0)
					{
						HLGPNBLOHDO(GFBIILCJGEK.GOIGHHDIENL.BCFPNALHMNP[0]);
						goto IL_0133;
					}
				}
				for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
				{
					Transform child = CICFIDPHPJN.AIMJHMBDBJJ.GetChild(i);
					if (!(child == null))
					{
						BJELBPNBMGF.HFDJAMHIMAA<Image>(child, "Img_QualityColor").KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
			}
			goto IL_0133;
		}
		if (GFBIILCJGEK.DKNLBJLDEBP == null)
		{
			CICFIDPHPJN.ALGJKBBLHAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (GFBIILCJGEK.GOIGHHDIENL?.BCFPNALHMNP != null)
			{
				PCODPEIDJAH pCODPEIDJAH2 = GFBIILCJGEK.GOIGHHDIENL;
				if (pCODPEIDJAH2 != null && pCODPEIDJAH2.BCFPNALHMNP.Count > 0)
				{
					HLGPNBLOHDO(GFBIILCJGEK.GOIGHHDIENL.BCFPNALHMNP[0]);
				}
			}
		}
		else
		{
			CICFIDPHPJN.ALGJKBBLHAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			HLGPNBLOHDO(GFBIILCJGEK.DKNLBJLDEBP.FMKFMEAFALO);
			CICFIDPHPJN.CKDMJLMCGEO.gameObject.SetActive(value: true);
		}
		return;
		IL_0133:
		CICFIDPHPJN.CKDMJLMCGEO.gameObject.SetActive(value: true);
	}

	public GNOIKLMHKHD(Transform NMMILDIJDLE)
	{
		AOEKDJEGFPJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/ComChrEnemyInfoItemV3.prefab", MOAEJIFDJCF: false);
		EALCAEJBKKA = UnityEngine.Object.Instantiate(AOEKDJEGFPJ, NMMILDIJDLE, worldPositionStays: false).transform;
		EALCAEJBKKA.gameObject.SetActive(value: false);
		CICFIDPHPJN = new NPFDGADPDPA(EALCAEJBKKA);
		CICFIDPHPJN.FOAKIIGFGEJ.keepAnimatorControllerStateOnDisable = true;
		FHKKIFGHBJF = CICFIDPHPJN.ECFELMAMLBL.localPosition;
		CICFIDPHPJN.ECFELMAMLBL.gameObject.SetActive(value: true);
		IEGIDPNGJOF();
		FPNPPHIPMGF(ECACABAAFDJ: false);
		OJGMBGKHEKL();
		CEOAIAGKGJL();
	}

	public void PFKNEEHFKHH()
	{
		if (NCLIFGJMABN.HMPIAHGAOHN() && GNIDNNPCMOO == BKPIKILPGIM.Talent)
		{
			return;
		}
		if (CAIGCFLPBDO == PDLBNMNJPBA.Des && GNIDNNPCMOO == BKPIKILPGIM.Talent)
		{
			if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
			{
				CICFIDPHPJN.PFLGJIBBMCO.gameObject.SetActive(value: false);
			}
			else
			{
				CICFIDPHPJN.EMGGLNGKLLO.gameObject.SetActive(value: false);
			}
			CAIGCFLPBDO = PDLBNMNJPBA.Detail;
			GNIDNNPCMOO = BKPIKILPGIM.None;
		}
		else
		{
			KOMMABDJGEP();
			if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
			{
				CICFIDPHPJN.PFLGJIBBMCO.gameObject.SetActive(value: true);
			}
			else
			{
				CICFIDPHPJN.EMGGLNGKLLO.gameObject.SetActive(value: true);
			}
			CAIGCFLPBDO = PDLBNMNJPBA.Des;
			GNIDNNPCMOO = BKPIKILPGIM.Talent;
		}
		FJCKNDEFDKB();
	}

	private GameObject DKMCCMFDEKE(int JFDBEBMJNEE)
	{
		GameObject gameObject = null;
		if (OGCGMIFHPBP.Count > JFDBEBMJNEE)
		{
			gameObject = OGCGMIFHPBP.get_Item(JFDBEBMJNEE);
		}
		else
		{
			gameObject = UnityEngine.Object.Instantiate(CICFIDPHPJN.CGIKGHEFCMJ.gameObject, CICFIDPHPJN.CGIKGHEFCMJ.parent, worldPositionStays: false);
			gameObject.GetComponent<CanvasGroup>().alpha = 1f;
			OGCGMIFHPBP.Add(gameObject);
		}
		return gameObject;
	}

	public void HBFOAGDOMGN(KCNALCBOMGF.NFIPBFEBNPG MOFOMJJHKDO)
	{
		COBCMAMFFNC iOJPEFJHEJM = NKFCLMKLPDN.MGKKAEICGKB(MOFOMJJHKDO);
		KBGEIGGIFKN(iOJPEFJHEJM);
	}

	private void KEMBBAICPNH(int INBEPFFJIJG)
	{
		for (int i = DJJPMDMBGGL.Count; i < INBEPFFJIJG; i++)
		{
			Transform transform = null;
			transform = ((i != 0) ? UnityEngine.Object.Instantiate(CICFIDPHPJN.MHAAJKHIPEH.gameObject, CICFIDPHPJN.MHAAJKHIPEH.parent).transform : CICFIDPHPJN.MHAAJKHIPEH);
			MGLGLBNKPOD item = new MGLGLBNKPOD(transform);
			DJJPMDMBGGL.Add(item);
		}
	}

	private void AMNFPGGAFAI()
	{
		JMAMCLIOHEM jMAMCLIOHEM = new JMAMCLIOHEM();
		jMAMCLIOHEM._003C_003E4__this = this;
		if (CAIGCFLPBDO == PDLBNMNJPBA.Info || CAIGCFLPBDO == PDLBNMNJPBA.InfoAndDes)
		{
			MCINNMLKEBD CS_0024_003C_003E8__locals47 = new MCINNMLKEBD();
			CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1 = jMAMCLIOHEM;
			CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(value: false);
			if (OJALDHNGLNG)
			{
				CICFIDPHPJN.BPPMNHDJDPP.OEBMANJKJOO("GrpOther_Open", 2, BOAGOHBBDAA: false);
			}
			CS_0024_003C_003E8__locals47.layoutElement = CICFIDPHPJN.MHCNNOGHBBO.parent.GetComponent<LayoutElement>();
			if (!CS_0024_003C_003E8__locals47.layoutElement)
			{
				return;
			}
			_ = CICFIDPHPJN.MHCNNOGHBBO;
			if (CS_0024_003C_003E8__locals47.layoutElement.minHeight == 0f)
			{
				CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1.HIILEIBMHAO();
			}
			CIBEHNHPFAJ?.OFCHJEBIIKP();
			CIBEHNHPFAJ?.CMDIPCEEPHO();
			CIBEHNHPFAJ = null;
			FPFIAPHMOAI?.OFCHJEBIIKP();
			FPFIAPHMOAI?.CMDIPCEEPHO();
			FPFIAPHMOAI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.NJIJFLDIIFG?.Kill();
				CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.NJIJFLDIIFG = DOTween.To(() => CS_0024_003C_003E8__locals47.layoutElement.minHeight, (float x) =>
				{
					CS_0024_003C_003E8__locals47.layoutElement.minHeight = x;
				}, 0f, 0.19f).SetEase(Ease.Linear).OnComplete(() =>
				{
					if ((CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null && !CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH) || CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
					{
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
					}
					else if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH)
					{
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: true);
					}
					else if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Summon)
					{
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
					}
					else if (CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH != null && !CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH.LMBLGKEEBBH)
					{
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: true);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals47.CS_0024_003C_003E8__locals1._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
					}
				});
			});
			return;
		}
		CICFIDPHPJN.BPPMNHDJDPP.OEBMANJKJOO("GrpOther_Open", 1, BOAGOHBBDAA: false);
		OJALDHNGLNG = true;
		jMAMCLIOHEM.layoutElement1 = CICFIDPHPJN.MHCNNOGHBBO.parent.GetComponent<LayoutElement>();
		jMAMCLIOHEM.layoutElementRect = CICFIDPHPJN.MHCNNOGHBBO.parent.GetComponent<RectTransform>();
		if ((bool)jMAMCLIOHEM.layoutElement1)
		{
			GEGJMCDJDMN CS_0024_003C_003E8__locals62 = new GEGJMCDJDMN();
			CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2 = jMAMCLIOHEM;
			FPFIAPHMOAI?.OFCHJEBIIKP();
			FPFIAPHMOAI?.CMDIPCEEPHO();
			CS_0024_003C_003E8__locals62.rectTransform = CICFIDPHPJN.MHCNNOGHBBO as RectTransform;
			FPFIAPHMOAI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				bool activeSelf = CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.activeSelf;
				CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(value: true);
				LayoutRebuilder.ForceRebuildLayoutImmediate(CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2.layoutElementRect);
				float preferredHeight = LayoutUtility.GetPreferredHeight(CS_0024_003C_003E8__locals62.rectTransform);
				CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(activeSelf);
				if (CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2.layoutElement1.minHeight != preferredHeight)
				{
					CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.NJIJFLDIIFG?.Kill();
					CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.NJIJFLDIIFG = DOTween.To(() => CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2.layoutElement1.minHeight, (float x) =>
					{
						CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2.layoutElement1.minHeight = x;
					}, preferredHeight, 0.19f).SetEase(Ease.Linear);
					if (!CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.activeSelf)
					{
						CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CIBEHNHPFAJ?.OFCHJEBIIKP();
						CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CIBEHNHPFAJ?.CMDIPCEEPHO();
						CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CIBEHNHPFAJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.19f, (object obj) =>
						{
							if (CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
							{
								CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
								CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
							}
							else if (CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.LCJGEJKPIFD != null || CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.DBAHPPGCFBH != null)
							{
								CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: true);
								CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: false);
								CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
							}
							else if (CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Summon)
							{
								CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
								CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
							}
							CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals2._003C_003E4__this.CICFIDPHPJN.MHCNNOGHBBO.gameObject.SetActive(value: true);
						});
					}
				}
			});
		}
		HEMAMNMKBKB();
		PGMBJDCICJF();
		KDBGOGFBCFP();
		GEBJFIEAKKF();
		GGEDABHECDO();
		FMJEICOKCBM();
	}

	private List<DOJMNCEFIOO> FDGHCFBLJGJ()
	{
		List<DOJMNCEFIOO> list = new List<DOJMNCEFIOO>();
		foreach (DOJMNCEFIOO item in LKPKEOCIFAI.GFJAIFMDLKN.GetList())
		{
			if (item.LEPCMJNGGOL != 0)
			{
				list.Add(item);
			}
		}
		list.Sort((DOJMNCEFIOO a, DOJMNCEFIOO b) => (a.LEPCMJNGGOL > b.LEPCMJNGGOL) ? 1 : (-1));
		return list;
	}

	private void NPHIMAIBPDE()
	{
		KBOJJMPAFPE();
		GEDOJPFMCMG gEDOJPFMCMG = GFBIILCJGEK.HCMEGELGGDA;
		foreach (AKHHECCGCEO item in NBCHCEMCHLF)
		{
			item.FPNPPHIPMGF(IMBDBDFDNLH: false);
		}
		if (gEDOJPFMCMG == null)
		{
			return;
		}
		List<FPJOLKOMCBK> list = new List<FPJOLKOMCBK>(gEDOJPFMCMG.DIKIAIPKKEG);
		CICFIDPHPJN.AKBGBDPCHEN.gameObject.SetActive(list.Count != 0);
		CICFIDPHPJN.IBACOHOLCHJ.gameObject.SetActive(list.Count == 0);
		list.Sort(KPJJKINKCGC);
		int num = 0;
		foreach (FPJOLKOMCBK item2 in list)
		{
			if (!item2.LADOMFNPHAO && item2.KGHCBLOMOJM.KKPPGNAGBME)
			{
				string cGALDEHFCFK = null;
				LLCNGNOEMOF dataById = LKPKEOCIFAI.ENNDNPCPOGN.GetDataById(item2.MCECGOJNAPA, ignoreEmpty: true);
				if (dataById != null)
				{
					cGALDEHFCFK = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.ABGIDPJPBIM.GetDataById(dataById.NANBJAJPDCN).JNKJGPLPKNN);
				}
				AKHHECCGCEO aKHHECCGCEO = null;
				if (NBCHCEMCHLF.Count > num)
				{
					aKHHECCGCEO = NBCHCEMCHLF.get_Item(num);
					aKHHECCGCEO.FPNPPHIPMGF(IMBDBDFDNLH: true);
				}
				else
				{
					aKHHECCGCEO = new AKHHECCGCEO(UnityEngine.Object.Instantiate(CICFIDPHPJN.NHNBEFBFFCB.GetComponent<ScrollListChild>().childItem, CICFIDPHPJN.NHNBEFBFFCB, worldPositionStays: false).transform, this);
					NBCHCEMCHLF.Add(aKHHECCGCEO);
				}
				aKHHECCGCEO.PKBKGFGNFBL(item2, cGALDEHFCFK, GFBIILCJGEK, KCOIACPNJFB: true);
				num++;
			}
		}
		for (int i = 0; i < NBCHCEMCHLF.Count; i++)
		{
			NBCHCEMCHLF.get_Item(i)?.BJHPBLFPKOF(i < num - 1);
		}
	}

	private void FDOHLDPEIDO(bool PDNLPMPHINF)
	{
		foreach (uint item in LKPKEOCIFAI.NFHGNKKDPII.PLOJFFCGBBD.ToList())
		{
			if (GFBIILCJGEK.GEKEBBMFKJH && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ == item)
			{
				CICFIDPHPJN.HPGOMOPFMCD.gameObject.SetActive(value: false);
				break;
			}
			if (GFBIILCJGEK.FJLPDJOIEAI != 0 || GFBIILCJGEK.JIHLMKLGILI != 0 || GFBIILCJGEK.IGCNNBMKLBP.FBHCKJCJMCL != FBHCKJCJMCL.None)
			{
				CICFIDPHPJN.HPGOMOPFMCD.gameObject.SetActive(value: true);
				CICFIDPHPJN.HLAKAPIIJGG.text = HOMJKCMHFCE.OEFJKLGKDEC(80101);
			}
			else if (GFBIILCJGEK.GEKEBBMFKJH && GFBIILCJGEK.HCMEGELGGDA is HPHKNEEAIHA { MGHHIKEPMBM: >0u })
			{
				CICFIDPHPJN.HPGOMOPFMCD.gameObject.SetActive(value: false);
			}
			else if (GFBIILCJGEK.GEKEBBMFKJH && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH != 58 && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH != 66)
			{
				CICFIDPHPJN.HPGOMOPFMCD.gameObject.SetActive(value: true);
				CICFIDPHPJN.HLAKAPIIJGG.text = HOMJKCMHFCE.OEFJKLGKDEC(70019);
			}
			else
			{
				CICFIDPHPJN.HPGOMOPFMCD.gameObject.SetActive(value: false);
			}
		}
		FKMDMJMFIOE fKMDMJMFIOE = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as FKMDMJMFIOE;
		bool flag = fKMDMJMFIOE?.GAAIMJEEBDD.Contains(GFBIILCJGEK.ILPBKBJOJJO) ?? false;
		CICFIDPHPJN.LAOIBEMHFKD.KJKHOEOBEPE((GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Gun) & flag);
		CICFIDPHPJN.IEEEENFJDCB.KJKHOEOBEPE((GFBIILCJGEK.ANPKPFOAIGD == MBBIGOJMNDB.Gun) & flag);
		if (fKMDMJMFIOE != null)
		{
			PPJAGEJCPIF dataById = LKPKEOCIFAI.NKBOAIBGBND.GetDataById(fKMDMJMFIOE.LMCKFHOGJDO);
			if (dataById != null)
			{
				CICFIDPHPJN.DHOCPMMHMJB.IADCEMBKBHK(dataById.EFAOABPGIJN.EFBNCCHMFCE);
			}
		}
		CICFIDPHPJN.NKHKGGJECPG.text = GFBIILCJGEK.MOLMKCBPIAH;
		CICFIDPHPJN.GPDOCBFOGOI.sprite = APCFNMEIDEM.BFPDFLJOIIE(GFBIILCJGEK.NMNNDHHFFIC, GFBIILCJGEK.BFBADFOJAOI);
		if (GFBIILCJGEK.JLIGOKLHPOP() && !GFBIILCJGEK.MCBFGPKKHKC())
		{
			GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
		}
		else
		{
			_ = GFBIILCJGEK.BDILEKECPDO;
		}
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && GFBIILCJGEK.LCJGEJKPIFD != null)
		{
			CICFIDPHPJN.BEIACKNDEPM.gameObject.SetActive(!GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH);
			CICFIDPHPJN.BEIACKNDEPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GFBIILCJGEK.CBLHHMLLKCE);
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, 1f);
			CICFIDPHPJN.NDIKDLADGHF.gameObject.SetActive(!GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH);
			CICFIDPHPJN.FOAKIIGFGEJ.gameObject.SetActive(value: true);
			CICFIDPHPJN.CDNBMIAKPBI.gameObject.SetActive(!GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH);
			CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: true);
			CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			if (GFBIILCJGEK.LCJGEJKPIFD.LMBLGKEEBBH)
			{
				CICFIDPHPJN.NGGPOIGIOLJ.text = GFBIILCJGEK.LCJGEJKPIFD.KPNGFLLLMGF;
				int num = GFBIILCJGEK.LCJGEJKPIFD.JCPNFEADALM;
				GBNIEFMANKP dataById2 = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(num, ignoreEmpty: true);
				if (dataById2 != null)
				{
					CICFIDPHPJN.JEKDHPJCHFO.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
				}
			}
			else
			{
				int num2 = GFBIILCJGEK.LCJGEJKPIFD.JCPNFEADALM;
				if (GFBIILCJGEK.HCMEGELGGDA is OAPGPFCGHPA oAPGPFCGHPA && Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(oAPGPFCGHPA.HAGCIPIKHFH) is HPHKNEEAIHA hPHKNEEAIHA2)
				{
					num2 = hPHKNEEAIHA2.HHKDFLPHHAJ.JCPNFEADALM;
				}
				GBNIEFMANKP dataById3 = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(num2, ignoreEmpty: true);
				string text = string.Empty;
				if (dataById3 != null)
				{
					text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
				}
				ODNFEKDPAEE dataById4 = LKPKEOCIFAI.KBFCCFEMJKH.GetDataById(GFBIILCJGEK.LCJGEJKPIFD.FJBAKNMHFBM, ignoreEmpty: true);
				if (dataById4 != null)
				{
					text = ((dataById3 == null) ? dataById4.PKODEHJJAIN.EFBNCCHMFCE : (text + "/" + dataById4.PKODEHJJAIN.EFBNCCHMFCE));
				}
				CICFIDPHPJN.JEKDHPJCHFO.text = text;
			}
			OENJGOMDGGL(GFBIILCJGEK.HPMLIOLJFFH);
			if (GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp) > 0)
			{
				int num3 = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp);
				float iMBDBDFDNLH = JCDJGMKHCPD.IPBGANNMLMA(num3, GFBIILCJGEK.BOLNHJPCGLC);
				CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
				iMBDBDFDNLH = JCDJGMKHCPD.EAMKFKPCEBC(GFBIILCJGEK.OEOOIJHDHDH, num3, GFBIILCJGEK.BOLNHJPCGLC);
				CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
				CICFIDPHPJN.HCDMMNFPLEA.gameObject.SetActive(value: true);
				CICFIDPHPJN.FNJDBOFOPJJ.gameObject.SetActive(value: true);
				CICFIDPHPJN.HOJODAFOKMO.gameObject.SetActive(value: true);
				CICFIDPHPJN.DGLOOKIBKNP.text = $"{GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp)}";
			}
			else
			{
				CICFIDPHPJN.HCDMMNFPLEA.gameObject.SetActive(value: false);
				CICFIDPHPJN.FNJDBOFOPJJ.gameObject.SetActive(value: false);
				CICFIDPHPJN.HOJODAFOKMO.gameObject.SetActive(value: false);
			}
			CICFIDPHPJN.IPJHGNOJKNA.gameObject.SetActive((GFBIILCJGEK.LCJGEJKPIFD.IMCLHANGPAJ & 1) != 0);
		}
		else if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && GFBIILCJGEK.DBAHPPGCFBH != null)
		{
			CICFIDPHPJN.BEIACKNDEPM.gameObject.SetActive(!GFBIILCJGEK.DBAHPPGCFBH.LMBLGKEEBBH);
			CICFIDPHPJN.BEIACKNDEPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GFBIILCJGEK.CBLHHMLLKCE);
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, 1f);
			CICFIDPHPJN.NDIKDLADGHF.gameObject.SetActive(!GFBIILCJGEK.DBAHPPGCFBH.LMBLGKEEBBH);
			CICFIDPHPJN.FOAKIIGFGEJ.gameObject.SetActive(value: true);
			CICFIDPHPJN.CDNBMIAKPBI.gameObject.SetActive(!GFBIILCJGEK.DBAHPPGCFBH.LMBLGKEEBBH);
			CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: true);
			CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			if (GFBIILCJGEK.DBAHPPGCFBH.LMBLGKEEBBH)
			{
				CICFIDPHPJN.NGGPOIGIOLJ.text = JPKBLHJDOAI.MEKONCAOKFG(GFBIILCJGEK.DBAHPPGCFBH.KPNGFLLLMGF);
			}
			else
			{
				int num4 = GFBIILCJGEK.DBAHPPGCFBH.JCPNFEADALM;
				GBNIEFMANKP dataById5 = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(num4);
				if (dataById5 != null)
				{
					CICFIDPHPJN.NGGPOIGIOLJ.text = dataById5.LOFOELMBDBM.EFBNCCHMFCE;
				}
				else
				{
					CICFIDPHPJN.NGGPOIGIOLJ.text = "";
				}
			}
			OENJGOMDGGL(GFBIILCJGEK.HPMLIOLJFFH);
			if (GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp) > 0)
			{
				int num5 = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp);
				float iMBDBDFDNLH2 = JCDJGMKHCPD.IPBGANNMLMA(num5, GFBIILCJGEK.BOLNHJPCGLC);
				CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH2);
				iMBDBDFDNLH2 = JCDJGMKHCPD.EAMKFKPCEBC(GFBIILCJGEK.OEOOIJHDHDH, num5, GFBIILCJGEK.BOLNHJPCGLC);
				CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, iMBDBDFDNLH2);
				CICFIDPHPJN.HCDMMNFPLEA.gameObject.SetActive(value: true);
				CICFIDPHPJN.FNJDBOFOPJJ.gameObject.SetActive(value: true);
				CICFIDPHPJN.HOJODAFOKMO.gameObject.SetActive(value: true);
				CICFIDPHPJN.DGLOOKIBKNP.text = $"{GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldHp)}";
			}
			else
			{
				CICFIDPHPJN.HCDMMNFPLEA.gameObject.SetActive(value: false);
				CICFIDPHPJN.FNJDBOFOPJJ.gameObject.SetActive(value: false);
				CICFIDPHPJN.HOJODAFOKMO.gameObject.SetActive(value: false);
			}
		}
		else
		{
			CICFIDPHPJN.BEIACKNDEPM.gameObject.SetActive(value: true);
			CICFIDPHPJN.NDIKDLADGHF.gameObject.SetActive(value: true);
			CICFIDPHPJN.CDNBMIAKPBI.gameObject.SetActive(value: true);
			CICFIDPHPJN.FOAKIIGFGEJ.gameObject.SetActive(value: true);
			CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
			CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			CICFIDPHPJN.BEIACKNDEPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), GFBIILCJGEK.CBLHHMLLKCE);
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, (float)GFBIILCJGEK.FNLEFMLEHNK * 1f / (float)GFBIILCJGEK.BOLNHJPCGLC);
			CICFIDPHPJN.IPJHGNOJKNA.gameObject.SetActive(value: false);
		}
		if (CAIGCFLPBDO != PDLBNMNJPBA.Info)
		{
			CICFIDPHPJN.JIHHEHAFADH.gameObject.SetActive(value: false);
			HPHKNEEAIHA hPHKNEEAIHA3 = GFBIILCJGEK.HCMEGELGGDA as HPHKNEEAIHA;
			if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role && (hPHKNEEAIHA3 == null || hPHKNEEAIHA3.MGHHIKEPMBM == 0))
			{
				if (!GFBIILCJGEK.GEKEBBMFKJH)
				{
					CICFIDPHPJN.CCIFJHFFHPJ.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(82004)}：{GFBIILCJGEK.ODMCKCCDIFL}";
				}
				else
				{
					CICFIDPHPJN.CCIFJHFFHPJ.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(82004)}：{Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK(GFBIILCJGEK.HIHOPLBLHGM)}";
				}
				if (CAIGCFLPBDO != PDLBNMNJPBA.InfoAndDes)
				{
					CICFIDPHPJN.KEOGOGOGHLA.alpha = 1f;
					CICFIDPHPJN.OFIOJLLNHLI.gameObject.SetActive(value: true);
				}
			}
			else
			{
				CICFIDPHPJN.KEOGOGOGHLA.alpha = 0f;
				CICFIDPHPJN.OFIOJLLNHLI.gameObject.SetActive(value: false);
			}
		}
		else
		{
			CICFIDPHPJN.OFIOJLLNHLI.gameObject.SetActive(value: false);
			CICFIDPHPJN.LMGHPOJPJFI.gameObject.SetActive(value: false);
			CICFIDPHPJN.GBMJJJJDCHJ.gameObject.SetActive(value: false);
			CICFIDPHPJN.PDIGKJGDMHE.text = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.Pow).ToString();
			int a = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.ShieldArmor);
			a = Mathf.Max(a, 0);
			CICFIDPHPJN.IEDHMBCFJKA.text = a.ToString();
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(DevelopProperty.Crit.ToString());
			int num6 = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.Crit);
			string text2 = ((dOJMNCEFIOO.LHDBHFGNLEJ == 1) ? num6.ToString() : (((float)num6 * 0.1f).ToString("F1") + "%"));
			CICFIDPHPJN.PGGNEEFPLAA.text = text2;
			DOJMNCEFIOO dOJMNCEFIOO2 = HOMJKCMHFCE.JPIJOIMLAHE(DevelopProperty.Crit.ToString());
			int num7 = GFBIILCJGEK.KCDNHHPGFJC(DevelopProperty.CritMult);
			string text3 = ((dOJMNCEFIOO2.LHDBHFGNLEJ == 1) ? num7.ToString() : (((float)num7 * 0.1f).ToString("F1") + "%"));
			CICFIDPHPJN.MOLNDAODLBF.text = text3;
		}
		COFEDLLPBKH(GFBIILCJGEK.HPMLIOLJFFH);
		CICFIDPHPJN.FOAKIIGFGEJ.keepAnimatorControllerStateOnDisable = true;
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(HCBMGOFIGLH(), PNIGEEBGDNO: true);
		NGLHEHDOHBL(PDNLPMPHINF);
		PLECNJBFAAI();
		CMKPPGJIBMG();
	}

	public void HBFOAGDOMGN()
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI;
		if (gEDOJPFMCMG != null)
		{
			COBCMAMFFNC iOJPEFJHEJM = NKFCLMKLPDN.MGKKAEICGKB(gEDOJPFMCMG);
			KBGEIGGIFKN(iOJPEFJHEJM);
		}
	}

	public void KHKGELGKLKL()
	{
		if (!NCLIFGJMABN.HMPIAHGAOHN() || GNIDNNPCMOO != BKPIKILPGIM.Weapon)
		{
			if (CAIGCFLPBDO == PDLBNMNJPBA.Des && GNIDNNPCMOO == BKPIKILPGIM.Weapon)
			{
				CICFIDPHPJN.OPJCAMIPJJB.gameObject.SetActive(value: false);
				CAIGCFLPBDO = PDLBNMNJPBA.Detail;
				GNIDNNPCMOO = BKPIKILPGIM.None;
			}
			else
			{
				KOMMABDJGEP();
				CICFIDPHPJN.OPJCAMIPJJB.gameObject.SetActive(value: true);
				CAIGCFLPBDO = PDLBNMNJPBA.Des;
				GNIDNNPCMOO = BKPIKILPGIM.Weapon;
			}
			FJCKNDEFDKB();
		}
	}

	private int KPJJKINKCGC(FPJOLKOMCBK JPCOPJPNLCI, FPJOLKOMCBK MNBIFOMOPAC)
	{
		LLCNGNOEMOF dataById = LKPKEOCIFAI.ENNDNPCPOGN.GetDataById(JPCOPJPNLCI.MCECGOJNAPA, ignoreEmpty: true);
		LLCNGNOEMOF dataById2 = LKPKEOCIFAI.ENNDNPCPOGN.GetDataById(MNBIFOMOPAC.MCECGOJNAPA, ignoreEmpty: true);
		if (dataById != null && dataById2 == null)
		{
			return -1;
		}
		return 1;
	}

	private void JOFKKDDLNMC(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM == null)
		{
			return;
		}
		IReadOnlyList<FPJOLKOMCBK> readOnlyList = IOJPEFJHEJM.DIKIAIPKKEG;
		if (readOnlyList == null)
		{
			return;
		}
		foreach (FPJOLKOMCBK item in readOnlyList)
		{
			if (item != null && !item.LADOMFNPHAO && item.KGHCBLOMOJM.KKPPGNAGBME)
			{
				NKFHNFIOCKN.Add(item);
			}
		}
		if (GFBIILCJGEK.AAGHBJMBLHK != null)
		{
			foreach (KCNALCBOMGF.OIMNMOCEGBN item2 in GFBIILCJGEK.AAGHBJMBLHK)
			{
				AMOLJFDNBBA aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(item2.MCECGOJNAPA);
				if (aMOLJFDNBBA == null)
				{
					UnityEngine.Debug.LogError("buffPerformData is null Id : " + item2.MCECGOJNAPA);
				}
				else if (aMOLJFDNBBA.KKPPGNAGBME)
				{
					LODJHPJIBLA.Add(item2.MCECGOJNAPA);
				}
			}
		}
		NKFHNFIOCKN.Sort(CEAKIMAFMCE);
	}

	private void HEMAMNMKBKB()
	{
		List<int> list = GFBIILCJGEK.EFGPFIDHMIO;
		List<int> list2 = GFBIILCJGEK.JFNKIECOFIL;
		if ((list == null || list.Count <= 0) && (list2 == null || list2.Count <= 0))
		{
			CICFIDPHPJN.PEILMGKGENK.gameObject.SetActive(value: false);
			return;
		}
		OHHFMJEGEPJ.Clear();
		if (list2 != null)
		{
			OFGOLGMIBEG item = default;
			foreach (int item3 in list2)
			{
				item.BJHIGAPDGBP = item3;
				item.DLGPCKOHPFI = AMEELOFALDJ.Weapon;
				OHHFMJEGEPJ.Add(item);
			}
		}
		if (list != null)
		{
			OFGOLGMIBEG item2 = default;
			foreach (int item4 in list)
			{
				item2.BJHIGAPDGBP = item4;
				item2.DLGPCKOHPFI = AMEELOFALDJ.Element;
				OHHFMJEGEPJ.Add(item2);
			}
		}
		CICFIDPHPJN.PEILMGKGENK.gameObject.SetActive(value: true);
		CICFIDPHPJN.HMFDHLBGPGG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80334L).EIMFKKINHMG);
		if (MOOCLPODIEF.Count < OHHFMJEGEPJ.Count)
		{
			NGBDIAILFMJ(OHHFMJEGEPJ.Count);
		}
		for (int i = 0; i < MOOCLPODIEF.Count; i++)
		{
			if (i < OHHFMJEGEPJ.Count)
			{
				MOOCLPODIEF.get_Item(i).HEFNMPNECFI(OHHFMJEGEPJ.get_Item(i));
			}
			else
			{
				MOOCLPODIEF.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
		}
	}

	public void PJGGLHKACIN()
	{
		if (CAIGCFLPBDO != PDLBNMNJPBA.Info)
		{
			CAIGCFLPBDO = PDLBNMNJPBA.Info;
			GNIDNNPCMOO = BKPIKILPGIM.None;
		}
		if (CAIGCFLPBDO != PDLBNMNJPBA.Info)
		{
			CICFIDPHPJN.PFAGJMJMGAI.HHPJPPAPFEG("Open", IMBDBDFDNLH: false, BOAGOHBBDAA: false);
		}
		FJCKNDEFDKB();
	}

	private void CAGNOKPFPAH(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB, float IMBDBDFDNLH)
	{
		HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), IMBDBDFDNLH);
	}

	private void GNEPCHKJDDA()
	{
		if (AMCIBCIMAPE == null)
		{
			AMCIBCIMAPE = new ACLGDDEMOKG(CICFIDPHPJN, this);
		}
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Role)
		{
			AMCIBCIMAPE.PKBKGFGNFBL(GFBIILCJGEK);
			AMCIBCIMAPE.PJEFMMNCFNP();
		}
	}

	private void BFNDKEFBLDI(NLMFOLLAHIC KJLDMPIDMEC, GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (MNMAHCPEILI == null)
		{
			ScrollListChild component = CICFIDPHPJN.CLLBMEODEOP.GetComponent<ScrollListChild>();
			MNMAHCPEILI = UnityEngine.Object.Instantiate(component.childItem, CICFIDPHPJN.CLLBMEODEOP);
			LuaBindingNew component2 = MNMAHCPEILI.GetComponent<LuaBindingNew>();
			HPGLJNPCEIH = component2.GMBACJEEACH<Transform>("mTran_DeepChild");
			HPGLJNPCEIH.gameObject.SetActive(value: false);
		}
		MNMAHCPEILI.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (ACOBHJDKMKO == null)
		{
			ACOBHJDKMKO = new MBKIJMJLBMO();
		}
		CICFIDPHPJN.CLLBMEODEOP.gameObject.SetActive(value: true);
		ACOBHJDKMKO.LPGHBBNLIFA(KJLDMPIDMEC, IOJPEFJHEJM, HPGLJNPCEIH);
	}

	private void EAHOCDHNLBO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GFBIILCJGEK != null)
		{
			FEAOJHGABFL fEAOJHGABFL = DKMPBDOFJNA.PGLIFEADPLM as FEAOJHGABFL;
			if (GFBIILCJGEK.OBIFKEOGCFF() && fEAOJHGABFL != null && fEAOJHGABFL.GPNEDNDNELJ == GFBIILCJGEK.BJHIGAPDGBP)
			{
				FJCKNDEFDKB();
			}
		}
	}

	private void JPBPAOODLHN()
	{
		if (GFBIILCJGEK.NFGHLODJOFO == MGEPBFBKIBI.Enemy && GFBIILCJGEK.LCJGEJKPIFD != null && !GFBIILCJGEK.LCJGEJKPIFD.HDLDOEDBAOM)
		{
			SpecialTargetTag specialTargetTag = GFBIILCJGEK.HBFLNEOMCDP();
			bool flag = specialTargetTag != SpecialTargetTag.NONE || GFBIILCJGEK.PFJKODCBAAN();
			CICFIDPHPJN.APFJMJHKGGA.gameObject.SetActive(flag);
			CICFIDPHPJN.DPGDMOGNPPM.gameObject.SetActive(!flag);
			switch (specialTargetTag)
			{
			case SpecialTargetTag.MOVE_FIRST:
				CICFIDPHPJN.CGOCDIHBEGA.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/CombatAITagIcon/Icon_CombatAITag_Move");
				CICFIDPHPJN.MPCJPCHEBAG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6042L).NHIJNFCHPLL);
				break;
			case SpecialTargetTag.ATTACK_FIRST:
				CICFIDPHPJN.CGOCDIHBEGA.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/CombatAITagIcon/Icon_CombatAITag_Attack");
				CICFIDPHPJN.MPCJPCHEBAG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6041L).NHIJNFCHPLL);
				break;
			case SpecialTargetTag.DEFEND_FIRST:
				CICFIDPHPJN.CGOCDIHBEGA.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/CombatAITagIcon/Icon_CombatAITag_Defend");
				CICFIDPHPJN.MPCJPCHEBAG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6043L).NHIJNFCHPLL);
				break;
			default:
				if (GFBIILCJGEK.PFJKODCBAAN())
				{
					CICFIDPHPJN.CGOCDIHBEGA.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/CombatAITagIcon/Icon_CombatAITag_Warn");
					CICFIDPHPJN.MPCJPCHEBAG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6044L).NHIJNFCHPLL);
				}
				break;
			}
			CICFIDPHPJN.CGOCDIHBEGA.color = OGHFECDKBND.FKPHAMBILOH;
		}
		else
		{
			CICFIDPHPJN.APFJMJHKGGA.gameObject.SetActive(value: false);
		}
	}

	private void KDBGOGFBCFP()
	{
		List<HACBJAAAFPE> list = new List<HACBJAAAFPE>();
		for (int i = 0; i < GFBIILCJGEK.IIMKFKMGBDF.Count; i++)
		{
			if (GFBIILCJGEK.IIMKFKMGBDF.get_Item(i).MDOEPDEILIN.GEGFPOOFMCO.FNBMEADLJEF)
			{
				list.Add(GFBIILCJGEK.IIMKFKMGBDF.get_Item(i));
			}
		}
		int count = list.Count;
		int num = ((count < 5) ? 5 : count);
		PHCLBMLLLPG(num);
		for (int j = 0; j < num; j++)
		{
			if (AKONPKJAHHB.Count > j)
			{
				if (list.Count > j)
				{
					AKONPKJAHHB.get_Item(j).PKBKGFGNFBL(list.get_Item(j));
					continue;
				}
				AKONPKJAHHB.get_Item(j).PKBKGFGNFBL(null);
				AKONPKJAHHB.get_Item(j).FPNPPHIPMGF(ECACABAAFDJ: false);
			}
		}
		for (int k = num; k < AKONPKJAHHB.Count; k++)
		{
			AKONPKJAHHB.get_Item(k).PKBKGFGNFBL(null);
			AKONPKJAHHB.get_Item(k).FPNPPHIPMGF(ECACABAAFDJ: false, GJNONNLBMBE: true);
		}
	}

	private void EDCEDIEADDM()
	{
		if (IEDFJJHMFIC == null)
		{
			IEDFJJHMFIC = new BMBINPIKKFB(CICFIDPHPJN.KMDCBDDIEAA, this);
		}
		IEDFJJHMFIC.GAFICLJDAFO(GFBIILCJGEK, GFBIILCJGEK.GOOJKACKHMK);
	}

	public void KJHCDJLOALB()
	{
		if (CAIGCFLPBDO == PDLBNMNJPBA.Des && GNIDNNPCMOO == BKPIKILPGIM.BattleType)
		{
			CICFIDPHPJN.CECECNNMMMN.KJKHOEOBEPE(JLDANEKNAAH: false);
			CAIGCFLPBDO = PDLBNMNJPBA.Detail;
			GNIDNNPCMOO = BKPIKILPGIM.None;
		}
		else
		{
			KOMMABDJGEP();
			CICFIDPHPJN.CECECNNMMMN.KJKHOEOBEPE(JLDANEKNAAH: true);
			CAIGCFLPBDO = PDLBNMNJPBA.Des;
			GNIDNNPCMOO = BKPIKILPGIM.BattleType;
		}
		FJCKNDEFDKB();
	}

	private void FENNPIEHIIK(int INBEPFFJIJG)
	{
		if (EILGPEMHCLN == null)
		{
			EILGPEMHCLN = new List<PCMBDEGLKLC>(INBEPFFJIJG);
		}
		for (int i = EILGPEMHCLN.Count; i < INBEPFFJIJG; i++)
		{
			PCMBDEGLKLC item = new PCMBDEGLKLC(UnityEngine.Object.Instantiate(CICFIDPHPJN.JGLPKCIAEPF.GetComponent<ScrollListChild>().childItem, CICFIDPHPJN.JGLPKCIAEPF));
			EILGPEMHCLN.Add(item);
		}
	}

	private void PHFPIPABFAD()
	{
		if (NKFHNFIOCKN.Count == 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < OGCGMIFHPBP.Count; i++)
		{
			if (NKFHNFIOCKN.Count > i)
			{
				if (num >= BNGMAKOMKFF.MGJINJMKOOC)
				{
					continue;
				}
				GameObject gameObject = DKMCCMFDEKE(num);
				gameObject.transform.Find("Trans_None").gameObject.SetActive(value: false);
				if (!gameObject.activeSelf)
				{
					gameObject.SetActive(value: true);
				}
				Image component = gameObject.transform.Find("Img_Icon").GetComponent<Image>();
				FPJOLKOMCBK fPJOLKOMCBK = NKFHNFIOCKN.get_Item(num);
				if (fPJOLKOMCBK == null)
				{
					num++;
					continue;
				}
				if (fPJOLKOMCBK.KGHCBLOMOJM != null)
				{
					component.sprite = APCFNMEIDEM.EDNEPIAHFOO(fPJOLKOMCBK.KGHCBLOMOJM.LOKLNIFDLHI);
				}
				LLCNGNOEMOF dataById = LKPKEOCIFAI.ENNDNPCPOGN.GetDataById(fPJOLKOMCBK.MCECGOJNAPA, ignoreEmpty: true);
				Transform transform = gameObject.transform.Find("GrpChangeIcon");
				Transform transform2 = gameObject.transform.Find("Text_Num");
				if (transform2 != null)
				{
					Text component2 = transform2.GetComponent<Text>();
					if (component2 != null)
					{
						component2.text = fPJOLKOMCBK.NGPABPFGPOL.ToString();
						component2.gameObject.SetActive(fPJOLKOMCBK.NGPABPFGPOL > 1);
					}
				}
				if (transform != null)
				{
					transform.gameObject.SetActive(dataById != null || (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB == 34));
				}
				num++;
			}
			else
			{
				GameObject gameObject2 = OGCGMIFHPBP.get_Item(i);
				if (gameObject2.activeSelf)
				{
					gameObject2.SetActive(value: false);
				}
			}
		}
	}

	private void CMKPPGJIBMG()
	{
		int num = 0;
		for (int i = 0; i < GFBIILCJGEK.IIMKFKMGBDF.Count; i++)
		{
			HACBJAAAFPE hACBJAAAFPE = GFBIILCJGEK.IIMKFKMGBDF.get_Item(i);
			if (hACBJAAAFPE != null && hACBJAAAFPE.MDOEPDEILIN.LIFCHOJGGLN != 0)
			{
				num = hACBJAAAFPE.MDOEPDEILIN.LIFCHOJGGLN;
				break;
			}
		}
		OPAJIGMEFJB dataById = LKPKEOCIFAI.JENAIADGANK.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			CICFIDPHPJN.NDNIJBLEJIE.KJKHOEOBEPE(JLDANEKNAAH: false);
			CICFIDPHPJN.DHLNHFOKKEJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		int num2 = 0;
		int num3 = 0;
		PFFAKNLBFMI result2;
		if (Enum.TryParse<DevelopProperty>(dataById.FNDIHPPLJBF, out var result))
		{
			num2 = GFBIILCJGEK.KCDNHHPGFJC(result);
		}
		else if (Enum.TryParse<PFFAKNLBFMI>(dataById.FNDIHPPLJBF, out result2))
		{
			num2 = GFBIILCJGEK.OCADDOIJBGM(result2);
		}
		PFFAKNLBFMI result4;
		if (Enum.TryParse<DevelopProperty>(dataById.BMOJBAPBCFL, out var result3))
		{
			num3 = GFBIILCJGEK.KCDNHHPGFJC(result3);
		}
		else if (Enum.TryParse<PFFAKNLBFMI>(dataById.BMOJBAPBCFL, out result4))
		{
			num3 = GFBIILCJGEK.OCADDOIJBGM(result4);
		}
		bool flag = num2 > 0 && num3 > 0;
		CICFIDPHPJN.NDNIJBLEJIE.KJKHOEOBEPE(flag);
		CICFIDPHPJN.DHLNHFOKKEJ.KJKHOEOBEPE(flag);
		if (flag)
		{
			int num4 = num3 * 100 / num2;
			CICFIDPHPJN.DHAEBPCALCC.text = $"{num4}%";
			CAGNOKPFPAH(JNLBJBLOELP, FOJGNLDHLAA.Normal, (float)num4 / 100f);
			CICFIDPHPJN.GAOMFLHICBM.sprite = APCFNMEIDEM.LJKFCBPIPDA(dataById.HJANMMINPGN);
			string empty = string.Empty;
			empty = ((num3 < num2) ? dataById.PJFEHMFBJJF : dataById.CFLMMLIFFKL);
			if (!MFOJJCADFLK.FNGCCMMKDEK(empty))
			{
				ColorUtility.TryParseHtmlString("#" + empty, out var color);
				JCDJGMKHCPD.OKBGKKEHCIA(JNLBJBLOELP, JCDJGMKHCPD.FOKGLPDHEIB, color);
			}
			HNGCFMPDNJF(JNLBJBLOELP, JCDJGMKHCPD.FGEHKPNIMHN, dataById.MPGDGALNHOB);
			if (dataById.MPGDGALNHOB > 1)
			{
				JCDJGMKHCPD.NJKFMGEGGHO(JNLBJBLOELP, JCDJGMKHCPD.LDFNKPADKOD);
			}
			else
			{
				JCDJGMKHCPD.HDKIFICMIKD(JNLBJBLOELP, JCDJGMKHCPD.LDFNKPADKOD);
			}
		}
	}

	private void FJCKNDEFDKB(bool PDNLPMPHINF = false)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101222u, CAIGCFLPBDO != PDLBNMNJPBA.Info);
		if (GFBIILCJGEK != null)
		{
			CMPECGAKOGP(PDNLPMPHINF);
			AEGMIMIBJIM(IMBDBDFDNLH: false);
			FDOHLDPEIDO(PDNLPMPHINF);
			AMNFPGGAFAI();
			LLMMGJLJJMJ();
		}
	}

	private void PHCLBMLLLPG(int INBEPFFJIJG)
	{
		for (int i = AKONPKJAHHB.Count; i < INBEPFFJIJG; i++)
		{
			Transform transform = null;
			transform = ((i != 0) ? UnityEngine.Object.Instantiate(CICFIDPHPJN.CCDLKJJPDMK.gameObject, CICFIDPHPJN.CCDLKJJPDMK.parent).transform : CICFIDPHPJN.CCDLKJJPDMK);
			EKOLPDHGCEM item = new EKOLPDHGCEM(this, transform);
			AKONPKJAHHB.Add(item);
		}
	}

	public void HBFOAGDOMGN(HPHKNEEAIHA MHOMGIADNBB, StageSide ECPLMNIMDGH, int JJDBINEHHEK, int AIGHFDINNGE, KCNALCBOMGF.HCNKHJLGEFJ BADOOPDDPLB)
	{
		COBCMAMFFNC iOJPEFJHEJM = NKFCLMKLPDN.MGKKAEICGKB(MHOMGIADNBB, ECPLMNIMDGH, JJDBINEHHEK, AIGHFDINNGE, BADOOPDDPLB);
		KBGEIGGIFKN(iOJPEFJHEJM);
	}

	private void HBEGOBNNECL()
	{
		List<DOJMNCEFIOO> list = FDGHCFBLJGJ();
		FENNPIEHIIK(list.Count);
		for (int i = 0; i < EILGPEMHCLN.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = list.get_Item(i);
			bool flag = dOJMNCEFIOO.HCJDMJHGCJL;
			int num = GFBIILCJGEK.KCDNHHPGFJC(dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG());
			int iLDEBEKHMED = 0;
			int eMGOLGOGIHC = 0;
			if (flag)
			{
				DevelopProperty aDDHGEFIMJO = dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG().EOAAEMDGJDP();
				iLDEBEKHMED = GFBIILCJGEK.KCDNHHPGFJC(aDDHGEFIMJO);
				eMGOLGOGIHC = GFBIILCJGEK.KCDNHHPGFJC(aDDHGEFIMJO, GMBJCDEDILC: true);
			}
			int num2 = GFBIILCJGEK.KCDNHHPGFJC(dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG(), GMBJCDEDILC: true);
			MOJCOEKONEI mOJCOEKONEI = MOJCOEKONEI.NoChange;
			if (num2 > num)
			{
				mOJCOEKONEI = MOJCOEKONEI.Reduce;
			}
			else if (num2 < num)
			{
				mOJCOEKONEI = MOJCOEKONEI.Add;
			}
			bool aDPIKAACAEF = false;
			bool flag2 = dOJMNCEFIOO.NCGMCOEKDCM && (GFBIILCJGEK.OBIFKEOGCFF() || GFBIILCJGEK.HPMLIOLJFFH != StageSide.Player1);
			if (flag2)
			{
				switch (mOJCOEKONEI)
				{
				case MOJCOEKONEI.Reduce:
					mOJCOEKONEI = MOJCOEKONEI.Add;
					break;
				case MOJCOEKONEI.Add:
					mOJCOEKONEI = MOJCOEKONEI.Reduce;
					break;
				}
			}
			if (dOJMNCEFIOO.LOKJHPHAIBF)
			{
				if (GFBIILCJGEK.KCDNHHPGFJC(dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG()) == 0)
				{
					EILGPEMHCLN.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: false);
				}
				else
				{
					EILGPEMHCLN.get_Item(i).HEFNMPNECFI(dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG(), num, iLDEBEKHMED, flag, eMGOLGOGIHC, mOJCOEKONEI, aDPIKAACAEF, flag2);
				}
			}
			else
			{
				EILGPEMHCLN.get_Item(i).HEFNMPNECFI(dOJMNCEFIOO.MGAHHAMNLIM.FGGNFGFHFCG(), num, iLDEBEKHMED, flag, eMGOLGOGIHC, mOJCOEKONEI, aDPIKAACAEF, flag2);
			}
		}
	}

	private void KOMMABDJGEP()
	{
		CICFIDPHPJN.NJDKOKHKEGI.gameObject.SetActive(value: false);
		CICFIDPHPJN.NGKOMFGKOJI.gameObject.SetActive(value: false);
		CICFIDPHPJN.OPJCAMIPJJB.gameObject.SetActive(value: false);
		CICFIDPHPJN.PFLGJIBBMCO.gameObject.SetActive(value: false);
		CICFIDPHPJN.EMGGLNGKLLO.gameObject.SetActive(value: false);
		CICFIDPHPJN.MKCOFNDLDEF.gameObject.SetActive(value: false);
		CICFIDPHPJN.CECECNNMMMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FJEANPFDBDC = null;
		foreach (EKOLPDHGCEM item in AKONPKJAHHB)
		{
			item.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
	}

	private void KBGEIGGIFKN(COBCMAMFFNC IOJPEFJHEJM, bool KJFCICAJGLG = true)
	{
		GFBIILCJGEK = IOJPEFJHEJM;
		if (LBACENJGAEO(IOJPEFJHEJM, out var KMFLLDEAIFL))
		{
			AFFFHOBJHHL aFFFHOBJHHL = new AFFFHOBJHHL(IOJPEFJHEJM);
			aFFFHOBJHHL.FGNKLCPJCOD(KMFLLDEAIFL);
			DBBGFAOEPIL = aFFFHOBJHHL;
		}
		else
		{
			DBBGFAOEPIL = new PDMJOJIKOHE(IOJPEFJHEJM);
		}
		HJHFCLIFHKC();
		if (KJFCICAJGLG)
		{
			GOGOCDPLPFB();
		}
		FJCKNDEFDKB(PDNLPMPHINF: true);
	}

	public void MFKDPNIAFKE(string OBGGDNDAEMK, GFPSNavigableGrid KKBDMFGHDJI = null)
	{
		AEGMIMIBJIM(OBGGDNDAEMK != null && !(OBGGDNDAEMK == string.Empty));
		AIMFPBFCENK(OBGGDNDAEMK, KKBDMFGHDJI);
	}

	private void OHEALBOHPAA()
	{
		CICFIDPHPJN.FOAKIIGFGEJ.OEBMANJKJOO("Switch", NKNGAFBJNDP, BOAGOHBBDAA: false);
		CICFIDPHPJN.FOAKIIGFGEJ.Update(0.01f);
	}

	public void PNPHBGHPKII()
	{
		if (CAIGCFLPBDO == PDLBNMNJPBA.Info)
		{
			CAIGCFLPBDO = PDLBNMNJPBA.Detail;
		}
		else
		{
			CAIGCFLPBDO = PDLBNMNJPBA.Info;
			GNIDNNPCMOO = BKPIKILPGIM.None;
		}
		if (CAIGCFLPBDO == PDLBNMNJPBA.Info)
		{
			CICFIDPHPJN.PFAGJMJMGAI.HHPJPPAPFEG("Open", IMBDBDFDNLH: true, BOAGOHBBDAA: false);
		}
		else
		{
			KOMMABDJGEP();
			CICFIDPHPJN.PFAGJMJMGAI.HHPJPPAPFEG("Open", IMBDBDFDNLH: false, BOAGOHBBDAA: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1300u, CAIGCFLPBDO == PDLBNMNJPBA.Detail);
		FJCKNDEFDKB();
	}

	private void FMEBOBBJJOL()
	{
		switch (GNIDNNPCMOO)
		{
		case BKPIKILPGIM.Weapon:
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: true);
			EDCEDIEADDM();
			break;
		case BKPIKILPGIM.Talent:
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: true);
			ACKKICDOCIL();
			break;
		case BKPIKILPGIM.RemouldCore:
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: true);
			GNEPCHKJDDA();
			break;
		case BKPIKILPGIM.AISetting:
			CICFIDPHPJN.AGONIMAACBA.gameObject.SetActive(value: true);
			CPBBPKLKMLM();
			break;
		case BKPIKILPGIM.BattleType:
			CICFIDPHPJN.JOOJNOAKAME.gameObject.SetActive(value: true);
			COFHDDLJMOJ();
			break;
		}
		CICFIDPHPJN.KMDCBDDIEAA.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Weapon);
		CICFIDPHPJN.MONKKGICLCA.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Talent || GNIDNNPCMOO == BKPIKILPGIM.BattleType);
		CICFIDPHPJN.MONKKGICLCA.gameObject.SetActive(GNIDNNPCMOO == BKPIKILPGIM.Talent || GNIDNNPCMOO == BKPIKILPGIM.BattleType);
		CICFIDPHPJN.KHGAFLMCCJJ.NKHPKKDCCLA("GrpDescribeLIst_FadeIn", BOAGOHBBDAA: false);
		CICFIDPHPJN.KHGAFLMCCJJ.NKHPKKDCCLA("GrpDescribeLIst_FadeOut", BOAGOHBBDAA: false);
		if (MNKCCMFCJHL != null)
		{
			MNKCCMFCJHL.OFCHJEBIIKP();
		}
	}
}
