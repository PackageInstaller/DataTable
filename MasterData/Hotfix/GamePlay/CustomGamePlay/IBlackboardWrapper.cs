using System;

namespace CustomGamePlay;

public interface IBlackboardWrapper<T, V>
{
	T Blackboard { get; }

	IBlackboardWrapper<T, V>? Parent { get; }

	V GetVariable(string varName, Type ofType = null);

	V AddVariable(string varName, object value);

	V SetVariableValue(string varName, object value);
}
