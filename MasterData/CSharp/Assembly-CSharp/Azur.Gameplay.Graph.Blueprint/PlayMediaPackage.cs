using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放媒体包", 0)]
[Category("世界/通用/表现")]
[Description("根据入口参数在指定位置创建指定名字的媒体包，暂时不能创建特效(能创建了) 仅创建音频。该节点持续【持续时长】时间,\n超过该时间时销毁该媒体包，并且调用Completed")]
public class PlayMediaPackage : WorldUpdatableFlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	private FlowOutput _update;

	private FlowOutput _finish;

	private Flow flow;

	private ValueInput<Vector3> mediaPackagePos;

	private ValueInput<float> duration;

	private ValueInput<string> _mediaPackageName;

	private EntityInput<EntityHandle> _aliveEntity;

	private float lastRefreshTime;

	[Name("播放音效(优先采用输入音效)", 0)]
	[GatherPortsCallback]
	public BBParameter<string> mediaPackageName;

	private int m_MediaPackHandlerId;

	public override string name => "  播放媒体包[" + (Application.isPlaying ? _mediaPackageName.ToString() : _mediaPackageName.name) + "] ";

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnInput);
		AddFlowInput("Stop", OnStopMediaPack);
		_out = AddFlowOutput("Start");
		_update = AddFlowOutput("Update");
		_finish = AddFlowOutput("Completed");
		_mediaPackageName = AddValueInput<string>("包名", "mediaPackageName");
		_aliveEntity = AddEntityInput<EntityHandle>("播放实体", "playEntity");
		mediaPackagePos = AddValueInput<Vector3>("本地坐标位置", "mediaPackagePos");
		duration = AddValueInput<float>("持续时间", "duration").SetDefaultAndSerializedValue(5f);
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
		EntityHandle value = _aliveEntity.value;
		if (value == null)
		{
			value = flowGraph.entity;
		}
		if (value != null && value.entity.data.transform != null && !(null == value.entity.data.transform.GetRawTransform()))
		{
			Vector3 pos = value.entity.data.transform.rotation * mediaPackagePos.value;
			string value2 = _mediaPackageName.value;
			if (string.IsNullOrEmpty(value2))
			{
				value2 = mediaPackageName.value;
			}
			m_MediaPackHandlerId = MediaPackUtility.MediaPackPlay(value2, value, duration.value, EEffectBindType.World, "", pos);
			lastRefreshTime = TimeManager.globalTime;
		}
	}

	private void OnStopMediaPack(Flow f)
	{
		if (m_MediaPackHandlerId != 0)
		{
			EntityHandle value = _aliveEntity.value;
			if (value == null)
			{
				value = flowGraph.entity;
			}
			if (value != null)
			{
				MediaPackUtility.MediaPackRemove(value, m_MediaPackHandlerId);
				m_MediaPackHandlerId = 0;
			}
		}
	}
}
