using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class BulletLogHelper
{
	public static bool IsOpenHelperDebug = true;

	public static bool IsNeedPrintToConsole = false;

	public static bool IsNeedPrintToLogsDic = true;

	private static Dictionary<int, List<string>> _bulletEntityAllLogs = new Dictionary<int, List<string>>();

	private static List<string> _allLogs = new List<string>();

	public static void Log(World world, uint entityID, int bulletId, string message, EBulletLogLevel bulletLogLevel = EBulletLogLevel.Log)
	{
		if (!IsOpenHelperDebug)
		{
			LogWithOrigin(message, bulletLogLevel);
		}
		else
		{
			LogWithHelper(world, entityID, bulletId, message, bulletLogLevel);
		}
	}

	public static void LogBulletDataComponent(World world, uint entityID, int bulletId, EBulletLogLevel bulletLogLevel = EBulletLogLevel.Log)
	{
		string text = "";
		Entity entity = world.GetEntity(entityID);
		if (entity == null || entity.GetComponent<BulletDataComponent>() == null)
		{
			text = text + "获取子弹实体ID无效:" + entityID;
		}
		else
		{
			BulletDataComponent component = entity.GetComponent<BulletDataComponent>();
			text = text + " BulletID:" + bulletId + " 此时DataComponent组件数据:";
			text = text + " Position:" + component.Position.ToString();
			text = text + " LastPosition" + component.LastPosition.ToString();
			text = text + " ForwardVector" + component.ForwardVector.ToString();
			text = text + " OwnerEntityId" + component.OwnerEntityId;
			text = text + " CasterEntityId" + component.CasterEntityId;
			text = text + " existTime" + component.existTime;
			text = text + " needTransport" + component.bIsNeedTransportInfo;
		}
		Log(world, entityID, bulletId, text, bulletLogLevel);
	}

	public static string GetLogStringByEntity()
	{
		string text = "";
		foreach (KeyValuePair<int, List<string>> bulletEntityAllLog in _bulletEntityAllLogs)
		{
			text = text + " ID:" + bulletEntityAllLog.Key + "\n";
			for (int i = 0; i < bulletEntityAllLog.Value.Count; i++)
			{
				text += bulletEntityAllLog.Value[i];
				text += "\n";
			}
			text += "\n\n\n";
		}
		return text;
	}

	public static string GetLogStringByTime()
	{
		string text = "";
		for (int i = 0; i < _allLogs.Count; i++)
		{
			text += _allLogs[i];
			text += "\n";
		}
		return text;
	}

	private static void LogWithHelper(World world, uint entityID, int bulletId, string message, EBulletLogLevel bulletLogLevel = EBulletLogLevel.Log)
	{
		string text = "ServerTime:" + (float)world.CommandFrame * world.ConstantCommandFrameInterval + ",";
		string text2 = "ServerFrame:" + world.CommandFrame + " ,";
		string text3 = text + text2 + " BulletId:" + bulletId + " EntityID:" + entityID + " contain:" + message;
		_allLogs.Add(text3);
		if (_bulletEntityAllLogs.TryGetValue(bulletId, out List<string> value))
		{
			value.Add(text3);
		}
		else
		{
			_bulletEntityAllLogs.Add(bulletId, new List<string>());
			_bulletEntityAllLogs[bulletId].Add(text3);
		}
		if (IsNeedPrintToConsole)
		{
			LogWithOrigin(text3, bulletLogLevel);
		}
	}

	private static void LogWithOrigin(string message, EBulletLogLevel bulletLogLevel = EBulletLogLevel.Log)
	{
		if (bulletLogLevel != EBulletLogLevel.Log && bulletLogLevel != EBulletLogLevel.Warning)
		{
			_ = 2;
		}
	}
}
