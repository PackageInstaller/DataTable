using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Compenent_AdvanceRewardItem : MonoBehaviour
{
	public Transform trans_icon;

	public UILabel label_name;

	public UILabel label_number;

	public void RefreshData(VecInt2 vec2)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(vec2.x);
		if (data != null)
		{
			GLMisc.SetText(label_name, data.name);
			GLMisc.SetText(label_number, "x" + vec2.y);
			GLMisc.ReleaseChildItems(trans_icon);
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_icon);
			uIComponent.RefreshData(data, 0, () =>
			{
				CommonUI.ShowCommonItemTips(data);
			});
			uIComponent.ResetTransfrom();
		}
	}
}
