using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOMCOHIKOFC
{
	public GameObject HOODHEPCCMM;

	public Image GCLAMIDCKEG;

	public Image PEIJGHAGHEH;

	public DOMCOHIKOFC()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if ((long)oIJFLKHENML.PAPJDGEPNMB == 20)
		{
			EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
			if (dataById != null)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.DFDJADKKMKI(dataById.NOAHFPNCGBI);
			}
		}
		else
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(KOKKEMABOMA);
		}
		PEIJGHAGHEH.color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL);
	}

	public void HHAHKCHBOLM(GameObject NMMILDIJDLE)
	{
		LuaBindingNew componentInChildren = NMMILDIJDLE.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		componentInChildren.GMBACJEEACH<Image>("mImg_Icon");
		componentInChildren.GMBACJEEACH<Image>("mImg_QualityCor");
	}
}
