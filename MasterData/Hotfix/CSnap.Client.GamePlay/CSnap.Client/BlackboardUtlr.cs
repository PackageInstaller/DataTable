using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CSnap.Client;

public class BlackboardUtlr
{
	public const string MessageServiceStr = "MessageService";

	public static void LoadBBValue()
	{
	}

	public static void Flow_AddListenerCB(World mWorld, uint eventID, Callback handler)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").AddListenerCB(eventID, handler);
	}

	public static void Flow_AddListenerCB<T>(World mWorld, uint eventID, Callback<T> handler)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").AddListenerCB(eventID, handler);
	}

	public static void Flow_AddListenerCB<T, U>(World mWorld, uint eventID, Callback<T, U> handler)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").AddListenerCB(eventID, handler);
	}

	public static void Flow_AddListenerCB<T, U, V>(World mWorld, uint eventID, Callback<T, U, V> handler)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").AddListenerCB(eventID, handler);
	}

	public static void Flow_RemoveListenerCB<T>(World mWorld, uint eventID, Callback<T> handler)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").RemoveListenerCB(eventID, handler);
	}

	public static void Flow_RemoveListenerCB<T, U>(World mWorld, uint eventID, Callback<T, U> handler)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").RemoveListenerCB(eventID, handler);
	}

	public static void Flow_RemoveListenerCB<T, U, V>(World mWorld, uint eventID, Callback<T, U, V> handler)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").RemoveListenerCB(eventID, handler);
	}

	public static void Flow_DoBroadCast(World mWorld, uint eventID)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").DoBroadCast(eventID);
	}

	public static void Flow_DoBroadCast<T>(World mWorld, uint eventID, T arg1, bool async = false)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").DoBroadCast(eventID, arg1);
	}

	public static void Flow_DoBroadCast<T, U>(World mWorld, uint eventID, T arg1, U arg2, bool async = false)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").DoBroadCast(eventID, arg1, arg2);
	}

	public static void Flow_DoBroadCast<T, U, V>(World mWorld, uint eventID, T arg1, U arg2, V arg3, bool async = false)
	{
		mWorld?.GetService<IMessageSystem>("MessageService").DoBroadCast(eventID, arg1, arg2, arg3);
	}
}
