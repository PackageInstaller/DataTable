using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleTrapBullet : MonoBehaviour
{
	private MotorcycleTrapPoint HMNBDNIOCKG;

	private PDMIFAEHPKD JHBAMGBFAEJ;

	public void LPGHBBNLIFA(Vector3 MNINGHEOHOK, MotorcycleTrapPoint HMNBDNIOCKG)
	{
		this.HMNBDNIOCKG = HMNBDNIOCKG;
		JHBAMGBFAEJ = HMNBDNIOCKG.trapData;
		transform.position = MNINGHEOHOK;
	}

	private void MLMCLCIFFBP()
	{
		Singleton<DPONOAHHMCK>.Instance.HMBGHDNENOH(this);
	}

	private void PINCLEFNGPK()
	{
		EffectFx effectFx = Singleton<DPONOAHHMCK>.Instance.IFNOGMCLLNE(JHBAMGBFAEJ.FGHCJECFDIB);
		effectFx.transform.position = HMNBDNIOCKG.transform.position;
		effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
	}

	public MotorcycleTrapBullet()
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

	private void Update()
	{
		if (HMNBDNIOCKG == null || JHBAMGBFAEJ == null)
		{
			MLMCLCIFFBP();
		}
		else
		{
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState == BFDJKEOOMLC.Pause)
			{
				return;
			}
			transform.position = Vector3.MoveTowards(transform.position, HMNBDNIOCKG.transform.position, (float)JHBAMGBFAEJ.AECEECKHPLE * Time.deltaTime);
			transform.LookAt(HMNBDNIOCKG.transform);
			if (Vector3.Distance(transform.position, HMNBDNIOCKG.transform.position) <= 0.1f)
			{
				Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
				if (Vector3.Distance(player.transform.position, HMNBDNIOCKG.transform.position) <= (float)JHBAMGBFAEJ.CJFCGMINAJH)
				{
					player.CPKJKJHHAFF(JHBAMGBFAEJ.KAMKEEKOFNL);
				}
				HMNBDNIOCKG.GJLOKMHCKKP(ECACABAAFDJ: false);
				PINCLEFNGPK();
				MLMCLCIFFBP();
			}
		}
	}
}
