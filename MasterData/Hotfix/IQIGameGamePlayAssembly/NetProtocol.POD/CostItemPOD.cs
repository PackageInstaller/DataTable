using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class CostItemPOD : IPOD
{
	public static readonly Func<CostItemPOD> FACTORY = () => new CostItemPOD();

	public static Func<CostItemPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public int num;

	public CostItemPOD()
	{
	}

	public CostItemPOD(long id, int cid, int num)
	{
		this.id = id;
		this.cid = cid;
		this.num = num;
	}

	public void Serial(SOutputStream _out)
	{
		if (id != 0L)
		{
			_out.WriteByte(1);
			_out.Write_long(id);
		}
		if (cid != 0)
		{
			_out.WriteByte(2);
			_out.Write_int(cid);
		}
		if (num != 0)
		{
			_out.WriteByte(3);
			_out.Write_int(num);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				id = _in.Read_long();
				break;
			case 2:
				cid = _in.Read_int();
				break;
			case 3:
				num = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public CostItemPOD Clone()
	{
		CostItemPOD costItemPOD = DynamicFactory();
		costItemPOD.id = id;
		costItemPOD.cid = cid;
		costItemPOD.num = num;
		return costItemPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		num = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CostItemPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", num=");
		stringBuilder.Append(num);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
