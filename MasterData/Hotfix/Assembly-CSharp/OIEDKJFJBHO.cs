using UnityEngine;
using UnityEngine.UI;

public class OIEDKJFJBHO
{
	private const string PNFEDLPOMGH = "#ffffff";

	private const string CHBOJMNNJCI = "#ff5e41";

	private Transform AEJIEAJPGNL;

	private Image NAHHFPBBCGO;

	public OIEDKJFJBHO(GameObject INHIAHGFODG)
	{
		AEJIEAJPGNL = INHIAHGFODG.transform;
		Transform transform = AEJIEAJPGNL.Find("ImgIcon").transform;
		NAHHFPBBCGO = transform.GetComponent<Image>();
	}

	public void GFLBMHNJPDB(bool IDJOLHPECMD)
	{
		NAHHFPBBCGO.gameObject.SetActive(IDJOLHPECMD);
	}

	public void FPNPPHIPMGF(bool IDJOLHPECMD)
	{
		AEJIEAJPGNL.gameObject.SetActive(IDJOLHPECMD);
	}

	public void PIPIMDCEPHC(bool HPACDJGFHPC)
	{
		Color color;
		if (HPACDJGFHPC)
		{
			ColorUtility.TryParseHtmlString("#ff5e41", out color);
		}
		else
		{
			ColorUtility.TryParseHtmlString("#ffffff", out color);
		}
		NAHHFPBBCGO.color = color;
	}
}
