using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBBNEEABGOF
{
	private uint[] OGMEJLHNJIM;

	private List<ELFHGMIKNKC> BOIPBOMNJDE = new List<ELFHGMIKNKC>();

	private AJKNCHEJGEA DEPDHNIBCJB;

	private int LEBLNKIAIOG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Image JPNDGCOGIOJ;

	private Image EAOPPNEGODN;

	private AnimationKeyFrameEvent FFLBIHPFHCD;

	public PBBNEEABGOF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void ABEBJHMCAMM()
	{
		KNLOEPNJDIK.SetInteger("Switch", 1);
		float pBJNMIALFIJ = (float)KNLOEPNJDIK.JKJOPJLNFIP("Ani_ActivityTourSlotsReels_1");
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnSlotsReelEnd, null, null);
		});
	}

	public void IGFDOPEKPMO(string PAAGKCEAOCH)
	{
		int num = int.Parse(PAAGKCEAOCH);
		uint num2 = OGMEJLHNJIM[num];
		if (num % 2 == 1)
		{
			EJMPIEMBIFP dataById = LKPKEOCIFAI.DABJGLNLOIL.GetDataById(num2);
			JPNDGCOGIOJ.NOKAKOLECDM(APCFNMEIDEM.IIJIOGDLGDF(dataById.KOEOHACHIOF));
		}
		else if (num % 2 == 0)
		{
			EJMPIEMBIFP dataById2 = LKPKEOCIFAI.DABJGLNLOIL.GetDataById(num2);
			EAOPPNEGODN.NOKAKOLECDM(APCFNMEIDEM.IIJIOGDLGDF(dataById2.KOEOHACHIOF));
		}
	}

	public void GNPBBHMMAKN(int JFDBEBMJNEE, List<uint> KJINGCOFNIN, uint MFOCAAJJLOH, uint MAEBJFNGJKB, int INBEPFFJIJG)
	{
		LEBLNKIAIOG = JFDBEBMJNEE;
		OGMEJLHNJIM = BPEABJHNNOE.FNHFFNCOGOI(KJINGCOFNIN, MFOCAAJJLOH, MAEBJFNGJKB, INBEPFFJIJG);
		EJMPIEMBIFP dataById = LKPKEOCIFAI.DABJGLNLOIL.GetDataById(MFOCAAJJLOH);
		EAOPPNEGODN.NOKAKOLECDM(APCFNMEIDEM.IIJIOGDLGDF(dataById.KOEOHACHIOF));
		KNLOEPNJDIK.SetInteger("Switch", 0);
		FFLBIHPFHCD.onAnimationEvent = IGFDOPEKPMO;
	}

	public void MHEEICBDOEE()
	{
		foreach (ELFHGMIKNKC item in BOIPBOMNJDE)
		{
			item.OFCHJEBIIKP();
		}
		BOIPBOMNJDE = null;
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
			DEPDHNIBCJB = null;
		}
	}

	public void OCFOHBHOBPH()
	{
		KNLOEPNJDIK.SetInteger("Switch", 2);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		JPNDGCOGIOJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon0");
		EAOPPNEGODN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon1");
		FFLBIHPFHCD = EBPOFLJGDIC.GMBACJEEACH<AnimationKeyFrameEvent>("mAnimationKeyFrameEvent_ActivityTourSlotsReelsItem");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
