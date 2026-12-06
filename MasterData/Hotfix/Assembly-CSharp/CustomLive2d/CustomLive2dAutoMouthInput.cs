using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dAutoMouthInput : MonoBehaviour
{
	[SerializeField]
	public float Timescale = 10f;

	[CompilerGenerated]
	private CustomLive2dMouthController LNLIMIHDPMK__BackingField;

	[CompilerGenerated]
	private float HCKPJGHAHHO__BackingField;

	private CustomLive2dMouthController KENCAHHFCJN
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
		KENCAHHFCJN = GetComponent<CustomLive2dMouthController>();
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

	public void Reset()
	{
		FGHOGOPGPKH = 0f;
	}
}
