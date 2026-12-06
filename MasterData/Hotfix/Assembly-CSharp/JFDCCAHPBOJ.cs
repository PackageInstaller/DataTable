using FireLineOut.Logic;
using UnityEngine;

public class JFDCCAHPBOJ : JJJJBAOLEJH
{
	public JFDCCAHPBOJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public override void EPMHCKALLEN(MonsterBase IGHOKCLHMJE)
	{
		_ = IGHOKCLHMJE.transform.right;
		for (int i = 0; i < LOKMLJIFKIO; i++)
		{
			Vector3 position = IGHOKCLHMJE.transform.position;
			position.x += Random.Range(-2, 2);
			position.y += Random.Range(-2, 2);
			position.z = 0f;
			MonsterBase component = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG((GMMGCJNJEAI)CBJMBGJMGIC, position, Quaternion.identity).gameObject.GetComponent<MonsterBase>();
			if (component.rigidbody == null)
			{
				component.rigidbody = component.GetComponent<Rigidbody>();
			}
			component.rigidbody.velocity = new Vector2(Mathf.Cos(FOAFELJDNIJ + (float)i * BOJGHFMAGEF), Mathf.Sin(FOAFELJDNIJ + (float)i * BOJGHFMAGEF)).normalized * FMDDONDECMJ;
		}
		KKIJNHJOADO = DJDIEELCCBG;
	}

	public override void EPMHCKALLEN(MonsterBaseNew IGHOKCLHMJE)
	{
	}
}
