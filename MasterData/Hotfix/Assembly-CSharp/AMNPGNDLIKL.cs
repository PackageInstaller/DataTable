using UnityEngine;

public class AMNPGNDLIKL : HKFPNDBCMIH, JDLFPCJFJHK
{
	private SpriteRenderer ODIFBHALJNK;

	public void NPKGGGHLCMF(GameObject NMMILDIJDLE, uint IHCHOJFOAAJ)
	{
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"listMapResourceDatas can't find data! id = {IHCHOJFOAAJ}");
		}
		else if (!string.IsNullOrEmpty(dataById.GKGCJCCEELN))
		{
			if (ODIFBHALJNK == null)
			{
				GameObject gameObject = new GameObject("sprite_function" + IHCHOJFOAAJ);
				ODIFBHALJNK = gameObject.AddComponent<SpriteRenderer>();
				gameObject.transform.SetParent(NMMILDIJDLE.transform, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3(0f, 0.1f, 0f);
				gameObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
				ODIFBHALJNK.sprite = APCFNMEIDEM.JDOODAFMHIC(8105 + (int)IHCHOJFOAAJ % 10);
			}
			else
			{
				ODIFBHALJNK.gameObject.SetActive(value: true);
				ODIFBHALJNK.transform.SetParent(NMMILDIJDLE.transform, worldPositionStays: false);
			}
		}
	}

	public void NALMLFBHNBK()
	{
		if (null != ODIFBHALJNK)
		{
			ODIFBHALJNK.gameObject.SetActive(value: false);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (null != ODIFBHALJNK)
		{
			ODIFBHALJNK.sprite = null;
		}
		ODIFBHALJNK = null;
	}

	public GameObject GIACDMMGELJ()
	{
		if (null == ODIFBHALJNK)
		{
			return null;
		}
		return ODIFBHALJNK.gameObject;
	}

	public AMNPGNDLIKL()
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

	public void BGELNDOENPH(int CJNEODFGAGP)
	{
		if (!(null == ODIFBHALJNK))
		{
			ODIFBHALJNK.GetComponent<Renderer>().sortingOrder = CJNEODFGAGP;
			ODIFBHALJNK.name = ODIFBHALJNK.name + "_order:" + CJNEODFGAGP;
		}
	}
}
