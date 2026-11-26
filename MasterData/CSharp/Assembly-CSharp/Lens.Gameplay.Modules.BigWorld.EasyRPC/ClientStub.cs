using Azur.Gameplay.Core;
using Azur.Gameplay.World.Service;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.EasyRPC;

public abstract class ClientStub : IClass
{
	protected SimpleBlackBoard m_PropetyDict = new SimpleBlackBoard();

	public abstract ulong Uuid { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract bool IsMainControl();

	public abstract object GetOwner();

	public virtual void Init(ulong uuid)
	{
		Uuid = uuid;
		RegisterStub();
	}

	public void OnReset()
	{
		AzurWorld.service.entity.WorldCommonInfo.RemoveListener(Uuid, WorldConst.EWorldSyncCommonInfoKey.EasyRpcFunc, OnRemoteCall);
	}

	protected void RegisterStub()
	{
		AzurWorld.service.entity.WorldCommonInfo.AddListener(Uuid, WorldConst.EWorldSyncCommonInfoKey.EasyRpcFunc, OnRemoteCall);
	}

	public void FastCall(EasyRpcFunc func, VarList param)
	{
		if (IsMainControl())
		{
			EasyRpc.MainCall(func, param, Uuid);
		}
	}

	private void OnRemoteCall(WorldConst.EWorldSyncCommonInfoKey key, VarList ed)
	{
		SyncWorldCommonInfoBlock syncWorldCommonInfoBlock = ed.GetObject(0) as SyncWorldCommonInfoBlock;
		if (!IsMainControl() && syncWorldCommonInfoBlock != null)
		{
			EasyRpc.RemoteCall((EasyRpcFunc)syncWorldCommonInfoBlock.IntValue, Uuid);
		}
	}

	public void SetProperty(string propertyName, object propertyValue)
	{
	}

	public void GetProperty(string propertyName, object propertyValue)
	{
	}
}
