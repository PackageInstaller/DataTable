using System.Collections.Generic;
using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;

public class LPDBNHAGLGO
{
	public Aircraft FNOLDBDNOAB;

	public Transform CMJLLOFCNOM;

	private float JHNBGDIDLBE;

	public void Update()
	{
		if (!(FNOLDBDNOAB == null) && !(CMJLLOFCNOM == null))
		{
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - JHNBGDIDLBE >= 1f)
			{
				JHNBGDIDLBE = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			}
			JFKPIMHPEOM();
		}
	}

	public void FHNOPIJEJMA()
	{
		if (FNOLDBDNOAB.chargeNum != 0)
		{
			Enemy enemy = ABKPOCKOIPH(out var _);
			MotorcycleObstacle motorcycleObstacle = OPFLIMLHCOI(out var _);
			if (enemy != null)
			{
				FNOLDBDNOAB.DEHLIAHLCNB();
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.LJNFNOJDBAO(this, enemy);
			}
			else if (motorcycleObstacle != null)
			{
				FNOLDBDNOAB.DEHLIAHLCNB();
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.LJNFNOJDBAO(this, motorcycleObstacle);
			}
		}
	}

	private Enemy ABKPOCKOIPH(out float IDDELLLEMNI)
	{
		IDDELLLEMNI = float.MaxValue;
		List<Enemy> list = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.enemySpawner.EAKAAHHILCO();
		Player player = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
		if (list == null || list.Count == 0)
		{
			return null;
		}
		Enemy result = null;
		foreach (Enemy item in list)
		{
			if (!item.isDie && !(item == player.leftEnemyAdsorb) && !(item == player.rightEnemyAdsorb))
			{
				float num = item.transform.position.z - FNOLDBDNOAB.transform.position.z;
				if (num > 0f && num <= (float)LKPKEOCIFAI.EHHLMFOMGHO.EAODDBAAIII && !(Mathf.Abs(item.transform.position.x - FNOLDBDNOAB.transform.position.x) > FNOLDBDNOAB.autoAimRange * 0.5f) && num < IDDELLLEMNI)
				{
					IDDELLLEMNI = num;
					result = item;
				}
			}
		}
		return result;
	}

	public LPDBNHAGLGO()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LPGHBBNLIFA(Aircraft FNOLDBDNOAB, Transform CMJLLOFCNOM)
	{
		this.FNOLDBDNOAB = FNOLDBDNOAB;
		this.CMJLLOFCNOM = CMJLLOFCNOM;
		JHNBGDIDLBE = 0f;
	}

	private MotorcycleObstacle OPFLIMLHCOI(out float IDDELLLEMNI)
	{
		IDDELLLEMNI = float.MaxValue;
		HashSet<MotorcycleObstacle> eKIPEMHHHAL = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.EKIPEMHHHAL;
		if (eKIPEMHHHAL == null || eKIPEMHHHAL.Count == 0)
		{
			return null;
		}
		MotorcycleObstacle result = null;
		foreach (MotorcycleObstacle item in eKIPEMHHHAL)
		{
			if (item.JMPMDLNJKKJ())
			{
				float num = item.transform.position.z - FNOLDBDNOAB.transform.position.z;
				if (num > 0f && num <= (float)LKPKEOCIFAI.EHHLMFOMGHO.EAODDBAAIII && !(Mathf.Abs(item.transform.position.x - FNOLDBDNOAB.transform.position.x) > FNOLDBDNOAB.autoAimRange * 0.5f) && num < IDDELLLEMNI)
				{
					IDDELLLEMNI = num;
					result = item;
				}
			}
		}
		return result;
	}

	public uint CLFBLOMMAJI()
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.isPlayerMaxAtk)
		{
			return 99999999u;
		}
		return FNOLDBDNOAB.aircraftConfig.BEFDEPPMGBK;
	}

	public void JFKPIMHPEOM()
	{
		Enemy enemy = ABKPOCKOIPH(out var _);
		MotorcycleObstacle motorcycleObstacle = OPFLIMLHCOI(out var _);
		if (FNOLDBDNOAB.chargeNum == 0 || (enemy == null && motorcycleObstacle == null))
		{
			FNOLDBDNOAB.CJDDOOCIJKL();
		}
		else if (enemy != null)
		{
			FNOLDBDNOAB.transform.LookAt(enemy.characterBindInfo.AKAFGKCGJBK());
			FNOLDBDNOAB.DJAMIIDEKOO(enemy);
		}
		else if (motorcycleObstacle != null)
		{
			FNOLDBDNOAB.transform.LookAt(motorcycleObstacle.transform);
			FNOLDBDNOAB.DJAMIIDEKOO(motorcycleObstacle);
		}
	}
}
