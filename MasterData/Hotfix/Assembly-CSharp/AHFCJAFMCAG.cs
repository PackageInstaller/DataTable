using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHFCJAFMCAG
{
	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Button MFOACPGPPMN;

	private uint MDGMBFOFPGL;

	public AHFCJAFMCAG()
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

	public void PKBKGFGNFBL(string LOFOELMBDBM, string HJANMMINPGN, uint JJBPJAPNEKF)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.DJPIJMGCPPB("GashaponPic/" + HJANMMINPGN);
		MDGMBFOFPGL = JJBPJAPNEKF;
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaMainPanel, new int[2]
		{
			0,
			(int)MDGMBFOFPGL
		});
	}

	public void GCOIBHGFMOC()
	{
	}

	public void GDCNKNLNPAN(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		MFOACPGPPMN = component.GMBACJEEACH<Button>("mBtn_Goto");
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = LFOBCGNGCPB;
	}
}
