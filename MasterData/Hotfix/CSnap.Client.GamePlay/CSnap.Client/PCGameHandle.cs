using System.Collections.Generic;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class PCGameHandle : GameHandle
{
	public static Dictionary<KeyCode, PlayerPCInputInfo> m_InputKeyList = new Dictionary<KeyCode, PlayerPCInputInfo>();

	private int LastExecuteMonoFrame;

	public override void OnInit(IInputService inputService)
	{
		m_InputKeyList.Clear();
	}

	public void ExecuteInput(List<PlayerPCInput> playerInputList, float deltaTime)
	{
		ResetAllInputButtonState();
		HibernationOnLogic(deltaTime);
		for (int i = 0; i < playerInputList.Count; i++)
		{
			PlayerPCInput playerPCInput = playerInputList.get_Item(i);
			m_InputKeyList.TryAdd(playerPCInput.KeyCode, new PlayerPCInputInfo());
			UpdatePlayerPCInputInfo(playerPCInput, m_InputKeyList.get_Item(playerPCInput.KeyCode));
		}
		CalInputState(deltaTime);
		LastExecuteMonoFrame = Time.frameCount;
	}

	private void ResetAllInputButtonState()
	{
		foreach (PlayerPCInputInfo value in m_InputKeyList.Values)
		{
			value.bLastState = value.bState;
			value.bState = false;
			value.bIsDown = false;
			value.bIsUp = false;
		}
	}

	private void UpdatePlayerPCInputInfo(PlayerPCInput input, PlayerPCInputInfo info)
	{
		if (input.LastUpdateUpFrame > LastExecuteMonoFrame)
		{
			info.bState = false;
		}
		else
		{
			info.bState = true;
		}
	}

	private void CalInputState(float deltaTime)
	{
		foreach (KeyCode key in m_InputKeyList.Keys)
		{
			PlayerPCInputInfo playerPCInputInfo = m_InputKeyList.get_Item(key);
			playerPCInputInfo.bIsDown = !playerPCInputInfo.bLastState && playerPCInputInfo.bState;
			playerPCInputInfo.bIsUp = playerPCInputInfo.bLastState && !playerPCInputInfo.bState;
		}
	}

	public PlayerPCInputInfo GetPlayerPCInputInfo(KeyCode keyCode)
	{
		if (!m_InputKeyList.ContainsKey(keyCode))
		{
			m_InputKeyList.TryAdd(keyCode, new PlayerPCInputInfo());
		}
		return m_InputKeyList.get_Item(keyCode);
	}
}
