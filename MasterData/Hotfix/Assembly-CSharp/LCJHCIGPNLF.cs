using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LCJHCIGPNLF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EHCMNFFFKPK;

	private Text MKPNIMBEHGA;

	private Animator EOBHELMIIEL;

	private Image LBHEJMDLBEI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EHCMNFFFKPK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Option");
		MKPNIMBEHGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Per");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
	}

	public LCJHCIGPNLF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void JCPAMPBACBB(CFOGLNCPGHF DMLAAAJAFLL, OJDEJMLFBJN NDPOONIEMHK, int LMOJOLOLOCJ)
	{
		AGHHMENBCAK(NDPOONIEMHK.HDDDFMNPHDD.Count > LMOJOLOLOCJ);
		if (NDPOONIEMHK.HDDDFMNPHDD.Count > LMOJOLOLOCJ)
		{
			uint num = NDPOONIEMHK.HDDDFMNPHDD[LMOJOLOLOCJ];
			if (LMOJOLOLOCJ == 0)
			{
				EHCMNFFFKPK.text = NDPOONIEMHK.HKPNEIEPGOF.EFBNCCHMFCE;
			}
			if (LMOJOLOLOCJ == 1)
			{
				EHCMNFFFKPK.text = NDPOONIEMHK.EODNFGEALAM.EFBNCCHMFCE;
			}
			if (LMOJOLOLOCJ == 2)
			{
				EHCMNFFFKPK.text = NDPOONIEMHK.ENCPOGELHHH.EFBNCCHMFCE;
			}
			DMLAAAJAFLL.PNMKGBPCOEM.TryGetValue(num, out var value);
			if (DMLAAAJAFLL.BNGMEMKFBKJ <= 0)
			{
				MKPNIMBEHGA.text = "?";
			}
			else
			{
				MKPNIMBEHGA.text = value.ToString();
			}
			EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
			EOBHELMIIEL.SetBool("Sel", num == DMLAAAJAFLL.BNGMEMKFBKJ);
			string text = "";
			if (LMOJOLOLOCJ == 0)
			{
				text = NDPOONIEMHK.ABMLBCGGJEH;
			}
			if (LMOJOLOLOCJ == 1)
			{
				text = NDPOONIEMHK.EEJLBAIBKED;
			}
			if (LMOJOLOLOCJ == 2)
			{
				text = NDPOONIEMHK.ACBCOBMCLGE;
			}
			if (!string.IsNullOrEmpty(text))
			{
				uint num2 = uint.Parse(text.Split(':')[0]);
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num2);
				LBHEJMDLBEI.sprite = Singleton<JIHMNDGPNMF>.Instance.NGOEMBEOPEN("Avatar_Half_" + dataById.KDOFGHLOOCC);
			}
		}
	}
}
