using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class RequestEnterLevelPOD : IPOD
{
	public static readonly Func<RequestEnterLevelPOD> FACTORY = () => new RequestEnterLevelPOD();

	public static Func<RequestEnterLevelPOD> DynamicFactory = FACTORY;

	public int levelCid;

	public int regionCid;

	public int portalId;

	public bool local;

	public RequestEnterLevelPOD()
	{
	}

	public RequestEnterLevelPOD(int levelCid, int regionCid, int portalId, bool local)
	{
		this.levelCid = levelCid;
		this.regionCid = regionCid;
		this.portalId = portalId;
		this.local = local;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(levelCid);
		_out.Write_int(regionCid);
		_out.Write_int(portalId);
		_out.Write_boolean(local);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		levelCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		regionCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			portalId = _in.Read_int();
			if (_in.HasRemaining())
			{
				local = _in.Read_boolean();
			}
		}
	}

	public RequestEnterLevelPOD Clone()
	{
		RequestEnterLevelPOD requestEnterLevelPOD = DynamicFactory();
		requestEnterLevelPOD.levelCid = levelCid;
		requestEnterLevelPOD.regionCid = regionCid;
		requestEnterLevelPOD.portalId = portalId;
		requestEnterLevelPOD.local = local;
		return requestEnterLevelPOD;
	}

	public void Clear()
	{
		levelCid = 0;
		regionCid = 0;
		portalId = 0;
		local = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RequestEnterLevelPOD [");
		stringBuilder.Append("levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append(", regionCid=");
		stringBuilder.Append(regionCid);
		stringBuilder.Append(", portalId=");
		stringBuilder.Append(portalId);
		stringBuilder.Append(", local=");
		stringBuilder.Append(local);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
