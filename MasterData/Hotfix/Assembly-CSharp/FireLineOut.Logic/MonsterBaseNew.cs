using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace FireLineOut.Logic;

public class MonsterBaseNew : MonsterCommonBase
{
	private List<int> DOINGNGNLLE = new List<int>();

	private Transform FOKCCMBPPMC;

	private Vector3 IBDGHBCMJIH;

	private List<JJJJBAOLEJH> DPEPHAICLOO = new List<JJJJBAOLEJH>();

	private Queue<Vector3> LEJJDHCODMP = new Queue<Vector3>();

	private int BPGFNOOADPL = 2;

	public static uint KillNum;

	public float velocityRate = 1f;

	public float lookVelocityRate = 1f;

	private BehaviorTree JIFPFDFIPMD;

	public bool deadTag;

	public float flushTime = 0.2f;

	private Color PGABMGOJNKO = Color.red;

	private Color LNNMEEKNGNH = Color.white;

	private GFSpine ANKAOONOMAO;

	private JPODAEMLIHE LJNGDKIAGFN;

	private CNKFDJKJPLF DCNCKLOKFJM;

	private GameObject FPFHKJIHBMA;

	private AJKNCHEJGEA LFHEHEPAECN;

	private bool JADBCDLKNMM;

	private float OPEDKJLADKH = 3f;

	private float JFNAFPBAOLB = 3f;

	public GBKHJPLILON monsterActor;

	private List<ParticleSystem> GEHAFJCKIDO;

	private OCGAJBLMNAC ACGEGJINAJE;

	private Camera ILFDOODNBNA;

	[CompilerGenerated]
	private void HOLBDKBANFA(object BPHHALPPCME)
	{
		LFHEHEPAECN.OFCHJEBIIKP();
		LFHEHEPAECN = null;
	}

	public void HJJMIDBJLFI(GFSpine ANKAOONOMAO, GBKHJPLILON MKIINIINKBO)
	{
		DPEPHAICLOO.Clear();
		int item = 3;
		DOINGNGNLLE.Add(item);
		this.ANKAOONOMAO = ANKAOONOMAO;
		rigidbody = GetComponent<Rigidbody>();
		rigidbody.constraints = (RigidbodyConstraints)120;
		monsterActor = MKIINIINKBO;
		deadTag = false;
		ACGEGJINAJE = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
		FOKCCMBPPMC = ACGEGJINAJE.NPOBPNMFFBB;
		ILFDOODNBNA = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().INFLLHBPEHE();
		rigidbody.mass = MKIINIINKBO.DHBLNIGEOCI.EMMCGCDJMGK;
		HABHCMHFGCM();
	}

	private void ILNAKMAFHBA()
	{
		ANKAOONOMAO?.AEGBKIDCNEK?.JIOBDPLJEBO(flushTime);
		if (LFHEHEPAECN != null)
		{
			LFHEHEPAECN.OFCHJEBIIKP();
			LFHEHEPAECN = null;
		}
		LFHEHEPAECN = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(0.2f, (object BPHHALPPCME) =>
		{
			LFHEHEPAECN.OFCHJEBIIKP();
			LFHEHEPAECN = null;
		});
	}

	public List<int> MIMGBIGBMCI()
	{
		return DOINGNGNLLE;
	}

	public void CEIAKCDMDNP()
	{
		if (FPFHKJIHBMA == null)
		{
			FPFHKJIHBMA = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().GNKNFDENNNK("EnemyRunEffect").OEHBJHOIKDN.gameObject;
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
			}
		}
		FPFHKJIHBMA.SetActive(value: true);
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

	public void CKPIDOKBKDO()
	{
		rigidbody.mass = OMMJIBKJKGE.CHCJFEKGPOB;
	}

	private void OnEnable()
	{
		deadTag = false;
		if (Singleton<LLDABKLNGOM>.Instance != null)
		{
			FOKCCMBPPMC = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().NPOBPNMFFBB;
		}
		DCNCKLOKFJM = CNKFDJKJPLF.Wait;
	}

	public override void FEEJPOONKEC()
	{
		if (FOKCCMBPPMC == null || !FOKCCMBPPMC.gameObject.activeSelf || deadTag)
		{
			return;
		}
		LEJJDHCODMP.Enqueue(FOKCCMBPPMC.position);
		Vector3 vector = ((LEJJDHCODMP.Count > BPGFNOOADPL) ? LEJJDHCODMP.Dequeue() : LEJJDHCODMP.Peek());
		if (deadTag || (!((vector - IBDGHBCMJIH).sqrMagnitude > 0.1f) && !(IBDGHBCMJIH == Vector3.zero) && !((transform.position - vector).sqrMagnitude > 0.1f)))
		{
			return;
		}
		float num = monsterActor.OPODKNHGLMD(LKLMENKHLFH.Speed);
		float num2 = num;
		if (num > 0.5f && !rigidbody.isKinematic)
		{
			rigidbody.mass = OMMJIBKJKGE.IJIOCGHCDAD / (num / OMMJIBKJKGE.GMHLJJNOOFL);
		}
		Vector3 vector2 = vector - transform.position;
		Vector3 vector3 = ILFDOODNBNA.WorldToViewportPoint(transform.position);
		num2 = ((!(vector3.x > 0f) || !(vector3.x < 1f) || !(vector3.y > 0f) || !(vector3.y < 1f)) ? monsterActor.OPODKNHGLMD(LKLMENKHLFH.Outview_Speed) : monsterActor.OPODKNHGLMD(LKLMENKHLFH.Speed));
		if (!JADBCDLKNMM)
		{
			rigidbody.velocity += vector2.normalized * num2 * velocityRate * lookVelocityRate;
			if (rigidbody.velocity.sqrMagnitude > num2 * num2)
			{
				rigidbody.velocity = rigidbody.velocity.normalized * num2;
			}
			MOFCDCGICPF();
		}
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

	public void POADHODGPFC(bool JADBCDLKNMM)
	{
		this.JADBCDLKNMM = JADBCDLKNMM;
		if (JADBCDLKNMM)
		{
			if (rigidbody != null)
			{
				rigidbody.velocity = UnityEngine.Vector2.zero;
				rigidbody.isKinematic = true;
			}
			if (ANKAOONOMAO != null && !deadTag)
			{
				DCNCKLOKFJM = CNKFDJKJPLF.Wait;
				ANKAOONOMAO.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
			}
		}
		else if (rigidbody != null)
		{
			rigidbody.isKinematic = false;
		}
	}

	public void DHBMJMFFEKP()
	{
		rigidbody.velocity = Vector3.zero;
		deadTag = true;
		if (ANKAOONOMAO != null)
		{
			try
			{
				ANKAOONOMAO.PADJHECFOCO(OMMJIBKJKGE.ICNEAHCIBDP, EIJJJNEBLLN: false);
				ANKAOONOMAO.HGALPMHFOJL(IKDGLJCEBJN);
			}
			catch (Exception)
			{
				LoggerHelper.Error("怪物没有死亡动画啊！！！！");
				IKDGLJCEBJN(null);
			}
		}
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

	private void Start()
	{
		rigidbody = GetComponent<Rigidbody>();
		rigidbody.constraints = (RigidbodyConstraints)120;
	}

	public override void MOFCDCGICPF()
	{
		if (DCNCKLOKFJM != CNKFDJKJPLF.Move && rigidbody.velocity != Vector3.zero)
		{
			DCNCKLOKFJM = CNKFDJKJPLF.Move;
			if (ANKAOONOMAO != null)
			{
				ANKAOONOMAO.PADJHECFOCO(OMMJIBKJKGE.FEEJPOONKEC, EIJJJNEBLLN: true);
			}
		}
		else if (DCNCKLOKFJM != CNKFDJKJPLF.Wait && rigidbody.velocity == Vector3.zero)
		{
			DCNCKLOKFJM = CNKFDJKJPLF.Wait;
			if (ANKAOONOMAO != null)
			{
				ANKAOONOMAO.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
			}
		}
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

	private void Update()
	{
		if (Singleton<LLDABKLNGOM>.Instance.BJOCDONIKOC())
		{
			rigidbody.velocity = UnityEngine.Vector2.zero;
			MOFCDCGICPF();
		}
		else
		{
			IACODGKAINP();
		}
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

	public void GDOABGLGDIH(bool LNNJAJPDCIK)
	{
		Collider component = GetComponent<Collider>();
		MiniMonsterBehaviorTreeNew component2 = GetComponent<MiniMonsterBehaviorTreeNew>();
		deadTag = !LNNJAJPDCIK;
		if (component != null)
		{
			component.enabled = LNNJAJPDCIK;
		}
		if (component2 != null)
		{
			component2.enabled = LNNJAJPDCIK;
		}
	}

	public void IKDGLJCEBJN(string JDIPBLFEOGD)
	{
		ANKAOONOMAO.HGALPMHFOJL(null);
		Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().DBLGDPELFAF.BHDHKLLLAFE(monsterActor);
	}

	public void HABHCMHFGCM()
	{
		int num = 0;
		if (DOINGNGNLLE.get_Item(num) == 0)
		{
			FDAABEJDECJ fDAABEJDECJ = new FDAABEJDECJ();
			fDAABEJDECJ.POABDCDJEOD(DOINGNGNLLE.get_Item(num++));
			DPEPHAICLOO.Add(fDAABEJDECJ);
		}
		if (DOINGNGNLLE.Count >= num + 1 && DOINGNGNLLE.get_Item(num) == 1)
		{
			CLDGLEIHFMA cLDGLEIHFMA = new CLDGLEIHFMA();
			cLDGLEIHFMA.POABDCDJEOD(DOINGNGNLLE.get_Item(num++));
			DPEPHAICLOO.Add(cLDGLEIHFMA);
		}
	}

	public void FMHDEJEELPP()
	{
		_ = Singleton<LLDABKLNGOM>.Instance;
	}

	private void OnDisable()
	{
		ANKAOONOMAO.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: false);
		DCNCKLOKFJM = CNKFDJKJPLF.Wait;
	}
}
