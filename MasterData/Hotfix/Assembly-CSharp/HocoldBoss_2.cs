using Cinemachine;
using CommonFrameWork;
using Hocold;
using TarodevController;
using UnityEngine;

public class HocoldBoss_2 : HocoldSceneObjBase
{
	public HocoldPlayerController _player;

	public Transform Target;

	public CinemachineImpulseSource source;

	public float distance;

	private float BJFFFBNPONF;

	private BoxCollider2D LNFLCFGAHHB;

	private Bounds DFADCJIPDON;

	private float JKGKBGCPPDN;

	public float minX;

	public float maxX;

	public float center_Y;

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

	private int KBNANJLGIJM = 3;

	private int IJKPJOELNEI;

	private Vector3 PHPPGHOEFFH;

	public GameObject lightning;

	public GameObject lightning2;

	public GameObject Aim;

	public bool isStart;

	private bool DIPIEKBMGJE;

	private bool JGKHNFNFFLD;

	public float AimTime = 0.75f;

	private float HPKEPCLKDLN;

	public float LightingTime = 1f;

	private float IPMBJMDPOLH;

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

	public override void HCMCIOCOFJI()
	{
		base.HCMCIOCOFJI();
		gameObject.SetActive(value: false);
		isAttack = false;
		JGKHNFNFFLD = false;
		DIPIEKBMGJE = false;
		endTime1 = 0f;
		endTime2 = 0f;
		IJKPJOELNEI = 0;
		IPMBJMDPOLH = 0f;
	}

	private void AEFBLOOHDLJ()
	{
		if (!isAttack)
		{
			if (Vector2.Distance(transform.position, Target.position) >= 0.01f)
			{
				if (Target.position.x > maxX)
				{
					NOKKGPADENC = new Vector3(maxX, _player.transform.position.y, 0f);
					transform.position = Vector2.MoveTowards(transform.position, NOKKGPADENC, 20f * Time.deltaTime);
				}
				else
				{
					transform.position = Vector2.MoveTowards(transform.position, Target.position, 20f * Time.deltaTime);
				}
			}
			else
			{
				BJFFFBNPONF = Target.position.x;
				if (Target.position.x > maxX)
				{
					NOKKGPADENC = new Vector3(maxX, _player.transform.position.y, 0f);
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
		if (!isAttack)
		{
			endTime1 += Time.deltaTime;
		}
		if (endTime1 > Cd && !isAttack)
		{
			isAttack = true;
			_animator.SetBool("Attack", value: true);
		}
		if (isAttack)
		{
			endTime2 += Time.deltaTime;
			if (endTime2 >= 1f && !isStart)
			{
				isStart = true;
			}
			if (isStart)
			{
				CMFFLGGDAAK();
			}
		}
		if (endTime2 >= 6.5f)
		{
			_animator.SetBool("Attack", value: false);
		}
		if (endTime2 > Stay)
		{
			IJKPJOELNEI = 0;
			endTime1 = 0f;
			endTime2 = 0f;
			isAttack = false;
			isStart = false;
			lightning.SetActive(value: false);
			lightning2.SetActive(value: false);
		}
	}

	private void OnEnable()
	{
		transform.position = Target.position;
		_animator = GetComponentInChildren<Animator>();
		endTime1 = 0f;
		endTime2 = 0f;
		HPKEPCLKDLN = 0f;
		IPMBJMDPOLH = 0f;
		IJKPJOELNEI = 0;
		DIPIEKBMGJE = false;
		JGKHNFNFFLD = false;
		isAttack = false;
		isStart = false;
		_player = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
	}

	private void OnDisable()
	{
		_animator = null;
		lightning.SetActive(value: false);
		lightning2.SetActive(value: false);
		Aim.SetActive(value: false);
		Singleton<BIBCPMMNDLB>.Instance.MADMEJOPFPF("Boss2Aim");
		Singleton<BIBCPMMNDLB>.Instance.MADMEJOPFPF("Boss2Charge");
	}

	private void CMFFLGGDAAK()
	{
		if (IJKPJOELNEI >= KBNANJLGIJM)
		{
			return;
		}
		if (!JGKHNFNFFLD)
		{
			JGKHNFNFFLD = true;
			lightning.SetActive(value: false);
			lightning2.SetActive(value: false);
			PHPPGHOEFFH = new Vector3(_player.transform.position.x, Aim.transform.position.y, Aim.transform.position.z);
			Aim.transform.position = PHPPGHOEFFH;
			Aim.SetActive(value: true);
			Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("Boss2Aim");
			return;
		}
		HPKEPCLKDLN += Time.deltaTime;
		if (!(HPKEPCLKDLN > AimTime))
		{
			return;
		}
		if (!DIPIEKBMGJE)
		{
			Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("Boss2Charge");
			DIPIEKBMGJE = true;
			Aim.SetActive(value: false);
			lightning.transform.position = new Vector3(PHPPGHOEFFH.x, lightning.transform.position.y, lightning.transform.position.z);
			source.GenerateImpulse();
			lightning.SetActive(value: true);
			return;
		}
		IPMBJMDPOLH += Time.deltaTime;
		if (IPMBJMDPOLH > 0.1f)
		{
			lightning2.SetActive(value: true);
		}
		if (IPMBJMDPOLH > LightingTime)
		{
			HPKEPCLKDLN = 0f;
			JGKHNFNFFLD = false;
			IPMBJMDPOLH = 0f;
			DIPIEKBMGJE = false;
			lightning.SetActive(value: false);
			lightning2.SetActive(value: false);
			IJKPJOELNEI++;
		}
	}

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		DFADCJIPDON = DFAOAJLMDIH.bounds;
		JKGKBGCPPDN = DFADCJIPDON.max.x - DFADCJIPDON.min.x;
		_animator = GetComponentInChildren<Animator>();
		transform.position = Target.position;
	}
}
