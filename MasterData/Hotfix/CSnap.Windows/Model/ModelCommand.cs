using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Main.Client;
using Net;
using ProtoCsmsg;

namespace Model;

public class ModelCommand : ModelBase
{
	private bool _canUpdate;

	private Dictionary<CommandConst.CommandPriority, HashSet<int>> _dcSingleCommand;

	private bool _inLobbyScene;

	private CommandGroup m_commandGroup = new CommandGroup();

	private bool _disconnected;

	public bool InLobbyScene => _inLobbyScene;

	protected override void Ctor()
	{
		_disconnected = false;
		m_commandGroup.SetAvailability(new CommandGroupAvailability_LobbyMain());
		_dcSingleCommand = new Dictionary<CommandConst.CommandPriority, HashSet<int>>();
		BindServerMessage(typeof(SC_Login), On_SC_Login);
		NetManager.Instance.AddDisconnectListener(OnDisconnected);
		NetManager.Instance.AddReconnectListener(OnReconnected);
	}

	protected override void Dtor()
	{
		m_commandGroup.SetAvailability(null);
		UnbindServerMessage(typeof(SC_Login), On_SC_Login);
		NetManager.Instance.RemoveDisconnectListener(OnDisconnected);
		NetManager.Instance.RemoveReconnectListener(OnReconnected);
	}

	protected override void OnReset()
	{
		_inLobbyScene = false;
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3 && CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyMainWindowController") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MatchLoadingPanelController") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LoadingPanelController") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LoadingBossPanelController"))
		{
			_inLobbyScene = true;
		}
		_canUpdate = false;
		m_commandGroup.Reset();
		_dcSingleCommand.Clear();
	}

	public void SetInLobbyScene(bool isIn)
	{
		_inLobbyScene = isIn;
	}

	public void SetDisconnect(bool isDisconnected)
	{
		_disconnected = isDisconnected;
	}

	public bool TryAddSingleCommand(CommandConst.CommandPriority type, int value)
	{
		if (!_dcSingleCommand.ContainsKey(type))
		{
			_dcSingleCommand.Add(type, new HashSet<int>());
		}
		if (_dcSingleCommand.get_Item(type).Contains(value))
		{
			return false;
		}
		_dcSingleCommand.get_Item(type).Add(value);
		return true;
	}

	public void RemoveSingleCommand(CommandConst.CommandPriority type, int value)
	{
		if (_dcSingleCommand.ContainsKey(type))
		{
			_dcSingleCommand.get_Item(type).Remove(value);
		}
	}

	private void AddCommand(CommandBase command)
	{
		m_commandGroup.AddCommand(command);
	}

	public static void AddEasyCommand(CommandBase command, int priority)
	{
		command.SetPriority(priority);
		command.DoPrepare();
		ModelFacade4All.GetModel<ModelCommand>().AddCommand(command);
	}

	public static void AddEasyCommand(CommandBase command, CommandConst.CommandPriority priority)
	{
		command.SetPriority((int)priority * 100);
		command.DoPrepare();
		ModelFacade4All.GetModel<ModelCommand>().AddCommand(command);
	}

	public static void AddGuideCommand(CommandBase command, CommandConst.CommandPriority priority, int guideIndex = 0)
	{
		command.SetPriority((int)priority * 100 + guideIndex);
		command.DoPrepare();
		ModelFacade4All.GetModel<ModelCommand>().AddCommand(command);
	}

	public void ResetAvailability()
	{
		m_commandGroup?.Availability?.OnRefresh();
	}

	public void Update(float deltaTime)
	{
		if (_canUpdate && !CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding)
		{
			m_commandGroup.Update(deltaTime);
		}
	}

	private void OnDisconnected(TcpTransporter.EDisconnectReason reason)
	{
		_canUpdate = false;
		_disconnected = true;
	}

	private void OnReconnected()
	{
		_canUpdate = true;
		_disconnected = false;
	}

	private void On_SC_Login<SC_Login>(SC_Login msg)
	{
		if (!_disconnected)
		{
			_canUpdate = true;
		}
	}
}
