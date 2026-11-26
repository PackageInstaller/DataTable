using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public class BuffManager : BasePlay<EPlayerEvent>
{
	private BuffStore m_BuffStore => StoreManager.GetStore<BuffStore>();

	protected override void OnCreate()
	{
		base.OnCreate();
		RegisterNetListener();
	}

	public Dictionary<uint, WordBuffInfo> GetBuffDatas()
	{
		return m_BuffStore.GetBuffs();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}

	private void RegisterNetListener()
	{
		ListenNetMsg(CSProtoIDType.CSProtoWorldBuffSync, OnSocket_9131);
	}

	private void OnSocket_9131(int protoId, object netInfo)
	{
		if (netInfo is CSWordBuffSync info)
		{
			m_BuffStore.SyncWorldBuff(info);
		}
	}
}
