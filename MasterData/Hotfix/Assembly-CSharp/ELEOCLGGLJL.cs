using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ELEOCLGGLJL
{
	private uint EKPPOHOIGPP;

	private int ILDBPJACCMO;

	private Text NFBGDNEGNCA;

	public ELEOCLGGLJL()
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

	public void KIMGAPCELBA()
	{
		uint num = JKPFGPHNHNE.BKPLOAHEBIL.JMJGDAGECHD((NIHDAEAFJCK)EKPPOHOIGPP);
		AGAKLCLLJEN.MEGBENKDIPG(NFBGDNEGNCA, $"{num}/{ILDBPJACCMO}");
	}

	public void GDCNKNLNPAN(LuaBindingNew JFECKPKINIC, uint EKPPOHOIGPP, bool NHLLDNKMFMG)
	{
		this.EKPPOHOIGPP = EKPPOHOIGPP;
		if (JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTran_Line", out var LFMBGFBHEBI))
		{
			AGAKLCLLJEN.FPNPPHIPMGF(LFMBGFBHEBI.gameObject, !NHLLDNKMFMG);
		}
		if (JFECKPKINIC.DEEGNNPPAOH<Text>("mText_Title", out var LFMBGFBHEBI2))
		{
			AGAKLCLLJEN.MEGBENKDIPG(LFMBGFBHEBI2, LKPKEOCIFAI.OCAJBODCPPC.GetDataById(EKPPOHOIGPP).LOFOELMBDBM.EFBNCCHMFCE);
		}
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTran_Blue", out var LFMBGFBHEBI3);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTran_Red", out var LFMBGFBHEBI4);
		int num = 0;
		switch (EKPPOHOIGPP)
		{
		case 1102u:
			AGAKLCLLJEN.FPNPPHIPMGF(LFMBGFBHEBI3.gameObject, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(LFMBGFBHEBI4.gameObject, ECACABAAFDJ: true);
			num = 1015;
			break;
		case 1103u:
			AGAKLCLLJEN.FPNPPHIPMGF(LFMBGFBHEBI3.gameObject, ECACABAAFDJ: true);
			AGAKLCLLJEN.FPNPPHIPMGF(LFMBGFBHEBI4.gameObject, ECACABAAFDJ: false);
			num = 1016;
			break;
		}
		ILDBPJACCMO = LKPKEOCIFAI.DCBJLAFEHJG.GetDataById(num).OFCCBGCGFKG;
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_Num", out NFBGDNEGNCA);
		KIMGAPCELBA();
	}
}
