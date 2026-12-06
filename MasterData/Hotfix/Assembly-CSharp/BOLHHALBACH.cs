using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class BOLHHALBACH
{
	private readonly Dictionary<int, RectTransform> JAPMFONKJJL = new Dictionary<int, RectTransform>();

	private readonly Dictionary<int, bool> FANNJAPHGIJ = new Dictionary<int, bool>();

	private readonly Dictionary<int, BOIMMELAFPE> DEMGLBCMDOI = new Dictionary<int, BOIMMELAFPE>();

	private readonly Dictionary<BOIMMELAFPE, int> OJHHCPGFDLD = new Dictionary<BOIMMELAFPE, int>();

	public void MFCJPDELFJN(int MFKPKHGPOCK)
	{
		if (DEMGLBCMDOI.TryGetValue(MFKPKHGPOCK, out var value))
		{
			value?.MFCJPDELFJN();
		}
	}

	internal void PKJFLHLNIEO(BOIMMELAFPE IIAFALNHEHI)
	{
		if (IIAFALNHEHI != null && OJHHCPGFDLD.TryGetValue(IIAFALNHEHI, out var value))
		{
			OJHHCPGFDLD.Remove(IIAFALNHEHI);
			if (DEMGLBCMDOI.TryGetValue(value, out var value2) && value2 == IIAFALNHEHI)
			{
				DEMGLBCMDOI.Remove(value);
				JAPMFONKJJL.Remove(value);
				FANNJAPHGIJ.Remove(value);
			}
		}
	}

	private bool DHENCANJBNO(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, bool ODDFNPNOMHE, out int MFKPKHGPOCK)
	{
		int num = -1;
		float num2 = float.MaxValue;
		foreach (KeyValuePair<int, RectTransform> item in JAPMFONKJJL)
		{
			RectTransform value = item.Value;
			if (!(value == null) && value.gameObject.activeInHierarchy && (ODDFNPNOMHE ? RectTransformUtility.RectangleContainsScreenPoint(value, HOCCILHDMBC, PKONBMECNDM) : KFEJPIEIAED.IGINMIAALNL(value, HOCCILHDMBC, PKONBMECNDM)) && (!ODDFNPNOMHE || !(!FANNJAPHGIJ.TryGetValue(item.Key, out var value2) | value2)))
			{
				Vector3 lossyScale = value.lossyScale;
				float num3 = Mathf.Abs(value.rect.width * lossyScale.x * value.rect.height * lossyScale.y);
				if (!(num3 > num2) && (num3 != num2 || item.Key < num))
				{
					num = item.Key;
					num2 = num3;
				}
			}
		}
		MFKPKHGPOCK = num;
		return MFKPKHGPOCK >= 0;
	}

	public bool HOJKKOPBGNI(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		return DHENCANJBNO(HOCCILHDMBC, PKONBMECNDM, ODDFNPNOMHE: true, out MFKPKHGPOCK);
	}

	public void EHJMAMMDAID(int HGBFLAPDKOG)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, RectTransform> item in JAPMFONKJJL)
		{
			if (item.Key >= HGBFLAPDKOG)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int key = list.get_Item(i);
			if (DEMGLBCMDOI.TryGetValue(key, out var value))
			{
				OJHHCPGFDLD.Remove(value);
			}
			JAPMFONKJJL.Remove(key);
			FANNJAPHGIJ.Remove(key);
			DEMGLBCMDOI.Remove(key);
		}
	}

	public bool FEMDAIGDPKA(int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		return DEMGLBCMDOI.TryGetValue(MFKPKHGPOCK, out IIAFALNHEHI);
	}

	public RectTransform BPJLIJJHJHP(int MFKPKHGPOCK)
	{
		if (!JAPMFONKJJL.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return null;
		}
		return value;
	}

	public void GJNEAMHFIAD(Action<int, BOIMMELAFPE> EKKHGACDHMG)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		foreach (KeyValuePair<int, BOIMMELAFPE> item in DEMGLBCMDOI)
		{
			EKKHGACDHMG(item.Key, item.Value);
		}
	}

	public bool DHENCANJBNO(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		return DHENCANJBNO(HOCCILHDMBC, PKONBMECNDM, ODDFNPNOMHE: false, out MFKPKHGPOCK);
	}

	public void NIJCKENBIHJ()
	{
		JAPMFONKJJL.Clear();
		FANNJAPHGIJ.Clear();
		DEMGLBCMDOI.Clear();
		OJHHCPGFDLD.Clear();
	}

	public void HFBNIMPJOGJ(int MFKPKHGPOCK, RectTransform LDOGLMFLAAN, bool NPECBLOCCCB, BOIMMELAFPE IIAFALNHEHI)
	{
		if (MFKPKHGPOCK >= 0 && !(LDOGLMFLAAN == null))
		{
			PKJFLHLNIEO(IIAFALNHEHI);
			if (DEMGLBCMDOI.TryGetValue(MFKPKHGPOCK, out var value))
			{
				OJHHCPGFDLD.Remove(value);
			}
			JAPMFONKJJL.set_Item(MFKPKHGPOCK, LDOGLMFLAAN);
			FANNJAPHGIJ.set_Item(MFKPKHGPOCK, NPECBLOCCCB);
			if (IIAFALNHEHI != null)
			{
				DEMGLBCMDOI.set_Item(MFKPKHGPOCK, IIAFALNHEHI);
				OJHHCPGFDLD.set_Item(IIAFALNHEHI, MFKPKHGPOCK);
			}
		}
	}

	public bool OPMCNIIFIHO(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		foreach (KeyValuePair<int, BOIMMELAFPE> item in DEMGLBCMDOI)
		{
			if (FANNJAPHGIJ.TryGetValue(item.Key, out var value) && value && JAPMFONKJJL.TryGetValue(item.Key, out var value2) && !(value2 == null) && value2.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(value2, HOCCILHDMBC, PKONBMECNDM))
			{
				MFKPKHGPOCK = item.Key;
				IIAFALNHEHI = item.Value;
				return true;
			}
		}
		MFKPKHGPOCK = -1;
		IIAFALNHEHI = null;
		return false;
	}

	public bool AOECGBMBAEF(BOIMMELAFPE IIAFALNHEHI, out int MFKPKHGPOCK)
	{
		MFKPKHGPOCK = -1;
		if (IIAFALNHEHI != null)
		{
			return OJHHCPGFDLD.TryGetValue(IIAFALNHEHI, out MFKPKHGPOCK);
		}
		return false;
	}

	public RectTransform BEKIMFBOCOE(int MFKPKHGPOCK)
	{
		if (!DEMGLBCMDOI.TryGetValue(MFKPKHGPOCK, out var value))
		{
			return null;
		}
		return value.BEKIMFBOCOE();
	}
}
