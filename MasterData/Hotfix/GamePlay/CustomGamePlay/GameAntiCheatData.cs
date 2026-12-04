namespace CustomGamePlay;

public struct GameAntiCheatData<T> where T : struct
{
	public uint Frame;

	public uint PlayerID;

	public T cheatData;
}
