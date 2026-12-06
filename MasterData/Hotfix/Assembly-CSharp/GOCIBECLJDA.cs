using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOCIBECLJDA
{
	public enum LKMBJIJPDKA
	{
		Normal,
		Using,
		NoNum,
		NoUse,
		Draging,
		DragingNormal
	}

	[CompilerGenerated]
	private sealed class JLGHBBKPCEK
	{
		public OIJFLKHENML itemConf;

		public JLGHBBKPCEK()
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

		internal void IONALCKIEOG()
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemConf, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
		}
	}

	private uint PJKJJMPGAJL;

	private MJHJCPICCOD JCFKEMMDOMP;

	private KCFIPHHEONJ FCCAIMEGIKH;

	private TweenerCore<Vector3, Vector3, VectorOptions> NPCHHNHDMCO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private DragHelper DINOOCLAJBG;

	private Text HFNPHAELKID;

	private Text IFAJHKBKGHB;

	private Text ALECGJNLLNK;

	private Button EKOHMAECCPM;

	private Text IDELPIJMEEI;

	private Animator LCDDMCDNCBG;

	private Text CFAIMJBBEGG;

	private Button LHPNPAALGIK;

	private Text LNHCHHAPOEN;

	private RectTransform JKBHAPHJNLB;

	private RectTransform FIDBMIPPFON;

	public void LPPAJJGAGKC(int JFDBEBMJNEE, LKMBJIJPDKA DCNCKLOKFJM)
	{
		LNHCHHAPOEN.text = (JFDBEBMJNEE + 1).ToString();
		Vector2 anchoredPosition = IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition;
		anchoredPosition.x = 476f;
		anchoredPosition.y = FCCAIMEGIKH.GDMEHLILANI(JFDBEBMJNEE);
		IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
		switch (DCNCKLOKFJM)
		{
		case LKMBJIJPDKA.Normal:
		case LKMBJIJPDKA.DragingNormal:
			LCDDMCDNCBG.SetInteger("Switch", 0);
			break;
		case LKMBJIJPDKA.Using:
			LCDDMCDNCBG.SetInteger("Switch", 1);
			IDELPIJMEEI.text = HOMJKCMHFCE.OEFJKLGKDEC(820039);
			break;
		case LKMBJIJPDKA.NoNum:
			LCDDMCDNCBG.SetInteger("Switch", 2);
			CFAIMJBBEGG.text = HOMJKCMHFCE.OEFJKLGKDEC(820038);
			break;
		case LKMBJIJPDKA.NoUse:
			LCDDMCDNCBG.SetInteger("Switch", 2);
			CFAIMJBBEGG.text = HOMJKCMHFCE.OEFJKLGKDEC(820037);
			break;
		case LKMBJIJPDKA.Draging:
			LCDDMCDNCBG.SetInteger("Switch", 3);
			break;
		}
		GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(PJKJJMPGAJL);
		EKOHMAECCPM.transform.parent.KJKHOEOBEPE(dataById.JGAEACFOCNA != 0 && DCNCKLOKFJM != LKMBJIJPDKA.DragingNormal && DCNCKLOKFJM != LKMBJIJPDKA.Draging);
	}

	private void EKIBEEIGBDK(PointerEventData DMLAAAJAFLL, Vector3 OEEPKDMMFMA)
	{
		FCCAIMEGIKH.LLOGDGPNFNJ(PJKJJMPGAJL);
	}

	public void PFCMEJCNCJO(int HCFNMLPNLHF)
	{
		LNHCHHAPOEN.text = (HCFNMLPNLHF + 1).ToString();
	}

	public void BFGDLCJNHGK()
	{
		PKBKGFGNFBL(PJKJJMPGAJL);
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA)
	{
		JLGHBBKPCEK CS_0024_003C_003E8__locals4 = new JLGHBBKPCEK();
		PJKJJMPGAJL = KOKKEMABOMA;
		CS_0024_003C_003E8__locals4.itemConf = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		JCFKEMMDOMP.AGBIEHDPONB(CS_0024_003C_003E8__locals4.itemConf, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals4.itemConf, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
		}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(KOKKEMABOMA);
		HFNPHAELKID.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals4.itemConf.MOLMKCBPIAH);
		IFAJHKBKGHB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
		ALECGJNLLNK.text = ((dataById.JGAEACFOCNA == 0) ? "∞" : Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L).ToString());
		FIDBMIPPFON.KJKHOEOBEPE(Singleton<CHBCOICEBKF>.Instance.MBJLCCMOIJI(KOKKEMABOMA));
	}

	public GOCIBECLJDA(Transform IIHMKDNGOAA, KCFIPHHEONJ OJMLHKKLGBF)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = OJMLHKKLGBF;
		EKOHMAECCPM.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportAmmoComposeDialog, PJKJJMPGAJL, 0u, FCCAIMEGIKH.HFAKLOGEFPC);
		});
		JCFKEMMDOMP = new MJHJCPICCOD(LHPNPAALGIK.transform);
		DINOOCLAJBG.onBeginDrag = EKIBEEIGBDK;
		DINOOCLAJBG.onEndDrag = CHKFJFMADJO;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DINOOCLAJBG = EBPOFLJGDIC.GMBACJEEACH<DragHelper>("mDragHelper_BtnDrag");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		IFAJHKBKGHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextContent");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EKOHMAECCPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnIncrease");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		LCDDMCDNCBG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrSupportAmmunitionAssemblyItem");
		CFAIMJBBEGG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag_Grey");
		LHPNPAALGIK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpIcon");
		LNHCHHAPOEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Index");
		JKBHAPHJNLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DragHL");
		FIDBMIPPFON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Auto");
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportAmmoComposeDialog, PJKJJMPGAJL, 0u, FCCAIMEGIKH.HFAKLOGEFPC);
	}

	public void PDPOEGBNICF(int JFDBEBMJNEE)
	{
		LNHCHHAPOEN.text = (JFDBEBMJNEE + 1).ToString();
		NPCHHNHDMCO?.Kill();
		float num = FCCAIMEGIKH.GDMEHLILANI(JFDBEBMJNEE);
		NPCHHNHDMCO = IIOABMACGMK.DOLocalMoveY(num + 167f, 0.2f).SetAutoKill(autoKillOnCompletion: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		NPCHHNHDMCO?.Kill();
	}

	private void CHKFJFMADJO(PointerEventData DMLAAAJAFLL, Vector3 OEEPKDMMFMA)
	{
		FCCAIMEGIKH.FIKBFIPGNJJ();
	}
}
