#define LOG_WARNING
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class BattlePvpbrawlInteractTimeLeft3DController : UI3dScreenController
{
	public SpriteRenderer midSprite;

	public UICircleBarController CircleBarController;

	private float totalTime;

	private float startTime;

	private bool canStart;

	private Camera _camera;

	private bool _lastFrameVisible = true;

	public override e3dUIScreenId GetType()
	{
		return e3dUIScreenId.InteractRecreateTimeHud;
	}

	private void Update()
	{
		if (!canStart)
		{
			return;
		}
		if (OwnerEntity.GetComponent<RenderSettingComponent, Game>().VisibleState == IVisibleProxy.VisibleState.Visible)
		{
			if (!IsVisible)
			{
				Show();
			}
			float num = (OwnerWorld.CommandFrameTime - startTime) / totalTime;
			CircleBarController.ControlLerp = num;
			if (num >= 1f)
			{
				canStart = false;
			}
			if (_camera != null)
			{
				transform.LookAt(_camera.transform);
			}
		}
		else if (IsVisible)
		{
			Hide();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Interact3DUIDataComponent component = OwnerEntity.GetComponent<Interact3DUIDataComponent, Game>();
		if (component != null)
		{
			if (_camera == null)
			{
				Entity cameraEntity = CameraUtil.GetCameraEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
				_camera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
			}
			totalTime = component.TotalTime;
			startTime = component.StartTime;
			Icon icon = PbConfigManager.GetTables().TBIcon.Get(component.ShowsSceneIcon);
			if (icon == null)
			{
				CSnapLogInstance.Warning($"[BattlePvpbrawlInteractTimeLeft3DController]图片id在Icon表中不存在，IconId:{component.ShowsSceneIcon}");
				return;
			}
			Sprite sprite = AssetFacade4Battle.LoadSprite(icon.SpritePath);
			if (sprite != null)
			{
				midSprite.sprite = sprite;
			}
			else
			{
				CSnapLogInstance.Warning("SpriteRenderer加载资源失败，请检查路径资源是否存在, ResPath:" + icon.SpritePath);
			}
			canStart = true;
		}
		else
		{
			canStart = false;
		}
	}
}
