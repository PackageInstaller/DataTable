using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FJCENKHEPAK
{
	[CompilerGenerated]
	private uint DKOBJKHPGDK__BackingField;

	private LayoutElement JKGFILGFJEF;

	private AJKNCHEJGEA INAFIINNHDI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HKBGGDMJFKF;

	private Text IIGHIFGANLL;

	private Text ALECGJNLLNK;

	private Animator CBJMDHGMBPB;

	public uint JJDBINEHHEK
	{
		[CompilerGenerated]
		get
		{
			return DKOBJKHPGDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKOBJKHPGDK__BackingField = value;
		}
	}

	[CompilerGenerated]
	private void BHKIKHJPJJE(object BPHHALPPCME)
	{
		IJGHNMOIMIA();
	}

	public FJCENKHEPAK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JKGFILGFJEF = IIHMKDNGOAA.GetComponent<LayoutElement>();
	}

	public void MHEEICBDOEE()
	{
		INAFIINNHDI?.OFCHJEBIIKP();
		INAFIINNHDI = null;
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void BNMIMODLHDJ()
	{
		HKBGGDMJFKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void PKBKGFGNFBL(uint MGGLMBMIOLE, bool CNNFNHEDIBM)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		JJDBINEHHEK = MGGLMBMIOLE;
		if (ALECGJNLLNK != null)
		{
			ALECGJNLLNK.text = MGGLMBMIOLE.ToString();
		}
		HKBGGDMJFKF.KJKHOEOBEPE(CNNFNHEDIBM);
	}

	public void IJGHNMOIMIA()
	{
		if (CBJMDHGMBPB != null)
		{
			CBJMDHGMBPB.SetBool("Now", value: true);
		}
		if (ALECGJNLLNK != null)
		{
			ALECGJNLLNK.text = $"Lv.{JJDBINEHHEK}";
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HKBGGDMJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNow");
		IIGHIFGANLL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNow");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CBJMDHGMBPB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESScienceLvItem");
	}

	public void JKDLKCHHEPE()
	{
		if (CBJMDHGMBPB != null)
		{
			CBJMDHGMBPB.SetBool("Now", value: false);
		}
		if (ALECGJNLLNK != null)
		{
			ALECGJNLLNK.text = JJDBINEHHEK.ToString();
		}
	}

	public float OIHEOPDMIIO()
	{
		if (JKGFILGFJEF != null)
		{
			return JKGFILGFJEF.minWidth;
		}
		return ((RectTransform)IIOABMACGMK).rect.width;
	}

	public void MHHAIOOLKFK()
	{
		INAFIINNHDI?.OFCHJEBIIKP();
		INAFIINNHDI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			IJGHNMOIMIA();
		});
	}

	public void PNKHBCMAHLG(float FGCMPAFPBJP)
	{
		if (JKGFILGFJEF != null)
		{
			JKGFILGFJEF.minWidth = FGCMPAFPBJP;
			JKGFILGFJEF.preferredWidth = FGCMPAFPBJP;
		}
		else if (IIOABMACGMK is RectTransform rectTransform)
		{
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, FGCMPAFPBJP);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
