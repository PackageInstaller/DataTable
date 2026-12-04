using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class SceneLoaderProcessDefault : ISceneLoaderProcess
{
	protected List<UniTask> _asyncPreloads;

	protected HashSet<Func<UniTask>> _debugAsyncPreloads;

	protected List<UniTask> _asyncFinalPreloads;

	private List<UniTask> _asyncBeforeClosePreloads;

	public virtual bool isSingleForceLoadSame { get; set; } = true;

	public virtual bool isAddUICamera2Stack => true;

	public string bgPath { get; set; }

	public virtual string GetABScenePath(string sceneName)
	{
		return FrameworkPath.GetABScenePath(sceneName);
	}

	public virtual void OnAsyncLoadProgress(float ratio)
	{
	}

	public virtual void ShowSceneLoadingWindow()
	{
	}

	public virtual void CloseSceneLoadingWindow()
	{
	}

	public void AddAsyncPreload(Func<UniTask> preloadFunc)
	{
		if (_asyncPreloads == null)
		{
			_asyncPreloads = new List<UniTask>();
			_debugAsyncPreloads = new HashSet<Func<UniTask>>();
		}
		_asyncPreloads.Add(UniTask.Defer(preloadFunc));
		if (!_debugAsyncPreloads.Add(preloadFunc))
		{
			LogGame.LogError("scene preload list 包含重复的委托。 " + preloadFunc.Method.DeclaringType?.Name + "." + preloadFunc.Method.Name);
		}
	}

	public void AddAsyncPreloadFirst(Func<UniTask> preloadFunc)
	{
		if (_asyncPreloads == null)
		{
			_asyncPreloads = new List<UniTask>();
			_debugAsyncPreloads = new HashSet<Func<UniTask>>();
		}
		_asyncPreloads.Insert(0, UniTask.Defer(preloadFunc));
		if (!_debugAsyncPreloads.Add(preloadFunc))
		{
			LogGame.LogError("scene preload list 包含重复的委托。 " + preloadFunc.Method.DeclaringType?.Name + "." + preloadFunc.Method.Name);
		}
	}

	public void AddAsyncPreloadFinal(Func<UniTask> preloadFunc)
	{
		if (_asyncFinalPreloads == null)
		{
			_asyncFinalPreloads = new List<UniTask>();
		}
		_asyncFinalPreloads.Add(UniTask.Defer(preloadFunc));
	}

	public void AddAsyncPreloadBeforeClose(Func<UniTask> preloadFunc)
	{
		if (_asyncBeforeClosePreloads == null)
		{
			_asyncBeforeClosePreloads = new List<UniTask>();
		}
		_asyncBeforeClosePreloads.Add(UniTask.Defer(preloadFunc));
	}

	public List<UniTask> GetAsyncPreloads()
	{
		List<UniTask> list = null;
		if (_asyncPreloads != null)
		{
			if (list == null)
			{
				list = new List<UniTask>();
			}
			list.AddRange(_asyncPreloads);
		}
		if (_asyncFinalPreloads != null)
		{
			if (list == null)
			{
				list = new List<UniTask>();
			}
			list.AddRange(_asyncFinalPreloads);
		}
		if (_asyncBeforeClosePreloads != null)
		{
			if (list == null)
			{
				list = new List<UniTask>();
			}
			list.AddRange(_asyncBeforeClosePreloads);
		}
		return list;
	}

	public void ClearAsyncPreloads()
	{
		if (_asyncPreloads != null)
		{
			_asyncPreloads.Clear();
		}
		if (_debugAsyncPreloads != null)
		{
			_debugAsyncPreloads.Clear();
		}
		_asyncFinalPreloads?.Clear();
		_asyncBeforeClosePreloads?.Clear();
	}
}
