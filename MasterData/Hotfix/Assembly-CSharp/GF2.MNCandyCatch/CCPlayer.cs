using CommonFrameWork;
using UnityEngine;

namespace GF2.MNCandyCatch;

public class CCPlayer : MonoBehaviour
{
	private GFSpine JHPBFGINMEC;

	private bool MPPODPFAKAE;

	private uint MIMIAKPBDFH;

	private LEFCOKCAGJA CLLJHNBMIFP;

	private Vector3 MHFMKDBFFCB = new Vector3(-17f, 0f, 0f);

	private Vector3 NBAHGOLKKAF = new Vector3(17f, 0f, 0f);

	private Vector3 KKMGPCFKKFN = Vector3.zero;

	private float LIFEJANPMJI = 10f;

	private Animator JODIKCJCEIP;

	private void Update()
	{
		if (MPPODPFAKAE)
		{
			return;
		}
		MIMIAKPBDFH = 0u;
		if (Singleton<BKGMHCPCPKN>.Instance.HLLIDDOLGAA)
		{
			MIMIAKPBDFH++;
		}
		if (Singleton<BKGMHCPCPKN>.Instance.JNMPHCFPJFA)
		{
			MIMIAKPBDFH++;
		}
		if (MIMIAKPBDFH <= 1)
		{
			if (Singleton<BKGMHCPCPKN>.Instance.HLLIDDOLGAA)
			{
				GCOMOJDHOPL(OCIDBBHAIGP: true);
				JCAGGFOAOOJ(LEFCOKCAGJA.Move);
				KKMGPCFKKFN = Vector3.left * LIFEJANPMJI * Time.deltaTime;
				transform.localPosition += KKMGPCFKKFN;
			}
			if (Singleton<BKGMHCPCPKN>.Instance.JNMPHCFPJFA)
			{
				GCOMOJDHOPL(OCIDBBHAIGP: false);
				JCAGGFOAOOJ(LEFCOKCAGJA.Move);
				KKMGPCFKKFN = Vector3.right * LIFEJANPMJI * Time.deltaTime;
				transform.localPosition += KKMGPCFKKFN;
			}
			if (MIMIAKPBDFH == 0)
			{
				KKMGPCFKKFN = Vector3.zero;
				JCAGGFOAOOJ(LEFCOKCAGJA.Idle);
			}
			if (transform.localPosition.x > NBAHGOLKKAF.x)
			{
				KKMGPCFKKFN = Vector3.zero;
				transform.localPosition = NBAHGOLKKAF;
			}
			else if (transform.localPosition.x < MHFMKDBFFCB.x)
			{
				KKMGPCFKKFN = Vector3.zero;
				transform.localPosition = MHFMKDBFFCB;
			}
		}
	}

	private void OnTriggerEnter(Collider FAGMGGJEEDO)
	{
		CandyCatchFoodItem component = FAGMGGJEEDO.gameObject.GetComponent<CandyCatchFoodItem>();
		if (component != null && (component.MKLHIFDIEGK() != GBGOIONPLEG.Hurt || !MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.HurtInvincible))
		{
			component.JJOFAIHCBKC();
		}
	}

	private void GCOMOJDHOPL(bool OCIDBBHAIGP)
	{
		JHPBFGINMEC.HACOGMHEFEM = OCIDBBHAIGP;
	}

	private void Awake()
	{
		GGEDAFGGFOG(KCILNKKMMAA: true);
		JHPBFGINMEC = GetComponent<GFSpine>();
		if (JHPBFGINMEC != null)
		{
			JHPBFGINMEC.PBEDHJLFBHF(BPFLPDBCAJM.IMEHFOJFKKB.CICKLNEGFNH.ENLMGGLOEFO);
		}
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null)
		{
			component.isTrigger = true;
			component.center = new Vector3(0.1f, 0.73f, 0f);
			component.size = new Vector3(1.2f, 1.56f, 7f);
		}
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.isKinematic = true;
		rigidbody.useGravity = false;
		JODIKCJCEIP = gameObject.GGIKAPJFCNL<Animator>();
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(LAKBOGLJOCL.ECKFFAOOOIC);
		JODIKCJCEIP.runtimeAnimatorController = runtimeAnimatorController;
		Texture2D aJFJAIAOOCK = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture2D>(LAKBOGLJOCL.DKHHOEJIICC);
		JHPBFGINMEC.IDKJKCOJCHG(aJFJAIAOOCK);
		MHFMKDBFFCB = new Vector3(LAKBOGLJOCL.MHFMKDBFFCB, 0f, 0f);
		NBAHGOLKKAF = new Vector3(LAKBOGLJOCL.NBAHGOLKKAF, 0f, 0f);
	}

	public void HFHJOOJBOOI()
	{
		if (JODIKCJCEIP != null)
		{
			JODIKCJCEIP.SetBool("ChrUnhurt", value: false);
		}
	}

	public void GGEDAFGGFOG(bool KCILNKKMMAA)
	{
		MPPODPFAKAE = KCILNKKMMAA;
	}

	public void PDGKCFJKAMM()
	{
		if (JODIKCJCEIP != null)
		{
			JODIKCJCEIP.SetBool("ChrUnhurt", value: true);
		}
	}

	private void Start()
	{
		JCAGGFOAOOJ(LEFCOKCAGJA.Idle);
		HFHJOOJBOOI();
		LIFEJANPMJI = BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.GMLNMKJCLGK;
	}

	private void OnDestroy()
	{
	}

	public void JCAGGFOAOOJ(LEFCOKCAGJA MAMBHNAGHMB)
	{
		if (JHPBFGINMEC != null && CLLJHNBMIFP != MAMBHNAGHMB)
		{
			CLLJHNBMIFP = MAMBHNAGHMB;
			switch (MAMBHNAGHMB)
			{
			case LEFCOKCAGJA.Idle:
				JHPBFGINMEC.PADJHECFOCO("Candycatch_idle", EIJJJNEBLLN: true);
				break;
			case LEFCOKCAGJA.Move:
				JHPBFGINMEC.PADJHECFOCO("Candycatch_move", EIJJJNEBLLN: true);
				break;
			case LEFCOKCAGJA.Hurt:
				JHPBFGINMEC.PADJHECFOCO("Candycatch_hurt", EIJJJNEBLLN: false);
				break;
			case LEFCOKCAGJA.Die:
				JHPBFGINMEC.PADJHECFOCO("Candycatch_idle", EIJJJNEBLLN: true);
				break;
			}
		}
	}
}
