using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class HUDWarningItemView : HUDBaseItemView
{
	[SerializeField]
	public CanvasGroup trans_warningcontainer;

	[SerializeField]
	public Image img_warningicon;

	[SerializeField]
	public CanvasGroup trans_combatingcontainer;

	[SerializeField]
	public Animation anim_combat;

	[SerializeField]
	public Image img_arrowup;

	protected bool bPreIsCombat;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Warn;
	}

	public override void DoRefresh(float deltaTime)
	{
		if (!bActive || OwnerEntity == null)
		{
			return;
		}
		base.DoRefresh(deltaTime);
		AICombatComponent component = OwnerEntity.GetComponent<AICombatComponent>();
		AIReplicationStateComponent component2 = OwnerEntity.GetComponent<AIReplicationStateComponent>();
		if (component != null && component2 != null)
		{
			bool flag = AICombatUtility.IsCombatState(OwnerWorld, OwnerEntity.ID);
			trans_combatingcontainer.alpha = (flag ? 1 : 0);
			if (!bPreIsCombat & flag)
			{
				anim_combat.Play("Ani_AIHudItem_Arrowup_Red");
			}
			bool flag2 = component2.CurrentGauge > component.GaugeConfig.MinGauge && !flag;
			trans_warningcontainer.alpha = (flag2 ? 1 : 0);
			if (flag2)
			{
				float fillAmount = MapRange(component2.CurrentGauge, component.GaugeConfig.MinGauge, component.GaugeConfig.CombatGauge, 0f, 1f);
				img_warningicon.fillAmount = fillAmount;
			}
			bPreIsCombat = flag;
		}
	}

	public void UpdateWarn(float deltaTime)
	{
	}

	public float MapRange(float value, float originA, float originB, float mapA, float mapB)
	{
		float num = (value - originA) / (originB - originA);
		float num2 = mapB - mapA;
		return mapA + num2 * num;
	}
}
