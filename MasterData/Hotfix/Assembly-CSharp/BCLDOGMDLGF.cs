using System;
using System.Runtime.CompilerServices;
using FloatingTextSystem;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BCLDOGMDLGF
{
	private const float PJHOGPPFDFA = 1000f;

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	public Func<Vector3, Vector3> DIGBPALPCIE;

	private LuaBindingNew EBPOFLJGDIC;

	private CanvasGroup ABDMLPHPMIP;

	private Text LJEBMNKIGFO;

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

	public void PADJHECFOCO(Vector3 OPADFCOKLIM)
	{
		MNMONHALFDI = OPADFCOKLIM;
		MNMONHALFDI += (Vector3)DOOKADLNFFK.emitRange.EPDMBBHCJCJ();
		Vector3 position = DIGBPALPCIE(MNMONHALFDI);
		position += (Vector3)DOOKADLNFFK.emitRange.EPDMBBHCJCJ();
		MLLNNPOCEDM.transform.position = position;
		GPODLGPMLAP = 840;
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
			_ = 1f * (float)GPODLGPMLAP / (float)IEDAKHPCCEN;
			Vector3 position = DIGBPALPCIE(MNMONHALFDI);
			Vector3 localPosition = MLLNNPOCEDM.transform.parent.InverseTransformPoint(position);
			MLLNNPOCEDM.transform.localPosition = localPosition;
		}
	}

	public BCLDOGMDLGF(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABDMLPHPMIP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas");
		LJEBMNKIGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public void HEFNMPNECFI(string EFAOABPGIJN, FloatingTextPreset AIHIBIFENJL, FloatingTextEmitter LJOMPOBEGII)
	{
		LJEBMNKIGFO.text = EFAOABPGIJN;
		LJEBMNKIGFO.color = AIHIBIFENJL.textColor;
		DOOKADLNFFK = LJOMPOBEGII;
	}
}
