using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class GameController : SingleTon<GameController>
{
	public int levelIndex = 1;

	public int baseLevelNum = 8;

	public LLNAPKCLPEE MiniWeapon;

	public bool isShowDoor;

	public Dictionary<uint, COIDLJDMAJC> normalSkills;

	public Dictionary<uint, COIDLJDMAJC> lockedSkills;

	public APBLHAAKPFC gameLevel = new APBLHAAKPFC();

	public List<COIDLJDMAJC> easySkills;

	public bool isInGame = true;

	private int CPLFIIPODHH;

	private int CFFBOMFDBGH;

	private int HDFDGNKIFIK;

	[Header("角色数据")]
	public Vector2 Speed;

	public float FireRate;

	public float CollectRadius;

	public int Damage;

	public float BallisticSpeed;

	public float BulletSize;

	[Header("添加技能")]
	public int SkillId;

	public static JECAKIAOABP FFADEBMDBPB(COIDLJDMAJC OIAPNLFMIFI)
	{
		return new JECAKIAOABP
		{
			IHCHOJFOAAJ = OIAPNLFMIFI.IHCHOJFOAAJ,
			EDNDKJEHOFC = JPKBLHJDOAI.MEKONCAOKFG(OIAPNLFMIFI.EDNDKJEHOFC),
			BFMLOLHOLPC = JPKBLHJDOAI.MEKONCAOKFG(OIAPNLFMIFI.BFMLOLHOLPC),
			AJCPDFKMMIH = OIAPNLFMIFI.AJCPDFKMMIH,
			FDDGAPMEOLE = OIAPNLFMIFI.FDDGAPMEOLE,
			CAPPBKDANJN = (float)OIAPNLFMIFI.CAPPBKDANJN,
			FBEBBFNHCGB = (float)OIAPNLFMIFI.FBEBBFNHCGB,
			NDKCMFPBCPF = (float)OIAPNLFMIFI.NDKCMFPBCPF,
			ADIGPBOOPGC = OIAPNLFMIFI.ADIGPBOOPGC,
			MNJFEGCIAFF = OIAPNLFMIFI.MNJFEGCIAFF,
			FDCJPKBFBHC = OIAPNLFMIFI.FDCJPKBFBHC,
			JKJFFNKCNIF = OIAPNLFMIFI.JKJFFNKCNIF,
			DJBFJOBJEHN = (float)OIAPNLFMIFI.DJBFJOBJEHN,
			EDNHLIPEAFN = (float)OIAPNLFMIFI.EDNHLIPEAFN,
			OAGHCNJHBFJ = (float)OIAPNLFMIFI.OAGHCNJHBFJ,
			OICPBBBMPPH = (float)OIAPNLFMIFI.OICPBBBMPPH,
			CAGJLCGHNGI = (float)OIAPNLFMIFI.CAGJLCGHNGI,
			MICLJJNHJEA = (float)OIAPNLFMIFI.MICLJJNHJEA,
			AKCLENMNPLF = (float)OIAPNLFMIFI.AKCLENMNPLF,
			GJBDLEFPHEN = OIAPNLFMIFI.GJBDLEFPHEN,
			FBGGANHPOHP = (float)OIAPNLFMIFI.FBGGANHPOHP,
			HBGKNBBBFOG = (float)OIAPNLFMIFI.HBGKNBBBFOG,
			MBKACHKKNCE = (float)OIAPNLFMIFI.MBKACHKKNCE
		};
	}

	public void OHOECJHNIEN()
	{
		baseLevelNum = (int)LKPKEOCIFAI.BKCIDJNEJIO.GPILJPDEAJL;
		gameLevel.MEKPALIMJAF = baseLevelNum;
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.CollectExperience, null, null);
	}

	public int BKFCEDFNFJK()
	{
		return CFFBOMFDBGH;
	}

	private new void Awake()
	{
		base.Awake();
		OHOECJHNIEN();
		gameLevel.JJDBINEHHEK = 1;
	}

	private void OnDisable()
	{
		ACHBMGAKEIC.JKCPFNCCNJB -= LOMCEFPKDGF;
		ACHBMGAKEIC.LDNEAKCMHEI -= FLAEACGDFGL;
	}

	private void Update()
	{
	}

	public void CNCFBJFFCED()
	{
		easySkills = new List<COIDLJDMAJC>();
		foreach (KeyValuePair<uint, COIDLJDMAJC> normalSkill in normalSkills)
		{
			if (normalSkill.Value.EDNDKJEHOFC.EFBNCCHMFCE == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().NBLKFEAHHOM)
			{
				easySkills.Add(normalSkill.Value);
			}
		}
	}

	public void HFMFMJFHBNH()
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, COIDLJDMAJC> lockedSkill in lockedSkills)
		{
			if (lockedSkill.Value.IHCHOJFOAAJ > 20)
			{
				list.Add(lockedSkill.Value.IHCHOJFOAAJ);
			}
		}
		foreach (uint item in list)
		{
			lockedSkills.Remove(item);
		}
	}

	private void Start()
	{
		ACHBMGAKEIC.JKCPFNCCNJB += LOMCEFPKDGF;
		ACHBMGAKEIC.LDNEAKCMHEI += FLAEACGDFGL;
	}

	public void FHPJBMFCLCE()
	{
		normalSkills = new Dictionary<uint, COIDLJDMAJC>();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.OMEINNAMEHG.GetDataById(1L).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			COIDLJDMAJC dataById = LKPKEOCIFAI.DBLMBBBCBAH.GetDataById(repeatedField[i]);
			if (!normalSkills.ContainsKey(repeatedField[i]))
			{
				normalSkills.Add(repeatedField[i], dataById);
			}
		}
	}

	public void LOMCEFPKDGF()
	{
		isShowDoor = false;
		levelIndex++;
		PoolManager.IMEHFOJFKKB.HAJMDLEBEEF();
		SingleTon<PlayerComponents>.IMEHFOJFKKB.canController = false;
		SingleTon<PlayerComponents>.IMEHFOJFKKB.playerRigidbody.velocity = Vector2.zero;
	}

	public void HGBJPEHPDBE()
	{
	}

	public void OKGDKAMLAML()
	{
		lockedSkills = new Dictionary<uint, COIDLJDMAJC>();
		foreach (KeyValuePair<uint, COIDLJDMAJC> normalSkill in normalSkills)
		{
			if (normalSkill.Value.IHCHOJFOAAJ < 20)
			{
				lockedSkills.Add(normalSkill.Key, normalSkill.Value);
			}
		}
	}

	public void MPCNKJNKGOL()
	{
		FHPJBMFCLCE();
		OKGDKAMLAML();
		global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().MPCNKJNKGOL();
		CNCFBJFFCED();
		OHOECJHNIEN();
	}

	public void FLAEACGDFGL()
	{
		SingleTon<PlayerComponents>.IMEHFOJFKKB.gameObject.SetActive(value: false);
		GameObject.Find("pointCenter")?.GetComponent<MonsterPointCenter>().JJKIACKFHEJ();
	}

	public void DIFIPINDMIF()
	{
		gameLevel.MEKPALIMJAF = baseLevelNum + (int)Mathf.Floor(Mathf.Pow(gameLevel.JJDBINEHHEK, (float)LKPKEOCIFAI.BKCIDJNEJIO.GANHFJJOMAE));
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.CollectExperience, null, null);
	}

	public void CKPLAPNHCJK()
	{
		levelIndex = 1;
		CPLFIIPODHH = 0;
		isInGame = true;
		gameLevel.JJDBINEHHEK = 1;
		SingleTon<GameController>.IMEHFOJFKKB.baseLevelNum = (int)LKPKEOCIFAI.BKCIDJNEJIO.GPILJPDEAJL;
		OHOECJHNIEN();
		SingleTon<PlayerComponents>.IMEHFOJFKKB.gameObject.SetActive(value: true);
		SingleTon<PlayerComponents>.IMEHFOJFKKB.gameObject.transform.localPosition = Vector3.zero;
	}
}
