using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_RogueCollect : MonoBehaviour
{
	public UITexture texture_Icon;

	public UILabel label_name;

	public UILabel label_desc;

	public Transform trans_limit;

	public UILabel label_limit;

	public void RefreshData(GameData_RoguePlugin plugin)
	{
		if (plugin != null)
		{
			GLMisc.SetUITexture(texture_Icon, GLMisc.LoadUITexture(plugin.Icon, "Rogue/plugin"));
			GLMisc.SetText(label_name, plugin.Name);
			GLMisc.SetText(label_desc, plugin.Desc);
		}
	}

	public void RefreshData(GameData_RogueSupply supply, int limit)
	{
		if (supply != null)
		{
			GLMisc.SetUITexture(texture_Icon, GLMisc.LoadUITexture(supply.Icon, "Rogue/supply"));
			GLMisc.SetText(label_name, supply.Name);
			GLMisc.SetText(label_desc, supply.Desc);
			if (limit > 0)
			{
				GLMisc.SetText(label_limit, GLMisc.StringText("UI_RogueCollect5", limit.ToString()));
			}
			else
			{
				GLMisc.SetActive(trans_limit, in_enable: false);
			}
		}
	}
}
