using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SpecificMaterialNetTask : NetWorkTaskBase<SpecificMaterialNetTask>
{
	private readonly int m_charId;

	private readonly int m_exclusiveMaterialId;

	public List<BagItem> TargetItems { get; private set; }

	public SpecificMaterialNetTask(int p1, int p2)
	{
		m_charId = p1;
		m_exclusiveMaterialId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCharacterExclusiveMaterialExchangeReq(m_charId, m_exclusiveMaterialId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCharacterExclusiveMaterialExchangeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCharacterExclusiveMaterialExchangeAck -= OnAck;
	}

	private void OnAck(int p1, int p2, int p3, int p4)
	{
		Result = p1;
		if (p4 > 0)
		{
			CharacterExclusiveMaterialRecycleInfo characterExclusiveMaterialRecycleInfo = ConfigDataLoader.Instance.GetCharacterExclusiveMaterialRecycleInfo(p3);
			if (characterExclusiveMaterialRecycleInfo != null)
			{
				TargetItems = new List<BagItem>
				{
					new BagItem(ItemType.ItemType_Material, characterExclusiveMaterialRecycleInfo.RecycleItemId, p4)
				};
			}
		}
		OnTransactionComplete();
	}
}
