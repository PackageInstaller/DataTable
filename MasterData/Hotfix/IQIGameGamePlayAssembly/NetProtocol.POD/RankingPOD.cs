using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class RankingPOD : IPOD
{
	public static readonly Func<RankingPOD> FACTORY = () => new RankingPOD();

	public static Func<RankingPOD> DynamicFactory = FACTORY;

	public long pid;

	public string playerName;

	public long value;

	public int updateTime;

	public int guid;

	public int avatar;

	public int level;

	public string customData;

	public string userData;

	public int avatarFrame;

	public string gameServerId;

	public int title;

	public RankingPOD()
	{
	}

	public RankingPOD(long pid, string playerName, long value, int updateTime, int guid, int avatar, int level, string customData, string userData, int avatarFrame, string gameServerId, int title)
	{
		this.pid = pid;
		this.playerName = playerName;
		this.value = value;
		this.updateTime = updateTime;
		this.guid = guid;
		this.avatar = avatar;
		this.level = level;
		this.customData = customData;
		this.userData = userData;
		this.avatarFrame = avatarFrame;
		this.gameServerId = gameServerId;
		this.title = title;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(pid);
		_out.Write_string(playerName);
		_out.Write_long(value);
		_out.Write_int(updateTime);
		_out.Write_int(guid);
		_out.Write_int(avatar);
		_out.Write_int(level);
		_out.Write_string(customData);
		_out.Write_string(userData);
		_out.Write_int(avatarFrame);
		_out.Write_string(gameServerId);
		_out.Write_int(title);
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
		value = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		updateTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		guid = _in.Read_int();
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
		customData = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		userData = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatarFrame = _in.Read_int();
		if (_in.HasRemaining())
		{
			gameServerId = _in.Read_string();
			if (_in.HasRemaining())
			{
				title = _in.Read_int();
			}
		}
	}

	public RankingPOD Clone()
	{
		RankingPOD rankingPOD = DynamicFactory();
		rankingPOD.pid = pid;
		rankingPOD.playerName = playerName;
		rankingPOD.value = value;
		rankingPOD.updateTime = updateTime;
		rankingPOD.guid = guid;
		rankingPOD.avatar = avatar;
		rankingPOD.level = level;
		rankingPOD.customData = customData;
		rankingPOD.userData = userData;
		rankingPOD.avatarFrame = avatarFrame;
		rankingPOD.gameServerId = gameServerId;
		rankingPOD.title = title;
		return rankingPOD;
	}

	public void Clear()
	{
		pid = 0L;
		playerName = null;
		value = 0L;
		updateTime = 0;
		guid = 0;
		avatar = 0;
		level = 0;
		customData = null;
		userData = null;
		avatarFrame = 0;
		gameServerId = null;
		title = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RankingPOD [");
		stringBuilder.Append("pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", playerName=");
		stringBuilder.Append(playerName);
		stringBuilder.Append(", value=");
		stringBuilder.Append(value);
		stringBuilder.Append(", updateTime=");
		stringBuilder.Append(updateTime);
		stringBuilder.Append(", guid=");
		stringBuilder.Append(guid);
		stringBuilder.Append(", avatar=");
		stringBuilder.Append(avatar);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", customData=");
		stringBuilder.Append(customData);
		stringBuilder.Append(", userData=");
		stringBuilder.Append(userData);
		stringBuilder.Append(", avatarFrame=");
		stringBuilder.Append(avatarFrame);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
