using CSnap.UIFramework;

namespace CSnap.Client;

public class BattleSkillTipsPa15PanelController : APanelController
{
	private MonoBattleSkillTipsPa15PanelController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleSkillTipsPa15PanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
