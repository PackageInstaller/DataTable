using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ItemEquipmentData : ItemData
{
	private CfgEquipLevel _cfgLv;

	private CfgEquipStar _cfgStar;

	private int _maxStar;

	private CfgEquipSkin _cfgSkin;

	public int level { get; private set; } = 1;

	public int exp { get; private set; }

	public bool isLock { get; private set; }

	public int star { get; private set; } = 1;

	public int skinCid { get; private set; }

	public CfgEquipLevel cfgLv
	{
		get
		{
			if ((level >= 0 && _cfgLv == null) || (_cfgLv != null && _cfgLv.Level != level))
			{
				_cfgLv = TableCenter.equipLevel.Get(level);
			}
			return _cfgLv;
		}
	}

	public int maxLv
	{
		get
		{
			int num = level;
			int num2 = GameDataCenter.PlayerData.level;
			CfgItem cfgItem = cfgData;
			foreach (CfgEquipLevel data in TableCenter.equipLevel.DataList)
			{
				if (num < data.Level && num2 >= data.PlayerLevel && cfgItem.Quality >= data.QualityLimit)
				{
					num = data.Level;
				}
			}
			return num;
		}
	}

	public bool isMaxLv => level >= maxLv;

	public CfgEquipStar cfgStar
	{
		get
		{
			if ((star >= 0 && _cfgStar == null) || (_cfgStar != null && _cfgStar.Star != star))
			{
				_cfgStar = TableCenter.equipStar.GetCfg(cid, star);
			}
			return _cfgStar;
		}
	}

	public int maxStar
	{
		get
		{
			if (_maxStar == 0)
			{
				int val = star;
				CfgEquipStar cfgEquipStar = TableCenter.equipStar.MaxCfg(cid);
				if (cfgEquipStar != null)
				{
					val = cfgEquipStar.Star;
				}
				val = Math.Min(val, cfgData.StarLimit);
				_maxStar = Math.Max(1, val);
			}
			return _maxStar;
		}
	}

	public CfgEquipSkin cfgSkin
	{
		get
		{
			if ((skinCid > 0 && _cfgSkin == null) || (skinCid > 0 && _cfgSkin != null && _cfgSkin.Id != skinCid))
			{
				_cfgSkin = TableCenter.equipSkin.Get(skinCid);
			}
			else if (skinCid == 0)
			{
				_cfgSkin = null;
			}
			return _cfgSkin;
		}
	}

	public int skinCount => TableCenter.equipSkin.CountList(cid);

	public override uint MaxStore => 50u;

	public CfgEquipSkin GetCfgEquipSkin(int index)
	{
		return TableCenter.equipSkin.GetCfg(cid, index);
	}

	protected override void OnSync(ItemPOD pod)
	{
		Sync(pod.equipmentData);
	}

	public ItemEquipmentData Sync(ItemEquipmentPOD pod)
	{
		exp = pod.exp;
		isLock = pod.isLock;
		level = pod.level;
		star = pod.star;
		skinCid = pod.skinCid;
		return this;
	}

	protected override void OnClear()
	{
		level = 1;
		exp = 0;
		isLock = false;
		star = 1;
		skinCid = 0;
		_cfgLv = null;
		_cfgStar = null;
		_cfgSkin = null;
		_maxStar = 0;
	}

	public new static ItemEquipmentData NewFromPool()
	{
		return ClassPool.Get<ItemEquipmentData>();
	}

	public static ItemEquipmentData ConvertFromCidNum(int cid, int num)
	{
		ItemEquipmentData itemEquipmentData = NewFromPool();
		itemEquipmentData.cid = cid;
		itemEquipmentData.num = num;
		return itemEquipmentData;
	}
}
