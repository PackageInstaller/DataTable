using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.AnimationDurationEvent, typeof(LogicTimelineAnimationDurationByExternalTrack), 10)]
public class TimelineAnimationDurationByExternalEvent : LogicTimelineDurationEventBase
{
	public EExternalAnimInfo externalAnimInfo;

	public float PlayRate = 1f;

	private string _animationName = "";

	private byte _roleAnimLayer;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineAnimationDurationByExternalEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineAnimationDurationByExternalEvent>();
		oneObject.PlayRate = PlayRate;
		return oneObject;
	}

	private void RefreshEndFrame(int playFrame)
	{
		EndFrame = StartFrame + playFrame;
		Track.RefreshEndFrameIndex();
		Track.TimeLine.RefreshEndFrame();
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity == null)
		{
			return;
		}
		int playFrame = 0;
		if (externalAnimInfo == EExternalAnimInfo.Emotes)
		{
			SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent, Game>();
			if (component != null)
			{
				int emotesIndex = component.EmotesIndex;
				RoleAndWeaponSkinComponent component2 = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
				if (component2.EmotesAnimList.Count > emotesIndex)
				{
					TbEmotesAnimations tbEmotesAnimations = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbEmotesAnimations;
					int key = component2.EmotesAnimList.get_Item(emotesIndex);
					EmotesAnimations emotesAnimations = tbEmotesAnimations.Get(key);
					if (emotesAnimations != null)
					{
						_animationName = emotesAnimations.EmotesAnim;
						playFrame = emotesAnimations.AnimFrames;
					}
					else
					{
						playFrame = 0;
					}
				}
				else
				{
					playFrame = 0;
				}
			}
		}
		RefreshEndFrame(playFrame);
		if (entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy && _animationName != "")
		{
			_roleAnimLayer = animatorProxy.PlayMontage(_animationName, 0, PlayRate);
		}
	}

	protected override void OnFinish()
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null && entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy && _animationName != "")
		{
			animatorProxy.PlayMontage(string.Empty, _roleAnimLayer, PlayRate);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_animationName = string.Empty;
		_roleAnimLayer = 0;
		PlayRate = 1f;
	}
}
