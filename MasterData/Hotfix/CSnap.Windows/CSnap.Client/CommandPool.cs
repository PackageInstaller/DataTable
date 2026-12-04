using System;
using System.Collections.Generic;

namespace CSnap.Client;

public class CommandPool
{
	private static CommandPool _instance = new CommandPool();

	private Dictionary<CommandType, Stack<CommandBase>> _dicCommandPool = new Dictionary<CommandType, Stack<CommandBase>>();

	private Dictionary<Type, CommandType> _dicCommandType = new Dictionary<Type, CommandType>();

	public static CommandPool Instance => _instance;

	public T GetCommand<T>() where T : CommandBase, new()
	{
		if (_dicCommandType.TryGetValue(typeof(T), out var value) && _dicCommandPool.TryGetValue(value, out var value2) && value2.Count > 0)
		{
			return value2.Pop() as T;
		}
		T val = new T();
		_dicCommandType.set_Item(typeof(T), val.GetCommandType());
		return val;
	}

	public void RecycleCommand(CommandBase cmd)
	{
		if (cmd != null)
		{
			cmd.OnRecycle();
			if (_dicCommandPool.TryGetValue(cmd.GetCommandType(), out var value))
			{
				value.Push(cmd);
				return;
			}
			value = new Stack<CommandBase>();
			value.Push(cmd);
			_dicCommandPool.set_Item(cmd.GetCommandType(), value);
		}
	}
}
