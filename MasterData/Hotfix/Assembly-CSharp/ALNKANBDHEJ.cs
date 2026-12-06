using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ALNKANBDHEJ
{
	[CompilerGenerated]
	private sealed class DAKJEILEHNI
	{
		public Action clickCallback;

		internal void IONALCKIEOG()
		{
			clickCallback();
		}

		public DAKJEILEHNI()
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
	}

	private Graphic[] MFBAHPHCCDL;

	private UnityAction IDJEEPIACBN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton JMGHHCGJDLF;

	private RectTransform JKOHDPMFACP;

	private Image BKIONMAOIGH;

	private Image GCLAMIDCKEG;

	private RectTransform MCAADKLAFIJ;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JMGHHCGJDLF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESMapMarkDirectionItem");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		BKIONMAOIGH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Arrow");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MCAADKLAFIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Light");
	}

	public void PKBKGFGNFBL(Sprite HJANMMINPGN, float DFIIIILKPPN, Color JFFJFFPCKCA, Action OBCBPFPFOEO)
	{
		DAKJEILEHNI CS_0024_003C_003E8__locals3 = new DAKJEILEHNI();
		CS_0024_003C_003E8__locals3.clickCallback = OBCBPFPFOEO;
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.sprite = HJANMMINPGN;
			GCLAMIDCKEG.color = JFFJFFPCKCA;
			GCLAMIDCKEG.gameObject.JMHGAPHAOEO(HJANMMINPGN != null);
		}
		if (JKOHDPMFACP != null)
		{
			JKOHDPMFACP.localEulerAngles = new Vector3(0f, 0f, DFIIIILKPPN);
		}
		if (BKIONMAOIGH != null)
		{
			BKIONMAOIGH.color = JFFJFFPCKCA;
		}
		if (!(JMGHHCGJDLF != null))
		{
			return;
		}
		GLMNGKPOMNH();
		if (CS_0024_003C_003E8__locals3.clickCallback != null)
		{
			IDJEEPIACBN = () =>
			{
				CS_0024_003C_003E8__locals3.clickCallback();
			};
			JMGHHCGJDLF.onClick.AddListener(IDJEEPIACBN);
		}
	}

	public ALNKANBDHEJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MFBAHPHCCDL = ((MCAADKLAFIJ != null) ? MCAADKLAFIJ.GetComponentsInChildren<Graphic>(includeInactive: true) : Array.Empty<Graphic>());
		JBOLBNLPJDK(KGLHBNLBMMA: false);
	}

	public void FEENCLBGFPF(float GNMBMKEBIKP)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.localScale = Vector3.one * GNMBMKEBIKP;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		JBOLBNLPJDK(KGLHBNLBMMA: false);
		GLMNGKPOMNH();
	}

	public void JBOLBNLPJDK(bool KGLHBNLBMMA)
	{
		MCAADKLAFIJ?.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}

	private void GLMNGKPOMNH()
	{
		if (JMGHHCGJDLF != null && IDJEEPIACBN != null)
		{
			JMGHHCGJDLF.onClick.RemoveListener(IDJEEPIACBN);
		}
		IDJEEPIACBN = null;
	}

	public void JBOLBNLPJDK(bool KGLHBNLBMMA, Color DEMILDDLMBN)
	{
		if (KGLHBNLBMMA)
		{
			for (int i = 0; i < MFBAHPHCCDL.Length; i++)
			{
				Graphic graphic = MFBAHPHCCDL[i];
				if (!(graphic == null))
				{
					Color color = graphic.color;
					graphic.color = new Color(DEMILDDLMBN.r, DEMILDDLMBN.g, DEMILDDLMBN.b, color.a);
				}
			}
		}
		JBOLBNLPJDK(KGLHBNLBMMA);
	}
}
