using System.Collections.Generic;

namespace BehaviorDesigner.Runtime;

public class GlobalVariables : IVariableSource
{
	private static GlobalVariables instance;

	[SerializedField]
	private List<SharedVariable> mVariables;

	private Dictionary<string, int> mSharedVariableIndex;

	[SerializedField]
	private VariableSerializationData mVariableData;

	[SerializedField]
	private string mVersion;

	public static GlobalVariables Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new GlobalVariables();
			}
			return instance;
		}
	}

	public List<SharedVariable> Variables
	{
		get
		{
			return mVariables;
		}
		set
		{
			mVariables = value;
			UpdateVariablesIndex();
		}
	}

	public VariableSerializationData VariableData
	{
		get
		{
			return mVariableData;
		}
		set
		{
			mVariableData = value;
		}
	}

	public string Version
	{
		get
		{
			return mVersion;
		}
		set
		{
			mVersion = value;
		}
	}

	public void CheckForSerialization(bool force)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public SharedVariable GetVariable(string name)
	{
		if (name == null)
		{
			return null;
		}
		CheckForSerialization(force: false);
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
		CheckForSerialization(force: false);
		return mVariables;
	}

	public void SetVariable(string name, SharedVariable sharedVariable)
	{
		CheckForSerialization(force: false);
		if (mVariables == null)
		{
			mVariables = new List<SharedVariable>();
		}
		else if (mSharedVariableIndex == null)
		{
			UpdateVariablesIndex();
		}
		sharedVariable.Name = name;
		if (mSharedVariableIndex != null && mSharedVariableIndex.TryGetValue(name, out var value))
		{
			SharedVariable sharedVariable2 = mVariables.get_Item(value);
			if (!sharedVariable2.GetType().Equals(typeof(SharedVariable)) && !sharedVariable2.GetType().Equals(sharedVariable.GetType()))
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

	public void SetVariableValue(string name, object value)
	{
		SharedVariable variable = GetVariable(name);
		if (variable != null)
		{
			variable.SetValue(value);
			variable.ValueChanged();
		}
	}

	public void UpdateVariableName(SharedVariable sharedVariable, string name)
	{
		CheckForSerialization(force: false);
		sharedVariable.Name = name;
		UpdateVariablesIndex();
	}

	public void SetAllVariables(List<SharedVariable> variables)
	{
		mVariables = variables;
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
			if (mVariables.get_Item(i) != null)
			{
				mSharedVariableIndex.Add(mVariables.get_Item(i).Name, i);
			}
		}
	}

	public GlobalVariables()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
