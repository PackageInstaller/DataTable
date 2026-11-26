using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class UIEntityRegistry : Singleton<UIEntityRegistry>
{
	private static HashSet<IUIEntity> m_entityMap = new HashSet<IUIEntity>(256);

	private static UpdateSystem m_updateSystem = new UpdateSystem();

	private float m_LastUpdateTime;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_LastUpdateTime = 0f;
		LogicUpdateCtrl.Instance.AddRenderUpdate(Update, "CSharpUIEntity.Update");
	}

	public override void Update()
	{
		float deltaTime = Time.time - m_LastUpdateTime;
		if (m_LastUpdateTime == 0f)
		{
			deltaTime = Time.deltaTime;
		}
		m_updateSystem.OnUpdate(deltaTime);
		m_LastUpdateTime = Time.time;
	}

	private static IUIEntity Acquire(Type referenceType, IUIEntity parent = null)
	{
		IUIEntity iUIEntity = ((!typeof(IClass).IsAssignableFrom(referenceType)) ? (Activator.CreateInstance(referenceType) as IUIEntity) : (ClassManager.Get(referenceType) as IUIEntity));
		iUIEntity.parent = parent;
		return iUIEntity;
	}

	private static void Release(IUIEntity ui)
	{
		if (ui != null)
		{
			if (ui is IDestroy destroy)
			{
				destroy.Destroy();
			}
			if (ui is IClass obj)
			{
				ClassManager.Free(obj);
			}
			ui.parent = null;
		}
	}

	public static T CreateAndAddEntity<T>(IUIEntity parent = null) where T : class, IUIEntity
	{
		return CreateAndAddEntity(typeof(T), parent) as T;
	}

	public static T CreateAndAddEntity<T, T1>(T1 p1, IUIEntity parent = null) where T : class, IUIEntity
	{
		return CreateAndAddEntity(typeof(T), p1, parent) as T;
	}

	public static T CreateAndAddEntity<T, T1, T2>(T1 p1, T2 p2, IUIEntity parent = null) where T : class, IUIEntity
	{
		return CreateAndAddEntity(typeof(T), p1, p2, parent) as T;
	}

	public static IUIEntity CreateAndAddEntity(Type type, IUIEntity parent = null)
	{
		IUIEntity iUIEntity = Acquire(type, parent);
		AddEntity(iUIEntity);
		if (iUIEntity is IUISystem system)
		{
			system.SystemInitialize();
		}
		return iUIEntity;
	}

	public static IUIEntity CreateAndAddEntity<T1>(Type type, T1 p1, IUIEntity parent = null)
	{
		IUIEntity iUIEntity = Acquire(type, parent);
		AddEntity(iUIEntity);
		if (iUIEntity is IUISystem system)
		{
			system.SystemInitialize(p1);
		}
		return iUIEntity;
	}

	public static IUIEntity CreateAndAddEntity<T1, T2>(Type type, T1 p1, T2 p2, IUIEntity parent = null)
	{
		IUIEntity iUIEntity = Acquire(type, parent);
		AddEntity(iUIEntity);
		if (iUIEntity is IUISystem system)
		{
			system.SystemInitialize(p1, p2);
		}
		return iUIEntity;
	}

	public static void ReleaseAndRemoveEntity(IUIEntity entity)
	{
		Release(entity);
		RemoveEntity(entity);
	}

	public static bool Contains(IUIEntity entity)
	{
		if (entity != null)
		{
			return m_entityMap.Contains(entity);
		}
		return false;
	}

	private static void AddEntity(IUIEntity ui)
	{
		m_entityMap.Add(ui);
		AddUpdateSystem(ui);
	}

	private static void RemoveEntity(IUIEntity ui)
	{
		m_entityMap.Remove(ui);
		RemoveUpdateSystem(ui);
	}

	public static void AddUpdateSystem(IUIEntity ui)
	{
		if (ui is IUpdateSystem system)
		{
			m_updateSystem.Add(ui, system);
		}
	}

	public static void RemoveUpdateSystem(IUIEntity entity)
	{
		if (entity is IUpdateSystem system)
		{
			m_updateSystem.Remove(entity, system);
		}
	}

	public static void RunBevSystem(IUIEntity entity, EUIStatus status)
	{
		if (!(entity is IUISystem system))
		{
			return;
		}
		system.SystemBev(status);
		if (!(entity is UIEntity uIEntity))
		{
			return;
		}
		if (uIEntity.components != null)
		{
			foreach (KeyValuePair<Type, UIComponent> component in uIEntity.components)
			{
				try
				{
					RunBevSystem(component.Value, status);
				}
				catch (Exception ex)
				{
					MJLog.LogError("RunBevSystem Error: {0}", ex.ToString(), ELogModule.UIMgr);
				}
			}
		}
		if (uIEntity.multiComponents != null)
		{
			foreach (KeyValuePair<int, Dictionary<Type, UIComponent>> multiComponent in uIEntity.multiComponents)
			{
				foreach (KeyValuePair<Type, UIComponent> item in multiComponent.Value)
				{
					try
					{
						RunBevSystem(item.Value, status);
					}
					catch (Exception ex2)
					{
						MJLog.LogError("RunBevSystem Error: {0}", ex2.ToString(), ELogModule.UIMgr);
					}
				}
			}
		}
		if (uIEntity.modules != null)
		{
			foreach (KeyValuePair<Type, UIEntity> module in uIEntity.modules)
			{
				try
				{
					RunBevSystem(module.Value, status);
				}
				catch (Exception ex3)
				{
					MJLog.LogError("RunBevSystem Error: {0}", ex3.ToString(), ELogModule.UIMgr);
				}
			}
		}
		if (uIEntity.multiModules != null)
		{
			foreach (KeyValuePair<int, Dictionary<Type, UIEntity>> multiModule in uIEntity.multiModules)
			{
				foreach (KeyValuePair<Type, UIEntity> item2 in multiModule.Value)
				{
					try
					{
						RunBevSystem(item2.Value, status);
					}
					catch (Exception ex4)
					{
						MJLog.LogError("RunBevSystem Error: {0}", ex4.ToString(), ELogModule.UIMgr);
					}
				}
			}
		}
		if (uIEntity.moduleCtrl == null || uIEntity.moduleCtrl.curModules == null)
		{
			return;
		}
		uIEntity.moduleCtrl.status = status;
		foreach (KeyValuePair<string, UISubModule> curModule in uIEntity.moduleCtrl.curModules)
		{
			try
			{
				RunBevSystem(curModule.Value.script, status);
			}
			catch (Exception ex5)
			{
				MJLog.LogError("RunBevSystem Error: {0}", ex5.ToString(), ELogModule.UIMgr);
			}
		}
	}

	public static void RunTransitionSystem(IUIEntity entity, EUITransitionType type)
	{
		if (!(entity is UIEntity uIEntity))
		{
			return;
		}
		if (entity is UIModule { transition: not null } uIModule)
		{
			uIModule.transition.PlayTransition(type).Forget();
		}
		if (uIEntity.modules != null)
		{
			foreach (KeyValuePair<Type, UIEntity> module in uIEntity.modules)
			{
				RunTransitionSystem(module.Value, type);
			}
		}
		if (uIEntity.multiModules != null)
		{
			foreach (KeyValuePair<int, Dictionary<Type, UIEntity>> multiModule in uIEntity.multiModules)
			{
				foreach (KeyValuePair<Type, UIEntity> item in multiModule.Value)
				{
					RunTransitionSystem(item.Value, type);
				}
			}
		}
		if (uIEntity.moduleCtrl == null || uIEntity.moduleCtrl.curModules == null)
		{
			return;
		}
		foreach (KeyValuePair<string, UISubModule> curModule in uIEntity.moduleCtrl.curModules)
		{
			if (curModule.Value.isActive)
			{
				RunTransitionSystem(curModule.Value.script, type);
			}
		}
	}

	public static void RunTopBarRefreshSystem(IUIEntity entity)
	{
		if (!(entity is UIEntity uIEntity))
		{
			return;
		}
		if (entity is ITopBarRefreshSystem topBarRefreshSystem)
		{
			topBarRefreshSystem.OnTopBarRefresh();
		}
		if (uIEntity.modules != null)
		{
			foreach (KeyValuePair<Type, UIEntity> module in uIEntity.modules)
			{
				RunTopBarRefreshSystem(module.Value);
			}
		}
		if (uIEntity.multiModules != null)
		{
			foreach (KeyValuePair<int, Dictionary<Type, UIEntity>> multiModule in uIEntity.multiModules)
			{
				foreach (KeyValuePair<Type, UIEntity> item in multiModule.Value)
				{
					RunTopBarRefreshSystem(item.Value);
				}
			}
		}
		if (uIEntity.moduleCtrl == null || uIEntity.moduleCtrl.curModules == null)
		{
			return;
		}
		foreach (KeyValuePair<string, UISubModule> curModule in uIEntity.moduleCtrl.curModules)
		{
			if (curModule.Value.isActive)
			{
				RunTopBarRefreshSystem(curModule.Value.script);
			}
		}
	}

	public static void ChangeModUpdateInterval(int interval)
	{
		m_updateSystem.ChangeModUpdateInterval(interval);
	}
}
