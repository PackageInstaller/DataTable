using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class ItemEquipmentPOD : IPOD
{
	public static readonly Func<ItemEquipmentPOD> FACTORY = () => new ItemEquipmentPOD();

	public static Func<ItemEquipmentPOD> DynamicFactory = FACTORY;

	public int level;

	public int exp;

	public int star;

	public int skinCid;

	public bool isLock;

	public ItemEquipmentPOD()
	{
	}

	public ItemEquipmentPOD(int level, int exp, int star, int skinCid, bool isLock)
	{
		this.level = level;
		this.exp = exp;
		this.star = star;
		this.skinCid = skinCid;
		this.isLock = isLock;
	}

	public void Serial(SOutputStream _out)
	{
		if (level != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(level);
		}
		if (exp != 0)
		{
			_out.WriteByte(2);
			_out.Write_int(exp);
		}
		if (star != 0)
		{
			_out.WriteByte(3);
			_out.Write_int(star);
		}
		if (skinCid != 0)
		{
			_out.WriteByte(4);
			_out.Write_int(skinCid);
		}
		if (isLock)
		{
			_out.WriteByte(5);
			_out.Write_boolean(isLock);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				level = _in.Read_int();
				break;
			case 2:
				exp = _in.Read_int();
				break;
			case 3:
				star = _in.Read_int();
				break;
			case 4:
				skinCid = _in.Read_int();
				break;
			case 5:
				isLock = _in.Read_boolean();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public ItemEquipmentPOD Clone()
	{
		ItemEquipmentPOD itemEquipmentPOD = DynamicFactory();
		itemEquipmentPOD.level = level;
		itemEquipmentPOD.exp = exp;
		itemEquipmentPOD.star = star;
		itemEquipmentPOD.skinCid = skinCid;
		itemEquipmentPOD.isLock = isLock;
		return itemEquipmentPOD;
	}

	public void Clear()
	{
		level = 0;
		exp = 0;
		star = 0;
		skinCid = 0;
		isLock = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ItemEquipmentPOD [");
		stringBuilder.Append("level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", star=");
		stringBuilder.Append(star);
		stringBuilder.Append(", skinCid=");
		stringBuilder.Append(skinCid);
		stringBuilder.Append(", isLock=");
		stringBuilder.Append(isLock);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
