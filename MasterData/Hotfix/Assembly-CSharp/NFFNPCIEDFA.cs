using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class NFFNPCIEDFA
{
	[CompilerGenerated]
	private sealed class NCGNMGKNMBL
	{
		public RectTransform effectRectTrans;

		public float clickAreaEffectRate;

		public NCGNMGKNMBL()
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

		internal void GKPODHAFLJP(object data)
		{
			if (!(effectRectTrans == null))
			{
				effectRectTrans.localScale = Vector3.one * clickAreaEffectRate;
				effectRectTrans.offsetMin = Vector2.zero;
				effectRectTrans.offsetMax = Vector2.zero;
			}
		}
	}

	private static readonly string[] MKPLNDEIJNA = new string[4] { "UIGuideBoxNew_Effect01", "UIGuideBoxNew_Effect02", "UIGuideBoxNew_Effect03", "UIGuideBoxNew_Effect04" };

	private readonly RectTransform KEDAHMLNPLF;

	private readonly List<GameObject> BJNFENBOEDF = new List<GameObject>();

	public NFFNPCIEDFA(RectTransform KEDAHMLNPLF)
	{
		this.KEDAHMLNPLF = KEDAHMLNPLF;
	}

	public void NFDCDHCMMLG()
	{
		foreach (GameObject item in BJNFENBOEDF)
		{
			if ((bool)item)
			{
				Object.Destroy(item);
			}
		}
		BJNFENBOEDF.Clear();
	}

	private static string LDBMEJIKNJA(uint ODMIBDPNFMB)
	{
		uint num = ODMIBDPNFMB - 1;
		if (num >= MKPLNDEIJNA.Length)
		{
			LoggerHelper.Info($"[Tutorial] ClickAreaType: {ODMIBDPNFMB} 没有定义对应类型的特效");
			return null;
		}
		return MKPLNDEIJNA[num];
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		foreach (GameObject item in BJNFENBOEDF)
		{
			if ((bool)item)
			{
				item.SetActive(KGLHBNLBMMA);
			}
		}
	}

	public GameObject FOEEIIOPDOE(uint OMDPMFDBGBO, GameObject PEDANDMBJDE, float NCLGJPKPJJD, Vector2 MKEMAJFGGCH)
	{
		string text = LDBMEJIKNJA(OMDPMFDBGBO);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		Object obj = Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(text, MOAEJIFDJCF: false);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(obj);
		GameObject gameObject = (GameObject)Object.Instantiate(obj, KEDAHMLNPLF);
		gameObject.GGIKAPJFCNL<LayoutElement>().ignoreLayout = true;
		gameObject.GGIKAPJFCNL<Canvas>();
		gameObject.transform.localScale = Vector3.one * NCLGJPKPJJD;
		Vector3 vector = NKKIJGDCLGA.NKAPEHMHMDB.WorldToScreenPoint(PEDANDMBJDE.transform.position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(KEDAHMLNPLF, vector, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera, out var localPoint))
		{
			gameObject.transform.localPosition = localPoint + MKEMAJFGGCH;
		}
		BJNFENBOEDF.Add(gameObject);
		return gameObject;
	}

	public GameObject FHEHOGKLJPK(uint OMDPMFDBGBO, GameObject KMACLHNAHAC, float NCLGJPKPJJD, Transform HNALDJAOKKO, bool HKAPDAGGPIH)
	{
		NCGNMGKNMBL CS_0024_003C_003E8__locals7 = new NCGNMGKNMBL();
		CS_0024_003C_003E8__locals7.clickAreaEffectRate = NCLGJPKPJJD;
		if (HNALDJAOKKO == null)
		{
			HNALDJAOKKO = ((OMDPMFDBGBO == 4) ? KMACLHNAHAC.transform : KMACLHNAHAC.transform.parent);
		}
		string text = LDBMEJIKNJA(OMDPMFDBGBO);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		Object obj = Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE(text, MOAEJIFDJCF: false);
		GameObject gameObject = (GameObject)Object.Instantiate(obj, HNALDJAOKKO);
		gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
		Canvas canvas = gameObject.GGIKAPJFCNL<Canvas>();
		canvas.overrideSorting = true;
		canvas.sortingOrder = 2000;
		CS_0024_003C_003E8__locals7.effectRectTrans = gameObject.GetComponent<RectTransform>();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object data) =>
		{
			if (!(CS_0024_003C_003E8__locals7.effectRectTrans == null))
			{
				CS_0024_003C_003E8__locals7.effectRectTrans.localScale = Vector3.one * CS_0024_003C_003E8__locals7.clickAreaEffectRate;
				CS_0024_003C_003E8__locals7.effectRectTrans.offsetMin = Vector2.zero;
				CS_0024_003C_003E8__locals7.effectRectTrans.offsetMax = Vector2.zero;
			}
		});
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(obj);
		if (HKAPDAGGPIH)
		{
			BJNFENBOEDF.Add(gameObject);
		}
		return gameObject;
	}
}
