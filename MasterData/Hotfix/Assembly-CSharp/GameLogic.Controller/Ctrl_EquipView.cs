using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_EquipView : UIController<EquipViewModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		if (Model.ShowEquip != null)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(Model.ShowEquip.cItemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipView_RefreshCoreCard>()?.Invoke(data);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipView_RefreshCoreCard>()?.Invoke(null);
		}
	}
}
