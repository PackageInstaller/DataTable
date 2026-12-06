using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class EnemyAttackItem : MonoBehaviour
{
	public Enemy enemy;

	private bool FJFNDBAELIK;

	private void Awake()
	{
		KBEBLHEANKM.CKHENGIOEJI(transform, DHEOCPONLHG.PPOMFPJJPFJ("DarkItem"));
	}

	private void POKLNEKAHIP()
	{
		if (!FJFNDBAELIK)
		{
			FJFNDBAELIK = true;
			EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(enemy.enemyData.CPGADMGNLJK);
			if (effectFx != null)
			{
				effectFx.transform.position = transform.position;
				effectFx.LEEGGLBECPL(1f);
			}
			Singleton<DPONOAHHMCK>.Instance.LMHDGDEFDIA(this);
			if (Mathf.Abs(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.transform.position.x - transform.position.x) < (float)enemy.enemyData.ELAGOPOKOHL)
			{
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.BNJCLEKCEOB(this);
			}
		}
	}

	private void Update()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.transform.position.z >= transform.position.z)
		{
			POKLNEKAHIP();
		}
	}

	public void LPGHBBNLIFA(Enemy LMCLLHKLKJH)
	{
		enemy = LMCLLHKLKJH;
		FJFNDBAELIK = false;
	}

	public EnemyAttackItem()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
