using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate.FriendManager;
using Protocal.ProtoID;

namespace Gameplay.Modules.Integrate;

public class IntegrateManager : BasePlay<EIntegrateEvents>, IIntegrateControl
{
	private List<BaseIntegrateModule> m_BaseModuleList;

	public IntegrateModule_TopBar TopBarModule { get; private set; }

	public IntegrateModule_SystemUnlock SystemUnlockModule { get; private set; }

	public IntegrateModule_Friend FriendModule { get; private set; }

	protected override void OnCreate()
	{
		base.OnCreate();
		OnCreateModule();
		RegisterEvents();
	}

	private void OnCreateModule()
	{
		TopBarModule = new IntegrateModule_TopBar();
		SystemUnlockModule = new IntegrateModule_SystemUnlock();
		FriendModule = new IntegrateModule_Friend();
		m_BaseModuleList = new List<BaseIntegrateModule> { TopBarModule, SystemUnlockModule, FriendModule };
		foreach (BaseIntegrateModule baseModule in m_BaseModuleList)
		{
			baseModule.Initialize(this);
		}
	}

	protected override void OnDispose()
	{
		if (m_BaseModuleList != null)
		{
			foreach (BaseIntegrateModule baseModule in m_BaseModuleList)
			{
				baseModule.Dispose();
			}
		}
		UnregisterEvents();
		base.OnDispose();
	}

	private void RegisterEvents()
	{
	}

	private void UnregisterEvents()
	{
	}

	public void OnDispatchEvent(EIntegrateEvents eventType, VarList args = null)
	{
		DispatchEvent(eventType, args);
	}

	public void OnListenNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		ListenNetMsg(protoId, callback);
	}

	public void OnCancelNetMsg(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		CancelNetMsg(protoId, callback);
	}

	public bool OnIsWaitingNetOption()
	{
		EUIStatus pageStatus = UIManager.GetPageStatus("pageNetworkWaiting");
		if (pageStatus != EUIStatus.None && pageStatus != EUIStatus.Closed && pageStatus != EUIStatus.ReqClose)
		{
			return true;
		}
		pageStatus = UIManager.GetPageStatus("pageNetCommonTip");
		if (pageStatus != EUIStatus.None && pageStatus != EUIStatus.Closed && pageStatus != EUIStatus.ReqClose)
		{
			return true;
		}
		return false;
	}
}
