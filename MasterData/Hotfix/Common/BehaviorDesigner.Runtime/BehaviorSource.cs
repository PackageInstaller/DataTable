using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Google.Protobuf;

namespace BehaviorDesigner.Runtime;

[Serializable]
public class BehaviorSource : IVariableSource
{
	public string behaviorName = "Behavior";

	public string OnRunningTimeBehaviorName = "Behavior";

	public string behaviorDescription = string.Empty;

	private int behaviorID = -1;

	private BehaviorTree.Task mEntryTask = new EntryTask();

	private BehaviorTree.Task mRootTask;

	public List<BehaviorTree.Task> DetachedTasks;

	private List<SharedVariable> mVariables;

	private Dictionary<string, int> mSharedVariableIndex;

	[NonSerialized]
	private bool mHasSerialized;

	[SerializedField]
	private TaskSerializationData mTaskData;

	public int BehaviorID
	{
		get
		{
			return behaviorID;
		}
		set
		{
			behaviorID = value;
		}
	}

	public BehaviorTree.Task EntryTask
	{
		get
		{
			return mEntryTask;
		}
		set
		{
			mEntryTask = value;
		}
	}

	public BehaviorTree.Task RootTask
	{
		get
		{
			return mRootTask;
		}
		set
		{
			mRootTask = value;
		}
	}

	public unsafe List<SharedVariable> Variables
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCA*/;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCF*/;
		}
	}

	public bool HasSerialized
	{
		get
		{
			return mHasSerialized;
		}
		set
		{
			mHasSerialized = value;
		}
	}

	public TaskSerializationData TaskData
	{
		get
		{
			return mTaskData;
		}
		set
		{
			mTaskData = value;
		}
	}

	public BehaviorSource()
	{
	}

	public BehaviorSource(byte[] bytes, BehaviorSource parentSource = null)
	{
		if (bytes != null && bytes.Length != 0)
		{
			TaskData = new TaskSerializationData();
			TaskData.MergeFrom(new CodedInputStream(bytes));
			BinaryDeserialization.Load(this, parentSource);
		}
	}

	public BehaviorSource(TaskSerializationData data, BehaviorSource parentSource = null)
	{
		if (data != null)
		{
			TaskData = data;
			BinaryDeserialization.Load(this, parentSource);
		}
	}

	public void Init(byte[] bytes, BehaviorSource parentSource = null)
	{
		if (bytes != null && bytes.Length != 0)
		{
			TaskData = new TaskSerializationData();
			TaskData.MergeFrom(new CodedInputStream(bytes));
			BinaryDeserialization.Load(this, parentSource);
		}
	}

	public void Save(BehaviorTree.Task entryTask, BehaviorTree.Task rootTask, List<BehaviorTree.Task> detachedTasks)
	{
		mEntryTask = entryTask;
		mRootTask = rootTask;
		DetachedTasks = detachedTasks;
	}

	public void Load(out BehaviorTree.Task entryTask, out BehaviorTree.Task rootTask, out List<BehaviorTree.Task> detachedTasks)
	{
		entryTask = mEntryTask;
		rootTask = mRootTask;
		detachedTasks = DetachedTasks;
	}

	public SharedVariable GetVariable(string name)
	{
		if (name == null)
		{
			return null;
		}
		if (mVariables != null)
		{
			if (mSharedVariableIndex == null || mSharedVariableIndex.Count != mVariables.Count)
			{
				UpdateVariablesIndex();
			}
			if (mSharedVariableIndex.TryGetValue(name, out var value))
			{
				return mVariables.get_Item(value);
			}
		}
		return null;
	}

	public List<SharedVariable> GetAllVariables()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCA*/;
	}

	public void SetVariable(string name, SharedVariable sharedVariable)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		if (mVariables == null)
		{
			mVariables = new List<SharedVariable>();
		}
		else if (mSharedVariableIndex == null)
		{
			UpdateVariablesIndex();
		}
		sharedVariable.Name = name;
		sharedVariable.IsShared = true;
		sharedVariable.IsGlobal = false;
		if (mSharedVariableIndex != null && mSharedVariableIndex.TryGetValue(name, out var value))
		{
			SharedVariable sharedVariable2 = mVariables.get_Item(value);
			if (sharedVariable2.GetType() != typeof(SharedVariable) && sharedVariable2.GetType() != sharedVariable.GetType())
			{
				Logger.LogError($"Error: Unable to set SharedVariable {name} - the variable type {sharedVariable2.GetType()} does not match the existing type {sharedVariable.GetType()}");
			}
			else
			{
				sharedVariable2.SetValue(sharedVariable.GetValue());
			}
		}
		else
		{
			mVariables.Add(sharedVariable);
			UpdateVariablesIndex();
		}
	}

	public void UpdateVariableName(SharedVariable sharedVariable, string name)
	{
		sharedVariable.Name = name;
		UpdateVariablesIndex();
	}

	public unsafe void SetAllVariables(List<SharedVariable> variables)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xCF*/;
	}

	private void UpdateVariablesIndex()
	{
		if (mVariables == null)
		{
			if (mSharedVariableIndex != null)
			{
				mSharedVariableIndex = null;
			}
			return;
		}
		if (mSharedVariableIndex == null)
		{
			mSharedVariableIndex = new Dictionary<string, int>(mVariables.Count);
		}
		else
		{
			mSharedVariableIndex.Clear();
		}
		for (int i = 0; i < mVariables.Count; i++)
		{
			if (mVariables.get_Item(i) != null && !mSharedVariableIndex.ContainsKey(mVariables.get_Item(i).Name))
			{
				mSharedVariableIndex.Add(mVariables.get_Item(i).Name, i);
			}
		}
	}

	public void RemapIDs()
	{
		int id = 0;
		EntryTask.ID = id++;
		SetID(RootTask, ref id);
		if (DetachedTasks != null)
		{
			for (int i = 0; i < DetachedTasks.Count; i++)
			{
				SetID(DetachedTasks.get_Item(i), ref id);
			}
		}
	}

	private void SetID(BehaviorTree.Task task, ref int id)
	{
		task.ID = id++;
		if (task is ParentTask { Children: not null } parentTask && parentTask.Children.Count > 0)
		{
			for (int i = 0; i < parentTask.Children.Count; i++)
			{
				SetID(parentTask.Children.get_Item(i), ref id);
			}
		}
	}
}
