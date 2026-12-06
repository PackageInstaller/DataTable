using UnityEngine;

namespace AVG3DSystem;

[ExecuteInEditMode]
public class AVG3DLetterBoxCamera : MonoBehaviour
{
	public enum LPPAHEKIIJK
	{
		UpperLeft,
		UpperCenter,
		UpperRight,
		MiddleLeft,
		MiddleCenter,
		MiddleRight,
		LowerLeft,
		LowerCenter,
		LowerRight
	}

	[SerializeField]
	private int pixelsToUnits = 100;

	[SerializeField]
	private int width = 800;

	[SerializeField]
	private int height = 600;

	[SerializeField]
	private bool isFlexible;

	[SerializeField]
	private int maxWidth = 800;

	[SerializeField]
	private int maxHeight = 600;

	[SerializeField]
	private LPPAHEKIIJK anchor = LPPAHEKIIJK.MiddleCenter;

	public AVG3DLetterBoxCameraEvent OnGameScreenSizeChange = new AVG3DLetterBoxCameraEvent();

	private float OHACPMHPDKI;

	private Vector2 LIAJHOKAFPH;

	private Vector2 OFAEOJHGKOL;

	[SerializeField]
	public float zoom2D = 1f;

	[SerializeField]
	public Vector2 zoom2DCenter;

	private Camera DGKGLCCMEEH;

	private bool ADLMBGANHDF = true;

	public int GAAHJCMGJID
	{
		get
		{
			return pixelsToUnits;
		}
		set
		{
			ADLMBGANHDF = true;
			pixelsToUnits = value;
		}
	}

	public int HBGMFPIEBEO
	{
		get
		{
			return width;
		}
		set
		{
			ADLMBGANHDF = true;
			width = value;
		}
	}

	public int EIDIBPDDAPG
	{
		get
		{
			return height;
		}
		set
		{
			ADLMBGANHDF = true;
			height = value;
		}
	}

	public bool AJCKCECNBED
	{
		get
		{
			return isFlexible;
		}
		set
		{
			ADLMBGANHDF = true;
			isFlexible = value;
		}
	}

	public int CICJAAHGENA
	{
		get
		{
			return maxWidth;
		}
		set
		{
			ADLMBGANHDF = true;
			maxWidth = value;
		}
	}

	public int GENFIDJHNHH
	{
		get
		{
			return maxHeight;
		}
		set
		{
			ADLMBGANHDF = true;
			maxHeight = value;
		}
	}

	public int GKLMFPAIPPO
	{
		get
		{
			if (!AJCKCECNBED)
			{
				return HBGMFPIEBEO;
			}
			return Mathf.Min(HBGMFPIEBEO, HBGMFPIEBEO, CICJAAHGENA);
		}
	}

	public int PJDHHAKDJNF
	{
		get
		{
			if (!AJCKCECNBED)
			{
				return EIDIBPDDAPG;
			}
			return Mathf.Min(EIDIBPDDAPG, EIDIBPDDAPG, GENFIDJHNHH);
		}
	}

	public int ACIKKAFAKAO
	{
		get
		{
			if (!AJCKCECNBED)
			{
				return HBGMFPIEBEO;
			}
			return Mathf.Max(HBGMFPIEBEO, HBGMFPIEBEO, CICJAAHGENA);
		}
	}

	public int IIFCPCNIBMJ
	{
		get
		{
			if (!AJCKCECNBED)
			{
				return EIDIBPDDAPG;
			}
			return Mathf.Max(EIDIBPDDAPG, EIDIBPDDAPG, GENFIDJHNHH);
		}
	}

	public Vector2 BHNCPMJOAIF
	{
		get
		{
			if (ADLMBGANHDF)
			{
				CNEMLLBKGNL();
			}
			return OFAEOJHGKOL;
		}
	}

	public Camera MFPGLMKFOLG
	{
		get
		{
			if (DGKGLCCMEEH == null)
			{
				DGKGLCCMEEH = GetComponent<Camera>();
			}
			return DGKGLCCMEEH;
		}
	}

	public float DOJBFIOEEKA
	{
		get
		{
			return zoom2D;
		}
		set
		{
			zoom2D = value;
			ADLMBGANHDF = true;
		}
	}

	public Vector2 JMAOJDEALPJ
	{
		get
		{
			return zoom2DCenter;
		}
		set
		{
			zoom2DCenter = value;
			ADLMBGANHDF = true;
		}
	}

	internal void NJCMGOKBLIJ(float MILFLGMEPPI, Vector2 OEKBDIEELED)
	{
		DOJBFIOEEKA = MILFLGMEPPI;
		JMAOJDEALPJ = OEKBDIEELED;
	}

	private bool LAMNGDNICMG()
	{
		OHACPMHPDKI = 1f * (float)Screen.width / (float)Screen.height;
		float b = (float)HBGMFPIEBEO / (float)EIDIBPDDAPG;
		float num = (float)ACIKKAFAKAO / (float)PJDHHAKDJNF;
		float num2 = (float)GKLMFPAIPPO / (float)IIFCPCNIBMJ;
		int num3;
		int num4;
		if (OHACPMHPDKI > num)
		{
			LIAJHOKAFPH.x = (1f - num / OHACPMHPDKI) / 2f;
			LIAJHOKAFPH.y = 0f;
			num3 = ACIKKAFAKAO;
			num4 = PJDHHAKDJNF;
		}
		else if (OHACPMHPDKI < num2)
		{
			LIAJHOKAFPH.x = 0f;
			LIAJHOKAFPH.y = (1f - OHACPMHPDKI / num2) / 2f;
			num3 = GKLMFPAIPPO;
			num4 = IIFCPCNIBMJ;
		}
		else
		{
			LIAJHOKAFPH.x = 0f;
			LIAJHOKAFPH.y = 0f;
			if (Mathf.Approximately(OHACPMHPDKI, b))
			{
				num3 = HBGMFPIEBEO;
				num4 = EIDIBPDDAPG;
			}
			else
			{
				num4 = PJDHHAKDJNF;
				num3 = Mathf.FloorToInt(OHACPMHPDKI * (float)num4);
				if (num3 < GKLMFPAIPPO)
				{
					num3 = GKLMFPAIPPO;
					num4 = Mathf.FloorToInt((float)num3 / OHACPMHPDKI);
				}
			}
		}
		bool result = OFAEOJHGKOL.x != (float)num3 || OFAEOJHGKOL.y != (float)num4;
		OFAEOJHGKOL = new Vector2(num3, num4);
		return result;
	}

	private void Update()
	{
		if (ADLMBGANHDF || !Mathf.Approximately(OHACPMHPDKI, 1f * (float)Screen.width / (float)Screen.height))
		{
			OOBMAFNFHCM();
		}
	}

	private void KHPOMBLNMMK()
	{
		width = 1600;
		EIDIBPDDAPG = 900;
		ADLMBGANHDF = true;
	}

	private void JHNEBFGCEAO()
	{
		float x = LIAJHOKAFPH.x;
		float num = 1f - LIAJHOKAFPH.x * 2f;
		float y = LIAJHOKAFPH.y;
		float num2 = 1f - LIAJHOKAFPH.y * 2f;
		switch (anchor)
		{
		case LPPAHEKIIJK.UpperLeft:
			x = 0f;
			y = LIAJHOKAFPH.y * 2f;
			break;
		case LPPAHEKIIJK.UpperCenter:
			y = LIAJHOKAFPH.y * 2f;
			break;
		case LPPAHEKIIJK.UpperRight:
			x = LIAJHOKAFPH.x * 2f;
			y = LIAJHOKAFPH.y * 2f;
			break;
		case LPPAHEKIIJK.MiddleLeft:
			x = 0f;
			break;
		case LPPAHEKIIJK.MiddleRight:
			x = LIAJHOKAFPH.x * 2f;
			break;
		case LPPAHEKIIJK.LowerLeft:
			x = 0f;
			y = 0f;
			break;
		case LPPAHEKIIJK.LowerCenter:
			y = 0f;
			break;
		case LPPAHEKIIJK.LowerRight:
			x = LIAJHOKAFPH.x * 2f;
			y = 0f;
			break;
		}
		Rect rect = new Rect(x, y, num, num2);
		if (gameObject.name == "SpriteCamera")
		{
			MFPGLMKFOLG.orthographicSize = 720f / (float)(2 * pixelsToUnits) / DOJBFIOEEKA;
		}
		else
		{
			MFPGLMKFOLG.orthographicSize = BHNCPMJOAIF.y / (float)(2 * pixelsToUnits) / DOJBFIOEEKA;
		}
		MFPGLMKFOLG.rect = rect;
		Vector2 vector = (-1f / DOJBFIOEEKA + 1f) * JMAOJDEALPJ / pixelsToUnits;
		MFPGLMKFOLG.transform.localPosition = vector;
	}

	private void Start()
	{
		ADLMBGANHDF = true;
		KHPOMBLNMMK();
	}

	internal void BOOANDLFHCI()
	{
		DOJBFIOEEKA = 1f;
		JMAOJDEALPJ = Vector2.zero;
	}

	private void CNEMLLBKGNL()
	{
		if (LAMNGDNICMG())
		{
			OnGameScreenSizeChange.Invoke(this);
		}
	}

	public void OOBMAFNFHCM()
	{
		ADLMBGANHDF = false;
		CNEMLLBKGNL();
		JHNEBFGCEAO();
	}

	private void OnValidate()
	{
		ADLMBGANHDF = true;
	}
}
