using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class BattleUIAgent : AzurQualityBase
{
	private QualityItemBool DamageText = new QualityItemBool();

	public QualityItemInt EffectScoreCountLimit = new QualityItemInt();

	public override void ConfigureDefaults(QualityAgent agent)
	{
		RefreshData();
	}

	public void RefreshData()
	{
		DamageText.Value = !ACF.HasFlag(Macro.OPEN_BloackBattleUIMask, 2);
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterInt(EffectScoreCountLimit, 0, 9999, "EffectScoreCountLimit", (QualityItemInt x) =>
		{
			EffectScoreCountLimit.Value = x.Value;
			EffectManager.SetEffectCostLimit(x.Value);
		});
		agent.RegisterToggle(DamageText, "DamageText", (QualityItemBool x) =>
		{
			OnBloackBattleUIValueChanged(Macro.EBattleUISlot.DamageText, x);
		});
	}

	public override void SyncAgent(QualityAgent agent)
	{
		RefreshData();
	}

	private void OnBloackBattleUIValueChanged(Macro.EBattleUISlot slot, bool open)
	{
		if (ACF.HasFlag(Macro.OPEN_BloackBattleUIMask, 1 << (int)slot) != !open)
		{
			if (open)
			{
				Macro.OPEN_BloackBattleUIMask = ACF.ClearFlag(Macro.OPEN_BloackBattleUIMask, 1 << (int)slot);
			}
			else
			{
				Macro.OPEN_BloackBattleUIMask = ACF.SetFlag(Macro.OPEN_BloackBattleUIMask, 1 << (int)slot);
			}
		}
	}
}
