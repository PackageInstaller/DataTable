using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.PlayerModule;

internal sealed class PositionController
{
	internal PositionLedgerComponent Ledger { get; private set; }

	internal PositionCalibrationComponent Calibration { get; private set; }

	internal MyPlayerPositionComponent MyPlayer { get; private set; }

	internal OtherPlayerPositionComponent OtherPlayer { get; private set; }

	internal PositionTransferComponent Transfer { get; private set; }

	internal void OnCreate()
	{
		PlayerManager playerMgr = AzurWorld.playerMgr;
		Ledger = new PositionLedgerComponent();
		Calibration = new PositionCalibrationComponent(playerMgr, Ledger);
		MyPlayer = new MyPlayerPositionComponent(playerMgr, Ledger);
		OtherPlayer = new OtherPlayerPositionComponent(playerMgr);
		Transfer = new PositionTransferComponent(playerMgr, Ledger);
		Calibration.OnCreate();
		MyPlayer.OnCreate();
		OtherPlayer.OnCreate();
		Transfer.OnCreate();
	}

	internal void OnDestroy()
	{
		Transfer?.OnDestroy();
		OtherPlayer?.OnDestroy();
		MyPlayer?.OnDestroy();
		Calibration?.OnDestroy();
		Ledger?.Clear();
		Transfer = null;
		OtherPlayer = null;
		MyPlayer = null;
		Calibration = null;
		Ledger = null;
	}

	internal void OnUpdate(float deltaTime)
	{
		MyPlayer?.OnUpdate(deltaTime);
	}
}
