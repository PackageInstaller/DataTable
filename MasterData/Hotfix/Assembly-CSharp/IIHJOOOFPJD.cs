using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIHJOOOFPJD
{
	public enum FDODPNKJOIB
	{
		Repair = 1,
		ShopBuy,
		ShopSell,
		Decompose,
		Handbook,
		AdvanceGun
	}

	public class DNPAJFIGKFA
	{
		public bool MEDEAFFOECL;

		public uint LBDGPDDJFGL;

		public DDLLACOCJJM DLPNOHGPCCJ;

		public bool MDGMOALONOI;

		public DNPAJFIGKFA()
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

	private BJAGCONLNCK DPIHLKPJEIH;

	private NJEDNGHNLKB OOCMDBHKBND;

	private OIJFLKHENML ICKHEEIMJOB;

	private CMEANPILAEG MLFJFJEIPOB;

	private FDODPNKJOIB GDKMOCDCIAP;

	private DNPAJFIGKFA IBOGKECBFEI;

	private BHGIMBHPBOA AFIJLFEJIAP;

	private const float LCKINCGKIDL = 0.1f;

	private LongPressTriggerListener LMGBOAOABLC;

	private LongPressTriggerListener NDPHNJDBPMP;

	private int LIGGKHDBGMC = 1;

	private int FLAMBEFOMNL = 1;

	private const int ADFMOPOOKID = 9701052;

	private int BHOBIEOJDKD = -1;

	private bool DHELDLMJGMM;

	public Transform IIOABMACGMK;

	protected LuaBindingNew EBPOFLJGDIC;

	private RectTransform EPMPLPGCNAN;

	private RectTransform NBDJEHCKODH;

	private Image MFKJAPBBBAB;

	private Text DCLHIBHKHKB;

	private RectTransform EECDCFHJGBL;

	private Image PIHHNALLFAB;

	private RectTransform ODDAPEMABAE;

	private Text ALECGJNLLNK;

	private Text ABPELBDGDDL;

	internal RectTransform PKCJLBGCDBL;

	private Text KEPHFHDLNDA;

	private Image EFHBKKGAFDC;

	private Text HBGAPCPDMFL;

	private Text GOJBLMOHKBP;

	private Image IJJJCOGMPEA;

	private RectTransform NLFMHDOKNOG;

	private RectTransform AJCDCKOANLC;

	private RectTransform KOLFLPOJMIH;

	private Text NFIEKPCDONA;

	private Text CHKADGJKMBK;

	private Text MCKDIJJNMLD;

	private RectTransform BODGOBICPLG;

	private ScrollListChild BGFDFCDNCGE;

	private RectTransform BDFGFAMANKM;

	private Text HODPGOKHEJJ;

	private RectTransform MCICLFHJKAB;

	private RectTransform AALCHJBCAHJ;

	private RectTransform JHMEMMPPDIE;

	private RectTransform BPEMIEDLOEJ;

	private Slider GAPNPECPLII;

	private Text DLGLAOOAIBM;

	private Text AMOFIPNKKNF;

	private Text PGHONJJMFKJ;

	private GFButton JGLDGOENOIA;

	private GFButton OFMNLDINABB;

	private GFButton LPMJFFNJCBL;

	private GFButton PHKMNJLAKKB;

	private ScrollRect ODDKEKFADEO;

	private RectTransform HOAOJJNJNDA;

	private Text EJCLMNOILOE;

	private RectTransform PGEEONNPINH;

	private RectTransform BIADDINIJDP;

	private Text PNMKMEOGFPN;

	private RectTransform GMLKJANBCCM;

	private RectTransform JEPNMGAFHOF;

	private RectTransform IPEOHNBAJBC;

	private RectTransform BOKJIDJEBHI;

	private RectTransform DFHDKABFOHA;

	private Text EDOMECOKKCM;

	private RectTransform FJJGLDDJNEC;

	private TextImgColorList IGLEDGNJFOF;

	private Text FAPGGIHJBKI;

	private GFButton HIAHNBOAPKD;

	private TextImgColorList IGPCKEDFLEL;

	private Image NOMPGFAIBHJ;

	private Image HLFPKEDGPNN;

	private RectTransform MELKGOIMPBC;

	private RectTransform KGFMMAPGOCB;

	private Text PIEBMALNKGH;

	private Text OIAHGOEILED;

	private void OJCLNEBKGGM()
	{
		bool flag = ICKHEEIMJOB.PAPJDGEPNMB == 337;
		bool flag2 = ICKHEEIMJOB.PAPJDGEPNMB == 323;
		if (!flag && !flag2)
		{
			DFHDKABFOHA.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GMLKJANBCCM.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		uint num = ((OOCMDBHKBND.PEHCALJNMGF != null) ? OOCMDBHKBND.PEHCALJNMGF.CBLHHMLLKCE : 0u);
		DFHDKABFOHA.EJIOKCJNFOL(JMIBAFKJDJF: true);
		if (EDOMECOKKCM != null)
		{
			EDOMECOKKCM.text = "Lv." + num;
		}
		if (!flag)
		{
			GMLKJANBCCM.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		uint num2 = MHJIIPMGNOD.JADHHAAOBLP(OOCMDBHKBND.LPPNHNIELOA);
		GMLKJANBCCM.EJIOKCJNFOL(JMIBAFKJDJF: true);
		JEPNMGAFHOF.KJKHOEOBEPE(num2 >= 1);
		IPEOHNBAJBC.KJKHOEOBEPE(num2 >= 2);
		BOKJIDJEBHI.KJKHOEOBEPE(num2 >= 3);
	}

	public void PKBKGFGNFBL(NJEDNGHNLKB OIAPNLFMIFI, FDODPNKJOIB GDKMOCDCIAP, DNPAJFIGKFA BLBAOLKJKLI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById != null)
		{
			OOCMDBHKBND = OIAPNLFMIFI;
			ICKHEEIMJOB = dataById;
			MLFJFJEIPOB = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
			if (MLFJFJEIPOB != null)
			{
				this.GDKMOCDCIAP = GDKMOCDCIAP;
				IBOGKECBFEI = BLBAOLKJKLI;
				OKGFKDCOEJM();
				LMDFIAMIGBM();
				DPIHLKPJEIH.LLKKLGIOMMI(OIAPNLFMIFI, GDKMOCDCIAP, BLBAOLKJKLI, this);
				ANCJLCLJOFA();
			}
		}
	}

	public void LKOLLIOIEBI()
	{
		DPKABIAPHAD();
	}

	[CompilerGenerated]
	private unsafe void OHNLFNBGAEM(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + -1 != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void LMDFIAMIGBM()
	{
		if (OOCMDBHKBND == null || ICKHEEIMJOB == null || MLFJFJEIPOB == null)
		{
			return;
		}
		MFKJAPBBBAB.color = APCFNMEIDEM.DIEPFFBDJAJ(ICKHEEIMJOB.LLHOLOLDGHL);
		IJJJCOGMPEA.color = APCFNMEIDEM.DIEPFFBDJAJ(ICKHEEIMJOB.LLHOLOLDGHL);
		bool flag = GDKMOCDCIAP == FDODPNKJOIB.Repair && Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(OOCMDBHKBND.LPPNHNIELOA);
		NOMPGFAIBHJ.KJKHOEOBEPE(flag);
		MFKJAPBBBAB.KJKHOEOBEPE(!flag);
		MELKGOIMPBC.KJKHOEOBEPE(flag);
		if (ICKHEEIMJOB.PAPJDGEPNMB == 337 || ICKHEEIMJOB.PAPJDGEPNMB == 323)
		{
			PIHHNALLFAB.EJIOKCJNFOL(JMIBAFKJDJF: true);
			PIHHNALLFAB.sprite = APCFNMEIDEM.OMHIIHAEJCI(AFIJLFEJIAP.POGBFONKPDI(OOCMDBHKBND.LPPNHNIELOA));
		}
		else
		{
			EFHBKKGAFDC.EJIOKCJNFOL(JMIBAFKJDJF: true);
			EFHBKKGAFDC.sprite = APCFNMEIDEM.NKNPPPJIJLH(ICKHEEIMJOB.IHCHOJFOAAJ);
		}
		DCLHIBHKHKB.text = ICKHEEIMJOB.MOLMKCBPIAH.EFBNCCHMFCE;
		OJCLNEBKGGM();
		HHHBPLEDNHA();
		JDEJPKFDPIG();
		if (MLFJFJEIPOB.OIHOGHDOJED == 0)
		{
			PGEEONNPINH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			KEPHFHDLNDA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		else
		{
			PGEEONNPINH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			KEPHFHDLNDA.EJIOKCJNFOL(JMIBAFKJDJF: true);
			int num = (int)MLFJFJEIPOB.OIHOGHDOJED;
			if (OOCMDBHKBND.NMKNFHAPBBA != null && OOCMDBHKBND.NMKNFHAPBBA.PNJDHEGNJDL.Count > 0 && OOCMDBHKBND.NMKNFHAPBBA.PNJDHEGNJDL[0] != 0)
			{
				CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OOCMDBHKBND.NMKNFHAPBBA.PNJDHEGNJDL[0]);
				if (dataById != null)
				{
					num += (int)dataById.OIHOGHDOJED;
				}
			}
			KEPHFHDLNDA.text = ((float)num / 1000f).ToString();
		}
		DPIHLKPJEIH.BALPIFAECBK.text = ICKHEEIMJOB.BDMPMGPJDOH.EFBNCCHMFCE;
		if (GDKMOCDCIAP == FDODPNKJOIB.ShopBuy)
		{
			uint num2 = ((IBOGKECBFEI != null) ? IBOGKECBFEI.LBDGPDDJFGL : 0u);
			EFIPACGJHDK dataById2 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(num2);
			if (dataById2 != null)
			{
				if (dataById2.CBGNFEICFLJ.OMLJOLDNBOE != null && dataById2.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
				{
					NLFMHDOKNOG.EJIOKCJNFOL(JMIBAFKJDJF: true);
					MCKDIJJNMLD.text = HOMJKCMHFCE.OEFJKLGKDEC(2010038, $"-{dataById2.DBLDLMFPJNG / 10}%");
				}
				if (dataById2.FIPMIFJAMLE == 2)
				{
					EJCLMNOILOE.text = HOMJKCMHFCE.OEFJKLGKDEC(2010046);
					HOAOJJNJNDA.EJIOKCJNFOL(JMIBAFKJDJF: true);
				}
				if (IBOGKECBFEI.DLPNOHGPCCJ != DDLLACOCJJM.DarkovStoreBlackmarket)
				{
					long num3 = AFIJLFEJIAP.JCJGBCIJCKJ(num2);
					if (num3 != 0L)
					{
						CHKADGJKMBK.text = HOMJKCMHFCE.OEFJKLGKDEC(2010010, NJLJGIPKOMP.OMJAEGCHDKI(num3));
					}
					AJCDCKOANLC.EJIOKCJNFOL(num3 != 0);
				}
				if (dataById2.GCFEBDFEHCD != 0)
				{
					OIAHGOEILED.EJIOKCJNFOL(JMIBAFKJDJF: true);
					OIAHGOEILED.text = HOMJKCMHFCE.OEFJKLGKDEC(2010063, dataById2.GCFEBDFEHCD);
				}
			}
		}
		if (GDKMOCDCIAP == FDODPNKJOIB.ShopSell && (MLFJFJEIPOB.GJFCJGGJDFM > 1 || (MLFJFJEIPOB.GFEEDLACBNG != 0 && OOCMDBHKBND.JDCCMEEPBMJ() < MLFJFJEIPOB.GFEEDLACBNG)))
		{
			KOLFLPOJMIH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			NFIEKPCDONA.text = HOMJKCMHFCE.OEFJKLGKDEC(2010025);
		}
		if (GDKMOCDCIAP == FDODPNKJOIB.ShopSell)
		{
			ODDAPEMABAE.EJIOKCJNFOL(JMIBAFKJDJF: true);
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(2010005, OOCMDBHKBND.PLOJGEPEHHL);
		}
		else if (GDKMOCDCIAP == FDODPNKJOIB.ShopBuy)
		{
			uint num4 = ((IBOGKECBFEI != null) ? IBOGKECBFEI.LBDGPDDJFGL : 0u);
			EFIPACGJHDK dataById3 = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(num4);
			if (dataById3 != null && dataById3.JEOOIECEMAO != 0)
			{
				ODDAPEMABAE.EJIOKCJNFOL(JMIBAFKJDJF: true);
				uint num5 = AFIJLFEJIAP.KCCCAGHJKEK(num4);
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(2010005, dataById3.JEOOIECEMAO - num5);
			}
			if (!LKPKEOCIFAI.PBKDJDIEMAG.BBOELDJJLID.Contains((uint)ICKHEEIMJOB.PAPJDGEPNMB))
			{
				KGFMMAPGOCB.EJIOKCJNFOL(JMIBAFKJDJF: true);
				int num6 = AFIJLFEJIAP.LEMMOOEPCDK(OOCMDBHKBND.LPPNHNIELOA);
				PIEBMALNKGH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2027019) + " : {0}", num6);
			}
		}
	}

	public void KIAHKHEHJMG(FDODPNKJOIB MDEDOKMPNEO)
	{
		EPMPLPGCNAN.EJIOKCJNFOL(JMIBAFKJDJF: true);
		NBDJEHCKODH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		HBGAPCPDMFL.EJIOKCJNFOL(JMIBAFKJDJF: false);
		GOJBLMOHKBP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		switch (MDEDOKMPNEO)
		{
		case FDODPNKJOIB.ShopBuy:
		case FDODPNKJOIB.ShopSell:
		case FDODPNKJOIB.Decompose:
			GOJBLMOHKBP.EJIOKCJNFOL(JMIBAFKJDJF: true);
			break;
		case FDODPNKJOIB.Repair:
			HBGAPCPDMFL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			break;
		}
	}

	[CompilerGenerated]
	private void NMOOGNKJPID(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL)
	{
		if (LIGGKHDBGMC > 1)
		{
			MKNOLMMLKGK(-JLFCGFJLMGL);
		}
	}

	private void KBJONCIHKFM(float IMBDBDFDNLH)
	{
		if (OOCMDBHKBND != null)
		{
			LIGGKHDBGMC = Mathf.Clamp(Mathf.RoundToInt(IMBDBDFDNLH), 1, FLAMBEFOMNL);
			ALJDMAGGCIL(LIGGKHDBGMC);
		}
	}

	private void NMNABFIPNKC(EFIPACGJHDK HLCGDJBKPIK)
	{
		BPEMIEDLOEJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		AALCHJBCAHJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		JHMEMMPPDIE.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BIADDINIJDP.EJIOKCJNFOL(JMIBAFKJDJF: true);
		PNMKMEOGFPN.IADCEMBKBHK(OKMKIALHONG(HLCGDJBKPIK));
	}

	private void PGBIDFMFIOK()
	{
		LIGGKHDBGMC = FLAMBEFOMNL;
		GAPNPECPLII?.SetValueWithoutNotify(LIGGKHDBGMC);
		ALJDMAGGCIL(LIGGKHDBGMC);
	}

	private void FPNAPPOFNBN()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void ALJDMAGGCIL(int ODLGJBEFNKN)
	{
		LAMNDINAPKA(ODLGJBEFNKN);
		AMOFIPNKKNF?.IADCEMBKBHK("1");
		PGHONJJMFKJ?.IADCEMBKBHK(FLAMBEFOMNL.ToString());
		DLGLAOOAIBM?.IADCEMBKBHK($"{HOMJKCMHFCE.OEFJKLGKDEC(2001025)} <color=#d4d8db>{LIGGKHDBGMC}</color>");
		LPMJFFNJCBL.interactable = true;
		JGLDGOENOIA.interactable = true;
		OFMNLDINABB.interactable = true;
		PHKMNJLAKKB.interactable = true;
		if (ODLGJBEFNKN == 1)
		{
			LPMJFFNJCBL.interactable = false;
			JGLDGOENOIA.interactable = false;
		}
		if (ODLGJBEFNKN == FLAMBEFOMNL)
		{
			OFMNLDINABB.interactable = false;
			PHKMNJLAKKB.interactable = false;
		}
		if (GDKMOCDCIAP == FDODPNKJOIB.Decompose && OOCMDBHKBND != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43017u, OOCMDBHKBND.MEGFONCMLPG, LIGGKHDBGMC);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43007u, LIGGKHDBGMC);
		}
	}

	public void KCODJIBMEJB()
	{
		if (!(PKCJLBGCDBL == null))
		{
			bool flag = !PKCJLBGCDBL.gameObject.activeSelf;
			PKCJLBGCDBL.EJIOKCJNFOL(flag);
			if (flag)
			{
				DHELDLMJGMM = true;
			}
		}
	}

	[CompilerGenerated]
	private unsafe void KBOBAKMDNCO(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + 0 != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void MHEEICBDOEE()
	{
		DPIHLKPJEIH?.MHEEICBDOEE();
		MHCKECCEIAH.DCCGIKDBLPO(HIAHNBOAPKD).onClick = null;
	}

	private void HHHBPLEDNHA()
	{
		if (GDKMOCDCIAP == FDODPNKJOIB.ShopBuy)
		{
			uint num = ((IBOGKECBFEI != null) ? IBOGKECBFEI.LBDGPDDJFGL : 0u);
			EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(num);
			if (dataById == null)
			{
				return;
			}
			if (dataById.HGDBDGCDPJF == 1)
			{
				uint kOKKEMABOMA = dataById.IDJKLDNOAAA.OMLJOLDNBOE[0];
				uint num2 = MHJIIPMGNOD.IHHBGFCPHOO(dataById.IDJKLDNOAAA.DNKINNAGKKE[0]);
				EECDCFHJGBL.EJIOKCJNFOL(JMIBAFKJDJF: true);
				HLFPKEDGPNN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(kOKKEMABOMA));
				if (dataById.CBGNFEICFLJ != null && dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
				{
					uint num3 = MHJIIPMGNOD.IHHBGFCPHOO(dataById.CBGNFEICFLJ.DNKINNAGKKE[0]);
					BDFGFAMANKM.EJIOKCJNFOL(JMIBAFKJDJF: true);
					ABPELBDGDDL.text = num3.ToString();
					HODPGOKHEJJ.text = num2.ToString();
				}
				else
				{
					ABPELBDGDDL.text = num2.ToString();
				}
			}
			else
			{
				if (dataById.HGDBDGCDPJF != 2)
				{
					return;
				}
				BODGOBICPLG.EJIOKCJNFOL(JMIBAFKJDJF: true);
				if (dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count > 0)
				{
					for (int i = 0; i < dataById.CBGNFEICFLJ.OMLJOLDNBOE.Count; i++)
					{
						uint kOKKEMABOMA2 = dataById.CBGNFEICFLJ.OMLJOLDNBOE[i];
						uint iNBEPFFJIJG = dataById.CBGNFEICFLJ.DNKINNAGKKE[i];
						new NDFEHHOFCFB.NEIPJHHKEKC(BGFDFCDNCGE.GHHMGPGKEBD()).PKBKGFGNFBL(kOKKEMABOMA2, iNBEPFFJIJG, i == 0);
					}
				}
				else
				{
					for (int j = 0; j < dataById.IDJKLDNOAAA.OMLJOLDNBOE.Count; j++)
					{
						uint kOKKEMABOMA3 = dataById.IDJKLDNOAAA.OMLJOLDNBOE[j];
						uint iNBEPFFJIJG2 = dataById.IDJKLDNOAAA.DNKINNAGKKE[j];
						new NDFEHHOFCFB.NEIPJHHKEKC(BGFDFCDNCGE.GHHMGPGKEBD()).PKBKGFGNFBL(kOKKEMABOMA3, iNBEPFFJIJG2, j == 0);
					}
				}
			}
		}
		else if (GDKMOCDCIAP == FDODPNKJOIB.ShopSell)
		{
			if (OOCMDBHKBND != null && MLFJFJEIPOB != null)
			{
				uint num4 = AFIJLFEJIAP.COBDJMDLOJK(OOCMDBHKBND);
				uint num5 = MLFJFJEIPOB.CHHIFEHHAJM;
				EECDCFHJGBL.EJIOKCJNFOL(JMIBAFKJDJF: true);
				HLFPKEDGPNN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(MHJIIPMGNOD.EFLHGEEMCOH()));
				ABPELBDGDDL.text = num4.ToString();
				if (num4 < num5)
				{
					BDFGFAMANKM.EJIOKCJNFOL(JMIBAFKJDJF: true);
					HODPGOKHEJJ.text = num5.ToString();
				}
			}
		}
		else if (MLFJFJEIPOB != null && MLFJFJEIPOB.CHHIFEHHAJM != 0)
		{
			EECDCFHJGBL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			HLFPKEDGPNN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(MHJIIPMGNOD.EFLHGEEMCOH()));
			ABPELBDGDDL.text = MLFJFJEIPOB.CHHIFEHHAJM.ToString();
		}
	}

	private void AFKJEKKPBDI()
	{
		MKNOLMMLKGK(-1);
	}

	[CompilerGenerated]
	private void FCEFHEPKCOA(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL)
	{
		if (LIGGKHDBGMC < FLAMBEFOMNL)
		{
			MKNOLMMLKGK(JLFCGFJLMGL);
		}
	}

	private void DPKABIAPHAD()
	{
		if (PKCJLBGCDBL == null || !PKCJLBGCDBL.gameObject.activeSelf)
		{
			return;
		}
		if (DHELDLMJGMM)
		{
			DHELDLMJGMM = false;
		}
		else
		{
			if (!Input.GetMouseButtonDown(0))
			{
				return;
			}
			Camera cam = ((Singleton<KOOODOBOGBA>.Instance != null && Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC != null) ? Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera : null);
			if (!RectTransformUtility.RectangleContainsScreenPoint(PKCJLBGCDBL, Input.mousePosition, cam))
			{
				RectTransform rectTransform = ((DPIHLKPJEIH != null && DPIHLKPJEIH.NLGIMNPKKKE != null) ? (DPIHLKPJEIH.NLGIMNPKKKE.transform as RectTransform) : null);
				if (!(rectTransform != null) || !RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition, cam))
				{
					PKCJLBGCDBL.EJIOKCJNFOL(JMIBAFKJDJF: false);
				}
			}
		}
	}

	[CompilerGenerated]
	private unsafe void DNNAEJFEODM(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + -1 != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void MLNEMOLKJJP(int HIDMHKCBMGC)
	{
		GAPNPECPLII.onValueChanged.RemoveAllListeners();
		FLAMBEFOMNL = HIDMHKCBMGC;
		GAPNPECPLII.minValue = 1f;
		GAPNPECPLII.maxValue = HIDMHKCBMGC;
		GAPNPECPLII.wholeNumbers = true;
		GAPNPECPLII.SetValueWithoutNotify(LIGGKHDBGMC);
		BHOBIEOJDKD = LIGGKHDBGMC;
		GAPNPECPLII.onValueChanged.AddListener(KBJONCIHKFM);
		MHCKECCEIAH.DCCGIKDBLPO(OFMNLDINABB).onClick = (GameObject BPHHALPPCME) =>
		{
			GENHHHDMJEI();
		};
		MHCKECCEIAH.DCCGIKDBLPO(JGLDGOENOIA).onClick = (GameObject BPHHALPPCME) =>
		{
			AFKJEKKPBDI();
		};
		MHCKECCEIAH.DCCGIKDBLPO(PHKMNJLAKKB).onClick = (GameObject BPHHALPPCME) =>
		{
			PGBIDFMFIOK();
		};
		MHCKECCEIAH.DCCGIKDBLPO(LPMJFFNJCBL).onClick = (GameObject BPHHALPPCME) =>
		{
			EOHNOOPINPK();
		};
		DFBMMIAIENP();
		LAPBJCIKJIA();
	}

	private void ELKIIBKPDCG(LongPressTriggerListener AFIOFNKKECK)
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
	private void NDABMOOJOKA(GameObject BPHHALPPCME)
	{
		GENHHHDMJEI();
	}

	private void BBBEDIKOCII()
	{
		uint num = ((IBOGKECBFEI != null) ? IBOGKECBFEI.LBDGPDDJFGL : 0u);
		EFIPACGJHDK dataById = LKPKEOCIFAI.DAOPBBBOKEO.GetDataById(num);
		uint num2 = AFIJLFEJIAP.KCCCAGHJKEK(num);
		if (dataById == null)
		{
			return;
		}
		MCICLFHJKAB.EJIOKCJNFOL(JMIBAFKJDJF: true);
		if (IBOGKECBFEI != null && IBOGKECBFEI.MDGMOALONOI)
		{
			NMNABFIPNKC(dataById);
			return;
		}
		BIADDINIJDP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		LIGGKHDBGMC = 1;
		if (dataById.JEOOIECEMAO != 0 && num2 >= dataById.JEOOIECEMAO)
		{
			if (dataById.MANKKAENDCP == 1)
			{
				AALCHJBCAHJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			else
			{
				JHMEMMPPDIE.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			MLNEMOLKJJP(1);
			ALJDMAGGCIL(LIGGKHDBGMC);
			return;
		}
		BPEMIEDLOEJ.EJIOKCJNFOL(JMIBAFKJDJF: true);
		uint num3 = AFIJLFEJIAP.HBOOPOFGGDN(num);
		if (dataById.GCFEBDFEHCD != 0 && num3 > dataById.GCFEBDFEHCD)
		{
			num3 = dataById.GCFEBDFEHCD;
		}
		if (num3 == 0)
		{
			num3 = 1u;
		}
		MLNEMOLKJJP((int)num3);
		ALJDMAGGCIL(LIGGKHDBGMC);
	}

	private void LAMNDINAPKA(int CCFNJIAIHMB)
	{
		if (GDKMOCDCIAP == FDODPNKJOIB.ShopBuy || GDKMOCDCIAP == FDODPNKJOIB.ShopSell || GDKMOCDCIAP == FDODPNKJOIB.Decompose)
		{
			if (BHOBIEOJDKD < 0 || BHOBIEOJDKD == CCFNJIAIHMB)
			{
				BHOBIEOJDKD = CCFNJIAIHMB;
				return;
			}
			BHOBIEOJDKD = CCFNJIAIHMB;
			CGBMGEDJEOK.GIHGGCIHBLK(9701052);
		}
	}

	public IIHJOOOFPJD(Transform IIHMKDNGOAA, BHGIMBHPBOA AFIJLFEJIAP)
	{
		this.AFIJLFEJIAP = AFIJLFEJIAP;
		CABFAEFNFJI(IIHMKDNGOAA);
		DPIHLKPJEIH = new BJAGCONLNCK(ODDKEKFADEO.transform);
		MHCKECCEIAH.DCCGIKDBLPO(HIAHNBOAPKD).onClick = AGAALIMFPEO;
	}

	private void AGAALIMFPEO(GameObject BPNAMLNEDMJ)
	{
		if (GDKMOCDCIAP != FDODPNKJOIB.ShopSell)
		{
			uint lBDGPDDJFGL = ((IBOGKECBFEI != null) ? IBOGKECBFEI.LBDGPDDJFGL : 0u);
			if (DNGPEKOHODC.PNLCNPLFCBN(lBDGPDDJFGL, out var KELHCAPDOEJ))
			{
				DNGPEKOHODC.KBBBAHOEJDG(lBDGPDDJFGL, out var KOKKEMABOMA);
				NMKKINMABNA.PGGIPMNNIKI(KELHCAPDOEJ.IHCHOJFOAAJ, KOKKEMABOMA);
			}
		}
	}

	private void GENHHHDMJEI()
	{
		MKNOLMMLKGK(1);
	}

	private void JDEJPKFDPIG()
	{
		if (GDKMOCDCIAP == FDODPNKJOIB.ShopSell)
		{
			FJJGLDDJNEC.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (!DNGPEKOHODC.PNLCNPLFCBN((IBOGKECBFEI != null) ? IBOGKECBFEI.LBDGPDDJFGL : 0u, out var KELHCAPDOEJ) || !DNGPEKOHODC.EEJNBAKCHOO(KELHCAPDOEJ.MICLJJNHJEA, out var PIIGNABOKMA))
		{
			FJJGLDDJNEC.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		FJJGLDDJNEC.KJKHOEOBEPE(JLDANEKNAAH: true);
		int jFDBEBMJNEE = DNGPEKOHODC.DHJJAFMLIAN(PIIGNABOKMA);
		IGLEDGNJFOF.JPMGGLICMPB(jFDBEBMJNEE);
		IGPCKEDFLEL.JPMGGLICMPB(jFDBEBMJNEE);
		FAPGGIHJBKI.IADCEMBKBHK(KELHCAPDOEJ.KNNNKBGDPEH.EFBNCCHMFCE);
	}

	private unsafe void LAPBJCIKJIA()
	{
		if ((GDKMOCDCIAP != FDODPNKJOIB.ShopBuy && GDKMOCDCIAP != FDODPNKJOIB.ShopSell) || JGLDGOENOIA == null || NDPHNJDBPMP != null)
		{
			return;
		}
		NDPHNJDBPMP = LongPressTriggerListener.FEFCMDCNIAL(JGLDGOENOIA.gameObject, 0.05f, JMFAECPCKND: true);
		NDPHNJDBPMP.interval = 0.1f;
		NDPHNJDBPMP.GIEADHDPGBM((GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL) =>
		{
			if (LIGGKHDBGMC > 1)
			{
				MKNOLMMLKGK(-JLFCGFJLMGL);
			}
		});
		NDPHNJDBPMP.longPressStart = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + -1 != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		};
		NDPHNJDBPMP.longPressEnd = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + -1 != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EECDCFHJGBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMoney");
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ABPELBDGDDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Money");
		PKCJLBGCDBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DurabilityTips");
		KEPHFHDLNDA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weight");
		EFHBKKGAFDC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemIcon");
		HBGAPCPDMFL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextRepairNone");
		GOJBLMOHKBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextStoreNone");
		IJJJCOGMPEA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor2");
		NLFMHDOKNOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDiscount");
		AJCDCKOANLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefreshTime");
		KOLFLPOJMIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCostLost");
		NFIEKPCDONA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostLost");
		CHKADGJKMBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshTime");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		BODGOBICPLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemCost");
		BGFDFCDNCGE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ItemCost");
		BDFGFAMANKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MoneyBefore");
		HODPGOKHEJJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MoneyBefore");
		MCICLFHJKAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShopBuyState");
		AALCHJBCAHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShopBuyWait");
		JHMEMMPPDIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShopBuySoldOut");
		BPEMIEDLOEJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShopBuy");
		GAPNPECPLII = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Buy");
		DLGLAOOAIBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyCount");
		AMOFIPNKKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyMinValue");
		PGHONJJMFKJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuyMaxValue");
		JGLDGOENOIA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BuyMinus");
		OFMNLDINABB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BuyAdd");
		LPMJFFNJCBL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BuyMin");
		PHKMNJLAKKB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BuyMax");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		HOAOJJNJNDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSellOut");
		EJCLMNOILOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SellOut");
		PGEEONNPINH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeight");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		PNMKMEOGFPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockDes");
		GMLKJANBCCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeaponStar");
		JEPNMGAFHOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStar1");
		IPEOHNBAJBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStar2");
		BOKJIDJEBHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStar3");
		DFHDKABFOHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeaponLv");
		EDOMECOKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponLv");
		FJJGLDDJNEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLottery");
		IGLEDGNJFOF = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mImg_LotteryBg");
		FAPGGIHJBKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LotteryDes");
		HIAHNBOAPKD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LotteryDetails");
		IGPCKEDFLEL = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mImg_LotteryIconBg");
		NOMPGFAIBHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AdvanceGunBg");
		HLFPKEDGPNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MoneyIcon");
		MELKGOIMPBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AdvanceGun");
		KGFMMAPGOCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GetNum");
		PIEBMALNKGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GetNum");
		OIAHGOEILED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextLimit");
	}

	private static object PPOMDBLFKLO(EFIPACGJHDK HLCGDJBKPIK)
	{
		uint num = HLCGDJBKPIK.PDIDJNMPIDF;
		switch ((AJPKALBBHNN)HLCGDJBKPIK.HAMNNGHALDF)
		{
		case AJPKALBBHNN.ItemLimit:
		{
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num, ignoreEmpty: true);
			if (dataById2 == null)
			{
				return num;
			}
			return dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		}
		case AJPKALBBHNN.QuestLimit:
		{
			HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				return num;
			}
			return dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		default:
			return num;
		}
	}

	[CompilerGenerated]
	private void MCFNMGICAJF(GameObject BPHHALPPCME)
	{
		AFKJEKKPBDI();
	}

	[CompilerGenerated]
	private void KDFNFMJAHHH(GameObject BPHHALPPCME)
	{
		EOHNOOPINPK();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private unsafe void JFCFHHDLEJH(GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + 0 != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void KPIANPFAKAI()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void OKGFKDCOEJM()
	{
		EPMPLPGCNAN.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NBDJEHCKODH.EJIOKCJNFOL(JMIBAFKJDJF: true);
		ODDAPEMABAE.EJIOKCJNFOL(JMIBAFKJDJF: false);
		KGFMMAPGOCB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		EECDCFHJGBL.EJIOKCJNFOL(JMIBAFKJDJF: false);
		NLFMHDOKNOG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		AJCDCKOANLC.EJIOKCJNFOL(JMIBAFKJDJF: false);
		KOLFLPOJMIH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BODGOBICPLG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BDFGFAMANKM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MCICLFHJKAB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		AALCHJBCAHJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		JHMEMMPPDIE.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BPEMIEDLOEJ.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BIADDINIJDP.EJIOKCJNFOL(JMIBAFKJDJF: false);
		PKCJLBGCDBL.EJIOKCJNFOL(JMIBAFKJDJF: false);
		EFHBKKGAFDC.EJIOKCJNFOL(JMIBAFKJDJF: false);
		PIHHNALLFAB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		HOAOJJNJNDA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		DFHDKABFOHA.EJIOKCJNFOL(JMIBAFKJDJF: false);
		GMLKJANBCCM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		MELKGOIMPBC.KJKHOEOBEPE(JLDANEKNAAH: false);
		OIAHGOEILED.EJIOKCJNFOL(JMIBAFKJDJF: false);
		foreach (Transform item in BGFDFCDNCGE.transform)
		{
			if (item.gameObject.activeSelf)
			{
				Object.Destroy(item.gameObject);
			}
		}
	}

	[CompilerGenerated]
	private void HICPECBPFKD(GameObject BPHHALPPCME)
	{
		PGBIDFMFIOK();
	}

	private void ANCJLCLJOFA()
	{
		if (GDKMOCDCIAP == FDODPNKJOIB.ShopBuy)
		{
			BBBEDIKOCII();
		}
		else if (GDKMOCDCIAP == FDODPNKJOIB.ShopSell)
		{
			FPNAPPOFNBN();
		}
		else if (GDKMOCDCIAP == FDODPNKJOIB.Decompose)
		{
			KPIANPFAKAI();
		}
	}

	private void EOHNOOPINPK()
	{
		LIGGKHDBGMC = 1;
		GAPNPECPLII?.SetValueWithoutNotify(LIGGKHDBGMC);
		ALJDMAGGCIL(LIGGKHDBGMC);
	}

	private unsafe void DFBMMIAIENP()
	{
		if ((GDKMOCDCIAP != FDODPNKJOIB.ShopBuy && GDKMOCDCIAP != FDODPNKJOIB.ShopSell) || OFMNLDINABB == null || LMGBOAOABLC != null)
		{
			return;
		}
		LMGBOAOABLC = LongPressTriggerListener.FEFCMDCNIAL(OFMNLDINABB.gameObject, 0.05f, JMFAECPCKND: true);
		LMGBOAOABLC.interval = 0.1f;
		LMGBOAOABLC.GIEADHDPGBM((GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO, int JLFCGFJLMGL) =>
		{
			if (LIGGKHDBGMC < FLAMBEFOMNL)
			{
				MKNOLMMLKGK(JLFCGFJLMGL);
			}
		});
		LMGBOAOABLC.longPressStart = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + 0 != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		};
		LMGBOAOABLC.longPressEnd = (GameObject PJIBLJBPEAO, PointerEventData IKDKPBFGCLO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(short*)(nint)/*Error near IL_0003: Stack underflow*/ + 0 != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		};
	}

	private static string OKMKIALHONG(EFIPACGJHDK HLCGDJBKPIK)
	{
		if (HLCGDJBKPIK == null)
		{
			return string.Empty;
		}
		ILOEGGMOEMD dataById = LKPKEOCIFAI.LEDIMGINLNE.GetDataById(HLCGDJBKPIK.HAMNNGHALDF, ignoreEmpty: true);
		if (dataById?.CKDEHPPKOEB == null)
		{
			return string.Empty;
		}
		return dataById.CKDEHPPKOEB.EFBNCCHMFCE.LDCKJACLBFO(PPOMDBLFKLO(HLCGDJBKPIK));
	}

	private void MKNOLMMLKGK(int LNMBPJHDCHD)
	{
		if (OOCMDBHKBND != null)
		{
			LIGGKHDBGMC = Mathf.Clamp(LIGGKHDBGMC + LNMBPJHDCHD, 1, FLAMBEFOMNL);
			GAPNPECPLII?.SetValueWithoutNotify(LIGGKHDBGMC);
			ALJDMAGGCIL(LIGGKHDBGMC);
		}
	}
}
