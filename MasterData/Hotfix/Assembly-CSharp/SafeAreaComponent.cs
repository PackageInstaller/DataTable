using System;
using UnityEngine;

[ExecuteAlways]
public class SafeAreaComponent : MonoBehaviour
{
	public enum HMNDMMEJDPM
	{
		None,
		iPhoneX,
		iPhone11,
		Max
	}

	public Transform[] m_ImageBg;

	public float m_OffsetX;

	public float m_OffsetY;

	public HMNDMMEJDPM Sim;

	private HMNDMMEJDPM BGOBFLKFEFL;

	private Rect[] HLKBBBMECOK = new Rect[3]
	{
		new Rect(0f, 0f, 1280f, 720f),
		new Rect(132f, 63f, 2172f, 1062f),
		new Rect(88f, 42f, 1616f, 786f)
	};

	private Rect[] EHONHFBLKFM = new Rect[3]
	{
		new Rect(0f, 0f, 1280f, 720f),
		new Rect(0f, 0f, 2436f, 1125f),
		new Rect(0f, 0f, 1792f, 828f)
	};

	private RectTransform IFGFPEEOAAO;

	public Rect m_SafeArea = new Rect(0f, 0f, 1280f, 720f);

	private Rect LPHEODIJDNB = new Rect(0f, 0f, 1280f, 720f);

	private float BJKLBJJENPD;

	private float FHLEBLODDPF;

	private ScreenOrientation LKKBKGPEEID;

	[NonSerialized]
	public bool SimulatePlaystation;

	private Rect MFLIBMMMMNB;

	private void ICPDEOPODHN()
	{
		m_SafeArea = new Rect(m_SafeArea.x, m_SafeArea.y, m_SafeArea.width * NJKKKPPDJID().x, m_SafeArea.height * NJKKKPPDJID().y);
		LPHEODIJDNB = m_SafeArea;
		OOBMAFNFHCM();
	}

	private void Awake()
	{
		IFGFPEEOAAO = GetComponent<RectTransform>();
		m_SafeArea = new Rect(0f, 0f, 1280f, 720f);
		LKKBKGPEEID = Screen.orientation;
		OOBMAFNFHCM();
		MFLIBMMMMNB = m_SafeArea;
	}

	private void OOBMAFNFHCM()
	{
		Rect rect = LPKHGINMIFO();
		if (rect != LPHEODIJDNB)
		{
			ILLFPHDICKJ(rect);
		}
		if (LKKBKGPEEID != Screen.orientation)
		{
			ILLFPHDICKJ(rect);
			LKKBKGPEEID = Screen.orientation;
		}
		if (Screen.safeArea != MFLIBMMMMNB)
		{
			ILLFPHDICKJ(rect);
			MFLIBMMMMNB = Screen.safeArea;
		}
	}

	private Vector2 NJKKKPPDJID()
	{
		return new Vector2(1f, 1f);
	}

	private void Update()
	{
		OOBMAFNFHCM();
	}

	private Rect LPKHGINMIFO()
	{
		if (3u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void ILLFPHDICKJ(Rect NNNMMGIBMEP)
	{
		LPHEODIJDNB = NNNMMGIBMEP;
		ScreenOrientation orientation = Screen.orientation;
		float x = NNNMMGIBMEP.x;
		float val = (float)Screen.width - (NNNMMGIBMEP.x + NNNMMGIBMEP.width);
		float val2 = Math.Max(x, val);
		val2 = Math.Max(val2, 0f);
		float y = NNNMMGIBMEP.y;
		float val3 = (float)Screen.height - (NNNMMGIBMEP.y + NNNMMGIBMEP.height);
		float val4 = Math.Max(y, val3);
		val4 = Math.Max(val4, 0f);
		Vector2 anchorMin = new Vector2(val2 / (float)Screen.width, 0f);
		Vector2 anchorMax = new Vector2(((float)Screen.width - val2) / (float)Screen.width, 1f);
		bool flag = (orientation == ScreenOrientation.Portrait || orientation == ScreenOrientation.PortraitUpsideDown) && Screen.height > Screen.width;
		flag = false;
		if (flag)
		{
			anchorMin.y = val4 / (float)Screen.height;
			anchorMax.y = ((float)Screen.height - val4) / (float)Screen.height;
		}
		if (KBEBLHEANKM.JMCMDBIOGOP() || SimulatePlaystation)
		{
			anchorMin.y = val4 / (float)Screen.height;
			anchorMax.y = ((float)Screen.height - val4) / (float)Screen.height;
		}
		IFGFPEEOAAO.anchorMin = anchorMin;
		IFGFPEEOAAO.anchorMax = anchorMax;
		if (m_ImageBg == null)
		{
			return;
		}
		Transform[] imageBg = m_ImageBg;
		foreach (Transform transform in imageBg)
		{
			if (transform == null)
			{
				continue;
			}
			RectTransform component = transform.GetComponent<RectTransform>();
			if (!(component != null))
			{
				continue;
			}
			Vector2 zero = Vector2.zero;
			Vector2 one = Vector2.one;
			if (m_OffsetX == 0f && m_OffsetY == 0f)
			{
				float num = val2;
				float num2 = (0f - num) / ((float)Screen.width - 2f * num);
				float num3 = 0f;
				if (flag)
				{
					float num4 = val4;
					num3 = (0f - num4) / ((float)Screen.height - 2f * num4);
				}
				if (KBEBLHEANKM.JMCMDBIOGOP() || SimulatePlaystation)
				{
					float num5 = val4;
					num3 = (0f - num5) / ((float)Screen.height - 2f * num5);
				}
				zero.x = num2;
				one.x = 1f - num2;
				zero.y = num3;
				one.y = 1f - num3;
				component.anchorMin = zero;
				component.anchorMax = one;
			}
			else
			{
				zero.x = (0f - m_OffsetX) / (float)Screen.width;
				zero.y = (0f - m_OffsetY) / (float)Screen.height;
				one.x = ((float)Screen.width + m_OffsetX) / (float)Screen.width;
				one.y = ((float)Screen.height + m_OffsetY) / (float)Screen.height;
				component.anchorMin = zero;
				component.anchorMax = one;
			}
		}
	}

	private bool DKKPBOKLPGL()
	{
		float num = Display.main.systemWidth;
		float num2 = Display.main.systemHeight;
		if (num > 0f && num2 > 0f)
		{
			float num3 = num / num2;
			if (num3 > 0.85f && num3 < 1.15f)
			{
				IFGFPEEOAAO.anchorMin = Vector2.zero;
				IFGFPEEOAAO.anchorMax = Vector2.one;
				if (m_ImageBg != null)
				{
					Transform[] imageBg = m_ImageBg;
					foreach (Transform transform in imageBg)
					{
						if (transform != null)
						{
							transform.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
						}
					}
				}
				return true;
			}
		}
		return false;
	}

	private void PIFPJFKDDGE()
	{
		if (Application.isPlaying)
		{
			OOBMAFNFHCM();
		}
	}
}
