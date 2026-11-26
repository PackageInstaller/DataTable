namespace AzurEngine.Streaming.HLOD.Runtime;

internal enum BrgHlod0State : byte
{
	None,
	BrgToHlod0Waiting,
	Hlod0Active,
	Hlod0ToBrgWaiting
}
