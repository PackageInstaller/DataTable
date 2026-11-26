using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableModuleComponent : PlayableUnitComponent, IRenderUpdate, IPlayableStageHandler
{
	private List<IPlayableModule> m_Modules;

	private List<IUpdatablePlayableModule> m_UpdatableModules = new List<IUpdatablePlayableModule>();

	public IReadOnlyList<IPlayableModule> modules => m_Modules;

	protected override void OnCreate()
	{
		m_Modules = CollectionPool<List<IPlayableModule>, IPlayableModule>.Get();
		RecycleModules();
	}

	protected override void OnDispose()
	{
		RecycleModules();
		CollectionPool<List<IPlayableModule>, IPlayableModule>.Release(m_Modules);
	}

	public override void OnPlayableNodeDispose()
	{
		RecycleModules();
	}

	public override void OnPlayableNodeInitialized()
	{
		List<IPlayableModule> list = CollectionPool<List<IPlayableModule>, IPlayableModule>.Get();
		list.Clear();
		list.AddRange(m_Modules);
		foreach (IPlayableModule item in list)
		{
			if (item is IPlayableNodeEventHandler playableNodeEventHandler)
			{
				playableNodeEventHandler.OnPlayableNodeInitialized();
			}
		}
		CollectionPool<List<IPlayableModule>, IPlayableModule>.Release(list);
	}

	public override void OnPlayableStart()
	{
		List<IPlayableModule> list = CollectionPool<List<IPlayableModule>, IPlayableModule>.Get();
		list.Clear();
		list.AddRange(m_Modules);
		foreach (IPlayableModule item in list)
		{
			item.OnPlayableStart();
		}
		CollectionPool<List<IPlayableModule>, IPlayableModule>.Release(list);
	}

	public override void OnPlayableStop()
	{
		List<IPlayableModule> list = CollectionPool<List<IPlayableModule>, IPlayableModule>.Get();
		list.Clear();
		list.AddRange(m_Modules);
		foreach (IPlayableModule item in list)
		{
			item.OnPlayableStop();
		}
		CollectionPool<List<IPlayableModule>, IPlayableModule>.Release(list);
	}

	public void OnPlayableStageChanged(PlayableStage prevStage, PlayableStage nextStage)
	{
		List<IPlayableModule> list = CollectionPool<List<IPlayableModule>, IPlayableModule>.Get();
		list.Clear();
		list.AddRange(m_Modules);
		foreach (IPlayableModule item in list)
		{
			if (item is IPlayableStageHandler playableStageHandler)
			{
				playableStageHandler.OnPlayableStageChanged(prevStage, nextStage);
			}
		}
		CollectionPool<List<IPlayableModule>, IPlayableModule>.Release(list);
	}

	public T AddPlayableModule<T>(T module = null) where T : class, IPlayableModule
	{
		if (playableUnit == null)
		{
			return null;
		}
		if (module == null)
		{
			module = ClassManager.Get<T>();
		}
		return AddPlayableModuleInternal(module) as T;
	}

	public IPlayableModule AddPlayableModule(IPlayableModule module)
	{
		if (playableUnit == null)
		{
			return null;
		}
		return AddPlayableModuleInternal(module);
	}

	public bool RemovePlayableModule<T>(T module) where T : class, IPlayableModule
	{
		bool flag = false;
		for (int num = m_Modules.Count - 1; num >= 0; num--)
		{
			if (module == m_Modules.get_Item(num))
			{
				m_Modules.RemoveAt(num);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			for (int num2 = m_UpdatableModules.Count - 1; num2 >= 0; num2--)
			{
				if (module == m_UpdatableModules.get_Item(num2))
				{
					m_UpdatableModules.RemoveAt(num2);
					break;
				}
			}
		}
		if (flag)
		{
			module.playableUnit = null;
			ClassManager.Free(module);
		}
		return flag;
	}

	public bool RemovePlayableModule<T>() where T : class, IPlayableModule
	{
		bool result = false;
		for (int num = m_UpdatableModules.Count - 1; num >= 0; num--)
		{
			if (m_UpdatableModules.get_Item(num) is T)
			{
				m_UpdatableModules.RemoveAt(num);
				result = true;
			}
		}
		List<IPlayableModule> list = CollectionPool<List<IPlayableModule>, IPlayableModule>.Get();
		list.Clear();
		for (int num2 = m_Modules.Count - 1; num2 >= 0; num2--)
		{
			IPlayableModule playableModule = m_Modules.get_Item(num2);
			if (playableModule is T)
			{
				list.Add(playableModule);
				m_Modules.RemoveAt(num2);
				result = true;
			}
		}
		foreach (IPlayableModule item in list)
		{
			item.playableUnit = null;
			ClassManager.Free(item);
		}
		CollectionPool<List<IPlayableModule>, IPlayableModule>.Release(list);
		return result;
	}

	public bool TryGetPlayableModule<T>(out T module) where T : class, IPlayableModule
	{
		module = null;
		for (int num = m_Modules.Count - 1; num >= 0; num--)
		{
			if (m_Modules.get_Item(num) is T val)
			{
				module = val;
				return true;
			}
		}
		return false;
	}

	public bool TryGetPlayableModule(Type t, out IPlayableModule module)
	{
		module = null;
		for (int num = m_Modules.Count - 1; num >= 0; num--)
		{
			IPlayableModule playableModule = m_Modules.get_Item(num);
			if (playableModule != null && t == playableModule.GetType())
			{
				module = playableModule;
				break;
			}
		}
		return module != null;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		foreach (IUpdatablePlayableModule updatableModule in m_UpdatableModules)
		{
			updatableModule.OnWorldUpdate(deltaTime);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		foreach (IUpdatablePlayableModule updatableModule in m_UpdatableModules)
		{
			updatableModule.OnUpdate(deltaTime);
		}
	}

	public void OnRenderUpdate(float deltaTime)
	{
		foreach (IUpdatablePlayableModule updatableModule in m_UpdatableModules)
		{
			updatableModule.OnRenderUpdate(deltaTime);
		}
	}

	private IPlayableModule AddPlayableModuleInternal(IPlayableModule module)
	{
		if (module.isUnique)
		{
			foreach (IPlayableModule module2 in m_Modules)
			{
				if (module2.GetType() == module.GetType())
				{
					ClassManager.Free(module);
					return null;
				}
			}
		}
		module.playableUnit = playableUnit;
		m_Modules.Add(module);
		if (module is IUpdatablePlayableModule item)
		{
			m_UpdatableModules.Add(item);
		}
		module.OnCreate();
		if (AzurWorld.PlayableUnitMgr.IsPlayableRunning(playableUnit.id))
		{
			if (module is ISelfInitFromParam { isInitialized: false } selfInitFromParam)
			{
				selfInitFromParam.InitializeFromParam();
			}
			module.OnPlayableStart();
		}
		return module;
	}

	private void RecycleModules()
	{
		for (int num = m_Modules.Count - 1; num >= 0; num--)
		{
			IPlayableModule obj = m_Modules.get_Item(num);
			try
			{
				ClassManager.Free(obj);
			}
			catch (Exception ex)
			{
				MJLog.LogException(ex, ELogModule.Playable);
			}
			m_Modules.RemoveAt(num);
		}
		m_UpdatableModules.Clear();
	}
}
