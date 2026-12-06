using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class Enemy : Character
{
	public interface PKMHHLPGCCE
	{
		int EGGIKNAFNIG(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider BNJHBAFAOPD);
	}

	public uint enemyId;

	public uint guid;

	public int waveIndex;

	public ADMJFBJEAGF enemyType;

	public NHELLOFIBCL enemyData;

	public FPPAHJOPHFC enemyAiData;

	public bool isWaveEliteEnemy;

	public Transform bornPos;

	public Transform battlePos;

	private float PGLGLCNGIEM;

	private DJOBCCPEDMB ALMEEJIGPDO;

	private GameObject GPGCNGMLJLF;

	private float NEAFKLOKNDE;

	private Dictionary<Type, DIDHDFKLOEP> FKOEMHPFIIM = new Dictionary<Type, DIDHDFKLOEP>();

	public float lifeTime;

	public bool suicide;

	private float OAJLFLLMFJC
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEB*/;
		}
	}

	public T AEDFHHMOFEA<T>() where T : DIDHDFKLOEP
	{
		if (!FKOEMHPFIIM.ContainsKey(typeof(T)))
		{
			return null;
		}
		return (T)FKOEMHPFIIM.get_Item(typeof(T));
	}

	private HJNMFGNHLIJ FLCIKEDLEDE()
	{
		uint num = enemyData.DPDJMCJOHHP;
		DLIJPLBFCBP dataById = LKPKEOCIFAI.EEGLLEMEKHN.GetDataById(num);
		uint num2 = dataById.BJHIGAPDGBP[UnityEngine.Random.Range(0, dataById.BJHIGAPDGBP.Count)];
		return LKPKEOCIFAI.IONLGBOBMPB.GetDataById(num2);
	}

	public void IGGPAILHDAB(DEDEPKJMNDP ILCDDLDDHCM, object AAIHONDHEGA = null)
	{
		foreach (KeyValuePair<Type, DIDHDFKLOEP> item in FKOEMHPFIIM)
		{
			item.Value.MGNDPPLEBDM(ILCDDLDDHCM, AAIHONDHEGA);
		}
	}

	private List<Enemy> FCFMJEMFAON(float MDLJCPCEJCM, float DMDHHKAKIGL)
	{
		List<Enemy> list = new List<Enemy>();
		foreach (Enemy item in MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.PBJKKAAOABA())
		{
			if (item.enemyType != ADMJFBJEAGF.Buff)
			{
				float num = Mathf.Abs(item.transform.position.x - transform.position.x);
				float num2 = Mathf.Abs(item.transform.position.z - transform.position.z);
				if (num <= MDLJCPCEJCM && num2 <= DMDHHKAKIGL)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	protected override void AJDJGIBPJBJ()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(POIPEEKKLBO.OnEnemyCreat, null, this);
		LoggerHelper.Info("实体创建" + gameObject.name);
	}

	private void LNJFMLBCCLC(bool KCAIAIKAFIA)
	{
		if (KCAIAIKAFIA)
		{
			if (ALMEEJIGPDO == null)
			{
				ALMEEJIGPDO = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.PNOCNPHNOHE();
				ALMEEJIGPDO.KFPGBENBMNM(this);
			}
		}
		else if (ALMEEJIGPDO != null)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.MKHFNPJEGBG(ALMEEJIGPDO);
			ALMEEJIGPDO = null;
		}
	}

	public void CPBHBBBLMMM<T>() where T : DIDHDFKLOEP
	{
		if (!FKOEMHPFIIM.ContainsKey(typeof(T)))
		{
			T value = (T)Activator.CreateInstance(typeof(T));
			FKOEMHPFIIM.set_Item(typeof(T), (DIDHDFKLOEP)value);
		}
	}

	public void FKBEHNIDJED()
	{
		LoggerHelper.Info("实体释放" + gameObject.name);
		foreach (KeyValuePair<Type, DIDHDFKLOEP> item in FKOEMHPFIIM)
		{
			item.Value.PPDFDNHBAIB();
		}
		BFJKDBJJFIO();
	}

	public virtual void PGHFCCEOMKG(bool DCEJBBHADLK = false)
	{
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.PAHFECDCDHK(this, DCEJBBHADLK);
		FKBEHNIDJED();
	}

	public List<DIDHDFKLOEP> JMEDLDNLIMN()
	{
		return FKOEMHPFIIM.Values.ToList();
	}

	public void LPGHBBNLIFA(uint MHNEDBJJAJC, uint FODFCDFMHCG)
	{
		guid = FODFCDFMHCG;
		enemyId = MHNEDBJJAJC;
		waveIndex = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.waveIndex;
		isWaveEliteEnemy = false;
		suicide = false;
		enemyData = LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(MHNEDBJJAJC);
		enemyType = (ADMJFBJEAGF)enemyData.PAPJDGEPNMB;
		uint num = enemyData.OCCNJDBPADK;
		enemyAiData = LKPKEOCIFAI.DANPIENOBNM.GetDataById(num);
		PGLGLCNGIEM = 0f;
		gameObject.name = FODFCDFMHCG + ":" + JPKBLHJDOAI.MEKONCAOKFG(enemyData.LOFOELMBDBM) + ":" + MHNEDBJJAJC;
		characterType = NCKABGIEEJD.Enemy;
		HJNMFGNHLIJ hJNMFGNHLIJ = FLCIKEDLEDE();
		bornPos = MonoSingleton<ScencePoint>.IMEHFOJFKKB.AMPBIDHIFJI(hJNMFGNHLIJ.IHCHOJFOAAJ);
		battlePos = MonoSingleton<ScencePoint>.IMEHFOJFKKB.IMNAHPIGOPA(hJNMFGNHLIJ.IHCHOJFOAAJ);
		transform.localScale = Vector3.one * (float)enemyData.NLEPJEHDPIN;
		transform.position = bornPos.position;
		IJFLEMHKFGF(JPKBLHJDOAI.MEKONCAOKFG(enemyData.LOFOELMBDBM), (int)enemyData.DFEOLOMNKLF, (int)enemyData.LCHFINGILBK, 0, (int)enemyData.IEMBGKKIHJK);
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Endless && enemyType != ADMJFBJEAGF.Buff)
		{
			KPCANHPENPG kPCANHPENPG = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.JDLCFGMMPFG();
			if (kPCANHPENPG != null)
			{
				hp = (int)Math.Round((float)(hp * kPCANHPENPG.FDNLIHECDIK) * 0.01f);
				maxHp = hp;
				shield = (int)Math.Round((float)(shield * kPCANHPENPG.HFKLGLENAJM) * 0.01f);
				maxShield = shield;
				atk = (int)Math.Round((float)(atk * kPCANHPENPG.BOGGNHBIBPJ) * 0.01f);
				def = (int)Math.Round((float)(def * kPCANHPENPG.NDABKLOHHOH) * 0.01f);
			}
		}
		EIKFEPKPLMN();
		foreach (KeyValuePair<Type, DIDHDFKLOEP> item in FKOEMHPFIIM)
		{
			item.Value.LPGHBBNLIFA(this);
		}
		foreach (KeyValuePair<Type, DIDHDFKLOEP> item2 in FKOEMHPFIIM)
		{
			item2.Value.HEDCNIKFCDC();
		}
		lifeTime = 0f;
		AJDJGIBPJBJ();
		NIIEPDIHKLE();
	}

	protected override void HDOGLJFOJCP(float PHLIBECGKMO)
	{
		LKOLLIOIEBI(PHLIBECGKMO);
	}

	public override int BEOJMBBFPAO(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider BNJHBAFAOPD, Vector3 LNANAAHCIPK, bool JHAPPHGCCFJ = false, JIBHGPEMHLB DGPICDJFGHJ = JIBHGPEMHLB.Primary)
	{
		foreach (KeyValuePair<Type, DIDHDFKLOEP> item in FKOEMHPFIIM)
		{
			if (item.Value is PKMHHLPGCCE pKMHHLPGCCE)
			{
				LOKMLJIFKIO = pKMHHLPGCCE.EGGIKNAFNIG(NDAJIJLLPDN, LOKMLJIFKIO, BNJHBAFAOPD);
			}
		}
		if (AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.Prohibit_Damage) > 0f)
		{
			LOKMLJIFKIO = 0;
		}
		float num = 1f;
		switch (DGPICDJFGHJ)
		{
		case JIBHGPEMHLB.Primary:
			num += AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.Primarty_Injured_Up) * 0.01f;
			break;
		case JIBHGPEMHLB.Secondary:
			num += AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.Secondary_Injured_Up) * 0.01f;
			break;
		}
		LOKMLJIFKIO = (int)((float)LOKMLJIFKIO * num);
		int num2 = shield;
		int num3 = PFNMINLLJFD(NDAJIJLLPDN, LOKMLJIFKIO, BNJHBAFAOPD, JHAPPHGCCFJ, DGPICDJFGHJ);
		if (num3 <= 0)
		{
			BNJHBAFAOPD = null;
		}
		if (num2 > 0 && shield <= 0)
		{
			IGGPAILHDAB(DEDEPKJMNDP.OnShieldBreak);
		}
		if (BNJHBAFAOPD != null)
		{
			IGGPAILHDAB(DEDEPKJMNDP.OnFoibleHit);
		}
		if (DGPICDJFGHJ == JIBHGPEMHLB.Primary)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.CPPFJGLGLKE();
		}
		IGGPAILHDAB(DEDEPKJMNDP.OnHit);
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.BHAGIKFJOMN((uint)num3);
		if (!(AEDFHHMOFEA<PCBDHNINODD>().MEEEPLDGHBJ is KPOIGHBJMIJ { KDIKOAGBKKI: not false }))
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.GIECKMGGMLJ(LNANAAHCIPK, num3, BNJHBAFAOPD != null, EOODJGMBMDG: false);
		}
		if (DGPICDJFGHJ == JIBHGPEMHLB.Primary)
		{
			MILOOLGACKD mILOOLGACKD = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.AICJAMPBKNG(FJFPLIBNPEL.AreaDamageOverTime);
			if (mILOOLGACKD != null)
			{
				foreach (Enemy item2 in FCFMJEMFAON(mILOOLGACKD.EAPDALGAFOH.BLBAOLKJKLI[0], mILOOLGACKD.EAPDALGAFOH.BLBAOLKJKLI[1]))
				{
					item2.BEOJMBBFPAO(NDAJIJLLPDN, mILOOLGACKD.EAPDALGAFOH.BLBAOLKJKLI[2], null, item2.bindInfo.EDMBEPIGOKE(PIMILFHPNJI.ChestNode).position, JHAPPHGCCFJ: false, JIBHGPEMHLB.Secondary);
				}
			}
			MILOOLGACKD mILOOLGACKD2 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.AICJAMPBKNG(FJFPLIBNPEL.ChanceToApplyEnemyBuffOnHit);
			if (mILOOLGACKD2 != null && UnityEngine.Random.Range(0f, 1f) <= (float)mILOOLGACKD2.EAPDALGAFOH.BLBAOLKJKLI[0] * 0.01f)
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LIMIAENPJNA(this, (uint)mILOOLGACKD2.EAPDALGAFOH.BLBAOLKJKLI[1]);
			}
		}
		return num3;
	}

	protected override void ICNEAHCIBDP()
	{
		base.ICNEAHCIBDP();
		LNJFMLBCCLC(KCAIAIKAFIA: false);
		IGGPAILHDAB(DEDEPKJMNDP.OnDie);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		PHLIBECGKMO *= OAJLFLLMFJC;
		lifeTime += PHLIBECGKMO;
		foreach (KeyValuePair<Type, DIDHDFKLOEP> item in FKOEMHPFIIM)
		{
			item.Value.LKOLLIOIEBI(PHLIBECGKMO);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		LHNGKALMHLN.BBLFBNKGGFJ<GFAimIK>(gameObject);
	}

	public virtual void EIKFEPKPLMN()
	{
		CPBHBBBLMMM<KJECBKJNIOG>();
		CPBHBBBLMMM<PCBDHNINODD>();
		CPBHBBBLMMM<JOLFIDMDLOH>();
		CPBHBBBLMMM<PJOKHBJKBIC>();
		CPBHBBBLMMM<FPFJNNFJKFB>();
		CPBHBBBLMMM<EPKDEGLEOIK>();
		CPBHBBBLMMM<LLKJGIOBBJO>();
		CPBHBBBLMMM<MGNGELDIAPD>();
	}
}
