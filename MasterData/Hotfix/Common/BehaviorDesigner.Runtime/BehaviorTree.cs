using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime;

public class BehaviorTree : IDisposable
{
	public abstract class Task
	{
		[SerializedField]
		private int id = -1;

		[SerializedField]
		private string friendlyName = string.Empty;

		[SerializedField]
		private bool instant = true;

		private int referenceID = -1;

		[SerializedField]
		private NodeData nodeData;

		private BehaviorTree owner;

		private bool disabled;

		public NodeData NodeData
		{
			get
			{
				if (nodeData == null)
				{
					nodeData = new NodeData();
				}
				return nodeData;
			}
			set
			{
				nodeData = value;
			}
		}

		public BehaviorTree Owner
		{
			get
			{
				return owner;
			}
			set
			{
				owner = value;
			}
		}

		public int ID
		{
			get
			{
				return id;
			}
			set
			{
				id = value;
			}
		}

		public virtual string FriendlyName
		{
			get
			{
				return friendlyName;
			}
			set
			{
				friendlyName = value;
			}
		}

		public bool IsInstant
		{
			get
			{
				return instant;
			}
			set
			{
				instant = value;
			}
		}

		public int ReferenceID
		{
			get
			{
				return referenceID;
			}
			set
			{
				referenceID = value;
			}
		}

		public bool Disabled
		{
			get
			{
				return disabled;
			}
			set
			{
				disabled = value;
			}
		}

		public virtual void OnAwake()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnStart()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual TaskStatus OnUpdate()
		{
			return TaskStatus.Success;
		}

		public virtual void OnLateUpdate()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnFixedUpdate()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnEnd()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnPause(bool paused)
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnConditionalAbort()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual int GetPriority()
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public virtual float GetUtility()
		{
			return 0f;
		}

		public virtual void OnBehaviorRestart()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnBehaviorComplete()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnReset()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public virtual void OnDrawGizmos()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
	}

	public class ConditionalReevaluate
	{
		public int compositeIndex = -1;

		public int stackIndex = -1;

		public int index;

		public TaskStatus taskStatus;

		public void Initialize(int i, TaskStatus status, int stack, int composite)
		{
			index = i;
			taskStatus = status;
			stackIndex = stack;
			compositeIndex = composite;
		}
	}

	private static List<WeakReference> s_runningList;

	private static DateTime s_StartTime;

	internal static IAssetLoader behaviorSourceLoader;

	public static BehaviorTree breakpointTree;

	private string m_DisplayName = string.Empty;

	public bool logTaskChanges;

	private static List<int> conditionalParentIndexes;

	public List<Task> taskList = new List<Task>();

	public List<int> parentIndex = new List<int>();

	public List<List<int>> childrenIndex = new List<List<int>>();

	public List<int> relativeChildIndex = new List<int>();

	public List<Stack<int>> activeStack = new List<Stack<int>>();

	public List<TaskStatus> nonInstantTaskStatus = new List<TaskStatus>();

	public List<int> interruptionIndex = new List<int>();

	public List<TaskStatus> interruptionTaskStatus = new List<TaskStatus>();

	public List<ConditionalReevaluate> conditionalReevaluate = new List<ConditionalReevaluate>();

	public Dictionary<int, ConditionalReevaluate> conditionalReevaluateMap = new Dictionary<int, ConditionalReevaluate>();

	public List<int> parentReevaluate = new List<int>();

	public List<int> parentCompositeIndex = new List<int>();

	public List<List<int>> childConditionalIndex = new List<List<int>>();

	public int executionCount;

	public bool destroyBehavior;

	public string errorState;

	public BehaviorSource mBehaviorSource;

	public object DarKovBtComp;

	private TaskStatus executionStatus;

	public List<int> ListExecutedTaskIndex = new List<int>();

	private ExecutionsPerTickType executionsPerTick;

	private int maxTaskExecutionsPerTick = 100;

	private bool restartWhenComplete;

	private bool resetValuesOnRestart;

	private List<Dictionary<string, object>> defaultValues;

	private Dictionary<string, object> defaultVariableValues;

	public static BehaviorTree[] RunningTrees
	{
		get
		{
			lock (s_runningList)
			{
				s_runningList.RemoveAll((WeakReference reference) => reference.Target == null);
				BehaviorTree[] array = new BehaviorTree[s_runningList.Count];
				for (int num = 0; num < s_runningList.Count; num++)
				{
					array[num] = s_runningList.get_Item(num).Target as BehaviorTree;
				}
				return array;
			}
		}
	}

	public static float RealtimeSinceStartup => (float)(DateTime.Now - s_StartTime).TotalSeconds;

	public string displayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			if (!m_DisplayName.Equals(value))
			{
				m_DisplayName = value;
				RunningTreesChanged?.Invoke();
			}
		}
	}

	public TaskStatus ExecutionStatus
	{
		get
		{
			return executionStatus;
		}
		set
		{
			executionStatus = value;
		}
	}

	public int MaxTaskExecutionsPerTick
	{
		get
		{
			return maxTaskExecutionsPerTick;
		}
		set
		{
			maxTaskExecutionsPerTick = value;
		}
	}

	public bool RestartWhenComplete
	{
		get
		{
			return restartWhenComplete;
		}
		set
		{
			restartWhenComplete = value;
		}
	}

	public bool ResetValuesOnRestart
	{
		get
		{
			return resetValuesOnRestart;
		}
		set
		{
			resetValuesOnRestart = value;
		}
	}

	public static event System.Action RunningTreesChanged;

	public static event System.Action OnTaskBreakpoint;

	static BehaviorTree()
	{
		s_runningList = new List<WeakReference>();
		behaviorSourceLoader = new DefaultAssetLoader();
		conditionalParentIndexes = new List<int>();
		s_StartTime = DateTime.Now;
	}

	public static void SetAssetLoader(IAssetLoader assetLoader)
	{
		behaviorSourceLoader = assetLoader;
	}

	public void Initialize()
	{
		for (int num = childrenIndex.Count - 1; num > -1; num--)
		{
			ObjectPool.Return(childrenIndex.get_Item(num));
		}
		for (int num2 = activeStack.Count - 1; num2 > -1; num2--)
		{
			ObjectPool.Return(activeStack.get_Item(num2));
		}
		for (int num3 = childConditionalIndex.Count - 1; num3 > -1; num3--)
		{
			ObjectPool.Return(childConditionalIndex.get_Item(num3));
		}
		taskList.Clear();
		parentIndex.Clear();
		childrenIndex.Clear();
		relativeChildIndex.Clear();
		activeStack.Clear();
		nonInstantTaskStatus.Clear();
		interruptionIndex.Clear();
		interruptionTaskStatus.Clear();
		conditionalReevaluate.Clear();
		conditionalReevaluateMap.Clear();
		parentReevaluate.Clear();
		parentCompositeIndex.Clear();
		childConditionalIndex.Clear();
	}

	private void Restart()
	{
		if (logTaskChanges)
		{
			Logger.Log("Restarting " + mBehaviorSource.behaviorName);
		}
		RemoveChildConditionalReevaluate(-1);
		if (ResetValuesOnRestart)
		{
			ResetValues();
		}
		for (int i = 0; i < taskList.Count; i++)
		{
			taskList.get_Item(i).OnBehaviorRestart();
		}
		OnBehaviorRestarted();
		PushTask(0, 0);
	}

	public void RestartBehavior()
	{
		if (!IsBehaviorEnabled())
		{
			return;
		}
		TaskStatus status = TaskStatus.Success;
		for (int num = activeStack.Count - 1; num > -1; num--)
		{
			while (activeStack.get_Item(num).Count > 0)
			{
				int count = activeStack.get_Item(num).Count;
				PopTask(activeStack.get_Item(num).Peek(), num, ref status, popChildren: true, notifyOnEmptyStack: false);
				if (count == 1)
				{
					break;
				}
			}
		}
		ListExecutedTaskIndex.Clear();
		Restart();
	}

	public void DisableBehavior(TaskStatus status)
	{
		if (logTaskChanges)
		{
			Logger.Log("DisableBehavior " + mBehaviorSource.behaviorName);
		}
		for (int num = activeStack.Count - 1; num > -1; num--)
		{
			while (activeStack.get_Item(num).Count > 0)
			{
				int count = activeStack.get_Item(num).Count;
				PopTask(activeStack.get_Item(num).Peek(), num, ref status, popChildren: true, notifyOnEmptyStack: false);
				if (count == 1)
				{
					break;
				}
			}
		}
		RemoveChildConditionalReevaluate(-1);
		for (int i = 0; i < taskList.Count; i++)
		{
			taskList.get_Item(i).OnBehaviorComplete();
		}
		ExecutionStatus = status;
		OnBehaviorEnded();
		Initialize();
	}

	public void OnBehaviorRestarted()
	{
		Register();
	}

	public void OnBehaviorEnded()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > 2)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void Unregister()
	{
		lock (s_runningList)
		{
			bool flag = false;
			for (int i = 0; i < s_runningList.Count; i++)
			{
				if (s_runningList.get_Item(i).Target == this)
				{
					s_runningList.RemoveAt(i);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				OnRunningTreesChanged();
			}
		}
	}

	private void Register()
	{
		lock (s_runningList)
		{
			bool flag = false;
			foreach (WeakReference s_running in s_runningList)
			{
				if (s_running.Target == this)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				s_runningList.Add(new WeakReference(this));
				OnRunningTreesChanged();
			}
		}
	}

	public bool IsBehaviorEnabled()
	{
		return ExecutionStatus == TaskStatus.Running;
	}

	public void Update()
	{
		executionCount = 0;
		ReevaluateParentTasks();
		ReevaluateConditionalTasks();
		int count = activeStack.Count;
		for (int i = 0; i < count; i++)
		{
			TaskStatus status = interruptionTaskStatus.get_Item(i);
			int num;
			if (i < interruptionIndex.Count && (num = interruptionIndex.get_Item(i)) != -1)
			{
				interruptionIndex.set_Item(i, -1);
				while (activeStack.get_Item(i).Peek() != num)
				{
					int count2 = activeStack.get_Item(i).Count;
					PopTask(activeStack.get_Item(i).Peek(), i, ref status, popChildren: true);
					if (count2 == 1)
					{
						break;
					}
				}
				if (i < activeStack.Count && activeStack.get_Item(i).Count > 0 && taskList.get_Item(num) == taskList.get_Item(activeStack.get_Item(i).Peek()))
				{
					if (taskList.get_Item(num) is ParentTask parentTask)
					{
						status = parentTask.OverrideStatus();
					}
					PopTask(num, i, ref status, popChildren: true);
				}
			}
			int num2 = -1;
			while (status != TaskStatus.Running && i < activeStack.Count && activeStack.get_Item(i).Count > 0)
			{
				int num3 = activeStack.get_Item(i).Peek();
				if ((i < activeStack.Count && activeStack.get_Item(i).Count > 0 && num2 == activeStack.get_Item(i).Peek()) || !IsBehaviorEnabled())
				{
					break;
				}
				num2 = num3;
				status = RunTask(num3, i, status);
			}
		}
	}

	private TaskStatus RunTask(int taskIndex, int stackIndex, TaskStatus previousStatus)
	{
		Task task = taskList.get_Item(taskIndex);
		if (task == null)
		{
			return previousStatus;
		}
		ListExecutedTaskIndex.Add(taskIndex);
		if (task.Disabled)
		{
			if (logTaskChanges)
			{
				Logger.Log($"{mBehaviorSource}: Skip task {taskList.get_Item(taskIndex).FriendlyName} ({taskList.get_Item(taskIndex).GetType()}, index {taskIndex}) at stack index {stackIndex} (task disabled)");
			}
			if (parentIndex.get_Item(taskIndex) != -1)
			{
				ParentTask parentTask = taskList.get_Item(parentIndex.get_Item(taskIndex)) as ParentTask;
				if (!parentTask.CanRunParallelChildren())
				{
					parentTask.OnChildExecuted(TaskStatus.Inactive);
				}
				else
				{
					parentTask.OnChildExecuted(relativeChildIndex.get_Item(taskIndex), TaskStatus.Inactive);
					RemoveStack(stackIndex);
				}
			}
			return previousStatus;
		}
		if (!task.IsInstant && (nonInstantTaskStatus.get_Item(stackIndex) == TaskStatus.Failure || nonInstantTaskStatus.get_Item(stackIndex) == TaskStatus.Success))
		{
			TaskStatus status = nonInstantTaskStatus.get_Item(stackIndex);
			PopTask(taskIndex, stackIndex, ref status, popChildren: true);
			return status;
		}
		PushTask(taskIndex, stackIndex);
		if (breakpointTree != null)
		{
			return TaskStatus.Running;
		}
		TaskStatus status2 = ((!(task is ParentTask)) ? task.OnUpdate() : (task as ParentTask).OverrideStatus(RunParentTask(taskIndex, ref stackIndex, previousStatus)));
		if (status2 != TaskStatus.Running)
		{
			if (task.IsInstant)
			{
				PopTask(taskIndex, stackIndex, ref status2, popChildren: true);
			}
			else
			{
				nonInstantTaskStatus.set_Item(stackIndex, status2);
			}
		}
		return status2;
	}

	private TaskStatus RunParentTask(int taskIndex, ref int stackIndex, TaskStatus status)
	{
		ParentTask parentTask = taskList.get_Item(taskIndex) as ParentTask;
		if (!parentTask.CanRunParallelChildren() || parentTask.OverrideStatus(TaskStatus.Running) != TaskStatus.Running)
		{
			TaskStatus taskStatus = TaskStatus.Inactive;
			int num = stackIndex;
			int num2 = -1;
			while (parentTask.CanExecute() && (taskStatus != TaskStatus.Running || parentTask.CanRunParallelChildren()) && IsBehaviorEnabled() && childrenIndex.Count > taskIndex)
			{
				List<int> list = childrenIndex.get_Item(taskIndex);
				int num3 = parentTask.CurrentChildIndex();
				if ((executionsPerTick == ExecutionsPerTickType.NoDuplicates && num3 == num2) || (executionsPerTick == ExecutionsPerTickType.Count && executionCount >= maxTaskExecutionsPerTick))
				{
					if (executionsPerTick == ExecutionsPerTickType.Count)
					{
						Logger.LogWarning($"{mBehaviorSource.behaviorName}: More than the specified number of task executions per tick ({maxTaskExecutionsPerTick}) have executed, returning early.");
					}
					status = TaskStatus.Running;
					break;
				}
				num2 = num3;
				if (parentTask.CanRunParallelChildren())
				{
					activeStack.Add(ObjectPool.Get<Stack<int>>());
					interruptionIndex.Add(-1);
					interruptionTaskStatus.Add(TaskStatus.Failure);
					nonInstantTaskStatus.Add(TaskStatus.Inactive);
					stackIndex = activeStack.Count - 1;
					parentTask.OnChildStarted(num3);
				}
				else
				{
					parentTask.OnChildStarted();
				}
				status = (taskStatus = RunTask(list.get_Item(num3), stackIndex, status));
			}
			stackIndex = num;
		}
		return status;
	}

	public void Interrupt(Task task, TaskStatus interruptTaskStatus = TaskStatus.Failure)
	{
		Interrupt(task, task, interruptTaskStatus);
	}

	public void Interrupt(Task task, Task interruptionTask, TaskStatus interruptTaskStatus = TaskStatus.Failure)
	{
		if (!IsBehaviorEnabled())
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < taskList.Count; i++)
		{
			if (taskList.get_Item(i).ReferenceID == task.ReferenceID)
			{
				num = i;
				break;
			}
		}
		if (num <= -1)
		{
			return;
		}
		for (int j = 0; j < activeStack.Count; j++)
		{
			if (activeStack.get_Item(j).Count <= 0)
			{
				continue;
			}
			for (int num2 = activeStack.get_Item(j).Peek(); num2 != -1; num2 = parentIndex.get_Item(num2))
			{
				if (num2 == num)
				{
					interruptionIndex.set_Item(j, num);
					interruptionTaskStatus.set_Item(j, interruptTaskStatus);
					if (logTaskChanges)
					{
						Logger.Log($"{mBehaviorSource.behaviorName}: Interrupt task {task.FriendlyName} ({task.GetType()}) with index {num} at stack index {j}");
					}
					break;
				}
			}
		}
	}

	private void ReevaluateParentTasks()
	{
		for (int num = parentReevaluate.Count - 1; num > -1; num--)
		{
			int num2 = parentReevaluate.get_Item(num);
			if (taskList.get_Item(num2) is Decorator)
			{
				if (taskList.get_Item(num2).OnUpdate() == TaskStatus.Failure)
				{
					Interrupt(taskList.get_Item(num2), TaskStatus.Inactive);
				}
			}
			else if (taskList.get_Item(num2) is Composite)
			{
				Composite composite = taskList.get_Item(num2) as Composite;
				if (composite.OnReevaluationStarted())
				{
					int stackIndex = 0;
					TaskStatus status = RunParentTask(num2, ref stackIndex, TaskStatus.Inactive);
					composite.OnReevaluationEnded(status);
				}
			}
		}
	}

	private void ReevaluateConditionalTasks()
	{
		for (int i = 0; i < this.conditionalReevaluate.Count; i++)
		{
			if (this.conditionalReevaluate.get_Item(i).compositeIndex == -1)
			{
				continue;
			}
			int index = this.conditionalReevaluate.get_Item(i).index;
			TaskStatus taskStatus = taskList.get_Item(index).OnUpdate();
			if (taskStatus == this.conditionalReevaluate.get_Item(i).taskStatus)
			{
				continue;
			}
			if (logTaskChanges)
			{
				int num = parentCompositeIndex.get_Item(index);
				Logger.Log($"{mBehaviorSource.behaviorName}: Conditional abort with task {taskList.get_Item(num).FriendlyName} ({taskList.get_Item(num).GetType()}, index {num}) because of conditional task {taskList.get_Item(index).FriendlyName} ({taskList.get_Item(index).GetType()}, index {index}) with status {taskStatus}");
			}
			int compositeIndex = this.conditionalReevaluate.get_Item(i).compositeIndex;
			for (int num2 = activeStack.Count - 1; num2 > -1; num2--)
			{
				if (activeStack.get_Item(num2).Count > 0)
				{
					int num3 = activeStack.get_Item(num2).Peek();
					int num4 = FindLCA(index, num3);
					if (IsChild(num4, compositeIndex))
					{
						int count = activeStack.Count;
						while (num3 != -1 && num3 != num4 && activeStack.Count == count)
						{
							TaskStatus status = TaskStatus.Failure;
							taskList.get_Item(num3).OnConditionalAbort();
							PopTask(num3, num2, ref status, popChildren: false);
							num3 = parentIndex.get_Item(num3);
						}
					}
				}
			}
			for (int num5 = this.conditionalReevaluate.Count - 1; num5 > i - 1; num5--)
			{
				ConditionalReevaluate conditionalReevaluate = this.conditionalReevaluate.get_Item(num5);
				if (FindLCA(compositeIndex, conditionalReevaluate.index) == compositeIndex)
				{
					taskList.get_Item(this.conditionalReevaluate.get_Item(num5).index).NodeData.IsReevaluating = false;
					ObjectPool.Return(this.conditionalReevaluate.get_Item(num5));
					conditionalReevaluateMap.Remove(this.conditionalReevaluate.get_Item(num5).index);
					this.conditionalReevaluate.RemoveAt(num5);
				}
			}
			Composite composite = taskList.get_Item(parentCompositeIndex.get_Item(index)) as Composite;
			for (int num6 = i - 1; num6 > -1; num6--)
			{
				ConditionalReevaluate conditionalReevaluate2 = this.conditionalReevaluate.get_Item(num6);
				if (composite.AbortType == AbortType.LowerPriority && parentCompositeIndex.get_Item(conditionalReevaluate2.index) == parentCompositeIndex.get_Item(index))
				{
					taskList.get_Item(this.conditionalReevaluate.get_Item(num6).index).NodeData.IsReevaluating = false;
					this.conditionalReevaluate.get_Item(num6).compositeIndex = -1;
				}
				else if (parentCompositeIndex.get_Item(conditionalReevaluate2.index) == parentCompositeIndex.get_Item(index))
				{
					for (int j = 0; j < childrenIndex.get_Item(compositeIndex).Count; j++)
					{
						if (IsParentTask(childrenIndex.get_Item(compositeIndex).get_Item(j), conditionalReevaluate2.index))
						{
							int num7 = childrenIndex.get_Item(compositeIndex).get_Item(j);
							while (!(taskList.get_Item(num7) is Composite) && childrenIndex.get_Item(num7) != null)
							{
								num7 = childrenIndex.get_Item(num7).get_Item(0);
							}
							if (taskList.get_Item(num7) is Composite)
							{
								conditionalReevaluate2.compositeIndex = num7;
							}
							break;
						}
					}
				}
			}
			conditionalParentIndexes.Clear();
			for (int num8 = parentIndex.get_Item(index); num8 != compositeIndex; num8 = parentIndex.get_Item(num8))
			{
				conditionalParentIndexes.Add(num8);
			}
			if (conditionalParentIndexes.Count == 0)
			{
				conditionalParentIndexes.Add(parentIndex.get_Item(index));
			}
			(taskList.get_Item(compositeIndex) as ParentTask).OnConditionalAbort(relativeChildIndex.get_Item(conditionalParentIndexes.get_Item(conditionalParentIndexes.Count - 1)));
			for (int num9 = conditionalParentIndexes.Count - 1; num9 > -1; num9--)
			{
				ParentTask parentTask = taskList.get_Item(conditionalParentIndexes.get_Item(num9)) as ParentTask;
				if (num9 == 0)
				{
					parentTask.OnConditionalAbort(relativeChildIndex.get_Item(index));
				}
				else
				{
					parentTask.OnConditionalAbort(relativeChildIndex.get_Item(conditionalParentIndexes.get_Item(num9 - 1)));
				}
			}
		}
	}

	public void LateUpdate()
	{
		for (int num = activeStack.Count - 1; num > -1; num--)
		{
			int index = activeStack.get_Item(num).Peek();
			taskList.get_Item(index).OnLateUpdate();
		}
	}

	public void FixedUpdate()
	{
		for (int num = activeStack.Count - 1; num > -1; num--)
		{
			int index = activeStack.get_Item(num).Peek();
			taskList.get_Item(index).OnFixedUpdate();
		}
	}

	private BehaviorTree()
	{
	}

	public static BehaviorSource CreateSource(string path)
	{
		return behaviorSourceLoader.LoadBehaviorSource(path, null);
	}

	public static BehaviorTree Create(string path)
	{
		return Create(CreateSource(path));
	}

	public static BehaviorTree Create(byte[] source)
	{
		return Create(new BehaviorSource(source));
	}

	public static BehaviorTree Create(BehaviorSource source)
	{
		BehaviorTree behaviorTree = LoadBehavior(source);
		if (behaviorTree == null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(behaviorTree.errorState))
		{
			Logger.LogError(behaviorTree.errorState);
		}
		else
		{
			source.RootTask = behaviorTree.taskList.get_Item(0);
			behaviorTree.SaveResetValues(null);
			Stack<int> stack = ObjectPool.Get<Stack<int>>();
			stack.Clear();
			behaviorTree.activeStack.Add(stack);
			behaviorTree.interruptionIndex.Add(-1);
			behaviorTree.interruptionTaskStatus.Add(TaskStatus.Failure);
			behaviorTree.nonInstantTaskStatus.Add(TaskStatus.Inactive);
			if (behaviorTree.logTaskChanges)
			{
				for (int i = 0; i < behaviorTree.taskList.Count; i++)
				{
					Logger.Log($"Task {behaviorTree.taskList.get_Item(i).FriendlyName} ({behaviorTree.taskList.get_Item(i).GetType()}, index {i}) {behaviorTree.taskList.get_Item(i).GetHashCode()}");
				}
			}
			for (int j = 0; j < behaviorTree.taskList.Count; j++)
			{
				behaviorTree.taskList.get_Item(j).OnAwake();
			}
			if (behaviorTree.taskList.get_Item(0).Disabled)
			{
				return behaviorTree;
			}
			behaviorTree.ExecutionStatus = TaskStatus.Running;
			behaviorTree.PushTask(0, 0);
			behaviorTree.Register();
		}
		return behaviorTree;
	}

	private static BehaviorTree LoadBehavior(BehaviorSource source)
	{
		BehaviorTree behaviorTree = ObjectPool.Get<BehaviorTree>();
		Task rootTask = source.RootTask;
		if (rootTask == null)
		{
			behaviorTree.errorState = "The behavior \"" + source.behaviorName + "\" contains no root task. This behavior will be disabled.";
			return behaviorTree;
		}
		behaviorTree.Initialize();
		behaviorTree.mBehaviorSource = source;
		behaviorTree.parentIndex.Add(-1);
		behaviorTree.relativeChildIndex.Add(-1);
		behaviorTree.parentCompositeIndex.Add(-1);
		TaskAddData taskAddData = ObjectPool.Get<TaskAddData>();
		taskAddData.Initialize();
		bool hasExternalBehavior = false;
		switch (behaviorTree.AddToTaskList(rootTask, ref hasExternalBehavior, taskAddData))
		{
		case -6:
			Logger.LogError("The behavior \"" + source.behaviorName + "\" contains a root task which is disabled. This behavior will be disabled.");
			break;
		case -5:
			Logger.LogError($"The behavior \"{source.behaviorName}\" contains a Behavior Tree Reference task ({taskAddData.errorTaskName} (index {taskAddData.errorTask})) that which has an element with a null value in the externalBehaviors array. This behavior will be disabled.");
			break;
		case -4:
			Logger.LogError("The behavior \"" + source.behaviorName + "\"  contains multiple external behavior trees at the root task or as a child of a parent task which cannot contain so many children (such as a decorator task). This behavior will be disabled.");
			break;
		case -3:
			Logger.LogError($"The behavior \"{source.behaviorName}\" contains a null task (referenced from parent task {taskAddData.errorTaskName} (index {taskAddData.errorTask})). This behavior will be disabled.");
			break;
		case -2:
			Logger.LogError("The behavior \"" + source.behaviorName + "\" cannot find the referenced external task. This behavior will be disabled.");
			break;
		case -1:
			Logger.LogError($"The behavior \"{source.behaviorName}\" contains a parent task ({taskAddData.errorTaskName} (index {taskAddData.errorTask})) with no children. This behavior will be disabled.");
			break;
		}
		return behaviorTree;
	}

	private int AddToTaskList(Task task, ref bool hasExternalBehavior, TaskAddData data)
	{
		if (task == null)
		{
			return -3;
		}
		task.Owner = this;
		if (task is BehaviorReference behaviorReference)
		{
			BehaviorSource[] externalBehaviors;
			if ((externalBehaviors = behaviorReference.GetExternalBehaviors(mBehaviorSource)) == null)
			{
				return -2;
			}
			for (int i = 0; i < externalBehaviors.Length; i++)
			{
				if (externalBehaviors[i] == null)
				{
					data.errorTask = taskList.Count;
					data.errorTaskName = (string.IsNullOrEmpty(task.FriendlyName) ? task.GetType().ToString() : task.FriendlyName);
					return -5;
				}
			}
			ParentTask parentTask = data.parentTask;
			int num = data.parentIndex;
			int compositeParentIndex = data.compositeParentIndex;
			data.offset = task.NodeData.Offset;
			data.depth++;
			for (int j = 0; j < externalBehaviors.Length; j++)
			{
				BehaviorSource behaviorSource = externalBehaviors[j];
				Task rootTask = behaviorSource.RootTask;
				if (rootTask != null)
				{
					if (rootTask is ParentTask)
					{
						rootTask.NodeData.Collapsed = (task as BehaviorReference).collapsed;
					}
					rootTask.Disabled = task.Disabled;
					if (behaviorReference.variables != null)
					{
						for (int k = 0; k < behaviorReference.variables.Length; k++)
						{
							if (behaviorReference.variables[k] == null)
							{
								continue;
							}
							if (data.overrideFields == null)
							{
								data.overrideFields = ObjectPool.Get<Dictionary<string, TaskAddData.OverrideFieldValue>>();
								data.overrideFields.Clear();
							}
							if (data.overrideFields.ContainsKey(behaviorReference.variables[k].Value.name))
							{
								continue;
							}
							TaskAddData.OverrideFieldValue overrideFieldValue = ObjectPool.Get<TaskAddData.OverrideFieldValue>();
							overrideFieldValue.Initialize(behaviorReference.variables[k].Value, data.depth);
							if (behaviorReference.variables[k].Value != null)
							{
								NamedVariable value = behaviorReference.variables[k].Value;
								if (string.IsNullOrEmpty(value.name))
								{
									Logger.LogWarning($"Warning: Named variable on reference task {behaviorReference.FriendlyName} (id {behaviorReference.ID}) is null");
									continue;
								}
								if (value.value != null)
								{
									if (data.overrideFields.TryGetValue(value.name, out var value2))
									{
										overrideFieldValue = value2;
									}
									else if (!string.IsNullOrEmpty(value.value.Name) && data.overrideFields.TryGetValue(value.value.Name, out value2))
									{
										overrideFieldValue = value2;
									}
								}
							}
							else if (behaviorReference.variables[k].Value != null)
							{
								GenericVariable value3 = behaviorReference.variables[k].Value;
								if (value3.value != null)
								{
									if (string.IsNullOrEmpty(value3.value.Name))
									{
										Logger.LogWarning($"Warning: Named variable on reference task {behaviorReference.FriendlyName} (id {behaviorReference.ID}) is null");
										continue;
									}
									if (data.overrideFields.TryGetValue(value3.value.Name, out var value4))
									{
										overrideFieldValue = value4;
									}
								}
							}
							data.overrideFields.Add(behaviorReference.variables[k].Value.name, overrideFieldValue);
						}
					}
					if (behaviorSource.Variables != null)
					{
						for (int l = 0; l < behaviorSource.Variables.Count; l++)
						{
							if (behaviorSource.Variables.get_Item(l) != null)
							{
								SharedVariable sharedVariable;
								if ((sharedVariable = mBehaviorSource.GetVariable(behaviorSource.Variables.get_Item(l).Name)) == null)
								{
									sharedVariable = behaviorSource.Variables.get_Item(l);
									mBehaviorSource.SetVariable(sharedVariable.Name, sharedVariable);
								}
								else if (behaviorSource.Variables.get_Item(l) != sharedVariable)
								{
									Logger.LogError("Tree " + mBehaviorSource.behaviorName + " and its SubTree " + behaviorSource.behaviorName + " have the same variable:" + sharedVariable.Name + "but they are inconsistent");
								}
								if (data.overrideFields == null)
								{
									data.overrideFields = ObjectPool.Get<Dictionary<string, TaskAddData.OverrideFieldValue>>();
									data.overrideFields.Clear();
								}
								if (!data.overrideFields.ContainsKey(sharedVariable.Name))
								{
									TaskAddData.OverrideFieldValue overrideFieldValue2 = ObjectPool.Get<TaskAddData.OverrideFieldValue>();
									overrideFieldValue2.Initialize(sharedVariable, data.depth);
									data.overrideFields.Add(sharedVariable.Name, overrideFieldValue2);
								}
							}
						}
					}
					if (j > 0)
					{
						data.parentTask = parentTask;
						data.parentIndex = num;
						data.compositeParentIndex = compositeParentIndex;
						if (data.parentTask == null || j >= data.parentTask.MaxChildren())
						{
							return -4;
						}
						parentIndex.Add(data.parentIndex);
						relativeChildIndex.Add(data.parentTask.Children.Count);
						parentCompositeIndex.Add(data.compositeParentIndex);
						childrenIndex.get_Item(data.parentIndex).Add(taskList.Count);
						data.parentTask.AddChild(rootTask);
					}
					hasExternalBehavior = true;
					bool fromExternalTask = data.fromExternalTask;
					data.fromExternalTask = true;
					int result;
					if ((result = AddToTaskList(rootTask, ref hasExternalBehavior, data)) < 0)
					{
						return result;
					}
					data.fromExternalTask = fromExternalTask;
					continue;
				}
				return -2;
			}
			if (data.overrideFields != null)
			{
				Dictionary<string, TaskAddData.OverrideFieldValue> dictionary = ObjectPool.Get<Dictionary<string, TaskAddData.OverrideFieldValue>>();
				dictionary.Clear();
				foreach (KeyValuePair<string, TaskAddData.OverrideFieldValue> overrideField in data.overrideFields)
				{
					if (overrideField.Value.Depth != data.depth)
					{
						dictionary.Add(overrideField.Key, overrideField.Value);
					}
				}
				ObjectPool.Return(data.overrideFields);
				data.overrideFields = dictionary;
			}
			data.depth--;
		}
		else
		{
			if (taskList.Count == 0 && task.Disabled)
			{
				return -6;
			}
			task.ReferenceID = taskList.Count;
			taskList.Add(task);
			if (data.overrideFields != null)
			{
				OverrideFields(data, task);
			}
			if (data.fromExternalTask)
			{
				if (data.parentTask == null)
				{
					task.NodeData.Offset = mBehaviorSource.RootTask.NodeData.Offset;
					data.offset = Vector2.zero;
				}
				else
				{
					int index = relativeChildIndex.get_Item(relativeChildIndex.Count - 1);
					data.parentTask.ReplaceAddChild(task, index);
					if (data.offset != Vector2.zero)
					{
						task.NodeData.Offset = data.offset;
						data.offset = Vector2.zero;
					}
				}
			}
			if (task is ParentTask)
			{
				ParentTask parentTask2 = task as ParentTask;
				if (parentTask2.Children == null || parentTask2.Children.Count == 0)
				{
					data.errorTask = taskList.Count - 1;
					data.errorTaskName = (string.IsNullOrEmpty(taskList.get_Item(data.errorTask).FriendlyName) ? taskList.get_Item(data.errorTask).GetType().ToString() : taskList.get_Item(data.errorTask).FriendlyName);
					return -1;
				}
				int num2 = taskList.Count - 1;
				List<int> list = ObjectPool.Get<List<int>>();
				list.Clear();
				childrenIndex.Add(list);
				List<int> list2 = ObjectPool.Get<List<int>>();
				list2.Clear();
				childConditionalIndex.Add(list2);
				int count = parentTask2.Children.Count;
				for (int m = 0; m < count; m++)
				{
					parentIndex.Add(num2);
					relativeChildIndex.Add(m);
					childrenIndex.get_Item(num2).Add(taskList.Count);
					data.parentTask = task as ParentTask;
					data.parentIndex = num2;
					if (task is Composite)
					{
						data.compositeParentIndex = num2;
					}
					parentCompositeIndex.Add(data.compositeParentIndex);
					int num3;
					if ((num3 = AddToTaskList(parentTask2.Children.get_Item(m), ref hasExternalBehavior, data)) < 0)
					{
						if (num3 == -3)
						{
							data.errorTask = num2;
							data.errorTaskName = (string.IsNullOrEmpty(taskList.get_Item(data.errorTask).FriendlyName) ? taskList.get_Item(data.errorTask).GetType().ToString() : taskList.get_Item(data.errorTask).FriendlyName);
						}
						return num3;
					}
				}
			}
			else
			{
				childrenIndex.Add(null);
				childConditionalIndex.Add(null);
				if (task is Conditional)
				{
					int num4 = taskList.Count - 1;
					int num5 = parentCompositeIndex.get_Item(num4);
					if (num5 != -1)
					{
						childConditionalIndex.get_Item(num5).Add(num4);
					}
				}
			}
		}
		return 0;
	}

	private void OverrideFields(TaskAddData data, object obj)
	{
		if (obj == null || object.Equals(obj, null))
		{
			return;
		}
		FieldInfo[] serializableFields = TaskUtility.GetSerializableFields(obj.GetType());
		for (int i = 0; i < serializableFields.Length; i++)
		{
			object value = serializableFields[i].GetValue(obj);
			if (value == null)
			{
				continue;
			}
			if (typeof(SharedVariable).IsAssignableFrom(serializableFields[i].FieldType))
			{
				SharedVariable sharedVariable = OverrideSharedVariable(data, serializableFields[i].FieldType, value as SharedVariable);
				if (sharedVariable != null)
				{
					serializableFields[i].SetValue(obj, sharedVariable);
				}
			}
			else if (typeof(IList).IsAssignableFrom(serializableFields[i].FieldType))
			{
				Type fieldType;
				if ((!typeof(SharedVariable).IsAssignableFrom(fieldType = serializableFields[i].FieldType.GetElementType()) && (!serializableFields[i].FieldType.IsGenericType || !typeof(SharedVariable).IsAssignableFrom(fieldType = serializableFields[i].FieldType.GetGenericArguments()[0]))) || !(value is IList<SharedVariable> list))
				{
					continue;
				}
				for (int j = 0; j < list.Count; j++)
				{
					SharedVariable sharedVariable2 = OverrideSharedVariable(data, fieldType, list.get_Item(j));
					if (sharedVariable2 != null)
					{
						list.set_Item(j, sharedVariable2);
					}
				}
			}
			else if (serializableFields[i].FieldType.IsClass && !serializableFields[i].FieldType.Equals(typeof(Type)) && !typeof(Delegate).IsAssignableFrom(serializableFields[i].FieldType) && !data.overiddenFields.Contains(value))
			{
				data.overiddenFields.Add(value);
				OverrideFields(data, value);
				data.overiddenFields.Remove(value);
			}
		}
	}

	private SharedVariable OverrideSharedVariable(TaskAddData data, Type fieldType, SharedVariable sharedVariable)
	{
		SharedVariable sharedVariable2 = sharedVariable;
		if (sharedVariable is SharedGenericVariable)
		{
			sharedVariable = ((sharedVariable as SharedGenericVariable).GetValue() as GenericVariable).value;
		}
		else if (sharedVariable is SharedNamedVariable)
		{
			sharedVariable = ((sharedVariable as SharedNamedVariable).GetValue() as NamedVariable).value;
		}
		if (sharedVariable == null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(sharedVariable.Name) && data.overrideFields.TryGetValue(sharedVariable.Name, out var value))
		{
			SharedVariable sharedVariable3 = null;
			if (value.Value is SharedVariable)
			{
				sharedVariable3 = value.Value as SharedVariable;
			}
			else if (value.Value is NamedVariable)
			{
				sharedVariable3 = (value.Value as NamedVariable).value;
				if (sharedVariable3.IsGlobal)
				{
					sharedVariable3 = GlobalVariables.Instance.GetVariable(sharedVariable3.Name);
				}
				else if (sharedVariable3.IsShared)
				{
					sharedVariable3 = mBehaviorSource.GetVariable(sharedVariable3.Name);
				}
			}
			else if (value.Value is GenericVariable)
			{
				sharedVariable3 = (value.Value as GenericVariable).value;
				if (sharedVariable3.IsGlobal)
				{
					sharedVariable3 = GlobalVariables.Instance.GetVariable(sharedVariable3.Name);
				}
				else if (sharedVariable3.IsShared)
				{
					sharedVariable3 = mBehaviorSource.GetVariable(sharedVariable3.Name);
				}
			}
			if (sharedVariable2 is SharedNamedVariable || sharedVariable2 is SharedGenericVariable)
			{
				if (fieldType.Equals(typeof(SharedVariable)) || sharedVariable3.GetType().Equals(sharedVariable.GetType()))
				{
					SharedVariable sharedVariable4 = sharedVariable2;
					if (sharedVariable4 != null)
					{
						if (!(sharedVariable4 is SharedNamedVariable))
						{
							if (sharedVariable4 is SharedGenericVariable)
							{
								(sharedVariable2 as SharedGenericVariable).Value.value = sharedVariable3;
							}
						}
						else
						{
							(sharedVariable2 as SharedNamedVariable).Value.value = sharedVariable3;
						}
					}
					SetVariableValue(sharedVariable.Name, sharedVariable3.GetValue());
				}
			}
			else if (sharedVariable3 != null)
			{
				return sharedVariable3;
			}
		}
		return null;
	}

	private void PushTask(int taskIndex, int stackIndex)
	{
		if (!IsBehaviorEnabled() || stackIndex >= activeStack.Count)
		{
			return;
		}
		Stack<int> stack = activeStack.get_Item(stackIndex);
		if (stack.Count == 0 || stack.Peek() != taskIndex)
		{
			stack.Push(taskIndex);
			nonInstantTaskStatus.set_Item(stackIndex, TaskStatus.Running);
			executionCount++;
			Task task = taskList.get_Item(taskIndex);
			task.NodeData.PushTime = RealtimeSinceStartup;
			task.NodeData.ExecutionStatus = TaskStatus.Running;
			if (task.NodeData.IsBreakpoint && OnTaskBreakpoint != null)
			{
				breakpointTree = this;
				OnTaskBreakpoint();
			}
			if (logTaskChanges)
			{
				Logger.Log($"{mBehaviorSource.behaviorName}: Push task {task.FriendlyName} ({task.GetType()}, index {taskIndex}) at stack index {stackIndex}");
			}
			task.OnStart();
			if (task is ParentTask && (task as ParentTask).CanReevaluate())
			{
				parentReevaluate.Add(taskIndex);
			}
		}
	}

	private void PopTask(int taskIndex, int stackIndex, ref TaskStatus status, bool popChildren)
	{
		PopTask(taskIndex, stackIndex, ref status, popChildren, notifyOnEmptyStack: true);
	}

	private void PopTask(int taskIndex, int stackIndex, ref TaskStatus status, bool popChildren, bool notifyOnEmptyStack)
	{
		if (!IsBehaviorEnabled() || stackIndex >= activeStack.Count || activeStack.get_Item(stackIndex).Count == 0 || taskIndex != activeStack.get_Item(stackIndex).Peek())
		{
			return;
		}
		activeStack.get_Item(stackIndex).Pop();
		nonInstantTaskStatus.set_Item(stackIndex, TaskStatus.Inactive);
		Task task = taskList.get_Item(taskIndex);
		task.OnEnd();
		int num = parentIndex.get_Item(taskIndex);
		task.NodeData.PushTime = -1f;
		task.NodeData.PopTime = RealtimeSinceStartup;
		task.NodeData.ExecutionStatus = status;
		if (logTaskChanges)
		{
			Logger.Log($"{mBehaviorSource.behaviorName}: Pop task {task.FriendlyName} ({task.GetType()}, index {taskIndex}) at stack index {stackIndex} with status {status}");
		}
		if (num != -1)
		{
			if (task is Conditional)
			{
				int num2 = parentCompositeIndex.get_Item(taskIndex);
				if (num2 != -1)
				{
					Composite composite = taskList.get_Item(num2) as Composite;
					if (composite.AbortType != AbortType.None)
					{
						if (conditionalReevaluateMap.TryGetValue(taskIndex, out var value))
						{
							value.compositeIndex = ((composite.AbortType == AbortType.LowerPriority) ? (-1) : num2);
							value.taskStatus = status;
							task.NodeData.IsReevaluating = composite.AbortType != AbortType.LowerPriority;
						}
						else
						{
							ConditionalReevaluate conditionalReevaluate = ObjectPool.Get<ConditionalReevaluate>();
							conditionalReevaluate.Initialize(taskIndex, status, stackIndex, (composite.AbortType == AbortType.LowerPriority) ? (-1) : num2);
							this.conditionalReevaluate.Add(conditionalReevaluate);
							conditionalReevaluateMap.Add(taskIndex, conditionalReevaluate);
							task.NodeData.IsReevaluating = composite.AbortType == AbortType.Self || composite.AbortType == AbortType.Both;
						}
					}
				}
			}
			ParentTask parentTask = taskList.get_Item(num) as ParentTask;
			if (!parentTask.CanRunParallelChildren())
			{
				parentTask.OnChildExecuted(status);
				status = parentTask.Decorate(status);
			}
			else
			{
				parentTask.OnChildExecuted(relativeChildIndex.get_Item(taskIndex), status);
			}
		}
		if (task is ParentTask)
		{
			ParentTask parentTask2 = task as ParentTask;
			if (parentTask2.CanReevaluate())
			{
				for (int num3 = parentReevaluate.Count - 1; num3 > -1; num3--)
				{
					if (parentReevaluate.get_Item(num3) == taskIndex)
					{
						parentReevaluate.RemoveAt(num3);
						break;
					}
				}
			}
			if (parentTask2 is Composite)
			{
				Composite composite2 = parentTask2 as Composite;
				if (composite2.AbortType == AbortType.Self || composite2.AbortType == AbortType.None || activeStack.get_Item(stackIndex).Count == 0)
				{
					RemoveChildConditionalReevaluate(taskIndex);
				}
				else if (composite2.AbortType == AbortType.LowerPriority || composite2.AbortType == AbortType.Both)
				{
					int num4 = parentCompositeIndex.get_Item(taskIndex);
					if (num4 != -1)
					{
						if (!(taskList.get_Item(num4) as ParentTask).CanRunParallelChildren())
						{
							for (int i = 0; i < childConditionalIndex.get_Item(taskIndex).Count; i++)
							{
								int num5 = childConditionalIndex.get_Item(taskIndex).get_Item(i);
								if (!conditionalReevaluateMap.TryGetValue(num5, out var value2))
								{
									continue;
								}
								if (!(taskList.get_Item(num4) as ParentTask).CanRunParallelChildren())
								{
									value2.compositeIndex = parentCompositeIndex.get_Item(taskIndex);
									taskList.get_Item(num5).NodeData.IsReevaluating = true;
									continue;
								}
								for (int num6 = this.conditionalReevaluate.Count - 1; num6 > i - 1; num6--)
								{
									ConditionalReevaluate conditionalReevaluate2 = this.conditionalReevaluate.get_Item(num6);
									if (FindLCA(num4, conditionalReevaluate2.index) == num4)
									{
										taskList.get_Item(this.conditionalReevaluate.get_Item(num6).index).NodeData.IsReevaluating = false;
										ObjectPool.Return(this.conditionalReevaluate.get_Item(num6));
										conditionalReevaluateMap.Remove(this.conditionalReevaluate.get_Item(num6).index);
										this.conditionalReevaluate.RemoveAt(num6);
									}
								}
							}
						}
						else
						{
							RemoveChildConditionalReevaluate(taskIndex);
						}
					}
					for (int j = 0; j < this.conditionalReevaluate.Count; j++)
					{
						if (this.conditionalReevaluate.get_Item(j).compositeIndex == taskIndex)
						{
							this.conditionalReevaluate.get_Item(j).compositeIndex = parentCompositeIndex.get_Item(taskIndex);
						}
					}
				}
			}
		}
		if (popChildren)
		{
			for (int num7 = activeStack.Count - 1; num7 > stackIndex; num7--)
			{
				if (activeStack.get_Item(num7).Count > 0 && IsParentTask(taskIndex, activeStack.get_Item(num7).Peek()))
				{
					TaskStatus status2 = TaskStatus.Failure;
					for (int num8 = activeStack.get_Item(num7).Count; num8 > 0; num8--)
					{
						PopTask(activeStack.get_Item(num7).Peek(), num7, ref status2, popChildren: false, notifyOnEmptyStack);
					}
				}
			}
		}
		if (stackIndex >= activeStack.Count || activeStack.get_Item(stackIndex).Count != 0)
		{
			return;
		}
		if (stackIndex == 0)
		{
			if (notifyOnEmptyStack)
			{
				if (RestartWhenComplete)
				{
					Restart();
				}
				else
				{
					DisableBehavior(status);
				}
			}
			status = TaskStatus.Inactive;
		}
		else
		{
			RemoveStack(stackIndex);
			status = TaskStatus.Running;
		}
	}

	private void RemoveStack(int stackIndex)
	{
		Stack<int> stack = activeStack.get_Item(stackIndex);
		stack.Clear();
		ObjectPool.Return(stack);
		activeStack.RemoveAt(stackIndex);
		interruptionIndex.RemoveAt(stackIndex);
		nonInstantTaskStatus.RemoveAt(stackIndex);
	}

	private int FindLCA(int taskIndex1, int taskIndex2)
	{
		HashSet<int> hashSet = ObjectPool.Get<HashSet<int>>();
		hashSet.Clear();
		for (int num = taskIndex1; num != -1; num = parentIndex.get_Item(num))
		{
			hashSet.Add(num);
		}
		int num2 = taskIndex2;
		while (!hashSet.Contains(num2))
		{
			num2 = parentIndex.get_Item(num2);
		}
		ObjectPool.Return(hashSet);
		return num2;
	}

	private bool IsChild(int taskIndex1, int taskIndex2)
	{
		for (int num = taskIndex1; num != -1; num = parentIndex.get_Item(num))
		{
			if (num == taskIndex2)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsParentTask(int possibleParent, int possibleChild)
	{
		int num = possibleChild;
		while (num != -1)
		{
			int num2 = parentIndex.get_Item(num);
			if (num2 == possibleParent)
			{
				return true;
			}
			num = num2;
		}
		return false;
	}

	private void RemoveChildConditionalReevaluate(int compositeIndex)
	{
		for (int num = conditionalReevaluate.Count - 1; num > -1; num--)
		{
			if (conditionalReevaluate.get_Item(num).compositeIndex == compositeIndex)
			{
				ObjectPool.Return(conditionalReevaluate.get_Item(num));
				int index = conditionalReevaluate.get_Item(num).index;
				conditionalReevaluateMap.Remove(index);
				conditionalReevaluate.RemoveAt(num);
				taskList.get_Item(index).NodeData.IsReevaluating = false;
			}
		}
	}

	public void SetDefaultVariableValues(string key, object value)
	{
		defaultVariableValues.set_Item(key, value);
	}

	public void SaveResetValues(IReadOnlyDictionary<string, object> defaultVars)
	{
		if (defaultValues == null)
		{
			defaultValues = new List<Dictionary<string, object>>();
		}
		else
		{
			defaultValues.Clear();
		}
		if (defaultVariableValues == null)
		{
			defaultVariableValues = new Dictionary<string, object>();
		}
		else
		{
			defaultVariableValues.Clear();
		}
		SaveValues();
		if (defaultVars == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> defaultVar in defaultVars)
		{
			defaultVariableValues.set_Item(defaultVar.Key, defaultVar.Value);
		}
	}

	private void SaveValues()
	{
		foreach (SharedVariable allVariable in mBehaviorSource.GetAllVariables())
		{
			defaultVariableValues.Add(allVariable.Name, allVariable.GetValueCopy());
		}
		SaveValue(mBehaviorSource.RootTask);
	}

	private void SaveValue(Task task)
	{
		if (task == null)
		{
			return;
		}
		FieldInfo[] publicFields = TaskUtility.GetPublicFields(task.GetType());
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		for (int i = 0; i < publicFields.Length; i++)
		{
			object value = publicFields[i].GetValue(task);
			if (value is SharedVariable)
			{
				SharedVariable sharedVariable = value as SharedVariable;
				if (sharedVariable.IsGlobal || sharedVariable.IsShared)
				{
					continue;
				}
			}
			dictionary.Add(publicFields[i].Name, publicFields[i].GetValue(task));
		}
		defaultValues.Add(dictionary);
		if (!(task is ParentTask))
		{
			return;
		}
		ParentTask parentTask = task as ParentTask;
		if (parentTask.Children != null)
		{
			for (int j = 0; j < parentTask.Children.Count; j++)
			{
				SaveValue(parentTask.Children.get_Item(j));
			}
		}
	}

	public void Clear()
	{
		ResetValues(force: true);
	}

	public void ClearSharedVar()
	{
		ResetSharedVarToDefault(force: true);
	}

	private void ResetSharedVarToDefault(bool force = false)
	{
		foreach (KeyValuePair<string, object> defaultVariableValue in defaultVariableValues)
		{
			SharedVariable variable = mBehaviorSource.GetVariable(defaultVariableValue.Key);
			if (force || !variable.DisableResetValue)
			{
				SetVariableDefaultValue(defaultVariableValue.Key, defaultVariableValue.Value);
			}
		}
	}

	private void ResetValues(bool force = false)
	{
		ResetSharedVarToDefault(force);
		int index = 0;
		ResetValue(mBehaviorSource.RootTask, ref index);
	}

	public void SetVariableDefaultValue(string name, object value)
	{
		SharedVariable variable = mBehaviorSource.GetVariable(name);
		if (variable != null)
		{
			variable.SetValueWithDeepCopy(value);
			variable.ValueChanged();
		}
	}

	public SharedVariable SetVariableValue(string name, object value)
	{
		SharedVariable variable = mBehaviorSource.GetVariable(name);
		if (variable != null)
		{
			variable.SetValue(value);
			variable.ValueChanged();
		}
		return variable;
	}

	public SharedVariable GetVariable(string name)
	{
		return mBehaviorSource.GetVariable(name);
	}

	public T GetVariable<T>(string name) where T : SharedVariable
	{
		return mBehaviorSource.GetVariable(name) as T;
	}

	private void ResetValue(Task task, ref int index)
	{
		if (task == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = defaultValues.get_Item(index);
		index++;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			FieldInfo field = task.GetType().GetField(item.Key);
			if (field != null)
			{
				field.SetValue(task, item.Value);
			}
		}
		if (!(task is ParentTask))
		{
			return;
		}
		ParentTask parentTask = task as ParentTask;
		if (parentTask.Children != null)
		{
			for (int i = 0; i < parentTask.Children.Count; i++)
			{
				ResetValue(parentTask.Children.get_Item(i), ref index);
			}
		}
	}

	private static void OnRunningTreesChanged()
	{
		RunningTreesChanged?.Invoke();
	}

	public void Dispose()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > 2)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
