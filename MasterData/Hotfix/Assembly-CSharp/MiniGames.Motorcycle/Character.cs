using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class Character : MonoBehaviour
{
	public Collider collider;

	public Rigidbody rb;

	public Animator animator;

	public PKANHJAGAIG characterType;

	public new string name;

	public uint maxHp;

	public uint curHp;

	public float curSpeed = 10f;

	public float turnSpeed = 3f;

	public float turnReturnSpeed = 10f;

	public float maxTurnAngle = 45f;

	public float normalSpeed = 100f;

	public float minSpeed = 20f;

	public float acceleration = 20f;

	public float deceleration = 30f;

	public float curTurnAngle;

	public float lastTurnAngle;

	public Vector3 lastPos;

	public CharacterRole characterRole;

	public Aircraft aircraft;

	public CharacterBindInfo characterBindInfo;

	public bool isParalyze;

	public bool isDie;

	public float dieBeginTime;

	private Dictionary<uint, IJEDOJPGJBD> JADLLKKMKGO = new Dictionary<uint, IJEDOJPGJBD>();

	private List<uint> GEFMNLLNHLD = new List<uint>();

	public float lastHitEffectTime;

	private void Awake()
	{
		INBCAKGPCNG();
	}

	protected virtual void INBCAKGPCNG()
	{
		animator = gameObject.GetComponent<Animator>();
		collider = gameObject.GetComponent<Collider>();
		if (collider != null)
		{
			collider.isTrigger = false;
		}
		rb = gameObject.GetComponent<Rigidbody>();
		if (rb == null)
		{
			rb = gameObject.AddComponent<Rigidbody>();
		}
		characterBindInfo = gameObject.GetComponent<CharacterBindInfo>();
		if (characterBindInfo == null)
		{
			characterBindInfo = gameObject.AddComponent<CharacterBindInfo>();
		}
		rb.mass = 1f;
		rb.drag = 10f;
		rb.angularDrag = 10f;
		rb.useGravity = false;
		rb.isKinematic = true;
		rb.constraints = RigidbodyConstraints.FreezeAll;
	}

	public void CHLKFPPHCLO(GameObject IOJPEFJHEJM)
	{
		IOJPEFJHEJM.transform.SetParent(transform);
		IOJPEFJHEJM.transform.MDCAEBBOIKK();
		characterRole = IOJPEFJHEJM.AddComponent<CharacterRole>();
	}

	public void JIAGOAIIOPK(string HKFEJFNDNHB)
	{
		LoggerHelper.Info("动画" + HKFEJFNDNHB);
		animator.SetTrigger(HKFEJFNDNHB);
		characterRole.JIAGOAIIOPK(HKFEJFNDNHB);
	}

	public void PAGEJLGANJH(uint JDIOPLGDMBD)
	{
		if (JADLLKKMKGO.TryGetValue(JDIOPLGDMBD, out var value))
		{
			GEFMNLLNHLD.Add(JDIOPLGDMBD);
			value.BPHECINOEEH();
		}
	}

	protected void KFICFPHAHJH()
	{
		if (curSpeed < normalSpeed)
		{
			curSpeed += acceleration * Time.deltaTime;
			curSpeed = Mathf.Min(curSpeed, normalSpeed);
		}
		else
		{
			curSpeed -= deceleration * Time.deltaTime;
			curSpeed = Mathf.Max(curSpeed, normalSpeed);
		}
	}

	public void OLIFPPDKIFD(GameObject PICGOBFKOHL)
	{
		PICGOBFKOHL.transform.SetParent(transform);
		PICGOBFKOHL.transform.MDCAEBBOIKK();
		if (LKPKEOCIFAI.EHHLMFOMGHO.MBNFENLEKMJ.Count >= 3)
		{
			PICGOBFKOHL.transform.localPosition = new Vector3((float)LKPKEOCIFAI.EHHLMFOMGHO.MBNFENLEKMJ[0], (float)LKPKEOCIFAI.EHHLMFOMGHO.MBNFENLEKMJ[1], (float)LKPKEOCIFAI.EHHLMFOMGHO.MBNFENLEKMJ[2]);
		}
		PICGOBFKOHL.transform.localScale = Vector3.one * (float)LKPKEOCIFAI.EHHLMFOMGHO.GEAFJICEDIF;
		aircraft = PICGOBFKOHL.AddComponent<Aircraft>();
	}

	protected void FAGHHFMMNLH()
	{
		characterRole?.LPGHBBNLIFA(this);
		name = "";
		maxHp = 0u;
		curHp = 0u;
		curTurnAngle = 0f;
		lastPos = Vector3.zero;
		isDie = false;
		dieBeginTime = 0f;
		isParalyze = false;
		JADLLKKMKGO.Clear();
		GEFMNLLNHLD.Clear();
		lastHitEffectTime = 0f;
	}

	private void Update()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Pause)
		{
			if (isDie)
			{
				HDOGLJFOJCP();
			}
			else
			{
				LKOLLIOIEBI();
			}
			lastPos = transform.position;
		}
	}

	protected virtual void HDOGLJFOJCP()
	{
	}

	protected virtual void AMAIOGNBIPI()
	{
	}

	public void GENJAPLEAPK()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(animator.runtimeAnimatorController);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(characterRole.animator.runtimeAnimatorController);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(characterRole.gameObject);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
		if (aircraft != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(aircraft.animator.runtimeAnimatorController);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(aircraft.gameObject);
		}
	}

	public virtual uint BEOJMBBFPAO(Character NDAJIJLLPDN, uint LOKMLJIFKIO)
	{
		if (isDie)
		{
			return 0u;
		}
		if (curHp > LOKMLJIFKIO)
		{
			curHp -= LOKMLJIFKIO;
		}
		else
		{
			curHp = 0u;
			ICNEAHCIBDP();
		}
		LoggerHelper.Info($"{name}受到{LOKMLJIFKIO}点伤害，剩余血量：{curHp}");
		return LOKMLJIFKIO;
	}

	protected void EHKBALHNPNC()
	{
		Vector3 normalized = (transform.position - lastPos).normalized;
		Vector3 size = this.collider.bounds.size;
		if (this is Player { isCrashing: not false } player)
		{
			size.x *= player.gunData.LDGDOBNANCI();
		}
		Vector3 vector = transform.InverseTransformPoint(this.collider.bounds.center);
		Quaternion rotation = transform.rotation;
		Collider[] array = Physics.OverlapBox(lastPos + vector, size * 0.5f, rotation, LayerMask.GetMask("Hit", "Enemy", "DarkItem", "Friend"));
		foreach (Collider collider in array)
		{
			if (characterType == PKANHJAGAIG.Player)
			{
				if (collider.gameObject.layer != LayerMask.NameToLayer("Hit"))
				{
					continue;
				}
				MotorcycleObstacle motorcycleObstacle = collider.gameObject.GetComponent<MotorcycleObstacle>();
				if (motorcycleObstacle == null)
				{
					motorcycleObstacle = collider.gameObject.GetComponentInParent<MotorcycleObstacle>();
				}
				if (motorcycleObstacle != null)
				{
					MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.KNJPDKOFMHG(motorcycleObstacle);
					motorcycleObstacle.COPEGKCKADK(normalized, curSpeed);
					if (!motorcycleObstacle.alPlayAudio)
					{
						motorcycleObstacle.alPlayAudio = true;
						CGBMGEDJEOK.HOJGFFBKCPA(1020624);
					}
				}
			}
			else
			{
				if (characterType != PKANHJAGAIG.Enemy)
				{
					continue;
				}
				if (collider.gameObject.layer == LayerMask.NameToLayer("Hit"))
				{
					MotorcycleObstacle motorcycleObstacle2 = collider.gameObject.GetComponent<MotorcycleObstacle>();
					if (motorcycleObstacle2 == null)
					{
						motorcycleObstacle2 = collider.gameObject.GetComponentInParent<MotorcycleObstacle>();
					}
					if (motorcycleObstacle2 != null)
					{
						motorcycleObstacle2.COPEGKCKADK(normalized, curSpeed);
					}
				}
				if (collider.gameObject.layer != LayerMask.NameToLayer("Enemy") && collider.gameObject.layer != LayerMask.NameToLayer("Friend"))
				{
					continue;
				}
				Character component = collider.GetComponent<Character>();
				if (component is Player player2)
				{
					player2.LCLPMFJFMPE((Enemy)this);
				}
				if (component != this)
				{
					Vector3 position = transform.position;
					float num = 0f;
					num = ((!(component.transform.position.x > position.x)) ? (component.transform.position.x + collider.bounds.size.x / 2f + this.collider.bounds.size.x / 2f) : (component.transform.position.x - collider.bounds.size.x / 2f - this.collider.bounds.size.x / 2f));
					if (num - transform.position.x > 0f)
					{
						position.x += Mathf.Min(0.1f, num - transform.position.x);
					}
					else
					{
						position.x += Mathf.Max(-0.1f, num - transform.position.x);
					}
					Vector3 position2 = transform.position;
					position2.x = 0f;
					position2.y = 1f;
					bool flag = Physics.Raycast(position2, Vector3.left, out var hitInfo, 999f, LayerMask.GetMask("Environment"));
					bool flag2 = Physics.Raycast(position2, Vector3.right, out var hitInfo2, 999f, LayerMask.GetMask("Environment"));
					if (flag && position.x < hitInfo.point.x + size.x / 2f)
					{
						position.x = hitInfo.point.x + size.x / 2f;
					}
					if (flag2 && position.x > hitInfo2.point.x - size.x / 2f)
					{
						position.x = hitInfo2.point.x - size.x / 2f;
					}
					transform.position = position;
				}
			}
		}
	}

	protected virtual void LKOLLIOIEBI()
	{
		if (GEFMNLLNHLD.Count > 0)
		{
			foreach (uint item in GEFMNLLNHLD)
			{
				JADLLKKMKGO.Remove(item);
			}
			GEFMNLLNHLD.Clear();
		}
		foreach (KeyValuePair<uint, IJEDOJPGJBD> item2 in JADLLKKMKGO)
		{
			item2.Value.Update();
		}
	}

	public IJEDOJPGJBD AMLNMHGGPGJ(uint JDIOPLGDMBD)
	{
		/*Error: Read out of bounds.*/;
	}

	public void FOJDJFJAJGA(float DHGMFPJDFNG)
	{
		animator.SetFloat("TurnAngle", DHGMFPJDFNG);
	}

	protected virtual void ICNEAHCIBDP()
	{
		isDie = true;
		dieBeginTime = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		foreach (KeyValuePair<uint, IJEDOJPGJBD> item in JADLLKKMKGO)
		{
			item.Value.BPHECINOEEH();
		}
		JADLLKKMKGO.Clear();
	}

	protected void CNGPEIFOHOD()
	{
		Vector3 vector = Quaternion.Euler(0f, curTurnAngle, 0f) * transform.forward;
		Vector3 position = lastPos + vector * curSpeed * Time.deltaTime;
		bool flag = false;
		bool flag2 = false;
		Vector3 position2 = transform.position;
		position2.x = 0f;
		position2.y = 1f;
		position2.z += collider.bounds.size.z / 2f;
		bool flag3 = Physics.Raycast(position2, Vector3.left, out var hitInfo, 999f, LayerMask.GetMask("Environment"));
		bool flag4 = Physics.Raycast(position2, Vector3.right, out var hitInfo2, 999f, LayerMask.GetMask("Environment"));
		Vector3 size = collider.bounds.size;
		if (flag3 && position.x < hitInfo.point.x + size.x / 2f)
		{
			flag = true;
			position.x = hitInfo.point.x + size.x / 2f;
		}
		if (flag4 && position.x > hitInfo2.point.x - size.x / 2f)
		{
			flag = true;
			position.x = hitInfo2.point.x - size.x / 2f;
			flag2 = true;
		}
		if (flag)
		{
			if (this is Player player && characterBindInfo != null)
			{
				(flag2 ? characterBindInfo.JODIJKILJOC : characterBindInfo.BCIANJKCDLF)?.LEEGGLBECPL(0.1f);
				uint num = LKPKEOCIFAI.EHHLMFOMGHO.FMPPHIAAKDJ;
				player.CPKJKJHHAFF(num);
			}
			else if (this is Enemy enemy)
			{
				enemy.IECMAIFBBKO();
				if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.leftEnemyAdsorb == enemy)
				{
					MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.leftEnemyAdsorb = null;
				}
				if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.rightEnemyAdsorb == enemy)
				{
					MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.rightEnemyAdsorb = null;
				}
			}
		}
		transform.position = position;
	}
}
