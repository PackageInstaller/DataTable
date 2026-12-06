using System.Collections.Generic;
using CriWare;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;

public class CriLipsDeformerForAtomSourceEx : CriLipsDeformerForAtomSource
{
	public enum POBOBFFIDKB
	{
		A,
		I,
		U,
		E,
		O
	}

	public bool overrideEmptyMorph;

	public POBOBFFIDKB sourceVowelType;

	public float blendAmountThreshold = 1f;

	public float blendAmountMul = 1f;

	public GameObject sourceObj;

	public KCOENLLBIBO waitForAttachWrapper;

	private CriLipsMorphBlendShapeJapaneseVowel LGLFAEOCODD;

	private bool FEEIPMNKILB;

	private bool EFNLMHEFPGF;

	public const int MAX_LIPS_COUNT = 32;

	private bool LLPJCILNCGC;

	private List<POBOBFFIDKB> DFGHHJPIPOF = new List<POBOBFFIDKB>();

	public bool FPPCFDJLJFN
	{
		get
		{
			return LLPJCILNCGC;
		}
		set
		{
			LLPJCILNCGC = value;
			if (LLPJCILNCGC)
			{
				CriWareAudioController.GKFPFLICCKL(this, sourceObj);
			}
			else
			{
				CriWareAudioController.LPHBONHDMAJ(this, sourceObj);
			}
		}
	}

	private void MGEGAENOIOJ(POBOBFFIDKB PAPJDGEPNMB, float IMBDBDFDNLH, ref CriLipsMouth.MorphTargetBlendAmountAsJapanese IMFIGPIKBEO)
	{
		switch (PAPJDGEPNMB)
		{
		case POBOBFFIDKB.A:
			IMFIGPIKBEO.a = IMBDBDFDNLH;
			break;
		case POBOBFFIDKB.I:
			IMFIGPIKBEO.i = IMBDBDFDNLH;
			break;
		case POBOBFFIDKB.U:
			IMFIGPIKBEO.u = IMBDBDFDNLH;
			break;
		case POBOBFFIDKB.E:
			IMFIGPIKBEO.e = IMBDBDFDNLH;
			break;
		case POBOBFFIDKB.O:
			IMFIGPIKBEO.o = IMBDBDFDNLH;
			break;
		}
	}

	private void OnDestroy()
	{
		LoggerHelper.Info($"[CRIWARE LIPS] OnDestroy. obj={gameObject}, initialized={FEEIPMNKILB}, analyzerCreated={EFNLMHEFPGF}");
		CriWareAudioController.PGDGJFEOLED(this, sourceObj);
		waitForAttachWrapper = null;
		if (EFNLMHEFPGF && atomAnalyzer != null)
		{
			if (atomAnalyzer.isAvailable)
			{
				if (CriLipsAtomPlugin.IsAnalyzerAttachedToPlayer(atomAnalyzer))
				{
					atomAnalyzer.DetachFromAtomExPlayer();
				}
				atomAnalyzer.Dispose();
			}
			atomAnalyzer = null;
			analyzeModule = null;
			EFNLMHEFPGF = false;
		}
		source = null;
		if (FEEIPMNKILB)
		{
			CriLipsAtomPlugin.FinalizeLibrary();
			FEEIPMNKILB = false;
		}
	}

	public void HLDLENINHEL(int IJAFGINLOPA)
	{
		if (overrideEmptyMorph && LipsMorph is CriLipsMorphBlendShapeJapaneseVowel criLipsMorphBlendShapeJapaneseVowel)
		{
			if (LGLFAEOCODD == null)
			{
				LGLFAEOCODD = new CriLipsMorphBlendShapeJapaneseVowel();
				EIIADHMEPGN(criLipsMorphBlendShapeJapaneseVowel, LGLFAEOCODD);
			}
			switch (sourceVowelType)
			{
			case POBOBFFIDKB.A:
				criLipsMorphBlendShapeJapaneseVowel.aIndex = IJAFGINLOPA;
				break;
			case POBOBFFIDKB.E:
				criLipsMorphBlendShapeJapaneseVowel.eIndex = IJAFGINLOPA;
				break;
			case POBOBFFIDKB.I:
				criLipsMorphBlendShapeJapaneseVowel.iIndex = IJAFGINLOPA;
				break;
			case POBOBFFIDKB.O:
				criLipsMorphBlendShapeJapaneseVowel.oIndex = IJAFGINLOPA;
				break;
			case POBOBFFIDKB.U:
				criLipsMorphBlendShapeJapaneseVowel.uIndex = IJAFGINLOPA;
				break;
			}
		}
	}

	private float KPLINBLMANL(SkinnedMeshRenderer PIKMELFJMGI, int IJAFGINLOPA, float EGKLKOMBNJC)
	{
		if (PIKMELFJMGI != null)
		{
			float blendShapeWeight = PIKMELFJMGI.GetBlendShapeWeight(IJAFGINLOPA);
			blendShapeWeight /= 100f;
			if (!(blendShapeWeight < 0.1f))
			{
				return blendShapeWeight;
			}
			return EGKLKOMBNJC;
		}
		return EGKLKOMBNJC;
	}

	public void GCFENACKLMH(GameObject AGFOOEIJDHF)
	{
		if (!(sourceObj == AGFOOEIJDHF))
		{
			CriWareAudioController.PGDGJFEOLED(this, sourceObj);
			sourceObj = AGFOOEIJDHF;
			if (FPPCFDJLJFN && (AGFOOEIJDHF == null || AGFOOEIJDHF.activeInHierarchy))
			{
				CriWareAudioController.GKFPFLICCKL(this, sourceObj);
			}
		}
	}

	public static void JCMKBJMBGMB(SkinnedMeshRenderer ACDFGEMONJC, int JFDBEBMJNEE, float HKBKMKOIBMD)
	{
		if (JFDBEBMJNEE >= 0 && !(ACDFGEMONJC == null) && !(ACDFGEMONJC.sharedMesh == null))
		{
			ACDFGEMONJC.SetBlendShapeWeight(JFDBEBMJNEE, HKBKMKOIBMD);
		}
	}

	private void ACCLEKICEFE(ref CriLipsMouth.MorphTargetBlendAmountAsJapanese IMFIGPIKBEO)
	{
		if (!(LipsMorph is CriLipsMorphBlendShapeJapaneseVowel criLipsMorphBlendShapeJapaneseVowel))
		{
			return;
		}
		DFGHHJPIPOF.Clear();
		if (criLipsMorphBlendShapeJapaneseVowel.aIndex < 0)
		{
			DFGHHJPIPOF.Add(POBOBFFIDKB.A);
		}
		if (criLipsMorphBlendShapeJapaneseVowel.iIndex < 0)
		{
			DFGHHJPIPOF.Add(POBOBFFIDKB.I);
		}
		if (criLipsMorphBlendShapeJapaneseVowel.uIndex < 0)
		{
			DFGHHJPIPOF.Add(POBOBFFIDKB.U);
		}
		if (criLipsMorphBlendShapeJapaneseVowel.eIndex < 0)
		{
			DFGHHJPIPOF.Add(POBOBFFIDKB.E);
		}
		if (criLipsMorphBlendShapeJapaneseVowel.oIndex < 0)
		{
			DFGHHJPIPOF.Add(POBOBFFIDKB.O);
		}
		float num = EDFEPBKMIPG(sourceVowelType, ref IMFIGPIKBEO);
		foreach (POBOBFFIDKB item in DFGHHJPIPOF)
		{
			float b = EDFEPBKMIPG(item, ref IMFIGPIKBEO);
			num = Mathf.Max(num, b);
			MGEGAENOIOJ(sourceVowelType, num, ref IMFIGPIKBEO);
		}
		SkinnedMeshRenderer target = criLipsMorphBlendShapeJapaneseVowel.Target;
		IMFIGPIKBEO.a = KPLINBLMANL(target, criLipsMorphBlendShapeJapaneseVowel.aIndex, IMFIGPIKBEO.a);
		IMFIGPIKBEO.e = KPLINBLMANL(target, criLipsMorphBlendShapeJapaneseVowel.eIndex, IMFIGPIKBEO.e);
		IMFIGPIKBEO.i = KPLINBLMANL(target, criLipsMorphBlendShapeJapaneseVowel.iIndex, IMFIGPIKBEO.i);
		IMFIGPIKBEO.o = KPLINBLMANL(target, criLipsMorphBlendShapeJapaneseVowel.oIndex, IMFIGPIKBEO.o);
		IMFIGPIKBEO.u = KPLINBLMANL(target, criLipsMorphBlendShapeJapaneseVowel.uIndex, IMFIGPIKBEO.u);
	}

	private void Start()
	{
		CriLipsAtomPlugin.InitializeLibrary(32u);
		FEEIPMNKILB = true;
		atomAnalyzer = new CriLipsAtomAnalyzer();
		EFNLMHEFPGF = atomAnalyzer != null;
		analyzeModule = atomAnalyzer;
		if (atomAnalyzer == null || !atomAnalyzer.isAvailable)
		{
			LoggerHelper.Error($"[CRIWARE LIPS] Create analyzer failed. obj={gameObject}");
			return;
		}
		LoggerHelper.Info($"[CRIWARE LIPS] Start. obj={gameObject}.");
		atomAnalyzer.SetSilenceThreshold(silenceThreshold);
		atomAnalyzer.SetSamplingRate(samplingRate);
		atomAnalyzer.mouth.GetInfoAtSilence(out var silenceInfo);
		base.StartForMorphing(silenceInfo);
		if (waitForAttachWrapper != null)
		{
			LoggerHelper.Info($"[CRIWARE LIPS] {gameObject} attach to atom source(in Start function).");
			AttachToAtomSource(waitForAttachWrapper.BIOFEJMNAIB);
			waitForAttachWrapper = null;
		}
	}

	private void EIIADHMEPGN(CriLipsMorphBlendShapeJapaneseVowel GHPAEKKPIOL, CriLipsMorphBlendShapeJapaneseVowel BOMENGCMBML)
	{
		BOMENGCMBML.aIndex = GHPAEKKPIOL.aIndex;
		BOMENGCMBML.eIndex = GHPAEKKPIOL.eIndex;
		BOMENGCMBML.iIndex = GHPAEKKPIOL.iIndex;
		BOMENGCMBML.oIndex = GHPAEKKPIOL.oIndex;
		BOMENGCMBML.uIndex = GHPAEKKPIOL.uIndex;
	}

	public override void CriInternalLateUpdate()
	{
		if (!(source == null) && atomAnalyzer != null && atomAnalyzer.isAvailable)
		{
			atomAnalyzer.GetInfo(out info);
			atomAnalyzer.GetMorphTargetBlendAmountAsJapanese(out blendAmount);
			if (overrideEmptyMorph)
			{
				ACCLEKICEFE(ref blendAmount);
			}
			if (LipsMorph is CriLipsMorphBlendShapeJapaneseVowel criLipsMorphBlendShapeJapaneseVowel)
			{
				JCMKBJMBGMB(criLipsMorphBlendShapeJapaneseVowel.Target, criLipsMorphBlendShapeJapaneseVowel.aIndex, blendAmount.a * 100f);
				JCMKBJMBGMB(criLipsMorphBlendShapeJapaneseVowel.Target, criLipsMorphBlendShapeJapaneseVowel.iIndex, blendAmount.i * 100f);
				JCMKBJMBGMB(criLipsMorphBlendShapeJapaneseVowel.Target, criLipsMorphBlendShapeJapaneseVowel.uIndex, blendAmount.u * 100f);
				JCMKBJMBGMB(criLipsMorphBlendShapeJapaneseVowel.Target, criLipsMorphBlendShapeJapaneseVowel.eIndex, blendAmount.e * 100f);
				JCMKBJMBGMB(criLipsMorphBlendShapeJapaneseVowel.Target, criLipsMorphBlendShapeJapaneseVowel.oIndex, blendAmount.o * 100f);
			}
		}
	}

	public void CMFPKACDKOE()
	{
		if (overrideEmptyMorph && LipsMorph is CriLipsMorphBlendShapeJapaneseVowel bOMENGCMBML && LGLFAEOCODD != null)
		{
			EIIADHMEPGN(LGLFAEOCODD, bOMENGCMBML);
		}
	}

	private float EDFEPBKMIPG(POBOBFFIDKB PAPJDGEPNMB, ref CriLipsMouth.MorphTargetBlendAmountAsJapanese IMFIGPIKBEO)
	{
		float num = 0f;
		switch (PAPJDGEPNMB)
		{
		case POBOBFFIDKB.A:
			num = IMFIGPIKBEO.a;
			break;
		case POBOBFFIDKB.I:
			num = IMFIGPIKBEO.i;
			break;
		case POBOBFFIDKB.U:
			num = IMFIGPIKBEO.u;
			break;
		case POBOBFFIDKB.E:
			num = IMFIGPIKBEO.e;
			break;
		case POBOBFFIDKB.O:
			num = IMFIGPIKBEO.o;
			break;
		}
		return math.remap(0f, 1f, 0f, blendAmountThreshold, num * blendAmountMul);
	}
}
