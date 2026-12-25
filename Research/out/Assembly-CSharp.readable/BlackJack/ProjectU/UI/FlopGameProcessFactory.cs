using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class FlopGameProcessFactory
{
	public static FlopGameAction CreateActionByType(TearlessGateGridType p1)
	{
		FlopGameAction result = null;
		switch (p1)
		{
		case TearlessGateGridType.Dialog:
			result = new FlopGameDialogueAction();
			break;
		case TearlessGateGridType.Battle:
			result = new FlopGameEnterBattleAction();
			break;
		case TearlessGateGridType.Drop:
			result = new FlopGameTreasureBoxAction();
			break;
		case TearlessGateGridType.Destination:
			result = new FlopGameDestionAction();
			break;
		case TearlessGateGridType.Choose:
			result = new FlopGameChooseAction();
			break;
		}
		return result;
	}

	public static FlopGameAction CreateActionByResultType(TearlessGateResultType p1)
	{
		FlopGameAction flopGameAction = null;
		return p1 switch
		{
			TearlessGateResultType.Destination => (FlopGameAction)new FlopGameDestionAction(), 
			TearlessGateResultType.Drop => new FlopGameTreasureBoxAction(), 
			TearlessGateResultType.Dialog => new FlopGameDialogueAction(), 
			TearlessGateResultType.Choose => new FlopGameChooseAction(), 
			TearlessGateResultType.Cost => new FlopGameCostAction(), 
			TearlessGateResultType.PerfectExploration => new FlopGamePerfectRevealAction(), 
			TearlessGateResultType.Damage => new FlopGameDamageAction(), 
			TearlessGateResultType.RevealGrid => new FlopRevealGridEventAction(), 
			TearlessGateResultType.Battle => new FlopGameBattleResultAction(), 
			TearlessGateResultType.Heal => new FlopGameHealAction(), 
			TearlessGateResultType.ChangeFatigue => new FlopGameFatigueCostAction(), 
			TearlessGateResultType.ChangeFabaoEnergy => new FlopGameChgFaBaoEnergyAction(), 
			TearlessGateResultType.ChangeItemRarity => new FlopGameChgItemRarityAction(), 
			_ => new FlopGameCommonAction(), 
		};
	}

	public static FlopGameDialogueAfterAction CreateDialogueAfterAction()
	{
		return new FlopGameDialogueAfterAction();
	}

	public static FlopGameFaBaoCutInAction CreateFaBaoCutInAction()
	{
		return new FlopGameFaBaoCutInAction();
	}
}
