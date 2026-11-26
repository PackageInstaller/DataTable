using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers.DungeonEntrust;

namespace Lens.Gameplay.UI;

public class PageDungeonEntrustEntranceParam : UIOptions
{
	public bool chekcGuid;

	public EntrustTaskNewStore.TrainTaskType SelectType;

	public uint TaskId;

	public EDungeonEntrustEntranceType EntrustType;

	public int selectId = -1;

	public UIOptions jumpOptions;

	public bool openAccessoryBagAfterRestore;

	private int m_selectTab = -1;

	public int selectTab
	{
		get
		{
			if (m_selectTab < 0)
			{
				TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(selectId);
				if (data != null)
				{
					m_selectTab = data.groupId;
				}
			}
			return m_selectTab;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		chekcGuid = false;
		SelectType = EntrustTaskNewStore.TrainTaskType.none;
		TaskId = 0u;
		openAccessoryBagAfterRestore = false;
	}
}
