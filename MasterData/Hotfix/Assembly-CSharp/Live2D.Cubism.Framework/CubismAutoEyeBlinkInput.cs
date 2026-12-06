using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Live2D.Cubism.Framework;

public sealed class CubismAutoEyeBlinkInput : MonoBehaviour
{
	private enum BEGIOKNKADL
	{
		Idling,
		ClosingEyes,
		OpeningEyes
	}

	[SerializeField]
	[Range(1f, 10f)]
	public float Mean = 2.5f;

	[Range(0.5f, 5f)]
	[SerializeField]
	public float MaximumDeviation = 2f;

	[SerializeField]
	[Range(1f, 20f)]
	public float Timescale = 10f;

	[CompilerGenerated]
	private CubismEyeBlinkController LNLIMIHDPMK__BackingField;

	[CompilerGenerated]
	private float HCKPJGHAHHO__BackingField;

	[CompilerGenerated]
	private BEGIOKNKADL IOBEBDMLDDA__BackingField;

	[CompilerGenerated]
	private float CFLBMKABAOD__BackingField;

	private CubismEyeBlinkController KENCAHHFCJN
	{
		[CompilerGenerated]
		get
		{
			return LNLIMIHDPMK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LNLIMIHDPMK__BackingField = value;
		}
	}

	private float FGHOGOPGPKH
	{
		[CompilerGenerated]
		get
		{
			return HCKPJGHAHHO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HCKPJGHAHHO__BackingField = value;
		}
	}

	private BEGIOKNKADL NAJGOAKOHFA
	{
		[CompilerGenerated]
		get
		{
			return IOBEBDMLDDA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IOBEBDMLDDA__BackingField = value;
		}
	}

	private float GLKDJGBNNFI
	{
		[CompilerGenerated]
		get
		{
			return CFLBMKABAOD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CFLBMKABAOD__BackingField = value;
		}
	}

	private void LateUpdate()
	{
		if (KENCAHHFCJN == null)
		{
			return;
		}
		if (NAJGOAKOHFA == BEGIOKNKADL.Idling)
		{
			FGHOGOPGPKH -= Time.deltaTime;
			if (!(FGHOGOPGPKH < 0f))
			{
				return;
			}
			FGHOGOPGPKH = -(float)Math.PI / 2f;
			GLKDJGBNNFI = 1f;
			NAJGOAKOHFA = BEGIOKNKADL.ClosingEyes;
		}
		FGHOGOPGPKH += Time.deltaTime * Timescale;
		float num = Mathf.Abs(Mathf.Sin(FGHOGOPGPKH));
		if (NAJGOAKOHFA == BEGIOKNKADL.ClosingEyes && num > GLKDJGBNNFI)
		{
			NAJGOAKOHFA = BEGIOKNKADL.OpeningEyes;
		}
		else if (NAJGOAKOHFA == BEGIOKNKADL.OpeningEyes && num < GLKDJGBNNFI)
		{
			num = 1f;
			NAJGOAKOHFA = BEGIOKNKADL.Idling;
			FGHOGOPGPKH = Mean + UnityEngine.Random.Range(0f - MaximumDeviation, MaximumDeviation);
		}
		KENCAHHFCJN.EyeOpening = num;
		GLKDJGBNNFI = num;
	}

	private void Start()
	{
		KENCAHHFCJN = GetComponent<CubismEyeBlinkController>();
	}

	public void Reset()
	{
		FGHOGOPGPKH = 0f;
	}
}
