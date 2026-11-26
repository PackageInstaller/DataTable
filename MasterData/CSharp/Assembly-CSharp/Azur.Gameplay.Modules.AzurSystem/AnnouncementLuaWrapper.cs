using System;
using Lens.Framework.Core;
using Lens.Gameplay.Login;

namespace Azur.Gameplay.Modules.AzurSystem;

public class AnnouncementLuaWrapper
{
	public static void GetAnnouncementData(Action<AnnouncementRespond, int> callback = null)
	{
		AnnouncementManager.ReqAnnouncementData((AnnouncementRespond respond, int code) =>
		{
			callback?.Invoke(respond, code);
		});
	}

	public static void GetGateWayData(Action<AnnouncementRespond, int> callback = null)
	{
		AnnouncementManager.ReqGateWayData((AnnouncementRespond respond, int code) =>
		{
			callback?.Invoke(respond, code);
		});
	}

	public static void AnnouncementResponeDataInfoOfGateway()
	{
		LoginManager.GetGateWayData((AnnouncementRespond data, int code) =>
		{
			Singleton<AnnouncementManager>.Instance.GetAnnouncementStore().SyncAnnouncementResponeDataInfoOfGateway(data, code);
		});
	}
}
