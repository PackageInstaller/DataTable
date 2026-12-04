using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CustomGamePlay;
using LogicTimeLineTools;
using Newtonsoft.Json;
using UnityEngine;

namespace Flux.Ability;

public class AbilityEventData_V2
{
	public string skillId = "";

	public string skillName = "";

	public float speed = 1f;

	public Dictionary<Type, List<LogicTimelineEventBase>> Type2EventListDict = new Dictionary<Type, List<LogicTimelineEventBase>>();

	private static List<Type> priorityKeys = new List<Type>
	{
		typeof(TimelineSkillActionEvent),
		typeof(TimelineEffectEvent),
		typeof(TimelineAnimationEvent),
		typeof(TimelineAudioEvent),
		typeof(TimelineCameraEffectEvent),
		typeof(TimelineProcedureMoveEvent),
		typeof(TimelineCreateCreatureEvent),
		typeof(TimelineActionEvent),
		typeof(TimelineCameraCreateEvent),
		typeof(TimelinePlayParticleEvent),
		typeof(TimelineAnimationClipMonsterEvent),
		typeof(TimelineProcedureMoveMonsterEvent),
		typeof(TimelineEffectDurationEvent),
		typeof(TimelineCameraPrefabAnimationEvent),
		typeof(TimelineOpenUIEvent),
		typeof(TimelineAudioDurationEvent),
		typeof(TimelineAcceptPreInputDurationEvent),
		typeof(TimelineShaderEffectDurationEvent),
		typeof(TimelineEmptyEvent),
		typeof(TimelineOpenUIEvent_Role),
		typeof(TimelineAnimationDurationEvent),
		typeof(TimelineProcedureMoveDurationEvent),
		typeof(XCAbilityDurationEvent_PointTargetPre)
	};

	public void Feed(FAbilityEvent fAbilityEvent)
	{
		LogicTimelineEventBase logicTimelineEventBase = fAbilityEvent.GetLogicTimelineEventBase();
		if (logicTimelineEventBase != null)
		{
			Type type = logicTimelineEventBase.GetType();
			if (!Type2EventListDict.TryGetValue(type, out var value))
			{
				value = new List<LogicTimelineEventBase>();
				Type2EventListDict.Add(type, value);
			}
			value.Add(logicTimelineEventBase);
		}
	}

	public void FeedLogicTimelineEventBaseDirectly(LogicTimelineEventBase logicTimelineEventBase)
	{
		if (logicTimelineEventBase != null)
		{
			Type type = logicTimelineEventBase.GetType();
			if (!Type2EventListDict.TryGetValue(type, out var value))
			{
				value = new List<LogicTimelineEventBase>();
				Type2EventListDict.Add(type, value);
			}
			value.Add(logicTimelineEventBase);
		}
	}

	public EditorLogicTimelineDataBase ToEditorLogicTimelineDataBase()
	{
		EditorLogicTimelineDataBase editorLogicTimelineDataBase = new EditorLogicTimelineDataBase();
		LogicTimeLineBase logicTimeLineBase = new LogicTimeLineBase
		{
			LogicTimelineAdvanceType = ELogicTimelineAdvanceType.LogicExecute,
			FrameRate = 30
		};
		editorLogicTimelineDataBase.Init(logicTimeLineBase);
		HashSet<Type> prioritySet = new HashSet<Type>(priorityKeys);
		IEnumerable<Type> first = priorityKeys.Where((Type key) => Type2EventListDict.ContainsKey(key));
		IEnumerable<Type> second = Type2EventListDict.Keys.Where((Type key) => !prioritySet.Contains(key));
		foreach (Type item in first.Concat(second))
		{
			List<LogicTimelineEventBase> eventList = Type2EventListDict.get_Item(item);
			AddEventToLogicTimeline(logicTimeLineBase, item, eventList);
		}
		return editorLogicTimelineDataBase;
	}

	private static void AddEventToLogicTimeline(LogicTimeLineBase logicTimeLineBase, Type type, List<LogicTimelineEventBase> eventList)
	{
		if (eventList.Count <= 0)
		{
			return;
		}
		LogicTimelineTrackBase logicTimelineTrack = GetLogicTimelineTrack(type);
		logicTimeLineBase.AddLogicTimelineTrack(logicTimelineTrack);
		foreach (LogicTimelineEventBase @event in eventList)
		{
			logicTimelineTrack.AddLogicTimelineEvent(@event);
		}
	}

	private static LogicTimelineTrackBase GetLogicTimelineTrack(Type type)
	{
		LogicTimelineTrackBase result = null;
		TimelineEventAttribute timelineEventAttribute = (TimelineEventAttribute)Attribute.GetCustomAttribute(type, typeof(TimelineEventAttribute));
		if (timelineEventAttribute != null)
		{
			result = Activator.CreateInstance(timelineEventAttribute.trackType) as LogicTimelineTrackBase;
		}
		else
		{
			Debug.LogError($"TimelineEventAttribute not found on the class {type}.");
		}
		return result;
	}

	public static void GenerateJsonConfig()
	{
		string path = "Assets/GameRes/GameResMobile/Battle/FluxSkill/AbilityJsonData/abilityConfig.json";
		List<string> list = new List<string>();
		string[] files = Directory.GetFiles(Path.Combine(Directory.GetCurrentDirectory(), "Assets/GameRes/GameResMobile/Battle/FluxSkill/AbilityJsonData/"));
		for (int i = 0; i < files.Length; i++)
		{
			string fileName = Path.GetFileName(files[i]);
			if (!fileName.Contains(".meta") && !fileName.Contains("abilityConfig.json"))
			{
				list.Add(fileName);
			}
		}
		JsonSerializerSettings jsonSerializerSettings = JsonTool.GetJsonSerializerSettings();
		string contents = JsonConvert.SerializeObject(list, jsonSerializerSettings);
		File.WriteAllText(path, contents);
		File.WriteAllText("../Server/Assets/Resources/AbilityJsonData/abilityConfig.json", contents);
	}

	public string GenerateSingleJsonConfig()
	{
		EditorLogicTimelineDataBase value = ToEditorLogicTimelineDataBase();
		string text = "Assets/GameRes/GameResMobile/Battle/FluxSkill/AbilityJsonData/" + skillName + ".json";
		JsonSerializerSettings jsonSerializerSettings = JsonTool.GetJsonSerializerSettings();
		string contents = JsonConvert.SerializeObject(value, jsonSerializerSettings);
		File.WriteAllText(text, contents);
		Debug.Log("保存json " + text);
		string text2 = "../Server/Assets/Resources/AbilityJsonData/" + skillName + ".json";
		File.WriteAllText(text2, contents);
		Debug.Log("保存json " + text2);
		return text;
	}
}
