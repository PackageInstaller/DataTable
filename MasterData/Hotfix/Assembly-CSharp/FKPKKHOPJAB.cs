using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKPKKHOPJAB : IMACBEIAMOK.GGBGFEBMBIA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton EKLHLCICAGO;

	private RectTransform OMNMHKLLGGA;

	private RectTransform IOHAABFJBLH;

	private RectTransform BHPDBKEJIJM;

	private Animator HIDIMIOIHIF;

	private Animator OMDKBAENEKE;

	public GFPSHintContainer GOPOGIJPGOM;

	private GameObject EHGFPKKFOLB;

	private Vector3 INBDPOGOHHI;

	private Vector3 AGMPADCEHDD;

	private Vector3 NKCLCDODADM;

	private int FIFPCILIHAP;

	private HBLOAPNMMHD JKLMLNPNGKI;

	[CompilerGenerated]
	private IMACBEIAMOK.DPMHLJEOLEJ DOFHCHHOFCB__BackingField = IMACBEIAMOK.DPMHLJEOLEJ.Panel;

	public override IMACBEIAMOK.DPMHLJEOLEJ JPGAJPAOPHC
	{
		[CompilerGenerated]
		get
		{
			return DOFHCHHOFCB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			DOFHCHHOFCB__BackingField = value;
		}
	}

	private void NHLOMINDDPJ()
	{
		if (JKLMLNPNGKI.MIBCJKCDMDG() == null)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6012L).EIMFKKINHMG));
			return;
		}
		Singleton<BACPBJAAMDE>.Instance.OJCAFIFHGBG();
		Singleton<MessageSystemEx>.Instance.SendMessage(101145u, null);
		EHGFPKKFOLB.SetActive(value: false);
	}

	protected override void NADJLGBDPEA()
	{
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, HOLNGGADBOO, GOPOGIJPGOM);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		IFHCMLINJFP();
		EHGFPKKFOLB.SetActive(value: true);
		OBLFJLMNIND(ABMFGNDBCDL.NamePlate);
		uint num = (uint)(LCHDHKPOFMB as DNJBEJGCEKM).PGLIFEADPLM;
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(num);
		NCNLJOAEJGK nCNLJOAEJGK = IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(dataById.NKNFAGMNEIB.FIMGNCOJBGP);
		JKLMLNPNGKI = new HBLOAPNMMHD(nCNLJOAEJGK);
		HKGPJAKNMDP pAICNDDONKG = new HKGPJAKNMDP(1031);
		BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
		bACPBJAAMDE.IPKFIHBCGGK();
		bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.AoeSkillRange, DKEGFJLECIO.PGBAPHDPGAL(IMGJCKONECM.DKOAFMOOAJI.MGCCHLCECLO(), pAICNDDONKG, JKLMLNPNGKI, EBHFKAIGIJC));
		bACPBJAAMDE.BDPEEKGNCAP();
		CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.IIFMBBNKOKF, GCKPICGHAPN: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(221019u, "", Vector3.zero);
		Singleton<MessageSystemEx>.Instance.SendMessage(221020u, nCNLJOAEJGK.DNDDFBCEICN);
	}

	private void HEEMJDKGGIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is HKGPJAKNMDP hKGPJAKNMDP && hKGPJAKNMDP.IMMLAELBCLA == FIFPCILIHAP)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101143u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(101031u, false, true);
		}
	}

	protected void HOLNGGADBOO(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
		NHLOMINDDPJ();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Confirm");
		OMNMHKLLGGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftCursor");
		IOHAABFJBLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RightCursor");
		BHPDBKEJIJM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TopCursor");
		HIDIMIOIHIF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LeftScreenAnimator");
		OMDKBAENEKE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_RightScreenAnimator");
		GOPOGIJPGOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("PS_Define")?.GetComponent<GFPSHintContainer>();
	}

	protected override bool ENKPPBOPDPI(Vector2 CDNBFBNDOAL, int CBGFDCIAHJH)
	{
		float num = (float)Screen.width / 2f;
		float num2 = (float)Screen.height / 2f;
		int num3 = ((CDNBFBNDOAL.y < num2) ? Random.Range(-42, -202) : Random.Range(42, 202));
		OMNMHKLLGGA.DOLocalMove(INBDPOGOHHI + new Vector3(0f, num3, 0f), 0.5f);
		IOHAABFJBLH.DOLocalMove(AGMPADCEHDD + new Vector3(0f, num3, 0f), 0.5f);
		int num4 = ((CDNBFBNDOAL.x < num) ? Random.Range(50, 200) : Random.Range(-50, -200));
		BHPDBKEJIJM.DOLocalMove(NKCLCDODADM + new Vector3(num4, 0f, 0f), 0.5f);
		HIDIMIOIHIF.Play("Effect");
		OMDKBAENEKE.Play("Effect");
		return true;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		EHGFPKKFOLB = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("CombatTacticSkillPanel.prefab");
		EHGFPKKFOLB.SetActive(value: false);
		CABFAEFNFJI(EHGFPKKFOLB.transform);
		GameObject gameObject = GameObject.Find("Canvas/BattleUI");
		EHGFPKKFOLB.transform.SetParent(gameObject.transform, worldPositionStays: false);
		INBDPOGOHHI = OMNMHKLLGGA.localPosition;
		AGMPADCEHDD = IOHAABFJBLH.localPosition;
		NKCLCDODADM = BHPDBKEJIJM.localPosition;
		EKLHLCICAGO.onClick.RemoveAllListeners();
		EKLHLCICAGO.onClick.AddListener(NHLOMINDDPJ);
		Singleton<MessageSystemEx>.Instance.AddListener(15002u, HEEMJDKGGIL);
	}

	private void EBHFKAIGIJC(List<GEDOJPFMCMG> KKNBPGHEONO)
	{
		if (KKNBPGHEONO == null)
		{
			return;
		}
		foreach (GEDOJPFMCMG item in KKNBPGHEONO)
		{
			if (item.HPMLIOLJFFH != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
			{
				OGAHJJLDFAI.BLNKBJBNAPD(item);
			}
		}
	}

	public override void OONPKLNIDAK(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EHGFPKKFOLB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(15002u, HEEMJDKGGIL);
	}
}
