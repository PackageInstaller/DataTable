using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

public class FDAABEJDECJ : JJJJBAOLEJH
{
	public override void EPMHCKALLEN(MonsterBaseNew IGHOKCLHMJE)
	{
		GameObject gameObject = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().NPOBPNMFFBB.gameObject;
		Vector3 vector = new Vector3(gameObject.transform.position.x - IGHOKCLHMJE.transform.position.x, gameObject.transform.position.y - IGHOKCLHMJE.transform.position.y, 0f);
		if (KKIJNHJOADO == 0f)
		{
			GBKHJPLILON monsterActor = IGHOKCLHMJE.monsterActor;
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().EBPMHBJMAOB(monsterActor, vector, JNJPLOALDLK.Monster_Bullet, BPNNLCHMIKG.Friend);
			KKIJNHJOADO = DJDIEELCCBG;
		}
	}

	public override void EPMHCKALLEN(MonsterBase IGHOKCLHMJE)
	{
		PlayerComponents playerComponents = SingleTon<PlayerComponents>.IMEHFOJFKKB;
		Vector3 vector = new Vector3(playerComponents.transform.position.x - IGHOKCLHMJE.transform.position.x, playerComponents.transform.position.y - IGHOKCLHMJE.transform.position.y, 0f);
		if (KKIJNHJOADO == 0f)
		{
			Vector3 vector2 = Vector3.Cross(IGHOKCLHMJE.transform.right, vector);
			float num = Vector3.Angle(IGHOKCLHMJE.transform.right, vector);
			if (vector2.z < 0f)
			{
				num = 360f - num;
			}
			Quaternion lLKOLAIIBDB = Quaternion.AngleAxis(num, Vector3.forward) * IGHOKCLHMJE.transform.rotation;
			BulletMonster component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG(GMMGCJNJEAI.BulletEnemy, IGHOKCLHMJE.transform.position, lLKOLAIIBDB).gameObject.GetComponent<BulletMonster>();
			component.speed = BOJGHFMAGEF;
			component.damage = LOKMLJIFKIO;
			KKIJNHJOADO = DJDIEELCCBG;
		}
	}

	public FDAABEJDECJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}
}
