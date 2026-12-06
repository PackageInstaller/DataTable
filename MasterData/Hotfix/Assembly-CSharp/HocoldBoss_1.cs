using Cinemachine;
using CommonFrameWork;
using Hocold;
using TarodevController;
using UnityEngine;

public class HocoldBoss_1 : HocoldSceneObjBase
{
	public HocoldPlayerController _player;

	public Transform Target;

	public CinemachineImpulseSource source;

	public float distance;

	private float BJFFFBNPONF;

	private BoxCollider2D LNFLCFGAHHB;

	private Bounds DFADCJIPDON;

	public float minX;

	public float maxX;

	private Vector3 NOKKGPADENC;

	public Animator _animator;

	public float minX_last;

	[SerializeField]
	private float Cd = 5f;

	[SerializeField]
	private float endTime1;

	[SerializeField]
	private bool isAttack;

	[SerializeField]
	private float endTime2;

	[SerializeField]
	private float Stay = 3.1f;

	[SerializeField]
	private float attackAnimStart = 1.35f;

	[SerializeField]
	private float attackDuration = 2.6f;

	[SerializeField]
	private float attackAnimDuration = 3f;

	public GameObject hit;

	public GameObject laser;

	public GameObject aim;

	public GameObject Fire;

	private void AEFBLOOHDLJ()
	{
		if (!isAttack)
		{
			if (Vector2.Distance(transform.position, Target.position) >= 0.01f)
			{
				if (Target.position.x > minX)
				{
					transform.position = Vector2.MoveTowards(transform.position, Target.position, 40f * Time.deltaTime);
				}
				else
				{
					NOKKGPADENC = new Vector3(minX, _player.transform.position.y, 0f);
					transform.position = Vector2.MoveTowards(transform.position, NOKKGPADENC, 40f * Time.deltaTime);
				}
			}
			else
			{
				BJFFFBNPONF = Target.position.x;
				if (Target.position.x < minX)
				{
					NOKKGPADENC = new Vector3(minX, _player.transform.position.y, 0f);
					transform.position = Vector2.MoveTowards(transform.position, NOKKGPADENC, 20f * Time.deltaTime);
				}
				else
				{
					NOKKGPADENC = new Vector3(BJFFFBNPONF, _player.transform.position.y, 0f);
					transform.position = NOKKGPADENC;
				}
			}
		}
		minX_last = minX;
	}

	private void FAKKDEIPMGI()
	{
		if (!(transform.position.x < minX))
		{
			if (!isAttack)
			{
				endTime1 += Time.deltaTime;
			}
			if (endTime1 > Cd && !isAttack)
			{
				isAttack = true;
				_animator.SetBool("Attack", value: true);
				Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("BossAttack");
				laser.SetActive(value: true);
				Invoke("IFFLEPHFNAM", 1f);
			}
			if (isAttack)
			{
				endTime2 += Time.deltaTime;
			}
			if (endTime2 >= attackAnimStart - 0.06f)
			{
				laser.SetActive(value: false);
			}
			if (endTime2 >= attackAnimStart && !aim.activeSelf)
			{
				aim.SetActive(value: true);
				hit.SetActive(value: true);
				Fire.SetActive(value: true);
			}
			if (endTime2 >= attackDuration)
			{
				hit.SetActive(value: false);
				Fire.SetActive(value: false);
			}
			if (endTime2 >= attackAnimDuration)
			{
				_animator.SetBool("Attack", value: false);
				aim.SetActive(value: false);
			}
			if (endTime2 > Stay)
			{
				endTime1 = 0f;
				endTime2 = 0f;
				isAttack = false;
			}
		}
	}

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		DFADCJIPDON = DFAOAJLMDIH.bounds;
		_animator = GetComponentInChildren<Animator>();
		isAttack = false;
	}

	private void OnDisable()
	{
		_animator = null;
		laser.SetActive(value: false);
		hit.SetActive(value: false);
		aim.SetActive(value: false);
		Fire.SetActive(value: false);
		Singleton<BIBCPMMNDLB>.Instance.MADMEJOPFPF("BossAttack");
	}

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.ICNEAHCIBDP();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}

	public void IFFLEPHFNAM()
	{
		source.GenerateImpulse();
	}

	private void OnEnable()
	{
		transform.position = Target.position;
		_animator = GetComponentInChildren<Animator>();
		_player = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		endTime1 = 0f;
		endTime2 = 0f;
		isAttack = false;
	}

	public override void HCMCIOCOFJI()
	{
		base.HCMCIOCOFJI();
		gameObject.SetActive(value: false);
		isAttack = false;
		endTime1 = 0f;
		endTime2 = 0f;
	}
}
