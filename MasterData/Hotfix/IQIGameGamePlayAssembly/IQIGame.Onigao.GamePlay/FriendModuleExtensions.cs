using IQIGame.Onigao.Framework;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class FriendModuleExtensions
{
	public static int CompareFriendDisplayOrder(FriendPOD left, FriendPOD right)
	{
		int num = right.online.CompareTo(left.online);
		if (num != 0)
		{
			return num;
		}
		if (!left.online)
		{
			int num2 = right.lastLoginTime.CompareTo(left.lastLoginTime);
			if (num2 != 0)
			{
				return num2;
			}
		}
		int num3 = right.level.CompareTo(left.level);
		if (num3 != 0)
		{
			return num3;
		}
		return left.pid.CompareTo(right.pid);
	}

	public static void SetOnline(ExText online, FriendPOD friendData)
	{
		if (friendData.online)
		{
			online.color = new Color(62f / 255f, 62f / 255f, 62f / 255f);
			online.text = "在线";
			return;
		}
		online.color = new Color(157f / 255f, 157f / 255f, 157f / 255f);
		int lastLoginTime = friendData.lastLoginTime;
		int num = (int)(Singleton<GameServerModule>.Instance.ServerTimeMillis / 1000) - lastLoginTime;
		if (num < 60)
		{
			online.text = "最后在线: <1分钟";
		}
		else if (num >= 60 && num < 3600)
		{
			int num2 = num / 60;
			online.text = $"最后在线: {num2}分钟前";
		}
		else if (num >= 3600 && num < 86400)
		{
			int num3 = num / 3600;
			online.text = $"最后在线: {num3}小时前";
		}
		else
		{
			int num4 = num / 86400;
			online.text = $"最后在线: {num4}天前";
		}
	}
}
