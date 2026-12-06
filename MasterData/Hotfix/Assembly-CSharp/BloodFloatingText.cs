using System;
using UnityEngine;
using UnityEngine.UI;

public class BloodFloatingText : MonoBehaviour
{
	public Color HitColor = Color.white;

	public Color CriticalColor = Color.white;

	public Color ScratchColor = Color.white;

	public Color BreakColor = Color.white;

	public Color InmmunityColor = Color.white;

	public Color HealColor = Color.white;

	public Color SuppressColor = Color.white;

	public Color SuppressOverflowColor = Color.white;

	private Text EEKBFMJNDEP;

	public float FadeTime = 0.05f;

	public float DurationTime = 0.03f;

	public Vector3 Offset = Vector3.zero;

	public int NormalTxtSize = 28;

	public int SuppressTxtSize = 22;

	private Vector3 OPADFCOKLIM;

	public Vector3 truePosition;

	private float PIPDPAOGMOK;

	private string DEMILDDLMBN;

	private Animator[] NMJKJGOJLMJ;

	private RectTransform AJCPPGBMDJO;

	private RectTransform ACACJMKFMFG;

	private float HHHBGPBDPDB;

	private Animator OKFLJFIDGIM;

	private float OELDDENIHBK = 1f;

	private RectTransform MJNHLHOIFMD
	{
		get
		{
			if (AJCPPGBMDJO == null)
			{
				AJCPPGBMDJO = GetComponent<RectTransform>();
			}
			return AJCPPGBMDJO;
		}
	}

	private RectTransform CIDLCDGMCNN
	{
		get
		{
			if (ACACJMKFMFG == null)
			{
				ACACJMKFMFG = transform.parent.GetComponent<RectTransform>();
			}
			return ACACJMKFMFG;
		}
	}

	public void OJCPMAODILN()
	{
		MJNHLHOIFMD.anchoredPosition = new Vector2(0f, 20000f);
	}

	public void MPKMCJDBBJL(string EFAOABPGIJN, Color DEMILDDLMBN, Vector3 OPADFCOKLIM, int JANPGDKKKIN)
	{
		IIBOKNOLMAJ();
		OKFLJFIDGIM.SetTrigger("Describe");
		EEKBFMJNDEP.color = DEMILDDLMBN;
		EEKBFMJNDEP.text = EFAOABPGIJN;
		if (JANPGDKKKIN > 0 && JANPGDKKKIN != NormalTxtSize)
		{
			EEKBFMJNDEP.fontSize = JANPGDKKKIN;
		}
		this.OPADFCOKLIM = OPADFCOKLIM;
		truePosition = OPADFCOKLIM;
		HJOGOIHDPLO(NMBFAHLNFFF: true);
	}

	public bool PKCIKMMAODB(float PBJNMIALFIJ, Camera CHDILGJOOFN, Camera NKAPEHMHMDB, bool GNJLEGOCDFK)
	{
		if (NKAPEHMHMDB == null || CHDILGJOOFN == null)
		{
			HHHBGPBDPDB -= PBJNMIALFIJ;
			return HHHBGPBDPDB <= 0f;
		}
		PIPDPAOGMOK += PBJNMIALFIJ;
		bool flag = PIPDPAOGMOK > FadeTime;
		if (flag)
		{
			return true;
		}
		float t = GLOHNDDICHG.FMKODGDBAHP(PIPDPAOGMOK / FadeTime);
		Vector3 vector = Vector3.Lerp(OPADFCOKLIM, truePosition, t);
		if (!GNJLEGOCDFK)
		{
			FANJFGBMDJN(vector, NKAPEHMHMDB);
		}
		else
		{
			MJNHLHOIFMD.localScale = Vector3.one * 1.6f;
		}
		MJNHLHOIFMD.localScale *= OELDDENIHBK;
		HNPDKPBBNJF.IHNJBBGADJC(CHDILGJOOFN, vector, CIDLCDGMCNN, MJNHLHOIFMD, NKAPEHMHMDB);
		return flag;
	}

	protected void FANJFGBMDJN(Vector3 CBPMPKEOGPA, Camera NKAPEHMHMDB)
	{
		float num = Math.Abs(CBPMPKEOGPA.y - NKAPEHMHMDB.transform.position.y);
		if (num < 1f)
		{
			num = 1f;
		}
		float num2 = 16.5f / num;
		if ((double)num2 > 1.45)
		{
			num2 = 1.45f;
		}
		MJNHLHOIFMD.localScale = Vector3.one * num2;
	}

	private void Awake()
	{
		IKEFOCHBIIC();
	}

	private void IKEFOCHBIIC()
	{
		EEKBFMJNDEP = transform.Find("Root/GrpDamageText/Content/GrpText/Text_Num").GetComponent<Text>();
		FadeTime = float.Parse(PlayerPrefs.GetFloat("Damage_FadeTime", 3f).ToString());
		OKFLJFIDGIM = BJELBPNBMGF.HFDJAMHIMAA<Animator>(transform, "Root");
		OKFLJFIDGIM.keepAnimatorControllerStateOnDisable = true;
	}

	public void ILLIIPANEOH()
	{
		PIPDPAOGMOK = 0f;
		OKFLJFIDGIM.ResetTrigger("Base");
		OKFLJFIDGIM.ResetTrigger("Crit");
		OKFLJFIDGIM.ResetTrigger("Describe");
		OKFLJFIDGIM.ResetTrigger("SteadyBase");
		OKFLJFIDGIM.SetInteger("Switch", 0);
		gameObject.SetActive(value: false);
		HJOGOIHDPLO(NMBFAHLNFFF: false);
	}

	public void ADPCJJBBAJJ(int EADKNNLDLJJ, Vector3 OPADFCOKLIM, bool LBFHNIPAJJH)
	{
		IIBOKNOLMAJ();
		OKFLJFIDGIM.SetTrigger("SteadyBase");
		OKFLJFIDGIM.SetInteger("Switch", 0);
		if (LBFHNIPAJJH)
		{
			EEKBFMJNDEP.text = MODEFEMEHIF.MNHIACEIELC + EADKNNLDLJJ;
		}
		else
		{
			EEKBFMJNDEP.text = MODEFEMEHIF.KOFEGDNEEFA + EADKNNLDLJJ;
		}
		this.OPADFCOKLIM = OPADFCOKLIM;
		truePosition = OPADFCOKLIM;
		HJOGOIHDPLO(NMBFAHLNFFF: true);
	}

	public void CLMOHFEONNL(int EADKNNLDLJJ, Vector3 OPADFCOKLIM, bool DFOHHLDOJHC)
	{
		IIBOKNOLMAJ();
		if (DFOHHLDOJHC)
		{
			OKFLJFIDGIM.SetTrigger("Crit");
			EEKBFMJNDEP.text = string.Concat(EADKNNLDLJJ);
		}
		else
		{
			OKFLJFIDGIM.SetTrigger("Base");
			EEKBFMJNDEP.text = EADKNNLDLJJ.ToString();
		}
		OKFLJFIDGIM.SetInteger("Switch", 0);
		this.OPADFCOKLIM = OPADFCOKLIM;
		truePosition = OPADFCOKLIM;
		HJOGOIHDPLO(NMBFAHLNFFF: true);
	}

	private void HJOGOIHDPLO(bool NMBFAHLNFFF)
	{
		if (NMJKJGOJLMJ != null)
		{
			Animator[] nMJKJGOJLMJ = NMJKJGOJLMJ;
			for (int i = 0; i < nMJKJGOJLMJ.Length; i++)
			{
				nMJKJGOJLMJ[i].enabled = NMBFAHLNFFF;
			}
		}
	}

	public void EHHDIGMOFAA(int EADKNNLDLJJ, Vector3 OPADFCOKLIM, Vector3 HDNOCNGFILP, string ABKFNBEJDKK, int PAPJDGEPNMB, float NLEPJEHDPIN)
	{
		PIPDPAOGMOK = 0f;
		Vector3 zero = Vector3.zero;
		FIBFCHJMAOJ();
		OJCPMAODILN();
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		if (FadeTime < 0.5f)
		{
			Debug.LogError("血条被篡改了参数：FadeTime = " + FadeTime);
		}
		EADKNNLDLJJ = Math.Abs(EADKNNLDLJJ);
		EEKBFMJNDEP.fontSize = NormalTxtSize;
		switch (ABKFNBEJDKK)
		{
		case "scratch":
			OKFLJFIDGIM.SetTrigger("Describe");
			EEKBFMJNDEP.text = MODEFEMEHIF.CKNPNIMJDCF;
			EEKBFMJNDEP.color = ScratchColor;
			break;
		case "hit":
			OKFLJFIDGIM.SetTrigger("Base");
			OKFLJFIDGIM.SetInteger("Switch", PAPJDGEPNMB);
			EEKBFMJNDEP.text = EADKNNLDLJJ.ToString();
			break;
		case "crit":
			OKFLJFIDGIM.SetTrigger("Crit");
			OKFLJFIDGIM.SetInteger("Switch", PAPJDGEPNMB);
			EEKBFMJNDEP.text = EADKNNLDLJJ.ToString() ?? "";
			break;
		case "#00ff00":
			OKFLJFIDGIM.SetTrigger("Base");
			OKFLJFIDGIM.SetInteger("Switch", 8);
			EEKBFMJNDEP.text = MODEFEMEHIF.MNHIACEIELC + EADKNNLDLJJ;
			break;
		case "limecrit":
			OKFLJFIDGIM.SetTrigger("Crit");
			OKFLJFIDGIM.SetInteger("Switch", 8);
			EEKBFMJNDEP.text = MODEFEMEHIF.MNHIACEIELC + EADKNNLDLJJ;
			break;
		case "break":
			OKFLJFIDGIM.SetTrigger("Describe");
			EEKBFMJNDEP.text = MODEFEMEHIF.IJFPOKOFLGL;
			EEKBFMJNDEP.color = BreakColor;
			break;
		case "immunity":
			OKFLJFIDGIM.SetTrigger("Describe");
			EEKBFMJNDEP.text = MODEFEMEHIF.FDGMODOPBGJ;
			OKFLJFIDGIM.SetInteger("Switch", 0);
			break;
		case "miss":
			OKFLJFIDGIM.SetTrigger("Describe");
			EEKBFMJNDEP.text = MODEFEMEHIF.OGPJLNPPGOC;
			break;
		case "concentrationAdd":
			EEKBFMJNDEP.text = EADKNNLDLJJ.ToString();
			break;
		case "concentrationReduce":
			EEKBFMJNDEP.text = EADKNNLDLJJ.ToString();
			break;
		case "Suppress":
			OKFLJFIDGIM.SetTrigger("SteadyBase");
			OKFLJFIDGIM.SetInteger("Switch", 0);
			EEKBFMJNDEP.text = MODEFEMEHIF.KOFEGDNEEFA + EADKNNLDLJJ;
			break;
		case "ElementSuppress":
			OKFLJFIDGIM.SetTrigger("Describe");
			EEKBFMJNDEP.text = HOMJKCMHFCE.OEFJKLGKDEC(80355);
			break;
		case "SuppressOverflowHurt":
			OKFLJFIDGIM.SetTrigger("SteadyBase");
			OKFLJFIDGIM.SetInteger("Switch", 0);
			EEKBFMJNDEP.text = MODEFEMEHIF.KOFEGDNEEFA + EADKNNLDLJJ;
			break;
		case "WillIncrease":
			OKFLJFIDGIM.SetTrigger("SteadyBase");
			OKFLJFIDGIM.SetInteger("Switch", 0);
			EEKBFMJNDEP.text = MODEFEMEHIF.MNHIACEIELC + EADKNNLDLJJ;
			break;
		case "oxygen":
			OKFLJFIDGIM.SetTrigger("Base");
			OKFLJFIDGIM.SetInteger("Switch", 0);
			EEKBFMJNDEP.text = MODEFEMEHIF.ODBEDLGBGIK;
			break;
		case "BuffImmunity":
			OKFLJFIDGIM.SetTrigger("Describe");
			OKFLJFIDGIM.SetInteger("Switch", 0);
			EEKBFMJNDEP.text = MODEFEMEHIF.LDDNDADFAPP;
			break;
		case "BuffDispel":
			OKFLJFIDGIM.SetTrigger("Describe");
			OKFLJFIDGIM.SetInteger("Switch", 0);
			EEKBFMJNDEP.text = MODEFEMEHIF.IGNIOIACCJL;
			break;
		default:
			EEKBFMJNDEP.color = Color.white;
			EEKBFMJNDEP.text = ABKFNBEJDKK;
			break;
		}
		OKFLJFIDGIM.Update(0f);
		this.OPADFCOKLIM = HDNOCNGFILP;
		truePosition = HDNOCNGFILP + zero;
		HJOGOIHDPLO(NMBFAHLNFFF: true);
		if (NLEPJEHDPIN > 0.1f)
		{
			OELDDENIHBK = NLEPJEHDPIN;
		}
	}

	public void FIBFCHJMAOJ()
	{
		IKEFOCHBIIC();
		EEKBFMJNDEP.text = string.Empty;
		HHHBGPBDPDB = EBCJIPKAPGO.HIBKDNCJMMC(LKPKEOCIFAI.CAHFMCNKGKL.BJAOHJFJNOA);
	}

	private void IIBOKNOLMAJ()
	{
		FIBFCHJMAOJ();
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		if (FadeTime < 0.5f)
		{
			Debug.LogError("血条被篡改了参数：FadeTime = " + FadeTime);
		}
		EEKBFMJNDEP.color = Color.white;
		EEKBFMJNDEP.fontSize = NormalTxtSize;
		OELDDENIHBK = 1f;
	}
}
