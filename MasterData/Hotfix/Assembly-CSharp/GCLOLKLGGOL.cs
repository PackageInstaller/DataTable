using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCLOLKLGGOL
{
	private static readonly int KNKKOPDOCHJ = Animator.StringToHash("UnLock");

	private uint KKOMPLKMGML;

	private bool EKNLLAFOOKK;

	private Action LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton CLENCHNLPPG;

	private RectTransform HCCCMKBBEIF;

	private Animator JGLALPOMFHP;

	public GCLOLKLGGOL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DLOFEACKEEJ();
		GHFBIPNAGJM(COCGMCBLMKI: true);
		GJAAJCJAKJJ(MLAEJJNBIAI: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CLENCHNLPPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrTalentLvItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		JGLALPOMFHP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrTalentLvItem");
	}

	public void FJCKNDEFDKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public void GHFBIPNAGJM(bool COCGMCBLMKI)
	{
		CLENCHNLPPG.interactable = COCGMCBLMKI;
	}

	public void LIECKMJFODD(bool KAANMKINCBF)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(KAANMKINCBF);
		RectTransform hCCCMKBBEIF = HCCCMKBBEIF;
		if ((object)hCCCMKBBEIF != null)
		{
			Transform parent = hCCCMKBBEIF.parent;
			if ((object)parent != null)
			{
				parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	public void KOABEMLGAEJ()
	{
		JGLALPOMFHP.SetBool(KNKKOPDOCHJ, EKNLLAFOOKK);
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	public uint ELDHIKJAECJ()
	{
		return KKOMPLKMGML;
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		KKOMPLKMGML = JJDBINEHHEK;
		DCLHIBHKHKB.text = KKOMPLKMGML.ToString();
	}

	[CompilerGenerated]
	private void NEOFPBLFFGN(GameObject PJIBLJBPEAO)
	{
		LCFOKDFLPPJ?.Invoke();
	}

	public void BNMIMODLHDJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(CLENCHNLPPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LCFOKDFLPPJ?.Invoke();
		};
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void GJAAJCJAKJJ(bool MLAEJJNBIAI)
	{
		EKNLLAFOOKK = MLAEJJNBIAI;
		KOABEMLGAEJ();
	}
}
