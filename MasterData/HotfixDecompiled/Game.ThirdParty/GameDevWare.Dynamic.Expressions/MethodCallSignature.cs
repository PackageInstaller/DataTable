namespace GameDevWare.Dynamic.Expressions
{
	internal class MethodCallSignature
	{
		private readonly int hashCode;

		public readonly Type Parameter1Type;

		public readonly Type Parameter2Type;

		public readonly Type Parameter3Type;

		public readonly Type Parameter4Type;

		public readonly string Parameter1Name;

		public readonly string Parameter2Name;

		public readonly string Parameter3Name;

		public readonly string Parameter4Name;

		public readonly Type ReturnType;

		public readonly int Count;

		public MethodCallSignature(Type returnType)
		{
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			ReturnType = returnType;
			hashCode = ComputeHashCode();
			Count = 0;
		}

		public MethodCallSignature(Type parameter1Type, string parameter1Name, Type returnType)
			: this(returnType)
		{
			if (parameter1Type == null)
			{
				throw new ArgumentNullException("parameter1Type");
			}
			if (parameter1Name == null)
			{
				throw new ArgumentNullException("parameter1Name");
			}
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			Parameter1Type = parameter1Type;
			Parameter1Name = parameter1Name;
			Count = 1;
		}

		public MethodCallSignature(Type parameter1Type, string parameter1Name, Type parameter2Type, string parameter2Name, Type returnType)
			: this(returnType)
		{
			if (parameter1Type == null)
			{
				throw new ArgumentNullException("parameter1Type");
			}
			if (parameter2Type == null)
			{
				throw new ArgumentNullException("parameter2Type");
			}
			if (parameter1Name == null)
			{
				throw new ArgumentNullException("parameter1Name");
			}
			if (parameter2Name == null)
			{
				throw new ArgumentNullException("parameter2Name");
			}
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			Parameter1Type = parameter1Type;
			Parameter2Type = parameter2Type;
			Parameter1Name = parameter1Name;
			Parameter2Name = parameter2Name;
			Count = 2;
		}

		public MethodCallSignature(Type parameter1Type, string parameter1Name, Type parameter2Type, string parameter2Name, Type parameter3Type, string parameter3Name, Type returnType)
			: this(returnType)
		{
			if (parameter1Type == null)
			{
				throw new ArgumentNullException("parameter1Type");
			}
			if (parameter2Type == null)
			{
				throw new ArgumentNullException("parameter2Type");
			}
			if (parameter3Type == null)
			{
				throw new ArgumentNullException("parameter3Type");
			}
			if (parameter1Name == null)
			{
				throw new ArgumentNullException("parameter1Name");
			}
			if (parameter2Name == null)
			{
				throw new ArgumentNullException("parameter2Name");
			}
			if (parameter3Name == null)
			{
				throw new ArgumentNullException("parameter3Name");
			}
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			Parameter1Type = parameter1Type;
			Parameter2Type = parameter2Type;
			Parameter3Type = parameter3Type;
			Parameter1Name = parameter1Name;
			Parameter2Name = parameter2Name;
			Parameter3Name = parameter3Name;
			Count = 3;
		}

		public MethodCallSignature(Type parameter1Type, string parameter1Name, Type parameter2Type, string parameter2Name, Type parameter3Type, string parameter3Name, Type parameter4Type, string parameter4Name, Type returnType)
			: this(returnType)
		{
			if (parameter1Type == null)
			{
				throw new ArgumentNullException("parameter1Type");
			}
			if (parameter2Type == null)
			{
				throw new ArgumentNullException("parameter2Type");
			}
			if (parameter3Type == null)
			{
				throw new ArgumentNullException("parameter3Type");
			}
			if (parameter4Type == null)
			{
				throw new ArgumentNullException("parameter4Type");
			}
			if (parameter1Name == null)
			{
				throw new ArgumentNullException("parameter1Name");
			}
			if (parameter2Name == null)
			{
				throw new ArgumentNullException("parameter2Name");
			}
			if (parameter3Name == null)
			{
				throw new ArgumentNullException("parameter3Name");
			}
			if (parameter4Name == null)
			{
				throw new ArgumentNullException("parameter4Name");
			}
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			Parameter1Type = parameter1Type;
			Parameter2Type = parameter2Type;
			Parameter3Type = parameter3Type;
			Parameter4Type = parameter4Type;
			Parameter1Name = parameter1Name;
			Parameter2Name = parameter2Name;
			Parameter3Name = parameter3Name;
			Parameter4Name = parameter4Name;
			Count = 4;
		}

		public MethodCallSignature(MethodInfo method, bool includeParameterNames = true)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			ParameterInfo[] parameters = method.GetParameters();
			switch (parameters.Length)
			{
			case 4:
				Parameter4Name = (includeParameterNames ? parameters[3].Name : "");
				Parameter4Type = parameters[3].ParameterType;
				goto case 3;
			case 3:
				Parameter3Name = (includeParameterNames ? parameters[2].Name : "");
				Parameter3Type = parameters[2].ParameterType;
				goto case 2;
			case 2:
				Parameter2Name = (includeParameterNames ? parameters[1].Name : "");
				Parameter2Type = parameters[1].ParameterType;
				goto case 1;
			case 1:
				Parameter1Name = (includeParameterNames ? parameters[0].Name : "");
				Parameter1Type = parameters[0].ParameterType;
				goto case 0;
			case 0:
				ReturnType = method.ReturnType;
				Count = parameters.Length;
				hashCode = ComputeHashCode();
				break;
			default:
				throw new ArgumentException(Resources.EXCEPTION_UNBOUNDEXPR_INVALIDPARAMCOUNT, "method");
			}
		}

		public override bool Equals(object obj)
		{
			if (!(obj is MethodCallSignature methodCallSignature))
			{
				return false;
			}
			if (methodCallSignature == this)
			{
				return true;
			}
			if (Parameter1Type == methodCallSignature.Parameter1Type && Parameter2Type == methodCallSignature.Parameter2Type && Parameter3Type == methodCallSignature.Parameter3Type && Parameter4Type == methodCallSignature.Parameter4Type && Parameter1Name == methodCallSignature.Parameter1Name && Parameter2Name == methodCallSignature.Parameter2Name && Parameter3Name == methodCallSignature.Parameter3Name && Parameter4Name == methodCallSignature.Parameter4Name)
			{
				return ReturnType == methodCallSignature.ReturnType;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		private int ComputeHashCode()
		{
			return ((Parameter1Type != null) ? Parameter1Type.GetHashCode() : 0) + ((Parameter2Type != null) ? Parameter2Type.GetHashCode() : 0) + ((Parameter3Type != null) ? Parameter3Type.GetHashCode() : 0) + ((Parameter4Type != null) ? Parameter4Type.GetHashCode() : 0) + ((Parameter1Name != null) ? Parameter1Name.GetHashCode() : 0) + ((Parameter2Name != null) ? Parameter2Name.GetHashCode() : 0) + ((Parameter3Name != null) ? Parameter3Name.GetHashCode() : 0) + ((Parameter4Name != null) ? Parameter4Name.GetHashCode() : 0) + ReturnType.GetHashCode();
		}

		public override string ToString()
		{
			return Parameter1Type?.ToString() + ", " + Parameter2Type?.ToString() + ", " + Parameter3Type?.ToString() + ", " + Parameter4Type?.ToString() + ", " + ReturnType;
		}
	}
}
