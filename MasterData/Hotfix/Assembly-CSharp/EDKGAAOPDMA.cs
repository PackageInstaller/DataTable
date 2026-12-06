using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDKGAAOPDMA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum GLGNGHNPNMD
	{
		None,
		Prepare,
		DanceStart,
		DanceInput,
		DanceDoing,
		DanceEnd,
		PrepareSp,
		DanceSp,
		Over
	}

	private uint AJAMHOKGIOH;

	private uint EBGHHMIKNKK;

	private PENIFHEOPPG EGNFLHKEBBB;

	private DNAENOMKKCH FNLICOBCANL;

	private RepeatedField<uint> LBHHGCNEBFE;

	private int GLDBEIHEAIO;

	private List<int> OEJJHCBIFFB = new List<int>();

	private List<SkeletonGraphic> GGJLCKMKGIP = new List<SkeletonGraphic>();

	private GLGNGHNPNMD CIMJNMBNNBI;

	private string PEOLINLJEKJ;

	private Vector2 DLMDJKFFEBG = new Vector2(-166f, 167f);

	private Vector3 CBPFHAKJKJD;

	private List<HCMIJCIBPBK> NLAFDLPNPIF = new List<HCMIJCIBPBK>();

	private bool MAOMFBCKOCF;

	private uint GGABHNCBJJA;

	private Tween MPHIOMIGLPA;

	private int OGPFIBDEOMA;

	private float FOADFLOJFAK;

	private int OOGLIPMIAKJ;

	private int KLKFNOMIGCI;

	private AJKNCHEJGEA JBDGPGNPJLH;

	private bool JLLNCGGLPNF;

	private int MPDOAMPKIBK;

	private int COLBCJLMCGD;

	private int KMNPJGCEEEG;

	private uint OHILGKNAPIA;

	private float LKEEDEMKPMG;

	private int KFADOHJHCFD;

	private int AKNKADGBNAI;

	private List<JLLONHJGFDF> KDLMFKCEAAA = new List<JLLONHJGFDF>();

	private LLGGCJLFLMN EHNFHLGLJJB;

	private PAJHHBEOKAA AIFPBNNHBPK;

	private float MPLLIHNFOIF;

	private float AIKNALIFEJC;

	private AJKNCHEJGEA HAEIAAPBCHO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HOONDKFFMPA;

	private Text MJMIPKLNPOA;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private GFButton GBPJHNMCLBN;

	private GFButton IJEDPCPHBCC;

	private GFButton EKLHLCICAGO;

	private Button OMBLGEKENFA;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild JKEDAFDLDJE;

	private ScrollListChild LJKCCBAPOGK;

	private ScrollListChild BIJEGFPKCGO;

	private RectTransform CIPJNAOOKAJ;

	private RectTransform NBDJEHCKODH;

	private Image FDCNCPPAMFI;

	private RectTransform LBJAMBJGDIO;

	private RectTransform OIINHCAFDON;

	private RectTransform INBICOKNFNI;

	private RectTransform HFLOMFINAEK;

	private RectTransform EFDAKFAMDFB;

	private RectTransform KHBMPHJMGFA;

	private RectTransform FNALCBCFBAL;

	private RectTransform OCGEKOBNMBA;

	private Image PNIOGFJLIAD;

	private Image GIAILLCPAJG;

	private Text AEAEMNGPIFA;

	private RectTransform JNDOPKDDEFL;

	private RectTransform JHHGDMJHFJJ;

	private RectTransform PCHNICBJBHH;

	private RectTransform LHFBIPJPMGI;

	private UnityEngine.Animation ALEJJDPEAIG;

	private Animator PBAJGMMNBPI;

	private RectTransform JLPNNLEKFLA;

	private Image MDPIIJNJJAB;

	private Animator JIEOPJHKKPC;

	private RectTransform OGMAMEIPADH;

	private RectTransform OJFMKHHMHDM;

	private Image PBILOLEMAPF;

	private Animator NDKGGNILIGG;

	private RectTransform ODDAPEMABAE;

	private RectTransform BJDKKBHOBPJ;

	private RectTransform EBJJKKPBHCD;

	private RectTransform HOFKBLMBCDG;

	private UnityEngine.Animation NBOLCAGPIJP;

	private RectTransform OHKAIAMIHAE;

	private RectTransform MAMGGCCLBGH;

	private RectTransform MINCMHKAILB;

	private ScrollListChild DJNHLOAOCPA;

	private RectTransform OJEPIJKOPGL;

	private Animator EBDEJNHHGNE;

	private RectTransform CPHLEMINAOM;

	private RectTransform HCNNEAMOHIC;

	private RectTransform AMKMJGGGFDJ;

	private RectTransform IGEDMNLAJJK;

	private RectTransform PPOAMPIOJKD;

	private RectTransform KODEBCGGHGH;

	private LEOPJOLBPGC DMMAFKCENJH;

	private MDNMEPDBPPO GEKPOMBKEPK;

	private int JBALCCKJOJN;

	private List<int> JBBABBIOMGF = new List<int>();

	private List<DMKEHEEKOPG> EAOKJEPFLGA = new List<DMKEHEEKOPG>();

	private List<CEKKKCLPLHL> PJMEBIKLEIK = new List<CEKKKCLPLHL>();

	private List<FDGOFKOFJFF> LGELICGIBJJ = new List<FDGOFKOFJFF>();

	private float JALCOKAMDBL;

	private float EOKJENLAFBK;

	private float PFCGKCMNOHJ;

	private int IPGEFACBFFM;

	private float PFNIHLFIHDO = 746f;

	public float CMLLGCDCPEF;

	private void NJMIJNIIAMD()
	{
		COLBCJLMCGD = 0;
		JALCOKAMDBL = 0f;
		IPGEFACBFFM = 0;
		JBDGPGNPJLH?.OFCHJEBIIKP();
		JBDGPGNPJLH = null;
		JLPNNLEKFLA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		AMKMJGGGFDJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		HOONDKFFMPA.text = "";
		LNCPODDFHAA(0f);
		BJDKKBHOBPJ.GetComponent<Animator>().SetInteger("Switch", 0);
		OHKAIAMIHAE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		IGEDMNLAJJK.gameObject.SetActive(value: false);
		KODEBCGGHGH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		EBJJKKPBHCD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HOFKBLMBCDG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		NBOLCAGPIJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		OJEPIJKOPGL.anchoredPosition = new Vector2(0f, 0f);
		CMLLGCDCPEF = MAMGGCCLBGH.sizeDelta.x / 2f;
		AIFPBNNHBPK?.AGHHMENBCAK(IDJOLHPECMD: false);
		EOKJENLAFBK = GEKPOMBKEPK.JENMMJFKBCO;
		KDLMFKCEAAA = Singleton<JAIIJHEMOBD>.Instance.HOIPCDGHNBJ(GEKPOMBKEPK.DLNMMODBIIJ);
		JBBABBIOMGF.Clear();
		for (int i = 0; i < KDLMFKCEAAA.Count; i++)
		{
			JBBABBIOMGF.Add(i);
		}
		for (int j = 0; j < GEKPOMBKEPK.FMGJGOFLDAA[1u]; j++)
		{
			JBBABBIOMGF.RemoveAt(Random.Range(0, JBBABBIOMGF.Count));
		}
		int num = 0;
		int num2 = 0;
		float num3 = 0f;
		foreach (DMKEHEEKOPG item in EAOKJEPFLGA)
		{
			item.AGHHMENBCAK(false);
		}
		foreach (CEKKKCLPLHL item2 in PJMEBIKLEIK)
		{
			item2.AGHHMENBCAK(false);
		}
		LGELICGIBJJ.Clear();
		for (int k = 0; k < KDLMFKCEAAA.Count; k++)
		{
			float lMPKNNDBFFF = num3;
			FDGOFKOFJFF fDGOFKOFJFF;
			if (JBBABBIOMGF.Contains(k))
			{
				if (PJMEBIKLEIK.Count <= num2)
				{
					PJMEBIKLEIK.Add(new CEKKKCLPLHL(Object.Instantiate(MINCMHKAILB, OJEPIJKOPGL), this));
				}
				fDGOFKOFJFF = PJMEBIKLEIK.get_Item(num2);
				num3 += (float)GEKPOMBKEPK.DMAACACPCKB * (float)(GEKPOMBKEPK.DDBCBCBCJIK + 1);
				num2++;
			}
			else
			{
				if (EAOKJEPFLGA.Count <= num)
				{
					EAOKJEPFLGA.Add(new DMKEHEEKOPG(Object.Instantiate(MAMGGCCLBGH, OJEPIJKOPGL), this));
				}
				fDGOFKOFJFF = EAOKJEPFLGA.get_Item(num);
				num++;
			}
			fDGOFKOFJFF.PKBKGFGNFBL(KDLMFKCEAAA.get_Item(k), lMPKNNDBFFF, EOKJENLAFBK, (float)GEKPOMBKEPK.DMAACACPCKB, GEKPOMBKEPK.DDBCBCBCJIK);
			fDGOFKOFJFF.AGHHMENBCAK(FMDHHEJLPML: true);
			LGELICGIBJJ.Add(fDGOFKOFJFF);
			num3 += NOONJFFPLNN();
		}
		PFCGKCMNOHJ = num3 + PFNIHLFIHDO / EOKJENLAFBK;
		CIMJNMBNNBI = GLGNGHNPNMD.PrepareSp;
		if (DMMAFKCENJH == null)
		{
			DMMAFKCENJH = new LEOPJOLBPGC(DJNHLOAOCPA.GHHMGPGKEBD());
			DMMAFKCENJH.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MPHIOMIGLPA?.Kill();
		MPHIOMIGLPA = null;
		JBDGPGNPJLH?.OFCHJEBIIKP();
		JBDGPGNPJLH = null;
		HAEIAAPBCHO?.OFCHJEBIIKP();
		HAEIAAPBCHO = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(41201u, GJJHCBGHKAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41202u, MFMMHODEALJ);
	}

	private void LILFMNDLIMG(JLLONHJGFDF EHNGHIJCLNM, JLLONHJGFDF IACPDHILABB)
	{
		if (JALCOKAMDBL > PFCGKCMNOHJ)
		{
			CIMJNMBNNBI = GLGNGHNPNMD.Over;
		}
		OJEPIJKOPGL.anchoredPosition = new Vector2((0f - EOKJENLAFBK) * JALCOKAMDBL, 0f);
		if (IPGEFACBFFM < LGELICGIBJJ.Count && LGELICGIBJJ.get_Item(IPGEFACBFFM).OAOGPANPFKE(JALCOKAMDBL, EHNGHIJCLNM, IACPDHILABB))
		{
			LoggerHelper.Info("判定结束" + IPGEFACBFFM);
			IPGEFACBFFM++;
		}
		LNCPODDFHAA(JALCOKAMDBL / PFCGKCMNOHJ);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		INGLOLEKHJK(CIMJNMBNNBI == GLGNGHNPNMD.DanceSp);
		if (!MAOMFBCKOCF)
		{
			if (CIMJNMBNNBI == GLGNGHNPNMD.Prepare)
			{
				COMDJLJKGHO();
			}
			else if (CIMJNMBNNBI == GLGNGHNPNMD.DanceStart)
			{
				KPKEBCHICGE();
			}
			else if (CIMJNMBNNBI == GLGNGHNPNMD.DanceInput)
			{
				PKNLEHEFHBJ();
			}
			else if (CIMJNMBNNBI == GLGNGHNPNMD.DanceDoing)
			{
				CDMODBNEDIC();
			}
			else if (CIMJNMBNNBI == GLGNGHNPNMD.DanceEnd)
			{
				MLOBDKJGFDA();
			}
			else if (CIMJNMBNNBI == GLGNGHNPNMD.PrepareSp)
			{
				KFLIKLADNBB();
			}
			else if (CIMJNMBNNBI == GLGNGHNPNMD.DanceSp)
			{
				FOBADHEPOJD();
			}
			else if (CIMJNMBNNBI == GLGNGHNPNMD.Over)
			{
				DFHCNOMHPOL();
			}
		}
	}

	private void OJHAAMKPKDL()
	{
		for (int i = 0; i < 2; i++)
		{
			PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(BIJEGFPKCGO.GHHMGPGKEBD());
			switch (i)
			{
			case 0:
				pAJHHBEOKAA.NHAONKJBFNO("Space");
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(276031));
				AIFPBNNHBPK = pAJHHBEOKAA;
				break;
			case 1:
				pAJHHBEOKAA.PJOPIOOMKIH();
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(276030));
				break;
			}
		}
	}

	private void PLOKECKOLBO(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Down);
	}

	private void GKECPLDPJPM()
	{
		OOGLIPMIAKJ -= OEJJHCBIFFB.get_Item(KLKFNOMIGCI);
		OOGLIPMIAKJ = Mathf.Max(OOGLIPMIAKJ, 0);
		KLKFNOMIGCI++;
		MEIIFHIJFAF();
	}

	private void BBLIBCLOJPN()
	{
		for (int i = 0; i < 3; i++)
		{
			string text = "";
			Transform parent = null;
			switch (i)
			{
			case 0:
				text = FNLICOBCANL.NGNAMNGMGKE;
				parent = HFLOMFINAEK.transform;
				break;
			case 1:
				text = FNLICOBCANL.FCCMDPEEAPL;
				parent = EFDAKFAMDFB.transform;
				break;
			case 2:
				text = FNLICOBCANL.LBCGGMIOFAI;
				parent = KHBMPHJMGFA.transform;
				break;
			}
			GameObject gameObject = Singleton<JAIIJHEMOBD>.Instance.KBDKKIBILPH(text);
			if (gameObject != null)
			{
				GameObject gameObject2 = Object.Instantiate(gameObject);
				gameObject2.transform.parent = parent;
				gameObject2.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject2.transform.localPosition = new Vector3(0f, 0f, 0f);
				SkeletonGraphic componentInChildren = gameObject2.GetComponentInChildren<SkeletonGraphic>();
				Skin skin = componentInChildren.SkeletonData.FindSkin(text);
				if (skin != null)
				{
					componentInChildren.Skeleton.SetSkin(skin);
					componentInChildren.Skeleton.SetSlotsToSetupPose();
					componentInChildren.UpdateMesh();
				}
				GGJLCKMKGIP.Add(componentInChildren);
				GFSpineUI component = gameObject2.GetComponent<GFSpineUI>();
				if (component != null)
				{
					component.MFIFILPBCGD(text);
				}
			}
		}
	}

	private void IOAGGNJGDBK(GameObject PJIBLJBPEAO)
	{
		Singleton<JAIIJHEMOBD>.Instance.LOKPMHELJCM(JJFNFOJFEFG, KOIOGLNOFPH: true, CIMJNMBNNBI == GLGNGHNPNMD.PrepareSp || CIMJNMBNNBI == GLGNGHNPNMD.DanceSp);
		MAOMFBCKOCF = true;
	}

	[CompilerGenerated]
	private unsafe void EPPCOKMBGHL(object BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAA*/;
	}

	[CompilerGenerated]
	private float HPFLINGMGDC()
	{
		return PBILOLEMAPF.fillAmount;
	}

	private void MLOBDKJGFDA()
	{
		AKNKADGBNAI++;
		OGPFIBDEOMA = 0;
		FOADFLOJFAK = 0f;
		JLLNCGGLPNF = false;
		AIKNALIFEJC = 0f;
		if (AKNKADGBNAI >= LBHHGCNEBFE.Count)
		{
			if (MPDOAMPKIBK < LBHHGCNEBFE.Count || GEKPOMBKEPK == null)
			{
				CIMJNMBNNBI = GLGNGHNPNMD.Over;
			}
			else if (Singleton<JAIIJHEMOBD>.Instance.LOKPMHELJCM(() =>
			{
				MAOMFBCKOCF = false;
				NJMIJNIIAMD();
			}, KOIOGLNOFPH: false, EJJGOFIFDCB: true))
			{
				MAOMFBCKOCF = true;
			}
			else
			{
				NJMIJNIIAMD();
			}
		}
		else
		{
			CIMJNMBNNBI = GLGNGHNPNMD.DanceStart;
		}
	}

	private void PKNLEHEFHBJ()
	{
		LKEEDEMKPMG += Time.deltaTime;
		if (FOADFLOJFAK + Time.deltaTime >= (float)EHNFHLGLJJB.MILLAPJIJBK)
		{
			BDKENCBCOFM(EHNFHLGLJJB.AFHHJEKFFCN);
			MPDOAMPKIBK = 0;
			KMNPJGCEEEG = 0;
			GKECPLDPJPM();
			PBAJGMMNBPI.SetTrigger("Miss");
			BJDKKBHOBPJ.GetComponent<Animator>().SetInteger("Switch", 2);
			PKGOKFNMFDC(FOLBOJMDAHA.Miss);
			CIMJNMBNNBI = GLGNGHNPNMD.DanceDoing;
			FOADFLOJFAK = 0f;
		}
		else
		{
			FOADFLOJFAK += Time.deltaTime;
			float oKGKBFHAJIE = FOADFLOJFAK / (float)EHNFHLGLJJB.MILLAPJIJBK;
			LNCPODDFHAA(oKGKBFHAJIE);
			HLCJMECBIEB();
		}
	}

	private unsafe void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		MAOMFBCKOCF = true;
		string dJPEMAKFHAK = HOMJKCMHFCE.OEFJKLGKDEC(276033);
		string aNDIBPAPCOP = HOMJKCMHFCE.OEFJKLGKDEC(276034);
		Sprite jOAJDJJFJNL = APCFNMEIDEM.IDCLFCHCJHK("BtnIcon", "Icon_Btn_Reset");
		Sprite fAJEJFNLIAM = APCFNMEIDEM.IDCLFCHCJHK("BtnIcon", "Icon_Btn_Room");
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(277011), HOMJKCMHFCE.OEFJKLGKDEC(277012), (object param) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionGamePanel);
			Singleton<MessageSystemEx>.Instance.SendMessage(41203u, null);
		}, (object BLBAOLKJKLI) =>
		{
			CMMLPCGOJAG();
		}, (object BLBAOLKJKLI) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xAA*/;
		}, aNDIBPAPCOP, dJPEMAKFHAK, fAJEJFNLIAM, jOAJDJJFJNL);
	}

	public EDKGAAOPDMA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		ACNOLGCPLHF aCNOLGCPLHF = BLBAOLKJKLI.CEGOMBCLFEM as ACNOLGCPLHF;
		AJAMHOKGIOH = aCNOLGCPLHF.OJNOJFPFELD;
		EBGHHMIKNKK = aCNOLGCPLHF.GICFPAGICGE;
		GGABHNCBJJA = aCNOLGCPLHF.DFEOIGMPEBP;
	}

	private void KMNECNPEJBH(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Left);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HOONDKFFMPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Pre");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		GBPJHNMCLBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Up");
		IJEDPCPHBCC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dowm");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Confirm");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		JKEDAFDLDJE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Arrow");
		LJKCCBAPOGK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ArrowLight");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		CIPJNAOOKAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCountdown");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		FDCNCPPAMFI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pre");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		OIINHCAFDON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Top_Combo");
		INBICOKNFNI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Top_Miss");
		HFLOMFINAEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine1");
		EFDAKFAMDFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine2");
		KHBMPHJMGFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine3");
		FNALCBCFBAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStart");
		OCGEKOBNMBA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Combo");
		PNIOGFJLIAD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ComboNum1");
		GIAILLCPAJG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ComboNum2");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		JNDOPKDDEFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActionMobile");
		JHHGDMJHFJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Logo");
		PCHNICBJBHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHome");
		LHFBIPJPMGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentGame");
		ALEJJDPEAIG = EBPOFLJGDIC.GMBACJEEACH<UnityEngine.Animation>("mAnimation_Countdown");
		PBAJGMMNBPI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpStart");
		JLPNNLEKFLA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScreenLoop");
		MDPIIJNJJAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ComboNum3");
		JIEOPJHKKPC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpLeft");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		OJFMKHHMHDM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GaugeTop");
		PBILOLEMAPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GaugeProgress");
		NDKGGNILIGG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpGaugeProgress");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		BJDKKBHOBPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgress");
		EBJJKKPBHCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stage1");
		HOFKBLMBCDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stage2");
		NBOLCAGPIJP = EBPOFLJGDIC.GMBACJEEACH<UnityEngine.Animation>("mAnimation_Stage2Prepare");
		OHKAIAMIHAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLine");
		MAMGGCCLBGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AuditionGameArrowSpItem");
		MINCMHKAILB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AuditionGameArrowSpDoubleItem");
		DJNHLOAOCPA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_SpLight");
		OJEPIJKOPGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpArrowList");
		EBDEJNHHGNE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_SpStatus");
		CPHLEMINAOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpBeginPoint");
		HCNNEAMOHIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpFinalPoint");
		AMKMJGGGFDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStage2");
		IGEDMNLAJJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpComboEffect");
		PPOAMPIOJKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Miss");
		KODEBCGGHGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpScreenEffect");
	}

	public FOLBOJMDAHA PJAGBDBADIN(float LLIDMJPNPGG)
	{
		int num = Mathf.RoundToInt(LLIDMJPNPGG * 100f);
		LoggerHelper.Info($"判定{LLIDMJPNPGG * 100f}");
		KOKMIIMEEHO dPHCLOMKHLI = LKPKEOCIFAI.DPHCLOMKHLI;
		if (num >= dPHCLOMKHLI.HICCAICEEJN[0] && num <= dPHCLOMKHLI.HICCAICEEJN[1])
		{
			return FOLBOJMDAHA.Perfect;
		}
		if (num >= dPHCLOMKHLI.BBNAALKEFPM[0] && num <= dPHCLOMKHLI.BBNAALKEFPM[1])
		{
			return FOLBOJMDAHA.Great;
		}
		if (num >= dPHCLOMKHLI.PLJPONKJOLK[0] && num <= dPHCLOMKHLI.PLJPONKJOLK[1])
		{
			return FOLBOJMDAHA.Good;
		}
		if (num >= dPHCLOMKHLI.DKLHBOIEHEO[0] && num <= dPHCLOMKHLI.DKLHBOIEHEO[1])
		{
			return FOLBOJMDAHA.Miss;
		}
		if (num >= dPHCLOMKHLI.CJKFAHBKINJ[0] && num <= dPHCLOMKHLI.CJKFAHBKINJ[1])
		{
			return FOLBOJMDAHA.None;
		}
		if (num >= dPHCLOMKHLI.KHHJCIEFHKE[0] && num <= dPHCLOMKHLI.KHHJCIEFHKE[1])
		{
			return FOLBOJMDAHA.Miss;
		}
		if (num >= dPHCLOMKHLI.OMFEFACBAFL[0] && num <= dPHCLOMKHLI.OMFEFACBAFL[1])
		{
			return FOLBOJMDAHA.Good;
		}
		return FOLBOJMDAHA.None;
	}

	private void AGLNCOHJFDO(JLLONHJGFDF AEBBPCIEGDJ, bool PHHEFGADGBK = true)
	{
		if (CIMJNMBNNBI == GLGNGHNPNMD.DanceSp)
		{
			BMBKDGOMFHM(AEBBPCIEGDJ, PHHEFGADGBK);
		}
		else
		{
			if (!PHHEFGADGBK || JLLNCGGLPNF || CIMJNMBNNBI != GLGNGHNPNMD.DanceInput || AEBBPCIEGDJ == JLLONHJGFDF.None || OGPFIBDEOMA >= KDLMFKCEAAA.Count)
			{
				return;
			}
			if (AEBBPCIEGDJ == KDLMFKCEAAA.get_Item(OGPFIBDEOMA))
			{
				NLAFDLPNPIF.get_Item(OGPFIBDEOMA).HHJFKIFEALP();
				OGPFIBDEOMA++;
				return;
			}
			for (int i = 0; i < NLAFDLPNPIF.Count; i++)
			{
				NLAFDLPNPIF.get_Item(i).GGMBBFPLMHH();
			}
			OGPFIBDEOMA = 0;
			INBICOKNFNI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			INBICOKNFNI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
	}

	private void AADAKFGHBBA(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Down, PHHEFGADGBK: false);
	}

	private void KHJLFCJMPEN(ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB HPMBGEIMOLL)
	{
		if (!Singleton<JAIIJHEMOBD>.Instance.JCAEJFKBEFI(GGABHNCBJJA))
		{
			Singleton<CKBFIFNGCJJ>.Instance.APJLGHGLAJF(GGABHNCBJJA, 23001u, EBGHHMIKNKK, (uint)Mathf.CeilToInt(LKEEDEMKPMG), (uint)KFADOHJHCFD, HPMBGEIMOLL, OHILGKNAPIA, (uint)AKNKADGBNAI);
		}
	}

	private void COMDJLJKGHO()
	{
		if (MPLLIHNFOIF + Time.deltaTime >= ALEJJDPEAIG.clip.length)
		{
			CIMJNMBNNBI = GLGNGHNPNMD.DanceStart;
			MPLLIHNFOIF = 0f;
			ALEJJDPEAIG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			NBDJEHCKODH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			EBJJKKPBHCD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			ODDAPEMABAE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			BJDKKBHOBPJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			FNALCBCFBAL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			OGMAMEIPADH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else
		{
			MPLLIHNFOIF += Time.deltaTime;
			OGMAMEIPADH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void MFMMHODEALJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<JAIIJHEMOBD>.Instance.MMCNMBEOHBH(GGABHNCBJJA, AJAMHOKGIOH, EBGHHMIKNKK, DBLNLGLKNDP: true);
		CMMLPCGOJAG();
	}

	private void MEIIFHIJFAF()
	{
		float num = (float)OOGLIPMIAKJ / (float)GLDBEIHEAIO;
		if (num > PBILOLEMAPF.fillAmount)
		{
			NDKGGNILIGG.SetTrigger("Up");
		}
		else
		{
			NDKGGNILIGG.SetTrigger("Down");
		}
		NDKGGNILIGG.SetInteger("Fx", OOGLIPMIAKJ * 2 / GLDBEIHEAIO);
		MPHIOMIGLPA = DOTween.To(() => PBILOLEMAPF.fillAmount, OMKELEHAIJF, num, 0.3f);
		MPHIOMIGLPA.SetAutoKill(autoKillOnCompletion: true);
	}

	private float NOONJFFPLNN()
	{
		double num = 0.0;
		foreach (double item in GEKPOMBKEPK.OIHOGHDOJED)
		{
			num += item;
		}
		double num2 = Random.Range(0, (int)num);
		for (int i = 0; i < GEKPOMBKEPK.OIHOGHDOJED.Count; i++)
		{
			num2 -= GEKPOMBKEPK.OIHOGHDOJED[i];
			if (num2 < 0.0 || i == GEKPOMBKEPK.OIHOGHDOJED.Count - 1)
			{
				return (float)GEKPOMBKEPK.LFMOOFKPNOD[i];
			}
		}
		return 0f;
	}

	[CompilerGenerated]
	private void NMOCOKLHCAC(object BPNAMLNEDMJ)
	{
		KHJLFCJMPEN(ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.RankFullCombo);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionSettlementFCDialog);
	}

	private void LNCPODDFHAA(float OKGKBFHAJIE)
	{
		OKGKBFHAJIE = Mathf.Clamp01(OKGKBFHAJIE);
		FDCNCPPAMFI.fillAmount = OKGKBFHAJIE;
		CBPFHAKJKJD.x = Mathf.Lerp(DLMDJKFFEBG.x, DLMDJKFFEBG.y, FDCNCPPAMFI.fillAmount);
		LBJAMBJGDIO.localPosition = CBPFHAKJKJD;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		BBLIBCLOJPN();
		LLGGCJLFLMN dataById = LKPKEOCIFAI.ENHNKCCOFNF.GetDataById(LBHHGCNEBFE[0]);
		PEOLINLJEKJ = dataById.KNOGFCKJNAK;
		BECGLGNGOJH();
	}

	private void JMEBEOFJHPK(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Right, PHHEFGADGBK: false);
	}

	public float IAFKLLPAHCM(float MDLJCPCEJCM)
	{
		MDLJCPCEJCM += CMLLGCDCPEF;
		MDLJCPCEJCM += OJEPIJKOPGL.anchoredPosition.x;
		MDLJCPCEJCM += PFNIHLFIHDO / 2f;
		return (MDLJCPCEJCM - HCNNEAMOHIC.anchoredPosition.x) / (CPHLEMINAOM.anchoredPosition.x - HCNNEAMOHIC.anchoredPosition.x);
	}

	private void GJJHCBGHKAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MPPFEBHFPMD lCHDHKPOFMB = DKMPBDOFJNA.NGKDJOAJPGD as MPPFEBHFPMD;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionSettlementDialog, lCHDHKPOFMB);
		CGBMGEDJEOK.LDNBJAEBIGI();
	}

	[CompilerGenerated]
	private void GKLFLBHEGKH()
	{
		MAOMFBCKOCF = false;
		NJMIJNIIAMD();
	}

	private void BDKENCBCOFM(string GOMFFEBDKNK, bool EIJJJNEBLLN = false)
	{
		for (int i = 0; i < GGJLCKMKGIP.Count; i++)
		{
			GGJLCKMKGIP.get_Item(i).AnimationState.SetAnimation(0, GOMFFEBDKNK, EIJJJNEBLLN);
		}
	}

	private void DOCLOGDPOLH(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Up, PHHEFGADGBK: false);
	}

	private void OMKELEHAIJF(float LLIDMJPNPGG)
	{
		PBILOLEMAPF.fillAmount = LLIDMJPNPGG;
		Vector2 anchoredPosition = OJFMKHHMHDM.anchoredPosition;
		anchoredPosition.y = -280f + 300f * LLIDMJPNPGG;
		OJFMKHHMHDM.anchoredPosition = anchoredPosition;
	}

	[CompilerGenerated]
	private void FJGAEPIHKDH(object BPNAMLNEDMJ)
	{
		JKEDAFDLDJE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LJKCCBAPOGK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		JLPNNLEKFLA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	private void FNJOOFNNGHF(GameObject JLFPBEAAJPL = null)
	{
		if (OGPFIBDEOMA < KDLMFKCEAAA.Count || JLLNCGGLPNF)
		{
			return;
		}
		float num = 1f - FOADFLOJFAK / (float)EHNFHLGLJJB.MILLAPJIJBK;
		FOLBOJMDAHA fOLBOJMDAHA = BIKILPNCOMM(num);
		LoggerHelper.Info($"判定{num * 100f}");
		if (fOLBOJMDAHA == FOLBOJMDAHA.None)
		{
			return;
		}
		JLLNCGGLPNF = true;
		if (fOLBOJMDAHA != FOLBOJMDAHA.Miss)
		{
			BJDKKBHOBPJ.GetComponent<Animator>().SetInteger("Switch", 1);
			OIINHCAFDON.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			OIINHCAFDON.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			JBDGPGNPJLH?.OFCHJEBIIKP();
			JBDGPGNPJLH = null;
			JBDGPGNPJLH = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPNAMLNEDMJ) =>
			{
				JKEDAFDLDJE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				LJKCCBAPOGK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				JLPNNLEKFLA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			});
		}
		else
		{
			BJDKKBHOBPJ.GetComponent<Animator>().SetInteger("Switch", 2);
		}
		if (fOLBOJMDAHA == FOLBOJMDAHA.Perfect || fOLBOJMDAHA == FOLBOJMDAHA.Great)
		{
			KMNPJGCEEEG++;
			OOGLIPMIAKJ += (int)EHNFHLGLJJB.OIPFNIDBHOP;
			MEIIFHIJFAF();
		}
		else
		{
			KMNPJGCEEEG = 0;
			GKECPLDPJPM();
		}
		PBAJGMMNBPI.SetTrigger(fOLBOJMDAHA.ToString());
		BDKENCBCOFM((fOLBOJMDAHA == FOLBOJMDAHA.Miss) ? EHNFHLGLJJB.AFHHJEKFFCN : EHNFHLGLJJB.IGFNGOFGIFG);
		CIMJNMBNNBI = GLGNGHNPNMD.DanceDoing;
		FOADFLOJFAK = 0f;
		PKGOKFNMFDC(fOLBOJMDAHA);
	}

	public void AGADOIAMDBP(FOLBOJMDAHA LLHOLOLDGHL, Color DEMILDDLMBN, HMPLMAKEPPB ILCDDLDDHCM = HMPLMAKEPPB.Click)
	{
		EBDEJNHHGNE.SetTrigger(LLHOLOLDGHL.ToString());
		if (ILCDDLDDHCM == HMPLMAKEPPB.PressDown || ILCDDLDDHCM == HMPLMAKEPPB.Pressing)
		{
			EBDEJNHHGNE.SetBool("Loop", LLHOLOLDGHL != FOLBOJMDAHA.Miss);
		}
		else
		{
			EBDEJNHHGNE.SetBool("Loop", value: false);
		}
		PKGOKFNMFDC(LLHOLOLDGHL, EJJGOFIFDCB: true);
		if (LLHOLOLDGHL != FOLBOJMDAHA.Miss)
		{
			DMMAFKCENJH.GJJFNPMNKGG(NECKPKCEBJM: false);
			DMMAFKCENJH.CLEAMLFENID(DEMILDDLMBN);
			DMMAFKCENJH.GJJFNPMNKGG(NECKPKCEBJM: true);
		}
	}

	private void INGLOLEKHJK(bool BPGGKMKDLJB)
	{
		if (!AIGJMBDOHNP(GGJLCKMKGIP.get_Item(0)))
		{
			if (BPGGKMKDLJB)
			{
				JBALCCKJOJN %= GEKPOMBKEPK.PLMHMFLBDJA.Count;
				BDKENCBCOFM(GEKPOMBKEPK.PLMHMFLBDJA[JBALCCKJOJN]);
				JBALCCKJOJN++;
			}
			else if (EHNFHLGLJJB != null)
			{
				BDKENCBCOFM(EHNFHLGLJJB.KNOGFCKJNAK, EIJJJNEBLLN: true);
			}
			else
			{
				BDKENCBCOFM(PEOLINLJEKJ, EIJJJNEBLLN: true);
			}
		}
	}

	private void KFLIKLADNBB()
	{
		if (MPLLIHNFOIF + Time.deltaTime >= NBOLCAGPIJP.clip.length)
		{
			NBOLCAGPIJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CIMJNMBNNBI = GLGNGHNPNMD.DanceSp;
			MPLLIHNFOIF = 0f;
			JBALCCKJOJN = 0;
			JIEOPJHKKPC.SetTrigger("FadeOut");
		}
		else
		{
			MPLLIHNFOIF += Time.deltaTime;
		}
	}

	[CompilerGenerated]
	private void PPKMLBNJEAA(object BPNAMLNEDMJ)
	{
		KHJLFCJMPEN(ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.RankAllPerfect);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionSettlementAPDialog);
	}

	private void DFHCNOMHPOL()
	{
		CIMJNMBNNBI = GLGNGHNPNMD.None;
		MAOMFBCKOCF = true;
		uint count = (uint)LBHHGCNEBFE.Count;
		count += GEKPOMBKEPK.FMGJGOFLDAA[1u];
		count += GEKPOMBKEPK.FMGJGOFLDAA[2u] * (GEKPOMBKEPK.DDBCBCBCJIK + 2);
		LoggerHelper.Info($"总计{LBHHGCNEBFE.Count + GEKPOMBKEPK.DLNMMODBIIJ}完美{OHILGKNAPIA}");
		if (OHILGKNAPIA >= count)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionSettlementAPDialog);
			HAEIAAPBCHO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPNAMLNEDMJ) =>
			{
				KHJLFCJMPEN(ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.RankAllPerfect);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionSettlementAPDialog);
			});
		}
		else if (MPDOAMPKIBK >= count)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionSettlementFCDialog);
			HAEIAAPBCHO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPNAMLNEDMJ) =>
			{
				KHJLFCJMPEN(ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.RankFullCombo);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionSettlementFCDialog);
			});
		}
		else
		{
			KHJLFCJMPEN(ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.RankNormal);
		}
	}

	private void PKGOKFNMFDC(FOLBOJMDAHA PLDNADKNAIA, bool EJJGOFIFDCB = false)
	{
		if (PLDNADKNAIA == FOLBOJMDAHA.Perfect)
		{
			OHILGKNAPIA++;
		}
		LoggerHelper.Info(string.Concat(new object[4] { "评价", PLDNADKNAIA, "完美总计", OHILGKNAPIA }));
		if (PLDNADKNAIA == FOLBOJMDAHA.Perfect || PLDNADKNAIA == FOLBOJMDAHA.Great)
		{
			MPDOAMPKIBK++;
			COLBCJLMCGD++;
		}
		else
		{
			MPDOAMPKIBK = 0;
			COLBCJLMCGD = 0;
		}
		if (MPDOAMPKIBK >= 2)
		{
			OCGEKOBNMBA.gameObject.SetActive(value: true);
			PBAJGMMNBPI.SetTrigger("Combo");
			PNIOGFJLIAD.gameObject.SetActive(MPDOAMPKIBK >= 100);
			GIAILLCPAJG.gameObject.SetActive(MPDOAMPKIBK >= 10);
			string text = $"{MPDOAMPKIBK:D3}";
			PNIOGFJLIAD.sprite = APCFNMEIDEM.ELMBHNGLMGJ("ActivityMiniGame/Audition/Img_AuditionGame_Number" + text.get_Chars(0));
			GIAILLCPAJG.sprite = APCFNMEIDEM.ELMBHNGLMGJ("ActivityMiniGame/Audition/Img_AuditionGame_Number" + text.get_Chars(1));
			MDPIIJNJJAB.sprite = APCFNMEIDEM.ELMBHNGLMGJ("ActivityMiniGame/Audition/Img_AuditionGame_Number" + text.get_Chars(2));
		}
		else
		{
			OCGEKOBNMBA.gameObject.SetActive(value: false);
		}
		IGEDMNLAJJK.gameObject.SetActive(LKPKEOCIFAI.DPHCLOMKHLI.JKLGLMPEOFP <= COLBCJLMCGD);
		double num = 0.0;
		if (!EJJGOFIFDCB)
		{
			num = EHNFHLGLJJB.PLBJLNMMDCI;
			if (PLDNADKNAIA == FOLBOJMDAHA.Miss)
			{
				INBICOKNFNI.gameObject.SetActive(value: false);
				INBICOKNFNI.gameObject.SetActive(value: true);
				num *= LKPKEOCIFAI.DPHCLOMKHLI.CHCFJFEKGGH;
			}
			if (PLDNADKNAIA == FOLBOJMDAHA.Good)
			{
				num *= LKPKEOCIFAI.DPHCLOMKHLI.AJIICMPLFLM;
			}
			if (PLDNADKNAIA == FOLBOJMDAHA.Great)
			{
				num *= LKPKEOCIFAI.DPHCLOMKHLI.ABMAKAHEDNM;
			}
			if (PLDNADKNAIA == FOLBOJMDAHA.Perfect)
			{
				num *= LKPKEOCIFAI.DPHCLOMKHLI.FNMJABFLDGB;
			}
		}
		else
		{
			num = GEKPOMBKEPK.PLBJLNMMDCI;
			if (PLDNADKNAIA == FOLBOJMDAHA.Miss)
			{
				num *= LKPKEOCIFAI.DPHCLOMKHLI.ILBALBCIIFJ;
			}
			if (PLDNADKNAIA == FOLBOJMDAHA.Good)
			{
				num *= LKPKEOCIFAI.DPHCLOMKHLI.LBOMIPLPMIL;
			}
			if (PLDNADKNAIA == FOLBOJMDAHA.Great)
			{
				num *= LKPKEOCIFAI.DPHCLOMKHLI.MECHALEDOJJ;
			}
			if (PLDNADKNAIA == FOLBOJMDAHA.Perfect)
			{
				num *= LKPKEOCIFAI.DPHCLOMKHLI.JLKOKAPIDMO;
			}
		}
		if (MPDOAMPKIBK >= 3)
		{
			num *= EGNFLHKEBBB.GJKMLANHGDD;
		}
		KFADOHJHCFD += Mathf.CeilToInt((float)num);
		PDJNODCCDOL();
	}

	private void CMMLPCGOJAG()
	{
		LKEEDEMKPMG = 0f;
		AKNKADGBNAI = 0;
		OGPFIBDEOMA = 0;
		FOADFLOJFAK = 0f;
		MPDOAMPKIBK = 0;
		KMNPJGCEEEG = 0;
		OHILGKNAPIA = 0u;
		JLLNCGGLPNF = false;
		AIKNALIFEJC = 0f;
		KFADOHJHCFD = 0;
		OOGLIPMIAKJ = 0;
		KLKFNOMIGCI = 0;
		MPHIOMIGLPA?.Kill();
		PDJNODCCDOL();
		MEIIFHIJFAF();
		AMKMJGGGFDJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		NBDJEHCKODH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FNALCBCFBAL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OGMAMEIPADH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OCGEKOBNMBA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EBJJKKPBHCD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HOFKBLMBCDG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		NBOLCAGPIJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ODDAPEMABAE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BJDKKBHOBPJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OHKAIAMIHAE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ALEJJDPEAIG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		NDKGGNILIGG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EKLHLCICAGO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		KODEBCGGHGH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		AIFPBNNHBPK?.AGHHMENBCAK(IDJOLHPECMD: true);
		BDKENCBCOFM(PEOLINLJEKJ, EIJJJNEBLLN: true);
		CIMJNMBNNBI = GLGNGHNPNMD.Prepare;
		MAOMFBCKOCF = false;
		CriWareAudioController.IMIOPINBCLD();
		CriWareAudioController.CurBGMLabel = string.Empty;
		CriWareAudioController.s_CurBGMCue = string.Empty;
		CriWareAudioController.s_CurBGMSheet = string.Empty;
		CGBMGEDJEOK.FHDBJEBELGP(FNLICOBCANL.DGDHLPECLNN);
	}

	private void EPOMKGDAIBB(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Up);
	}

	private void HGBPCEHPFIC(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Left, PHHEFGADGBK: false);
	}

	private void PDJNODCCDOL()
	{
		MJMIPKLNPOA.text = KFADOHJHCFD.ToString();
	}

	private void APKBDFEKGMM(GameObject PJIBLJBPEAO)
	{
		AGLNCOHJFDO(JLLONHJGFDF.Right);
	}

	private void FOBADHEPOJD()
	{
		JLLONHJGFDF eHNGHIJCLNM = JLLONHJGFDF.None;
		if (Input.GetKeyDown(KeyCode.UpArrow))
		{
			eHNGHIJCLNM = JLLONHJGFDF.Up;
		}
		else if (Input.GetKeyDown(KeyCode.DownArrow))
		{
			eHNGHIJCLNM = JLLONHJGFDF.Down;
		}
		else if (Input.GetKeyDown(KeyCode.LeftArrow))
		{
			eHNGHIJCLNM = JLLONHJGFDF.Left;
		}
		else if (Input.GetKeyDown(KeyCode.RightArrow))
		{
			eHNGHIJCLNM = JLLONHJGFDF.Right;
		}
		JLLONHJGFDF iACPDHILABB = JLLONHJGFDF.None;
		if (Input.GetKeyUp(KeyCode.UpArrow))
		{
			iACPDHILABB = JLLONHJGFDF.Up;
		}
		else if (Input.GetKeyUp(KeyCode.DownArrow))
		{
			iACPDHILABB = JLLONHJGFDF.Down;
		}
		else if (Input.GetKeyUp(KeyCode.LeftArrow))
		{
			iACPDHILABB = JLLONHJGFDF.Left;
		}
		else if (Input.GetKeyUp(KeyCode.RightArrow))
		{
			iACPDHILABB = JLLONHJGFDF.Right;
		}
		JALCOKAMDBL += Time.deltaTime;
		LILFMNDLIMG(eHNGHIJCLNM, iACPDHILABB);
	}

	private bool AIGJMBDOHNP(SkeletonGraphic PHJLHLHMGAD)
	{
		if (PHJLHLHMGAD == null || PHJLHLHMGAD.AnimationState == null)
		{
			return false;
		}
		TrackEntry current = PHJLHLHMGAD.AnimationState.GetCurrent(0);
		if (current != null && current.Animation != null)
		{
			return current.TrackTime < current.AnimationEnd;
		}
		return false;
	}

	private unsafe void JJFNFOJFEFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xAA*/;
	}

	private void HLCJMECBIEB()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			FNJOOFNNGHF();
			return;
		}
		JLLONHJGFDF aEBBPCIEGDJ = JLLONHJGFDF.None;
		if (Input.GetKeyDown(KeyCode.UpArrow))
		{
			aEBBPCIEGDJ = JLLONHJGFDF.Up;
		}
		else if (Input.GetKeyDown(KeyCode.DownArrow))
		{
			aEBBPCIEGDJ = JLLONHJGFDF.Down;
		}
		else if (Input.GetKeyDown(KeyCode.LeftArrow))
		{
			aEBBPCIEGDJ = JLLONHJGFDF.Left;
		}
		else if (Input.GetKeyDown(KeyCode.RightArrow))
		{
			aEBBPCIEGDJ = JLLONHJGFDF.Right;
		}
		AGLNCOHJFDO(aEBBPCIEGDJ);
		EKLHLCICAGO.interactable = OGPFIBDEOMA >= KDLMFKCEAAA.Count && !JLLNCGGLPNF;
	}

	private void BECGLGNGOJH()
	{
		MAMGGCCLBGH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MINCMHKAILB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ALEJJDPEAIG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		NBDJEHCKODH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FNALCBCFBAL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		CBPFHAKJKJD = LBJAMBJGDIO.localPosition;
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			JNDOPKDDEFL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			BIJEGFPKCGO.gameObject.SetActive(value: true);
			OJHAAMKPKDL();
		}
		else
		{
			JNDOPKDDEFL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			BIJEGFPKCGO.gameObject.SetActive(value: false);
		}
	}

	private void KPKEBCHICGE()
	{
		JBDGPGNPJLH?.OFCHJEBIIKP();
		JBDGPGNPJLH = null;
		OIINHCAFDON.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		INBICOKNFNI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LHFBIPJPMGI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		JKEDAFDLDJE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		LJKCCBAPOGK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		JLPNNLEKFLA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		NDKGGNILIGG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		EKLHLCICAGO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		EKLHLCICAGO.interactable = false;
		BJDKKBHOBPJ.GetComponent<Animator>().SetInteger("Switch", 0);
		HOONDKFFMPA.text = $"{AKNKADGBNAI + 1}/{LBHHGCNEBFE.Count}";
		LNCPODDFHAA(0f);
		EHNFHLGLJJB = LKPKEOCIFAI.ENHNKCCOFNF.GetDataById(LBHHGCNEBFE[AKNKADGBNAI]);
		KDLMFKCEAAA = Singleton<JAIIJHEMOBD>.Instance.HOIPCDGHNBJ(EHNFHLGLJJB.HJHMGAALBPF);
		for (int i = 0; i < NLAFDLPNPIF.Count; i++)
		{
			NLAFDLPNPIF.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < KDLMFKCEAAA.Count; j++)
		{
			if (NLAFDLPNPIF.Count <= j)
			{
				NLAFDLPNPIF.Add(new HCMIJCIBPBK(JKEDAFDLDJE.GHHMGPGKEBD(), LJKCCBAPOGK.GHHMGPGKEBD()));
			}
			HCMIJCIBPBK hCMIJCIBPBK = NLAFDLPNPIF.get_Item(j);
			hCMIJCIBPBK.PKBKGFGNFBL(KDLMFKCEAAA.get_Item(j));
			hCMIJCIBPBK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		CIMJNMBNNBI = GLGNGHNPNMD.DanceInput;
	}

	private FOLBOJMDAHA BIKILPNCOMM(float LLIDMJPNPGG, bool LNGFPOLKLOJ = false)
	{
		int num = Mathf.RoundToInt(LLIDMJPNPGG * 100f);
		KOKMIIMEEHO dPHCLOMKHLI = LKPKEOCIFAI.DPHCLOMKHLI;
		if (!LNGFPOLKLOJ && KMNPJGCEEEG >= dPHCLOMKHLI.FNHPELNEECD)
		{
			FOLBOJMDAHA fOLBOJMDAHA = BIKILPNCOMM(LLIDMJPNPGG, LNGFPOLKLOJ: true);
			if (fOLBOJMDAHA == FOLBOJMDAHA.Miss || fOLBOJMDAHA == FOLBOJMDAHA.Good)
			{
				LoggerHelper.Info("触发防菜===");
				if (num < dPHCLOMKHLI.COMDMCBHDHL[0])
				{
					num += (int)dPHCLOMKHLI.ECCEGFFJPMA;
					KMNPJGCEEEG = 0;
					if (num >= dPHCLOMKHLI.COMDMCBHDHL[0])
					{
						return FOLBOJMDAHA.Perfect;
					}
				}
				if (num > dPHCLOMKHLI.COMDMCBHDHL[1])
				{
					num += (int)dPHCLOMKHLI.ECCEGFFJPMA;
					KMNPJGCEEEG = 0;
					if (num <= dPHCLOMKHLI.COMDMCBHDHL[1])
					{
						return FOLBOJMDAHA.Perfect;
					}
				}
			}
		}
		if (num >= dPHCLOMKHLI.COMDMCBHDHL[0] && num <= dPHCLOMKHLI.COMDMCBHDHL[1])
		{
			return FOLBOJMDAHA.Perfect;
		}
		if (num >= dPHCLOMKHLI.KPOLOKIBCEK[0] && num <= dPHCLOMKHLI.KPOLOKIBCEK[1])
		{
			return FOLBOJMDAHA.Great;
		}
		if (num >= dPHCLOMKHLI.EELKHJANODP[0] && num <= dPHCLOMKHLI.EELKHJANODP[1])
		{
			return FOLBOJMDAHA.Good;
		}
		if (num >= dPHCLOMKHLI.DONHJHMDGID[0] && num <= dPHCLOMKHLI.DONHJHMDGID[1])
		{
			return FOLBOJMDAHA.Miss;
		}
		if (num >= dPHCLOMKHLI.HOHLDMIBHEA[0] && num <= dPHCLOMKHLI.HOHLDMIBHEA[1])
		{
			return FOLBOJMDAHA.None;
		}
		if (num >= dPHCLOMKHLI.AFBFDHGFIKB[0] && num <= dPHCLOMKHLI.AFBFDHGFIKB[1])
		{
			return FOLBOJMDAHA.Miss;
		}
		if (num >= dPHCLOMKHLI.MNJDGCDBFMK[0] && num <= dPHCLOMKHLI.MNJDGCDBFMK[1])
		{
			return FOLBOJMDAHA.Good;
		}
		return FOLBOJMDAHA.None;
	}

	private void MPCNKJNKGOL()
	{
		Singleton<JAIIJHEMOBD>.Instance.FFOEFGOHJIG(EBGHHMIKNKK);
		EGNFLHKEBBB = LKPKEOCIFAI.OEMLKFPICMB.GetDataById(AJAMHOKGIOH);
		FNLICOBCANL = LKPKEOCIFAI.DANCCDPBNBH.GetDataById(EBGHHMIKNKK);
		LBHHGCNEBFE = Singleton<JAIIJHEMOBD>.Instance.KOJCILHGHNE();
		GEKPOMBKEPK = LKPKEOCIFAI.BPNBFLAOOMJ.GetDataById(FNLICOBCANL.HCPPLFGBBAK);
		GLDBEIHEAIO = 0;
		OEJJHCBIFFB.Clear();
		for (int i = 0; i < LBHHGCNEBFE.Count; i++)
		{
			LLGGCJLFLMN dataById = LKPKEOCIFAI.ENHNKCCOFNF.GetDataById(LBHHGCNEBFE[i]);
			GLDBEIHEAIO += (int)dataById.OIPFNIDBHOP;
			OEJJHCBIFFB.Add((int)dataById.OIPFNIDBHOP);
		}
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(HKOJPDINBFE).onClick = IOAGGNJGDBK;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onDown = KMNECNPEJBH;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onDown = APKBDFEKGMM;
		MHCKECCEIAH.DCCGIKDBLPO(GBPJHNMCLBN).onDown = EPOMKGDAIBB;
		MHCKECCEIAH.DCCGIKDBLPO(IJEDPCPHBCC).onDown = PLOKECKOLBO;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onUp = HGBPCEHPFIC;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onUp = JMEBEOFJHPK;
		MHCKECCEIAH.DCCGIKDBLPO(GBPJHNMCLBN).onUp = DOCLOGDPOLH;
		MHCKECCEIAH.DCCGIKDBLPO(IJEDPCPHBCC).onUp = AADAKFGHBBA;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = FNJOOFNNGHF;
		PCHNICBJBHH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		Singleton<MessageSystemEx>.Instance.AddListener(41201u, GJJHCBGHKAL);
		Singleton<MessageSystemEx>.Instance.AddListener(41202u, MFMMHODEALJ);
	}

	private void KCKCIJGANPA()
	{
		MAOMFBCKOCF = false;
		CMMLPCGOJAG();
	}

	private void CDMODBNEDIC()
	{
		if (AKNKADGBNAI >= LBHHGCNEBFE.Count - 1)
		{
			OGMAMEIPADH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		AIKNALIFEJC += Time.deltaTime;
		if (AIKNALIFEJC >= (float)EHNFHLGLJJB.LFMOOFKPNOD)
		{
			CIMJNMBNNBI = GLGNGHNPNMD.DanceEnd;
			AIKNALIFEJC = 0f;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (Singleton<JAIIJHEMOBD>.Instance.LOKPMHELJCM(KCKCIJGANPA))
		{
			MAOMFBCKOCF = true;
		}
		else
		{
			CMMLPCGOJAG();
		}
	}

	private void BMBKDGOMFHM(JLLONHJGFDF AEBBPCIEGDJ, bool PHHEFGADGBK = true)
	{
		if (PHHEFGADGBK)
		{
			LILFMNDLIMG(AEBBPCIEGDJ, JLLONHJGFDF.None);
		}
		else
		{
			LILFMNDLIMG(JLLONHJGFDF.None, AEBBPCIEGDJ);
		}
	}

	[CompilerGenerated]
	private void BFCLIIEJDKF(object BLBAOLKJKLI)
	{
		CMMLPCGOJAG();
	}
}
