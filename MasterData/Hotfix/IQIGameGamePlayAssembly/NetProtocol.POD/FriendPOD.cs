using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class FriendPOD : IPOD
{
	public static readonly Func<FriendPOD> FACTORY = () => new FriendPOD();

	public static Func<FriendPOD> DynamicFactory = FACTORY;

	public long id;

	public int guid;

	public long pid;

	public string playerName;

	public int avatar;

	public int level;

	public bool online;

	public string remark;

	public FriendType type;

	public int createTime;

	public int lastLoginTime;

	public string gameServerId;

	public int avatarFrame;

	public int title;

	public FriendPOD()
	{
	}

	public FriendPOD(long id, int guid, long pid, string playerName, int avatar, int level, bool online, string remark, FriendType type, int createTime, int lastLoginTime, string gameServerId, int avatarFrame, int title)
	{
		this.id = id;
		this.guid = guid;
		this.pid = pid;
		this.playerName = playerName;
		this.avatar = avatar;
		this.level = level;
		this.online = online;
		this.remark = remark;
		this.type = type;
		this.createTime = createTime;
		this.lastLoginTime = lastLoginTime;
		this.gameServerId = gameServerId;
		this.avatarFrame = avatarFrame;
		this.title = title;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(guid);
		_out.Write_long(pid);
		_out.Write_string(playerName);
		_out.Write_int(avatar);
		_out.Write_int(level);
		_out.Write_boolean(online);
		_out.Write_string(remark);
		_out.Write_byte((sbyte)type);
		_out.Write_int(createTime);
		_out.Write_int(lastLoginTime);
		_out.Write_string(gameServerId);
		_out.Write_int(avatarFrame);
		_out.Write_int(title);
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
		guid = _in.Read_int();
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
		avatar = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		level = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		online = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		remark = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		type = (FriendType)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		createTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		lastLoginTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		gameServerId = _in.Read_string();
		if (_in.HasRemaining())
		{
			avatarFrame = _in.Read_int();
			if (_in.HasRemaining())
			{
				title = _in.Read_int();
			}
		}
	}

	public FriendPOD Clone()
	{
		FriendPOD friendPOD = DynamicFactory();
		friendPOD.id = id;
		friendPOD.guid = guid;
		friendPOD.pid = pid;
		friendPOD.playerName = playerName;
		friendPOD.avatar = avatar;
		friendPOD.level = level;
		friendPOD.online = online;
		friendPOD.remark = remark;
		friendPOD.type = type;
		friendPOD.createTime = createTime;
		friendPOD.lastLoginTime = lastLoginTime;
		friendPOD.gameServerId = gameServerId;
		friendPOD.avatarFrame = avatarFrame;
		friendPOD.title = title;
		return friendPOD;
	}

	public void Clear()
	{
		id = 0L;
		guid = 0;
		pid = 0L;
		playerName = null;
		avatar = 0;
		level = 0;
		online = false;
		remark = null;
		type = (FriendType)0;
		createTime = 0;
		lastLoginTime = 0;
		gameServerId = null;
		avatarFrame = 0;
		title = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FriendPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", guid=");
		stringBuilder.Append(guid);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", playerName=");
		stringBuilder.Append(playerName);
		stringBuilder.Append(", avatar=");
		stringBuilder.Append(avatar);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", online=");
		stringBuilder.Append(online);
		stringBuilder.Append(", remark=");
		stringBuilder.Append(remark);
		stringBuilder.Append(", type=");
		stringBuilder.Append(type);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", lastLoginTime=");
		stringBuilder.Append(lastLoginTime);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", avatarFrame=");
		stringBuilder.Append(avatarFrame);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
