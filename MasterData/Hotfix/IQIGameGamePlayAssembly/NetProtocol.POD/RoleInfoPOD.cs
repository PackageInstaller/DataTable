using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class RoleInfoPOD : IPOD
{
	public static readonly Func<RoleInfoPOD> FACTORY = () => new RoleInfoPOD();

	public static Func<RoleInfoPOD> DynamicFactory = FACTORY;

	public long pid;

	public string playerName;

	public int roleCid;

	public int level;

	public int guid;

	public long createTime;

	public RoleInfoPOD()
	{
	}

	public RoleInfoPOD(long pid, string playerName, int roleCid, int level, int guid, long createTime)
	{
		this.pid = pid;
		this.playerName = playerName;
		this.roleCid = roleCid;
		this.level = level;
		this.guid = guid;
		this.createTime = createTime;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(pid);
		_out.Write_string(playerName);
		_out.Write_int(roleCid);
		_out.Write_int(level);
		_out.Write_int(guid);
		_out.Write_long(createTime);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		pid = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		playerName = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		roleCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		level = _in.Read_int();
		if (_in.HasRemaining())
		{
			guid = _in.Read_int();
			if (_in.HasRemaining())
			{
				createTime = _in.Read_long();
			}
		}
	}

	public RoleInfoPOD Clone()
	{
		RoleInfoPOD roleInfoPOD = DynamicFactory();
		roleInfoPOD.pid = pid;
		roleInfoPOD.playerName = playerName;
		roleInfoPOD.roleCid = roleCid;
		roleInfoPOD.level = level;
		roleInfoPOD.guid = guid;
		roleInfoPOD.createTime = createTime;
		return roleInfoPOD;
	}

	public void Clear()
	{
		pid = 0L;
		playerName = null;
		roleCid = 0;
		level = 0;
		guid = 0;
		createTime = 0L;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoleInfoPOD [");
		stringBuilder.Append("pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", playerName=");
		stringBuilder.Append(playerName);
		stringBuilder.Append(", roleCid=");
		stringBuilder.Append(roleCid);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", guid=");
		stringBuilder.Append(guid);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
