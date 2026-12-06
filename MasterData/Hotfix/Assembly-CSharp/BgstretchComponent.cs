using UnityEngine;

[ExecuteAlways]
public class BgstretchComponent : MonoBehaviour
{
	private RectTransform IFGFPEEOAAO;

	private Rect LPHEODIJDNB = new Rect(0f, 0f, 1280f, 720f);

	private float BJKLBJJENPD;

	private float FHLEBLODDPF;

	private ScreenOrientation LKKBKGPEEID;

	private Rect MFLIBMMMMNB;

	private void OOBMAFNFHCM()
	{
		Rect nNNMMGIBMEP = LPKHGINMIFO();
		if (BJKLBJJENPD != (float)Screen.width || FHLEBLODDPF != (float)Screen.height)
		{
			BJKLBJJENPD = Screen.width;
			FHLEBLODDPF = Screen.height;
			JPPNLLODIIO(nNNMMGIBMEP);
		}
	}

	private void Update()
	{
		OOBMAFNFHCM();
	}

	private void JPPNLLODIIO(Rect NNNMMGIBMEP)
	{
		float num = BJKLBJJENPD / FHLEBLODDPF;
		float num2 = 2.1653333f;
		if (num > num2)
		{
			float num3 = num / num2;
			IFGFPEEOAAO.localScale = new Vector3(num3, num3, 1f);
		}
	}

	private Rect LPKHGINMIFO()
	{
		if (3u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Awake()
	{
		IFGFPEEOAAO = GetComponent<RectTransform>();
		LKKBKGPEEID = Screen.orientation;
		OOBMAFNFHCM();
		MFLIBMMMMNB = LPKHGINMIFO();
	}
}
