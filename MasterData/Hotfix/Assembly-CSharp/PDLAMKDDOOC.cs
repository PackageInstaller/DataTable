using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDLAMKDDOOC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OPMCAAFEACI;

	private RectTransform IMMJFLDAPLO;

	private RectTransform NDKDJMEBOGA;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private SmoothMask ECLBFBOBKBO;

	private SmoothMask JMKEAIPPAFA;

	private SmoothMask NAEOCHBEPHK;

	private Text CACFOENHGOB;

	private Animator EOBHELMIIEL;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int APHANDKEJDG, int ODDJFLOFBKC, int NOLCHEOIOGG, int KFFADGEBFCD, bool OAONPMIMEJA)
	{
		LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(KFFADGEBFCD);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		int num = ODDJFLOFBKC.CompareTo(APHANDKEJDG);
		NDKDJMEBOGA.KJKHOEOBEPE(OAONPMIMEJA);
		ALECGJNLLNK.text = $"<color=#efefef>{APHANDKEJDG}</color><color=#c9c8ce>/{NOLCHEOIOGG}</color>";
		OPMCAAFEACI.KJKHOEOBEPE(!OAONPMIMEJA && num > 0);
		IMMJFLDAPLO.KJKHOEOBEPE(!OAONPMIMEJA && num < 0);
		string arg = ((num > 0) ? "26BACC" : "FF5E41");
		CACFOENHGOB.text = $"<color=#{arg}>{ODDJFLOFBKC}</color><color=#c9c8ce>/{NOLCHEOIOGG}</color>";
		EOBHELMIIEL.SetBool("Bool", num == 0);
		AnimatorStateInfo currentAnimatorStateInfo = EOBHELMIIEL.GetCurrentAnimatorStateInfo(0);
		EOBHELMIIEL.Play(currentAnimatorStateInfo.fullPathHash, 0, 0f);
		if (num == 0)
		{
			NAEOCHBEPHK.FillAmount = (float)ODDJFLOFBKC / (float)NOLCHEOIOGG;
			ECLBFBOBKBO.FillAmount = 0f;
			JMKEAIPPAFA.FillAmount = 0f;
		}
		else if (num > 0)
		{
			ECLBFBOBKBO.FillAmount = 0f;
			NAEOCHBEPHK.FillAmount = (float)APHANDKEJDG / (float)NOLCHEOIOGG;
			JMKEAIPPAFA.FillAmount = (float)ODDJFLOFBKC / (float)NOLCHEOIOGG;
		}
		else
		{
			ECLBFBOBKBO.FillAmount = (float)APHANDKEJDG / (float)NOLCHEOIOGG;
			NAEOCHBEPHK.FillAmount = (float)ODDJFLOFBKC / (float)NOLCHEOIOGG;
			JMKEAIPPAFA.FillAmount = 0f;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PDLAMKDDOOC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
		IMMJFLDAPLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Down");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ECLBFBOBKBO = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar1Down");
		JMKEAIPPAFA = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar2Up");
		NAEOCHBEPHK = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar3");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}
}
