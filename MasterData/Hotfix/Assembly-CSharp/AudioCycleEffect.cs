using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class AudioCycleEffect : MonoBehaviour
{
	[Serializable]
	public enum PointCountOption
	{
		_512 = 0x200,
		_1024 = 0x400,
		_2048 = 0x800,
		_4096 = 0x1000
	}

	[Serializable]
	public class Wave
	{
		[Header("Range(1, pointCount)")]
		[Range(1f, 512f)]
		public int waveLength = 32;

		public float amplitude = 1f;

		public float offset;

		public float offsetSpeed;

		[NonSerialized]
		public float[] wavesY;

		public int SpectrumID;

		public static float LOPLMOKKEND(float MDLJCPCEJCM, float MKEMAJFGGCH, float CJDONEEEHPD, float NJPCFFBMAFP)
		{
			return Mathf.Sin((MDLJCPCEJCM + MKEMAJFGGCH) * (float)Math.PI * 2f / CJDONEEEHPD) * NJPCFFBMAFP;
		}

		public void BKPCCPNNGIH(float IPCJCCBJMKK)
		{
			if (wavesY == null || wavesY.Length != waveLength)
			{
				wavesY = new float[waveLength];
			}
			float nJPCFFBMAFP = amplitude * IPCJCCBJMKK;
			float num = offsetSpeed * Time.time + offset * 0.5f;
			num %= (float)waveLength;
			for (int i = 0; i < wavesY.Length; i++)
			{
				wavesY[i] = LOPLMOKKEND(i, num, waveLength, nJPCFFBMAFP);
			}
		}
	}

	public PointCountOption PointCountOpt = PointCountOption._2048;

	public float WidthMultiplier = 1f;

	public float AmplitudeMultiplier = 1f;

	public float Radius = 10f;

	public List<Wave> Waves = new List<Wave>();

	private Vector3[] ACCDNIIHALP;

	private Vector3[] PFEKLDAGOOD;

	private Vector3[] CJOBNMDCHAG;

	private float[] JLICOIDDELK;

	private float[] BLDFGPPCKHO;

	private LineRenderer PAFKJFGCDFD;

	private float BEKOOKKCAFC;

	private int IEBKLELCPED => (int)PointCountOpt;

	public void BFINFFIAGKK(float NECKPKCEBJM)
	{
		BEKOOKKCAFC = NECKPKCEBJM;
	}

	private void JOKBLCCCMON()
	{
		KNAHKIBBKLN();
		PAFKJFGCDFD.SetPositions(ACCDNIIHALP);
	}

	private void Awake()
	{
		PAFKJFGCDFD = GetComponent<LineRenderer>();
		if (!PAFKJFGCDFD)
		{
			Debug.LogError("no lineRenderer");
			return;
		}
		_ = PAFKJFGCDFD.useWorldSpace;
		PAFKJFGCDFD.loop = true;
		PAFKJFGCDFD.widthMultiplier = WidthMultiplier;
		PAFKJFGCDFD.useWorldSpace = false;
		JFFKFADIJHO();
	}

	private void KNAHKIBBKLN()
	{
		if (Waves == null || Waves.Count == 0)
		{
			return;
		}
		Array.Copy(BLDFGPPCKHO, JLICOIDDELK, IEBKLELCPED);
		foreach (Wave wave in Waves)
		{
			wave.BKPCCPNNGIH(AmplitudeMultiplier * BEKOOKKCAFC);
			for (int i = 0; i < IEBKLELCPED; i += wave.waveLength)
			{
				for (int j = 0; j < wave.waveLength; j++)
				{
					int num = i + j;
					if (num >= IEBKLELCPED)
					{
						break;
					}
					JLICOIDDELK[num] += wave.wavesY[j];
				}
			}
		}
		for (int k = 0; k < IEBKLELCPED; k++)
		{
			ACCDNIIHALP[k] = PFEKLDAGOOD[k] + CJOBNMDCHAG[k] * JLICOIDDELK[k];
		}
	}

	private void OnValidate()
	{
		if (ACCDNIIHALP != null && ACCDNIIHALP.Length != IEBKLELCPED)
		{
			JFFKFADIJHO();
		}
		if ((bool)PAFKJFGCDFD && PAFKJFGCDFD.widthMultiplier != WidthMultiplier)
		{
			PAFKJFGCDFD.widthMultiplier = WidthMultiplier;
		}
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			BEKOOKKCAFC = 1f;
		}
		JOKBLCCCMON();
	}

	private void JFFKFADIJHO()
	{
		ACCDNIIHALP = new Vector3[IEBKLELCPED];
		PFEKLDAGOOD = new Vector3[IEBKLELCPED];
		CJOBNMDCHAG = new Vector3[IEBKLELCPED];
		JLICOIDDELK = new float[IEBKLELCPED];
		BLDFGPPCKHO = new float[IEBKLELCPED];
		Vector3 down = Vector3.down;
		Vector3 forward = Vector3.forward;
		float num = 360f / (float)IEBKLELCPED;
		for (int i = 0; i < IEBKLELCPED; i++)
		{
			Vector3 vector = Quaternion.AngleAxis(num * (float)i, forward) * down;
			CJOBNMDCHAG[i] = vector;
			PFEKLDAGOOD[i] = vector * Radius;
		}
		Array.Copy(PFEKLDAGOOD, ACCDNIIHALP, IEBKLELCPED);
		PAFKJFGCDFD.positionCount = IEBKLELCPED;
		KNAHKIBBKLN();
		PAFKJFGCDFD.SetPositions(ACCDNIIHALP);
	}
}
