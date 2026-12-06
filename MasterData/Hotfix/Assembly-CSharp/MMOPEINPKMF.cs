using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMOPEINPKMF
{
	private uint GLMHFKJLMDP;

	private AJKNCHEJGEA IGGJIGCDGHA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image AGOKBDPADPF;

	private Animator JEDLHNFAABE;

	private RectTransform HDHNCOKCCIL;

	private RectTransform NCHBMDOMGEG;

	public void MPMFKFDPKNM(int INBEPFFJIJG, int ECPEOJKNEBC)
	{
		AGOKBDPADPF.fillAmount = 0f;
		NCHBMDOMGEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		HDHNCOKCCIL.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		JEDLHNFAABE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyLoveVowItem");
		HDHNCOKCCIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Present");
		NCHBMDOMGEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Vow");
	}

	public MMOPEINPKMF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AOEHIHKMOKG(int INBEPFFJIJG, int ECPEOJKNEBC)
	{
		AGOKBDPADPF.fillAmount = (float)INBEPFFJIJG / (float)ECPEOJKNEBC;
		NCHBMDOMGEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		HDHNCOKCCIL.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void BILNDKEKBPH(object BPHHALPPCME)
	{
		if (IIOABMACGMK == null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		else
		{
			PKBKGFGNFBL(GLMHFKJLMDP);
		}
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		this.GLMHFKJLMDP = GLMHFKJLMDP;
		bool item = Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(GLMHFKJLMDP).hasMax;
		int num = Singleton<IPBMGBAOIHH>.Instance.OFICAGNHCAO(GLMHFKJLMDP);
		int num2 = Singleton<IPBMGBAOIHH>.Instance.PNMALGNIKPF();
		if (item)
		{
			num = Singleton<IPBMGBAOIHH>.Instance.JPLKFLEEIIJ(num);
			num2 = Singleton<IPBMGBAOIHH>.Instance.JPLKFLEEIIJ(num2);
			MPMFKFDPKNM(num, num2);
		}
		else
		{
			AOEHIHKMOKG(num, num2);
		}
		if (IGGJIGCDGHA != null)
		{
			return;
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (IIOABMACGMK == null)
			{
				IGGJIGCDGHA.OFCHJEBIIKP();
				IGGJIGCDGHA = null;
			}
			else
			{
				PKBKGFGNFBL(this.GLMHFKJLMDP);
			}
		}, null, -1);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
