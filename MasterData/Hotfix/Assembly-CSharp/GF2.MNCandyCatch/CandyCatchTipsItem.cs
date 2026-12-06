using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace GF2.MNCandyCatch;

public class CandyCatchTipsItem : MonoBehaviour
{
	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text GNEKILMCAMG;

	private Text KAGCHLOKOLB;

	private RectTransform IIFEABDNMHO;

	private RectTransform EBIMIKBGLCD;

	public void GCOIBHGFMOC()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	public void FJCKNDEFDKB(uint CFPDINLKEEA, bool HBFIOEDMGFI)
	{
		GNEKILMCAMG.text = CFPDINLKEEA.ToString();
		KAGCHLOKOLB.text = CFPDINLKEEA.ToString();
		IIFEABDNMHO.KJKHOEOBEPE(!HBFIOEDMGFI);
		EBIMIKBGLCD.KJKHOEOBEPE(HBFIOEDMGFI);
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			NALMLFBHNBK();
		});
	}

	public void Awake()
	{
		EBPOFLJGDIC = GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GNEKILMCAMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KAGCHLOKOLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		EBIMIKBGLCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDouble");
	}

	[CompilerGenerated]
	private void FDCGKFAAGFN(object BPHHALPPCME)
	{
		NALMLFBHNBK();
	}

	public CandyCatchTipsItem()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void NALMLFBHNBK()
	{
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.OJPKJKGGLJI.CNHPINCKJDG(this);
	}
}
