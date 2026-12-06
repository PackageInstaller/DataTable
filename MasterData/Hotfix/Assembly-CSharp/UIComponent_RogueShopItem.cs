using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_RogueShopItem : MonoBehaviour
{
	[Header("模组")]
	public Transform trans_plugin;

	public Transform trans_pluginLevel;

	public UILabel label_pluginLevel;

	public UILabel label_pluginType;

	[Header("扩展包")]
	public Transform trans_supply;

	public UITexture texture_supplyItemBg;

	[Header("基础信息")]
	public UILabel label_name;

	public UILabel label_desc;

	public UILabel label_cost;

	public UITexture texture_icon;

	public UITexture texture_select;

	public UITexture texture_bg;

	private Action _clickAction;

	private int selectState;

	public void RefreshShopData(GameData_RoguePlugin pluginData, Action action)
	{
		_clickAction = action;
		RefreshSelect(isSelect: false);
		if (pluginData != null)
		{
			selectState = 0;
			GLMisc.SetActive(trans_plugin, in_enable: true);
			GLMisc.SetActive(trans_supply, in_enable: false);
			GLMisc.SetText(label_name, pluginData.Name);
			GLMisc.SetText(label_desc, pluginData.Desc);
			GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture(pluginData.Icon, "Rogue/plugin"));
			GLMisc.SetUITexture(texture_select, GLMisc.LoadUITexture("pluginBg0", "Rogue"));
			GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("pluginBg" + pluginData.Quality, "Rogue"));
			if (pluginData.State != 0)
			{
				GLMisc.SetActive(trans_pluginLevel, in_enable: true);
				GLMisc.SetText(label_pluginLevel, "+" + pluginData.State);
			}
			else
			{
				GLMisc.SetActive(trans_pluginLevel, in_enable: false);
			}
			GLMisc.SetText(label_pluginType, GLMisc.StringText("PluginName" + pluginData.Type));
			RefreshCost(pluginData.Cost.ToString());
		}
	}

	public void RefreshShopData(GameData_RogueSupply supplyData, Action action)
	{
		_clickAction = action;
		RefreshSelect(isSelect: false);
		if (supplyData != null)
		{
			selectState = 0;
			GLMisc.SetActive(trans_plugin, in_enable: false);
			GLMisc.SetActive(trans_supply, in_enable: true);
			GLMisc.SetText(label_name, supplyData.Name);
			GLMisc.SetText(label_desc, supplyData.Desc);
			GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture(supplyData.Icon, "Rogue/supply"));
			GLMisc.SetUITexture(texture_select, GLMisc.LoadUITexture("supplyBg0", "Rogue"));
			GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("supplyBg" + supplyData.Quality, "Rogue"));
			GLMisc.SetUITexture(texture_supplyItemBg, GLMisc.LoadUITexture("supplyItemBg" + supplyData.Quality, "Rogue"));
			RefreshCost(supplyData.Cost.ToString());
		}
	}

	public void RefreshCost(string cost)
	{
		GLMisc.SetText(label_cost, cost.ToString());
	}

	public void RefreshSelect(bool isSelect)
	{
		selectState = ((!isSelect) ? 1 : 2);
		GLMisc.SetActive(texture_select, isSelect);
	}

	public void ResetScale()
	{
		Transform child = GLMisc.GetChild(transform, "Content");
		if (child != null)
		{
			child.localScale = Vector3.one;
		}
	}

	public void CallBack_ClickChoose()
	{
		_clickAction?.Invoke();
	}

	public int GetSelectState()
	{
		return selectState;
	}
}
