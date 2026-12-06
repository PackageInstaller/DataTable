using System;

namespace BehaviorDesigner.Runtime.Tasks;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class NullableVariableAttribute : Attribute
{
}
