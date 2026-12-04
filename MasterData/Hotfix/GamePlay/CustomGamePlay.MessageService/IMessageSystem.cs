using System.Reflection;
using CSnap.Core;

namespace CustomGamePlay.MessageService;

[Obfuscation]
public interface IMessageSystem : IService
{
	void AddListenerCB(uint eventID, Callback handler);

	void AddListenerCB<T>(uint eventID, Callback<T> handler);

	void AddListenerCB<T, U>(uint eventID, Callback<T, U> handler);

	void AddListenerCB<T, U, V>(uint eventID, Callback<T, U, V> handler);

	void AddListenerCB<T, U, V, W>(uint eventID, Callback<T, U, V, W> handler);

	void RemoveListenerCB(uint eventID, Callback handler);

	void RemoveListenerCB<T>(uint eventID, Callback<T> handler);

	void RemoveListenerCB<T, U>(uint eventID, Callback<T, U> handler);

	void RemoveListenerCB<T, U, V>(uint eventID, Callback<T, U, V> handler);

	void RemoveListenerCB<T, U, V, W>(uint eventID, Callback<T, U, V, W> handler);

	void DoBroadCast(uint eventID);

	void DoBroadCast<T>(uint eventID, T arg1, bool async = false);

	void DoBroadCast<T, U>(uint eventID, T arg1, U arg2, bool async = false);

	void DoBroadCast<T, U, V>(uint eventID, T arg1, U arg2, V arg3, bool async = false);

	void DoBroadCast<T, U, V, W>(uint eventID, T arg1, U arg2, V arg3, W arg4, bool async = false);

	void DoBroadCast<T>(uint eventID, uint sourceEntityID, T args1);

	void AddListenerCB<T>(uint eventID, uint targetEntityID, Callback<T> handler);

	void RemoveListenerCB<T>(uint eventID, uint targetEntityID, Callback<T> handler);
}
