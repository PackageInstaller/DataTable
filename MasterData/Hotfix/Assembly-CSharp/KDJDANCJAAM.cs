using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDJDANCJAAM : DBNIBECPPNB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HOCBFALEKIO;

	private Animation HGDIKDBJOKK;

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "UICommonFramework/ComTipsItemV2.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		NBDCJEFOPML.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		CABFAEFNFJI(NBDCJEFOPML);
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		HGDIKDBJOKK = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Content");
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void BCHALHMDDGC()
	{
		HOCBFALEKIO.text = JPCDKDEOKMG.ENMNKBIPHDM;
		HGDIKDBJOKK.Play();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(HGDIKDBJOKK.clip.length, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF4*/;
		});
	}

	[CompilerGenerated]
	private void DEOEJJLCPAI(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	public KDJDANCJAAM(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}
}
