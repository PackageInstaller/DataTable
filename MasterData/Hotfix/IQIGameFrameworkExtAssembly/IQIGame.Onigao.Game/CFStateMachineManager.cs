using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class CFStateMachineManager : Singleton<CFStateMachineManager>
{
	private List<CFSMModuleManager> _autoDriveMgrs = new List<CFSMModuleManager>();

	private ICFSMResLoaderCreater _loaderCreater;

	private ICFSMBlackboard _blackboard;

	private Func<int> _getSysFrameRate;

	public ICFSMBlackboard blackboard => _blackboard;

	private CFStateMachineManager()
	{
	}

	public void Init(ICFSMResLoaderCreater loaderCreater, ICFSMBlackboard blackboard, Func<int> getSysFrameRate)
	{
		_loaderCreater = loaderCreater;
		_blackboard = blackboard;
		_getSysFrameRate = getSysFrameRate;
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		ManagerCenter.MonoDriver.onApplicationQuitEvent += OnShutdown;
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		for (int i = 0; i < _autoDriveMgrs.Count; i++)
		{
			_autoDriveMgrs.get_Item(i).OnUpdate(deltaTime);
		}
	}

	public CFSMModuleManager CreateManager(bool driveBySelf = false)
	{
		if (_loaderCreater == null || _blackboard == null)
		{
			LogGame.LogError("请先调用Init接口初始化。");
			return null;
		}
		CFSMModuleManager cFSMModuleManager = ClassPool.Get<CFSMModuleManager>();
		cFSMModuleManager.Init(_loaderCreater, driveBySelf);
		if (!driveBySelf)
		{
			_autoDriveMgrs.Add(cFSMModuleManager);
		}
		return cFSMModuleManager;
	}

	public void ReleaseManager(CFSMModuleManager mgr)
	{
		if (mgr.driveBySelf || _autoDriveMgrs.Remove(mgr))
		{
			ClassPool.Put(mgr);
		}
	}

	protected void OnShutdown()
	{
		ManagerCenter.MonoDriver.onApplicationQuitEvent -= OnShutdown;
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		for (int i = 0; i < _autoDriveMgrs.Count; i++)
		{
			ClassPool.Put(_autoDriveMgrs.get_Item(i));
		}
		_autoDriveMgrs.Clear();
	}
}
