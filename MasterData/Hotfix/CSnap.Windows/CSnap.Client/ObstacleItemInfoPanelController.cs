using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Model;

namespace CSnap.Client;

public class ObstacleItemInfoPanelController : DerivativeInfoPanelControllerBase<ModelObstacleItem>
{
	private MonoObstacleItemInfoPanelController monoData;

	protected override void OnOpenChild()
	{
	}

	protected override void OnCloseChild()
	{
	}

	protected override void SetIcon()
	{
		if (cachedFocuseEntityId == 0)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity entity = world.GetEntity(cachedFocuseEntityId);
		if (entity != null)
		{
			ObstacleItemInfoComponent component = entity.GetComponent<ObstacleItemInfoComponent>();
			if (component != null)
			{
				UIUtils.SetImageAsync(component.obstacleItemConfig.Icon, monoData.imgIcon);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoObstacleItemInfoPanelController>();
		}
		sliderShadow = monoData.imgHPARShadow.GetComponent<UICircleBarController>();
		sliderHpTrue = monoData.imgHpSlider.GetComponent<UICircleBarController>();
		sliderArmorTrue = monoData.imgARSlider.GetComponent<UICircleBarController>();
	}

	protected override void AddListeners()
	{
		Signals.Get<OnFocusObstacleItemChange>().AddListener(OnFocusChange);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<OnFocusObstacleItemChange>().RemoveListener(OnFocusChange);
	}
}
