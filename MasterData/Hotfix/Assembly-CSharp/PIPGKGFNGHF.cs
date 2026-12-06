using System.Collections.Generic;
using UnityEngine;

public class PIPGKGFNGHF
{
	public Dictionary<Transform, JDNNDBKCCHO> CJGGMGEDAPJ = new Dictionary<Transform, JDNNDBKCCHO>();

	public IPGHHHPFLLB MAFGBGEHLBJ = IPGHHHPFLLB.XZ;

	public HPHLFAGNIAN IILIHAJGFOP;

	public Transform IBOPHNHGFFB;

	public Transform JICBBPKPFFC(Transform IEELGIJIDAL, Vector3 ACCPPFCJFKG)
	{
		ACCPPFCJFKG = ACCPPFCJFKG.normalized;
		Vector3 vector = IEELGIJIDAL.TransformPoint(Vector3.zero);
		float num = float.NegativeInfinity;
		Transform result = null;
		foreach (KeyValuePair<Transform, JDNNDBKCCHO> item in CJGGMGEDAPJ)
		{
			Transform key = item.Key;
			if (key == null || key == IEELGIJIDAL || !key.gameObject.activeInHierarchy)
			{
				continue;
			}
			Vector3 zero = Vector3.zero;
			Vector3 rhs = key.transform.TransformPoint(zero) - vector;
			float num2 = Vector3.Dot(ACCPPFCJFKG, rhs);
			if (!(num2 <= 0f))
			{
				float num3 = num2 / rhs.sqrMagnitude;
				if (num3 > num)
				{
					num = num3;
					result = key;
				}
			}
		}
		return result;
	}

	private void BHMGLFGDPGC()
	{
		if (!(IBOPHNHGFFB == null) && CJGGMGEDAPJ.TryGetValue(IBOPHNHGFFB, out var value))
		{
			IILIHAJGFOP?.Invoke(value);
		}
	}

	public virtual Transform KDDFAMFAILM(Transform IEELGIJIDAL)
	{
		return MAFGBGEHLBJ switch
		{
			IPGHHHPFLLB.XY => JICBBPKPFFC(IEELGIJIDAL, Vector3.right), 
			IPGHHHPFLLB.XZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.right), 
			IPGHHHPFLLB.YZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.forward), 
			_ => null, 
		};
	}

	public virtual Transform CBNKHOOLFGH(Transform IEELGIJIDAL)
	{
		return MAFGBGEHLBJ switch
		{
			IPGHHHPFLLB.XY => JICBBPKPFFC(IEELGIJIDAL, Vector3.left), 
			IPGHHHPFLLB.XZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.left), 
			IPGHHHPFLLB.YZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.back), 
			_ => null, 
		};
	}

	public void LANOHJBHLHJ(Transform OFMMBJAKPIN, uint PIAMDHFALPF = 0u, object LCHDHKPOFMB = null)
	{
		if (!CJGGMGEDAPJ.ContainsKey(OFMMBJAKPIN))
		{
			JDNNDBKCCHO jDNNDBKCCHO = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.TransformNavigableItem) as JDNNDBKCCHO;
			jDNNDBKCCHO.LPGHBBNLIFA(OFMMBJAKPIN, PIAMDHFALPF, LCHDHKPOFMB);
			CJGGMGEDAPJ.Add(OFMMBJAKPIN, jDNNDBKCCHO);
		}
	}

	public void CJBLFODDPPP()
	{
		if (!(IBOPHNHGFFB == null))
		{
			Transform transform = MEJOJOBEFIF(IBOPHNHGFFB);
			if (transform != null)
			{
				IBOPHNHGFFB = transform;
				BHMGLFGDPGC();
			}
		}
	}

	public virtual Transform OHHCJBMNMNM(Transform IEELGIJIDAL)
	{
		return MAFGBGEHLBJ switch
		{
			IPGHHHPFLLB.XY => JICBBPKPFFC(IEELGIJIDAL, Vector3.up), 
			IPGHHHPFLLB.XZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.forward), 
			IPGHHHPFLLB.YZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.up), 
			_ => null, 
		};
	}

	public virtual Transform MEJOJOBEFIF(Transform IEELGIJIDAL)
	{
		return MAFGBGEHLBJ switch
		{
			IPGHHHPFLLB.XY => JICBBPKPFFC(IEELGIJIDAL, Vector3.down), 
			IPGHHHPFLLB.XZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.back), 
			IPGHHHPFLLB.YZ => JICBBPKPFFC(IEELGIJIDAL, Vector3.down), 
			_ => null, 
		};
	}

	public void OCJHPGDFPFE(Transform OFMMBJAKPIN)
	{
		if (CJGGMGEDAPJ.TryGetValue(OFMMBJAKPIN, out var _))
		{
			IBOPHNHGFFB = OFMMBJAKPIN;
			BHMGLFGDPGC();
		}
	}

	public void BPHECINOEEH(Transform OFMMBJAKPIN)
	{
		if (IBOPHNHGFFB == OFMMBJAKPIN)
		{
			IBOPHNHGFFB = null;
		}
		if (CJGGMGEDAPJ.ContainsKey(OFMMBJAKPIN))
		{
			CJGGMGEDAPJ.Remove(OFMMBJAKPIN);
		}
	}

	public void FKBEHNIDJED()
	{
		foreach (KeyValuePair<Transform, JDNNDBKCCHO> item in CJGGMGEDAPJ)
		{
			EAHFCLCHNPL.MGBABOEPEIH(item.Value);
		}
		CJGGMGEDAPJ.Clear();
	}

	public void JMMADKIFBGG()
	{
		if (!(IBOPHNHGFFB == null))
		{
			Transform transform = OHHCJBMNMNM(IBOPHNHGFFB);
			if (transform != null)
			{
				IBOPHNHGFFB = transform;
				BHMGLFGDPGC();
			}
		}
	}

	public void APMKNMMDMPM()
	{
		if (!(IBOPHNHGFFB == null))
		{
			Transform transform = CBNKHOOLFGH(IBOPHNHGFFB);
			if (transform != null)
			{
				IBOPHNHGFFB = transform;
				BHMGLFGDPGC();
			}
		}
	}

	public void BNPCNOGADAN()
	{
		if (!(IBOPHNHGFFB == null))
		{
			Transform transform = KDDFAMFAILM(IBOPHNHGFFB);
			if (transform != null)
			{
				IBOPHNHGFFB = transform;
				BHMGLFGDPGC();
			}
		}
	}
}
