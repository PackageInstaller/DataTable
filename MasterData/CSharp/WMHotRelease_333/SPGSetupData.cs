using System;
using UnityEngine;

public class SPGSetupData : BattlePerformData
{
	public BaseUnitCtrl Unit;

	public SPGSetupData()
	{
		HadDuration = true;
	}

	public override void OnPerform()
	{
		ISPGMode iSPGMode = Unit.UnitAI as ISPGMode;
		iSPGMode.SetSPGMode(SelfPropelledArtilleryMode.SetUp);
		Unit.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Attack);
		float delay = 1f;
		if (!Unit.view.hasTimelineSpine)
		{
			try
			{
				delay = SkillRenderHot.PlayPhase_1(Unit, "SkillAppend_erect", null, TimeLineEventCallBack);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
				HadDuration = false;
				return;
			}
		}
		WMTimer.Delay(delay, () =>
		{
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		Unit = null;
		HadDuration = true;
	}

	private void TimeLineEventCallBack(string type, string param, GameObject anchor)
	{
		if (type != null && type == "audio")
		{
			UnitAudioForAnimator unitAudioForAnimator = new UnitAudioForAnimator();
			unitAudioForAnimator.SoundAndVoicePlay(param, Unit);
		}
	}
}
