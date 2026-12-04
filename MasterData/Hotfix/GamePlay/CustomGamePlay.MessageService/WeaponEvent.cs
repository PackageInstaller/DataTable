namespace CustomGamePlay.MessageService;

public enum WeaponEvent
{
	WeaponTakeOut = 4000,
	WeaponFireOneShot = 4001,
	WeaponEndFireState = 4002,
	WeaponFireOneShotBulletDir = 4003,
	WeaponUpperAdditiveStateChanged = 4010,
	WeaponEnterChargeState1P = 4011,
	WeaponExitChargeState1P = 4012,
	CurrentRoleWeaponChanged_Client = 4020,
	WeaponEventMax = 4999
}
