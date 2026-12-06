using CommonFrameWork;
using LogEngine;
using MiniGames.Motorcycle;
using UnityEngine;

public class DPONOAHHMCK : Singleton<DPONOAHHMCK>
{
	private global::IEPNIGCHIGN<MiniGames.Motorcycle.Bullet> GIGPNKPDLCF;

	private global::IEPNIGCHIGN<MotorcycleTrapBullet> IFJLONIIMPJ;

	private global::IEPNIGCHIGN<EffectFx> JFEHJPAMIKH;

	private FJLLGMIJKHI FKFEOLEBIGO;

	private global::IEPNIGCHIGN<EnemyAttackItem> GHECLAJHNLI;

	private GameObject ABCKEJBECNH;

	public void HMBGHDNENOH(MotorcycleTrapBullet HHBFCFFGAPI)
	{
		IFJLONIIMPJ.BCBFIPBDBGO(HHBFCFFGAPI);
	}

	public void ABMBEAOGANE(GameObject BPNAMLNEDMJ)
	{
		FKFEOLEBIGO.BCBFIPBDBGO(BPNAMLNEDMJ);
	}

	public GameObject IDOCLMMMDFD(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		return FKFEOLEBIGO.FFIDBACBGBP(AIAFJJENNMK);
	}

	public EnemyAttackItem FJEMLJOKOIH(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		return GHECLAJHNLI.FFIDBACBGBP(AIAFJJENNMK);
	}

	public void MLMCLCIFFBP(MiniGames.Motorcycle.Bullet HHBFCFFGAPI)
	{
		GIGPNKPDLCF.BCBFIPBDBGO(HHBFCFFGAPI);
	}

	public void EMJCCHEBJFC(EffectFx BPNAMLNEDMJ)
	{
		JFEHJPAMIKH.BCBFIPBDBGO(BPNAMLNEDMJ);
	}

	public MiniGames.Motorcycle.Bullet LGFCGMDCJPN(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		MiniGames.Motorcycle.Bullet bullet = GIGPNKPDLCF.FFIDBACBGBP(AIAFJJENNMK);
		if (bullet == null)
		{
			LoggerHelper.Error("不存在 " + AIAFJJENNMK + " 的子弹！");
		}
		return bullet;
	}

	public void FAGHHFMMNLH()
	{
		GIGPNKPDLCF = new global::IEPNIGCHIGN<MiniGames.Motorcycle.Bullet>(new GameObject("Bullet").transform);
		IFJLONIIMPJ = new global::IEPNIGCHIGN<MotorcycleTrapBullet>(new GameObject("TrapBullet").transform);
		JFEHJPAMIKH = new global::IEPNIGCHIGN<EffectFx>(new GameObject("EffectFx").transform);
		FKFEOLEBIGO = new FJLLGMIJKHI(new GameObject("EffectRoot").transform);
		GHECLAJHNLI = new global::IEPNIGCHIGN<EnemyAttackItem>(new GameObject("enemyAttackItem").transform);
	}

	public void MHMNPHINGLN()
	{
		GIGPNKPDLCF.GCOIBHGFMOC();
		IFJLONIIMPJ.GCOIBHGFMOC();
		JFEHJPAMIKH.GCOIBHGFMOC();
		FKFEOLEBIGO.GCOIBHGFMOC();
		GHECLAJHNLI.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ABCKEJBECNH);
	}

	public EffectFx IFNOGMCLLNE(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		return JFEHJPAMIKH.FFIDBACBGBP(AIAFJJENNMK);
	}

	public GameObject DMJCHFNFGEN()
	{
		if (ABCKEJBECNH == null)
		{
			string text = LKPKEOCIFAI.EHHLMFOMGHO.IDAIMFCMOMO;
			if (!text.EndsWith(".prefab"))
			{
				text += ".prefab";
			}
			ABCKEJBECNH = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text, MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.mainCamera.transform);
			ABCKEJBECNH.transform.MDCAEBBOIKK();
			KBEBLHEANKM.CKHENGIOEJI(ABCKEJBECNH.transform, KBEBLHEANKM.ALLDNHAAGKK);
		}
		return ABCKEJBECNH;
	}

	public MotorcycleTrapBullet FFABOFOGEDF(string AIAFJJENNMK)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		MotorcycleTrapBullet motorcycleTrapBullet = IFJLONIIMPJ.FFIDBACBGBP(AIAFJJENNMK);
		if (motorcycleTrapBullet == null)
		{
			LoggerHelper.Error("不存在 " + AIAFJJENNMK + " 的子弹！");
		}
		return motorcycleTrapBullet;
	}

	public void LMHDGDEFDIA(EnemyAttackItem BPNAMLNEDMJ)
	{
		GHECLAJHNLI.BCBFIPBDBGO(BPNAMLNEDMJ);
	}
}
