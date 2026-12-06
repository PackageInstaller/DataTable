using CommonFrameWork;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class Missile : MonoBehaviour
{
	public Character attacker;

	public Character targetCharacter;

	public Defense targetDefense;

	public int hp;

	public int damage;

	public string boomFxPath;

	private bool LMKNHPGHJEJ;

	public Vector3 startPosition;

	public Vector3 endPosition;

	public float speed = 3f;

	public float height = 5f;

	private float IAOHGCAEDNA;

	private float BKAHDCCPEHL;

	private Vector3 DEBJFHPPMBI;

	private float KNIBBAOKNND;

	public void LPGHBBNLIFA(Character NDAJIJLLPDN, Transform FKDHHJFOCKO, Character JPPNLLAHIOL, Defense PGCBOKEFFJO, int DFEOLOMNKLF, int LOKMLJIFKIO, float DBHNKDELLEC, string DBHMGHHLNHI, bool LMKNHPGHJEJ)
	{
		attacker = NDAJIJLLPDN;
		targetCharacter = JPPNLLAHIOL;
		targetDefense = PGCBOKEFFJO;
		damage = LOKMLJIFKIO;
		hp = DFEOLOMNKLF;
		boomFxPath = DBHMGHHLNHI;
		this.LMKNHPGHJEJ = LMKNHPGHJEJ;
		startPosition = FKDHHJFOCKO.position;
		if (JPPNLLAHIOL != null)
		{
			endPosition = (MonoSingleton<ScencePoint>.IMEHFOJFKKB.FKLCDNHKDDA() ?? JPPNLLAHIOL.transform).position;
		}
		else if (PGCBOKEFFJO != null)
		{
			endPosition = PGCBOKEFFJO.AKAFGKCGJBK().transform.position;
		}
		DEBJFHPPMBI = (startPosition + endPosition) / 2f + Vector3.up * height;
		DEBJFHPPMBI += Vector3.Cross(endPosition - startPosition, Vector3.up).normalized * DBHNKDELLEC;
		BKAHDCCPEHL = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		float num = Vector3.Distance(startPosition, endPosition);
		IAOHGCAEDNA = num / speed;
		KNIBBAOKNND = 0f;
		transform.position = startPosition;
	}

	public void BEOJMBBFPAO(int LOKMLJIFKIO)
	{
		hp -= LOKMLJIFKIO;
		if (hp <= 0)
		{
			hp = 0;
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.OPGGKOBCOFD(this);
			EffectFx effectFx = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IFNOGMCLLNE(boomFxPath);
			effectFx.transform.position = transform.position;
			effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
			effectFx.LEEGGLBECPL(2f);
		}
	}

	private void Update()
	{
		float num = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - BKAHDCCPEHL;
		num += KNIBBAOKNND;
		if (num < IAOHGCAEDNA)
		{
			float num2 = num / IAOHGCAEDNA;
			if (num < IAOHGCAEDNA * 0.5f)
			{
				float num3 = 10f;
				KNIBBAOKNND += Mathf.Lerp(num3 * Time.deltaTime, 0f, num2) * MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemyTimeScale;
			}
			Vector3 position = Vector3.Lerp(Vector3.Lerp(startPosition, DEBJFHPPMBI, num2), Vector3.Lerp(DEBJFHPPMBI, endPosition, num2), num2);
			transform.position = position;
			Vector3 vector = 2f * (1f - num2) * (DEBJFHPPMBI - startPosition) + 2f * num2 * (endPosition - DEBJFHPPMBI);
			transform.rotation = Quaternion.LookRotation(vector.normalized, Vector3.up);
			return;
		}
		transform.position = endPosition;
		EffectFx effectFx = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IFNOGMCLLNE(boomFxPath);
		effectFx.transform.position = transform.position;
		effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
		effectFx.LEEGGLBECPL(2f);
		if (targetCharacter != null)
		{
			bool flag = true;
			if (targetCharacter.characterType == NCKABGIEEJD.Player && !LMKNHPGHJEJ)
			{
				Player player = targetCharacter as Player;
				if (player != null && player.playerState == FDIMOPHBINN.InBunker)
				{
					flag = false;
				}
			}
			if (!flag)
			{
			}
		}
		else
		{
			_ = targetDefense != null;
		}
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.OPGGKOBCOFD(this);
	}

	private void Awake()
	{
		KBEBLHEANKM.CKHENGIOEJI(transform, DHEOCPONLHG.PPOMFPJJPFJ("Summon"));
	}
}
