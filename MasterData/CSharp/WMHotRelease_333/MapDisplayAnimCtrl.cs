using System.Runtime.CompilerServices;
using DG.Tweening;
using Game.Render.PostProcessing;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class MapDisplayAnimCtrl : HotBehaviour
{
	private ScanIn _scanIn;

	private float _scanInDuration;

	public static MapDisplayAnimCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.mapDisplayAnim;
		}
	}

	private void Play()
	{
		float va = 0f;
		DOTween.To(() => va, (float c) =>
		{
			va = c;
			_scanIn.ScanProgress.value = va;
		}, 1f, _scanInDuration).OnComplete(Finished).SetEase(Ease.InQuad);
	}

	public void ScanInReady(float delayPlay)
	{
		GameObject gameObject = GameObject.Find("Effects");
		if (!(gameObject != null))
		{
			return;
		}
		PostProcessVolume componentInChildren = gameObject.GetComponentInChildren<PostProcessVolume>();
		if (!(componentInChildren != null))
		{
			return;
		}
		_scanIn = componentInChildren.profile.GetSetting<ScanIn>();
		if (!(_scanIn != null))
		{
			return;
		}
		_scanIn.enabled.value = true;
		_scanIn.ScanProgress.value = 0f;
		_scanInDuration = _scanIn.Duration.value;
		MapGridData gridData = MapGridLayout.inst.gridData;
		MapGridItemData cameraGrid = gridData.cameraGrid;
		if (cameraGrid != null)
		{
			string text = cameraGrid.GetEffectParam(GridEffect.CAMERA_POS);
			if (text == string.Empty)
			{
				text = gridData.scanInOffset;
			}
			if (text == "0")
			{
				_scanIn.CenterPosition.value = MapGridLayout.inst.ToWorldPos(MapGridLayout.inst.center);
			}
			else if (string.IsNullOrEmpty(text))
			{
				_scanIn.CenterPosition.value = Vector3.zero;
			}
			else
			{
				_scanIn.CenterPosition.value = WMUtils.StringToVector3(text, ",");
			}
		}
		else
		{
			_scanIn.CenterPosition.value = MapGridLayout.inst.gridData.cameraLookAtGridPos;
		}
		GameCamera.inst.EnableDepth();
		WMTimer.Delay(delayPlay, () =>
		{
			Play();
		});
	}

	private void Finished()
	{
		if (_scanIn != null)
		{
			_scanIn.enabled.value = false;
			_scanIn.ScanProgress.value = 0f;
		}
	}

	public void DisplayAnim()
	{
		MapData mapData = MapCtrl.inst.mapData;
		BattleTittleShowCtrl battleTittleShowCtrl = BattleTittleShowCtrl.Show(BaseBattleScene.inst.transform, mapData);
		float totalTime = battleTittleShowCtrl.GetTotalTime();
		ScanInReady(totalTime);
		WMTimer.Delay(2f + totalTime, () =>
		{
			if (FormationCtrl.inst != null && mapData.battleMode != BattleMode.AddUnit)
			{
				SelectGridManager.inst.ShowFormationGrids(FormationCtrl.inst.formationGrids);
			}
			WMTimer.Delay(0.5f, () =>
			{
				if (BaseBattleScene.inst != null)
				{
					new UnitDisplayAnimCtrl().Show(() =>
					{
						DestroySelf();
					});
				}
				else
				{
					DestroySelf();
				}
			});
		});
	}

	public void DestroySelf()
	{
		HotBehaviour.Destroy(hotRef);
	}
}
