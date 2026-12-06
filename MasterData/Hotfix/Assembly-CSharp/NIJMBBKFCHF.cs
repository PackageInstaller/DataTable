using System;
using System.Runtime.CompilerServices;
using CustomLive2d;
using UnityEngine;

internal sealed class NIJMBBKFCHF
{
	private readonly CustomLive2dExpressionController CBBMKJDLPKF;

	private readonly CustomLive2dMotionController LPEIDJECLJI;

	private readonly CustomLive2dMotions BGPJEFOFBGD;

	private readonly CustomLive2dRender[] BKALDFGNOGO;

	private bool CHJONJEDANL;

	private readonly bool LHPBECBBNFC;

	private bool OJNLLIDKJNH;

	private int PBOACPIJMGE = -1;

	private CustomLive2dMotionData PHLJGJANNEN;

	private bool OKLCJNEEAHK;

	[CompilerGenerated]
	private readonly CustomLive2dMouthController BIIGBCHCGJC__BackingField;

	[CompilerGenerated]
	private readonly CustomLive2dAudioMouthInput FDLGCJGGGID__BackingField;

	[CompilerGenerated]
	private readonly CustomLive2dAutoMouthInput DPFLFCNGIGB__BackingField;

	internal CustomLive2dMouthController AHAGKCAHNIN
	{
		[CompilerGenerated]
		get
		{
			return BIIGBCHCGJC__BackingField;
		}
	}

	internal CustomLive2dAudioMouthInput PGKEDIPBHFK
	{
		[CompilerGenerated]
		get
		{
			return FDLGCJGGGID__BackingField;
		}
	}

	internal CustomLive2dAutoMouthInput NEKKNDBAPCJ
	{
		[CompilerGenerated]
		get
		{
			return DPFLFCNGIGB__BackingField;
		}
	}

	internal void BOFEPGOECPL(string LLJFIHGHKJK, bool EIJJJNEBLLN)
	{
		CustomLive2dMotionData[] lNBKKFJAACP = ((BGPJEFOFBGD != null && BGPJEFOFBGD.motionDataList != null) ? BGPJEFOFBGD.motionDataList.ListMotion : null);
		string text = LLJFIHGHKJK?.Trim();
		CustomLive2dMotionData customLive2dMotionData = IINMFOCDJEG.GBPDGBBILFE(lNBKKFJAACP, text);
		if ((customLive2dMotionData == null || LPEIDJECLJI == null) && !string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException("自定义 Live2D 动作不存在: " + text);
		}
		PHLJGJANNEN = customLive2dMotionData;
		OKLCJNEEAHK = EIJJJNEBLLN;
		if (OJNLLIDKJNH)
		{
			IBEBIHMEPGO();
		}
	}

	internal void GINLOPPCLKJ(string ELCCGHFPCJJ, int DDAOIHHCADB)
	{
		PBOACPIJMGE = NLIKKEAFIEB(ELCCGHFPCJJ, DDAOIHHCADB);
		if (OJNLLIDKJNH)
		{
			NMJAHNNAKKL();
		}
	}

	internal NIJMBBKFCHF(GameObject FPGEFLMBLHH)
	{
		CustomLive2dGraphicObject[] componentsInChildren = FPGEFLMBLHH.GetComponentsInChildren<CustomLive2dGraphicObject>(includeInactive: true);
		foreach (CustomLive2dGraphicObject obj in componentsInChildren)
		{
			obj.StopAllCoroutines();
			obj.enabled = false;
		}
		CustomLive2dLipSynch[] componentsInChildren2 = FPGEFLMBLHH.GetComponentsInChildren<CustomLive2dLipSynch>(includeInactive: true);
		foreach (CustomLive2dLipSynch obj2 in componentsInChildren2)
		{
			obj2.StopAllCoroutines();
			obj2.enabled = false;
		}
		CBBMKJDLPKF = FPGEFLMBLHH.GetComponent<CustomLive2dExpressionController>();
		LPEIDJECLJI = FPGEFLMBLHH.GetComponent<CustomLive2dMotionController>();
		BGPJEFOFBGD = FPGEFLMBLHH.GetComponent<CustomLive2dMotions>();
		BKALDFGNOGO = FPGEFLMBLHH.GetComponentsInChildren<CustomLive2dRender>(includeInactive: true);
		if (FPGEFLMBLHH.GetComponent<CustomLive2dUpdateController>() == null || CBBMKJDLPKF == null || BKALDFGNOGO.Length == 0)
		{
			throw new InvalidOperationException("自定义 Live2D Prefab 组件或表情采样数据不完整: " + FPGEFLMBLHH.name);
		}
		BIIGBCHCGJC__BackingField = FPGEFLMBLHH.GetComponentInChildren<CustomLive2dMouthController>(includeInactive: true);
		FDLGCJGGGID__BackingField = FPGEFLMBLHH.GetComponentInChildren<CustomLive2dAudioMouthInput>(includeInactive: true);
		DPFLFCNGIGB__BackingField = FPGEFLMBLHH.GetComponentInChildren<CustomLive2dAutoMouthInput>(includeInactive: true);
		if (PGKEDIPBHFK != null)
		{
			PGKEDIPBHFK.enabled = false;
		}
		if (NEKKNDBAPCJ != null)
		{
			NEKKNDBAPCJ.enabled = false;
		}
		LHPBECBBNFC = CBBMKJDLPKF.ExpressionsList?.ListExpression != null && CBBMKJDLPKF.ExpressionsList.ListExpression.Length != 0;
		CBBMKJDLPKF.enabled = LHPBECBBNFC;
		if (AHAGKCAHNIN != null)
		{
			AHAGKCAHNIN.enabled = false;
		}
		CustomLive2dAutoEyeBlinkInput component = FPGEFLMBLHH.GetComponent<CustomLive2dAutoEyeBlinkInput>();
		if (component != null)
		{
			component.Mean = 6f;
			component.MaximumDeviation = 1f;
			component.Timescale = 10f;
			component.enabled = LHPBECBBNFC;
		}
		CustomLive2dEyesBlinkController component2 = FPGEFLMBLHH.GetComponent<CustomLive2dEyesBlinkController>();
		if (component2 != null)
		{
			component2.enabled = LHPBECBBNFC;
		}
	}

	private void NMJAHNNAKKL()
	{
		if (PBOACPIJMGE >= 0)
		{
			CBBMKJDLPKF.enabled = true;
			CBBMKJDLPKF.APPPANLOJDL(PBOACPIJMGE);
			if (!CHJONJEDANL)
			{
				KLIPLCAIHBE();
			}
		}
	}

	private void KLIPLCAIHBE()
	{
		if (OJNLLIDKJNH && LHPBECBBNFC && !(AHAGKCAHNIN == null))
		{
			int currentExpressionIndex = CBBMKJDLPKF.CurrentExpressionIndex;
			CustomLive2dExpressionData[] array = CBBMKJDLPKF.ExpressionsList?.ListExpression;
			AHAGKCAHNIN.MouthOpening = ((array != null && currentExpressionIndex >= 0 && currentExpressionIndex < array.Length && array[currentExpressionIndex] != null) ? Mathf.Clamp01(array[currentExpressionIndex].MouthOpenValue) : 0f);
			AHAGKCAHNIN.enabled = false;
			CBBMKJDLPKF.NNANHFAGKBI(CBBMKJDLPKF.PlayedTime);
		}
	}

	internal void CFJPDAPLDJA(string ELCCGHFPCJJ, int DDAOIHHCADB = -1)
	{
		NLIKKEAFIEB(ELCCGHFPCJJ, DDAOIHHCADB);
	}

	private void IBEBIHMEPGO()
	{
		if (!(LPEIDJECLJI == null))
		{
			LPEIDJECLJI.AOGJLPCPFGJ();
			if (PHLJGJANNEN != null)
			{
				LPEIDJECLJI.GGDJNBLADFD(PHLJGJANNEN, 0, 3, OKLCJNEEAHK);
			}
		}
	}

	internal void DKPNPNLCNPB()
	{
		if (!OJNLLIDKJNH)
		{
			OJNLLIDKJNH = true;
			NMJAHNNAKKL();
			IBEBIHMEPGO();
			EKJDNDKOBHC(CHJONJEDANL);
		}
	}

	internal void EKJDNDKOBHC(bool NABNPGELLIP)
	{
		CHJONJEDANL = NABNPGELLIP;
		if (OJNLLIDKJNH && LHPBECBBNFC && !(AHAGKCAHNIN == null))
		{
			if (NABNPGELLIP)
			{
				AHAGKCAHNIN.MouthOpening = 0f;
				AHAGKCAHNIN.enabled = true;
			}
			else
			{
				KLIPLCAIHBE();
			}
		}
	}

	internal bool CDIJOKJLJBN(out Bounds DFADCJIPDON)
	{
		DFADCJIPDON = default;
		bool flag = false;
		CustomLive2dRender[] bKALDFGNOGO = BKALDFGNOGO;
		foreach (CustomLive2dRender customLive2dRender in bKALDFGNOGO)
		{
			if (customLive2dRender == null || !customLive2dRender.isActiveAndEnabled || customLive2dRender.KMMKDFGCGLI <= 0.001f)
			{
				continue;
			}
			MeshRenderer meshRenderer = customLive2dRender.BGPKOKAPLMK;
			if (meshRenderer == null || !meshRenderer.enabled || !meshRenderer.gameObject.activeInHierarchy)
			{
				continue;
			}
			Bounds bounds = meshRenderer.bounds;
			if (!float.IsNaN(bounds.min.y) && !float.IsInfinity(bounds.min.y) && !(bounds.size.sqrMagnitude <= Mathf.Epsilon))
			{
				if (flag)
				{
					DFADCJIPDON.Encapsulate(bounds);
					continue;
				}
				DFADCJIPDON = bounds;
				flag = true;
			}
		}
		return flag;
	}

	private int NLIKKEAFIEB(string ELCCGHFPCJJ, int DDAOIHHCADB)
	{
		if (!IINMFOCDJEG.FLMEKNNALIK(CBBMKJDLPKF.ExpressionsList?.ListExpression, ELCCGHFPCJJ, DDAOIHHCADB, out var KOOLEEOEOHN))
		{
			throw new InvalidOperationException($"自定义 Live2D 表情不存在: {ELCCGHFPCJJ}, index={DDAOIHHCADB}");
		}
		return KOOLEEOEOHN;
	}
}
