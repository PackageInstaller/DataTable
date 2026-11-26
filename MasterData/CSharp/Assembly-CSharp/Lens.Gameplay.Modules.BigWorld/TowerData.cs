using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class TowerData : AliveData
{
	public TDPet config { get; private set; }

	public void SetConfig(TDPet config)
	{
		this.config = config;
		if (config.element != null)
		{
			for (int i = 0; i < config.element.Count; i++)
			{
				elementProperty.SetElementType(config.element.get_Item(i));
			}
		}
	}

	public override void Init(int entityId)
	{
		SetIsLocalLogic(Macro.IsKiboDuelSimulator);
		base.Init(entityId);
	}

	public override void OnReset()
	{
		config = default;
		base.OnReset();
	}
}
