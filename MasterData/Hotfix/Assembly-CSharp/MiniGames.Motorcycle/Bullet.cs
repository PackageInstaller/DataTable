using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class Bullet : MonoBehaviour
{
	public uint damage;

	public float speed = 130f;

	private LPDBNHAGLGO PKBFIFNIPDL;

	private Character JPPNLLAHIOL;

	private MotorcycleObstacle OHIJEKBNFEO;

	private bool DEACOBIPNCE;

	private void KBBHKGLEGPN()
	{
		if (!(JPPNLLAHIOL == null) && (!(JPPNLLAHIOL.lastHitEffectTime > 0f) || !(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - JPPNLLAHIOL.lastHitEffectTime < (float)LKPKEOCIFAI.EHHLMFOMGHO.GFJGMBNPMDA * 0.001f)))
		{
			JPPNLLAHIOL.lastHitEffectTime = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(PKBFIFNIPDL.FNOLDBDNOAB.aircraftConfig.AGFNMDBNJAH);
			if (effectFx != null)
			{
				effectFx.transform.SetParent(JPPNLLAHIOL.characterBindInfo.AKAFGKCGJBK());
				effectFx.transform.MDCAEBBOIKK();
				effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
				effectFx.LEEGGLBECPL(0.5f);
			}
		}
	}

	private void FNIOBCPAIHK()
	{
		if (!(OHIJEKBNFEO == null) && (!(OHIJEKBNFEO.lastHitEffectTime > 0f) || !(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - OHIJEKBNFEO.lastHitEffectTime < (float)LKPKEOCIFAI.EHHLMFOMGHO.GFJGMBNPMDA * 0.001f)))
		{
			OHIJEKBNFEO.lastHitEffectTime = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(PKBFIFNIPDL.FNOLDBDNOAB.aircraftConfig.AGFNMDBNJAH);
			if (effectFx != null)
			{
				effectFx.transform.SetParent(OHIJEKBNFEO.transform);
				effectFx.transform.MDCAEBBOIKK();
				effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
				effectFx.LEEGGLBECPL(0.5f);
			}
		}
	}

	private void MLMCLCIFFBP()
	{
		Singleton<DPONOAHHMCK>.Instance.MLMCLCIFFBP(this);
	}

	public void LPGHBBNLIFA(LPDBNHAGLGO FGOBOFOCAMJ, MotorcycleObstacle OHIJEKBNFEO)
	{
		JPPNLLAHIOL = null;
		PKBFIFNIPDL = FGOBOFOCAMJ;
		this.OHIJEKBNFEO = OHIJEKBNFEO;
		damage = FGOBOFOCAMJ.CLFBLOMMAJI();
		transform.position = PKBFIFNIPDL.CMJLLOFCNOM.position;
		DEACOBIPNCE = false;
	}

	public void LPGHBBNLIFA(LPDBNHAGLGO FGOBOFOCAMJ, Character JPPNLLAHIOL)
	{
		OHIJEKBNFEO = null;
		PKBFIFNIPDL = FGOBOFOCAMJ;
		this.JPPNLLAHIOL = JPPNLLAHIOL;
		damage = FGOBOFOCAMJ.CLFBLOMMAJI();
		transform.position = PKBFIFNIPDL.CMJLLOFCNOM.position;
		DEACOBIPNCE = false;
	}

	private void Update()
	{
		if ((JPPNLLAHIOL == null && OHIJEKBNFEO == null) || DEACOBIPNCE)
		{
			MLMCLCIFFBP();
		}
		else
		{
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Pause)
			{
				return;
			}
			if (JPPNLLAHIOL != null)
			{
				Transform transform = JPPNLLAHIOL.characterBindInfo.AKAFGKCGJBK();
				base.transform.position = Vector3.MoveTowards(base.transform.position, transform.position, speed * Time.deltaTime);
				base.transform.LookAt(transform);
				if (Vector3.Distance(base.transform.position, transform.position) <= 0.1f)
				{
					JPPNLLAHIOL.BEOJMBBFPAO(PKBFIFNIPDL.FNOLDBDNOAB.character, damage);
					KBBHKGLEGPN();
					DEACOBIPNCE = true;
				}
			}
			else if (OHIJEKBNFEO != null)
			{
				base.transform.position = Vector3.MoveTowards(base.transform.position, OHIJEKBNFEO.transform.position, speed * Time.deltaTime);
				base.transform.LookAt(OHIJEKBNFEO.transform);
				if (Vector3.Distance(base.transform.position, OHIJEKBNFEO.transform.position) <= 0.1f)
				{
					OHIJEKBNFEO.BEOJMBBFPAO(PKBFIFNIPDL.FNOLDBDNOAB.character, damage);
					FNIOBCPAIHK();
					DEACOBIPNCE = true;
				}
			}
		}
	}

	private void Awake()
	{
		speed = LKPKEOCIFAI.EHHLMFOMGHO.OPLGEDKHLAJ;
	}
}
