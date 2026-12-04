using System.Collections.Generic;
using CSnap.Client;
using Flux.Ability;
using ParadoxNotion.Design;
using UnityEngine;

namespace Flux;

public class SkillEventData : MonoBehaviour
{
	public string skillId = "";

	public string skillName = "";

	public float speed = 1f;

	[ShowIf("HasObjEvent", "no")]
	public XCObjEvent ObjEvent;

	[ShowIf("ShowAnimEvents", "no")]
	public XCEventOwnerData<XCAnimEvent> AnimEvents = new XCEventOwnerData<XCAnimEvent>();

	[ShowIf("ShowMoveEvents", "no")]
	public XCEventOwnerData<XCMoveEvent> MoveEvents = new XCEventOwnerData<XCMoveEvent>();

	[ShowIf("ShowRotateEvents", "no")]
	public XCEventOwnerData<XCRotateEvent> RotateEvents = new XCEventOwnerData<XCRotateEvent>();

	[ShowIf("ShowScale", "no")]
	public XCEventOwnerData<XCScaleEvent> ScaleEvents = new XCEventOwnerData<XCScaleEvent>();

	[ShowIf("ShowSwitchEvents", "no")]
	public XCEventOwnerData<XCSwitchEvent> SwitchEvents = new XCEventOwnerData<XCSwitchEvent>();

	[ShowIf("ShowMsgEvents", "no")]
	public XCEventOwnerData<XCMsgEvent> MsgEvents = new XCEventOwnerData<XCMsgEvent>();

	[ShowIf("ShowTriggerEvents", "no")]
	public XCEventOwnerData<XCTriggerEvent> TriggerEvents = new XCEventOwnerData<XCTriggerEvent>();

	public XCEventOwnerData<XCActionEvent> ActionEvents = new XCEventOwnerData<XCActionEvent>();

	public XCEventOwnerData<XCCreatureEvent> CreatureEvents = new XCEventOwnerData<XCCreatureEvent>();

	public XCEventOwnerData<XCCreatureEventV2> CreatureV2Events = new XCEventOwnerData<XCCreatureEventV2>();

	public XCEventOwnerData<XCAudioEvent> AudioEvents = new XCEventOwnerData<XCAudioEvent>();

	public XCEventOwnerData<XCCreateCameraEvent> CreateCameraEvents = new XCEventOwnerData<XCCreateCameraEvent>();

	public XCEventOwnerData<XCCameraEffectEvent> CameraEffectEvents = new XCEventOwnerData<XCCameraEffectEvent>();

	public XCEventOwnerData<XCPointDistributionEvent> PointDistributionEvents = new XCEventOwnerData<XCPointDistributionEvent>();

	public XCEventOwnerData<XCProceduralMovementEvent> ProceduralMovementEvents = new XCEventOwnerData<XCProceduralMovementEvent>();

	public XCEventOwnerData<XCShaderEffectEvent> ShaderEffectEvents = new XCEventOwnerData<XCShaderEffectEvent>();

	public XCEventOwnerData<XCAbilityDurationEvent_OpenUI> AbilityOpenUIEvents = new XCEventOwnerData<XCAbilityDurationEvent_OpenUI>();

	[UnityEngine.Header("嵌套子技能")]
	public List<SkillEventData> subSkillData = new List<SkillEventData>();

	public bool HasObjEvent
	{
		get
		{
			if (ObjEvent != null)
			{
				return ObjEvent.VFXId > 0;
			}
			return false;
		}
	}

	public bool ShowAnimEvents => IsHasLen(AnimEvents);

	public bool ShowMoveEvents => IsHasLen(MoveEvents);

	public bool ShowRotateEvents => IsHasLen(RotateEvents);

	public bool ShowScale => IsHasLen(ScaleEvents);

	public bool ShowSwitchEvents => IsHasLen(SwitchEvents);

	public bool ShowMsgEvents => IsHasLen(MsgEvents);

	public bool ShowTriggerEvents => IsHasLen(TriggerEvents);

	public bool IsHasLen<T>(XCEventOwnerData<T> data) where T : XCEvent
	{
		return data.Events.Count > 0;
	}
}
