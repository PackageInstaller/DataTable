using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
	public enum FDGBEMCDPMB
	{
		Normal,
		Elite,
		Boss
	}

	public enum AFPKOKEIGBJ
	{
		Current,
		PreCalculate,
		Hit
	}

	public Image healthBar;

	private Material NOBJFIMPJJJ;

	private AFPKOKEIGBJ PLPFGGFIPPJ;

	private float IKMKFIDPLIM = 1f;

	private float DACIINDJGOB = 1f;

	public float hpChangeRate = 0.2f;

	public float colorLerp = 1f;

	public float colorChangeRate = 0.4f;

	private static readonly string GPHPGLDLAPK = "_DISPLAYMODE_CURRENT_HP";

	private static readonly string NIHKNGDHGEN = "_DISPLAYMODE_PRE_CAL_HP";

	private static readonly string IJDCIAPAIOB = "_DISPLAYMODE_HIT_HP";

	private static readonly string HCKIIDBNJIH = "_ENEMYTYPE_NORMAL";

	private static readonly string NENNIHJHPLP = "_ENEMYTYPE_ELITE";

	private static readonly string GODMLHHHKMA = "_ENEMYTYPE_BOSS";

	private static readonly int IKGHBCAJMNJ = Shader.PropertyToID("_CurrentHP");

	private static readonly int BPLJOJJJCED = Shader.PropertyToID("_PreCalHP");

	private static readonly int EOEBICBAEIH = Shader.PropertyToID("_HitHP");

	private static readonly int MGODGNOOOMK = Shader.PropertyToID("_HitHPColorLerp");

	private static readonly int AAPBFODBJPH = Shader.PropertyToID("_LimitHP");

	public AFPKOKEIGBJ KDLDBAJBLGI
	{
		get
		{
			return PLPFGGFIPPJ;
		}
		set
		{
			PLPFGGFIPPJ = value;
			GDHOAHIIIMP(value);
		}
	}

	private void FMLMJGBCFCN()
	{
		if (DACIINDJGOB > IKMKFIDPLIM)
		{
			DACIINDJGOB -= hpChangeRate * Time.deltaTime;
			DACIINDJGOB = Mathf.Max(DACIINDJGOB, IKMKFIDPLIM);
			ENAFPICOJDJ(DACIINDJGOB - IKMKFIDPLIM);
		}
		else if (DACIINDJGOB < IKMKFIDPLIM)
		{
			DACIINDJGOB += hpChangeRate * Time.deltaTime;
			DACIINDJGOB = Mathf.Min(DACIINDJGOB, IKMKFIDPLIM);
			ENAFPICOJDJ(DACIINDJGOB - IKMKFIDPLIM);
		}
		else
		{
			KDLDBAJBLGI = AFPKOKEIGBJ.Current;
		}
		if (colorLerp < 1f)
		{
			colorLerp += colorChangeRate * Time.deltaTime;
			colorLerp = Mathf.Min(colorLerp, 1f);
			NILFIJKFABH(colorLerp);
		}
	}

	public void PNKIJNLHMLH(float DFEOLOMNKLF)
	{
		KDLDBAJBLGI = AFPKOKEIGBJ.Current;
		IKMKFIDPLIM = DFEOLOMNKLF;
		DACIINDJGOB = DFEOLOMNKLF;
		NOBJFIMPJJJ.SetFloat(IKGHBCAJMNJ, DFEOLOMNKLF);
	}

	public void AEJLGHPICIM(float EBJFMLLNGKI)
	{
		KDLDBAJBLGI = AFPKOKEIGBJ.Hit;
		IKMKFIDPLIM -= EBJFMLLNGKI;
		NOBJFIMPJJJ.SetFloat(IKGHBCAJMNJ, IKMKFIDPLIM);
		colorLerp = 0f;
		NOBJFIMPJJJ.SetFloat(MGODGNOOOMK, colorLerp);
	}

	public void KFJNFHEJPJE(float NNFOIKPOANB)
	{
		NOBJFIMPJJJ.SetFloat(BPLJOJJJCED, NNFOIKPOANB);
	}

	private void GDHOAHIIIMP(AFPKOKEIGBJ GDOKHMHOCKH)
	{
		switch (GDOKHMHOCKH)
		{
		default:
			NOBJFIMPJJJ.EnableKeyword(GPHPGLDLAPK);
			NOBJFIMPJJJ.DisableKeyword(NIHKNGDHGEN);
			NOBJFIMPJJJ.DisableKeyword(IJDCIAPAIOB);
			break;
		case AFPKOKEIGBJ.PreCalculate:
			NOBJFIMPJJJ.EnableKeyword(NIHKNGDHGEN);
			NOBJFIMPJJJ.DisableKeyword(GPHPGLDLAPK);
			NOBJFIMPJJJ.DisableKeyword(IJDCIAPAIOB);
			break;
		case AFPKOKEIGBJ.Hit:
			NOBJFIMPJJJ.EnableKeyword(IJDCIAPAIOB);
			NOBJFIMPJJJ.DisableKeyword(NIHKNGDHGEN);
			NOBJFIMPJJJ.DisableKeyword(GPHPGLDLAPK);
			break;
		}
	}

	private void NILFIJKFABH(float DEAPONBAICK)
	{
		NOBJFIMPJJJ.SetFloat(MGODGNOOOMK, DEAPONBAICK);
	}

	public void KIHGLDJJOIN()
	{
		KDLDBAJBLGI = AFPKOKEIGBJ.PreCalculate;
	}

	public void OnEnable()
	{
		NOBJFIMPJJJ = healthBar.material;
	}

	public void KNDPKDAOEHE(float GMFMKLECKOE, float OKNAFNGLPOA)
	{
		ADDFMMGOEBA(GMFMKLECKOE);
		NOBJFIMPJJJ.SetFloat(AAPBFODBJPH, OKNAFNGLPOA);
	}

	private void ENAFPICOJDJ(float EBJFMLLNGKI)
	{
		NOBJFIMPJJJ.SetFloat(EOEBICBAEIH, EBJFMLLNGKI);
	}

	public void ADDFMMGOEBA(float KFHNFNPOOAE)
	{
		KDLDBAJBLGI = AFPKOKEIGBJ.Hit;
		IKMKFIDPLIM = KFHNFNPOOAE;
		NOBJFIMPJJJ.SetFloat(IKGHBCAJMNJ, IKMKFIDPLIM);
		colorLerp = 0f;
		NOBJFIMPJJJ.SetFloat(MGODGNOOOMK, colorLerp);
	}

	public void Update()
	{
		if (KDLDBAJBLGI == AFPKOKEIGBJ.Hit)
		{
			FMLMJGBCFCN();
		}
	}

	public void NBAEJHIMKOE()
	{
		KDLDBAJBLGI = AFPKOKEIGBJ.Current;
	}

	private void IKHCLHJNEON(FDGBEMCDPMB PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		default:
			NOBJFIMPJJJ.EnableKeyword(HCKIIDBNJIH);
			NOBJFIMPJJJ.DisableKeyword(NENNIHJHPLP);
			NOBJFIMPJJJ.DisableKeyword(GODMLHHHKMA);
			break;
		case FDGBEMCDPMB.Elite:
			NOBJFIMPJJJ.EnableKeyword(NENNIHJHPLP);
			NOBJFIMPJJJ.DisableKeyword(HCKIIDBNJIH);
			NOBJFIMPJJJ.DisableKeyword(GODMLHHHKMA);
			break;
		case FDGBEMCDPMB.Boss:
			NOBJFIMPJJJ.EnableKeyword(GODMLHHHKMA);
			NOBJFIMPJJJ.DisableKeyword(HCKIIDBNJIH);
			NOBJFIMPJJJ.DisableKeyword(NENNIHJHPLP);
			break;
		}
	}
}
