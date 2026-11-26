using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("递进播放媒体音效", 0)]
[Category("世界/通用/表现")]
[Description("根据入口参数在指定位置创建指定名字的媒体包，暂时不能创建特效 仅创建音频。该节点持续【持续时长】时间,\n超过该时间时销毁该媒体包，并且调用Completed")]
public class PlayAudioTune : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	private FlowOutput _update;

	private FlowOutput _finish;

	private Flow flow;

	private ValueInput<Vector3> mediaPackagePos;

	private ValueInput<string> _mediaPackageName;

	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<string> m_Separator;

	private ValueInput<ulong> m_CreateId;

	private float lastRefreshTime;

	private ValueInput<float> internalTime;

	private ValueInput<float> maxInternalTime;

	private int currentTune;

	[Name("播放音效(优先采用输入音效)", 0)]
	[GatherPortsCallback]
	public BBParameter<string> mediaPackageName;

	[Name("音阶与音频名称列表(形如:音频,音频名)", 0)]
	public List<string> note2AudioNameConfigList = new List<string>();

	private string m_OutputAudioName;

	private Dictionary<int, string> m_Index2NoteDict;

	private Dictionary<string, string> m_Note2AudioNameDict;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnInput);
		_out = AddFlowOutput("Start");
		_update = AddFlowOutput("Update");
		_finish = AddFlowOutput("Completed");
		m_Separator = AddValueInput<string>("分隔符").SetDefaultAndSerializedValue("*");
		internalTime = AddValueInput<float>("间隔时间").SetDefaultAndSerializedValue(3f);
		maxInternalTime = AddValueInput<float>("最大间隔时间").SetDefaultAndSerializedValue(5f);
		m_Entity = AddValueInput<EntityHandle>("Entity");
		m_CreateId = AddValueInput<ulong>("创建ID");
		mediaPackagePos = AddValueInput<Vector3>("播放声音的位置");
	}

	protected override void OnStop()
	{
		lastRefreshTime = TimeManager.globalTime;
		_finish.Call(flow);
	}

	private void OnInput(Flow f)
	{
		InitNote2AudioNameDict();
		flow = f;
		_out.Call(f);
		if (currentTune > note2AudioNameConfigList.Count)
		{
			currentTune = 0;
		}
		if (TimeManager.globalTime - lastRefreshTime <= internalTime.value)
		{
			int key = currentTune;
			m_OutputAudioName = string.Empty;
			if (m_Index2NoteDict.TryGetValue(key, out var value) && m_Note2AudioNameDict.TryGetValue(value, out var value2))
			{
				m_OutputAudioName = value2;
			}
			PlayAudio(m_OutputAudioName);
			currentTune++;
		}
		else
		{
			currentTune = 0;
			int key2 = currentTune;
			m_OutputAudioName = string.Empty;
			if (m_Index2NoteDict.TryGetValue(key2, out var value3) && m_Note2AudioNameDict.TryGetValue(value3, out var value4))
			{
				m_OutputAudioName = value4;
			}
			PlayAudio(m_OutputAudioName);
			currentTune++;
		}
		lastRefreshTime = TimeManager.globalTime;
	}

	private void PlayAudio(string audioName)
	{
		Entity entity = GetEntity();
		if (entity == null)
		{
			entity = flowGraph.entity?.entity;
		}
		string text = audioName;
		if (string.IsNullOrEmpty(text))
		{
			text = mediaPackageName.value;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (mediaPackagePos != null && mediaPackagePos.value != Vector3.zero)
			{
				AudioManager.Play(text, mediaPackagePos.value, Vector3.forward, Vector3.up);
			}
			else if (entity == null)
			{
				AudioManager.Play(text);
			}
			else
			{
				AudioManager.Play(text, entity.transform.gameObject);
			}
		}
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

	private void InitNote2AudioNameDict()
	{
		if (m_Note2AudioNameDict != null)
		{
			return;
		}
		m_Note2AudioNameDict = new Dictionary<string, string>();
		m_Index2NoteDict = new Dictionary<int, string>();
		for (int i = 0; i < note2AudioNameConfigList.Count; i++)
		{
			string[] array = note2AudioNameConfigList.get_Item(i).Split(m_Separator.value);
			if (array.Length < 2)
			{
				MJLog.LogError("PlayableBellFlowerConfigNode Init Error, 字符串格式错误:{0}", note2AudioNameConfigList.get_Item(i), ELogModule.Playable);
				continue;
			}
			string text = array[0].Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				MJLog.LogError("PlayableBellFlowerConfigNode Init Error, 音符名称错误:{0}", note2AudioNameConfigList.get_Item(i), ELogModule.Playable);
				continue;
			}
			string value = array[1].Trim();
			if (string.IsNullOrWhiteSpace(value))
			{
				MJLog.LogError("PlayableBellFlowerConfigNode Init Error, 音频名错误:{0}", note2AudioNameConfigList.get_Item(i), ELogModule.Playable);
				continue;
			}
			m_Note2AudioNameDict.set_Item(text, value);
			m_Index2NoteDict.set_Item(i, text);
		}
	}
}
