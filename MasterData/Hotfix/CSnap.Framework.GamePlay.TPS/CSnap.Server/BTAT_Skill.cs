using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("释放技能（废弃）", 0)]
[Category("行为树/技能")]
public class BTAT_Skill : BT_ActionTask
{
	[Name("技能名称", 0)]
	public BBParameter<string> SkillName = string.Empty;

	[Name("等待技能播放结束", 0)]
	public BBParameter<bool> WaitSkillEnd = true;

	private bool HasReceiveResult;

	private bool Result;

	protected override void OnExecute()
	{
		base.OnExecute();
		HasReceiveResult = false;
		Result = false;
		if (string.IsNullOrEmpty(SkillName.value))
		{
			EndAction(success: false);
			return;
		}
		Context.Brain.OnEventReceived += OnSkillResultReceived;
		IAISkillCaster skillCaster = Context.SkillCaster;
		if (skillCaster != null && !skillCaster.ReleaseSkill(new FAISkillReleaseData
		{
			SkillName = SkillName.value,
			SkillHash = SkillName.value.GetHashCode()
		}))
		{
			EndAction(success: false);
			return;
		}
		FAISKillNotifyData item = new FAISKillNotifyData
		{
			SkillHash = SkillName.value.GetHashCode(),
			State = EAISKillNotifyState.Release
		};
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SkillNotifyReliable>.Index) is SkillNotifyReliable skillNotifyReliable)
		{
			skillNotifyReliable.EntityId = Context.EntityActor.OwnerEntity.ID;
			skillNotifyReliable.SkillDatas.Add(item);
			ReliableEventUtil.ServerSendReliableEvent(Context.AttachedEntityWorld, skillNotifyReliable);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (HasReceiveResult)
		{
			EndAction(Result);
		}
	}

	private void OnSkillResultReceived(string name, object value, object sender)
	{
		if (SkillName.value == name)
		{
			HasReceiveResult = true;
			Result = (bool)value;
		}
	}

	protected override void OnStop(bool interrupted)
	{
		if (interrupted)
		{
			FAISKillNotifyData item = new FAISKillNotifyData
			{
				SkillHash = SkillName.value.GetHashCode(),
				State = EAISKillNotifyState.Interrupted
			};
			if (!(ReliableMsgManager.Alloc(ReliableEventIndex<SkillNotifyReliable>.Index) is SkillNotifyReliable skillNotifyReliable))
			{
				return;
			}
			skillNotifyReliable.EntityId = Context.EntityActor.OwnerEntity.ID;
			skillNotifyReliable.SkillDatas.Add(item);
			ReliableEventUtil.ServerSendReliableEvent(Context.AttachedEntityWorld, skillNotifyReliable);
			Context.SkillCaster?.StopSkill(SkillName.value);
		}
		base.OnStop(interrupted);
	}

	protected override void OnStop()
	{
		Context.Brain.OnEventReceived -= OnSkillResultReceived;
		HasReceiveResult = false;
		Result = false;
		base.OnStop();
	}
}
