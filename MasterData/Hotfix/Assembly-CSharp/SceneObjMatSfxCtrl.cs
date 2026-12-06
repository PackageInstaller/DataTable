using UnityEngine;

[ExecuteInEditMode]
public class SceneObjMatSfxCtrl : MonoBehaviour
{
	private enum EKCCCCGCBHN
	{
		eNone,
		eFadeDown,
		eFadeUp,
		eInterval,
		eRunning
	}

	public DLKCFCPAFPC easingType;

	public float delay = 0.1f;

	public float interval;

	public float duration = 0.5f;

	[Range(0f, 1f)]
	public float maxalpha = 1f;

	[Range(0f, 1f)]
	public float minalpha;

	private MeshRenderer DLJMAMKMBKA;

	private EKCCCCGCBHN AKNJKOFMJOE;

	private float NIOIIIDOIKK;

	private float HJBFEELHLDF;

	private EIHDBNODNHE LOHOCMJLEAC;

	public static int cVarKey = Shader.PropertyToID("_GlowIntensity");

	private Material EDHLFNLOIDK;

	private Material[] AIKMBAEMMBH;

	private void KFMMBLOANJP()
	{
		if (DLJMAMKMBKA == null)
		{
			DLJMAMKMBKA = GetComponent<MeshRenderer>();
		}
		if (EDHLFNLOIDK == null)
		{
			EDHLFNLOIDK = DLJMAMKMBKA.sharedMaterial;
			AIKMBAEMMBH = DLJMAMKMBKA.sharedMaterials;
		}
		switch (AKNJKOFMJOE)
		{
		case EKCCCCGCBHN.eNone:
			NIOIIIDOIKK += Time.deltaTime;
			if (delay < NIOIIIDOIKK)
			{
				AKNJKOFMJOE = EKCCCCGCBHN.eFadeDown;
				NIOIIIDOIKK = 0f;
			}
			break;
		case EKCCCCGCBHN.eFadeDown:
			NIOIIIDOIKK = 0f;
			if (duration > 0f)
			{
				DPPJFGPIFPO(maxalpha, minalpha, duration, easingType);
				HJBFEELHLDF = minalpha;
				AKNJKOFMJOE = EKCCCCGCBHN.eRunning;
			}
			else
			{
				IAPMMJGCLGM(minalpha);
				AKNJKOFMJOE = EKCCCCGCBHN.eInterval;
			}
			break;
		case EKCCCCGCBHN.eFadeUp:
			NIOIIIDOIKK = 0f;
			if (duration > 0f)
			{
				DPPJFGPIFPO(minalpha, maxalpha, duration, easingType);
				HJBFEELHLDF = maxalpha;
				AKNJKOFMJOE = EKCCCCGCBHN.eRunning;
			}
			else
			{
				IAPMMJGCLGM(maxalpha);
				AKNJKOFMJOE = EKCCCCGCBHN.eInterval;
			}
			break;
		case EKCCCCGCBHN.eInterval:
			NIOIIIDOIKK += Time.deltaTime;
			if (NIOIIIDOIKK > interval)
			{
				if (HJBFEELHLDF >= maxalpha)
				{
					AKNJKOFMJOE = EKCCCCGCBHN.eFadeDown;
				}
				else
				{
					AKNJKOFMJOE = EKCCCCGCBHN.eFadeUp;
				}
			}
			break;
		case EKCCCCGCBHN.eRunning:
			if (LOHOCMJLEAC != null && !LOHOCMJLEAC.OGLKPEKPCIA)
			{
				LOHOCMJLEAC.Update(Time.fixedDeltaTime);
				IAPMMJGCLGM(LOHOCMJLEAC.IMBDBDFDNLH);
			}
			else
			{
				AKNJKOFMJOE = EKCCCCGCBHN.eInterval;
				NIOIIIDOIKK = 0f;
			}
			break;
		}
	}

	public void Update()
	{
		if (Application.isPlaying)
		{
			KFMMBLOANJP();
		}
	}

	private void DPPJFGPIFPO(float FEJNILNCPEL, float BHPNAHLMIHE, float GLMFLEDLPEK, DLKCFCPAFPC PAPJDGEPNMB)
	{
		if (LOHOCMJLEAC == null)
		{
			LOHOCMJLEAC = new EIHDBNODNHE(FEJNILNCPEL, BHPNAHLMIHE, GLMFLEDLPEK, PAPJDGEPNMB);
		}
		else
		{
			LOHOCMJLEAC.HBGHGKJEBNF(FEJNILNCPEL, BHPNAHLMIHE, GLMFLEDLPEK, PAPJDGEPNMB);
		}
	}

	public void Awake()
	{
	}

	private void IAPMMJGCLGM(float NCAKKBGLALN)
	{
		if (EDHLFNLOIDK != null)
		{
			EDHLFNLOIDK.SetFloat(cVarKey, NCAKKBGLALN);
		}
		if (AIKMBAEMMBH == null)
		{
			return;
		}
		for (int i = 0; i < AIKMBAEMMBH.Length; i++)
		{
			if (AIKMBAEMMBH[i] != null)
			{
				AIKMBAEMMBH[i].SetFloat(cVarKey, NCAKKBGLALN);
			}
		}
	}
}
