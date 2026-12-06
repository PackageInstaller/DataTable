using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class SkillShow
{
	private Vignette _vigneete;

	private const int RANGE_TO_BOSS = 5;

	private List<BaseUnitCtrl> _units;

	private const float VIGNEETE_SHOW_DURATION = 2f;

	private const float VIGNEETE_HIDE_DURATION = 1f;

	private const float VIGNEETE_BEGIN_VAL = 0f;

	private const float VIGNEETE_END_VAL = 0.6f;

	private Tween _tween;

	private bool _hideVignette = true;

	public SkillShow()
	{
		Init();
	}

	private void Init()
	{
		GameObject gameObject = GameObject.Find("Effects");
		if (gameObject != null)
		{
			PostProcessVolume componentInChildren = gameObject.GetComponentInChildren<PostProcessVolume>();
			if (componentInChildren != null)
			{
				_vigneete = componentInChildren.profile.GetSetting<Vignette>();
			}
		}
	}

	public void ShowBegin(List<BaseUnitCtrl> units, List<GridVector> unitsPos, GridVector attackerPos, SkillBase skillBase, ActiveSkillCtrl activeSkillCtrl)
	{
		if (MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars)
		{
			return;
		}
		_units = units;
		if (skillBase.SkillMode != SkillMode.Command && skillBase.SkillType == SkillType.Attack)
		{
			BattleUI.inst.ShowSkillUIEff();
		}
		if (BattleGameSettingCtrl.CutInOn() && GameCamera.inst.autoFocus)
		{
			SkillShowType skillShowType = skillBase.needCameraZoomIn;
			if (activeSkillCtrl != null && activeSkillCtrl.ChangeRangeValue > 5)
			{
				skillShowType = SkillShowType.FullScreen;
			}
			if (skillBase.CameraFocusOnCaster)
			{
				GameCamera.inst.LookAtAndZoomIn(attackerPos, skillShowType);
			}
			else
			{
				GameCamera.inst.LookAtAndZoomIn(unitsPos, skillShowType);
			}
		}
		Vignette();
		AllGridsDark();
		try
		{
			MapLightCtrl.inst.LightOnForRole(units.get_Item(0));
		}
		catch
		{
			Debug.LogWarning("此时拿不到施法者的timeline TS?");
		}
		MapLightCtrl.inst.EnhanceGroundLight();
	}

	public void ShowEnd()
	{
		HideVignette();
		SelectGridManager.inst.SetMaskRevertState(maskRevert: true);
		SelectGridManager.inst.RecycleAll();
		MapLightCtrl.inst.RevertGroundLight();
	}

	private void Vignette()
	{
		if (_vigneete == null)
		{
			return;
		}
		if (_tween != null)
		{
			_tween.Kill();
		}
		if (_hideVignette)
		{
			_hideVignette = false;
			_vigneete.enabled.value = true;
			_vigneete.smoothness.value = 0.4f;
			float va = 0f;
			_tween = DOTween.To(() => va, (float c) =>
			{
				va = c;
				_vigneete.intensity.value = va;
			}, 0.6f, 2f).SetEase(Ease.OutCubic);
		}
	}

	private void HideVignette()
	{
		if (_vigneete == null)
		{
			return;
		}
		if (_tween != null)
		{
			_tween.Kill();
		}
		if (!_hideVignette)
		{
			_hideVignette = true;
			float va = 0.6f;
			_tween = DOTween.To(() => va, (float c) =>
			{
				va = c;
				_vigneete.intensity.value = va;
			}, 0f, 1f).SetEase(Ease.OutCubic).OnComplete(() =>
			{
				_vigneete.enabled.value = false;
			});
		}
	}

	private void AllGridsDark()
	{
		BattleMask.inst.Revert();
		BattleMask.inst.PrepareDark(MapCtrl.inst);
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int i = 0; i < gridsByAreaId.Count; i++)
		{
			BattleMask.inst.PrepareDark(gridsByAreaId.get_Item(i));
			if (gridsByAreaId.get_Item(i).block != null)
			{
				BattleMask.inst.PrepareDark(gridsByAreaId.get_Item(i).block.view);
			}
		}
		if (_units.Count > 0)
		{
			BattleMask.inst.BakeWithActor(_units.get_Item(0).view);
		}
		else
		{
			BattleMask.inst.Bake();
		}
	}
}
