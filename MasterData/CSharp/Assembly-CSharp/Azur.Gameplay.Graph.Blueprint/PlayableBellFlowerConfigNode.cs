using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("风铃草玩法 配置", 0)]
[Category("世界/玩法")]
[Description("风铃草玩法 相关配置")]
public class PlayableBellFlowerConfigNode : WorldFlowNode
{
	private FlowInput m_Input;

	private FlowOutput m_Output;

	private ValueInput<string> m_FlowerTriggerMelody;

	private ValueInput<string> m_Separator;

	private ValueInput<int> m_BellFlowerStartIndex;

	private ValueInput<int> m_CurBellFlowerIndex;

	[Name("音阶与音频名称列表(形如:音频,音频名)", 0)]
	public List<string> note2AudioNameConfigList = new List<string>();

	private string m_OutputAudioName;

	private Dictionary<int, string> m_Index2NoteDict;

	private Dictionary<string, string> m_Note2AudioNameDict;

	protected override void RegisterPorts()
	{
		m_Input = AddFlowInput("In", OnInput);
		m_Separator = AddValueInput<string>("分隔符").SetDefaultAndSerializedValue("*");
		m_FlowerTriggerMelody = AddValueInput<string>("简谱序列");
		m_BellFlowerStartIndex = AddValueInput<int>("起始风铃草Index").SetDefaultAndSerializedValue(0);
		m_CurBellFlowerIndex = AddValueInput<int>("当前风铃草Index");
		m_Output = AddFlowOutput("Out");
		AddValueOutput("对应音频名称", () => m_OutputAudioName);
	}

	private void OnInput(Flow f)
	{
		Init();
		int value = m_CurBellFlowerIndex.value;
		m_OutputAudioName = string.Empty;
		if (m_Index2NoteDict.TryGetValue(value, out var value2) && m_Note2AudioNameDict.TryGetValue(value2, out var value3))
		{
			m_OutputAudioName = value3;
		}
		m_Output.Call(f);
	}

	private void Init()
	{
		InitIndex2NoteDict();
		InitNote2AudioNameDict();
	}

	private void InitIndex2NoteDict()
	{
		if (m_Index2NoteDict != null)
		{
			return;
		}
		m_Index2NoteDict = new Dictionary<int, string>();
		if (m_FlowerTriggerMelody == null || m_FlowerTriggerMelody.value == null)
		{
			PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			return;
		}
		int value = m_BellFlowerStartIndex.value;
		if (value < 0)
		{
			MJLog.LogError("PlayableBellFlowerConfigNode Init Error, 风铃草起始index小于0:{0}，可能存在音符无法播放", value, ELogModule.Playable);
		}
		string[] array = m_FlowerTriggerMelody.value.Trim().Split(m_Separator.value);
		for (int i = 0; i < array.Length; i++)
		{
			string value2 = array[i].Trim();
			if (string.IsNullOrEmpty(value2))
			{
				MJLog.LogError("PlayableBellFlowerConfigNode Init Error, 音符格式错误:{0}", array[i], ELogModule.Playable);
				continue;
			}
			int key = i + value;
			m_Index2NoteDict.set_Item(key, value2);
		}
	}

	private void InitNote2AudioNameDict()
	{
		if (m_Note2AudioNameDict != null)
		{
			return;
		}
		m_Note2AudioNameDict = new Dictionary<string, string>();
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
			}
			else
			{
				m_Note2AudioNameDict.set_Item(text, value);
			}
		}
	}
}
