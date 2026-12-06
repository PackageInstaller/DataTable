using System;
using CommonFrameWork;
using CriWare;
using UnityEngine;
using UnityEngine.UI;

public class AdvAudioSpectrum : MonoBehaviour
{
	public enum DICAIAOCAFN
	{
		BGM,
		Character
	}

	public Vector2 ImageMaxSize = new Vector2(10f, 100f);

	[Range(-10f, 20f)]
	public float ImageSpacing = 2f;

	public string ImagePath;

	public DICAIAOCAFN AudioSourcer = DICAIAOCAFN.Character;

	[PMDFLGNELHJ(0f, 8f)]
	public Vector2Int Range = new Vector2Int(0, 10);

	private float[] GIBENIAFBNJ;

	private Sprite FLOELFAKHON;

	private Image[] BIMEILDMFGA;

	private CriAtomExOutputAnalyzer AGGFKJNLFAJ;

	private CriAtomSource IKGFNGNCGHI;

	private bool PGOIEFNJDPH;

	public CriAtomExOutputAnalyzer JFHDCOFLJDD
	{
		get
		{
			if (AGGFKJNLFAJ == null)
			{
				CriAtomExOutputAnalyzer.Config config = new CriAtomExOutputAnalyzer.Config
				{
					enableLevelmeter = true,
					enableSpectrumAnalyzer = true,
					numSpectrumAnalyzerBands = 10,
					numCapturedPcmSamples = 2048
				};
				AGGFKJNLFAJ = new CriAtomExOutputAnalyzer(config);
			}
			return AGGFKJNLFAJ;
		}
	}

	public CriAtomSource AOJBGEFOJKO
	{
		get
		{
			return IKGFNGNCGHI;
		}
		set
		{
			IKGFNGNCGHI = value;
			if (GAHCMIAPJCD != null)
			{
				GAHCMIAPJCD(IKGFNGNCGHI);
			}
		}
	}

	public event Action<CriAtomSource> GAHCMIAPJCD;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
		if (FLOELFAKHON != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FLOELFAKHON);
		}
		FLOELFAKHON = null;
	}

	private void MFJJAKJAMNN(Image HOLIGFLIEDK, int JFDBEBMJNEE, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ((!float.IsInfinity(IMBDBDFDNLH)) ? Mathf.Abs(IMBDBDFDNLH) : 0f);
		HOLIGFLIEDK.rectTransform.sizeDelta = Vector2.Lerp(HOLIGFLIEDK.rectTransform.sizeDelta, new Vector2(ImageMaxSize.x, Mathf.Clamp(IMBDBDFDNLH * (ImageMaxSize.y + (float)(JFDBEBMJNEE * JFDBEBMJNEE) * 0.5f), 0f, ImageMaxSize.y)), Time.deltaTime * 15f);
	}

	private void BPDAEFCNHNN(int JNPBNOMGHLB)
	{
		BIMEILDMFGA = new Image[JNPBNOMGHLB];
		for (int i = 0; i < BIMEILDMFGA.Length; i++)
		{
			if (!(BIMEILDMFGA[i] == null))
			{
				continue;
			}
			GameObject gameObject = new GameObject("spectrum" + i);
			Image image = gameObject.AddComponent<Image>();
			if (FLOELFAKHON != null)
			{
				image.sprite = FLOELFAKHON;
				if (transform.name == "SoundWave")
				{
					image.color = Color.white;
					PGOIEFNJDPH = true;
				}
				else
				{
					image.color = Color.cyan;
				}
			}
			BIMEILDMFGA[i] = image;
			gameObject.transform.SetParent(transform);
			gameObject.transform.localScale = Vector3.one;
			gameObject.layer = base.gameObject.layer;
			image.rectTransform.anchoredPosition = new Vector2((ImageMaxSize.x + ImageSpacing) * (float)i, 0f);
			image.rectTransform.sizeDelta = Vector2.zero;
		}
	}

	private void Start()
	{
		MONKIPLBIDJ();
	}

	public void IOPMAIBIDCI(CriAtomSource FBFJCFJIMBJ)
	{
		if (IKGFNGNCGHI != null && IKGFNGNCGHI.status != CriAtomSourceBase.Status.Stop)
		{
			IKGFNGNCGHI.player.StopWithoutReleaseTime();
		}
		AOJBGEFOJKO = FBFJCFJIMBJ;
		IKGFNGNCGHI.AttachToAnalyzer(JFHDCOFLJDD);
	}

	private void MONKIPLBIDJ()
	{
		FLOELFAKHON = Singleton<JIHMNDGPNMF>.Instance.CBCCOEEJCOB(ImagePath);
		BPDAEFCNHNN(Range.y - Range.x);
	}

	public void JBENJENDEGJ()
	{
		Image[] bIMEILDMFGA = BIMEILDMFGA;
		foreach (Image image in bIMEILDMFGA)
		{
			if (!image.rectTransform.sizeDelta.Equals(Vector2.zero))
			{
				image.rectTransform.sizeDelta = Vector2.Lerp(image.rectTransform.sizeDelta, Vector2.zero, Time.deltaTime * 15f);
			}
		}
	}

	private void Update()
	{
		if (IKGFNGNCGHI != null && IKGFNGNCGHI.status == CriAtomSourceBase.Status.Playing)
		{
			JFHDCOFLJDD.GetSpectrumLevels(ref GIBENIAFBNJ);
			if (GIBENIAFBNJ == null)
			{
				return;
			}
			int num = BIMEILDMFGA.Length / 2;
			for (int i = 0; i < GIBENIAFBNJ.Length; i++)
			{
				if (i >= Range.x && i < Range.y)
				{
					if (PGOIEFNJDPH)
					{
						MFJJAKJAMNN(BIMEILDMFGA[i - Range.x], i - Range.x, GIBENIAFBNJ[i]);
					}
					else if (i - Range.x < num)
					{
						MFJJAKJAMNN(BIMEILDMFGA[num + i - Range.x], i - Range.x, GIBENIAFBNJ[i]);
						MFJJAKJAMNN(BIMEILDMFGA[num - (i - Range.x)], i - Range.x, GIBENIAFBNJ[i]);
					}
				}
			}
		}
		else
		{
			JBENJENDEGJ();
		}
	}
}
