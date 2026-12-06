using System.Runtime.CompilerServices;
using UnityEngine;

namespace Live2D.Cubism.Framework.MouthMovement;

public sealed class CubismAutoMouthInput : MonoBehaviour
{
	[SerializeField]
	public float Timescale = 10f;

	[CompilerGenerated]
	private CubismMouthController LNLIMIHDPMK__BackingField;

	[CompilerGenerated]
	private float HCKPJGHAHHO__BackingField;

	private CubismMouthController KENCAHHFCJN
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

	private void Start()
	{
		KENCAHHFCJN = GetComponent<CubismMouthController>();
	}

	public void Reset()
	{
		FGHOGOPGPKH = 0f;
	}

	private void LateUpdate()
	{
		if (!(KENCAHHFCJN == null))
		{
			FGHOGOPGPKH += Time.deltaTime * Timescale;
			Debug.Log(" AutoMouseInput  MouseOpening" + Mathf.Abs(Mathf.Sin(FGHOGOPGPKH)) + " name " + gameObject.name);
			KENCAHHFCJN.MouthOpening = Mathf.Abs(Mathf.Sin(FGHOGOPGPKH));
		}
	}
}
