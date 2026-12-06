using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIScrollArea : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private const float ODAFEEBDNDK = 160f;

	private const float FOMOFDBPHIO = 8f;

	private const float BGGAIMFBGME = 4f;

	private const float JBEBALEAJFJ = 3f;

	private const float FKKKHGLJPBP = 24f;

	private static readonly List<UIScrollArea> OIABKCPAKPI = new List<UIScrollArea>();

	private static int LIPJODLFGAO = -1;

	private RectTransform HKIFEAOGDOM;

	private RectTransform IGCMLFPNIFG;

	private RectTransform PBIKPFAHDPB;

	private float DDJALIDDDGI;

	private Action<float> LEJOJAEAPEE;

	private bool CJFDIONJLJH;

	private bool DKCDILOEFKD;

	private Vector2 PEDILABFBOD;

	public float ADFJIOPPCGK
	{
		get
		{
			if (!(IGCMLFPNIFG != null))
			{
				return 0f;
			}
			return IGCMLFPNIFG.anchoredPosition.y;
		}
		set
		{
			if (!(IGCMLFPNIFG == null))
			{
				Vector2 anchoredPosition = IGCMLFPNIFG.anchoredPosition;
				anchoredPosition.y = value;
				IGCMLFPNIFG.anchoredPosition = anchoredPosition;
				LACLIAFNBKE();
			}
		}
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CJFDIONJLJH && !(IGCMLFPNIFG == null))
		{
			Vector2 position = IKDKPBFGCLO.position;
			if (DKCDILOEFKD || !(Vector2.Distance(position, PEDILABFBOD) < 8f))
			{
				DKCDILOEFKD = true;
				Vector2 anchoredPosition = IGCMLFPNIFG.anchoredPosition;
				anchoredPosition.y += position.y - PEDILABFBOD.y;
				IGCMLFPNIFG.anchoredPosition = anchoredPosition;
				PEDILABFBOD = position;
				LACLIAFNBKE();
				KEOEILEBBKO();
			}
		}
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CJFDIONJLJH && DKCDILOEFKD)
		{
			LIPJODLFGAO = Time.frameCount;
		}
		CJFDIONJLJH = false;
		DKCDILOEFKD = false;
	}

	private void OnDisable()
	{
		OIABKCPAKPI.Remove(this);
		CJFDIONJLJH = false;
		DKCDILOEFKD = false;
	}

	public void LBKOJJKONDJ(float KLCPEBDGJAM, float MKEMAJFGGCH = 0f)
	{
		DDJALIDDDGI = KLCPEBDGJAM;
		LACLIAFNBKE();
		if (!Mathf.Approximately(MKEMAJFGGCH, 0f))
		{
			ADFJIOPPCGK = MKEMAJFGGCH;
		}
		KEOEILEBBKO();
	}

	private void CKAMFIANIIO(float FBMBNHEJLPH, float HIDMHKCBMGC)
	{
		if (!(PBIKPFAHDPB == null))
		{
			if (HIDMHKCBMGC <= 0.01f || DDJALIDDDGI <= 0.01f)
			{
				PBIKPFAHDPB.gameObject.SetActive(value: false);
				return;
			}
			PBIKPFAHDPB.gameObject.SetActive(value: true);
			float num = Mathf.Max(FBMBNHEJLPH * Mathf.Clamp01(FBMBNHEJLPH / DDJALIDDDGI), 24f);
			PBIKPFAHDPB.sizeDelta = new Vector2(4f, num);
			float num2 = Mathf.Clamp01(IGCMLFPNIFG.anchoredPosition.y / HIDMHKCBMGC);
			PBIKPFAHDPB.anchoredPosition = new Vector2(-3f, 0f - (3f + num2 * Mathf.Max(FBMBNHEJLPH - num - 6f, 0f)));
		}
	}

	public void LPGHBBNLIFA(RectTransform KFDHPCJLIPL, RectTransform FCMKJABEDAA, float MKEMAJFGGCH = 0f, Action<float> JDKBFNLOEIK = null)
	{
		HKIFEAOGDOM = KFDHPCJLIPL;
		IGCMLFPNIFG = FCMKJABEDAA;
		LEJOJAEAPEE = JDKBFNLOEIK;
		CNOOFLKJDPF();
		if (!Mathf.Approximately(MKEMAJFGGCH, 0f))
		{
			ADFJIOPPCGK = MKEMAJFGGCH;
		}
	}

	public UIScrollArea()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void KEOEILEBBKO()
	{
		if (LEJOJAEAPEE != null)
		{
			LEJOJAEAPEE(ADFJIOPPCGK);
		}
	}

	private bool IFJABGMAMOB(RectTransform ODKMBEEDKME, Vector2 HOCCILHDMBC)
	{
		return RectTransformUtility.RectangleContainsScreenPoint(ODKMBEEDKME, HOCCILHDMBC, FOLOFEJHELE());
	}

	private void OnEnable()
	{
		OIABKCPAKPI.Add(this);
	}

	private void CNOOFLKJDPF()
	{
		GameObject gameObject = new GameObject("Scrollbar", typeof(RectTransform));
		gameObject.layer = HKIFEAOGDOM.gameObject.layer;
		PBIKPFAHDPB = (RectTransform)gameObject.transform;
		PBIKPFAHDPB.SetParent(HKIFEAOGDOM, worldPositionStays: false);
		RectTransform pBIKPFAHDPB = PBIKPFAHDPB;
		Vector2 anchorMin = (PBIKPFAHDPB.anchorMax = new Vector2(1f, 1f));
		pBIKPFAHDPB.anchorMin = anchorMin;
		PBIKPFAHDPB.pivot = new Vector2(1f, 1f);
		Image image = gameObject.AddComponent<Image>();
		image.color = new Color(1f, 1f, 1f, 0.28f);
		image.raycastTarget = false;
		gameObject.SetActive(value: false);
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (!(HKIFEAOGDOM == null) && !(IGCMLFPNIFG == null))
		{
			CJFDIONJLJH = true;
			DKCDILOEFKD = false;
			PEDILABFBOD = IKDKPBFGCLO.position;
		}
	}

	private void LACLIAFNBKE()
	{
		if (!(HKIFEAOGDOM == null) && !(IGCMLFPNIFG == null))
		{
			float height = HKIFEAOGDOM.rect.height;
			float num = Mathf.Max(DDJALIDDDGI - height, 0f);
			Vector2 anchoredPosition = IGCMLFPNIFG.anchoredPosition;
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, 0f, num);
			IGCMLFPNIFG.anchoredPosition = anchoredPosition;
			CKAMFIANIIO(height, num);
		}
	}

	public static bool JGBKMHANILI()
	{
		if (LIPJODLFGAO != Time.frameCount)
		{
			return false;
		}
		LIPJODLFGAO = -1;
		return true;
	}

	private void Update()
	{
		if (HKIFEAOGDOM == null || IGCMLFPNIFG == null)
		{
			return;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (Mathf.Abs(axis) < 0.0001f)
		{
			return;
		}
		Vector2 hOCCILHDMBC = Input.mousePosition;
		if (!IFJABGMAMOB(HKIFEAOGDOM, hOCCILHDMBC))
		{
			return;
		}
		for (int i = 0; i < OIABKCPAKPI.Count; i++)
		{
			UIScrollArea uIScrollArea = OIABKCPAKPI.get_Item(i);
			if (!(uIScrollArea == null) && !(uIScrollArea == this) && !(uIScrollArea.HKIFEAOGDOM == null) && uIScrollArea.transform.IsChildOf(transform) && IFJABGMAMOB(uIScrollArea.HKIFEAOGDOM, hOCCILHDMBC))
			{
				return;
			}
		}
		Vector2 anchoredPosition = IGCMLFPNIFG.anchoredPosition;
		anchoredPosition.y -= axis * 160f;
		IGCMLFPNIFG.anchoredPosition = anchoredPosition;
		LACLIAFNBKE();
		KEOEILEBBKO();
	}

	private Camera FOLOFEJHELE()
	{
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent == null || componentInParent.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return componentInParent.worldCamera;
	}
}
