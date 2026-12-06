using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace XLua.LuaUiBind;

[Serializable]
public class VariableArray
{
	[CompilerGenerated]
	private sealed class ANPPCHPMHDK
	{
		public string name;

		internal bool AOPGMCIALLB(Variable v)
		{
			return v.Name.Equals(name);
		}

		public ANPPCHPMHDK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class FGHAJBANNDC<T>
	{
		public string name;

		public FGHAJBANNDC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool AOPGMCIALLB(Variable v)
		{
			return v.Name.Equals(name);
		}
	}

	[SerializeField]
	private List<Variable> variables;

	public ReadOnlyCollection<Variable> Variables => variables.AsReadOnly();

	public Variable this[int JFDBEBMJNEE] => variables.get_Item(JFDBEBMJNEE);

	public object GMBACJEEACH(string LOFOELMBDBM)
	{
		ANPPCHPMHDK CS_0024_003C_003E8__locals2 = new ANPPCHPMHDK();
		CS_0024_003C_003E8__locals2.name = LOFOELMBDBM;
		if (variables == null || variables.Count <= 0)
		{
			return null;
		}
		return variables.Find((Variable v) => v.Name.Equals(CS_0024_003C_003E8__locals2.name))?.BDCJABPHONE();
	}

	[SpecialName]
	public static List<Variable> MEKONCAOKFG(VariableArray GNCIPBELLEF)
	{
		return GNCIPBELLEF.variables;
	}

	[SpecialName]
	public static VariableArray MEKONCAOKFG(List<Variable> FABFKGGONJL)
	{
		return new VariableArray
		{
			variables = FABFKGGONJL
		};
	}

	public VariableArray()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public T GMBACJEEACH<T>(string LOFOELMBDBM)
	{
		FGHAJBANNDC<T> CS_0024_003C_003E8__locals2 = new FGHAJBANNDC<T>();
		CS_0024_003C_003E8__locals2.name = LOFOELMBDBM;
		if (variables == null || variables.Count <= 0)
		{
			return default;
		}
		Variable variable = variables.Find((Variable v) => v.Name.Equals(CS_0024_003C_003E8__locals2.name));
		if (variable == null)
		{
			return default;
		}
		return variable.BDCJABPHONE<T>();
	}
}
