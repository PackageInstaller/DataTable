namespace CustomGamePlay;

public enum EventCmdType : ushort
{
	None = 0,
	TakeDamage = 1,
	RespawnNotify = 2,
	KillNotify = 3,
	SliderIconCreate = 4,
	CreateLaser = 5,
	SkillNotify = 6,
	CreateBullet = 7,
	CreateBuffNotify = 8,
	RemoveBuffNotify = 9,
	BackPackChangeNotify = 10,
	EnergyBarTriggerNotify = 11,
	SafeAreaTagNotify = 12,
	ChangeGamePlayTagNotify = 13,
	ChangePropertyNotify = 14,
	ItemBagNotifyMsg = 15,
	CreateEffectNotify = 16,
	RoleRescueNotify = 17,
	PlayerRespawnByHelpNotify = 18,
	AbilityInfoNotify = 19,
	POIChange = 20,
	Singleton_EventStart = 500,
	SingletonPOISwitchNotify = 501,
	RPC_BattleEventStart = 1000,
	RPC_FlowEventStart = 2000,
	RPC_AINotifyEventStart = 3000,
	RPC_UINotifyEventStart = 4000,
	Max = ushort.MaxValue
}
