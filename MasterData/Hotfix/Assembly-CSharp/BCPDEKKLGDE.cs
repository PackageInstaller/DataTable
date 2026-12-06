using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class BCPDEKKLGDE
{
	public enum FAMJHILFHOJ
	{
		None,
		Normal,
		Alarm,
		Change,
		MoveFirst,
		AttackFirst,
		DefendFirst
	}

	private const string IELLDPLHBIG = "Scene/status_guard";

	private const string HFLHIHHGGAE = "Scene/status_engage";

	private const string PIPHMMHOPKE = "Scene/status_change";

	private const string DPKMCIDHBHP = "AiTags/AiTag_Status_Move";

	private const string JOBHDDALOGH = "AiTags/AiTag_Status_Attack";

	private const string GNJJLLHFGKE = "AiTags/AiTag_Status_Defend";

	private const uint JHMAAFPMHIF = 6u;

	private FAMJHILFHOJ PMPFNGJLIOL;

	private long HJLEABKMCNM;

	private Dictionary<FAMJHILFHOJ, GameObject> AMONPNAHGKF = new Dictionary<FAMJHILFHOJ, GameObject>();

	private Dictionary<FAMJHILFHOJ, ParticleSystem> LLIJAPFDDKC = new Dictionary<FAMJHILFHOJ, ParticleSystem>();

	private uint OLLGOGIAKFC;

	private bool ACGENNOBIBO;

	public ICollection<GameObject> BFNGFFNJAAA => AMONPNAHGKF.Values;

	private void EIPBIBDPPPM()
	{
		foreach (KeyValuePair<FAMJHILFHOJ, GameObject> item in AMONPNAHGKF)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101170u, item.Value, HJLEABKMCNM);
		}
	}

	public void OBOONDNMPED(FAMJHILFHOJ LDAAMIJPECN)
	{
		PMPFNGJLIOL = LDAAMIJPECN;
	}

	public void NAEICJMDLKH(long NAMIDKOLLDB)
	{
		HJLEABKMCNM = NAMIDKOLLDB;
	}

	public FAMJHILFHOJ JJJALFFELEN()
	{
		return PMPFNGJLIOL;
	}

	private void DDONFEKDGDK(string DAHFGBJIGNM, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		GameObject gameObject = (GameObject)BPNAMLNEDMJ;
		FAMJHILFHOJ key = (FAMJHILFHOJ)LCHDHKPOFMB;
		if (gameObject != null)
		{
			gameObject.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
		}
		gameObject.SetActive(value: false);
		AMONPNAHGKF.Add(key, gameObject);
		LLIJAPFDDKC.Add(key, gameObject.GetComponentInChildren<ParticleSystem>());
		OLLGOGIAKFC++;
		if (OLLGOGIAKFC >= 6)
		{
			ACGENNOBIBO = true;
			EIPBIBDPPPM();
			PADJHECFOCO();
		}
	}

	public void GCOIBHGFMOC()
	{
		OLLGOGIAKFC = 0u;
		ACGENNOBIBO = false;
		foreach (KeyValuePair<FAMJHILFHOJ, GameObject> item in AMONPNAHGKF)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
			}
		}
		AMONPNAHGKF.Clear();
		LLIJAPFDDKC.Clear();
	}

	public void PADJHECFOCO()
	{
		if (!ACGENNOBIBO)
		{
			return;
		}
		foreach (KeyValuePair<FAMJHILFHOJ, GameObject> item in AMONPNAHGKF)
		{
			FAMJHILFHOJ key = item.Key;
			GameObject value = item.Value;
			if (PMPFNGJLIOL == key)
			{
				value.SetActive(value: true);
				LLIJAPFDDKC.get_Item(key)?.Play();
			}
			else
			{
				value.SetActive(value: false);
			}
		}
	}

	public void OCFPMFHEGFK()
	{
		if (!ACGENNOBIBO)
		{
			OLLGOGIAKFC = 0u;
			ACGENNOBIBO = false;
			Singleton<JIHMNDGPNMF>.Instance.PLNADIGFDNH("Scene/status_guard", DDONFEKDGDK, FAMJHILFHOJ.Normal);
			Singleton<JIHMNDGPNMF>.Instance.PLNADIGFDNH("Scene/status_engage", DDONFEKDGDK, FAMJHILFHOJ.Alarm);
			Singleton<JIHMNDGPNMF>.Instance.PLNADIGFDNH("Scene/status_change", DDONFEKDGDK, FAMJHILFHOJ.Change);
			Singleton<JIHMNDGPNMF>.Instance.DBNFBGPNKFL("AiTags/AiTag_Status_Move", DDONFEKDGDK, FAMJHILFHOJ.MoveFirst);
			Singleton<JIHMNDGPNMF>.Instance.DBNFBGPNKFL("AiTags/AiTag_Status_Attack", DDONFEKDGDK, FAMJHILFHOJ.AttackFirst);
			Singleton<JIHMNDGPNMF>.Instance.DBNFBGPNKFL("AiTags/AiTag_Status_Defend", DDONFEKDGDK, FAMJHILFHOJ.DefendFirst);
		}
	}

	public void HDOHIOILNED()
	{
		foreach (KeyValuePair<FAMJHILFHOJ, GameObject> item in AMONPNAHGKF)
		{
			item.Value.SetActive(value: false);
		}
	}
}
