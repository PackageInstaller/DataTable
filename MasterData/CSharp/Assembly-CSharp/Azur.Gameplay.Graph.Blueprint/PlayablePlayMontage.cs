using Lens.Gameplay.Modules.Azur.Montage;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 播放Montage", 0)]
[Category("世界/玩法")]
[Description("播放指定Entity身上的MontagePlayer，播放完成后输出Completed")]
public class PlayablePlayMontage : WorldUpdatableFlowNode
{
	private FlowOutput m_Completed;

	private FlowOutput m_Failure;

	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<string> m_MontageName;

	private Flow m_Flow;

	private MontageSubPlayer m_SubPlayer;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Completed = AddFlowOutput("Completed");
		m_Failure = AddFlowOutput("Failure");
		m_Entity = AddEntityInput<EntityHandle>("目标Entity");
		m_MontageName = AddValueInput<string>("Montage名字");
	}

	private void OnInput(Flow f)
	{
		m_Flow = f;
		m_SubPlayer = null;
		MontagePlayer montagePlayer = GetMontagePlayer();
		if (montagePlayer == null)
		{
			m_Failure?.Call(f);
			return;
		}
		string text = m_MontageName?.value;
		if (string.IsNullOrEmpty(text))
		{
			m_Failure?.Call(f);
			return;
		}
		MontageSubPlayer subPlayer = montagePlayer.GetSubPlayer(text);
		if (subPlayer == null)
		{
			m_Failure?.Call(f);
			return;
		}
		montagePlayer.Play(subPlayer, stopAll: true);
		m_SubPlayer = subPlayer;
		StartUpdateRunning();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_SubPlayer == null)
		{
			Finish(success: false);
		}
		else if (m_SubPlayer.State != EMontagePlayerState.Playing)
		{
			Finish(success: true);
		}
	}

	protected override void OnStop()
	{
		m_SubPlayer = null;
		StopUpdateRunning();
	}

	private void Finish(bool success)
	{
		StopUpdateRunning();
		m_SubPlayer = null;
		if (success)
		{
			m_Completed?.Call(m_Flow);
		}
		else
		{
			m_Failure?.Call(m_Flow);
		}
	}

	private MontagePlayer GetMontagePlayer()
	{
		if (m_Entity?.value == null || !m_Entity.value.IsValid())
		{
			return null;
		}
		AliveEntity aliveEntity = m_Entity.value.GetEntity<AliveEntity>();
		if (aliveEntity?.data?.transform == null)
		{
			return null;
		}
		Transform rawTransform = aliveEntity.data.transform.GetRawTransform();
		if (!rawTransform)
		{
			return null;
		}
		return rawTransform.GetComponent<MontagePlayer>();
	}
}
