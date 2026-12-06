using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_GachaHistory : MonoBehaviour
{
	public UILabel label_time;

	public UIGrid grid_star;

	public Transform[] trans_starList = new Transform[5];

	public UILabel label_Name;

	public void SetHistoryInfo(GachaHistory data)
	{
		Color color = Color.white;
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(data.cItemId);
		if (data2 != null)
		{
			color = CommonColor.GetRarity(data2.rare);
			for (int i = 0; i < trans_starList.Length; i++)
			{
				GLMisc.SetActive(trans_starList[i], data2.rare > i);
			}
			grid_star.Reposition();
			GLMisc.SetText(label_Name, data2.name, color);
		}
		GLMisc.SetText(label_time, GLMisc.GetTimeDateType1(data.created_at), color);
	}
}
