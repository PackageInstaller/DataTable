using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JABKMOBAKDN
{
	[CompilerGenerated]
	private uint DKOBJKHPGDK__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FNJLCPOMDEG;

	private Text DIIADCJLHJB;

	private Animator KNLOEPNJDIK;

	private LayoutElement BMHOAILIDPK;

	private RectTransform BLDJJFDKDJN;

	private RectTransform HAFMJHEIHJK;

	private RectTransform LPJNLIKOLBJ;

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

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void MHHAIOOLKFK()
	{
		IJGHNMOIMIA(HFEMJJCELEG: true);
	}

	public void JKDLKCHHEPE()
	{
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetBool("White", value: false);
		}
	}

	public JABKMOBAKDN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public float OIHEOPDMIIO()
	{
		if (BMHOAILIDPK != null)
		{
			return BMHOAILIDPK.minWidth;
		}
		return ((RectTransform)IIOABMACGMK).rect.width;
	}

	public void PKBKGFGNFBL(uint MGGLMBMIOLE)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		JJDBINEHHEK = MGGLMBMIOLE;
		string text = MGGLMBMIOLE.ToString("D2");
		if (FNJLCPOMDEG != null)
		{
			FNJLCPOMDEG.text = text;
		}
		if (DIIADCJLHJB != null)
		{
			DIIADCJLHJB.text = text;
		}
	}

	public void PNKHBCMAHLG(float FGCMPAFPBJP)
	{
		if (BMHOAILIDPK != null)
		{
			BMHOAILIDPK.minWidth = FGCMPAFPBJP;
			BMHOAILIDPK.preferredWidth = FGCMPAFPBJP;
		}
		else if (IIOABMACGMK is RectTransform rectTransform)
		{
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, FGCMPAFPBJP);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FNJLCPOMDEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sel");
		DIIADCJLHJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnSel");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BMHOAILIDPK = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement_ChrWeaponLevelUpAimLevelItem");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		HAFMJHEIHJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextLv");
		LPJNLIKOLBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSquare");
	}

	public void IJGHNMOIMIA(bool HFEMJJCELEG = false)
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.SetBool("White", value: true);
			if (HFEMJJCELEG)
			{
				KNLOEPNJDIK.Play("White_T", 0, 1f);
				KNLOEPNJDIK.Update(0f);
			}
		}
	}

	public void BNMIMODLHDJ()
	{
		FNJLCPOMDEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		DIIADCJLHJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BLDJJFDKDJN.KJKHOEOBEPE(JLDANEKNAAH: false);
		HAFMJHEIHJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		LPJNLIKOLBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
