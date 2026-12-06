using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class PlayerComponents : SingleTon<PlayerComponents>
{
	[Header("减速")]
	public float linearDrag = 2f;

	[Header("最大速度")]
	public float targetSpeed = 3f;

	[Header("加速度")]
	public float acceleration = 2f;

	[Header("移速限制")]
	public float moveLimit = 0.2f;

	[Header("几秒前的位置")]
	public float lastPosInterval = 0.5f;

	[Header("视野范围")]
	public float viewRadius = 3f;

	[Header("身周范围")]
	public float bodyAroundRadius = 3f;

	[Header("受伤后退大小")]
	public float repelSize;

	[Header("拾取范围")]
	public float collectRadius = 3f;

	private int OHBBLPOKCJE;

	[Header("射击枪口的位置")]
	public Transform ShootPos;

	public ParticleSystem PlayerFireParticle;

	[Header("传送门的位置")]
	public List<Transform> DoorPosList;

	[Header("枪")]
	public Transform PosGun;

	public Transform bodyCircle;

	public Transform viewCircle;

	public Transform leftUpLimit;

	public Transform leftDownLimit;

	public Transform rightUpLimit;

	public Transform rightDownLimit;

	public GameObject defend;

	public GameObject repelCover;

	[HideInInspector]
	public float curBodyAroundRadius;

	[HideInInspector]
	public int currentExperience;

	[HideInInspector]
	public int currentHealth;

	[HideInInspector]
	public Rigidbody2D playerRigidbody;

	[HideInInspector]
	public Vector2 playerInput;

	[HideInInspector]
	public Vector3 lastPos;

	[HideInInspector]
	public LLNAPKCLPEE miniWeapon;

	[HideInInspector]
	public JECAKIAOABP startSkill;

	[HideInInspector]
	public List<JECAKIAOABP> skills = new List<JECAKIAOABP>();

	private APBLHAAKPFC LCBCCPFAEDE;

	[HideInInspector]
	public float recoilSpeed;

	[HideInInspector]
	public int recoverPassHP;

	[HideInInspector]
	public Collider2D collider2d;

	[HideInInspector]
	public float defendDamageRate = 1f;

	[HideInInspector]
	public static bool IsLoadFinish;

	private ParticleSystem[] BPCBDLKEJMI;

	private GameObject OOPDAMMIEGG;

	private int OEBPCEKBKKD;

	private AJKNCHEJGEA HHHDLBIMBHA;

	private EffectAudioComponent JPKMIFELGJI;

	private float OICOKCMDALB;

	private Vector3 KGHMHPPHJHL;

	private Vector3 EHMFGCDDOAH;

	private float DDIABLGFNEH;

	private float MEOFAFICOJC;

	private float AJICKIOJBPA;

	private float EICMEDMFLEH;

	private float DBKDJGKMEFJ;

	private float HKAGAGMOHHH;

	private float HOKHPIPBLFL;

	private int ANHIFOHCLNE;

	public bool defendDamageAdd;

	public bool canHurt = true;

	public bool canController = true;

	public bool IsPause;

	public bool IsOne;

	public bool IsTwo;

	public bool IsThree;

	public bool IsArriveMaxExp;

	public bool monsterNeedReduceSpeed;

	public CNKFDJKJPLF state;

	public List<ODOMBFEBKBN> ComponentList = new List<ODOMBFEBKBN>();

	private LALHAIBCKIK LCABCJFGIGF;

	private HLNGJJOJJAG BDCKCINAJFN;

	public PLIAMHCALPA shootComponent;

	private PIDAKLPDCEB MDHABNIONIA;

	public HDIAMKPOILB defendComponent;

	private int FOALBOBFOBF = -1;

	private void OnDisable()
	{
		if (shootComponent is FPLGENPPJAJ fPLGENPPJAJ)
		{
			fPLGENPPJAJ.GCOIBHGFMOC();
			fPLGENPPJAJ.BNCPNBFJPAG.Clear();
		}
		if (LCABCJFGIGF is GPNJNLNABHE gPNJNLNABHE)
		{
			gPNJNLNABHE.PHLHJPABECN();
		}
		ACHBMGAKEIC.IKDGLJCEBJN -= HOKFANDNFMI;
		ACHBMGAKEIC.NHLCLHMKIPG -= OLPKPGAAGEP;
		ACHBMGAKEIC.MBFKBELEBPD -= APMHFNNDEJI;
		ACHBMGAKEIC.NNDBHNJDMFC -= JHHEDHJCEAG;
		ACHBMGAKEIC.GDFLJKINOPM -= HADJEKIECMB;
	}

	private void PNNDNPHDKJF()
	{
		OOPDAMMIEGG.SetActive(value: false);
		for (int i = 0; i < BPCBDLKEJMI.Length; i++)
		{
			if (BPCBDLKEJMI[i].isPlaying)
			{
				BPCBDLKEJMI[i].Stop();
			}
		}
	}

	private void OBADNDPDHHC(Vector3 ACCPPFCJFKG)
	{
		Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, curBodyAroundRadius / 2f);
		foreach (Collider2D collider2D in array)
		{
			if (collider2D.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
			{
				collider2D.GetComponent<MonsterBase>().rigidbody.AddForce(-ACCPPFCJFKG * 50f, ForceMode.Impulse);
			}
		}
	}

	private void OnDestroy()
	{
		if (HHHDLBIMBHA != null)
		{
			HHHDLBIMBHA.OFCHJEBIIKP();
			HHHDLBIMBHA = null;
		}
	}

	private void FixedUpdate()
	{
		if (ComponentList != null && canController)
		{
			FOALBOBFOBF = ComponentList.Count;
			for (int i = 0; i < FOALBOBFOBF; i++)
			{
				ComponentList.get_Item(i).HPKAAMFOCCB(this);
			}
		}
	}

	public void JNMLKGGBAMP(int LOKMLJIFKIO, Transform FKEAIGGKDJO)
	{
		canHurt = false;
		Vector3 normalized = (transform.position - FKEAIGGKDJO.position).normalized;
		if (defend.activeInHierarchy)
		{
			playerRigidbody.AddForce(normalized * repelSize);
			MBDLOGBPDAB obj = defendComponent as MBDLOGBPDAB;
			ACHBMGAKEIC.MOJNEAEKOEG();
			obj.PIEKDOCANBI(-1);
			return;
		}
		IEPOHNAOPPK(-LOKMLJIFKIO);
		if (currentHealth > 0)
		{
			ACHBMGAKEIC.BGAHIMCPIOI(1);
			OBADNDPDHHC(normalized);
			playerRigidbody.AddForce(normalized * repelSize);
		}
	}

	private void OnCollisionEnter2D(Collision2D BMALJDGNHOM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Invalid metadata token*/;
	}

	public void BNJBMINPCBF()
	{
		FPLGENPPJAJ fPLGENPPJAJ = shootComponent as FPLGENPPJAJ;
		fPLGENPPJAJ.DMDIPOALEBO = true;
		targetSpeed -= 0.5f * fPLGENPPJAJ.FDGBBMEJOLM;
	}

	public void BEDIMJKBLGJ(JECAKIAOABP PAICNDDONKG)
	{
		RepelCover component = repelCover.GetComponent<RepelCover>();
		if (!(component == null))
		{
			if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().HOFMPBCHFDO)
			{
				repelCover.SetActive(value: true);
			}
			else if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().KKPFDMKOOHD)
			{
				component.damageNum = 1;
			}
			else if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().EHPGFIEBAFL)
			{
				component.repelFre *= 2f;
			}
			else if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().DBNCNFBHFFD)
			{
				component.canAddBullet = true;
			}
		}
	}

	private void HIEEPMPIBJD()
	{
		recoverPassHP = 0;
		currentExperience = 0;
		defendDamageAdd = false;
		canHurt = true;
		canController = true;
		IsPause = false;
		IsOne = false;
		IsTwo = false;
		IsThree = false;
		IsArriveMaxExp = false;
		monsterNeedReduceSpeed = false;
		ComponentList.Clear();
		skills.Clear();
		defend.SetActive(value: false);
		defendDamageRate = 1f;
		repelCover.SetActive(value: false);
		SingleTon<GameController>.IMEHFOJFKKB.HFMFMJFHBNH();
	}

	public int BGAMNFMEMGD()
	{
		return OHBBLPOKCJE;
	}

	public int BJGCMDALLIH()
	{
		return currentHealth;
	}

	public int GANLJOHABEL()
	{
		return OEBPCEKBKKD;
	}

	private void OBLDANKNCOI()
	{
		LCABCJFGIGF.Start(this);
	}

	public int DDJPHFIBOCN()
	{
		return currentExperience;
	}

	public GPNJNLNABHE KBEDKBCJKKC()
	{
		return LCABCJFGIGF as GPNJNLNABHE;
	}

	private void APMHFNNDEJI()
	{
		IsPause = true;
	}

	public void DIFIPINDMIF()
	{
		LCBCCPFAEDE.JJDBINEHHEK++;
		SingleTon<GameController>.IMEHFOJFKKB.gameLevel = LCBCCPFAEDE;
		SingleTon<GameController>.IMEHFOJFKKB.baseLevelNum = LCBCCPFAEDE.MEKPALIMJAF;
		currentExperience = 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.CollectExperience, null, null);
	}

	private new void Awake()
	{
		base.Awake();
		OHBBLPOKCJE = (int)Singleton<IAEHKHOJJGL>.Instance.IOMJJOIODFH.FNLEFMLEHNK;
		curBodyAroundRadius = bodyAroundRadius;
		collectRadius = 2f * curBodyAroundRadius;
		KGHMHPPHJHL = transform.localScale;
		EHMFGCDDOAH = transform.position;
		DDIABLGFNEH = moveLimit;
		MEOFAFICOJC = acceleration;
		AJICKIOJBPA = linearDrag;
		EICMEDMFLEH = viewRadius;
		DBKDJGKMEFJ = repelSize;
		HKAGAGMOHHH = bodyAroundRadius;
		HOKHPIPBLFL = targetSpeed;
		ANHIFOHCLNE = OHBBLPOKCJE;
	}

	public List<FIOBGBFIHDB> KJIPPBOKELN()
	{
		return (shootComponent as FPLGENPPJAJ).BNCPNBFJPAG;
	}

	public void KLGLDCMIGNL(JECAKIAOABP PAICNDDONKG)
	{
		skills.Add(PAICNDDONKG);
		curBodyAroundRadius *= 1f + PAICNDDONKG.MBKACHKKNCE;
		collectRadius = 2f * curBodyAroundRadius;
		bodyCircle.localScale = new Vector3(curBodyAroundRadius, curBodyAroundRadius, 1f);
		viewCircle.localScale = new Vector3(collectRadius, collectRadius, 1f);
		OHBBLPOKCJE += PAICNDDONKG.GJBDLEFPHEN;
		if (PAICNDDONKG.GJBDLEFPHEN > 0)
		{
			IEPOHNAOPPK(PAICNDDONKG.GJBDLEFPHEN);
		}
		if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().NBLKFEAHHOM)
		{
			IEPOHNAOPPK();
		}
		targetSpeed *= 1f + PAICNDDONKG.AKCLENMNPLF;
		transform.localScale *= 1f + PAICNDDONKG.MICLJJNHJEA;
		OBCOEKAPMDP(PAICNDDONKG);
		BEDIMJKBLGJ(PAICNDDONKG);
		EGGFDNAFKBB(PAICNDDONKG);
		if (shootComponent is FPLGENPPJAJ)
		{
			(shootComponent as FPLGENPPJAJ).KLGLDCMIGNL(PAICNDDONKG);
		}
		if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().NKJPKCMCMDA)
		{
			monsterNeedReduceSpeed = true;
		}
	}

	public int CDLNHBMDPCC()
	{
		if (LCBCCPFAEDE == null && SingleTon<GameController>.IMEHFOJFKKB.gameLevel != null && SingleTon<GameController>.IMEHFOJFKKB != null)
		{
			LoggerHelper.Error("此报错不影响流程,经验赋值");
			LCBCCPFAEDE = SingleTon<GameController>.IMEHFOJFKKB.gameLevel;
		}
		if (LCBCCPFAEDE == null && SingleTon<GameController>.IMEHFOJFKKB == null)
		{
			LoggerHelper.Error("经验赋值");
			return 1;
		}
		return LCBCCPFAEDE.MEKPALIMJAF;
	}

	private void AOGGHDNOKDE()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.OMEINNAMEHG.GetDataById(1L).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			COIDLJDMAJC dataById = LKPKEOCIFAI.DBLMBBBCBAH.GetDataById(repeatedField[i]);
			KLGLDCMIGNL(GameController.FFADEBMDBPB(dataById));
		}
	}

	public void NEDGLNCIOHF()
	{
		Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, 200f);
		GameObject.Find("pointCenter").GetComponent<MonsterPointCenter>().JJKIACKFHEJ();
		if (array == null || array.Length == 0)
		{
			return;
		}
		Collider2D[] array2 = array;
		foreach (Collider2D collider2D in array2)
		{
			if (collider2D.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
			{
				collider2D.GetComponent<MonsterBase>().DHBMJMFFEKP();
			}
		}
		IsArriveMaxExp = true;
	}

	private void Update()
	{
		if (ComponentList == null || !canController)
		{
			return;
		}
		lastPosInterval += Time.deltaTime;
		if (lastPosInterval >= 0.5f)
		{
			lastPosInterval -= 0.5f;
			lastPos = transform.position;
		}
		FOALBOBFOBF = ComponentList.Count;
		for (int i = 0; i < FOALBOBFOBF; i++)
		{
			if (!IsPause)
			{
				ComponentList.get_Item(i).Update(this);
			}
		}
		MEGFCPJIOMN();
	}

	private void HOKFANDNFMI()
	{
		FKMJHCHEDEK();
		IsArriveMaxExp = false;
		canController = false;
		playerRigidbody.velocity = Vector2.zero;
		state = CNKFDJKJPLF.Die;
		Singleton<IAEHKHOJJGL>.Instance.IADBBMPHDHP = OGFIOFDELNG.Pause;
		HHHDLBIMBHA = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			Singleton<IAEHKHOJJGL>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AGCOJKGJIID);
			HHHDLBIMBHA.OFCHJEBIIKP();
			HHHDLBIMBHA = null;
		});
	}

	public void DMEIPIILALG()
	{
		FPLGENPPJAJ fPLGENPPJAJ = shootComponent as FPLGENPPJAJ;
		fPLGENPPJAJ.NGANCPHINEC = true;
		fPLGENPPJAJ.FBEBBFNHCGB -= 0.5f * fPLGENPPJAJ.DOGHOPKIPDA;
	}

	public void ABAGOKIGIEJ()
	{
		LCBCCPFAEDE = SingleTon<GameController>.IMEHFOJFKKB.gameLevel;
	}

	public void JAJFNHGFEDC()
	{
		currentExperience++;
		OEBPCEKBKKD++;
		ACHBMGAKEIC.AOHANLCAEIA();
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.CollectExperience, null, null);
		_ = currentExperience;
		_ = LCBCCPFAEDE.MEKPALIMJAF;
		if (currentExperience >= LCBCCPFAEDE.MEKPALIMJAF)
		{
			DIFIPINDMIF();
			SingleTon<GameController>.IMEHFOJFKKB.DIFIPINDMIF();
			ACHBMGAKEIC.PKMLFAPODHA(this);
		}
	}

	[CompilerGenerated]
	private void IBENEBJPIMO(object BPHHALPPCME)
	{
		Singleton<IAEHKHOJJGL>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AGCOJKGJIID);
		HHHDLBIMBHA.OFCHJEBIIKP();
		HHHDLBIMBHA = null;
	}

	public void IEPOHNAOPPK(int INBEPFFJIJG = 1)
	{
		if ((float)currentHealth >= (float)OHBBLPOKCJE / 2f && (float)(currentHealth + INBEPFFJIJG) < (float)OHBBLPOKCJE / 2f)
		{
			ACHBMGAKEIC.GFMLAFHFHCJ();
		}
		if ((float)currentHealth < (float)OHBBLPOKCJE / 2f && (float)(currentHealth + INBEPFFJIJG) >= (float)OHBBLPOKCJE / 2f)
		{
			ACHBMGAKEIC.CPBNBLDIIPA();
		}
		currentHealth += INBEPFFJIJG;
		currentHealth = Mathf.Clamp(currentHealth, 0, OHBBLPOKCJE);
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.RefreshHP, null, null);
		if (currentHealth == 0)
		{
			ACHBMGAKEIC.OCPPCIPKHOP();
		}
		ACHBMGAKEIC.LDIGJAJEFMK();
	}

	public void EGGFDNAFKBB(JECAKIAOABP PAICNDDONKG)
	{
		if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().NBLKFEAHHOM)
		{
			recoverPassHP++;
		}
	}

	private void LPGHBBNLIFA()
	{
		leftUpLimit = GameObject.Find("LeftUp").transform;
		leftDownLimit = GameObject.Find("LeftDown").transform;
		rightUpLimit = GameObject.Find("RightUp").transform;
		rightDownLimit = GameObject.Find("RightDown").transform;
		state = CNKFDJKJPLF.Wait;
		moveLimit = DDIABLGFNEH;
		acceleration = MEOFAFICOJC;
		linearDrag = AJICKIOJBPA;
		viewRadius = EICMEDMFLEH;
		repelSize = DBKDJGKMEFJ;
		bodyAroundRadius = HKAGAGMOHHH;
		targetSpeed = HOKHPIPBLFL;
		OHBBLPOKCJE = (int)Singleton<IAEHKHOJJGL>.Instance.IOMJJOIODFH.FNLEFMLEHNK;
		transform.localScale = KGHMHPPHJHL;
		transform.position = EHMFGCDDOAH;
		OEBPCEKBKKD = 0;
		collider2d = GetComponent<Collider2D>();
		if (collider2d != null)
		{
			collider2d.enabled = true;
		}
		currentHealth = OHBBLPOKCJE;
		curBodyAroundRadius = bodyAroundRadius;
		collectRadius = 2f * curBodyAroundRadius;
		bodyCircle.localScale = new Vector3(curBodyAroundRadius, curBodyAroundRadius, 1f);
		viewCircle.localScale = new Vector3(collectRadius, collectRadius, 1f);
		ABAGOKIGIEJ();
		playerRigidbody = GetComponent<Rigidbody2D>();
		_ = playerRigidbody == null;
		miniWeapon = SingleTon<GameController>.IMEHFOJFKKB.MiniWeapon;
		canHurt = true;
		if (miniWeapon == null)
		{
			miniWeapon = EKONJCDKJFA(Singleton<IAEHKHOJJGL>.Instance.IOMJJOIODFH);
			SingleTon<GameController>.IMEHFOJFKKB.MiniWeapon = miniWeapon;
			_ = miniWeapon;
		}
		LCABCJFGIGF = new GPNJNLNABHE();
		BDCKCINAJFN = new BMLHMGEHBKG();
		targetSpeed = miniWeapon.NLKBPDPDBCI;
		linearDrag = miniWeapon.KFKGHBIADPG;
		shootComponent = new FPLGENPPJAJ(miniWeapon.CAPPBKDANJN, miniWeapon.FMDKECGDKIN, miniWeapon.FBEBBFNHCGB, miniWeapon.JFHGILMHLIH, miniWeapon.ADIGPBOOPGC, miniWeapon.MNJFEGCIAFF, miniWeapon.HBGKNBBBFOG, miniWeapon.HIKEFEFCJAK, miniWeapon.EDHKANKADJJ);
		defendComponent = new MBDLOGBPDAB(defend);
		MDHABNIONIA = new HFCMMINKDPE();
		ComponentList.Clear();
		ComponentList.Add(LCABCJFGIGF);
		ComponentList.Add(BDCKCINAJFN);
		ComponentList.Add(shootComponent);
		ComponentList.Add(MDHABNIONIA);
		ComponentList.Add(defendComponent);
		if (startSkill != null)
		{
			if (startSkill.IHCHOJFOAAJ == 7)
			{
				OHBBLPOKCJE = 8;
				currentHealth = 8;
				return;
			}
			KLGLDCMIGNL(startSkill);
		}
		OBLDANKNCOI();
	}

	private void OnCollisionStay2D(Collision2D BMALJDGNHOM)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Invalid metadata token*/;
	}

	private void OnEnable()
	{
		if (LCABCJFGIGF is GPNJNLNABHE gPNJNLNABHE)
		{
			gPNJNLNABHE.MPOAKOBGLAA();
		}
		ACHBMGAKEIC.IKDGLJCEBJN += HOKFANDNFMI;
		ACHBMGAKEIC.NHLCLHMKIPG += OLPKPGAAGEP;
		ACHBMGAKEIC.MBFKBELEBPD += APMHFNNDEJI;
		ACHBMGAKEIC.NNDBHNJDMFC += JHHEDHJCEAG;
		ACHBMGAKEIC.GDFLJKINOPM += HADJEKIECMB;
	}

	public void OEMGFNIOIGF(float INBEPFFJIJG)
	{
		targetSpeed *= INBEPFFJIJG;
	}

	private void Start()
	{
		HIEEPMPIBJD();
		LPGHBBNLIFA();
		if (LCABCJFGIGF is GPNJNLNABHE gPNJNLNABHE)
		{
			gPNJNLNABHE.MPOAKOBGLAA();
		}
		IsLoadFinish = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.PlayerCompoentLoadFinish, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.RefreshHP, null, null);
	}

	public void HBGHGKJEBNF()
	{
		Start();
		if (Singleton<IAEHKHOJJGL>.Instance.ANKAOONOMAO != null)
		{
			Singleton<IAEHKHOJJGL>.Instance.ANKAOONOMAO.PADJHECFOCO("wait02", EIJJJNEBLLN: true);
		}
	}

	public void OBCOEKAPMDP(JECAKIAOABP PAICNDDONKG)
	{
		if (defendComponent is MBDLOGBPDAB mBDLOGBPDAB)
		{
			if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().GHDEPAIENNE)
			{
				mBDLOGBPDAB.KCOPGEAAHCM = true;
				defend.SetActive(value: true);
			}
			else if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().MIGNHJELEDF)
			{
				mBDLOGBPDAB.PLDHFMMOJGN = mBDLOGBPDAB.PLDHFMMOJGN * 3f / 4f;
			}
			else if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().OCMDKHKAPJJ)
			{
				mBDLOGBPDAB.GBJMFBJDEPO();
			}
			else if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().DLDPHJEHHJG)
			{
				mBDLOGBPDAB.PHCFDHCNGLM = true;
			}
			else if (PAICNDDONKG.EDNDKJEHOFC == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().EDCFMLDIGGC)
			{
				defendDamageAdd = true;
				defendDamageRate = 1.2f;
			}
		}
	}

	private void JHHEDHJCEAG()
	{
		IsPause = false;
	}

	public void HADJEKIECMB()
	{
		leftUpLimit = GameObject.Find("LeftUp").transform;
		leftDownLimit = GameObject.Find("LeftDown").transform;
		rightUpLimit = GameObject.Find("RightUp").transform;
		rightDownLimit = GameObject.Find("RightDown").transform;
		ABAGOKIGIEJ();
		collider2d.enabled = true;
		currentExperience = 0;
		transform.position = EHMFGCDDOAH;
		IsThree = false;
		IsTwo = false;
		IsOne = false;
		IsArriveMaxExp = false;
		canHurt = true;
		IEPOHNAOPPK(recoverPassHP);
	}

	public void IEPOHNAOPPK(FIOBGBFIHDB OIAPNLFMIFI)
	{
		if (!((float)Random.Range(0, 100) > OIAPNLFMIFI.DJBFJOBJEHN * 100f))
		{
			IEPOHNAOPPK();
		}
	}

	private void OLPKPGAAGEP()
	{
		canHurt = true;
	}

	public static LLNAPKCLPEE EKONJCDKJFA(JHPCIBIEANF IOMJJOIODFH)
	{
		return new LLNAPKCLPEE
		{
			CAPPBKDANJN = (float)IOMJJOIODFH.CAPPBKDANJN,
			FMDKECGDKIN = 0f,
			FBEBBFNHCGB = (float)IOMJJOIODFH.PLCAGKFIJNO,
			JFHGILMHLIH = (int)IOMJJOIODFH.AMJJCFHKBCD,
			ADIGPBOOPGC = (int)IOMJJOIODFH.ADIGPBOOPGC,
			MNJFEGCIAFF = (int)IOMJJOIODFH.CMHKANENNEE,
			HBGKNBBBFOG = (float)IOMJJOIODFH.HBGKNBBBFOG,
			HIKEFEFCJAK = (float)IOMJJOIODFH.HIKEFEFCJAK,
			EDHKANKADJJ = (float)IOMJJOIODFH.EDHKANKADJJ,
			KFKGHBIADPG = (float)IOMJJOIODFH.KFKGHBIADPG,
			IFFLEPHFNAM = (float)IOMJJOIODFH.IFFLEPHFNAM,
			NLKBPDPDBCI = (float)IOMJJOIODFH.JBJBANDMKHA,
			HENDANPPHGB = "Bullet"
		};
	}

	private void FKMJHCHEDEK()
	{
		if (OOPDAMMIEGG == null || BPCBDLKEJMI == null)
		{
			OOPDAMMIEGG = Singleton<IAEHKHOJJGL>.Instance.OOPDAMMIEGG;
			OOPDAMMIEGG.transform.SetParent(transform);
			OOPDAMMIEGG.transform.localPosition = Vector3.zero;
			OOPDAMMIEGG.transform.localScale = Vector3.one;
			BPCBDLKEJMI = OOPDAMMIEGG.GetComponentsInChildren<ParticleSystem>();
		}
		OOPDAMMIEGG.SetActive(value: true);
		for (int i = 0; i < BPCBDLKEJMI.Length; i++)
		{
			if (!BPCBDLKEJMI[i].isPlaying)
			{
				BPCBDLKEJMI[i].Play();
			}
		}
		if (JPKMIFELGJI == null && OOPDAMMIEGG != null)
		{
			JPKMIFELGJI = OOPDAMMIEGG.GetComponentInChildren<EffectAudioComponent>();
		}
		if (JPKMIFELGJI != null)
		{
			JPKMIFELGJI.PADJHECFOCO();
		}
	}

	public void MEGFCPJIOMN()
	{
		Collider2D[] array = (IsArriveMaxExp ? Physics2D.OverlapCircleAll(transform.position, 200f) : Physics2D.OverlapCircleAll(transform.position, collectRadius / 2f));
		if (array == null || array.Length == 0)
		{
			return;
		}
		Collider2D[] array2 = array;
		foreach (Collider2D collider2D in array2)
		{
			if (collider2D.CompareTag(IKALDPNAOPP.BIGHGPMNFIG))
			{
				Experience component = collider2D.GetComponent<Experience>();
				if (!component.isUse)
				{
					component.isUse = true;
					component.MLCBIPNBJLE(transform);
				}
			}
		}
	}
}
