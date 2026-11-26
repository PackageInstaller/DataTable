using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Lens.Framework;
using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

public class BehaviorTree : IBehaviorTree, IClass
{
	protected enum InfoType
	{
		Run,
		Abort,
		Reevaluate
	}

	protected struct Info
	{
		public InfoType type;

		public int id;
	}

	public static bool GLOBAL_AI_ENABLED = true;

	protected MyFloat m_interval = MyFloat.Zero;

	protected const int MaximumExecution = 1024;

	protected static int count = 0;

	protected MyFloat m_time;

	protected List<ITask> m_tasks = new List<ITask>(64);

	private object m_owner;

	protected int currentFrame;

	protected bool isFinish;

	public Action OnBeforeUpdateHandler;

	protected int executedCount;

	protected List<Info> stack = new List<Info>();

	private BlackBoard m_blackBoard;

	public bool Enabled { get; set; } = true;

	public virtual MyFloat time => m_time;

	public virtual int LastUpdateFrame => currentFrame;

	public MyFloat Interval => m_interval;

	public List<ITask> Tasks => m_tasks;

	public object Owner => m_owner;

	public BlackBoard BlackBoard => m_blackBoard;

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected event Action<ITask> OnTaskUpdateHandler;

	public void Initialize(BaseBehaviorData baseData, Dictionary<string, MyFloat> treeParams)
	{
		BehaviorData behaviorData = baseData as BehaviorData;
		if (m_blackBoard == null)
		{
			m_blackBoard = new BlackBoard();
		}
		isFinish = false;
		for (int i = 0; i < behaviorData.tasks.Length; i++)
		{
			BehaviorData.TaskData taskData = behaviorData.tasks[i] as BehaviorData.TaskData;
			if (treeParams != null && taskData.treeParamsNames != null)
			{
				foreach (KeyValuePair<string, string> treeParamsName in taskData.treeParamsNames)
				{
					if (treeParams.ContainsKey(treeParamsName.Value))
					{
						taskData.param[treeParamsName.Key] = treeParams.get_Item(treeParamsName.Value);
					}
					else
					{
						LogManager.LogError(taskData.className + " 无法从行为树上找到参数: " + treeParamsName.Value);
					}
				}
			}
			if (!(ClassManagerExtension.Get(taskData.className) is ITask task))
			{
				LogManager.LogError("行为树加载了不存在的节点 - " + taskData.className);
				return;
			}
			if (taskData.id != i)
			{
				AliveEntity aliveEntity = m_owner as AliveEntity;
				LogManager.LogError("单位 - " + aliveEntity.data.configName + " - 行为树: " + aliveEntity.data.aiPath + ": 转换 ID出错");
			}
			task.id = i;
			task.taskType = (ETaskType)taskData.taskType;
			task.lastResult = ETaskResult.None;
			task.isReevaluating = false;
			task.lastExecuteTime = 0f;
			task.abortableSiblings = taskData.abortableSiblings;
			if (task.taskType == ETaskType.Composite)
			{
				CompositeTask compositeTask = (CompositeTask)task;
				compositeTask.childIndex = -1;
				compositeTask.abortType = (ECompositeAbortType)taskData.abortType;
				compositeTask.Parse(taskData.param);
			}
			else if (task.taskType == ETaskType.Decorator)
			{
				((DecoratorTask)task).Parse(taskData.param);
			}
			else
			{
				((LeafTask)task).Parse(taskData.param);
				if (taskData.stringParam != null)
				{
					((LeafTask)task).ParseString(taskData.stringParam);
				}
			}
			m_tasks.Add(task);
		}
		for (int j = 0; j < behaviorData.tasks.Length; j++)
		{
			ITask task2 = m_tasks.get_Item(j);
			BaseTaskData baseTaskData = behaviorData.tasks[j];
			if (baseTaskData.children != null)
			{
				ITask task3 = task2;
				if (task3.children == null)
				{
					List<ITask> list = (task3.children = new List<ITask>());
				}
				task2.children.Clear();
				for (int k = 0; k < baseTaskData.children.Length; k++)
				{
					task2.children.Add(m_tasks.get_Item(baseTaskData.children[k]));
				}
			}
		}
		m_time = TimeManager.globalTime.ToFloat() + RandomUtility.Range(MyFloat.Zero, m_interval);
		count++;
	}

	public void SetInterval(MyFloat interval)
	{
		m_interval = interval;
	}

	public void SetOwner(object owner)
	{
		m_owner = owner;
		for (int i = 0; i < m_tasks.Count; i++)
		{
			if (m_tasks.get_Item(i) is LeafTask)
			{
				((LeafTask)m_tasks.get_Item(i)).owner = owner;
				((LeafTask)m_tasks.get_Item(i)).tree = this;
			}
		}
	}

	public void TurnOff()
	{
		Enabled = false;
		foreach (ITask task in m_tasks)
		{
			if (task.lastResult == ETaskResult.Running)
			{
				task.OnFinish();
				task.lastResult = ETaskResult.None;
			}
		}
	}

	void IClass.OnReset()
	{
		for (int i = 0; i < m_tasks.Count; i++)
		{
			ClassManager.Free(m_tasks.get_Item(i) as IBattleTask);
		}
		m_tasks.Clear();
		m_time = 0;
		OnTaskUpdateHandler = null;
		OnBeforeUpdateHandler = null;
		m_blackBoard?.Clear();
	}

	public virtual void Update()
	{
		if (Enabled && GLOBAL_AI_ENABLED && TimeManager.globalTime - m_time > m_interval && !isFinish)
		{
			m_time += m_interval;
			OnBeforeUpdateHandler?.Invoke();
			executedCount = 0;
			stack.Clear();
			isFinish = Run(m_tasks.get_Item(0)) != ETaskResult.Running;
		}
	}

	protected ETaskResult Run(ITask task)
	{
		executedCount++;
		stack.Add(new Info
		{
			type = InfoType.Run,
			id = task.id
		});
		if (executedCount >= 1024)
		{
			PrintError();
			return ETaskResult.Successed;
		}
		if (task.lastResult != ETaskResult.Running)
		{
			task.OnEnter();
		}
		switch (task.taskType)
		{
		case ETaskType.Composite:
		{
			CompositeTask compositeTask = (CompositeTask)task;
			if (compositeTask.lastResult != ETaskResult.Running)
			{
				compositeTask.childIndex = 0;
			}
			else if ((compositeTask.abortType == ECompositeAbortType.Self || compositeTask.abortType == ECompositeAbortType.Both) && Reevaluate(compositeTask, ECompositeAbortType.Self))
			{
				Abort(compositeTask);
				TaskStatus(compositeTask);
				return ETaskResult.Aborted;
			}
			if (compositeTask.CanRunParallelChildren())
			{
				compositeTask.childIndex = -1;
				compositeTask.MoveNext();
				if (compositeTask.childIndex >= compositeTask.children.Count)
				{
					break;
				}
			}
			task.lastResult = ETaskResult.None;
			do
			{
				ITask task2 = compositeTask.children.get_Item(compositeTask.childIndex);
				if (task2.lastResult == ETaskResult.Running)
				{
					int[] abortableSiblings = task2.abortableSiblings;
					if (abortableSiblings != null)
					{
						int num = -1;
						int[] array = abortableSiblings;
						foreach (int num2 in array)
						{
							if (Reevaluate(compositeTask.children.get_Item(num2), ECompositeAbortType.LowerPriority))
							{
								num = num2;
								break;
							}
						}
						if (num != -1)
						{
							Abort(task2);
							compositeTask.childIndex = num;
							task2 = compositeTask.children.get_Item(num);
						}
					}
				}
				ETaskResult childResult = Run(task2);
				compositeTask.lastResult = compositeTask.Execute(childResult);
			}
			while (compositeTask.MoveNext());
			break;
		}
		case ETaskType.Decorator:
			if (task is CombinedCondition)
			{
				task.lastResult = ETaskResult.None;
				foreach (ITask child in task.children)
				{
					if (!(child is LeafCondition) && !(child is CombinedCondition))
					{
						LogManager.LogError($"Group节点{task.id}的子节点{child.id}不是Condition或CombinedCondition节点");
						break;
					}
					ETaskResult childResult = Run(child);
					task.lastResult = task.Execute(childResult);
				}
			}
			else
			{
				ETaskResult childResult = Run(task.children.get_Item(0));
				if (childResult == ETaskResult.Running || childResult == ETaskResult.Aborted)
				{
					task.lastResult = childResult;
				}
				else
				{
					task.lastResult = task.Execute(childResult);
				}
			}
			break;
		case ETaskType.Leaf:
			task.lastResult = task.Execute(task.lastResult);
			break;
		}
		TaskStatus(task);
		if (task.lastResult != ETaskResult.Running)
		{
			task.OnFinish();
		}
		return task.lastResult;
	}

	private void Abort(ITask task)
	{
		executedCount++;
		stack.Add(new Info
		{
			type = InfoType.Abort,
			id = task.id
		});
		if (executedCount >= 1024)
		{
			PrintError();
			return;
		}
		if (task.lastResult == ETaskResult.Running)
		{
			task.lastResult = ETaskResult.Aborted;
		}
		if (task.children != null)
		{
			foreach (ITask child in task.children)
			{
				if (child.lastResult == ETaskResult.Running)
				{
					Abort(child);
				}
			}
		}
		task.OnFinish();
	}

	private bool Reevaluate(ITask task, ECompositeAbortType abortType)
	{
		executedCount++;
		stack.Add(new Info
		{
			type = InfoType.Reevaluate,
			id = task.id
		});
		if (executedCount >= 1024)
		{
			PrintError();
			return false;
		}
		if (task.lastReevaluateTime == (float)currentFrame)
		{
			return task.lastReevaluateResult;
		}
		if (task is CombinedCondition combinedCondition)
		{
			ETaskResult lastResult = task.lastResult;
			combinedCondition.OnEnter();
			foreach (ITask child in combinedCondition.children)
			{
				if (child is CombinedCondition)
				{
					Reevaluate(child, abortType);
				}
				else
				{
					if (!(child is LeafCondition))
					{
						LogManager.LogError($"Group节点{task.id}的子节点{child.id}不是Condition或CombinedCondition节点");
						return false;
					}
					child.OnEnter();
					child.lastResult = child.Execute(child.lastResult);
					TaskReevaluateStatus(child);
				}
				combinedCondition.lastResult = combinedCondition.Execute(child.lastResult);
			}
			task.lastReevaluateResult = lastResult != combinedCondition.lastResult;
		}
		else
		{
			switch (task.taskType)
			{
			case ETaskType.Composite:
			{
				CompositeTask compositeTask = (CompositeTask)task;
				if (compositeTask.abortType == ECompositeAbortType.None)
				{
					return false;
				}
				if (compositeTask.abortType != ECompositeAbortType.Both && compositeTask.abortType != abortType)
				{
					return false;
				}
				foreach (ITask child2 in compositeTask.children)
				{
					if (child2 is Havior)
					{
						if (child2.lastResult == ETaskResult.Running)
						{
							task.lastReevaluateResult = false;
							break;
						}
					}
					else if (child2.taskType != ETaskType.Composite || ((CompositeTask)child2).abortType == compositeTask.abortType)
					{
						task.lastReevaluateResult = Reevaluate(child2, abortType);
						if (task.lastReevaluateResult)
						{
							break;
						}
					}
				}
				break;
			}
			case ETaskType.Decorator:
			{
				ITask task2 = ((DecoratorTask)task).children.get_Item(0);
				while (task2.taskType == ETaskType.Decorator)
				{
					task2 = task2.children.get_Item(0);
				}
				if (task2.taskType == ETaskType.Composite)
				{
					ECompositeAbortType abortType2 = ((CompositeTask)task2).abortType;
					switch (abortType2)
					{
					case ECompositeAbortType.None:
						return false;
					default:
						if (abortType2 != abortType)
						{
							return false;
						}
						break;
					case ECompositeAbortType.Both:
						break;
					}
				}
				else if (task2.taskType == ETaskType.Leaf && task2 is Havior)
				{
					return false;
				}
				ITask task3 = task.children.get_Item(0);
				bool lastReevaluateResult = Reevaluate(task3, abortType);
				task.lastReevaluateResult = lastReevaluateResult;
				break;
			}
			case ETaskType.Leaf:
			{
				ETaskResult lastResult2 = task.lastResult;
				task.OnEnter();
				ETaskResult eTaskResult = (task.lastResult = task.Execute(lastResult2));
				task.lastReevaluateResult = lastResult2 != ETaskResult.None && lastResult2 != eTaskResult;
				break;
			}
			}
		}
		TaskReevaluateStatus(task);
		return task.lastReevaluateResult;
	}

	private void PrintError()
	{
		LogManager.LogError("行为树运行次数异常 —— " + (m_owner as Entity).data.aiPath);
		string text = "";
		foreach (Info item in stack)
		{
			text += $"{item.type}[{item.id}], ";
		}
		LogManager.LogError(text);
	}

	protected void TaskStatus(ITask task)
	{
		task.lastExecuteTime = TimeManager.globalTime;
		OnTaskUpdateHandler?.Invoke(task);
	}

	protected void TaskReevaluateStatus(ITask task)
	{
		task.lastReevaluateTime = TimeManager.globalTime;
		OnTaskUpdateHandler?.Invoke(task);
	}

	public void AddOnTaskExecuteHandler(Action<ITask> action)
	{
		OnTaskUpdateHandler += action;
	}

	public void ClearOnTaskExecuteHandler()
	{
		OnTaskUpdateHandler = null;
	}
}
