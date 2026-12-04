#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class CommandGroup
{
	private bool _dirty;

	private LinkedList<CommandBase> m_queueCommands = new LinkedList<CommandBase>();

	private CommandBase m_curQueueCommand;

	public CommandGroupAvailabilityBase Availability { get; private set; }

	public bool Update(float deltaTime)
	{
		return UpdateQueueCommands(deltaTime);
	}

	private bool UpdateQueueCommands(float deltaTime)
	{
		if (Availability != null && !Availability.IsAvailable)
		{
			return false;
		}
		if (!_dirty)
		{
			return false;
		}
		if (m_curQueueCommand == null)
		{
			if (m_queueCommands.Count == 0)
			{
				_dirty = false;
				return false;
			}
			m_curQueueCommand = Enumerable.First(m_queueCommands);
			m_queueCommands.RemoveFirst();
			if (Debug.isDebugBuild)
			{
				string name = m_curQueueCommand.GetType().Name;
				CSnapLogInstance.Publish("[Command] Do Command Start {0}.", name);
			}
		}
		m_curQueueCommand.DoStart(deltaTime);
		if (m_curQueueCommand.isFinish)
		{
			if (Debug.isDebugBuild)
			{
				string name2 = m_curQueueCommand.GetType().Name;
				CSnapLogInstance.Publish("[Command] Command Finish {0}.", name2);
			}
			CommandPool.Instance.RecycleCommand(m_curQueueCommand);
			m_curQueueCommand = null;
		}
		return true;
	}

	public void SetAvailability(CommandGroupAvailabilityBase avb)
	{
		if (Availability != null)
		{
			Availability.OnDetach();
		}
		Availability = avb;
		Availability?.OnAttach(this);
	}

	public void AddCommand(CommandBase command)
	{
		if (command == null)
		{
			return;
		}
		if (Debug.isDebugBuild)
		{
			string name = command.GetType().Name;
			CSnapLogInstance.Publish("[Command] AddCommand {0}.", name);
		}
		_dirty = true;
		for (LinkedListNode<CommandBase> linkedListNode = m_queueCommands.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (command.priority > linkedListNode.Value.priority)
			{
				m_queueCommands.AddBefore(linkedListNode, command);
				return;
			}
		}
		m_queueCommands.AddLast(command);
	}

	public void Reset()
	{
		CSnapLogInstance.Publish("[Command] Command Clear.");
		if (m_curQueueCommand != null)
		{
			m_curQueueCommand.OnDiscard();
			CommandPool.Instance.RecycleCommand(m_curQueueCommand);
		}
		m_curQueueCommand = null;
		foreach (CommandBase queueCommand in m_queueCommands)
		{
			queueCommand.OnDiscard();
			CommandPool.Instance.RecycleCommand(queueCommand);
		}
		m_queueCommands.Clear();
	}
}
