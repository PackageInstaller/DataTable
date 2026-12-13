using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SpecificMaterialNetTask : NetWorkTaskBase<SpecificMaterialNetTask>
{
	private readonly int m_charId;

	private readonly int m_exclusiveMaterialId;

	public List<BagItem> TargetItems { get; private set; }

	public SpecificMaterialNetTask(int _1, int _1)
	{
		m_charId = _1;
		m_exclusiveMaterialId = _1;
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

	private void OnAck(int _1, int _1, int _1, int _1)
	{
		Result = _1;
		if (_1 > 0)
		{
			CharacterExclusiveMaterialRecycleInfo characterExclusiveMaterialRecycleInfo = ConfigDataLoader.Instance.GetCharacterExclusiveMaterialRecycleInfo(_1);
			if (characterExclusiveMaterialRecycleInfo != null)
			{
				TargetItems = new List<BagItem>
				{
					new BagItem(ItemType.ItemType_Material, characterExclusiveMaterialRecycleInfo.RecycleItemId, _1)
				};
			}
		}
		OnTransactionComplete();
	}
}
