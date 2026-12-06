using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public sealed class CustomLive2dAutoEyeBlinkInput : MonoBehaviour
{
	private enum CCDGFNFKIBN
	{
		Idling,
		ClosingEyes,
		OpeningEyes
	}

	[Range(1f, 10f)]
	[SerializeField]
	public float Mean = 2.5f;

	[Range(0.5f, 5f)]
	[SerializeField]
	public float MaximumDeviation = 2f;

	[SerializeField]
	[Range(1f, 20f)]
	public float Timescale = 10f;

	[CompilerGenerated]
	private CustomLive2dEyesBlinkController LNLIMIHDPMK__BackingField;

	[CompilerGenerated]
	private float HCKPJGHAHHO__BackingField;

	[CompilerGenerated]
	private CCDGFNFKIBN IOBEBDMLDDA__BackingField;

	[CompilerGenerated]
	private float CFLBMKABAOD__BackingField;

	private CustomLive2dEyesBlinkController KENCAHHFCJN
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

	private CCDGFNFKIBN NAJGOAKOHFA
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

	private void Start()
	{
		KENCAHHFCJN = GetComponent<CustomLive2dEyesBlinkController>();
	}

	private void LateUpdate()
	{
		if (KENCAHHFCJN == null)
		{
			return;
		}
		if (NAJGOAKOHFA == CCDGFNFKIBN.Idling)
		{
			FGHOGOPGPKH -= Time.deltaTime;
			if (!(FGHOGOPGPKH < 0f))
			{
				return;
			}
			FGHOGOPGPKH = -(float)Math.PI / 2f;
			GLKDJGBNNFI = 1f;
			NAJGOAKOHFA = CCDGFNFKIBN.ClosingEyes;
		}
		FGHOGOPGPKH += Time.deltaTime * Timescale;
		float num = Mathf.Abs(Mathf.Sin(FGHOGOPGPKH));
		if (NAJGOAKOHFA == CCDGFNFKIBN.ClosingEyes && num > GLKDJGBNNFI)
		{
			NAJGOAKOHFA = CCDGFNFKIBN.OpeningEyes;
		}
		else if (NAJGOAKOHFA == CCDGFNFKIBN.OpeningEyes && num < GLKDJGBNNFI)
		{
			num = 1f;
			NAJGOAKOHFA = CCDGFNFKIBN.Idling;
			FGHOGOPGPKH = Mean + UnityEngine.Random.Range(0f - MaximumDeviation, MaximumDeviation);
		}
		KENCAHHFCJN.EyesOpening = num;
		GLKDJGBNNFI = num;
	}

	public void Reset()
	{
		FGHOGOPGPKH = 0f;
	}
}
