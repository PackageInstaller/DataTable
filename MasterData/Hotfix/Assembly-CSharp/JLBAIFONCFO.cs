using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;

public class JLBAIFONCFO : FGICJGNGFLB
{
	public UIRichText LKLHEMFLIOB;

	public int NKFEIJOOEBF;

	public NavigableGridLoopMethod CKFJNDLBDCO;

	public NDLPBGGFIIO.BMIKAFKBLKO ALFGDGMLONM;

	public UIRichTextGroupRoot OCJJGAOBAFC;

	public ScrollRect PKFAILNKDKH;

	public void DIAOCBNCOLB()
	{
		LKLHEMFLIOB?.INJMMEAGMBA();
	}

	public bool DEOOHCJODFP()
	{
		if (LKLHEMFLIOB != null)
		{
			return LKLHEMFLIOB.MCLGCBHPCCE.DOPNDNCHIAB;
		}
		return false;
	}

	private void KCDENENBINP()
	{
		for (int i = 0; i < OCJJGAOBAFC.RichTexts.Count; i++)
		{
			if (OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB > 0)
			{
				LKLHEMFLIOB = OCJJGAOBAFC.RichTexts.get_Item(i);
				break;
			}
		}
		if (LKLHEMFLIOB != null)
		{
			LKLHEMFLIOB.MCLGCBHPCCE.DOPNDNCHIAB = true;
			LKLHEMFLIOB.MCLGCBHPCCE.PPJAOBFGOMO = 0;
			if (ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
			{
				DIAOCBNCOLB();
			}
		}
	}

	public void HAPEFBNPIIL()
	{
	}

	public bool BABDJPIMKML()
	{
		int nKFEIJOOEBF = NKFEIJOOEBF;
		int num = OCJJGAOBAFC.LGPAJACHNAB;
		NKFEIJOOEBF = ((CKFJNDLBDCO == NavigableGridLoopMethod.NotLoop) ? Mathf.Clamp(NKFEIJOOEBF + 1, 0, num - 1) : ((NKFEIJOOEBF + 1) % num));
		int num2 = 0;
		UIRichText uIRichText = null;
		for (int i = 0; i < OCJJGAOBAFC.RichTexts.Count; i++)
		{
			num2 += OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB;
			if (num2 > NKFEIJOOEBF)
			{
				uIRichText = OCJJGAOBAFC.RichTexts.get_Item(i);
				break;
			}
		}
		if (LKLHEMFLIOB != null)
		{
			NMMJGBLBMCC();
		}
		if (uIRichText != null)
		{
			uIRichText.MCLGCBHPCCE.DOPNDNCHIAB = true;
			uIRichText.MCLGCBHPCCE.PPJAOBFGOMO = NKFEIJOOEBF - num2 + uIRichText.LGPAJACHNAB;
			LKLHEMFLIOB = uIRichText;
		}
		if (nKFEIJOOEBF != NKFEIJOOEBF && ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
		{
			DIAOCBNCOLB();
		}
		return nKFEIJOOEBF != NKFEIJOOEBF;
	}

	public void GGMBBFPLMHH()
	{
		NKFEIJOOEBF = 0;
		CKFJNDLBDCO = NavigableGridLoopMethod.NotLoop;
		ALFGDGMLONM = NDLPBGGFIIO.BMIKAFKBLKO.Hover;
		LKLHEMFLIOB = null;
		OCJJGAOBAFC = null;
	}

	public Rect LCDHLCCAOCD()
	{
		if (LKLHEMFLIOB != null)
		{
			return LKLHEMFLIOB.AOLKCOOPDGE();
		}
		return default;
	}

	private void PEDJCHLDJLF()
	{
		UIRichText lKLHEMFLIOB = null;
		int num = 0;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		Rect ODKMBEEDKME = default;
		RectTransform viewport = PKFAILNKDKH.viewport;
		Rect rect = viewport.rect;
		for (int i = 0; i < OCJJGAOBAFC.RichTexts.Count; i++)
		{
			if (OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB <= 0)
			{
				continue;
			}
			for (int j = 0; j < OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB; j++)
			{
				RectTransform rectTransform = OCJJGAOBAFC.RichTexts.get_Item(i).rectTransform;
				if (!OCJJGAOBAFC.RichTexts.get_Item(i).AACECAOIBIC(j, ref ODKMBEEDKME))
				{
					continue;
				}
				Vector3 position = rectTransform.TransformPoint(ODKMBEEDKME.center);
				Vector3 point = viewport.InverseTransformPoint(position);
				point.z = 0f;
				if (rect.Contains(point))
				{
					if (point.y - num3 > 0.8f && point.y > num3)
					{
						lKLHEMFLIOB = OCJJGAOBAFC.RichTexts.get_Item(i);
						num = j;
						num3 = point.y;
						num2 = point.x;
					}
					if (Mathf.Abs(point.y - num3) < 1f && point.x < num2)
					{
						lKLHEMFLIOB = OCJJGAOBAFC.RichTexts.get_Item(i);
						num = j;
						num3 = point.y;
						num2 = point.x;
					}
				}
			}
		}
		LKLHEMFLIOB = lKLHEMFLIOB;
		if (LKLHEMFLIOB != null)
		{
			LKLHEMFLIOB.MCLGCBHPCCE.DOPNDNCHIAB = true;
			LKLHEMFLIOB.MCLGCBHPCCE.PPJAOBFGOMO = num;
			int num4 = 0;
			for (int k = 0; k < OCJJGAOBAFC.RichTexts.Count; k++)
			{
				if (OCJJGAOBAFC.RichTexts.get_Item(k) == LKLHEMFLIOB)
				{
					num4 += num;
					break;
				}
				num4 += OCJJGAOBAFC.RichTexts.get_Item(k).LGPAJACHNAB;
			}
			NKFEIJOOEBF = num4;
			if (ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
			{
				DIAOCBNCOLB();
			}
		}
		else
		{
			KCDENENBINP();
		}
	}

	public JLBAIFONCFO()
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

	public bool FEDNPAPIMFJ()
	{
		return true;
	}

	public void LPGHBBNLIFA(UIRichTextGroupRoot IIHMKDNGOAA, NavigableGridLoopMethod GBOIGONNJND, NDLPBGGFIIO.BMIKAFKBLKO GOGBKHFJKGH, ScrollRect LLDLOFBONIN = null)
	{
		CKFJNDLBDCO = GBOIGONNJND;
		ALFGDGMLONM = NDLPBGGFIIO.BMIKAFKBLKO.Click;
		OCJJGAOBAFC = IIHMKDNGOAA;
		PKFAILNKDKH = LLDLOFBONIN;
	}

	public bool NNOKGGENEOD(Vector3 HIBJHKBGELE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool NPDKJJLIDJM()
	{
		int nKFEIJOOEBF = NKFEIJOOEBF;
		int num = OCJJGAOBAFC.LGPAJACHNAB;
		NKFEIJOOEBF = ((CKFJNDLBDCO == NavigableGridLoopMethod.NotLoop) ? Mathf.Clamp(NKFEIJOOEBF - 1, 0, num - 1) : ((NKFEIJOOEBF - 1 + num) % num));
		int num2 = 0;
		UIRichText uIRichText = null;
		for (int i = 0; i < OCJJGAOBAFC.RichTexts.Count; i++)
		{
			num2 += OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB;
			if (num2 > NKFEIJOOEBF)
			{
				uIRichText = OCJJGAOBAFC.RichTexts.get_Item(i);
				break;
			}
		}
		if (LKLHEMFLIOB != null)
		{
			NMMJGBLBMCC();
		}
		if (uIRichText != null)
		{
			uIRichText.MCLGCBHPCCE.DOPNDNCHIAB = true;
			uIRichText.MCLGCBHPCCE.PPJAOBFGOMO = NKFEIJOOEBF - num2 + uIRichText.LGPAJACHNAB;
			LKLHEMFLIOB = uIRichText;
		}
		if (nKFEIJOOEBF != NKFEIJOOEBF && ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
		{
			DIAOCBNCOLB();
		}
		return nKFEIJOOEBF != NKFEIJOOEBF;
	}

	public void NMMJGBLBMCC()
	{
		if (LKLHEMFLIOB != null)
		{
			LKLHEMFLIOB.DBINALOGIDH();
			LKLHEMFLIOB.MCLGCBHPCCE.DOPNDNCHIAB = false;
			LKLHEMFLIOB.MCLGCBHPCCE.PPJAOBFGOMO = 0;
			LKLHEMFLIOB = null;
		}
	}

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		return EAHFCLCHNPL.PDGBGJBODJB.RichTextHrefGroupSelectable;
	}

	public void CBFEHLMNHLO()
	{
		OCJJGAOBAFC.MLKCLAHLBAD();
		NMMJGBLBMCC();
		if (OCJJGAOBAFC.RichTexts.Count > 0 && OCJJGAOBAFC.LGPAJACHNAB > 0)
		{
			if (PKFAILNKDKH == null)
			{
				KCDENENBINP();
			}
			else if (PKFAILNKDKH.viewport != null)
			{
				PEDJCHLDJLF();
			}
			else
			{
				KCDENENBINP();
			}
		}
	}

	public bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		bool result = false;
		switch (JINOKPDFADM)
		{
		case -1:
			result = NPDKJJLIDJM();
			break;
		case 1:
			result = BABDJPIMKML();
			break;
		case 0:
			switch (HIHDCPBDGDB)
			{
			case -1:
				result = NPDKJJLIDJM();
				break;
			case 1:
				result = BABDJPIMKML();
				break;
			}
			break;
		}
		return result;
	}
}
