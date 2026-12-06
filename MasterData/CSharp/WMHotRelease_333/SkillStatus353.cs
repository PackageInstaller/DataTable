using System;
using UnityEngine;

public class SkillStatus353 : BaseSkillStatus
{
	private bool _hasChangeSpine;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
	}

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		try
		{
			if (!_hasChangeSpine && Target.model.Info.Elite >= 2)
			{
				Target.view.ChangeSpineMode("lankaisiteE");
				_hasChangeSpine = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("SkillStatus353 兰凯斯特爆衣代码还有问题1？" + ex.Message);
		}
	}

	public override void HideBuffEffect()
	{
		base.HideBuffEffect();
		try
		{
			if (_hasChangeSpine)
			{
				Target.view.RevertSpineMode();
				_hasChangeSpine = false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("SkillStatus353 兰凯斯特爆衣代码还有问题2？" + ex.Message);
		}
	}
}
