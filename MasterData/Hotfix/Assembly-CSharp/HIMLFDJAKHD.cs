using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using WXB;

public class HIMLFDJAKHD : FGICJGNGFLB
{
	public SymbolText LKLHEMFLIOB;

	private int KBBPCPALKPJ;

	public int NKFEIJOOEBF;

	public NavigableGridLoopMethod CKFJNDLBDCO;

	public NDLPBGGFIIO.BMIKAFKBLKO ALFGDGMLONM;

	public SymbolTextGroupRoot OCJJGAOBAFC;

	public ScrollRect PKFAILNKDKH;

	private void PEDJCHLDJLF()
	{
		SymbolText lKLHEMFLIOB = null;
		int kBBPCPALKPJ = 0;
		float num = float.MaxValue;
		float num2 = float.MinValue;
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
					if (point.y - num2 > 0.8f && point.y > num2)
					{
						lKLHEMFLIOB = OCJJGAOBAFC.RichTexts.get_Item(i);
						kBBPCPALKPJ = j;
						num2 = point.y;
						num = point.x;
					}
					if (Mathf.Abs(point.y - num2) < 1f && point.x < num)
					{
						lKLHEMFLIOB = OCJJGAOBAFC.RichTexts.get_Item(i);
						kBBPCPALKPJ = j;
						num2 = point.y;
						num = point.x;
					}
				}
			}
		}
		LKLHEMFLIOB = lKLHEMFLIOB;
		if (LKLHEMFLIOB != null)
		{
			KBBPCPALKPJ = kBBPCPALKPJ;
			Singleton<CIHGFAEIEGA>.Instance.CGNKKJKGCNG(LKLHEMFLIOB, LCDHLCCAOCD());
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

	public void LPGHBBNLIFA(SymbolTextGroupRoot IIHMKDNGOAA, NavigableGridLoopMethod GBOIGONNJND, NDLPBGGFIIO.BMIKAFKBLKO GOGBKHFJKGH, ScrollRect LLDLOFBONIN = null)
	{
		CKFJNDLBDCO = GBOIGONNJND;
		ALFGDGMLONM = NDLPBGGFIIO.BMIKAFKBLKO.Hover;
		OCJJGAOBAFC = IIHMKDNGOAA;
		PKFAILNKDKH = LLDLOFBONIN;
	}

	private void KCDENENBINP()
	{
		for (int i = 0; i < OCJJGAOBAFC.RichTexts.Count; i++)
		{
			if (OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB > 0)
			{
				LKLHEMFLIOB = OCJJGAOBAFC.RichTexts.get_Item(i);
			}
		}
		if (LKLHEMFLIOB != null)
		{
			KBBPCPALKPJ = 0;
			Singleton<CIHGFAEIEGA>.Instance.CGNKKJKGCNG(LKLHEMFLIOB, LCDHLCCAOCD());
			if (ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
			{
				DIAOCBNCOLB();
			}
		}
	}

	public bool NNOKGGENEOD(Vector3 HIBJHKBGELE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		bool result = false;
		switch (HIHDCPBDGDB)
		{
		case -1:
			result = NPDKJJLIDJM();
			break;
		case 1:
			result = BABDJPIMKML();
			break;
		}
		return result;
	}

	public Rect LCDHLCCAOCD()
	{
		Rect ODKMBEEDKME = default;
		if (LKLHEMFLIOB != null)
		{
			LKLHEMFLIOB.AACECAOIBIC(KBBPCPALKPJ, ref ODKMBEEDKME);
			return ODKMBEEDKME;
		}
		return ODKMBEEDKME;
	}

	public void CBFEHLMNHLO()
	{
		NMMJGBLBMCC();
		if (OCJJGAOBAFC.RichTexts.Count > 0 && OCJJGAOBAFC.LGPAJACHNAB > 0)
		{
			if (PKFAILNKDKH == null)
			{
				KCDENENBINP();
			}
			else
			{
				KCDENENBINP();
			}
		}
	}

	public void NMMJGBLBMCC()
	{
		if (LKLHEMFLIOB != null)
		{
			Singleton<CIHGFAEIEGA>.Instance.AJLKBBEGDIH();
			LKLHEMFLIOB = null;
			KBBPCPALKPJ = 0;
		}
	}

	public void GGMBBFPLMHH()
	{
		NKFEIJOOEBF = 0;
		CKFJNDLBDCO = NavigableGridLoopMethod.NotLoop;
		ALFGDGMLONM = NDLPBGGFIIO.BMIKAFKBLKO.Hover;
		LKLHEMFLIOB = null;
		OCJJGAOBAFC = null;
		KBBPCPALKPJ = 0;
	}

	public bool NPDKJJLIDJM()
	{
		int nKFEIJOOEBF = NKFEIJOOEBF;
		int num = OCJJGAOBAFC.LGPAJACHNAB;
		NKFEIJOOEBF = ((CKFJNDLBDCO == NavigableGridLoopMethod.NotLoop) ? Mathf.Clamp(NKFEIJOOEBF - 1, 0, num - 1) : ((NKFEIJOOEBF - 1 + num) % num));
		int num2 = 0;
		SymbolText symbolText = null;
		for (int i = 0; i < OCJJGAOBAFC.RichTexts.Count; i++)
		{
			num2 += OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB;
			if (num2 > NKFEIJOOEBF)
			{
				symbolText = OCJJGAOBAFC.RichTexts.get_Item(i);
				break;
			}
		}
		if (LKLHEMFLIOB != null)
		{
			NMMJGBLBMCC();
		}
		if (symbolText != null)
		{
			KBBPCPALKPJ = NKFEIJOOEBF - num2 + symbolText.LGPAJACHNAB;
			LKLHEMFLIOB = symbolText;
			Singleton<CIHGFAEIEGA>.Instance.CGNKKJKGCNG(LKLHEMFLIOB, LCDHLCCAOCD());
		}
		if (nKFEIJOOEBF != NKFEIJOOEBF && ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
		{
			DIAOCBNCOLB();
		}
		return nKFEIJOOEBF != NKFEIJOOEBF;
	}

	public bool DEOOHCJODFP()
	{
		return LKLHEMFLIOB != null;
	}

	public bool BABDJPIMKML()
	{
		int nKFEIJOOEBF = NKFEIJOOEBF;
		int num = OCJJGAOBAFC.LGPAJACHNAB;
		NKFEIJOOEBF = ((CKFJNDLBDCO == NavigableGridLoopMethod.NotLoop) ? Mathf.Clamp(NKFEIJOOEBF + 1, 0, num - 1) : ((NKFEIJOOEBF + 1) % num));
		int num2 = 0;
		SymbolText symbolText = null;
		for (int i = 0; i < OCJJGAOBAFC.RichTexts.Count; i++)
		{
			num2 += OCJJGAOBAFC.RichTexts.get_Item(i).LGPAJACHNAB;
			if (num2 > NKFEIJOOEBF)
			{
				symbolText = OCJJGAOBAFC.RichTexts.get_Item(i);
				break;
			}
		}
		if (LKLHEMFLIOB != null)
		{
			NMMJGBLBMCC();
		}
		if (symbolText != null)
		{
			KBBPCPALKPJ = NKFEIJOOEBF - num2 + symbolText.LGPAJACHNAB;
			LKLHEMFLIOB = symbolText;
			Singleton<CIHGFAEIEGA>.Instance.CGNKKJKGCNG(LKLHEMFLIOB, LCDHLCCAOCD());
		}
		if (nKFEIJOOEBF != NKFEIJOOEBF && ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
		{
			DIAOCBNCOLB();
		}
		return nKFEIJOOEBF != NKFEIJOOEBF;
	}

	public void HAPEFBNPIIL()
	{
	}

	public bool FEDNPAPIMFJ()
	{
		return true;
	}

	public HIMLFDJAKHD()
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

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void DIAOCBNCOLB()
	{
		if (!(LKLHEMFLIOB != null))
		{
			return;
		}
		SymbolTextEvent component = LKLHEMFLIOB.gameObject.GetComponent<SymbolTextEvent>();
		if (component != null)
		{
			CPHJAFAIBON cPHJAFAIBON = LKLHEMFLIOB.LOJPFABDOCH(KBBPCPALKPJ);
			if (cPHJAFAIBON != null)
			{
				component.BBBGLCLJLNI(cPHJAFAIBON);
			}
		}
	}
}
