using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class ItemPOD : IPOD
{
	public static readonly Func<ItemPOD> FACTORY = () => new ItemPOD();

	public static Func<ItemPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public int usedNum;

	public long createTime;

	public long expireTime;

	public ItemEquipmentPOD equipmentData;

	public ItemPortablePOD portableData;

	public ItemPOD()
	{
	}

	public ItemPOD(long id, int cid, int usedNum, long createTime, long expireTime, ItemEquipmentPOD equipmentData, ItemPortablePOD portableData)
	{
		this.id = id;
		this.cid = cid;
		this.usedNum = usedNum;
		this.createTime = createTime;
		this.expireTime = expireTime;
		this.equipmentData = equipmentData;
		this.portableData = portableData;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_int(usedNum);
		_out.Write_long(createTime);
		_out.Write_long(expireTime);
		_out.Write_pod(equipmentData);
		_out.Write_pod(portableData);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		usedNum = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		createTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		expireTime = _in.Read_long();
		if (_in.HasRemaining())
		{
			equipmentData = _in.Read_pod(ItemEquipmentPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				portableData = _in.Read_pod(ItemPortablePOD.DynamicFactory);
			}
		}
	}

	public ItemPOD Clone()
	{
		ItemPOD itemPOD = DynamicFactory();
		itemPOD.id = id;
		itemPOD.cid = cid;
		itemPOD.usedNum = usedNum;
		itemPOD.createTime = createTime;
		itemPOD.expireTime = expireTime;
		if (equipmentData != null)
		{
			itemPOD.equipmentData = equipmentData.Clone();
		}
		if (portableData != null)
		{
			itemPOD.portableData = portableData.Clone();
		}
		return itemPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		usedNum = 0;
		createTime = 0L;
		expireTime = 0L;
		equipmentData = null;
		portableData = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ItemPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", usedNum=");
		stringBuilder.Append(usedNum);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", expireTime=");
		stringBuilder.Append(expireTime);
		stringBuilder.Append(", equipmentData=");
		stringBuilder.Append(equipmentData);
		stringBuilder.Append(", portableData=");
		stringBuilder.Append(portableData);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
