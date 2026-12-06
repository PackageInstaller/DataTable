using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using MiniGames.TpsShoot;
using UnityEngine;

public class NPCAIJMKFKF
{
	private float LNIFGPMCEGG;

	private float CKEAMJHMMAD;

	private bool BBDDPFJNNBD;

	private Dictionary<ADMJFBJEAGF, List<Enemy>> AHIDAFKJEDL = new Dictionary<ADMJFBJEAGF, List<Enemy>>();

	private List<Enemy> LJJKOAKCEEB = new List<Enemy>();

	public Dictionary<Enemy, List<Collider>> KKFKHLBHKOL = new Dictionary<Enemy, List<Collider>>();

	private int PNMKPCKPNBM;

	public int HKGBCBIHPFL;

	private bool KPALGLHJBBE;

	private uint PGNJANCNJMJ;

	private float GPLIKGONKJD;

	private uint HMGIMOJOKHA;

	private Player FOKCCMBPPMC
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEB*/;
		}
	}

	public void MHEEICBDOEE()
	{
		foreach (KeyValuePair<ADMJFBJEAGF, List<Enemy>> item in AHIDAFKJEDL)
		{
			foreach (Enemy item2 in item.Value)
			{
				item2.FKBEHNIDJED();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.gameObject);
			}
		}
		AHIDAFKJEDL.Clear();
		LJJKOAKCEEB.Clear();
	}

	public List<Enemy> PBJKKAAOABA()
	{
		List<Enemy> list = new List<Enemy>();
		foreach (List<Enemy> value in AHIDAFKJEDL.Values)
		{
			list.AddRange(value);
		}
		return list;
	}

	public void EDCBACEEMBB(uint MHNEDBJJAJC, uint AOGGJCLADJL)
	{
		(CONIHPBDBDB(MHNEDBJJAJC) as SummonedEnemy).BGEINBLHMLI(AOGGJCLADJL);
	}

	private void ADNLFHOOJIM()
	{
		NHELLOFIBCL nHELLOFIBCL = GNDGIDIBGBF();
		if (nHELLOFIBCL != null)
		{
			CONIHPBDBDB(nHELLOFIBCL.IHCHOJFOAAJ);
		}
	}

	private NHELLOFIBCL GNDGIDIBGBF()
	{
		RepeatedField<uint> repeatedField = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.HHMNMMHHNJI;
		if (repeatedField.Count <= 0)
		{
			return null;
		}
		uint num = repeatedField[Random.Range(0, repeatedField.Count)];
		return LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(num);
	}

	public void PAHFECDCDHK(Enemy LMCLLHKLKJH, bool BFDCGGKLEGM = false)
	{
		LJJKOAKCEEB.Add(LMCLLHKLKJH);
		if (LMCLLHKLKJH.enemyType == ADMJFBJEAGF.Normal && LMCLLHKLKJH.waveIndex == MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.waveIndex)
		{
			PNMKPCKPNBM++;
		}
		if (LMCLLHKLKJH.enemyType != ADMJFBJEAGF.Buff && !BFDCGGKLEGM)
		{
			HKGBCBIHPFL++;
		}
		if (LMCLLHKLKJH.isWaveEliteEnemy && LMCLLHKLKJH.waveIndex == MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.waveIndex)
		{
			KPALGLHJBBE = true;
		}
	}

	public List<Enemy> EAKAAHHILCO(ADMJFBJEAGF NNMDCBMDMAA)
	{
		if (AHIDAFKJEDL.ContainsKey(NNMDCBMDMAA))
		{
			return AHIDAFKJEDL.get_Item(NNMDCBMDMAA);
		}
		return null;
	}

	public bool OJAJBEDDEEH()
	{
		int num = 0;
		if (AHIDAFKJEDL.ContainsKey(ADMJFBJEAGF.Normal))
		{
			foreach (Enemy item in AHIDAFKJEDL.get_Item(ADMJFBJEAGF.Normal))
			{
				if (!item.isWaveEliteEnemy)
				{
					num++;
				}
			}
		}
		return num >= MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.CEAJJODLBHJ;
	}

	public int CBKCKHOINNF()
	{
		return Mathf.Max((int)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.OPDKCLAGBJJ - PNMKPCKPNBM, 0);
	}

	public int EBBLLJHOLJG(params ADMJFBJEAGF[] PPLKNHPDPPC)
	{
		int num = 0;
		foreach (ADMJFBJEAGF nNMDCBMDMAA in PPLKNHPDPPC)
		{
			List<Enemy> list = EAKAAHHILCO(nNMDCBMDMAA);
			if (list != null)
			{
				num += list.Count;
			}
		}
		return num;
	}

	public void COPDHIACDBJ(float NALKALKAPFE)
	{
		foreach (Enemy item in LJJKOAKCEEB)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IGBGOMIIAGD(item);
			if (AHIDAFKJEDL.ContainsKey(item.enemyType))
			{
				AHIDAFKJEDL.get_Item(item.enemyType).Remove(item);
			}
			if (KKFKHLBHKOL.ContainsKey(item))
			{
				KKFKHLBHKOL.Remove(item);
			}
		}
		LJJKOAKCEEB.Clear();
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState != PDHODOACMJP.Playing || FOKCCMBPPMC == null)
		{
			return;
		}
		if (!OJAJBEDDEEH() && !BBDDPFJNNBD && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - LNIFGPMCEGG >= (float)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.KJBEAKADLPP)
		{
			LNIFGPMCEGG = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			HAJKMGHGHAP();
		}
		if (!MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.ABAEAPPEPOK() && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - GPLIKGONKJD >= (float)PGNJANCNJMJ)
		{
			GPLIKGONKJD = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			PIIOLDHIKMN();
		}
		if (BBDDPFJNNBD && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - CKEAMJHMMAD >= (float)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.DJDIEELCCBG)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.OIHBACHDFDB();
		}
		if (PNMKPCKPNBM >= MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.OPDKCLAGBJJ && !BBDDPFJNNBD)
		{
			Enemy enemy = CONIHPBDBDB(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.DCLBCEMNHKI);
			if (enemy != null)
			{
				enemy.isWaveEliteEnemy = true;
				BBDDPFJNNBD = true;
				CKEAMJHMMAD = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			}
		}
		if (KPALGLHJBBE && EBBLLJHOLJG(ADMJFBJEAGF.Normal, ADMJFBJEAGF.Boss) == 0)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LNHIPODDPND();
		}
		foreach (List<Enemy> value in AHIDAFKJEDL.Values)
		{
			foreach (Enemy item2 in value)
			{
				item2.COPDHIACDBJ(NALKALKAPFE);
			}
		}
	}

	private void HAJKMGHGHAP()
	{
		uint num = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.FFBGDDEKOBN;
		for (int i = 0; i < num; i++)
		{
			ADNLFHOOJIM();
		}
	}

	private void PIIOLDHIKMN()
	{
		HOKDPADIGIC dataById = LKPKEOCIFAI.LFLGLDGPMBL.GetDataById(4L);
		uint num = dataById.BJHIGAPDGBP[Random.Range(0, dataById.BJHIGAPDGBP.Count)];
		NHELLOFIBCL dataById2 = LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(num);
		CONIHPBDBDB(dataById2.IHCHOJFOAAJ);
	}

	public Enemy CONIHPBDBDB(uint MHNEDBJJAJC)
	{
		LoggerHelper.Info("CreatEnemy:" + MHNEDBJJAJC);
		Enemy enemy = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LGCGNBNGMAL(MHNEDBJJAJC);
		if (enemy == null)
		{
			LoggerHelper.Error("CreatEnemy:" + MHNEDBJJAJC + ",is null");
			return null;
		}
		HMGIMOJOKHA++;
		enemy.LPGHBBNLIFA(MHNEDBJJAJC, HMGIMOJOKHA);
		if (!AHIDAFKJEDL.ContainsKey(enemy.enemyType))
		{
			AHIDAFKJEDL.Add(enemy.enemyType, new List<Enemy>());
		}
		AHIDAFKJEDL.get_Item(enemy.enemyType).Add(enemy);
		KKFKHLBHKOL.set_Item(enemy, enemy.bindInfo.foibleRoot);
		return enemy;
	}

	public void LPGHBBNLIFA()
	{
		PGNJANCNJMJ = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.NBFPAKNNDHO;
		HKGBCBIHPFL = 0;
		LJJKOAKCEEB.Clear();
		AHIDAFKJEDL.Clear();
		HMGIMOJOKHA = 0u;
	}

	public void HEAHGBMBIPL()
	{
		foreach (List<Enemy> value in AHIDAFKJEDL.Values)
		{
			foreach (Enemy item in value)
			{
				item.HEAHGBMBIPL();
			}
		}
	}

	public void OLKDHOBIABH()
	{
		BBDDPFJNNBD = false;
		KPALGLHJBBE = false;
		LNIFGPMCEGG = 0f;
		CKEAMJHMMAD = 0f;
		GPLIKGONKJD = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		PNMKPCKPNBM = 0;
	}

	public void JNGEEGEOFCI()
	{
		foreach (List<Enemy> value in AHIDAFKJEDL.Values)
		{
			foreach (Enemy item in value)
			{
				item.JNGEEGEOFCI();
			}
		}
	}
}
