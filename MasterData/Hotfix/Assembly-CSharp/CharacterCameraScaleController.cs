using System;
using CommonFrameWork;
using DG.Tweening;
using LogEngine;
using UnityEngine;

public class CharacterCameraScaleController : MonoBehaviour
{
	public float Sensity = 1f;

	public float FarthestDistanceCameraY = 0.3f;

	public float FarthestDistanceCameraZ;

	public float NearestDistanceCameraY = 0.5f;

	public float NearestDistanceCameraZ = 1.5f;

	public AnimationCurve TransitionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public Ease EaseType = Ease.Linear;

	public float RotateSpeed = 0.5f;

	[JDIMOFDFJIA]
	protected GameObject MIAKBLINDKC;

	private Animator JHBEAFKGLAO;

	protected bool EIKLIMGAOKP = true;

	public const string BarrackIdleStateName = "BarrackIdle";

	public const string BarrackEntranceStateName = "BarrackEntrance";

	private Action PLLKDHGGFEN;

	private bool ACIGGKHGKEI;

	public Animator GAKFOCJDCIP => JHBEAFKGLAO;

	public bool EBFOMOPHEPI
	{
		get
		{
			return EIKLIMGAOKP;
		}
		set
		{
			EIKLIMGAOKP = value;
		}
	}

	public virtual void Start()
	{
	}

	public void BGPBDDNKLPL(OMGODOJBKKM OFFFMKNJADK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void KNEJBIJJEOM(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
		if (pCODPEIDJAH != null)
		{
			string[] array = pCODPEIDJAH.CHJFNAIKPMA.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length == 4)
			{
				FarthestDistanceCameraY = float.Parse(array[0]);
				FarthestDistanceCameraZ = float.Parse(array[1]);
				NearestDistanceCameraY = float.Parse(array[2]);
				NearestDistanceCameraZ = float.Parse(array[3]);
				FACGADFBGNK();
			}
		}
		else
		{
			LoggerHelper.Error("未找到GunData，gunId:" + GLMHFKJLMDP);
		}
	}

	public void ECGOAFGFLMC(HLLKGCFLJNO AMCCJFEOHPK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual void LateUpdate()
	{
	}

	public void JLNLHNHODGH(Action BIFEBCABGOD)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void GPHFPPMPPHO(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected virtual void NGFICGABBKB(Vector2 GMCMPJGFALH)
	{
	}

	public void EJAEPKKPELP(HLLKGCFLJNO AMCCJFEOHPK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void GEPNAABBHEL(GameObject PJIBLJBPEAO)
	{
		MIAKBLINDKC = PJIBLJBPEAO;
		if (MIAKBLINDKC != null)
		{
			JHBEAFKGLAO = MIAKBLINDKC.GetComponent<Animator>();
			EIKLIMGAOKP = true;
		}
	}

	public static CharacterCameraScaleController GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		CharacterCameraScaleController characterCameraScaleController = PJIBLJBPEAO.GetComponent<CharacterCameraScaleController>();
		if (characterCameraScaleController == null)
		{
			characterCameraScaleController = PJIBLJBPEAO.AddComponent<CharacterCameraScaleController>();
		}
		return characterCameraScaleController;
	}

	public void GCNLDKJNFJM(Action BIFEBCABGOD)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected virtual void Update()
	{
	}

	public void FPKONHKKBLL()
	{
	}

	protected virtual void GELHCKHFBNI(float EIKCADFNADP)
	{
		float num = Sensity * EIKCADFNADP;
		Vector3 position = transform.position;
		float num2 = Mathf.Clamp(position.z + num, FarthestDistanceCameraZ, NearestDistanceCameraZ);
		float time = Mathf.Abs((num2 - FarthestDistanceCameraZ) / (NearestDistanceCameraZ - FarthestDistanceCameraZ));
		float y = Mathf.Lerp(FarthestDistanceCameraY, NearestDistanceCameraY, TransitionCurve.Evaluate(time));
		transform.position = new Vector3(position.x, y, num2);
	}

	public virtual void LJCEGMNMCOC(Action EABBEAIOHII = null)
	{
		if (!ACIGGKHGKEI)
		{
			PLLKDHGGFEN = EABBEAIOHII;
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += NNLHDFNIOBC;
			Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD += NGFICGABBKB;
			Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB += GELHCKHFBNI;
			Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC += IHEEMFMFCPH;
			Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN += BICEMMFBHPA;
			FACGADFBGNK();
			ACIGGKHGKEI = true;
		}
	}

	protected virtual void OnDestroy()
	{
		IFIMHCALEOC();
	}

	public void MEKNOEFKGIO(OMGODOJBKKM CJHAGJGHOKB)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void PFEHFFGILNM(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public void FNECHHLCDAL(OMGODOJBKKM CJHAGJGHOKB)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected virtual void BICEMMFBHPA()
	{
	}

	public void DBHIFDAFHDJ(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	protected virtual void OnEnable()
	{
	}

	public void EPLGNEJCIEJ(OMGODOJBKKM OFFFMKNJADK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public virtual void IFIMHCALEOC()
	{
		PLLKDHGGFEN = null;
		Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB -= GELHCKHFBNI;
		Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC -= IHEEMFMFCPH;
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= NNLHDFNIOBC;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= NGFICGABBKB;
		Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN -= BICEMMFBHPA;
		ACIGGKHGKEI = false;
	}

	private void IHEEMFMFCPH(float DLGKCNPIMMD, float EIKCADFNADP)
	{
		GELHCKHFBNI(EIKCADFNADP);
	}

	protected virtual void FACGADFBGNK()
	{
		if (enabled)
		{
			transform.position = new Vector3(transform.position.x, FarthestDistanceCameraY, FarthestDistanceCameraZ);
			FPKONHKKBLL();
		}
	}

	public void MGHDACJBGGG(OMGODOJBKKM PDIEKMGFAGI)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public virtual void DPFICIBAILK(GameObject PJIBLJBPEAO)
	{
		MIAKBLINDKC = PJIBLJBPEAO;
		if (MIAKBLINDKC != null)
		{
			JHBEAFKGLAO = MIAKBLINDKC.GetComponent<Animator>();
			FACGADFBGNK();
		}
	}

	protected virtual void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (MIAKBLINDKC != null && EIKLIMGAOKP)
		{
			MIAKBLINDKC.transform.Rotate(-Vector3.up, CMHNBBFFCJL.x * RotateSpeed);
		}
	}
}
