using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MNFOJCIAPDF
{
	public DNHBOFKLGFI DOOKDDOEPED;

	public uint PKKBGPMCCOA;

	public uint OFJABDAKEHP;

	private PGHHLLCJJJH DBFNPPNBMAB;

	private FCHBBIOKNLE FMLLEMBLDKL;

	private INFPEFNEJMB LOKACAMGGJJ;

	public AOCNCHBALPK OINMKHGNNJB;

	private bool AOJNBNDLALA;

	public bool OLNJLCGMCGL;

	public string JBJLMBFMCAF;

	private Image EFHOGDBJDNA;

	private Action<MNFOJCIAPDF> DALNIJFAHFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private Text GAPBBEOBNKF;

	private RectTransform AEOKFBCKIPD;

	private RectTransform JOHALNGGNLA;

	private Text DCLHIBHKHKB;

	private Image ONEFDABAODP;

	private Image KAJMOBOFDBA;

	private Image EFCJFJFDCOO;

	private Image NCPCJGEHPPM;

	private Image OJFIEMEMNGM;

	private RectTransform BJBMLPGCAHJ;

	private Image FOBCCEGPHCE;

	private RectTransform DEMECNJKOCD;

	private RectTransform ENOCCJNCOLM;

	private RectTransform DMPNJHNNOCI;

	private RectTransform MABEEBAJKHB;

	private Image DHAIJNHGOKM;

	private Outline FHPFHBJIKFP;

	public void PKBKGFGNFBL(DNHBOFKLGFI DOOKDDOEPED, uint PKKBGPMCCOA, uint OFJABDAKEHP, int JFDBEBMJNEE, bool HPACDJGFHPC, Action<MNFOJCIAPDF> DALNIJFAHFB)
	{
		this.DOOKDDOEPED = DOOKDDOEPED;
		this.PKKBGPMCCOA = PKKBGPMCCOA;
		this.OFJABDAKEHP = OFJABDAKEHP;
		this.DALNIJFAHFB = DALNIJFAHFB;
		DBFNPPNBMAB = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		if (DBFNPPNBMAB == null)
		{
			return;
		}
		FMLLEMBLDKL = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(OFJABDAKEHP);
		if (FMLLEMBLDKL == null)
		{
			return;
		}
		LOKACAMGGJJ = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(PKKBGPMCCOA);
		if (LOKACAMGGJJ == null)
		{
			return;
		}
		OINMKHGNNJB = LOKACAMGGJJ.JGEPCCONAPJ(OFJABDAKEHP);
		if (OINMKHGNNJB == null)
		{
			return;
		}
		BJELBPNBMGF.LBBOEIIJKMO(GAPBBEOBNKF, DBFNPPNBMAB.MJAIBEPKPJB);
		BJELBPNBMGF.LBBOEIIJKMO(DCLHIBHKHKB, DBFNPPNBMAB.FPLOIOMFLBJ);
		BJELBPNBMGF.LBBOEIIJKMO(FHPFHBJIKFP, DBFNPPNBMAB.KHKKMFEKMCP);
		GAPBBEOBNKF.text = JPKBLHJDOAI.MEKONCAOKFG(FMLLEMBLDKL.LBACEJLBDNO);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Lobby/Party/" + OINMKHGNNJB.LFCEIDHJLBJ.KLJOPNGEKIC + "_S");
		BJBMLPGCAHJ.KJKHOEOBEPE(OINMKHGNNJB.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed);
		DMPNJHNNOCI.KJKHOEOBEPE(JFDBEBMJNEE == 0);
		JOHALNGGNLA.KJKHOEOBEPE(!HPACDJGFHPC);
		if (!HPACDJGFHPC)
		{
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Lobby/BezierCurve.prefab", IIOABMACGMK);
			EFHOGDBJDNA = gameObject.GetComponent<Image>();
			RectTransform rectTransform = gameObject.AJCPPGBMDJO();
			if (JFDBEBMJNEE == 0)
			{
				rectTransform.transform.position = DEMECNJKOCD.transform.position;
				rectTransform.sizeDelta = new Vector2(102f, 0.01f);
			}
			else
			{
				rectTransform.transform.position = AEOKFBCKIPD.transform.position;
				rectTransform.sizeDelta = new Vector2(132f, 0.01f);
			}
			Vector3 position = rectTransform.transform.position;
			position.y += 0.03f;
			rectTransform.transform.position = position;
		}
		ONEFDABAODP.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyParty_PlotPanel_ItemBgS");
		KAJMOBOFDBA.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyParty_PlotPanel_Sel");
		EFCJFJFDCOO.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyParty_PlotPanel_Tag2");
		NCPCJGEHPPM.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyParty_PlotPanel_Tag1");
		OJFIEMEMNGM.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyParty_PlotPanel_HL");
		DHAIJNHGOKM.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + DBFNPPNBMAB.DJHKCIMONGH + "/Img_LobbyPartyPlotPanel_LockBg");
		EAHNHAFKGJD();
		if (OLNJLCGMCGL)
		{
			MABEEBAJKHB.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool jLDANEKNAAH = false;
		foreach (uint item in LKPKEOCIFAI.FCFGMNMKBNK.GetDataById(OFJABDAKEHP).OMLLHNECHED)
		{
			IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(item);
			if (dataById.MEOBLINMHAE == 1 || dataById.MEOBLINMHAE == 2 || dataById.MEOBLINMHAE == 3)
			{
				string[] array = dataById.GKDNIPBPBFM.Split(':');
				if (array.Length != 0 && uint.TryParse(array[0], out var result) && DBFNPPNBMAB.MHPJKALLJHA.Contains(result))
				{
					jLDANEKNAAH = true;
					break;
				}
			}
		}
		MABEEBAJKHB.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void Update()
	{
		if (AOJNBNDLALA && OINMKHGNNJB != null)
		{
			if (OINMKHGNNJB.GLLPFMAIMAG - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= 0)
			{
				AOJNBNDLALA = false;
				DOOKDDOEPED?.EAHNHAFKGJD();
			}
			else
			{
				MCBEBOIMGCK();
			}
		}
	}

	[CompilerGenerated]
	private void EKAHNKMHIPF(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke(this);
	}

	public void MHEEICBDOEE()
	{
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public MNFOJCIAPDF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DALNIJFAHFB?.Invoke(this);
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		AEOKFBCKIPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DotR");
		JOHALNGGNLA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDotR");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ONEFDABAODP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Frame");
		KAJMOBOFDBA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgFrame");
		EFCJFJFDCOO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NameBgLock");
		NCPCJGEHPPM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NameBgNromal");
		OJFIEMEMNGM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgFrame_1");
		BJBMLPGCAHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinished");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		DEMECNJKOCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DotFrist");
		ENOCCJNCOLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot");
		DMPNJHNNOCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormalR");
		MABEEBAJKHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_KeyOptions");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		FHPFHBJIKFP = EBPOFLJGDIC.GMBACJEEACH<Outline>("mOutline_Name");
	}

	private void MCBEBOIMGCK()
	{
		JBJLMBFMCAF = HOMJKCMHFCE.OEFJKLGKDEC(240133, NJLJGIPKOMP.DPNHHMCGAOC(OINMKHGNNJB.GLLPFMAIMAG));
		DCLHIBHKHKB.text = JBJLMBFMCAF;
	}

	public void EAHNHAFKGJD()
	{
		if (EFHOGDBJDNA != null)
		{
			if (OINMKHGNNJB != null && OINMKHGNNJB.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed)
			{
				EFHOGDBJDNA.material.color = OGHFECDKBND.JPDCCPKBBJJ("d5b583");
			}
			else
			{
				EFHOGDBJDNA.material.color = OGHFECDKBND.JPDCCPKBBJJ("5b5b5b");
			}
		}
		OLNJLCGMCGL = true;
		JBJLMBFMCAF = "";
		if (LOKACAMGGJJ != null && OINMKHGNNJB != null && FMLLEMBLDKL != null)
		{
			if (!OINMKHGNNJB.EJEFHADAPBL())
			{
				AOJNBNDLALA = true;
				MCBEBOIMGCK();
			}
			else
			{
				AOCNCHBALPK aOCNCHBALPK = LOKACAMGGJJ.JGEPCCONAPJ(OINMKHGNNJB.PPOPEMICMGO);
				if (aOCNCHBALPK == null || aOCNCHBALPK.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Completed)
				{
					OLNJLCGMCGL = false;
					JBJLMBFMCAF = JPKBLHJDOAI.MEKONCAOKFG(FMLLEMBLDKL.IAIJNOLCJLE);
				}
				else
				{
					JBJLMBFMCAF = HOMJKCMHFCE.OEFJKLGKDEC(802010);
				}
				DCLHIBHKHKB.text = JBJLMBFMCAF;
			}
		}
		BDOHHLOOFPP.SetBool("Locked", OLNJLCGMCGL);
	}
}
