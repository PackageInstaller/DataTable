using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using MiniGames.Motorcycle;
using UnityEngine;

public class KBCMGMGMCFG
{
	private Player FOKCCMBPPMC;

	private List<Enemy> AHIDAFKJEDL = new List<Enemy>();

	public List<Enemy> EAKAAHHILCO()
	{
		return AHIDAFKJEDL;
	}

	public void DMEINLEGHAG(float EKANEBPKGMP)
	{
		foreach (Enemy item in AHIDAFKJEDL)
		{
			Vector3 position = item.transform.position;
			position.z -= EKANEBPKGMP;
			item.transform.position = position;
		}
	}

	public void PAHFECDCDHK(Enemy LMCLLHKLKJH)
	{
		AHIDAFKJEDL.Remove(LMCLLHKLKJH);
	}

	public void MHEEICBDOEE()
	{
		foreach (Enemy item in AHIDAFKJEDL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.gameObject);
		}
		AHIDAFKJEDL.Clear();
	}

	public Enemy CONIHPBDBDB(uint MHNEDBJJAJC, Vector3 HIBJHKBGELE)
	{
		LoggerHelper.Info("CreatEnemy:" + MHNEDBJJAJC);
		Enemy enemy = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.LGCGNBNGMAL(MHNEDBJJAJC, HIBJHKBGELE);
		enemy.LPGHBBNLIFA(MHNEDBJJAJC, HIBJHKBGELE);
		enemy.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (enemy == null)
		{
			LoggerHelper.Error("CreatEnemy:" + MHNEDBJJAJC + ",is null");
			return null;
		}
		AHIDAFKJEDL.Add(enemy);
		return enemy;
	}

	public void Update()
	{
	}

	public void LPGHBBNLIFA()
	{
		FOKCCMBPPMC = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.player;
	}
}
