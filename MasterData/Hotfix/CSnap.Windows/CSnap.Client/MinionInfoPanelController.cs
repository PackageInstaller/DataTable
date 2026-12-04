using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Model;

namespace CSnap.Client;

public class MinionInfoPanelController : DerivativeInfoPanelControllerBase<ModelMinion>
{
	private MonoMinionInfoPanelController monoData;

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
			MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent>();
			if (component != null)
			{
				UIUtils.SetImageAsync(component.InstanceInfo.MinionIcon, monoData.imgIcon);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMinionInfoPanelController>();
		}
		sliderShadow = monoData.imgHPARShadow.GetComponent<UICircleBarController>();
		sliderHpTrue = monoData.imgHpSlider.GetComponent<UICircleBarController>();
		sliderArmorTrue = monoData.imgARSlider.GetComponent<UICircleBarController>();
	}

	protected override void AddListeners()
	{
		Signals.Get<OnFocusMinionChange>().AddListener(OnFocusChange);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<OnFocusMinionChange>().RemoveListener(OnFocusChange);
	}
}
