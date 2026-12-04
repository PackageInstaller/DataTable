using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ItemData : IReusableClass
{
	private CfgItem _cfgData;

	public long id { get; protected set; }

	public int cid { get; protected set; }

	public int num { get; protected set; } = 1;

	public int usedNum { get; protected set; }

	public long createTime { get; protected set; }

	public CfgItem cfgData
	{
		get
		{
			if (cid > 0 && _cfgData == null)
			{
				_cfgData = TableCenter.item.Get(cid);
			}
			return _cfgData;
		}
	}

	public HeroData currWearer => GameDataCenter.PlayerData.hero.GetEquipWearer(id);

	public virtual uint MaxStore => 50u;

	public ItemData SetNum(int num)
	{
		this.num = num;
		return this;
	}

	public ItemData Sync(ItemPOD pod)
	{
		id = pod.id;
		cid = pod.cid;
		usedNum = pod.usedNum;
		createTime = pod.createTime;
		OnSync(pod);
		return this;
	}

	protected virtual void OnSync(ItemPOD pod)
	{
	}

	private void Clear()
	{
		OnClear();
		id = 0L;
		cid = 0;
		num = 1;
		usedNum = 0;
		createTime = 0L;
		_cfgData = null;
	}

	protected virtual void OnClear()
	{
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.PutAutoType(this);
	}

	public static ItemData NewFromPool()
	{
		return ClassPool.Get<ItemData>();
	}

	public static ItemData ConvertFromPOD(ItemPOD pod)
	{
		if (pod.equipmentData != null)
		{
			return ItemEquipmentData.NewFromPool().Sync(pod);
		}
		if (pod.portableData != null)
		{
			return ItemPortableData.NewFromPool().Sync(pod);
		}
		return NewFromPool().Sync(pod);
	}

	public static ItemData ConvertFromBasicItem(int cid, int num)
	{
		ItemData itemData = NewFromPool();
		itemData.id = cid;
		itemData.cid = cid;
		itemData.num = num;
		return itemData;
	}
}
