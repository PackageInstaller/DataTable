namespace Lens.Gameplay.Scenario;

public enum EStateType : byte
{
	None = 0,
	StateTrainReady = 2,
	StateTraining = 3,
	StateTravelReady = 4,
	StateStoryBond = 6,
	StateRaisingMainTrain = 10,
	StateRaisingMainTrial = 11,
	StateResting = 12,
	StateDayChange = 13,
	StateEndingSelect = 15,
	StateMain = 16,
	Headpat = 17,
	StateFighting = 20,
	StateFightLoading = 21,
	StateDungeonSettlement = 31,
	StateGamePlaySettlement = 32
}
