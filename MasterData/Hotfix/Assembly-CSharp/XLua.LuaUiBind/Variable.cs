using System;
using UnityEngine;

namespace XLua.LuaUiBind;

[Serializable]
public class Variable
{
	[SerializeField]
	protected string name = "";

	[SerializeField]
	protected UnityEngine.Object objectValue;

	[SerializeField]
	protected VariableType arrayType;

	[SerializeField]
	protected string dataValue;

	[SerializeField]
	protected VariableType variableType;

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public unsafe virtual VariableType VariableType
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)(*(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/))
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

	public unsafe virtual int VariableTypeInt
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0004: Stack underflow*/ >= (int)(*(sbyte*)(nint)/*Error near IL_0003: Stack underflow*/))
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

	public virtual Type ValueType
	{
		get
		{
			switch (variableType)
			{
			case VariableType.GameObject:
				if (!(objectValue == null))
				{
					return objectValue.GetType();
				}
				return typeof(GameObject);
			case VariableType.Component:
				if (!(objectValue == null))
				{
					return objectValue.GetType();
				}
				return typeof(Component);
			default:
				throw new NotSupportedException();
			}
		}
	}

	public virtual T BDCJABPHONE<T>()
	{
		return (T)BDCJABPHONE();
	}

	public virtual object BDCJABPHONE()
	{
		return variableType switch
		{
			VariableType.GameObject => (object)objectValue, 
			VariableType.Component => objectValue, 
			_ => throw new NotSupportedException(), 
		};
	}

	public virtual void HEFNMPNECFI<T>(T IMBDBDFDNLH)
	{
		HEFNMPNECFI((object)IMBDBDFDNLH);
	}

	public virtual void HEFNMPNECFI(object IMBDBDFDNLH)
	{
		switch (variableType)
		{
		case VariableType.GameObject:
			objectValue = (GameObject)IMBDBDFDNLH;
			break;
		case VariableType.Component:
			objectValue = (Component)IMBDBDFDNLH;
			break;
		default:
			throw new NotSupportedException();
		}
	}
}
