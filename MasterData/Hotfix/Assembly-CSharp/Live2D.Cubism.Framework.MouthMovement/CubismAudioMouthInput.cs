using System.Runtime.CompilerServices;
using CriWare;
using UnityEngine;

namespace Live2D.Cubism.Framework.MouthMovement;

[RequireComponent(typeof(CubismMouthController))]
public sealed class CubismAudioMouthInput : MonoBehaviour
{
	[SerializeField]
	private CriAtomSource audioInput;

	[SerializeField]
	public GIAEECDICAJ SamplingQuality;

	[Range(1f, 10f)]
	public float Gain = 1f;

	[Range(0f, 1f)]
	public float Smoothing;

	public float DeltaTime = 0.15f;

	private float BILAIJGNGMJ;

	[CompilerGenerated]
	private float[] OJJKCMEGHHJ__BackingField;

	[CompilerGenerated]
	private float LAHEFJKIEJA__BackingField;

	private float IDBCFPDCLBF;

	[CompilerGenerated]
	private CubismMouthController HJECIPAHCOM__BackingField;

	public CriAtomSource PGKEDIPBHFK
	{
		get
		{
			return audioInput;
		}
		set
		{
			audioInput = value;
		}
	}

	private float[] DNJIBHFCMLC
	{
		[CompilerGenerated]
		get
		{
			return OJJKCMEGHHJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OJJKCMEGHHJ__BackingField = value;
		}
	}

	private float INOLJKDANBC
	{
		[CompilerGenerated]
		get
		{
			return LAHEFJKIEJA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LAHEFJKIEJA__BackingField = value;
		}
	}

	private CubismMouthController KKGEHCPMFDC
	{
		[CompilerGenerated]
		get
		{
			return HJECIPAHCOM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HJECIPAHCOM__BackingField = value;
		}
	}

	private bool IIIIEDEGGIB => DNJIBHFCMLC != null;

	private void OnEnable()
	{
		Debug.Log(" Audio MouthInput OnEnable " + gameObject.name);
		AODPJCLNLKF();
	}

	private void Update()
	{
		if (audioInput == null)
		{
			return;
		}
		BILAIJGNGMJ += Time.deltaTime;
		if (!(BILAIJGNGMJ < DeltaTime))
		{
			BILAIJGNGMJ = 0f;
			float value = AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.JFHDCOFLJDD.GetRms(0) * Gain;
			value = Mathf.Clamp(value, 0f, 1f);
			value = Mathf.SmoothDamp(INOLJKDANBC, value, ref IDBCFPDCLBF, Smoothing * 0.1f);
			if ((double)value <= 0.7 * (double)INOLJKDANBC)
			{
				value = 0f;
			}
			Debug.Log(" AudioMouseInput  MouseOpening: " + value + " name: " + gameObject.name);
			KKGEHCPMFDC.MouthOpening = value;
			INOLJKDANBC = value;
		}
	}

	private void AODPJCLNLKF()
	{
		if (!IIIIEDEGGIB)
		{
			switch (SamplingQuality)
			{
			case GIAEECDICAJ.VeryHigh:
				DNJIBHFCMLC = new float[256];
				break;
			case GIAEECDICAJ.Maximum:
				DNJIBHFCMLC = new float[512];
				break;
			default:
				DNJIBHFCMLC = new float[256];
				break;
			}
			KKGEHCPMFDC = GetComponent<CubismMouthController>();
		}
	}
}
