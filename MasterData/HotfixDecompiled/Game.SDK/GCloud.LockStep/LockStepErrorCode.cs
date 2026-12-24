namespace GCloud.LockStep
{
	public enum LockStepErrorCode
	{
		Success = 0,
		ConnectFailed = 1,
		NetowrkException = 2,
		Timeout = 3,
		Unknown = 4,
		SessionStop = 5,
		ServerFull = 6,
		StayInQueue = 7,
		RoomNotFound = 8,
		UserNotFound = 9,
		AuthFailed = 10,
		LogoutNotFinished = 11,
		Uninitialized = 12,
		LastLoginNotFinished = 13,
		AlreadyLogged = 14,
		BusinessError = 100
	}
}
