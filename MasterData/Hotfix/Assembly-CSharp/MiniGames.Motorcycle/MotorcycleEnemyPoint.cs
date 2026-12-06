using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleEnemyPoint : MonoBehaviour
{
	public uint trackPointId;

	private KGCBLEMPGBI MDOEJKBIDLD;

	private bool MJDBJJHANMP;

	private void Update()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameState != BFDJKEOOMLC.Pause && MDOEJKBIDLD != null && !MJDBJJHANMP && MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player.transform.position.z >= transform.position.z)
		{
			MJDBJJHANMP = true;
			uint num = MDOEJKBIDLD.OEGCOMJLPNI;
			DFPNJIOCKCC dataById = LKPKEOCIFAI.NICLKEJEHMD.GetDataById(num);
			if (dataById != null)
			{
				Vector3 position = transform.position;
				position.z -= dataById.HKJOAMPINFL;
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.enemySpawner.CONIHPBDBDB(MDOEJKBIDLD.OEGCOMJLPNI, position);
			}
		}
	}

	public void LPGHBBNLIFA(uint LGFOKKOLHMC)
	{
		trackPointId = LGFOKKOLHMC;
		MDOEJKBIDLD = LKPKEOCIFAI.DKLDDJEIKEC.GetDataById(LGFOKKOLHMC);
	}

	public void Reset()
	{
		MJDBJJHANMP = false;
	}

	public MotorcycleEnemyPoint()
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
