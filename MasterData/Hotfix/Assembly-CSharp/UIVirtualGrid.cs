using System;
using System.Collections.Generic;
using UnityEngine;

public class UIVirtualGrid : MonoBehaviour
{
	private class ADMFHHPNONC
	{
		public RectTransform KLHFEKGGHDN;

		public int PDDIHJOJMCN = -1;
	}

	private float FALGEEFNOBP;

	private float POGAHKAPFAM;

	private int HLLBPPHNICI = 1;

	private int NKECONKLHPB;

	private RectTransform HKIFEAOGDOM;

	private RectTransform IGCMLFPNIFG;

	private Action<int, RectTransform> NMHHGJAKAIK;

	private readonly List<ADMFHHPNONC> FDIEKLICBPK = new List<ADMFHHPNONC>();

	private float LKIAHEPGCFJ = float.NaN;

	private int MNBPFHOPJGB = int.MinValue;

	private int KEELJKFILOI = int.MinValue;

	public float ADFJIOPPCGK
	{
		get
		{
			UIScrollArea uIScrollArea = AGIDACEKKLG();
			if (!(uIScrollArea != null))
			{
				return 0f;
			}
			return uIScrollArea.ADFJIOPPCGK;
		}
		set
		{
			UIScrollArea uIScrollArea = AGIDACEKKLG();
			if (uIScrollArea != null)
			{
				uIScrollArea.ADFJIOPPCGK = value;
			}
		}
	}

	private UIScrollArea AGIDACEKKLG()
	{
		if (!(HKIFEAOGDOM != null))
		{
			return null;
		}
		return HKIFEAOGDOM.GetComponent<UIScrollArea>();
	}

	public void LPGHBBNLIFA(RectTransform KFDHPCJLIPL, RectTransform FCMKJABEDAA, int OMAMMEBJIGF, float HPFIIAAENEO, float EGALDDHOONF, Action<int, RectTransform> PNNLIIBKJIO)
	{
		HKIFEAOGDOM = KFDHPCJLIPL;
		IGCMLFPNIFG = FCMKJABEDAA;
		HLLBPPHNICI = ((OMAMMEBJIGF < 1) ? 1 : OMAMMEBJIGF);
		FALGEEFNOBP = HPFIIAAENEO;
		POGAHKAPFAM = EGALDDHOONF;
		NMHHGJAKAIK = PNNLIIBKJIO;
		LKIAHEPGCFJ = float.NaN;
		MNBPFHOPJGB = int.MinValue;
		KEELJKFILOI = int.MinValue;
	}

	private int FEJNPHPHAOF()
	{
		return (NKECONKLHPB + HLLBPPHNICI - 1) / HLLBPPHNICI;
	}

	private void LateUpdate()
	{
		if (HKIFEAOGDOM == null || IGCMLFPNIFG == null || NMHHGJAKAIK == null)
		{
			return;
		}
		float num = FALGEEFNOBP + POGAHKAPFAM;
		if (num <= 0f)
		{
			return;
		}
		int num2 = FEJNPHPHAOF();
		float y = IGCMLFPNIFG.anchoredPosition.y;
		int num3 = Mathf.FloorToInt(y / num);
		if (num3 < 0)
		{
			num3 = 0;
		}
		if (num3 > num2)
		{
			num3 = num2;
		}
		int num4 = Mathf.CeilToInt(HKIFEAOGDOM.rect.height / num) + 1;
		if (Mathf.Approximately(y, LKIAHEPGCFJ) && num3 == MNBPFHOPJGB && num2 == KEELJKFILOI)
		{
			return;
		}
		LKIAHEPGCFJ = y;
		MNBPFHOPJGB = num3;
		KEELJKFILOI = num2;
		LKNCFKHDGFI(num4);
		for (int i = 0; i < FDIEKLICBPK.Count; i++)
		{
			ADMFHHPNONC aDMFHHPNONC = FDIEKLICBPK.get_Item(i);
			int num5 = num3 + i;
			bool flag = i < num4 && num5 < num2;
			if (aDMFHHPNONC.KLHFEKGGHDN.gameObject.activeSelf != flag)
			{
				aDMFHHPNONC.KLHFEKGGHDN.gameObject.SetActive(flag);
			}
			if (flag)
			{
				if (aDMFHHPNONC.PDDIHJOJMCN != num5)
				{
					aDMFHHPNONC.PDDIHJOJMCN = num5;
					LMJNPAMFOGP(aDMFHHPNONC.KLHFEKGGHDN);
					NMHHGJAKAIK(num5, aDMFHHPNONC.KLHFEKGGHDN);
				}
				aDMFHHPNONC.KLHFEKGGHDN.anchoredPosition = new Vector2(0f, (float)(-num5) * num);
			}
		}
	}

	private static void LMJNPAMFOGP(RectTransform MBGNAOPMGKG)
	{
		for (int num = MBGNAOPMGKG.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = MBGNAOPMGKG.GetChild(num).gameObject;
			gameObject.transform.SetParent(null, worldPositionStays: false);
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void LKNCFKHDGFI(int CIJMGNABIPP)
	{
		while (FDIEKLICBPK.Count < CIJMGNABIPP)
		{
			RectTransform rectTransform = (RectTransform)new GameObject($"Row{FDIEKLICBPK.Count}", typeof(RectTransform))
			{
				layer = gameObject.layer
			}.transform;
			rectTransform.SetParent(IGCMLFPNIFG, worldPositionStays: false);
			rectTransform.anchorMin = new Vector2(0f, 1f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.pivot = new Vector2(0.5f, 1f);
			rectTransform.sizeDelta = new Vector2(0f, FALGEEFNOBP);
			rectTransform.anchoredPosition = Vector2.zero;
			FDIEKLICBPK.Add(new ADMFHHPNONC
			{
				KLHFEKGGHDN = rectTransform
			});
		}
	}

	public void BFIMKEGFBBE(int CCFNJIAIHMB)
	{
		NKECONKLHPB = ((CCFNJIAIHMB >= 0) ? CCFNJIAIHMB : 0);
		if (IGCMLFPNIFG != null)
		{
			float num = FALGEEFNOBP + POGAHKAPFAM;
			float num2 = (float)FEJNPHPHAOF() * num;
			IGCMLFPNIFG.sizeDelta = new Vector2(0f, num2);
			UIScrollArea uIScrollArea = AGIDACEKKLG();
			if (uIScrollArea != null)
			{
				uIScrollArea.LBKOJJKONDJ(num2);
			}
		}
		LKIAHEPGCFJ = float.NaN;
		MNBPFHOPJGB = int.MinValue;
	}
}
