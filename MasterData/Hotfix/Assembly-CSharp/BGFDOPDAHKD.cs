using System;
using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.UI;

public sealed class BGFDOPDAHKD
{
	private static Texture2D DCGJCAMJOLL;

	private static Sprite NCFJJDBOOIK;

	private static Texture2D PGKAMPLMBIO;

	private static Sprite DPKPFAABFNF;

	private RectTransform HFDIDHOHCOL;

	private Image OKCLNDOCLFE;

	private RectTransform HPJJHEMGIBH;

	private float OHCLPPIHFBE;

	private Vector2 AJHJPAFJFDG;

	private bool ALKNEJAKBIB(DarKovGuideCanvas JAOOCHFJHGJ, DJCCKCFLIDA FJOHFBDLKDH)
	{
		Sprite sprite = MLIJEKFKLFH(FJOHFBDLKDH);
		if (sprite == null)
		{
			return false;
		}
		OKCLNDOCLFE = CNGIIHMCKKL.BPDAEFCNHNN(JAOOCHFJHGJ.NGKDJOAJPGD, "ImgGuideRing", OBOAPHGIHHI: false);
		OKCLNDOCLFE.sprite = sprite;
		OKCLNDOCLFE.color = new Color(1f, 1f, 1f, 0.9f);
		if (!FJOHFBDLKDH.DOIHBEDFAOC && string.IsNullOrEmpty(FJOHFBDLKDH.CKDLKPFGBPM) && sprite.border != Vector4.zero)
		{
			OKCLNDOCLFE.type = Image.Type.Sliced;
		}
		HFDIDHOHCOL = OKCLNDOCLFE.rectTransform;
		HFDIDHOHCOL.anchorMin = new Vector2(0.5f, 0.5f);
		HFDIDHOHCOL.anchorMax = new Vector2(0.5f, 0.5f);
		HFDIDHOHCOL.pivot = new Vector2(0.5f, 0.5f);
		OKCLNDOCLFE.enabled = false;
		return true;
	}

	private static Sprite MLIJEKFKLFH(DJCCKCFLIDA FJOHFBDLKDH)
	{
		if (!string.IsNullOrEmpty(FJOHFBDLKDH.CKDLKPFGBPM))
		{
			Sprite sprite = HONPMNPKCHE(FJOHFBDLKDH.CKDLKPFGBPM);
			if (sprite != null)
			{
				return sprite;
			}
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] ring res load failed res=" + FJOHFBDLKDH.CKDLKPFGBPM + "(替换资源加载失败,回落程序生成的默认圈)");
		}
		if (!FJOHFBDLKDH.DOIHBEDFAOC)
		{
			return GFLMFDFDAHH();
		}
		return MABFCCACFOI();
	}

	private static Sprite HONPMNPKCHE(string DCAPJGFNDFA)
	{
		try
		{
			return PBBDCHLHEGL.EOOJPPCBNLE<Sprite>("Assets/_UI/" + DCAPJGFNDFA);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} ring res load error res={1} err={2}", "[DarKovGuide]", DCAPJGFNDFA, arg));
			return null;
		}
	}

	private static Texture2D HDMCDDBONFF(int MICLJJNHJEA)
	{
		Texture2D texture2D = CJDMLLIPEHI(MICLJJNHJEA);
		Color32[] array = new Color32[MICLJJNHJEA * MICLJJNHJEA];
		float num = (float)(MICLJJNHJEA - 1) * 0.5f;
		float num2 = (float)MICLJJNHJEA * 0.5f;
		float num3 = num2 - (float)MICLJJNHJEA * 0.06f;
		float num4 = Mathf.Max(2f, Mathf.Epsilon);
		for (int i = 0; i < MICLJJNHJEA; i++)
		{
			for (int j = 0; j < MICLJJNHJEA; j++)
			{
				float num5 = (float)j - num;
				float num6 = (float)i - num;
				float num7 = Mathf.Sqrt(num5 * num5 + num6 * num6);
				float num8 = Mathf.Clamp01((num2 - num7) / num4) * Mathf.Clamp01((num7 - num3) / num4);
				array[i * MICLJJNHJEA + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num8 * 255f));
			}
		}
		texture2D.SetPixels32(array);
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		return texture2D;
	}

	private bool JFDADNPPHDH(DarKovGuideCanvas JAOOCHFJHGJ, string DCAPJGFNDFA)
	{
		GameObject gameObject;
		try
		{
			gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>("Assets/_UI/" + DCAPJGFNDFA);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} ring prefab load error res={1} err={2}", "[DarKovGuide]", DCAPJGFNDFA, arg));
			return false;
		}
		if (gameObject == null)
		{
			return false;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, JAOOCHFJHGJ.NGKDJOAJPGD);
		gameObject2.name = "ImgGuideRing";
		HFDIDHOHCOL = gameObject2.transform as RectTransform;
		if (HFDIDHOHCOL == null)
		{
			UnityEngine.Object.Destroy(gameObject2);
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] ring prefab not ui res=" + DCAPJGFNDFA + "(根节点不是 RectTransform,回落静态图/程序圈)");
			return false;
		}
		Vector2 sizeDelta = HFDIDHOHCOL.sizeDelta;
		AJHJPAFJFDG = ((sizeDelta.x > 0f && sizeDelta.y > 0f) ? sizeDelta : Vector2.zero);
		HFDIDHOHCOL.anchorMin = new Vector2(0.5f, 0.5f);
		HFDIDHOHCOL.anchorMax = new Vector2(0.5f, 0.5f);
		HFDIDHOHCOL.pivot = new Vector2(0.5f, 0.5f);
		gameObject2.SetActive(value: false);
		return true;
	}

	public bool LCDPGLOIAGK(DarKovGuideCanvas JAOOCHFJHGJ, DJCCKCFLIDA FJOHFBDLKDH)
	{
		FKBEHNIDJED();
		if (JAOOCHFJHGJ == null || JAOOCHFJHGJ.NGKDJOAJPGD == null || FJOHFBDLKDH == null)
		{
			return false;
		}
		try
		{
			string dCAPJGFNDFA;
			if (string.IsNullOrEmpty(FJOHFBDLKDH.CKDLKPFGBPM))
			{
				dCAPJGFNDFA = (FJOHFBDLKDH.DOIHBEDFAOC ? "Combat/Effect/UIGuideBoxNew_Effect01.prefab" : "Combat/Effect/UIGuideBoxNew_Effect02.prefab");
			}
			else
			{
				dCAPJGFNDFA = FJOHFBDLKDH.CKDLKPFGBPM;
			}
			if (!JFDADNPPHDH(JAOOCHFJHGJ, dCAPJGFNDFA) && !ALKNEJAKBIB(JAOOCHFJHGJ, FJOHFBDLKDH))
			{
				return false;
			}
			Canvas componentInParent = HFDIDHOHCOL.GetComponentInParent<Canvas>();
			Canvas canvas = ((componentInParent != null) ? componentInParent.rootCanvas : null);
			HPJJHEMGIBH = ((canvas != null) ? (canvas.transform as RectTransform) : null);
			OHCLPPIHFBE = ((FJOHFBDLKDH.GGOBDDOCJPC > 0f) ? FJOHFBDLKDH.GGOBDDOCJPC : 1f);
			return true;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} hole ring build failed err={1}(引导圈降级,只保留挖洞)", "[DarKovGuide]", arg));
			FKBEHNIDJED();
			return false;
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (OKCLNDOCLFE != null)
		{
			if (OKCLNDOCLFE.enabled != KGLHBNLBMMA)
			{
				OKCLNDOCLFE.enabled = KGLHBNLBMMA;
			}
		}
		else if (HFDIDHOHCOL != null && HFDIDHOHCOL.gameObject.activeSelf != KGLHBNLBMMA)
		{
			HFDIDHOHCOL.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	public BGFDOPDAHKD()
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

	private static Texture2D MPEPKGKOFMN(int MICLJJNHJEA, float DPFPGBEJCDM)
	{
		Texture2D texture2D = CJDMLLIPEHI(MICLJJNHJEA);
		Color32[] array = new Color32[MICLJJNHJEA * MICLJJNHJEA];
		float num = Mathf.Max(2f, Mathf.Epsilon);
		for (int i = 0; i < MICLJJNHJEA; i++)
		{
			for (int j = 0; j < MICLJJNHJEA; j++)
			{
				float num2 = Mathf.Min(Mathf.Min(j, i), Mathf.Min(MICLJJNHJEA - 1 - j, MICLJJNHJEA - 1 - i));
				float num3 = Mathf.Clamp01((DPFPGBEJCDM - num2) / num);
				array[i * MICLJJNHJEA + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(num3 * 255f));
			}
		}
		texture2D.SetPixels32(array);
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		return texture2D;
	}

	public void FKBEHNIDJED()
	{
		if (HFDIDHOHCOL != null)
		{
			UnityEngine.Object.Destroy(HFDIDHOHCOL.gameObject);
		}
		HFDIDHOHCOL = null;
		OKCLNDOCLFE = null;
		HPJJHEMGIBH = null;
		AJHJPAFJFDG = Vector2.zero;
	}

	private static Sprite GFLMFDFDAHH()
	{
		if (DPKPFAABFNF != null && PGKAMPLMBIO != null)
		{
			return DPKPFAABFNF;
		}
		try
		{
			int num = 128;
			float num2 = (float)num * 0.06f;
			PGKAMPLMBIO = MPEPKGKOFMN(num, num2);
			float num3 = num2 + 2f;
			DPKPFAABFNF = Sprite.Create(PGKAMPLMBIO, new Rect(0f, 0f, num, num), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, new Vector4(num3, num3, num3, num3));
			DPKPFAABFNF.hideFlags = HideFlags.HideAndDontSave;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} frame sprite create failed err={1}", "[DarKovGuide]", arg));
			PGKAMPLMBIO = null;
			DPKPFAABFNF = null;
		}
		return DPKPFAABFNF;
	}

	private static Sprite MABFCCACFOI()
	{
		if (NCFJJDBOOIK != null && DCGJCAMJOLL != null)
		{
			return NCFJJDBOOIK;
		}
		try
		{
			int num = 128;
			DCGJCAMJOLL = HDMCDDBONFF(num);
			NCFJJDBOOIK = Sprite.Create(DCGJCAMJOLL, new Rect(0f, 0f, num, num), new Vector2(0.5f, 0.5f));
			NCFJJDBOOIK.hideFlags = HideFlags.HideAndDontSave;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} ring sprite create failed err={1}", "[DarKovGuide]", arg));
			DCGJCAMJOLL = null;
			NCFJJDBOOIK = null;
		}
		return NCFJJDBOOIK;
	}

	private static Texture2D CJDMLLIPEHI(int MICLJJNHJEA)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/- 3.13816924754161E-125)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_001b: Stack underflow*/ == 5.635647E-10f)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0020: Stack underflow*/ >= /*Error near IL_0020: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void COLDJCAAFOG(Vector2 OEKBDIEELED, float FGCMPAFPBJP, float KLCPEBDGJAM)
	{
		if (HFDIDHOHCOL == null)
		{
			return;
		}
		if (HPJJHEMGIBH != null)
		{
			Vector3 position = HPJJHEMGIBH.TransformPoint(OEKBDIEELED);
			Vector3 vector = HFDIDHOHCOL.parent.InverseTransformPoint(position);
			HFDIDHOHCOL.localPosition = new Vector3(vector.x, vector.y, 0f);
		}
		else
		{
			HFDIDHOHCOL.localPosition = new Vector3(OEKBDIEELED.x, OEKBDIEELED.y, 0f);
		}
		float num = 12f;
		Vector2 sizeDelta = new Vector2(FGCMPAFPBJP * OHCLPPIHFBE + num, KLCPEBDGJAM * OHCLPPIHFBE + num);
		if (OKCLNDOCLFE != null)
		{
			HFDIDHOHCOL.sizeDelta = sizeDelta;
			if (!OKCLNDOCLFE.enabled)
			{
				OKCLNDOCLFE.enabled = true;
			}
			return;
		}
		if (AJHJPAFJFDG.x > 0f)
		{
			HFDIDHOHCOL.localScale = new Vector3(sizeDelta.x / AJHJPAFJFDG.x, sizeDelta.y / AJHJPAFJFDG.y, 1f);
		}
		else
		{
			HFDIDHOHCOL.sizeDelta = sizeDelta;
		}
		if (!HFDIDHOHCOL.gameObject.activeSelf)
		{
			HFDIDHOHCOL.gameObject.SetActive(value: true);
		}
	}
}
