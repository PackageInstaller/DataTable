using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class SkinPOD : IPOD
{
	public static readonly Func<SkinPOD> FACTORY = () => new SkinPOD();

	public static Func<SkinPOD> DynamicFactory = FACTORY;

	public int cid;

	public int expireTime;

	public bool isNew;

	public SkinPOD()
	{
	}

	public SkinPOD(int cid, int expireTime, bool isNew)
	{
		this.cid = cid;
		this.expireTime = expireTime;
		this.isNew = isNew;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_int(expireTime);
		_out.Write_boolean(isNew);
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
			expireTime = _in.Read_int();
			if (_in.HasRemaining())
			{
				isNew = _in.Read_boolean();
			}
		}
	}

	public SkinPOD Clone()
	{
		SkinPOD skinPOD = DynamicFactory();
		skinPOD.cid = cid;
		skinPOD.expireTime = expireTime;
		skinPOD.isNew = isNew;
		return skinPOD;
	}

	public void Clear()
	{
		cid = 0;
		expireTime = 0;
		isNew = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SkinPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", expireTime=");
		stringBuilder.Append(expireTime);
		stringBuilder.Append(", isNew=");
		stringBuilder.Append(isNew);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
