using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("开启忽略or恢复 玩家输入", 0)]
[Category("世界/通用/战斗")]
[Description("忽略or恢复玩家输入，主要指 EPlayerInputType")]
public class IgnorePlayerInput : WorldFlowNode
{
	[Name("忽略的类型", 0)]
	public List<EPlayerInputType> ignoreInputTypes;

	private FlowInput m_InputIgnore;

	private FlowInput m_InputRecovery;

	private FlowOutput m_Output;

	private Dictionary<EPlayerInputType, int> m_IgnoreInputHandles = new Dictionary<EPlayerInputType, int>();

	protected override void RegisterPorts()
	{
		m_InputIgnore = AddFlowInput("忽略输入", OnInputIgnore);
		m_InputRecovery = AddFlowInput("恢复输入", OnInputRecovery);
		m_Output = AddFlowOutput("Out");
	}

	private void OnInputIgnore(Flow f)
	{
		AddIgnoreInput();
		m_Output.Call(f);
	}

	private void OnInputRecovery(Flow f)
	{
		RemoveInputIgnore();
		m_Output.Call(f);
	}

	protected override void OnStop()
	{
		RemoveInputIgnore();
	}

	private PlayerEntity GetPlayerEntity()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			return null;
		}
		if (!(mainPlayer.entity is PlayerEntity playerEntity) || !playerEntity.IsValid())
		{
			return null;
		}
		return playerEntity;
	}

	private void AddIgnoreInput()
	{
		if (m_IgnoreInputHandles == null)
		{
			m_IgnoreInputHandles = new Dictionary<EPlayerInputType, int>();
		}
		if (m_IgnoreInputHandles.Count > 0)
		{
			return;
		}
		PlayerEntity playerEntity = GetPlayerEntity();
		if (playerEntity == null)
		{
			return;
		}
		foreach (EPlayerInputType ignoreInputType in ignoreInputTypes)
		{
			if (!m_IgnoreInputHandles.ContainsKey(ignoreInputType))
			{
				m_IgnoreInputHandles.set_Item(ignoreInputType, playerEntity.data.AddPlayerSkillInputIgnore(ignoreInputType));
			}
		}
	}

	private void RemoveInputIgnore()
	{
		if (m_IgnoreInputHandles.Count == 0)
		{
			return;
		}
		PlayerEntity playerEntity = GetPlayerEntity();
		if (playerEntity == null)
		{
			return;
		}
		foreach (KeyValuePair<EPlayerInputType, int> ignoreInputHandle in m_IgnoreInputHandles)
		{
			playerEntity.data.RemovePlayerSkillInputIgnore(ignoreInputHandle.Key, ignoreInputHandle.Value);
		}
		m_IgnoreInputHandles.Clear();
	}
}
