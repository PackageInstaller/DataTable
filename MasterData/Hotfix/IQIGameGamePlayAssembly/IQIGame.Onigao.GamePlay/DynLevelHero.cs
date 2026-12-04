using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class DynLevelHero
{
	public long id { get; protected set; }

	public int cid { get; protected set; }

	public CfgHero cfgHero { get; protected set; }

	public CfgSkin cfgSkin { get; protected set; }

	public int awakenLv { get; protected set; }

	public int level { get; protected set; }

	public int exp { get; protected set; }

	public int hp { get; protected set; }

	public int sp { get; protected set; }

	public int maxHp { get; protected set; }

	public int maxSp { get; protected set; }

	public int isBench { get; private set; }

	public LevelBuffHolder buffHolder { get; private set; }

	public long occupationStatus { get; set; }

	protected DynLevelHero()
	{
	}

	public virtual void InitByPOD(LevelHeroPOD pod)
	{
		id = pod.id;
		cid = pod.cid;
		awakenLv = pod.awakenLv;
		level = pod.level;
		exp = pod.exp;
		cfgHero = TableCenter.hero.Get(pod.cid);
		cfgSkin = TableCenter.skin.Get(pod.skinCid);
		hp = pod.hp;
		sp = pod.sp;
		maxHp = pod.maxHp;
		maxSp = pod.maxSp;
		isBench = pod.isBench;
		buffHolder = new LevelBuffHolder(LevelBuffHostType.SingleHero, id);
	}

	public void RefreshHpSp(int hp, int sp)
	{
		this.hp = hp;
		this.sp = sp;
	}

	public void OnRevive()
	{
	}

	public static DynLevelHero CreateByPOD(LevelHeroPOD pod)
	{
		DynLevelHero dynLevelHero = new DynLevelHero();
		dynLevelHero.InitByPOD(pod);
		return dynLevelHero;
	}

	public bool IsInOccupation(EntityOccupationStatus status)
	{
		return ((occupationStatus >> (int)status) & 1) == 1;
	}
}
