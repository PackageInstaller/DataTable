using CfgTable;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicItemData
{
	public long id { get; private set; }

	public CfgItem cfg { get; }

	public int cid => cfg.Id;

	public int num { get; private set; }

	public int usedNum { get; private set; }

	public long createTime { get; private set; }

	public object extData { get; private set; }

	public EquipmentData equipmentData
	{
		get
		{
			return extData as EquipmentData;
		}
		set
		{
			extData = value;
		}
	}

	public PortableData portableData
	{
		get
		{
			return extData as PortableData;
		}
		set
		{
			extData = value;
		}
	}

	public bool IsExpired => false;

	public LogicItemData(long id, CfgItem cfg)
	{
		this.id = id;
		this.cfg = cfg;
		num = 1;
		InitExtraData();
	}

	public LogicItemData(ItemPOD itemPOD)
	{
		id = itemPOD.id;
		cfg = TableCenter.item.Get(itemPOD.cid);
		num = 1;
		createTime = itemPOD.createTime;
		InitExtraData();
		SyncData(itemPOD);
	}

	private void InitExtraData()
	{
		switch (cfg.Type)
		{
		case ItemType.Equip:
			equipmentData = new EquipmentData(cfg);
			break;
		case ItemType.Portable:
			extData = new PortableData();
			break;
		}
	}

	public void SyncData(ItemPOD itemPOD)
	{
		usedNum = itemPOD.usedNum;
		switch (cfg.Type)
		{
		case ItemType.Equip:
			equipmentData.SyncData(itemPOD.equipmentData);
			break;
		case ItemType.Portable:
			portableData.SyncData(itemPOD.portableData);
			break;
		}
	}

	public ItemPOD GeneratePOD()
	{
		ItemPOD itemPOD = new ItemPOD();
		itemPOD.id = id;
		itemPOD.cid = cid;
		itemPOD.usedNum = usedNum;
		itemPOD.createTime = createTime;
		switch (cfg.Type)
		{
		case ItemType.Equip:
			itemPOD.equipmentData = equipmentData.GeneratePOD();
			break;
		case ItemType.Portable:
			itemPOD.portableData = portableData.GeneratePOD();
			break;
		}
		return itemPOD;
	}

	public static LogicItemData Create(CfgItem cfgItem)
	{
		return new LogicItemData((cfgItem.Type == ItemType.Basic) ? cfgItem.Id : LogicHelper.AllocGUID(), cfgItem)
		{
			createTime = LogicHelper.TimeNow
		};
	}
}
