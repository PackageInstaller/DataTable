using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class ItemShowPOD : IPOD
{
	public static readonly Func<ItemShowPOD> FACTORY = () => new ItemShowPOD();

	public static Func<ItemShowPOD> DynamicFactory = FACTORY;

	public int cid;

	public int num;

	public ItemTag tag;

	public ItemShowPOD()
	{
	}

	public ItemShowPOD(int cid, int num, ItemTag tag)
	{
		this.cid = cid;
		this.num = num;
		this.tag = tag;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_int(num);
		_out.Write_byte((sbyte)tag);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (_in.HasRemaining())
		{
			num = _in.Read_int();
			if (_in.HasRemaining())
			{
				tag = (ItemTag)_in.Read_byte();
			}
		}
	}

	public ItemShowPOD Clone()
	{
		ItemShowPOD itemShowPOD = DynamicFactory();
		itemShowPOD.cid = cid;
		itemShowPOD.num = num;
		itemShowPOD.tag = tag;
		return itemShowPOD;
	}

	public void Clear()
	{
		cid = 0;
		num = 0;
		tag = ItemTag.DEFAULT;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ItemShowPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", num=");
		stringBuilder.Append(num);
		stringBuilder.Append(", tag=");
		stringBuilder.Append(tag);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
