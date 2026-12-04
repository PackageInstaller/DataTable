namespace CustomGamePlay;

public enum GameRecordType
{
	SendedNetPackage = 1,
	ReceivedNetPackage = 2,
	ConnectionChange = 3,
	NetworkCommand = 4,
	DsaMsg = 5,
	RandomSeed = 6,
	Max = 128
}
