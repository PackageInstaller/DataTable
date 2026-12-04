using System;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LevelHero : BaseLevelFunctionHost
{
	public long id => heroData.id;

	public LevelPlayer player { get; private set; }

	public bool isBench { get; private set; }

	public LogicHeroData heroData { get; private set; }

	public override LevelRegion region => player.region;

	public bool isDead => hp == 0;

	public float buffSpeedRatio
	{
		get
		{
			if (_buffManager != null)
			{
				return _buffManager.CalcSpeedRatio();
			}
			return 1f;
		}
	}

	public int maxHp => heroData.attrs[2];

	public int initSp => heroData.attrs[8];

	public int hp
	{
		get
		{
			if (!player.heroHpMap.TryGetValue(id, out var value))
			{
				return maxHp;
			}
			return value;
		}
	}

	public int sp
	{
		get
		{
			if (!player.heroSpMap.TryGetValue(id, out var value))
			{
				return initSp;
			}
			return value;
		}
	}

	public void Init(LevelPlayer player, LogicHeroData heroData, bool isBench)
	{
		this.player = player;
		UpdateData(heroData, isBench);
	}

	public void UpdateData(LogicHeroData heroData, bool isBench)
	{
		this.heroData = heroData;
		this.isBench = isBench;
	}

	public void ResetLevelAttr()
	{
		SetHP(maxHp);
		SetSP(initSp);
	}

	public void SetHP(int hp)
	{
		if (hp == -1)
		{
			hp = maxHp;
		}
		player.heroHpMap.set_Item(id, hp);
	}

	public void SetSP(int sp)
	{
		if (sp == -1)
		{
			sp = initSp;
		}
		player.heroSpMap.set_Item(id, sp);
	}

	public bool AddHp(int value, bool isPercent, int minHp = 0)
	{
		if (isDead)
		{
			return false;
		}
		int num = hp;
		if (isPercent)
		{
			value = (int)Math.Ceiling((float)maxHp * (float)value / 100f);
		}
		num += value;
		if (num < minHp)
		{
			num = minHp;
		}
		else
		{
			int num2 = maxHp;
			if (num > num2)
			{
				num = num2;
			}
		}
		if (num == hp)
		{
			return false;
		}
		SetHP(num);
		return true;
	}

	public override IPOD GeneratePOD()
	{
		return new LevelHeroPOD
		{
			id = heroData.id,
			cid = heroData.cid,
			skinCid = heroData.skinCid,
			awakenLv = heroData.awakenLevel,
			level = heroData.level,
			exp = heroData.exp,
			star = heroData.star,
			fateTrajectory = heroData.fateTrajectory,
			hp = hp,
			sp = sp,
			maxHp = maxHp,
			maxSp = heroData.attrs[9],
			unsafe_buffs = _buffManager?.GenerateBuffPODs()
		};
	}

	public void OnDead()
	{
		if (_buffManager != null && _buffManager.HasBuff())
		{
			_buffManager.RemoveAll(cleanBuffEvenIsSave: false);
			region.NotifyClearHeroBuff(player, id, isForceClearAll: false);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		player = null;
		heroData = null;
		isBench = false;
	}
}
