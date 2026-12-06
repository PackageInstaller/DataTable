using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class BIHGAKEABAH : AKKFPAFPIJA
{
	private ScrollListChild CLBEPHBEIEN;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_WeaponReceive", out CLBEPHBEIEN);
		CanvasGroup canvasGroup = ((CLBEPHBEIEN != null) ? CLBEPHBEIEN.GetComponent<CanvasGroup>() : null);
		if (canvasGroup != null)
		{
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
	}

	public bool MONHCAFLHEC(IReadOnlyList<JCEEGBFFOHL> MJBEIBBKNIN)
	{
		if (CLBEPHBEIEN == null)
		{
			return false;
		}
		CLBEPHBEIEN.PNIJEOPHBEE();
		bool result = false;
		foreach (JCEEGBFFOHL item in MJBEIBBKNIN)
		{
			Transform transform = CLBEPHBEIEN.JBJILGPFMHJ();
			if (transform == null)
			{
				continue;
			}
			LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
			if (component == null)
			{
				CLBEPHBEIEN.HPHCNHJIOMP(transform);
				continue;
			}
			Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImg_Icon");
			Text aAKDAINNPBB2 = component.GMBACJEEACH<Text>("mText_Name");
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.HFECNFHCGGM);
			aAKDAINNPBB.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(item.HFECNFHCGGM));
			aAKDAINNPBB2.IADCEMBKBHK($"{((dataById != null) ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : item.HFECNFHCGGM.ToString())} x{item.PLOJGEPEHHL}");
			Animation component2 = transform.GetComponent<Animation>();
			if (component2 != null)
			{
				component2.Stop();
				component2.Play();
			}
			result = true;
		}
		return result;
	}

	public void PLKINBGCIJI()
	{
		CLBEPHBEIEN?.PNIJEOPHBEE();
	}

	public unsafe BIHGAKEABAH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
