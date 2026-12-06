using System;
using System.Runtime.CompilerServices;
using FloatingTextSystem;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PJKBNEEDKMH
{
	private const float PJHOGPPFDFA = 1000f;

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	public Func<Vector3, Vector3> DIGBPALPCIE;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DJNMCOOJOGI;

	private CanvasGroup ABDMLPHPMIP;

	private Text LJEBMNKIGFO;

	private RectTransform JEEEKEMGOOE;

	private Text BALPIFAECBK;

	private Outline HFKPMHFABBN;

	private RectTransform DLABECIBKKA;

	private Image DMNCJAGECHH;

	private Vector3 MNMONHALFDI;

	private int IEDAKHPCCEN;

	private int GPODLGPMLAP;

	private int OHCLPPIHFBE;

	private FloatingTextEmitter DOOKADLNFFK;

	private Vector2 MAMHEBJEOJH;

	private Vector2 LNDEAOAEBCE;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public bool OCMKMMFMIAG => GPODLGPMLAP <= 0;

	public void HEFNMPNECFI(int IMBDBDFDNLH, bool DFOHHLDOJHC, bool GLBFHOBIALD, FloatingTextPreset AIHIBIFENJL, FloatingTextEmitter LJOMPOBEGII)
	{
		DLABECIBKKA.gameObject.SetActive(DFOHHLDOJHC);
		LJEBMNKIGFO.text = MHJIIPMGNOD.CBLFCCPEIII(KPNIDJECOML.Hp, IMBDBDFDNLH);
		LJEBMNKIGFO.color = AIHIBIFENJL.textColor;
		DMNCJAGECHH.color = AIHIBIFENJL.textColor;
		if (HFKPMHFABBN != null)
		{
			HFKPMHFABBN.effectColor = AIHIBIFENJL.outlineColor;
		}
		DOOKADLNFFK = LJOMPOBEGII;
		JEEEKEMGOOE?.gameObject.SetActive(GLBFHOBIALD);
		if (GLBFHOBIALD && BALPIFAECBK != null)
		{
			BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(2003032);
			BALPIFAECBK.color = AIHIBIFENJL.textColor;
		}
	}

	public void MEGBENKDIPG(string EFAOABPGIJN, FloatingTextPreset AIHIBIFENJL, FloatingTextEmitter LJOMPOBEGII)
	{
		DLABECIBKKA.gameObject.SetActive(value: false);
		LJEBMNKIGFO.text = EFAOABPGIJN;
		LJEBMNKIGFO.color = AIHIBIFENJL.textColor;
		DMNCJAGECHH.color = AIHIBIFENJL.textColor;
		if (HFKPMHFABBN != null)
		{
			HFKPMHFABBN.effectColor = AIHIBIFENJL.outlineColor;
		}
		DOOKADLNFFK = LJOMPOBEGII;
	}

	public PJKBNEEDKMH(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABDMLPHPMIP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
		LJEBMNKIGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Value");
		JEEEKEMGOOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Des");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public void PADJHECFOCO(Vector3 OPADFCOKLIM)
	{
		MNMONHALFDI = OPADFCOKLIM;
		MNMONHALFDI += (Vector3)DOOKADLNFFK.emitRange.EPDMBBHCJCJ();
		Vector3 position = DIGBPALPCIE(MNMONHALFDI);
		position += (Vector3)DOOKADLNFFK.emitRange.EPDMBBHCJCJ();
		MLLNNPOCEDM.transform.position = position;
		IEDAKHPCCEN = UnityEngine.Random.Range((int)(DOOKADLNFFK.lifeTimeRandomRange.x * 1000f), (int)(DOOKADLNFFK.lifeTimeRandomRange.y * 1000f));
		GPODLGPMLAP = IEDAKHPCCEN;
		OHCLPPIHFBE = UnityEngine.Random.Range((int)(DOOKADLNFFK.scaleRandomRange.x * 1000f), (int)(DOOKADLNFFK.scaleRandomRange.y * 1000f));
		switch (DOOKADLNFFK.emitMode.type)
		{
		case OKJJJMHJPED.Linear:
		{
			LinearEmitMode linearEmitMode = DOOKADLNFFK.emitMode as LinearEmitMode;
			MAMHEBJEOJH = linearEmitMode.KPHLGPELAPL();
			LNDEAOAEBCE = linearEmitMode.KLEIFIEPMMN();
			break;
		}
		case OKJJJMHJPED.Parabola:
		{
			ParabolaEmitMode parabolaEmitMode = DOOKADLNFFK.emitMode as ParabolaEmitMode;
			MAMHEBJEOJH = parabolaEmitMode.KPHLGPELAPL();
			LNDEAOAEBCE = parabolaEmitMode.KLEIFIEPMMN();
			break;
		}
		}
		ABDMLPHPMIP.alpha = 0f;
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GPODLGPMLAP > 0)
		{
			GPODLGPMLAP -= (int)(PHLIBECGKMO * 1000f);
			if (GPODLGPMLAP <= 0)
			{
				GPODLGPMLAP = 0;
			}
			float time = 1f - 1f * (float)GPODLGPMLAP / (float)IEDAKHPCCEN;
			ABDMLPHPMIP.alpha = DOOKADLNFFK.alphaCurve.Evaluate(time);
			Vector3 position = DIGBPALPCIE(MNMONHALFDI);
			Vector3 localPosition = MLLNNPOCEDM.transform.parent.InverseTransformPoint(position);
			float num = (float)(IEDAKHPCCEN - GPODLGPMLAP) / 1000f;
			localPosition += (Vector3)(MAMHEBJEOJH * num + 0.5f * LNDEAOAEBCE * num * num);
			MLLNNPOCEDM.transform.localPosition = localPosition;
			Vector3 localScale = Vector3.one * DOOKADLNFFK.scaleCurve.Evaluate(time) * OHCLPPIHFBE / 1000f;
			MLLNNPOCEDM.transform.localScale = localScale;
		}
	}
}
