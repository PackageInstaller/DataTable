using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class UIGray : MonoBehaviour
{
	private int ILCEFEGDNFB;

	private Material MPBGFFFNNAC;

	private List<Graphic> BNPECOPAEHE = new List<Graphic>();

	private Dictionary<Graphic, Material> MCCFPILJLDK = new Dictionary<Graphic, Material>();

	private bool GCDEAOLEDLO;

	private bool PFFBBGHDPJC;

	public static void HANLDOKMLNO(Transform IIHMKDNGOAA, bool NMBFAHLNFFF)
	{
		if (!(IIHMKDNGOAA == null))
		{
			UIGray uIGray = IIHMKDNGOAA.GetComponent<UIGray>();
			if (uIGray == null)
			{
				uIGray = IIHMKDNGOAA.gameObject.AddComponent<UIGray>();
			}
			uIGray.HANLDOKMLNO(NMBFAHLNFFF);
		}
	}

	private void CBNGHDGNEKJ()
	{
		if (!(MPBGFFFNNAC != null))
		{
			MPBGFFFNNAC = Singleton<JIHMNDGPNMF>.Instance.MDOFIDEIOGB("CombatChrList2ItemV2_ImgAvatar_Desaturation");
			ILCEFEGDNFB = Shader.PropertyToID("_Desaturation");
			MPBGFFFNNAC.SetFloat(ILCEFEGDNFB, 1f);
		}
	}

	public void HANLDOKMLNO(bool JEIOONPKLPN)
	{
		if (PFFBBGHDPJC == JEIOONPKLPN)
		{
			return;
		}
		PFFBBGHDPJC = JEIOONPKLPN;
		LPGHBBNLIFA();
		if (BNPECOPAEHE.Count != 0 && MCCFPILJLDK.Count != 0)
		{
			if (JEIOONPKLPN)
			{
				BLBMCIMPIBO();
			}
			else
			{
				LNFLBHPANIM();
			}
		}
	}

	private void ELJLEKHCAME()
	{
		HANLDOKMLNO(JEIOONPKLPN: true);
	}

	private void LNFLBHPANIM()
	{
		for (int i = 0; i < BNPECOPAEHE.Count; i++)
		{
			Graphic graphic = BNPECOPAEHE.get_Item(i);
			if (!MCCFPILJLDK.TryGetValue(graphic, out var value))
			{
				Debug.LogError("材质球丢失：" + graphic.gameObject.name);
			}
			else
			{
				graphic.material = value;
			}
		}
	}

	private void LPGHBBNLIFA()
	{
		if (!GCDEAOLEDLO)
		{
			GCDEAOLEDLO = true;
			MCCFPILJLDK.Clear();
			BNPECOPAEHE.Clear();
			GetComponentsInChildren(includeInactive: true, BNPECOPAEHE);
			for (int i = 0; i < BNPECOPAEHE.Count; i++)
			{
				Graphic graphic = BNPECOPAEHE.get_Item(i);
				MCCFPILJLDK.set_Item(graphic, graphic.material);
			}
		}
	}

	private void OnDestroy()
	{
		LNFLBHPANIM();
		if (MPBGFFFNNAC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MPBGFFFNNAC);
		}
		MPBGFFFNNAC = null;
		BNPECOPAEHE.Clear();
		BNPECOPAEHE = null;
		MCCFPILJLDK.Clear();
		MCCFPILJLDK = null;
	}

	private void BLBMCIMPIBO()
	{
		CBNGHDGNEKJ();
		for (int i = 0; i < BNPECOPAEHE.Count; i++)
		{
			BNPECOPAEHE.get_Item(i).material = MPBGFFFNNAC;
		}
	}

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	private void IBBEGFINOKC()
	{
		HANLDOKMLNO(JEIOONPKLPN: false);
	}
}
