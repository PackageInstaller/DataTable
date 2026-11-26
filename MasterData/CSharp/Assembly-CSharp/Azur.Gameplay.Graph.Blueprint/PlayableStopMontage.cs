using Lens.Gameplay.Modules.Azur.Montage;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 停止Montage", 0)]
[Category("世界/玩法")]
[Description("停止指定Entity身上的MontagePlayer")]
public class PlayableStopMontage : WorldFlowNode
{
	[Name("是否暂停到指定时间", 0)]
	public float pauseTime = -1f;

	private FlowOutput m_Out;

	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<string> m_MontageName;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_Entity = AddEntityInput<EntityHandle>("目标Entity");
		m_MontageName = AddValueInput<string>("Montage名字");
	}

	private void OnInput(Flow f)
	{
		MontagePlayer montagePlayer = GetMontagePlayer();
		if (montagePlayer != null)
		{
			string text = m_MontageName?.value;
			if (!string.IsNullOrEmpty(text))
			{
				MontageSubPlayer subPlayer = montagePlayer.GetSubPlayer(text);
				if (subPlayer != null)
				{
					if (pauseTime >= 0f && (subPlayer.State != EMontagePlayerState.Paused || Mathf.Abs((float)subPlayer.CurTime - pauseTime) > 0.01f))
					{
						montagePlayer.Play(subPlayer);
						subPlayer.Pause();
						subPlayer.CurTime = pauseTime;
						montagePlayer.SetForceTickDirty();
					}
					else
					{
						subPlayer.Stop();
					}
				}
			}
		}
		m_Out?.Call(f);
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
