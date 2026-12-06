using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleObstacle : MotorcycleObstacleBase
{
	private Collider KILFPECINGN;

	private Rigidbody BJGFAKLLEGD;

	public bool hasCrash;

	private float EEMDAFCPJLG;

	private uint AHHDLCGAEEC;

	private uint KOALGAPPHMK;

	private bool CFPANKBOIHK;

	public bool isObstacling;

	private bool KPBMICCMNIM;

	private float FNPNDABBCFF;

	public float lastHitEffectTime;

	public bool alPlayAudio;

	private Animator JODIKCJCEIP;

	public GameObject effectNode;

	public GameObject noeffectNode;

	public IPBLKOIOJKI obstacleConfig;

	private List<MotorcycleObstacle> JGDEAPJHJPF(float FMDDONDECMJ)
	{
		HashSet<MotorcycleObstacle> oHKHENECJIH = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.OHKHENECJIH;
		if (oHKHENECJIH == null || oHKHENECJIH.Count == 0)
		{
			return null;
		}
		List<MotorcycleObstacle> list = new List<MotorcycleObstacle>();
		foreach (MotorcycleObstacle item in oHKHENECJIH)
		{
			if (Vector3.Distance(transform.position, item.transform.position) <= FMDDONDECMJ)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public uint BEOJMBBFPAO(Character NDAJIJLLPDN, uint LOKMLJIFKIO)
	{
		if (obstacleConfig.MOMBAJODEDN != 1)
		{
			return 0u;
		}
		if (AHHDLCGAEEC > LOKMLJIFKIO)
		{
			AHHDLCGAEEC -= LOKMLJIFKIO;
		}
		else
		{
			AHHDLCGAEEC = 0u;
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(obstacleConfig.DCLNOPPLFDE);
			effectFx.transform.position = transform.position;
			effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
			effectFx.LEEGGLBECPL(2f);
			MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.ECBLAMOCEIE(0.1f, (float)LKPKEOCIFAI.EHHLMFOMGHO.HLNCMLDHHPB);
			List<MotorcycleObstacle> list = JGDEAPJHJPF(LKPKEOCIFAI.EHHLMFOMGHO.LPMPKGDDCPI);
			if (list != null)
			{
				foreach (MotorcycleObstacle item in list)
				{
					Vector3 normalized = (item.transform.position - transform.position).normalized;
					item.COPEGKCKADK(normalized, LKPKEOCIFAI.EHHLMFOMGHO.CNDNOEJEOEC);
				}
			}
		}
		LoggerHelper.Info($"{obstacleConfig.LOFOELMBDBM}障碍物受到{LOKMLJIFKIO}点伤害，剩余血量：{AHHDLCGAEEC}");
		return LOKMLJIFKIO;
	}

	public bool JMPMDLNJKKJ()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ < (int)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void LPGHBBNLIFA(uint LHEJKNAMILE, bool KPBMICCMNIM = false)
	{
		this.KPBMICCMNIM = KPBMICCMNIM;
		resourceId = LHEJKNAMILE;
		if (LHEJKNAMILE != 0)
		{
			obstacleConfig = LKPKEOCIFAI.BNCDHKMFDHN.GetDataById(LHEJKNAMILE);
			KOALGAPPHMK = obstacleConfig.DFEOLOMNKLF;
		}
		else
		{
			LoggerHelper.Error("障碍物 " + gameObject.name + " 的resourceId为空");
		}
		if ((bool)KILFPECINGN)
		{
			KILFPECINGN.isTrigger = !IKEDJEPLGLA();
		}
	}

	public void Reset()
	{
		hasCrash = false;
		EEMDAFCPJLG = 0f;
		BJGFAKLLEGD.velocity = Vector3.zero;
		BJGFAKLLEGD.angularVelocity = Vector3.zero;
		BJGFAKLLEGD.useGravity = false;
		BJGFAKLLEGD.constraints = RigidbodyConstraints.FreezeAll;
		AHHDLCGAEEC = KOALGAPPHMK;
		lastHitEffectTime = 0f;
		alPlayAudio = false;
		base.gameObject.SetActive(value: true);
		CFPANKBOIHK = false;
		FNPNDABBCFF = 0f;
		if (JODIKCJCEIP != null)
		{
			JODIKCJCEIP.enabled = true;
			JODIKCJCEIP.SetTrigger("Reset");
		}
		effectNode?.SetActive(value: false);
		GameObject gameObject = noeffectNode;
		if ((object)gameObject != null)
		{
			gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		isObstacling = true;
	}

	public void COPEGKCKADK(Vector3 MAFGBGEHLBJ, float GIMMLLNFIJM)
	{
		if (obstacleConfig == null || !isObstacling)
		{
			return;
		}
		hasCrash = true;
		if (IKEDJEPLGLA())
		{
			if (JODIKCJCEIP != null)
			{
				JODIKCJCEIP.enabled = false;
			}
			EEMDAFCPJLG = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			BJGFAKLLEGD.useGravity = true;
			BJGFAKLLEGD.constraints = RigidbodyConstraints.None;
			float num = GIMMLLNFIJM * (float)obstacleConfig.NMLBMHIMBDI;
			BJGFAKLLEGD.AddForce(MAFGBGEHLBJ * num, ForceMode.Impulse);
		}
	}

	public void KOGGFNGBBKL(Transform FEJNILNCPEL, float GIMMLLNFIJM)
	{
		if (obstacleConfig != null && IKEDJEPLGLA() && isObstacling)
		{
			LoggerHelper.Info("XXXXS打中障碍飞走 " + transform.parent.gameObject.name + "/" + gameObject.name);
			hasCrash = true;
			EEMDAFCPJLG = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			BJGFAKLLEGD.useGravity = true;
			BJGFAKLLEGD.constraints = RigidbodyConstraints.None;
			float num = GIMMLLNFIJM * (float)obstacleConfig.NMLBMHIMBDI;
			BJGFAKLLEGD.AddForce((transform.position - FEJNILNCPEL.position).normalized * num, ForceMode.Impulse);
		}
	}

	private void Update()
	{
		if (obstacleConfig == null)
		{
			return;
		}
		if (hasCrash && gameObject.activeSelf && IKEDJEPLGLA() && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - EEMDAFCPJLG >= (float)obstacleConfig.DHPJHEPAEGC * 0.001f)
		{
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (!CFPANKBOIHK && (double)Mathf.Abs(gameObject.transform.position.z - MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.transform.position.z) < obstacleConfig.PJGFCFFABGP)
		{
			LoggerHelper.Info("障碍物激活" + resourceId);
			CFPANKBOIHK = true;
			if (JODIKCJCEIP != null)
			{
				JODIKCJCEIP.SetTrigger("Act");
			}
			FNPNDABBCFF = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		}
		if (CFPANKBOIHK && obstacleConfig.MMPKIBMDAFH != 0)
		{
			float num = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - FNPNDABBCFF;
			float num2 = (float)obstacleConfig.MMPKIBMDAFH / 1000f;
			float num3 = (float)obstacleConfig.DJDIEELCCBG / 1000f;
			float num4 = num2 + num3;
			num -= Mathf.Floor(num / num4) * num4;
			if (isObstacling != num < num2)
			{
				isObstacling = num < num2;
				LoggerHelper.Info($"障碍物{resourceId}状态改变{isObstacling}");
				effectNode.KJKHOEOBEPE(isObstacling);
				noeffectNode.KJKHOEOBEPE(!isObstacling);
			}
		}
	}

	public bool IKEDJEPLGLA()
	{
		return obstacleConfig.OONPJKNBDIN != 2;
	}

	private void Awake()
	{
		gameObject.isStatic = false;
		KBEBLHEANKM.CKHENGIOEJI(transform, DHEOCPONLHG.PPOMFPJJPFJ("Hit"));
		JODIKCJCEIP = gameObject.GetComponent<Animator>();
		KILFPECINGN = gameObject.GetComponent<Collider>();
		if (KILFPECINGN == null)
		{
			LoggerHelper.Error("障碍物 " + gameObject.name + " 的collider为空");
			KILFPECINGN = gameObject.AddComponent<Collider>();
		}
		BJGFAKLLEGD = gameObject.GetComponent<Rigidbody>();
		if (BJGFAKLLEGD == null)
		{
			BJGFAKLLEGD = gameObject.AddComponent<Rigidbody>();
		}
		BJGFAKLLEGD.isKinematic = false;
	}
}
