using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class CentralPlayerPOD : IPOD
{
	public static readonly Func<CentralPlayerPOD> FACTORY = () => new CentralPlayerPOD();

	public static Func<CentralPlayerPOD> DynamicFactory = FACTORY;

	public long pid;

	public string uid;

	public int guid;

	public string playerName;

	public int roleCid;

	public int level;

	public bool isRobot;

	public long createTime;

	public long lastLoginTime;

	public long lastLogoutTime;

	public long banSpeakEndTime;

	public string gameServerId;

	public int avatar;

	public int avatarFrame;

	public int title;

	public double totalCharge;

	public int chatFrame;

	public CentralPlayerPOD()
	{
	}

	public CentralPlayerPOD(long pid, string uid, int guid, string playerName, int roleCid, int level, bool isRobot, long createTime, long lastLoginTime, long lastLogoutTime, long banSpeakEndTime, string gameServerId, int avatar, int avatarFrame, int title, double totalCharge, int chatFrame)
	{
		this.pid = pid;
		this.uid = uid;
		this.guid = guid;
		this.playerName = playerName;
		this.roleCid = roleCid;
		this.level = level;
		this.isRobot = isRobot;
		this.createTime = createTime;
		this.lastLoginTime = lastLoginTime;
		this.lastLogoutTime = lastLogoutTime;
		this.banSpeakEndTime = banSpeakEndTime;
		this.gameServerId = gameServerId;
		this.avatar = avatar;
		this.avatarFrame = avatarFrame;
		this.title = title;
		this.totalCharge = totalCharge;
		this.chatFrame = chatFrame;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(pid);
		_out.Write_string(uid);
		_out.Write_int(guid);
		_out.Write_string(playerName);
		_out.Write_int(roleCid);
		_out.Write_int(level);
		_out.Write_boolean(isRobot);
		_out.Write_long(createTime);
		_out.Write_long(lastLoginTime);
		_out.Write_long(lastLogoutTime);
		_out.Write_long(banSpeakEndTime);
		_out.Write_string(gameServerId);
		_out.Write_int(avatar);
		_out.Write_int(avatarFrame);
		_out.Write_int(title);
		_out.Write_double(totalCharge);
		_out.Write_int(chatFrame);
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
		uid = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		guid = _in.Read_int();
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
		if (!_in.HasRemaining())
		{
			return;
		}
		isRobot = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		createTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		lastLoginTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		lastLogoutTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		banSpeakEndTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		gameServerId = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatar = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatarFrame = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		title = _in.Read_int();
		if (_in.HasRemaining())
		{
			totalCharge = _in.Read_double();
			if (_in.HasRemaining())
			{
				chatFrame = _in.Read_int();
			}
		}
	}

	public CentralPlayerPOD Clone()
	{
		CentralPlayerPOD centralPlayerPOD = DynamicFactory();
		centralPlayerPOD.pid = pid;
		centralPlayerPOD.uid = uid;
		centralPlayerPOD.guid = guid;
		centralPlayerPOD.playerName = playerName;
		centralPlayerPOD.roleCid = roleCid;
		centralPlayerPOD.level = level;
		centralPlayerPOD.isRobot = isRobot;
		centralPlayerPOD.createTime = createTime;
		centralPlayerPOD.lastLoginTime = lastLoginTime;
		centralPlayerPOD.lastLogoutTime = lastLogoutTime;
		centralPlayerPOD.banSpeakEndTime = banSpeakEndTime;
		centralPlayerPOD.gameServerId = gameServerId;
		centralPlayerPOD.avatar = avatar;
		centralPlayerPOD.avatarFrame = avatarFrame;
		centralPlayerPOD.title = title;
		centralPlayerPOD.totalCharge = totalCharge;
		centralPlayerPOD.chatFrame = chatFrame;
		return centralPlayerPOD;
	}

	public void Clear()
	{
		pid = 0L;
		uid = null;
		guid = 0;
		playerName = null;
		roleCid = 0;
		level = 0;
		isRobot = false;
		createTime = 0L;
		lastLoginTime = 0L;
		lastLogoutTime = 0L;
		banSpeakEndTime = 0L;
		gameServerId = null;
		avatar = 0;
		avatarFrame = 0;
		title = 0;
		totalCharge = 0.0;
		chatFrame = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CentralPlayerPOD [");
		stringBuilder.Append("pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", uid=");
		stringBuilder.Append(uid);
		stringBuilder.Append(", guid=");
		stringBuilder.Append(guid);
		stringBuilder.Append(", playerName=");
		stringBuilder.Append(playerName);
		stringBuilder.Append(", roleCid=");
		stringBuilder.Append(roleCid);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", isRobot=");
		stringBuilder.Append(isRobot);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", lastLoginTime=");
		stringBuilder.Append(lastLoginTime);
		stringBuilder.Append(", lastLogoutTime=");
		stringBuilder.Append(lastLogoutTime);
		stringBuilder.Append(", banSpeakEndTime=");
		stringBuilder.Append(banSpeakEndTime);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", avatar=");
		stringBuilder.Append(avatar);
		stringBuilder.Append(", avatarFrame=");
		stringBuilder.Append(avatarFrame);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append(", totalCharge=");
		stringBuilder.Append(totalCharge);
		stringBuilder.Append(", chatFrame=");
		stringBuilder.Append(chatFrame);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
