using Azur.Gameplay.Rogue;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class RogueRestAction : WorldInteractActionBase
{
	private int m_hpRepairRatio = 2000;

	private int m_riseRepairRatio = 500;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		string[] array = Data.overrideParam.Split(",");
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out m_riseRepairRatio);
			int.TryParse(array[1], out m_hpRepairRatio);
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			RogueUtil.OpenPageRogueInsideRest(m_hpRepairRatio, m_riseRepairRatio);
			if (worldEntity.model != null && worldEntity.model.gameObject.activeSelf)
			{
				worldEntity.model.gameObject.SetActive(value: false);
			}
		}
	}
}
