using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class PlayerSimplePOD : IPOD
{
	public static readonly Func<PlayerSimplePOD> FACTORY = () => new PlayerSimplePOD();

	public static Func<PlayerSimplePOD> DynamicFactory = FACTORY;

	public long pid;

	public string playerName;

	public int roleCid;

	public int avatar;

	public int level;

	public int exp;

	public string gameServerId;

	public int guid;

	public int avatarFrame;

	public int title;

	public int chatFrame;

	public PlayerSimplePOD()
	{
	}

	public PlayerSimplePOD(long pid, string playerName, int roleCid, int avatar, int level, int exp, string gameServerId, int guid, int avatarFrame, int title, int chatFrame)
	{
		this.pid = pid;
		this.playerName = playerName;
		this.roleCid = roleCid;
		this.avatar = avatar;
		this.level = level;
		this.exp = exp;
		this.gameServerId = gameServerId;
		this.guid = guid;
		this.avatarFrame = avatarFrame;
		this.title = title;
		this.chatFrame = chatFrame;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(pid);
		_out.Write_string(playerName);
		_out.Write_int(roleCid);
		_out.Write_int(avatar);
		_out.Write_int(level);
		_out.Write_int(exp);
		_out.Write_string(gameServerId);
		_out.Write_int(guid);
		_out.Write_int(avatarFrame);
		_out.Write_int(title);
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
		exp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		gameServerId = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		guid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatarFrame = _in.Read_int();
		if (_in.HasRemaining())
		{
			title = _in.Read_int();
			if (_in.HasRemaining())
			{
				chatFrame = _in.Read_int();
			}
		}
	}

	public PlayerSimplePOD Clone()
	{
		PlayerSimplePOD playerSimplePOD = DynamicFactory();
		playerSimplePOD.pid = pid;
		playerSimplePOD.playerName = playerName;
		playerSimplePOD.roleCid = roleCid;
		playerSimplePOD.avatar = avatar;
		playerSimplePOD.level = level;
		playerSimplePOD.exp = exp;
		playerSimplePOD.gameServerId = gameServerId;
		playerSimplePOD.guid = guid;
		playerSimplePOD.avatarFrame = avatarFrame;
		playerSimplePOD.title = title;
		playerSimplePOD.chatFrame = chatFrame;
		return playerSimplePOD;
	}

	public void Clear()
	{
		pid = 0L;
		playerName = null;
		roleCid = 0;
		avatar = 0;
		level = 0;
		exp = 0;
		gameServerId = null;
		guid = 0;
		avatarFrame = 0;
		title = 0;
		chatFrame = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSimplePOD [");
		stringBuilder.Append("pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", playerName=");
		stringBuilder.Append(playerName);
		stringBuilder.Append(", roleCid=");
		stringBuilder.Append(roleCid);
		stringBuilder.Append(", avatar=");
		stringBuilder.Append(avatar);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", guid=");
		stringBuilder.Append(guid);
		stringBuilder.Append(", avatarFrame=");
		stringBuilder.Append(avatarFrame);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append(", chatFrame=");
		stringBuilder.Append(chatFrame);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
