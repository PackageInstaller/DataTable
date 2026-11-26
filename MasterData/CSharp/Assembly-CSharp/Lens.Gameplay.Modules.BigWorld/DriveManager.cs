using System;
using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class DriveManager : Singleton<DriveManager>
{
	private Dictionary<int, EventListHandler<BaseDriveArgs>> m_driveDic = new Dictionary<int, EventListHandler<BaseDriveArgs>>();

	public static void AddDrive(EExternalDrive type, Action<BaseDriveArgs> handler)
	{
		if (!Singleton<DriveManager>.p_instance.m_driveDic.ContainsKey((int)type))
		{
			Singleton<DriveManager>.p_instance.m_driveDic.Add((int)type, new EventListHandler<BaseDriveArgs>());
		}
		Singleton<DriveManager>.p_instance.m_driveDic.get_Item((int)type).Add(handler);
	}

	public static void RemoveDrive(EExternalDrive type, Action<BaseDriveArgs> handler)
	{
		if (Singleton<DriveManager>.p_instance.m_driveDic.ContainsKey((int)type))
		{
			Singleton<DriveManager>.p_instance.m_driveDic.get_Item((int)type).Remove(handler);
		}
	}

	public static void DispatchDrive(EExternalDrive type, BaseDriveArgs args)
	{
		if (Singleton<DriveManager>.p_instance != null && Singleton<DriveManager>.p_instance.m_driveDic.ContainsKey((int)type))
		{
			Singleton<DriveManager>.p_instance.m_driveDic.get_Item((int)type).Invoke(args);
		}
	}

	public override void ExitGame()
	{
		base.ExitGame();
		m_driveDic.Clear();
	}

	public override void Reset()
	{
		base.Reset();
		m_driveDic.Clear();
	}
}
