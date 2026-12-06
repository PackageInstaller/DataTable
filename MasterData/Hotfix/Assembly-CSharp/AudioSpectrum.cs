using CommonFrameWork;
using CriWare;
using UnityEngine;
using UnityEngine.UI;

public class AudioSpectrum : MonoBehaviour
{
	public enum HKALEABMBBI
	{
		BGM,
		Character
	}

	public Vector2 ImageMaxSize = new Vector2(10f, 100f);

	[Range(-10f, 20f)]
	public float ImageSpacing = 2f;

	public string ImagePath;

	public HKALEABMBBI AudioSourcer = HKALEABMBBI.Character;

	[PMDFLGNELHJ(0f, 8f)]
	public Vector2Int Range = new Vector2Int(0, 10);

	private float[] GIBENIAFBNJ;

	private Sprite FLOELFAKHON;

	private Image[] BIMEILDMFGA;

	private CriAtomExOutputAnalyzer AGGFKJNLFAJ;

	private CriAtomSource IKGFNGNCGHI;

	private bool PGOIEFNJDPH;

	private void Awake()
	{
		FLOELFAKHON = Singleton<JIHMNDGPNMF>.Instance.CBCCOEEJCOB(ImagePath);
		BPDAEFCNHNN(Range.y - Range.x);
		switch (AudioSourcer)
		{
		case HKALEABMBBI.BGM:
			if (CriWareAudioController.IMEHFOJFKKB == null)
			{
				return;
			}
			AGGFKJNLFAJ = CriWareAudioController.LLGJLPGGACL;
			IKGFNGNCGHI = CriWareAudioController.IMEHFOJFKKB.AGFKHGCIBDL.BIOFEJMNAIB;
			break;
		case HKALEABMBBI.Character:
			if (CriWareAudioController.IMEHFOJFKKB == null)
			{
				return;
			}
			AGGFKJNLFAJ = CriWareAudioController.PGIINGDODFM;
			IKGFNGNCGHI = CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB;
			break;
		}
		IKGFNGNCGHI.AttachToAnalyzer(AGGFKJNLFAJ);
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
			image.rectTransform.anchoredPosition = new Vector2((ImageMaxSize.x + ImageSpacing) * (float)i, 0f);
			image.rectTransform.sizeDelta = Vector2.zero;
		}
	}

	public void IOPMAIBIDCI(CriAtomSource BGLFFLNMEBP)
	{
		AGGFKJNLFAJ = AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.JFHDCOFLJDD;
		IKGFNGNCGHI = BGLFFLNMEBP;
		IKGFNGNCGHI.AttachToAnalyzer(AGGFKJNLFAJ);
	}

	private void MFJJAKJAMNN(Image HOLIGFLIEDK, int JFDBEBMJNEE, float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ((!float.IsInfinity(IMBDBDFDNLH)) ? Mathf.Abs(IMBDBDFDNLH) : 0f);
		HOLIGFLIEDK.rectTransform.sizeDelta = Vector2.Lerp(HOLIGFLIEDK.rectTransform.sizeDelta, new Vector2(ImageMaxSize.x, Mathf.Clamp(IMBDBDFDNLH * (ImageMaxSize.y + (float)(JFDBEBMJNEE * JFDBEBMJNEE) * 0.5f), 0f, ImageMaxSize.y)), Time.deltaTime * 15f);
	}

	private void Update()
	{
		if (IKGFNGNCGHI != null && IKGFNGNCGHI.status == CriAtomSourceBase.Status.Playing)
		{
			AGGFKJNLFAJ.GetSpectrumLevels(ref GIBENIAFBNJ);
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
}
