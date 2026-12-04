using System;
using CustomGamePlay;
using Flux;
using Flux.Ability;
using UnityEngine;

[Obsolete]
public class AbilityEventData : MonoBehaviour
{
	public string skillId = "";

	public string skillName = "";

	public float speed = 1f;

	public XCEventOwnerData<XCAbilityInstantEvent_SkillAction> SkillActionEvents = new XCEventOwnerData<XCAbilityInstantEvent_SkillAction>();

	public XCEventOwnerData<XCAbilityInstantEvent_Effect> EffectEvents = new XCEventOwnerData<XCAbilityInstantEvent_Effect>();

	public XCEventOwnerData<XCAbilityInstantEvent_Animation> AnimationEvents = new XCEventOwnerData<XCAbilityInstantEvent_Animation>();

	public XCEventOwnerData<XCAbilityInstantEvent_CameraEffect> CameraEffectEvents = new XCEventOwnerData<XCAbilityInstantEvent_CameraEffect>();

	public XCEventOwnerData<XCAbilityInstantEvent_Audio> AudioEvents = new XCEventOwnerData<XCAbilityInstantEvent_Audio>();

	public XCEventOwnerData<XCAbilityInstantEvent_ProcedureMove> ProcedureMoveEvents = new XCEventOwnerData<XCAbilityInstantEvent_ProcedureMove>();

	public XCEventOwnerData<XCAbilityInstantEvent_CreateCreature> CreateCreatureEvents = new XCEventOwnerData<XCAbilityInstantEvent_CreateCreature>();

	public XCEventOwnerData<XCAbilityInstantEvent_ActionEvent> ActionEvents = new XCEventOwnerData<XCAbilityInstantEvent_ActionEvent>();

	public XCEventOwnerData<XCAbilityInstantEvent_CameraCreate> CameraCreateEvents = new XCEventOwnerData<XCAbilityInstantEvent_CameraCreate>();

	public XCEventOwnerData<XCAbilityInstantEvent_PlayParticle> ParticleEvents = new XCEventOwnerData<XCAbilityInstantEvent_PlayParticle>();

	public XCEventOwnerData<XCAbilityDurationEvent_AnimationClipMonster> AnimationClipMonsterEvents = new XCEventOwnerData<XCAbilityDurationEvent_AnimationClipMonster>();

	public XCEventOwnerData<XCAbilityDurationEvent_ProcedureMoveMonster> ProcedureMoveMonsterEvents = new XCEventOwnerData<XCAbilityDurationEvent_ProcedureMoveMonster>();

	public XCEventOwnerData<XCAbilityDurationEvent_EffectDuration> EffectDurationEvents = new XCEventOwnerData<XCAbilityDurationEvent_EffectDuration>();

	public XCEventOwnerData<XCAbilityDurationEvent_CameraPrefabAnimation> CameraPrefabAnimationEvents = new XCEventOwnerData<XCAbilityDurationEvent_CameraPrefabAnimation>();

	public XCEventOwnerData<XCAbilityDurationEvent_OpenUI> OpenUIEvents = new XCEventOwnerData<XCAbilityDurationEvent_OpenUI>();

	public XCEventOwnerData<XCAbilityDurationEvent_Audio> AudioDurationEvents = new XCEventOwnerData<XCAbilityDurationEvent_Audio>();

	public XCEventOwnerData<XCAbilityDurationEvent_AcceptPreInputEvent> AcceptPreInputDurationEvents = new XCEventOwnerData<XCAbilityDurationEvent_AcceptPreInputEvent>();

	public XCEventOwnerData<XCAbilityDurationEvent_ShaderEffect> ShaderEffectEvents = new XCEventOwnerData<XCAbilityDurationEvent_ShaderEffect>();

	public XCEventOwnerData<XCAbilityDurationEvent_Empty> EmptyEvents = new XCEventOwnerData<XCAbilityDurationEvent_Empty>();

	public XCEventOwnerData<XCAbilityDurationEvent_OpenUI_Role> OpenUIEvents_Role = new XCEventOwnerData<XCAbilityDurationEvent_OpenUI_Role>();

	public XCEventOwnerData<XCAbilityDurationEvent_Animation> AnimationDuraionEvents = new XCEventOwnerData<XCAbilityDurationEvent_Animation>();

	public XCEventOwnerData<XCAbilityDurationEvent_ProcedureMove> ProcedureMoveDuraionEvents = new XCEventOwnerData<XCAbilityDurationEvent_ProcedureMove>();

	public XCEventOwnerData<XCAbilityDurationEvent_PointTargetPre> PointTargetPreEvents = new XCEventOwnerData<XCAbilityDurationEvent_PointTargetPre>();

	public EditorLogicTimelineDataBase ToEditorLogicTimelineDataBase()
	{
		EditorLogicTimelineDataBase editorLogicTimelineDataBase = new EditorLogicTimelineDataBase();
		LogicTimeLineBase logicTimeLineBase = new LogicTimeLineBase
		{
			LogicTimelineAdvanceType = ELogicTimelineAdvanceType.LogicExecute,
			FrameRate = 30
		};
		editorLogicTimelineDataBase.Init(logicTimeLineBase);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, SkillActionEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, EffectEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, AnimationEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, AudioEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, CameraEffectEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, ProcedureMoveEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, CreateCreatureEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, ActionEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, CameraCreateEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, ParticleEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, AnimationClipMonsterEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, ProcedureMoveMonsterEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, EffectDurationEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, CameraPrefabAnimationEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, OpenUIEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, AudioDurationEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, AcceptPreInputDurationEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, ShaderEffectEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, EmptyEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, OpenUIEvents_Role);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, AnimationDuraionEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, ProcedureMoveDuraionEvents);
		ConvertFromXCAilityEventToTimelineEvent(logicTimeLineBase, PointTargetPreEvents);
		return editorLogicTimelineDataBase;
	}

	public static void ConvertFromXCAilityEventToTimelineEvent<T>(LogicTimeLineBase logicTimeLineBase, XCEventOwnerData<T> events) where T : XCEvent
	{
		if (events.Events.Count <= 0)
		{
			return;
		}
		LogicTimelineTrackBase logicTimelineTrackByXCEvent = GetLogicTimelineTrackByXCEvent<T>();
		logicTimeLineBase.AddLogicTimelineTrack(logicTimelineTrackByXCEvent);
		foreach (T @event in events.Events)
		{
			if (@event is XCAbilityEvent xCAbilityEvent)
			{
				logicTimelineTrackByXCEvent.AddLogicTimelineEvent(xCAbilityEvent.GetLogicTimelineEvent());
			}
			else
			{
				Debug.LogError($"editorEvent 格式不是ability的, 是{@event.GetType()}");
			}
		}
	}

	private static LogicTimelineTrackBase GetLogicTimelineTrackByXCEvent<T>() where T : XCEvent
	{
		Type typeFromHandle = typeof(T);
		LogicTimelineTrackBase result = null;
		XCAbilityEventBindLogicTimelineEventAttribute xCAbilityEventBindLogicTimelineEventAttribute = (XCAbilityEventBindLogicTimelineEventAttribute)Attribute.GetCustomAttribute(typeFromHandle, typeof(XCAbilityEventBindLogicTimelineEventAttribute));
		if (xCAbilityEventBindLogicTimelineEventAttribute == null)
		{
			Debug.LogError($"XCAbilityEventBindLogicTimelineEventAttribute not found on the class {typeFromHandle}.");
			return null;
		}
		TimelineEventAttribute timelineEventAttribute = (TimelineEventAttribute)Attribute.GetCustomAttribute(xCAbilityEventBindLogicTimelineEventAttribute.logicTimelineType, typeof(TimelineEventAttribute));
		if (timelineEventAttribute != null)
		{
			result = Activator.CreateInstance(timelineEventAttribute.trackType) as LogicTimelineTrackBase;
		}
		else
		{
			Debug.LogError($"TimelineEventAttribute not found on the class {xCAbilityEventBindLogicTimelineEventAttribute.logicTimelineType}.");
		}
		return result;
	}
}
