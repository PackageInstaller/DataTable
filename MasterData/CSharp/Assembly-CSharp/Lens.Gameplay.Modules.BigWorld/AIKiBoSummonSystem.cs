using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld;

public class AIKiBoSummonSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AIKiBoSummonSystem";

	public bool isUpdateFrameAble { get; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		EventAdapter<EKiboDuelStoreEvent>.instance.RegisterEvent(EKiboDuelStoreEvent.refreshNpcCost, OnNpcCostRefresh);
		EventAdapter<EKiboDuelStoreEvent>.instance.RegisterEvent(EKiboDuelStoreEvent.refreshNpcKiBoCard, OnNpcKiBoCardRefresh);
	}

	private void OnNpcKiBoCardRefresh(EKiboDuelStoreEvent id, VarList args)
	{
		KiBoAIFriendData data = m_entity.GetEntity<KiBoAIFriendEntity>().data;
		ulong num = args.GetUlong(0);
		if (data.UUID == num)
		{
			data.kiBoAICardProperty.RefreshKiBoInfo();
		}
	}

	private void OnNpcCostRefresh(EKiboDuelStoreEvent id, VarList args)
	{
		KiBoAIFriendData data = m_entity.GetEntity<KiBoAIFriendEntity>().data;
		NpcNestCost npcNestCostInfo = StoreManager.GetStore<KiBoDuelStore>().GetNpcNestCostInfo(data.UUID);
		data.aliveProperty.SetCost(npcNestCostInfo.costValue);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public void OnReset()
	{
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.refreshNpcCost, OnNpcCostRefresh);
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.refreshNpcKiBoCard, OnNpcKiBoCardRefresh);
	}
}
