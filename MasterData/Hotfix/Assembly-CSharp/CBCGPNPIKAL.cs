using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBCGPNPIKAL
{
	[CompilerGenerated]
	private sealed class FHIAAECMLAA
	{
		public Action<CBCGPNPIKAL> click;

		public CBCGPNPIKAL _003C_003E4__this;

		internal void JKKEDKJJHGN(GameObject o)
		{
			click?.Invoke(_003C_003E4__this);
		}

		public FHIAAECMLAA()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HGPCDFOHMOB
	{
		public Font font;

		public int fontSize;

		public Text textComp;
	}

	[CompilerGenerated]
	private sealed class FIKDLLHBOHI
	{
		public ulong uuid;

		internal void JFNGMAMEOGG(GameObject o)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43016u, uuid);
		}

		public FIKDLLHBOHI()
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

	private CKCFMAAMCKC FCCAIMEGIKH;

	private NJEDNGHNLKB LFMMCDDGJJO;

	private OBELMCGMMJB IOLNINABNNA;

	private LuaBindingNew CHBKKANCNCH;

	private JOHBJLDBAFE EEAOMFOBOPO;

	public const string CNDCPGGBKML = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor_S";

	public const string CEFAKJONKFK = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag_S";

	public const string BECHIKFJHMD = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet_S";

	private uint MMPHKFHONDK;

	private const float HKLBDIBAJOJ = 0.1f;

	private LongPressTriggerListener GMCAFEGMOPL;

	private LongPressTriggerListener NHCAMCFEJGK;

	private Action<int> AGDILJABELH;

	private ScrollRect DLNPNBLAMCG;

	private ulong ENGHOFNHBOA;

	private int PNKEOFDILMM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JIOAAAFGALC;

	private Text PNDCIAEAIHM;

	private Image BONHHDDAKGA;

	private RectTransform EBLDPAEAPAC;

	private Image JACADCHOLAN;

	private Image CFFOIOGHJHI;

	private RectTransform GCLAMIDCKEG;

	private Image CFLHIJBEADM;

	private Image BBPECDLDOGM;

	private Image CDGHDNJNILD;

	private RectTransform EAKMIDEBFMN;

	private GFButton GNKCLEGAMKL;

	private Button HLKMGIMCGGN;

	private RectTransform DMMMNMDIBKB;

	private Text NJGECOJIHKB;

	private RectTransform HABOABEPCHI;

	private Animator CBEHNDJCPHN;

	private Image FEDBMNCILAF;

	private RectTransform EIALGGBGIHH;

	private RectTransform OLGJAONEFDF;

	private RectTransform LEOIJPJJDKM;

	private RectTransform OMBPKDCNDKA;

	private Text KLGOFEGBKPO;

	private GFButton EFMIGAMDBOC;

	private Image FAICLJPBDIH;

	private RectTransform GOCCGKIDBLE;

	private Image JHNBBBMIOLM;

	private RectTransform JMDKPCJELNJ;

	private RectTransform ODGPDPEGHOJ;

	private ScrollListChild HACCCNOCALC;

	private RectTransform ILAFBMDBBHF;

	private GFButton EPKOFPGEABM;

	private Text DJOHGCCJIOK;

	private RectTransform JLGDKALFCCE;

	private RectTransform CIMDINNKPIN;

	private RectTransform DEGIMNBGMGM;

	private RectTransform HDNOCBKKKCH;

	private RectTransform BIADDINIJDP;

	private RectTransform BOEJPKGECMD;

	private RectTransform NJPGBJAHKII;

	private Image ILBBGOPIFED;

	private ScrollListChild KAOKICJIDJH;

	private RectTransform FJPJFPHCHBD;

	private RectTransform IOAENDIBLPP;

	public RectTransform MDJMBNDLPLG => BOEJPKGECMD.GetComponent<RectTransform>();

	public void LBCGLIEFOAL(bool KOFAKOLJGMD)
	{
		if (GNKCLEGAMKL == null)
		{
			return;
		}
		GNKCLEGAMKL.interactable = KOFAKOLJGMD;
		if (!KOFAKOLJGMD)
		{
			Graphic[] componentsInChildren = GNKCLEGAMKL.GetComponentsInChildren<Graphic>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].raycastTarget = false;
			}
		}
	}

	[CompilerGenerated]
	private void MJFAOJAKEPC(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL)
	{
		if (JLFCGFJLMGL > 0)
		{
			IFHGMKBGIEK(JLFCGFJLMGL);
		}
	}

	private void PIFMOIOJAIA(GameObject PJIBLJBPEAO = null)
	{
		if (FCCAIMEGIKH != null)
		{
			FCCAIMEGIKH?.CFHIPHDPNFF();
			return;
		}
		ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
		{
			NGIAFEBEBLH = IIOABMACGMK.transform,
			ICEEOKIEEPA = LFMMCDDGJJO
		});
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA, uint CCFNJIAIHMB, bool CLAJAFLEIKJ = true, bool EOONOMEMGFM = true, bool DCPGPOMFNNA = true)
	{
		CNMIIGPMJFL();
		LFMMCDDGJJO = new NJEDNGHNLKB
		{
			LPPNHNIELOA = KOKKEMABOMA,
			PLOJGEPEHHL = (int)CCFNJIAIHMB
		};
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById.NLCEOGLCJCH == 337 && dataById.FJOHFBDLKDH.Count > 0)
		{
			EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA((uint)dataById.FJOHFBDLKDH[0]);
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.DFDJADKKMKI(eJNIMGOPKGL?.NOAHFPNCGBI);
		}
		else if (dataById.NLCEOGLCJCH == 323)
		{
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.DFDJADKKMKI(MHJIIPMGNOD.POGBFONKPDI(dataById.IHCHOJFOAAJ));
		}
		else if (dataById.NLCEOGLCJCH == 60 || dataById.NLCEOGLCJCH == 335)
		{
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.DFDJADKKMKI(dataById.HJANMMINPGN);
		}
		else
		{
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.NKNPPPJIJLH(LFMMCDDGJJO.LPPNHNIELOA);
		}
		DCLHIBHKHKB.KJKHOEOBEPE(DCPGPOMFNNA);
		DCLHIBHKHKB.text = LBGANAHPLLD(JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM));
		JIOAAAFGALC.text = CCFNJIAIHMB.ToString();
		JACADCHOLAN.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Color_{dataById.IILPPJKCLIO}.png");
		JIOAAAFGALC.transform.parent.KJKHOEOBEPE(CLAJAFLEIKJ);
		GNKCLEGAMKL.enabled = EOONOMEMGFM;
	}

	public void BLIEONLPDPM(Action<CBCGPNPIKAL> IGPMOLLBNLE)
	{
		FHIAAECMLAA CS_0024_003C_003E8__locals4 = new FHIAAECMLAA();
		CS_0024_003C_003E8__locals4.click = IGPMOLLBNLE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals4.click?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public void EABCIINFCBH(JOHBJLDBAFE.INNEMLMMAOL ILNNHDBMNMF)
	{
		EEAOMFOBOPO.LPPAJJGAGKC(ILNNHDBMNMF);
	}

	public CBCGPNPIKAL(Transform IIHMKDNGOAA, CKCFMAAMCKC AMALJKFELFG)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = AMALJKFELFG;
		IOLNINABNNA = new OBELMCGMMJB(CBEHNDJCPHN, GNKCLEGAMKL);
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = PIFMOIOJAIA;
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onDown = EDJFACODOML;
		HLKMGIMCGGN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		EEAOMFOBOPO = new JOHBJLDBAFE(HLKMGIMCGGN.transform);
	}

	public void EINNHECKMFM(string EFBNCCHMFCE)
	{
		GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: true);
		PNDCIAEAIHM.text = EFBNCCHMFCE;
		ODFDKJIGHJK("TextTip");
	}

	public void OEONKKKHGHF(Action<int> EGHIPCOPFHA, ScrollRect DGDEAALIDFK)
	{
		AGDILJABELH = EGHIPCOPFHA;
		if (DGDEAALIDFK != null)
		{
			DLNPNBLAMCG = DGDEAALIDFK;
		}
		if (GNKCLEGAMKL == null)
		{
			return;
		}
		if (EGHIPCOPFHA == null)
		{
			GMCAFEGMOPL?.GIEADHDPGBM(null);
			return;
		}
		if (GMCAFEGMOPL == null)
		{
			GMCAFEGMOPL = LongPressTriggerListener.FEFCMDCNIAL(GNKCLEGAMKL.gameObject, 0.05f, JMFAECPCKND: true, DLNPNBLAMCG);
			GMCAFEGMOPL.interval = 0.1f;
			GMCAFEGMOPL.GIEADHDPGBM((GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL) =>
			{
				if (AGDILJABELH != null && JLFCGFJLMGL > 0)
				{
					AGDILJABELH(JLFCGFJLMGL);
				}
			});
			GMCAFEGMOPL.longPressStart = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
			{
				//IL_0007: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			};
			GMCAFEGMOPL.longPressEnd = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
			{
				//IL_0007: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			};
		}
		else
		{
			LongPressTriggerListener.FEFCMDCNIAL(GNKCLEGAMKL.gameObject, 0.05f, JMFAECPCKND: true, DLNPNBLAMCG);
		}
		if (NHCAMCFEJGK != null)
		{
			LongPressTriggerListener.FEFCMDCNIAL(EFMIGAMDBOC.gameObject, 0.05f, JMFAECPCKND: true, DLNPNBLAMCG);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JFALDEAHOEE(bool ECACABAAFDJ)
	{
		OMBPKDCNDKA.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void FMNBFHLIIHD()
	{
		GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void EMJDMIBLKHF(bool FMDHHEJLPML)
	{
		DCLHIBHKHKB.KJKHOEOBEPE(FMDHHEJLPML);
	}

	public void NHLDJLPAAAP(bool HKFCBABODJJ)
	{
		FEDBMNCILAF.KJKHOEOBEPE(HKFCBABODJJ);
	}

	public void LPELOGAODCC(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			LFMMCDDGJJO = OIAPNLFMIFI;
		}
	}

	public void FDKFEGKFBEO()
	{
		IOLNINABNNA?.OKLKJLAPMGP();
	}

	public void EMEKLHGJJBL(bool JMIBAFKJDJF)
	{
		DEGIMNBGMGM.gameObject.JMHGAPHAOEO(JMIBAFKJDJF);
	}

	public void CNMIIGPMJFL()
	{
		DMMMNMDIBKB.KJKHOEOBEPE(JLDANEKNAAH: false);
		HABOABEPCHI.KJKHOEOBEPE(JLDANEKNAAH: false);
		EIALGGBGIHH.KJKHOEOBEPE(JLDANEKNAAH: false);
		OLGJAONEFDF.KJKHOEOBEPE(JLDANEKNAAH: false);
		CIMDINNKPIN.KJKHOEOBEPE(JLDANEKNAAH: false);
		JIOAAAFGALC.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		LEOIJPJJDKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		OMBPKDCNDKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		ILAFBMDBBHF.KJKHOEOBEPE(JLDANEKNAAH: false);
		JMDKPCJELNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		NJPGBJAHKII.KJKHOEOBEPE(JLDANEKNAAH: false);
		HACCCNOCALC.KJKHOEOBEPE(JLDANEKNAAH: false);
		CHBKKANCNCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		FJPJFPHCHBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		IOAENDIBLPP.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void CBGKMOEDFBM(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void FCHMONJOOKD(bool FMDHHEJLPML)
	{
		JIOAAAFGALC.transform.parent.KJKHOEOBEPE(FMDHHEJLPML);
	}

	public void OBODFFBDIKO(bool ECACABAAFDJ)
	{
		LEOIJPJJDKM.KJKHOEOBEPE(ECACABAAFDJ);
	}

	private void ODFDKJIGHJK(string MGECHKNIMJO)
	{
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.CIAEDPEJOJI(MGECHKNIMJO);
		}
		else
		{
			CBEHNDJCPHN.SetTrigger(MGECHKNIMJO);
		}
	}

	private void HIBECMPEODI()
	{
		if (EFMIGAMDBOC == null || NHCAMCFEJGK != null)
		{
			return;
		}
		NHCAMCFEJGK = LongPressTriggerListener.FEFCMDCNIAL(EFMIGAMDBOC.gameObject, 0.05f, JMFAECPCKND: true, DLNPNBLAMCG);
		NHCAMCFEJGK.interval = 0.1f;
		NHCAMCFEJGK.GIEADHDPGBM((GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL) =>
		{
			if (JLFCGFJLMGL > 0)
			{
				IFHGMKBGIEK(JLFCGFJLMGL);
			}
		});
		NHCAMCFEJGK.longPressStart = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
		{
			//IL_0007: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		};
		NHCAMCFEJGK.longPressEnd = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
		{
			//IL_0007: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		};
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void KMDLNJFDCOM(bool FMDHHEJLPML)
	{
		OLGJAONEFDF.KJKHOEOBEPE(FMDHHEJLPML);
	}

	[CompilerGenerated]
	private void EIPFOIMLNFG(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static bool PIDJLFHDGAP(uint PNNMKIICJPD)
	{
		foreach (uint item in Singleton<LOFJLNJOJHC>.Instance.IMKHPKFEGOH())
		{
			GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(item);
			if (gDHAKPPDOJN != null)
			{
				NJEDNGHNLKB nJEDNGHNLKB = gDHAKPPDOJN.OKPIFHHGFAN;
				uint num = ((nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0) ? nJEDNGHNLKB.LPPNHNIELOA : gDHAKPPDOJN.PHLPGAHHLCH);
				if (num != 0 && num == PNNMKIICJPD)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void DBDLCGDAKBL(ulong EBPECFDFKJL, uint CCFNJIAIHMB)
	{
		ENGHOFNHBOA = EBPECFDFKJL;
		PNKEOFDILMM = (int)CCFNJIAIHMB;
		KLGOFEGBKPO.text = CCFNJIAIHMB.ToString();
		MHCKECCEIAH.DCCGIKDBLPO(EFMIGAMDBOC).onClick = (GameObject BPHHALPPCME) =>
		{
			IFHGMKBGIEK(1);
		};
		HIBECMPEODI();
	}

	private void GAMPENOGNON()
	{
		bool jLDANEKNAAH = false;
		if (FCCAIMEGIKH != null && FCCAIMEGIKH.KMGKMBGJOCK == HJIDLMLOJGF.Bag && LFMMCDDGJJO != null && LFMMCDDGJJO.MEGFONCMLPG != 0L)
		{
			OIJFLKHENML oIJFLKHENML = LFMMCDDGJJO.DGCLFFFHGPI();
			if (oIJFLKHENML != null && oIJFLKHENML.NLCEOGLCJCH == 307 && PIDJLFHDGAP(LFMMCDDGJJO.LPPNHNIELOA))
			{
				ILBBGOPIFED.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_Ammo"));
				jLDANEKNAAH = true;
			}
			else if (Singleton<MHJIIPMGNOD>.Instance.FPGCLNKFNBB.Contains(LFMMCDDGJJO.LPPNHNIELOA))
			{
				ILBBGOPIFED.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_QuickSlot"));
				jLDANEKNAAH = true;
			}
		}
		NJPGBJAHKII.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA, string AJEJINBKBFE, int JFDBEBMJNEE = 0)
	{
		PKBKGFGNFBL(new NJEDNGHNLKB
		{
			LPPNHNIELOA = KOKKEMABOMA,
			PLOJGEPEHHL = 0
		}, JFDBEBMJNEE);
		JIOAAAFGALC.text = AJEJINBKBFE;
	}

	public void PKELJABEICJ(bool FMDHHEJLPML)
	{
		EAKMIDEBFMN.KJKHOEOBEPE(FMDHHEJLPML);
	}

	[CompilerGenerated]
	private void LGBNMMHEOIA(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL)
	{
		if (AGDILJABELH != null && JLFCGFJLMGL > 0)
		{
			AGDILJABELH(JLFCGFJLMGL);
		}
	}

	public void FJMNGEOGJKF(bool CEBFNMDHFAA)
	{
		JLGDKALFCCE.KJKHOEOBEPE(CEBFNMDHFAA);
	}

	public void PJIAKKIJLAK(uint AJLCFLBNAMA, bool GNBHCCKEFNG)
	{
		JMDKPCJELNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		switch (AJLCFLBNAMA)
		{
		case 1u:
			JHNBBBMIOLM.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet_S"));
			break;
		case 2u:
			JHNBBBMIOLM.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor_S"));
			break;
		case 3u:
			JHNBBBMIOLM.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag_S"));
			break;
		}
		if (ColorUtility.TryParseHtmlString(GNBHCCKEFNG ? "#f3f87a" : "#6b6e73", out var color))
		{
			JHNBBBMIOLM.color = color;
		}
	}

	public void OFOKDNLNGGM(bool AGCEGPFDELB)
	{
		CIMDINNKPIN.KJKHOEOBEPE(AGCEGPFDELB);
	}

	public void LIECKMJFODD(bool JMIBAFKJDJF)
	{
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(JMIBAFKJDJF);
	}

	public void PKBKGFGNFBL(NJEDNGHNLKB FEGHKMHMHPE, int JFDBEBMJNEE = 0, bool AKCGDMPJNAA = false)
	{
		CNMIIGPMJFL();
		LFMMCDDGJJO = FEGHKMHMHPE;
		OIJFLKHENML oIJFLKHENML = LFMMCDDGJJO.DGCLFFFHGPI();
		if (oIJFLKHENML == null)
		{
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(LFMMCDDGJJO.LPPNHNIELOA);
		if (dataById == null)
		{
			return;
		}
		KAOKICJIDJH.PNIJEOPHBEE();
		CHBKKANCNCH = KAOKICJIDJH.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		CHBKKANCNCH.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(dataById.HJANMMINPGN));
		if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.HJANMMINPGN))
		{
			CHBKKANCNCH.GMBACJEEACH<Image>("mImg_ImgIcon").NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(dataById.HJANMMINPGN));
		}
		if (oIJFLKHENML.NLCEOGLCJCH == 337 && oIJFLKHENML.FJOHFBDLKDH.Count > 0)
		{
			EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA((uint)oIJFLKHENML.FJOHFBDLKDH[0]);
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.DFDJADKKMKI(eJNIMGOPKGL?.NOAHFPNCGBI);
		}
		else if (oIJFLKHENML.NLCEOGLCJCH == 323)
		{
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.DFDJADKKMKI(MHJIIPMGNOD.POGBFONKPDI(oIJFLKHENML.IHCHOJFOAAJ));
		}
		else if (oIJFLKHENML.NLCEOGLCJCH == 60 || oIJFLKHENML.NLCEOGLCJCH == 335)
		{
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.DFDJADKKMKI(oIJFLKHENML.HJANMMINPGN);
		}
		else
		{
			GCLAMIDCKEG.GetComponent<Image>().sprite = APCFNMEIDEM.NKNPPPJIJLH(LFMMCDDGJJO.LPPNHNIELOA);
		}
		if (FCCAIMEGIKH != null && (FCCAIMEGIKH.KMGKMBGJOCK == HJIDLMLOJGF.WeaponMod || FCCAIMEGIKH.KMGKMBGJOCK == HJIDLMLOJGF.ExclusiveWeapon))
		{
			DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			DCLHIBHKHKB.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		DCLHIBHKHKB.text = LBGANAHPLLD(JPKBLHJDOAI.MEKONCAOKFG(oIJFLKHENML.LOFOELMBDBM));
		if (AKCGDMPJNAA)
		{
			float num = (float)((FEGHKMHMHPE.PLOJGEPEHHL <= 0) ? 1 : FEGHKMHMHPE.PLOJGEPEHHL) * MHJIIPMGNOD.IFDPJFFBKMO(FEGHKMHMHPE, "ui item view");
			string text = num / 1000f + "kg";
			if ((float)LKPKEOCIFAI.PBKDJDIEMAG.HBAJGDMDGKL <= num)
			{
				text = "<color=#FF5E41>" + text + "</color>";
			}
			JIOAAAFGALC.transform.parent.KJKHOEOBEPE(num > 0f);
			JIOAAAFGALC.text = text;
		}
		else
		{
			JIOAAAFGALC.text = LFMMCDDGJJO.PLOJGEPEHHL.ToString();
			GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.NLCEOGLCJCH);
			JIOAAAFGALC.transform.parent.KJKHOEOBEPE(dataById2.HIOLAOAHEHF != 0);
		}
		JACADCHOLAN.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Color_{oIJFLKHENML.IILPPJKCLIO}.png");
		if (dataById.GFEEDLACBNG != 0)
		{
			EIALGGBGIHH.KJKHOEOBEPE(!AKCGDMPJNAA);
			int num2 = LFMMCDDGJJO.JDCCMEEPBMJ();
			int num3 = LFMMCDDGJJO.JIJPHBCMPGO();
			CDGHDNJNILD.fillAmount = (float)num2 / (float)dataById.GFEEDLACBNG;
			BBPECDLDOGM.fillAmount = (float)num3 / (float)dataById.GFEEDLACBNG;
			int num4 = (int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG);
			FJPJFPHCHBD.KJKHOEOBEPE(num4 <= 0 && num3 > 0);
		}
		if (oIJFLKHENML.NLCEOGLCJCH == 305 && FEGHKMHMHPE.NMKNFHAPBBA != null)
		{
			bool gNBHCCKEFNG = FEGHKMHMHPE.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && FEGHKMHMHPE.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0;
			KNAOGKHFFAI dataById3 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(FEGHKMHMHPE.LPPNHNIELOA);
			HNIMGGOKOGD dataById4 = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(dataById3.NLCEOGLCJCH);
			if (dataById4 == null || !dataById4.BHMNLFMPAIH)
			{
				return;
			}
			PJIAKKIJLAK(dataById3.NLCEOGLCJCH, gNBHCCKEFNG);
		}
		GAMPENOGNON();
	}

	public void LCGEKGGGEPP(bool DNICENLELLB)
	{
		HABOABEPCHI.KJKHOEOBEPE(DNICENLELLB);
	}

	public void FAIHMCOLDLO(bool ECACABAAFDJ)
	{
		ILAFBMDBBHF.KJKHOEOBEPE(ECACABAAFDJ);
	}

	private string LBGANAHPLLD(string EFBNCCHMFCE)
	{
		HGPCDFOHMOB hGPCDFOHMOB = default;
		hGPCDFOHMOB.textComp = DCLHIBHKHKB;
		hGPCDFOHMOB.font = hGPCDFOHMOB.textComp.font;
		hGPCDFOHMOB.fontSize = hGPCDFOHMOB.textComp.fontSize;
		float minWidth = hGPCDFOHMOB.textComp.GetComponent<LayoutElement>().minWidth;
		if (BCCCEHFMPBK(EFBNCCHMFCE, ref hGPCDFOHMOB) <= minWidth)
		{
			return EFBNCCHMFCE;
		}
		float num = BCCCEHFMPBK("...", ref hGPCDFOHMOB);
		int num2 = 0;
		int num3 = EFBNCCHMFCE.Length;
		int num4 = 0;
		while (num2 <= num3)
		{
			int num5 = (num2 + num3) / 2;
			if (BCCCEHFMPBK(EFBNCCHMFCE.Substring(0, num5), ref hGPCDFOHMOB) + num <= minWidth)
			{
				num4 = num5;
				num2 = num5 + 1;
			}
			else
			{
				num3 = num5 - 1;
			}
		}
		if (num4 > 0)
		{
			return EFBNCCHMFCE.Substring(0, num4) + "...";
		}
		return "...";
	}

	[CompilerGenerated]
	private void BAGNDNCIBNH(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public CBCGPNPIKAL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = null;
		MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = PIFMOIOJAIA;
	}

	public void NEKENOLFAJM(bool INKLLJLDMCA)
	{
		BIADDINIJDP.KJKHOEOBEPE(INKLLJLDMCA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JIOAAAFGALC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StackAndUse");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		BONHHDDAKGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Find");
		EBLDPAEAPAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Find");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		CFFOIOGHJHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RankBg");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_Icon");
		CFLHIJBEADM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxDurability ");
		BBPECDLDOGM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowMaxDurability ");
		CDGHDNJNILD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowDurability ");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		GNKCLEGAMKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
		DMMMNMDIBKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNumBottom");
		NJGECOJIHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBottom");
		HABOABEPCHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelMultiple");
		CBEHNDJCPHN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESComItem");
		FEDBMNCILAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgSel");
		EIALGGBGIHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Condition");
		OLGJAONEFDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RepairIcon");
		LEOIJPJJDKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNotForSale");
		OMBPKDCNDKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReduce");
		KLGOFEGBKPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinusNum");
		EFMIGAMDBOC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Minus");
		FAICLJPBDIH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FindingQualityBg");
		GOCCGKIDBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTips");
		JHNBBBMIOLM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconPlugin");
		JMDKPCJELNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconPlugin");
		ODGPDPEGHOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PluginDisable");
		HACCCNOCALC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpExtraNum");
		ILAFBMDBBHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCross");
		EPKOFPGEABM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cross");
		DJOHGCCJIOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CrossNum");
		JLGDKALFCCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Check");
		CIMDINNKPIN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ban");
		DEGIMNBGMGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardEffect");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		BOEJPKGECMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cast");
		NJPGBJAHKII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconTips");
		ILBBGOPIFED = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconType");
		KAOKICJIDJH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SmallIcon");
		FJPJFPHCHBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBroken");
		IOAENDIBLPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EquipChoose");
	}

	public void LIFGEAPPCNK(bool FMDHHEJLPML)
	{
		if (GNKCLEGAMKL != null)
		{
			GNKCLEGAMKL.interactable = FMDHHEJLPML;
		}
	}

	public void LCFBNKGAHMC()
	{
		ODFDKJIGHJK("PositionTip");
	}

	public void FLKENGBFFPI(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(OIAPNLFMIFI.LPPNHNIELOA);
		if (oIJFLKHENML == null || oIJFLKHENML.NLCEOGLCJCH != 305)
		{
			return;
		}
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById != null)
		{
			HNIMGGOKOGD dataById2 = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(dataById.NLCEOGLCJCH);
			if (dataById2 != null && dataById2.BHMNLFMPAIH)
			{
				bool gNBHCCKEFNG = OIAPNLFMIFI.NMKNFHAPBBA != null && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && OIAPNLFMIFI.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0;
				PJIAKKIJLAK(dataById.NLCEOGLCJCH, gNBHCCKEFNG);
			}
		}
	}

	public void FBLAPOADHKD(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			PKBKGFGNFBL(OIAPNLFMIFI);
			JIOAAAFGALC.KJKHOEOBEPE(JLDANEKNAAH: false);
			DMMMNMDIBKB.KJKHOEOBEPE(JLDANEKNAAH: true);
			int num = Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(OIAPNLFMIFI.LPPNHNIELOA);
			if (num < OIAPNLFMIFI.PLOJGEPEHHL)
			{
				NJGECOJIHKB.text = $"<color=#FF6637>{num}</color>/{OIAPNLFMIFI.PLOJGEPEHHL}";
			}
			else
			{
				NJGECOJIHKB.text = $"{num}/{OIAPNLFMIFI.PLOJGEPEHHL}";
			}
			EIALGGBGIHH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private void BOPIPMNBJHP(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void OGNEDGOGBLG(int DOLLMPLBIIJ)
	{
		HACCCNOCALC.PNIJEOPHBEE();
		HACCCNOCALC.KJKHOEOBEPE(JLDANEKNAAH: true);
		HACCCNOCALC.JBJILGPFMHJ().GetComponentInChildren<Text>().text = $"x{DOLLMPLBIIJ}";
	}

	public void PMIBPHFKOAG(bool FMDHHEJLPML)
	{
		GNKCLEGAMKL.enabled = FMDHHEJLPML;
	}

	public void JFFBBEFLGKE(ulong EBPECFDFKJL, uint CCFNJIAIHMB)
	{
		FIKDLLHBOHI CS_0024_003C_003E8__locals2 = new FIKDLLHBOHI();
		CS_0024_003C_003E8__locals2.uuid = EBPECFDFKJL;
		DJOHGCCJIOK.text = CCFNJIAIHMB.ToString();
		MHCKECCEIAH.DCCGIKDBLPO(EPKOFPGEABM).onClick = (GameObject o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43016u, CS_0024_003C_003E8__locals2.uuid);
		};
	}

	public void BPICAOAPCKP(bool IDJOLHPECMD)
	{
		IOAENDIBLPP.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private static void LLCDHMOIPFI(LongPressTriggerListener AFIOFNKKECK)
	{
		if (!(AFIOFNKKECK == null))
		{
			AFIOFNKKECK.FNPHJKMHNCC(1);
			AFIOFNKKECK.FODNHJGGLHD(0);
			AFIOFNKKECK.ECLJHLHHIEH(3);
			AFIOFNKKECK.IGLNLOMBIAG(1);
			AFIOFNKKECK.interval = 0.1f;
			AFIOFNKKECK.PDGKNKGNPGI(-1f * (float)LKPKEOCIFAI.EKOLJCJLCJM.MCNDLFKJMGI / 1000f);
			AFIOFNKKECK.KILIFFFKLCM(1f * (float)LKPKEOCIFAI.EKOLJCJLCJM.FJJEPJCBDHE / 1000f);
		}
	}

	[CompilerGenerated]
	internal static float BCCCEHFMPBK(string EFAOABPGIJN, ref HGPCDFOHMOB P_1)
	{
		P_1.font.RequestCharactersInTexture(EFAOABPGIJN, P_1.fontSize, P_1.textComp.fontStyle);
		float num = 0f;
		for (int i = 0; i < EFAOABPGIJN.Length; i++)
		{
			char ch = EFAOABPGIJN.get_Chars(i);
			if (P_1.font.GetCharacterInfo(ch, out var info, P_1.fontSize))
			{
				num += (float)info.advance;
			}
		}
		return num;
	}

	private void IFHGMKBGIEK(int LNMBPJHDCHD)
	{
		if (PNKEOFDILMM > 0 && LNMBPJHDCHD > 0)
		{
			if (LNMBPJHDCHD > PNKEOFDILMM)
			{
				LNMBPJHDCHD = PNKEOFDILMM;
			}
			PNKEOFDILMM -= LNMBPJHDCHD;
			KLGOFEGBKPO.text = PNKEOFDILMM.ToString();
			Singleton<MessageSystemEx>.Instance.SendMessage(43011u, (uint)PNKEOFDILMM, ENGHOFNHBOA);
		}
	}

	[CompilerGenerated]
	private void CKMHFIOACAL(GameObject BPHHALPPCME)
	{
		IFHGMKBGIEK(1);
	}

	private void EDJFACODOML(GameObject PJIBLJBPEAO)
	{
		if (!Input.GetMouseButtonDown(1))
		{
			FCCAIMEGIKH?.EDJFACODOML();
		}
	}
}
