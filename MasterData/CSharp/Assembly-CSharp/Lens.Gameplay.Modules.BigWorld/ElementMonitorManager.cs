using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementMonitorManager : Singleton<ElementMonitorManager>
{
	public struct ExecuteFuncList(Predicate<ElementSnapshot> func1, Action<ElementSnapshot> func2, Action<ElementSnapshot> func3 = null, bool singleCall = false)
	{
		public int uniqueId = ++m_flowId;

		public Predicate<ElementSnapshot> checkFunc = func1;

		public Action<ElementSnapshot> cbAddFunc = func2;

		public Action<ElementSnapshot> cbRemoveFunc = func3;

		public List<ulong> addElement = new List<ulong>();

		public List<ulong> removeElement = new List<ulong>();

		public bool callOnce = singleCall;
	}

	private struct StackPointEvent
	{
		public int entityId;

		public ulong elementUniqueId;

		public StackElement element;

		public int oldPoint;

		public int newPoint;

		public bool isBurst;

		public bool isExecute;
	}

	private struct StackPointListener
	{
		public ulong elementUniqueId;

		public Action<StackElement, int, int> onChange;

		public Action<StackElement, int, int> onBurst;

		public Action<StackElement> onExecute;
	}

	private struct UIEventRecord
	{
		public int entityId;

		public EUIEventType type;

		public BaseEventArgs args;
	}

	private static ElementSnapshot m_defaultParams = default;

	private static int m_flowId = 0;

	private static Dictionary<ulong, ElementSnapshot> m_addElementList = new Dictionary<ulong, ElementSnapshot>(50);

	private static Dictionary<ulong, ElementSnapshot> m_removeElementList = new Dictionary<ulong, ElementSnapshot>(50);

	private static Dictionary<int, List<ExecuteFuncList>> m_elementEventList = new Dictionary<int, List<ExecuteFuncList>>(20);

	private static readonly List<int> m_processingKeys = new List<int>(20);

	private static readonly List<StackPointEvent> m_stackPointEvents = new List<StackPointEvent>(16);

	private static readonly Dictionary<int, List<StackPointListener>> m_stackPointListeners = new Dictionary<int, List<StackPointListener>>(8);

	private static readonly List<UIEventRecord> m_uiEventQueue = new List<UIEventRecord>(32);

	public override void LateUpdate()
	{
		base.LateUpdate();
		DispatchElementEvents();
		DispatchStackPointEvents();
		DispatchUIEvents();
	}

	private void DispatchElementEvents()
	{
		m_processingKeys.Clear();
		foreach (int key in m_elementEventList.Keys)
		{
			m_processingKeys.Add(key);
		}
		foreach (int processingKey in m_processingKeys)
		{
			if (!m_elementEventList.TryGetValue(processingKey, out var value))
			{
				continue;
			}
			EntityHandle entity = EntityManager.GetEntity(processingKey);
			if (entity == null || !entity.IsValid())
			{
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				ExecuteFuncList executeFuncList = value.get_Item(i);
				try
				{
					if (executeFuncList.callOnce)
					{
						if (executeFuncList.addElement.Count > 0)
						{
							executeFuncList.cbAddFunc(m_defaultParams);
						}
						if (executeFuncList.cbRemoveFunc != null && executeFuncList.removeElement.Count > 0)
						{
							executeFuncList.cbRemoveFunc(m_defaultParams);
						}
						continue;
					}
					foreach (ulong item in executeFuncList.addElement)
					{
						if (m_addElementList.TryGetValue(item, out var value2))
						{
							executeFuncList.cbAddFunc(value2);
						}
					}
					if (executeFuncList.cbRemoveFunc == null)
					{
						continue;
					}
					foreach (ulong item2 in executeFuncList.removeElement)
					{
						if (m_removeElementList.TryGetValue(item2, out var value3))
						{
							executeFuncList.cbRemoveFunc(value3);
						}
					}
				}
				catch (Exception arg)
				{
					MJLog.LogError("<color=red><b>【异步UI事件报错】</b></color> ElementMonitorManager.DispatchElementEvents\n{0}", arg);
				}
				finally
				{
					executeFuncList.addElement.Clear();
					executeFuncList.removeElement.Clear();
				}
			}
		}
		m_addElementList.Clear();
		m_removeElementList.Clear();
	}

	public override void Reset()
	{
		base.Reset();
		m_defaultParams = default;
		m_flowId = 0;
		m_addElementList.Clear();
		m_removeElementList.Clear();
		m_elementEventList.Clear();
		ResetStackPointData();
		ResetUIEventData();
	}

	public static int RegisterCheck(int entityId, Predicate<ElementSnapshot> checkFunc, Action<ElementSnapshot> addFunc, Action<ElementSnapshot> removeFunc = null, bool callOnce = false)
	{
		ExecuteFuncList item = new ExecuteFuncList(checkFunc, addFunc, removeFunc, callOnce);
		if (m_elementEventList.TryGetValue(entityId, out var value))
		{
			value.Add(item);
		}
		else
		{
			m_elementEventList.Add(entityId, new List<ExecuteFuncList>());
			m_elementEventList.get_Item(entityId).Add(item);
		}
		return item.uniqueId;
	}

	public static int RegisterCheckForLua(int entityId, Action addFunc, Action removeFunc = null)
	{
		Action<ElementSnapshot> addFunc2 = ((addFunc != null) ? ((Action<ElementSnapshot>)((ElementSnapshot _) =>
		{
			addFunc();
		})) : null);
		Action<ElementSnapshot> removeFunc2 = ((removeFunc != null) ? ((Action<ElementSnapshot>)((ElementSnapshot _) =>
		{
			removeFunc();
		})) : null);
		return RegisterCheck(entityId, (ElementSnapshot _) => true, addFunc2, removeFunc2, callOnce: true);
	}

	public static void UnRegisterCheck(int entityId, int uniqueId)
	{
		if (m_elementEventList.TryGetValue(entityId, out var value))
		{
			value.RemoveAll((ExecuteFuncList item) => item.uniqueId == uniqueId);
			if (value.Count == 0)
			{
				m_elementEventList.Remove(entityId);
			}
		}
	}

	public static void AddElement(int entityId, BaseElement element)
	{
		if (!m_elementEventList.TryGetValue(entityId, out var value))
		{
			return;
		}
		ElementSnapshot elementSnapshot = new ElementSnapshot(entityId, element);
		foreach (ExecuteFuncList item in value)
		{
			if (item.checkFunc(elementSnapshot))
			{
				item.addElement.Add(element.uniqueId);
				m_addElementList.TryAdd(element.uniqueId, elementSnapshot);
			}
		}
	}

	public static void RemoveElement(int entityId, BaseElement element)
	{
		if (!m_elementEventList.TryGetValue(entityId, out var value))
		{
			return;
		}
		ElementSnapshot elementSnapshot = new ElementSnapshot(entityId, element);
		if (m_addElementList.Remove(element.uniqueId))
		{
			foreach (ExecuteFuncList item in value)
			{
				item.addElement.Remove(element.uniqueId);
			}
			return;
		}
		foreach (ExecuteFuncList item2 in value)
		{
			if (item2.checkFunc(elementSnapshot))
			{
				item2.removeElement.Add(element.uniqueId);
				m_removeElementList.TryAdd(element.uniqueId, elementSnapshot);
			}
		}
	}

	private static void DispatchStackPointEvents()
	{
		for (int i = 0; i < m_stackPointEvents.Count; i++)
		{
			StackPointEvent stackPointEvent = m_stackPointEvents.get_Item(i);
			if (!m_stackPointListeners.TryGetValue(stackPointEvent.entityId, out var value))
			{
				continue;
			}
			for (int j = 0; j < value.Count; j++)
			{
				StackPointListener stackPointListener = value.get_Item(j);
				if (stackPointListener.elementUniqueId != stackPointEvent.elementUniqueId)
				{
					continue;
				}
				try
				{
					if (stackPointEvent.isExecute)
					{
						stackPointListener.onExecute?.Invoke(stackPointEvent.element);
					}
					else if (stackPointEvent.isBurst)
					{
						stackPointListener.onBurst?.Invoke(stackPointEvent.element, stackPointEvent.oldPoint, stackPointEvent.newPoint);
					}
					else
					{
						stackPointListener.onChange?.Invoke(stackPointEvent.element, stackPointEvent.oldPoint, stackPointEvent.newPoint);
					}
				}
				catch (Exception arg)
				{
					MJLog.LogError("<color=red><b>【异步UI事件报错】</b></color> ElementMonitorManager.DispatchStackPointEvents\n{0}", arg);
				}
			}
		}
		m_stackPointEvents.Clear();
	}

	private static void ResetStackPointData()
	{
		m_stackPointEvents.Clear();
		m_stackPointListeners.Clear();
	}

	public static void NotifyStackPointChange(int entityId, StackElement element, int oldPoint, int newPoint, bool isBurst)
	{
		m_stackPointEvents.Add(new StackPointEvent
		{
			entityId = entityId,
			elementUniqueId = element.uniqueId,
			element = element,
			oldPoint = oldPoint,
			newPoint = newPoint,
			isBurst = isBurst,
			isExecute = false
		});
	}

	public static void NotifyStackExecute(int entityId, StackElement element)
	{
		m_stackPointEvents.Add(new StackPointEvent
		{
			entityId = entityId,
			elementUniqueId = element.uniqueId,
			element = element,
			isExecute = true
		});
	}

	public static void RegisterStackPointListener(int entityId, ulong elementUniqueId, Action<StackElement, int, int> onChange, Action<StackElement, int, int> onBurst, Action<StackElement> onExecute = null)
	{
		if (!m_stackPointListeners.TryGetValue(entityId, out var value))
		{
			value = new List<StackPointListener>(4);
			m_stackPointListeners.Add(entityId, value);
		}
		value.Add(new StackPointListener
		{
			elementUniqueId = elementUniqueId,
			onChange = onChange,
			onBurst = onBurst,
			onExecute = onExecute
		});
	}

	public static void UnregisterStackPointListener(int entityId, ulong elementUniqueId)
	{
		if (m_stackPointListeners.TryGetValue(entityId, out var value))
		{
			value.RemoveAll((StackPointListener l) => l.elementUniqueId == elementUniqueId);
			if (value.Count == 0)
			{
				m_stackPointListeners.Remove(entityId);
			}
		}
	}

	public static void EnqueueUIEvent(int entityId, EUIEventType type, BaseEventArgs args)
	{
		m_uiEventQueue.Add(new UIEventRecord
		{
			entityId = entityId,
			type = type,
			args = args
		});
	}

	private static void DispatchUIEvents()
	{
		if (m_uiEventQueue.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_uiEventQueue.Count; i++)
		{
			UIEventRecord uIEventRecord = m_uiEventQueue.get_Item(i);
			EntityHandle entity = EntityManager.GetEntity(uIEventRecord.entityId);
			if (entity == null || !entity.IsValid())
			{
				if (uIEventRecord.args != null)
				{
					ClassManager.Free(uIEventRecord.args);
				}
				continue;
			}
			try
			{
				entity.entity.handler?.uiEventHandler?.Invoke(uIEventRecord.type, uIEventRecord.args);
			}
			catch (Exception arg)
			{
				MJLog.LogError("<color=red><b>【异步UI事件报错】</b></color> ElementMonitorManager.DispatchUIEvents\n{0}", arg);
			}
			if (uIEventRecord.args != null)
			{
				ClassManager.Free(uIEventRecord.args);
			}
		}
		m_uiEventQueue.Clear();
	}

	private static void ResetUIEventData()
	{
		if (Macro.SKILL_OPT_VALUE)
		{
			for (int i = 0; i < m_uiEventQueue.Count; i++)
			{
				if (m_uiEventQueue.get_Item(i).args != null)
				{
					ClassManager.Free(m_uiEventQueue.get_Item(i).args);
				}
			}
		}
		m_uiEventQueue.Clear();
	}
}
