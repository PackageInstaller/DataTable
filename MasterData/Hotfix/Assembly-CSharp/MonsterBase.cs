using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class MonsterBase : MonsterCommonBase
{
	public static uint KillNum;

	[Header("最大血量")]
	public int maxHp = 5;

	public int nowHp;

	private Transform FOKCCMBPPMC;

	private MoveToMono AEIHPLHNFAJ;

	private Vector3 IBDGHBCMJIH;

	[Header("身周距离内加速度")]
	public float minSpeed = 2f;

	[Header("身周距离内最大速度")]
	public float minMaxVelocity = 2f;

	[Header("身周距离与视野距离内加速度")]
	public float midSpeed = 3f;

	[Header("身周距离与视野距离内最大速度")]
	public float midMaxVelocity = 3f;

	[Header("视野距离外加速度")]
	public float maxSpeed = 1f;

	[Header("视野距离外最大速度")]
	public float maxMaxVelocity = 5f;

	[Header("怪物读取几帧前的玩家坐标，物理帧，一帧0.02s")]
	public int monsterDelayTime = 2;

	private Queue<Vector3> LEJJDHCODMP;

	public float velocityRate = 1f;

	public float lookVelocityRate = 1f;

	private float NKDPMNMCAED = 2f;

	private float ILJABHJAHHC = 4f;

	private int PLPPJNALMPG;

	public List<int> monsterSkills;

	public List<FCPEIKLHALJ> elements;

	private List<JJJJBAOLEJH> DPEPHAICLOO;

	private BehaviorTree JIFPFDFIPMD;

	public bool deadTag;

	public float flushTime = 0.2f;

	private Color PGABMGOJNKO = Color.red;

	private Color LNNMEEKNGNH = Color.white;

	private GameObject BDADFOGMDCG;

	private GFSpine ANKAOONOMAO;

	private Dictionary<uint, GameObject> NNADKKIKKMM;

	private EGADGHKJCIC LJNGDKIAGFN;

	private CNKFDJKJPLF DCNCKLOKFJM;

	private GameObject FPFHKJIHBMA;

	private GameObject NCFBGMJMJCP;

	private AJKNCHEJGEA LFHEHEPAECN;

	private Transform BBFHNBJFGLE;

	private int BGDHKDJCPDD;

	private int JGHOMMNALCB;

	private BIGALIJNAOP OHALHHODHMA;

	public bool isPalsyed;

	private List<ParticleSystem> GEHAFJCKIDO;

	private List<ParticleSystem> BHCMFDIBOOI;

	private List<GameObject> EOJHFHDKMEC = new List<GameObject>();

	public void GDIJMOKCDPD(float DHGMFPJDFNG)
	{
		(SingleTon<PlayerComponents>.IMEHFOJFKKB.shootComponent as FPLGENPPJAJ).GDIJMOKCDPD(transform.position, Quaternion.AngleAxis(DHGMFPJDFNG, Vector3.forward));
	}

	public void PIANGCDCIJL()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (elements != null)
		{
			for (int i = 0; i < elements.Count; i++)
			{
				switch (elements.get_Item(i).ABJMFPKFPCC.JKJFFNKCNIF)
				{
				case DICKINIIKKP.Poison:
					flag3 = true;
					break;
				case DICKINIIKKP.Palsy:
					flag = true;
					break;
				case DICKINIIKKP.Weak:
					flag4 = true;
					break;
				case DICKINIIKKP.Boom:
					flag2 = true;
					break;
				}
			}
		}
		if (!flag2)
		{
			DPABEEANCKM("BoomSign", IEKENHGJGHD: true);
		}
		if (!flag)
		{
			DPABEEANCKM("PalsyEffect", IEKENHGJGHD: true);
		}
		if (!flag3)
		{
			DPABEEANCKM("PoisonEffect", IEKENHGJGHD: true);
		}
		if (!flag4)
		{
			DPABEEANCKM("WeakEffect", IEKENHGJGHD: true);
		}
	}

	private void MFMFCIFPECG()
	{
		if (elements != null)
		{
			int count = elements.Count;
			for (int i = 0; i < count; i++)
			{
				elements.get_Item(i).BHJJHABHLIL(this);
			}
			LENPFADBKEH();
		}
		PIANGCDCIJL();
	}

	public override bool IIINLNLIGPC(int CMIJCFHPPEM)
	{
		for (int i = 0; i < DPEPHAICLOO.Count; i++)
		{
			if (DPEPHAICLOO.get_Item(i).KDLOGDNAJHF == CMIJCFHPPEM)
			{
				return DPEPHAICLOO.get_Item(i).KKIJNHJOADO == 0f;
			}
		}
		return false;
	}

	public void HABHCMHFGCM()
	{
		int num = 0;
		if (monsterSkills.get_Item(num) == 0)
		{
			FDAABEJDECJ fDAABEJDECJ = new FDAABEJDECJ();
			fDAABEJDECJ.HABHCMHFGCM(monsterSkills.get_Item(num++));
			DPEPHAICLOO.Add(fDAABEJDECJ);
		}
		if (monsterSkills.Count < num + 1)
		{
			return;
		}
		if (monsterSkills.get_Item(num) == 1)
		{
			CLDGLEIHFMA cLDGLEIHFMA = new CLDGLEIHFMA();
			cLDGLEIHFMA.HABHCMHFGCM(monsterSkills.get_Item(num++));
			DPEPHAICLOO.Add(cLDGLEIHFMA);
		}
		if (monsterSkills.Count >= num + 1)
		{
			if (monsterSkills.get_Item(num) == 2)
			{
				JFDCCAHPBOJ jFDCCAHPBOJ = new JFDCCAHPBOJ();
				jFDCCAHPBOJ.HABHCMHFGCM(monsterSkills.get_Item(num++));
				DPEPHAICLOO.Add(jFDCCAHPBOJ);
			}
			if (monsterSkills.Count >= num + 1 && monsterSkills.get_Item(num) == 3)
			{
				EJGAAFOACNF eJGAAFOACNF = new EJGAAFOACNF();
				eJGAAFOACNF.HABHCMHFGCM(monsterSkills.get_Item(num++));
				DPEPHAICLOO.Add(eJGAAFOACNF);
			}
		}
	}

	private void OnEnable()
	{
		ACHBMGAKEIC.LDNEAKCMHEI += PEEMFOPCBEL;
		LEJJDHCODMP = new Queue<Vector3>();
		deadTag = false;
		isPalsyed = false;
		if (elements != null)
		{
			elements.Clear();
		}
		nowHp = maxHp;
		if (SingleTon<PlayerComponents>.IMEHFOJFKKB != null)
		{
			NKDPMNMCAED = SingleTon<PlayerComponents>.IMEHFOJFKKB.curBodyAroundRadius / 2f;
			ILJABHJAHHC = SingleTon<PlayerComponents>.IMEHFOJFKKB.viewRadius / 2f;
			FOKCCMBPPMC = SingleTon<PlayerComponents>.IMEHFOJFKKB.transform;
		}
		velocityRate = 1f;
		lookVelocityRate = 1f;
		DCNCKLOKFJM = CNKFDJKJPLF.Wait;
	}

	public void DPABEEANCKM(FCPEIKLHALJ FEEFMPNHIOM)
	{
		elements.Remove(FEEFMPNHIOM);
	}

	public void BPINCAJNIOC()
	{
		if (!(FPFHKJIHBMA != null))
		{
			return;
		}
		if (GEHAFJCKIDO == null)
		{
			GEHAFJCKIDO = new List<ParticleSystem>();
		}
		FPFHKJIHBMA.GetComponentsInChildren(GEHAFJCKIDO);
		for (int i = 0; i < GEHAFJCKIDO.Count; i++)
		{
			if (GEHAFJCKIDO.get_Item(i).isPlaying)
			{
				GEHAFJCKIDO.get_Item(i).Stop();
			}
		}
		FPFHKJIHBMA.SetActive(value: false);
	}

	public void INBMGEPPKNL(Vector3 BIMLBBMNGDF, float HKBKMKOIBMD)
	{
		if (!deadTag)
		{
			float mass = rigidbody.mass;
			if (isPalsyed)
			{
				rigidbody.velocity = Vector3.zero;
			}
			else if (mass + HKBKMKOIBMD != 0f)
			{
				rigidbody.velocity = (HKBKMKOIBMD * BIMLBBMNGDF + mass * rigidbody.velocity) / (mass + HKBKMKOIBMD);
			}
		}
	}

	public void DPABEEANCKM(string LOFOELMBDBM, bool IEKENHGJGHD = false)
	{
		for (int num = EOJHFHDKMEC.Count - 1; num >= 0; num--)
		{
			if (EOJHFHDKMEC.get_Item(num) != null && EOJHFHDKMEC.get_Item(num).name == LOFOELMBDBM)
			{
				if (IEKENHGJGHD)
				{
					HKFGPOFGBAB(EOJHFHDKMEC.get_Item(num).transform);
				}
				else
				{
					PoolManager.IMEHFOJFKKB.JFICENFDKPJ(EOJHFHDKMEC.get_Item(num).transform.GetComponent<PoolObject>());
				}
				EOJHFHDKMEC.RemoveAt(num);
			}
		}
	}

	private void Awake()
	{
		NNADKKIKKMM = new Dictionary<uint, GameObject>();
		BBFHNBJFGLE = transform.Find("BoomSign");
	}

	[CompilerGenerated]
	private void AHAIIMMFCMA(object BPHHALPPCME)
	{
		NGELBKMJDOC();
		LFHEHEPAECN.OFCHJEBIIKP();
		LFHEHEPAECN = null;
	}

	public override void EPMHCKALLEN(int KDLOGDNAJHF)
	{
		for (int i = 0; i < DPEPHAICLOO.Count; i++)
		{
			if (DPEPHAICLOO.get_Item(i).KDLOGDNAJHF == KDLOGDNAJHF)
			{
				DPEPHAICLOO.get_Item(i).EPMHCKALLEN(this);
			}
		}
	}

	private void IACODGKAINP()
	{
		if (DPEPHAICLOO != null)
		{
			for (int i = 0; i < DPEPHAICLOO.Count; i++)
			{
				DPEPHAICLOO.get_Item(i).LKOLLIOIEBI();
			}
		}
	}

	public void PEEMFOPCBEL()
	{
		rigidbody.velocity = -rigidbody.velocity;
	}

	public void FMHDEJEELPP()
	{
		if (!(SingleTon<PlayerComponents>.IMEHFOJFKKB == null) && SingleTon<PlayerComponents>.IMEHFOJFKKB.defend.activeInHierarchy)
		{
			MBDLOGBPDAB mBDLOGBPDAB = SingleTon<PlayerComponents>.IMEHFOJFKKB.defendComponent as MBDLOGBPDAB;
			if (mBDLOGBPDAB.PHCFDHCNGLM)
			{
				mBDLOGBPDAB.NCKPBIDIFLI++;
			}
		}
	}

	public void OGFDDBGOKBF(int BGDHKDJCPDD, int JGHOMMNALCB)
	{
		this.BGDHKDJCPDD = BGDHKDJCPDD;
		this.JGHOMMNALCB = JGHOMMNALCB;
		OHALHHODHMA = new BIGALIJNAOP(BGDHKDJCPDD, JGHOMMNALCB, PLPPJNALMPG);
	}

	public void NIAFGEAHGDC()
	{
		if (NCFBGMJMJCP == null)
		{
			NCFBGMJMJCP = Object.Instantiate(Singleton<IAEHKHOJJGL>.Instance.MAJOPFONAAI);
			NCFBGMJMJCP.transform.SetParent(transform);
			NCFBGMJMJCP.transform.localPosition = Vector3.zero;
			NCFBGMJMJCP.transform.localScale = Vector3.one;
		}
		if (BHCMFDIBOOI == null)
		{
			BHCMFDIBOOI = new List<ParticleSystem>();
		}
		NCFBGMJMJCP.GetComponentsInChildren(BHCMFDIBOOI);
		for (int i = 0; i < BHCMFDIBOOI.Count; i++)
		{
			if (!BHCMFDIBOOI.get_Item(i).isPlaying)
			{
				BHCMFDIBOOI.get_Item(i).Play();
				Singleton<IAEHKHOJJGL>.Instance.LCAEGEEMKII(BHCMFDIBOOI.get_Item(i).gameObject);
			}
		}
		NCFBGMJMJCP.SetActive(value: true);
	}

	public void PAHKIGOFAGM(string LJOKKHADJFE, Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		if (!(BPHHALPPCME == null))
		{
			EGBDIIMIPFL((GameObject)BPHHALPPCME);
			NNADKKIKKMM.Add(LJNGDKIAGFN.IHCHOJFOAAJ, BDADFOGMDCG);
		}
	}

	public void HKFGPOFGBAB(Transform OEHBJHOIKDN)
	{
		if (!(OEHBJHOIKDN == null))
		{
			PoolObject component = OEHBJHOIKDN.GetComponent<PoolObject>();
			if (!(component == null) && (!component.IsPooled || component.gameObject.activeInHierarchy))
			{
				PoolManager.IMEHFOJFKKB.EPEICKLAEAJ(component);
			}
		}
	}

	private void OnDestroy()
	{
		if (LFHEHEPAECN != null)
		{
			LFHEHEPAECN.OFCHJEBIIKP();
			LFHEHEPAECN = null;
		}
	}

	public void KBMALDJHKPP()
	{
		PEKLCAGCIMB();
	}

	public void PEKLCAGCIMB()
	{
		int count = elements.Count;
		for (int i = 0; i < count; i++)
		{
			if (elements.get_Item(i).ABJMFPKFPCC.JKJFFNKCNIF != DICKINIIKKP.Weak)
			{
				continue;
			}
			foreach (string item in elements.get_Item(i).ABJMFPKFPCC.PCKKJKAIPJN)
			{
				if (!(item == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().FLKPBJDKCJP))
				{
					continue;
				}
				Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, SingleTon<PlayerComponents>.IMEHFOJFKKB.bodyAroundRadius);
				foreach (Collider2D collider2D in array)
				{
					if (collider2D.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
					{
						MonsterBase component = collider2D.GetComponent<MonsterBase>();
						component.INAFBJKNNGD(new KBOAENIGFPA(elements.get_Item(i).ABJMFPKFPCC, component));
					}
				}
			}
		}
	}

	private void OnDisable()
	{
		ACHBMGAKEIC.LDNEAKCMHEI -= PEEMFOPCBEL;
	}

	public void NHMNKCHKFHM(int INBEPFFJIJG)
	{
		if (!deadTag && INBEPFFJIJG != 0)
		{
			nowHp -= INBEPFFJIJG;
			_ = gameObject.transform.position;
			KBMALDJHKPP();
			Singleton<IAEHKHOJJGL>.Instance.OPDFGKGJILJ.NAEHOKCDHHC(transform.position, INBEPFFJIJG);
			ILNAKMAFHBA();
			if (nowHp <= 0)
			{
				DHBMJMFFEKP();
				FMHDEJEELPP();
			}
		}
	}

	public void INAFBJKNNGD(FCPEIKLHALJ FEEFMPNHIOM)
	{
		int count = elements.Count;
		bool flag = false;
		for (int i = 0; i < count; i++)
		{
			if (elements.get_Item(i).ABJMFPKFPCC.JKJFFNKCNIF == FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			PoolObject poolObject = null;
			if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Poison)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.PoisonEffect, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.PoisonEffect.ToString();
			}
			else if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Palsy)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.PalsyEffect, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.PalsyEffect.ToString();
			}
			else if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Boom)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.BoomSign, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.BoomSign.ToString();
				(FEEFMPNHIOM as HFEPACNDFPD).HOAIBNMJHJO(poolObject.gameObject);
				poolObject.transform.SetParent(BBFHNBJFGLE);
				poolObject.transform.localPosition = Vector3.zero;
			}
			else if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Weak)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.WeakEffect, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.WeakEffect.ToString();
			}
			if (poolObject != null)
			{
				if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF != DICKINIIKKP.Boom)
				{
					poolObject.transform.SetParent(transform);
				}
				EOJHFHDKMEC.Add(poolObject.gameObject);
			}
			elements.Add(FEEFMPNHIOM);
			return;
		}
		foreach (FCPEIKLHALJ element in elements)
		{
			if (element.ABJMFPKFPCC.JKJFFNKCNIF == FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF)
			{
				if (element.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Boom)
				{
					HFEPACNDFPD obj = element as HFEPACNDFPD;
					obj.GHKKAOPFCFI++;
					obj.PLAIJJFCMBB();
				}
				element.GBNLNMMHKLB(FEEFMPNHIOM.ABJMFPKFPCC.OICPBBBMPPH);
			}
		}
	}

	public void CLPLMABDLHG(int HPHLKCHOPPC)
	{
		PLPPJNALMPG = HPHLKCHOPPC;
	}

	public void LENPFADBKEH()
	{
		if (elements == null)
		{
			return;
		}
		int num = elements.Count - 1;
		while (num >= 0 && elements.get_Item(num).AEDFNKOPEKF)
		{
			if (elements.get_Item(num).ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Boom)
			{
				DPABEEANCKM("BoomSign", IEKENHGJGHD: true);
			}
			else if (elements.get_Item(num).ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Poison)
			{
				DPABEEANCKM("PoisonEffect");
			}
			else if (elements.get_Item(num).ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Palsy)
			{
				isPalsyed = false;
				DPABEEANCKM("PalsyEffect");
			}
			else if (elements.get_Item(num).ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Weak)
			{
				DPABEEANCKM("WeakEffect");
			}
			elements.Remove(elements.get_Item(num));
			num--;
		}
	}

	public override void FEEJPOONKEC()
	{
		if (FOKCCMBPPMC == null || !FOKCCMBPPMC.gameObject.activeSelf)
		{
			return;
		}
		LEJJDHCODMP.Enqueue(FOKCCMBPPMC.position);
		Vector3 vector = ((LEJJDHCODMP.Count > monsterDelayTime) ? LEJJDHCODMP.Dequeue() : LEJJDHCODMP.Peek());
		if (deadTag || (!(vector != IBDGHBCMJIH) && !(IBDGHBCMJIH == Vector3.zero) && !(transform.position != vector)))
		{
			return;
		}
		float num = minSpeed;
		float num2 = minMaxVelocity;
		Vector3 vector2 = vector - transform.position;
		float num3 = vector2.x * vector2.x + vector2.y * vector2.y;
		if (num3 >= ILJABHJAHHC * ILJABHJAHHC)
		{
			num = maxSpeed;
			num2 = maxMaxVelocity;
			if (SingleTon<PlayerComponents>.IMEHFOJFKKB.monsterNeedReduceSpeed)
			{
				lookVelocityRate = 1f;
			}
		}
		else if (num3 >= NKDPMNMCAED * NKDPMNMCAED)
		{
			num = midSpeed;
			num2 = midMaxVelocity;
			if (SingleTon<PlayerComponents>.IMEHFOJFKKB.monsterNeedReduceSpeed)
			{
				lookVelocityRate = 0.8f;
			}
		}
		num2 *= velocityRate * lookVelocityRate;
		if (!isPalsyed)
		{
			rigidbody.velocity += vector2.normalized * num * velocityRate * lookVelocityRate;
			if (rigidbody.velocity.sqrMagnitude > num2 * num2 * num2 * num2)
			{
				rigidbody.velocity /= 2f;
			}
			else if (rigidbody.velocity.sqrMagnitude > num2 * num2)
			{
				rigidbody.velocity = rigidbody.velocity.normalized * num2;
			}
		}
		MOFCDCGICPF();
		IBDGHBCMJIH = vector;
		if (Vector3.Cross(rhs: new Vector3(vector.x - transform.position.x, vector.y - transform.position.y, 0f), lhs: transform.up).z < 0f)
		{
			if (transform.localScale.x < 0f)
			{
				transform.localScale = new Vector3(0f - transform.localScale.x, transform.localScale.y, 1f);
			}
		}
		else if (transform.localScale.x > 0f)
		{
			transform.localScale = new Vector3(0f - transform.localScale.x, transform.localScale.y, 1f);
		}
	}

	public bool EANFCFDAPGP(FCPEIKLHALJ OIAPNLFMIFI)
	{
		int count = OIAPNLFMIFI.ABJMFPKFPCC.PCKKJKAIPJN.Count;
		for (int i = 0; i < count; i++)
		{
			if (OIAPNLFMIFI.ABJMFPKFPCC.PCKKJKAIPJN.get_Item(i) == global::MHBIAGNFBKD<JKJMCDHCJLI>.EEHDNOKMDPB().AEFOMPHMOFL)
			{
				return true;
			}
		}
		return false;
	}

	public GFSpine KBDKKIBILPH()
	{
		return ANKAOONOMAO;
	}

	public void DJCEPCFJPAP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (KeyValuePair<uint, GameObject> item in NNADKKIKKMM)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
			}
		}
		NNADKKIKKMM.Clear();
	}

	public void PCMBDMLOHJP(EGADGHKJCIC LJNGDKIAGFN)
	{
		this.LJNGDKIAGFN = LJNGDKIAGFN;
		if (NNADKKIKKMM.TryGetValue(LJNGDKIAGFN.IHCHOJFOAAJ, out var value))
		{
			EGBDIIMIPFL(value);
		}
		else
		{
			Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(LJNGDKIAGFN.ENLMGGLOEFO, PAHKIGOFAGM);
		}
	}

	public void EGBDIIMIPFL(GameObject ENLMGGLOEFO)
	{
		BDADFOGMDCG = ENLMGGLOEFO;
		BDADFOGMDCG.name = LJNGDKIAGFN.ENLMGGLOEFO;
		BDADFOGMDCG.transform.SetParent(transform, worldPositionStays: false);
		BDADFOGMDCG.transform.localPosition = Vector3.zero;
		ANKAOONOMAO = BDADFOGMDCG.GetComponent<GFSpine>();
		ANKAOONOMAO.CJGPGBEDFBF = 40;
		ANKAOONOMAO.PBEDHJLFBHF(LJNGDKIAGFN.NEKLFMKNHNC);
		ANKAOONOMAO.GetComponent<BoxCollider>().enabled = false;
		if (DCNCKLOKFJM == CNKFDJKJPLF.Move)
		{
			ANKAOONOMAO.PADJHECFOCO("move", EIJJJNEBLLN: true);
		}
		else if (DCNCKLOKFJM == CNKFDJKJPLF.Wait)
		{
			ANKAOONOMAO.PADJHECFOCO("wait", EIJJJNEBLLN: true);
		}
	}

	protected void Start()
	{
		AEIHPLHNFAJ = GetComponent<MoveToMono>();
		rigidbody = GetComponent<Rigidbody>();
		elements = new List<FCPEIKLHALJ>();
		DPEPHAICLOO = new List<JJJJBAOLEJH>();
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.ReleaseSpine, DJCEPCFJPAP);
		HABHCMHFGCM();
	}

	public void IKDGLJCEBJN(string JDIPBLFEOGD)
	{
		ANKAOONOMAO.HGALPMHFOJL(null);
		MonsterPointCenter.curMonsterNum--;
		Singleton<MessageSystemEx>.Instance.SendMessage(LAMIONDELAC.RefreshMonster, OHALHHODHMA, null);
		PoolObject component = GetComponent<PoolObject>();
		PoolObject[] componentsInChildren = GetComponentsInChildren<PoolObject>();
		for (int i = 1; i < componentsInChildren.Length; i++)
		{
			PoolManager.IMEHFOJFKKB.EPEICKLAEAJ(componentsInChildren[i]);
		}
		elements.Clear();
		if (component != null)
		{
			PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
		}
		else
		{
			Object.Destroy(gameObject);
		}
	}

	public void NGELBKMJDOC()
	{
		if (!(NCFBGMJMJCP != null))
		{
			return;
		}
		if (BHCMFDIBOOI == null)
		{
			BHCMFDIBOOI = new List<ParticleSystem>();
		}
		NCFBGMJMJCP.GetComponentsInChildren(BHCMFDIBOOI);
		for (int i = 0; i < BHCMFDIBOOI.Count; i++)
		{
			if (BHCMFDIBOOI.get_Item(i).isPlaying)
			{
				BHCMFDIBOOI.get_Item(i).Stop();
			}
		}
		NCFBGMJMJCP.SetActive(value: false);
	}

	public void CEIAKCDMDNP()
	{
		if (FPFHKJIHBMA == null)
		{
			FPFHKJIHBMA = Object.Instantiate(Singleton<IAEHKHOJJGL>.Instance.HJKDMHAMMLH);
			FPFHKJIHBMA.transform.SetParent(transform);
			FPFHKJIHBMA.transform.localPosition = Vector3.zero;
			FPFHKJIHBMA.transform.localScale = Vector3.one;
		}
		if (GEHAFJCKIDO == null)
		{
			GEHAFJCKIDO = new List<ParticleSystem>();
		}
		FPFHKJIHBMA.GetComponentsInChildren(GEHAFJCKIDO);
		for (int i = 0; i < GEHAFJCKIDO.Count; i++)
		{
			if (!GEHAFJCKIDO.get_Item(i).isPlaying)
			{
				GEHAFJCKIDO.get_Item(i).Play();
				Singleton<IAEHKHOJJGL>.Instance.LCAEGEEMKII(GEHAFJCKIDO.get_Item(i).gameObject);
			}
		}
		FPFHKJIHBMA.SetActive(value: true);
	}

	private void ILNAKMAFHBA()
	{
		ANKAOONOMAO?.AEGBKIDCNEK?.JIOBDPLJEBO(flushTime);
		NIAFGEAHGDC();
		if (LFHEHEPAECN != null)
		{
			LFHEHEPAECN.OFCHJEBIIKP();
			LFHEHEPAECN = null;
		}
		LFHEHEPAECN = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(0.2f, (object BPHHALPPCME) =>
		{
			NGELBKMJDOC();
			LFHEHEPAECN.OFCHJEBIIKP();
			LFHEHEPAECN = null;
		});
	}

	private void Update()
	{
		if (Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP())
		{
			rigidbody.velocity = UnityEngine.Vector2.zero;
			MOFCDCGICPF();
		}
		else
		{
			IACODGKAINP();
			MFMFCIFPECG();
		}
	}

	public void DHBMJMFFEKP()
	{
		if (!deadTag)
		{
			KillNum++;
			rigidbody.velocity = UnityEngine.Vector2.zero;
			for (int i = 0; i < 1; i++)
			{
				Vector3 oPADFCOKLIM = new Vector3(transform.position.x + Random.Range(-0.5f, 0.5f), transform.position.y + Random.Range(-0.5f, 0.5f), 0f);
				PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.Exp, oPADFCOKLIM, Quaternion.identity);
			}
			for (int j = 0; j < elements.Count; j++)
			{
				elements.get_Item(j).HMIFNPKNFHN(this);
			}
			if (ANKAOONOMAO != null)
			{
				ANKAOONOMAO.PADJHECFOCO("die", EIJJJNEBLLN: false);
				ANKAOONOMAO.HGALPMHFOJL(IKDGLJCEBJN);
			}
			deadTag = true;
			ACHBMGAKEIC.IKDGLJCEBJN -= PEEMFOPCBEL;
		}
	}

	public void INAFBJKNNGD(FCPEIKLHALJ FEEFMPNHIOM, ref int GBLJEPILGAB)
	{
		int count = elements.Count;
		bool flag = false;
		for (int i = 0; i < count; i++)
		{
			if (elements.get_Item(i).ABJMFPKFPCC.JKJFFNKCNIF == FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			PoolObject poolObject = null;
			if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Poison)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.PoisonEffect, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.PoisonEffect.ToString();
			}
			else if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Palsy)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.PalsyEffect, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.PalsyEffect.ToString();
			}
			else if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Boom)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.BoomSign, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.BoomSign.ToString();
				(FEEFMPNHIOM as HFEPACNDFPD).HOAIBNMJHJO(poolObject.gameObject);
				poolObject.transform.SetParent(BBFHNBJFGLE);
				poolObject.transform.localScale = Vector3.one;
				poolObject.transform.localPosition = new Vector3(0f, (0f - ANKAOONOMAO.MICLJJNHJEA.y) / 2f, 0f);
			}
			else if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Weak)
			{
				poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.WeakEffect, transform.position, Quaternion.identity);
				poolObject.name = GMMGCJNJEAI.WeakEffect.ToString();
			}
			if (poolObject != null)
			{
				if (FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF != DICKINIIKKP.Boom)
				{
					poolObject.transform.SetParent(transform);
				}
				EOJHFHDKMEC.Add(poolObject.gameObject);
			}
			elements.Add(FEEFMPNHIOM);
			return;
		}
		foreach (FCPEIKLHALJ element in elements)
		{
			if (element.ABJMFPKFPCC.JKJFFNKCNIF == FEEFMPNHIOM.ABJMFPKFPCC.JKJFFNKCNIF)
			{
				if (element.ABJMFPKFPCC.JKJFFNKCNIF == DICKINIIKKP.Palsy && EANFCFDAPGP(element))
				{
					GBLJEPILGAB = (int)((float)GBLJEPILGAB * (1f + FEEFMPNHIOM.ABJMFPKFPCC.EDNHLIPEAFN));
				}
				element.GBNLNMMHKLB(FEEFMPNHIOM.ABJMFPKFPCC.OICPBBBMPPH);
			}
		}
	}

	public override void MOFCDCGICPF()
	{
		if (DCNCKLOKFJM != CNKFDJKJPLF.Move && rigidbody.velocity != Vector3.zero)
		{
			DCNCKLOKFJM = CNKFDJKJPLF.Move;
			if (ANKAOONOMAO != null)
			{
				ANKAOONOMAO.PADJHECFOCO("move", EIJJJNEBLLN: true);
			}
		}
		else if (DCNCKLOKFJM != CNKFDJKJPLF.Wait && rigidbody.velocity == Vector3.zero)
		{
			DCNCKLOKFJM = CNKFDJKJPLF.Wait;
			if (ANKAOONOMAO != null)
			{
				ANKAOONOMAO.PADJHECFOCO("wait", EIJJJNEBLLN: true);
			}
		}
	}
}
