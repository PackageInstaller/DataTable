using AK.Wwise;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放媒体音效", 0)]
[Category("世界/通用/表现")]
[Description("根据入口参数在指定位置创建指定名字的媒体包，暂时不能创建特效 仅创建音频。该节点持续【持续时长】时间,\n超过该时间时销毁该媒体包，并且调用Completed")]
public class PlayAudio : WorldUpdatableFlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	private FlowOutput _update;

	private FlowOutput _finish;

	private Flow flow;

	private ValueInput<Vector3> mediaPackagePos;

	private ValueInput<float> duration;

	private ValueInput<string> _mediaPackageName;

	private ValueInput<EntityHandle> m_Entity;

	[Name("输入PlayableObjectBase", 0)]
	[GatherPortsCallback]
	public bool usePlayableObjectBase;

	private ValueInput<PlayableObjectBase> m_PlayableObjectBaseInput;

	private ValueInput<ulong> m_CreateId;

	private float lastRefreshTime;

	[Name("播放音效(优先采用输入音效)", 0)]
	[GatherPortsCallback]
	public BBParameter<string> mediaPackageName;

	public override string name => "  播放媒体音效[" + (Application.isPlaying ? _mediaPackageName.ToString() : _mediaPackageName.name) + "] ";

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnInput);
		_out = AddFlowOutput("Start");
		_update = AddFlowOutput("Update");
		_finish = AddFlowOutput("Completed");
		_mediaPackageName = AddValueInput<string>("音效名", "mediaPackageName");
		duration = AddValueInput<float>("Media Length");
		m_Entity = AddValueInput<EntityHandle>("Entity");
		if (usePlayableObjectBase)
		{
			m_PlayableObjectBaseInput = AddValueInput<PlayableObjectBase>("目标PlayableObjectBase");
		}
		m_CreateId = AddValueInput<ulong>("创建ID");
		mediaPackagePos = AddValueInput<Vector3>("播放声音的位置");
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (lastRefreshTime + duration.value < TimeManager.globalTime)
		{
			lastRefreshTime = TimeManager.globalTime;
			flowGraph.StopRunning(this);
			_finish.Call(flow);
		}
		else
		{
			_update.Call(flow);
		}
	}

	protected override void OnStop()
	{
		if (lastRefreshTime + duration.value >= TimeManager.globalTime)
		{
			lastRefreshTime = TimeManager.globalTime;
			flowGraph.StopRunning(this);
			_finish.Call(flow);
		}
	}

	private void OnInput(Flow f)
	{
		flow = f;
		flowGraph.StartRunning(this);
		_out.Call(f);
		Entity entity = GetEntity();
		if (entity == null)
		{
			entity = flowGraph.entity?.entity;
		}
		string value = _mediaPackageName.value;
		if (string.IsNullOrEmpty(value))
		{
			value = mediaPackageName.value;
		}
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		if (mediaPackagePos != null && mediaPackagePos.value != Vector3.zero)
		{
			AudioManager.Play(value, mediaPackagePos.value, Vector3.forward, Vector3.up);
		}
		else
		{
			if (usePlayableObjectBase && m_PlayableObjectBaseInput != null && m_PlayableObjectBaseInput.value != null && m_PlayableObjectBaseInput.value.TryGetWorldEntity(out var entityHandle))
			{
				entity = entityHandle.entity;
			}
			if (entity == null)
			{
				AudioManager.Play(value);
			}
			else
			{
				AudioManager.Play(value, entity.transform.gameObject);
			}
		}
		lastRefreshTime = TimeManager.globalTime;
	}

	private Entity GetEntity()
	{
		if (m_CreateId == null || m_CreateId.value == 0L)
		{
			if (m_Entity == null || m_Entity.value == null || m_Entity.value.entity == null)
			{
				return null;
			}
			return m_Entity.value.entity;
		}
		return AzurWorld.worldUnitMgr.GetWorldUnit(m_CreateId.value)?.GetInstance<WorldEntity>();
	}
}
