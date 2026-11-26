namespace Azur.Gameplay.PlayerModule;

public static class PositionReadMask
{
	public const EPosLedgerSource TransferApply = EPosLedgerSource.ClientPostTransfer;

	public const EPosLedgerSource MainControlSwitch = EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling;

	public const EPosLedgerSource Birth = EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth;

	public const EPosLedgerSource LiveMap = EPosLedgerSource.LiveControlling;

	public const EPosLedgerSource EntityCreate = EPosLedgerSource.ServerSync | EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth | EPosLedgerSource.LiveControlling;

	public const EPosLedgerSource PhotoEnter = EPosLedgerSource.Photo | EPosLedgerSource.LiveControlling;

	public const EPosLedgerSource MountContext = EPosLedgerSource.SwitchControl | EPosLedgerSource.Mount | EPosLedgerSource.LiveControlling;
}
