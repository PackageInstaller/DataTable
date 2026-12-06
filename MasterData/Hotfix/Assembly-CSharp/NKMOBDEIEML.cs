using System.Text;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NKMOBDEIEML
{
	private Transform HOODHEPCCMM;

	private Text HEKKHOILICA;

	private Text AOKPOIPIECP;

	private ScrollListChild CLOENIILHDP;

	public void NDKIIECELIC(int IHCHOJFOAAJ)
	{
		Transform iIHMKDNGOAA = CLOENIILHDP.GHHMGPGKEBD();
		GPAKKFDFFEB dataById = LKPKEOCIFAI.HOPMHMKGPMH.GetDataById(IHCHOJFOAAJ);
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.KOPEKKOAHAD);
		KEJPPILPAHO kEJPPILPAHO = new KEJPPILPAHO(iIHMKDNGOAA);
		kEJPPILPAHO.PKBKGFGNFBL(dataById.KOPEKKOAHAD);
		kEJPPILPAHO.FPNPPHIPMGF(JMIBAFKJDJF: true);
		kEJPPILPAHO.IEGOCCLLFME(JMIBAFKJDJF: false);
		kEJPPILPAHO.JINJIGPGHJA(JLDANEKNAAH: false);
		HEKKHOILICA.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		StringBuilder stringBuilder = new StringBuilder();
		string format = "<color=#0068b7>{0}</color>";
		string[] array = dataById.OLNCLMIIDAK.Split(',');
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				HOOKCBGHHLC dataById3 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(array[i].AAFLHNFCGGB());
				stringBuilder.Append(string.Format(format, dataById3.LOFOELMBDBM.EFBNCCHMFCE));
				stringBuilder.Append(":\n");
				stringBuilder.Append(dataById3.JNKJGPLPKNN.EFBNCCHMFCE);
				if (i < array.Length - 1)
				{
					stringBuilder.Append('\n');
				}
			}
		}
		AOKPOIPIECP.text = stringBuilder.ToString();
	}

	public NKMOBDEIEML(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HEKKHOILICA = component.GMBACJEEACH<Text>("mText_Name");
		AOKPOIPIECP = component.GMBACJEEACH<Text>("mText_Info");
		CLOENIILHDP = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChr");
	}
}
