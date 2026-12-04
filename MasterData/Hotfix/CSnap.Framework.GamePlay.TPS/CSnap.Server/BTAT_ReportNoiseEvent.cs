using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("报告噪声事件", 0)]
[Category("行为树/战斗")]
public class BTAT_ReportNoiseEvent : BT_ActionTask
{
	public enum EBTReportNoiseLocationType
	{
		SelfEntity,
		ReportEntity,
		Custom
	}

	[Name("报告对象Id", 0)]
	public BBParameter<int> ReportEntityId;

	[Name("噪声范围", 0)]
	public BBParameter<float> NoiseMaxRange = 10f;

	[Name("噪声位置类型", 0)]
	public EBTReportNoiseLocationType LocationType;

	[Name("自定义噪声位置", 0)]
	public BBParameter<Vector3> CustomNoiseLocation;

	[Name("噪声Tag", 0)]
	public EHearStimulusFlag HearStimulusFlag;

	[Name("延迟", 0)]
	public BBParameter<float> AddDelay;

	[Name("不允许自身接收此事件", 0)]
	public BBParameter<bool> NotAllowSelfReceive = true;

	protected override void OnExecute()
	{
		base.OnExecute();
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)ReportEntityId.value);
		if (entity == null)
		{
			EndAction(success: false);
			return;
		}
		Vector3 v = Vector3.zero;
		switch (LocationType)
		{
		case EBTReportNoiseLocationType.SelfEntity:
			v = AIViewUtility.GetCenter(Context.OwnerEntity).ToVector3();
			break;
		case EBTReportNoiseLocationType.ReportEntity:
			v = AIViewUtility.GetCenter(entity).ToVector3();
			break;
		case EBTReportNoiseLocationType.Custom:
			v = CustomNoiseLocation.value;
			break;
		}
		AISenseUtility.ReportNoiseEvent(Context.AttachedEntityWorld, NotAllowSelfReceive.value ? Context.OwnerEntity.ID : ((uint)ReportEntityId.value), v.ToFloat3(), (uint)ReportEntityId.value, 1f, NoiseMaxRange.value, forceIgnoreHearRange: false, "", (int)HearStimulusFlag, AddDelay.value);
		EndAction(success: true);
	}
}
