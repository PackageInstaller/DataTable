using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class HUDCampIndicatorItemView : HUDBaseItemView
{
	public Color teamMateColor = Color.blue;

	public Color enemyColor = Color.red;

	public Image IndicatorIcon;

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.CampIndicator;
	}

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (GameModeUtils.IsARAMorARAMRankMode(world) && GameConfigManager.GetCurModeConfigData(world).DisplayCampIndicatorEanbled)
		{
			canvasGroup.alpha = 1f;
			Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(ownerEntityId);
			if (entity != null)
			{
				Color color = (TeamUtils.IsLocalTeamMate(world, entity) ? teamMateColor : enemyColor);
				IndicatorIcon.color = color;
			}
		}
	}

	public override void Recycle()
	{
		base.Recycle();
		if (IsCanvasGroupValid)
		{
			canvasGroup.alpha = 0f;
		}
	}
}
