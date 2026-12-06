using System.Collections.Generic;
using Game.Render.skill;
using Spine;
using UnityEngine;

public class PlayTimeLineData : BattlePerformData
{
	public bool NeedFaceToTarget;

	public bool NeedWaitFinish = true;

	private List<string> _phaseList = new List<string>();

	private SkillRender _skillRender;

	private PlayTimelineEventCallBack _timeLineEventCallBack;

	public BaseUnitCtrl Attacker { get; private set; }

	public BaseUnitCtrl Target { get; private set; }

	public MapGridItemCtrl PerformGrid { get; private set; }

	public string ModelName { get; private set; }

	public string TimelineName { get; private set; }

	public DamageType DamageType { get; private set; }

	public IReadOnlyList<string> PhaseList => _phaseList;

	public void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, string timelineName, DamageType damageType)
	{
		Attacker = attacker;
		TimelineName = timelineName;
		Target = target;
		DamageType = damageType;
	}

	public void Init(MapGridItemCtrl performGrid, string modelName, string timelineName)
	{
		PerformGrid = performGrid;
		ModelName = modelName;
		TimelineName = timelineName;
	}

	public int IndexOfPhase(string phase)
	{
		return _phaseList.IndexOf(phase);
	}

	public void AddPhase(string phase)
	{
		_phaseList.Add(phase);
	}

	public void AddPhase(List<string> phaseList)
	{
		_phaseList.AddRange(phaseList);
	}

	public void InsertPhase(int index, string phase)
	{
		_phaseList.Insert(index, phase);
	}

	public void SetTimelineName(string name)
	{
		TimelineName = name;
	}

	public override void Clear()
	{
		base.Clear();
		PerformGrid = null;
		Attacker = null;
		Target = null;
		TimelineName = string.Empty;
		ModelName = string.Empty;
		DamageType = DamageType.None;
		_phaseList.Clear();
		_skillRender = null;
		_timeLineEventCallBack = null;
		NeedWaitFinish = true;
		NeedFaceToTarget = false;
	}

	public void PlayTimeline(PlayTimelineEventCallBack timeLineEventCallBack)
	{
		BattleTimeScale.inst.Play();
		_timeLineEventCallBack = timeLineEventCallBack;
		if (PerformGrid != null)
		{
			_skillRender = SkillRenderHot.CreateTimelineOnGrid(ModelName, TimelineName, PerformGrid, Target, TimeLineEventCallBack);
			_skillRender.StartTL();
			return;
		}
		if (Attacker != null && Attacker.view.hasTimelineSpine)
		{
			Attacker.view.ForceTimelineAllFinish();
		}
		if (DamageType == DamageType.AttackBackDamage)
		{
			Attacker.ChangeFaceToByTarget(Target);
			Attacker.model.UpdateOriginFaceTo();
			if (!UnitForcesManager.Inst.IsPlayerFriend(Attacker.model.unitForce) || Attacker.model.ArmySoldier == ArmySoldier.AirBomber || Attacker.view.IsInWarinningFieldState())
			{
				PlayTimeLine();
				return;
			}
			float delay = Attacker.view.PlayReady(Target);
			WMTimer.Delay(delay, () =>
			{
				PlayTimeLine();
			});
		}
		else if (DamageType == DamageType.Warning)
		{
			Attacker.ChangeFaceToByTargetPos(Target.view.GetViewPos());
			Attacker.model.UpdateOriginFaceTo();
			PlayTimeLine();
		}
		else
		{
			PlayTimeLine();
		}
	}

	private void PlayTimeLine()
	{
		GameCamera.inst.StopFollow();
		if (NeedFaceToTarget && Target != null)
		{
			Attacker.view.FaceToTarget(Target);
		}
		_skillRender = SkillRenderHot.CreateTimeline(Attacker, TimelineName, TimeLineEventCallBack, Target);
		if (_skillRender == null)
		{
			TimeLineEventCallBack("allFinish", null, null);
			return;
		}
		if (PhaseList.Count > 0)
		{
			_skillRender.StartTL(_phaseList);
		}
		else
		{
			_skillRender.StartTL();
		}
		Attacker?.view.SetColor(UnitSpineColorType.Origin, force: true);
	}

	private void TimeLineEventCallBack(string type, string param, GameObject anchor)
	{
		switch (type)
		{
		case "buff":
			break;
		case "effect":
			if (Attacker != null)
			{
				Attacker.view.ShowEffectWithAudio(param, Attacker, anchor);
			}
			break;
		case "playNextPhase":
			if ((object)_skillRender != null)
			{
				_skillRender.Play(param);
			}
			break;
		case "audio":
			if (Attacker != null)
			{
				UnitAudioForAnimator unitAudioForAnimator = new UnitAudioForAnimator();
				unitAudioForAnimator.SoundAndVoicePlay(param, Attacker);
			}
			break;
		case "allFinish":
			Attacker?.view.RevertColor();
			if ((object)_skillRender != null)
			{
				_skillRender.OnAllFinish();
			}
			if (PerformGrid != null)
			{
				Object.Destroy(_skillRender.gameObject);
			}
			else
			{
				Attacker.view.SkillTimelineEnd();
			}
			if (_timeLineEventCallBack != null)
			{
				_timeLineEventCallBack((!(Attacker == null)) ? Attacker.model.dynamicId : (-1), type, param, anchor);
			}
			break;
		case "skin":
		{
			Skeleton skeleton = _skillRender.spine.skeleton;
			skeleton.SetSkin(param);
			skeleton.SetSlotsToSetupPose();
			Attacker.view.ChangeSkin(param, withTimeline: false);
			break;
		}
		default:
			if (_timeLineEventCallBack != null)
			{
				_timeLineEventCallBack((!(Attacker == null)) ? Attacker.model.dynamicId : (-1), type, param, anchor);
			}
			break;
		}
	}
}
