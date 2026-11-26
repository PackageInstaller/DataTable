using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgLeftMiddleReward : FlymsgModule
{
	private const string txt_name = "txt_name";

	private const string txt_desc = "txt_desc";

	private const string txt_count = "txt_count";

	private const string img_icon = "img_icon";

	private const string img_type = "img_type";

	private const string img_quality = "img_quality";

	private const string list_star = "list_star";

	private const string list_equipGoldstar = "list_equipGoldstar";

	private const string go_listStar = "go_listStar";

	private const string go_equipGoldstar = "go_equipGoldstar";

	private const string go_reddot = "go_reddot";

	private const string go_gold = "go_gold";

	private const string go_purple = "go_purple";

	private LuaTable item;

	private Protocal.Cs.CommonItem m_commonItem;

	private LList listStar;

	private LList listEquipGoldStar;

	private Animation animRoot;

	private int m_inAnimTimerId;

	private int m_outAnimTimerId;

	private string[] TYPE_ICON = new string[6] { "UI/Icon/ResType/tex_sidebar_btn_suipian.png", "UI/Atlas/Accessory/tex_sidebar_btn_wuqi.png", "UI/Atlas/Accessory/tex_sidebar_btn_yifu.png", "UI/Atlas/Accessory/tex_sidebar_btn_kuzi.png", "UI/Atlas/Accessory/tex_sidebar_btn_erhuan.png", "UI/Atlas/Accessory/tex_sidebar_btn_jiezhi.png" };

	private Color[] ColorConfig = new Color[5]
	{
		LuaUtility.ParseHtmlStringColor("#ffffff"),
		LuaUtility.ParseHtmlStringColor("#31c87c"),
		LuaUtility.ParseHtmlStringColor("#47b3ff"),
		LuaUtility.ParseHtmlStringColor("#c0a1ff"),
		LuaUtility.ParseHtmlStringColor("#ffd65b")
	};

	public override void Created()
	{
		base.Created();
		listStar = bind.Get<LList>("list_star");
		listEquipGoldStar = bind.Get<LList>("list_equipGoldstar");
		animRoot = bind.GetComponent<Animation>("animRoot");
	}

	public override void OnClose()
	{
		_StopInAnimTimer();
		_StopOutAnimTimer();
		base.OnClose();
	}

	protected override void SetData(object data)
	{
		m_commonItem = data as Protocal.Cs.CommonItem;
		if (m_commonItem == null)
		{
			item = data as LuaTable;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (item == null && m_commonItem == null)
		{
			CloseFlymsg();
			return;
		}
		int guid = ((m_commonItem != null) ? ((int)m_commonItem.guid) : item.Get<int>("guid"));
		int num = ((m_commonItem != null) ? ((int)m_commonItem.itemid) : item.Get<int>("itemid"));
		int num2 = ((m_commonItem != null) ? ((int)m_commonItem.itemtype) : item.Get<int>("itemtype"));
		uint num3 = ((m_commonItem != null) ? m_commonItem.itemnum : (item.ContainsKey("itemnum") ? item.Get<uint>("itemnum") : 0));
		uint num4 = ((m_commonItem != null) ? m_commonItem.moreItemnum : (item.ContainsKey("more_itemnum") ? item.Get<uint>("more_itemnum") : 0u));
		uint num5 = num3 + num4;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(num2, num);
		if (itemConfig == null)
		{
			CloseFlymsg();
			return;
		}
		bool flag = false;
		string text = itemConfig.icon;
		int quality = itemConfig.quality;
		switch (quality)
		{
		case 4:
			AudioManager.Play("Play_SFX_System_HUD_General_Item_Obtain_L_SSR");
			bind.SetBool("go_gold", val: true);
			bind.SetBool("go_purple", val: false);
			break;
		case 3:
			AudioManager.Play("Play_SFX_System_HUD_General_Item_Obtain_L_SR");
			bind.SetBool("go_purple", val: true);
			bind.SetBool("go_gold", val: false);
			break;
		default:
			AudioManager.Play("Play_SFX_System_HUD_General_Item_Obtain_L_Normal");
			bind.SetBool("go_gold", val: false);
			bind.SetBool("go_purple", val: false);
			break;
		}
		if (num2 == 15)
		{
			int type = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(num).type;
			bind.SetString("img_type", TYPE_ICON[Math.Clamp(type, 0, TYPE_ICON.Length - 1)]);
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(guid);
			if (accessory != null)
			{
				flag = accessory.quality == 5;
				if (flag && text.EndsWith(".png"))
				{
					text = text.Substring(0, text.Length - 4) + "_G.png";
				}
			}
		}
		else
		{
			bind.SetString("img_type", TYPE_ICON[0]);
		}
		if (flag)
		{
			bind.SetBool("go_listStar", val: true);
			bind.SetBool("go_equipGoldstar", val: false);
			listStar.totalCount = quality;
			listStar.ReloadData();
		}
		else
		{
			bind.SetBool("go_listStar", val: false);
			bind.SetBool("go_equipGoldstar", val: true);
			listEquipGoldStar.totalCount = quality;
			listEquipGoldStar.ReloadData();
		}
		Color color = ((quality <= ColorConfig.Length) ? ColorConfig[quality] : ColorConfig[0]);
		color.a = ((quality == 0) ? 0.6f : 1f);
		bind.Get<LImage>("img_type").color = color;
		bind.Get<LTextMeshProUGUI>("txt_name").color = color;
		bind.Get<LTextMeshProUGUI>("txt_count").color = color;
		bind.GetComponent<LImage>("imgSplitLine").color = color;
		bind.GetComponent<LImage>("imgLine").color = color;
		int num6 = ((num2 == 20) ? ((int)GetHeldTaskItemCount((uint)num)) : AzurWorld.BagMgr.getItemNumByItemId(num));
		bind.SetBool("go_reddot", num6 == num5);
		bind.SetString("txt_name", itemConfig.name);
		bind.SetString("img_quality", $"UI/Icon/RarityIcon/tex_icon_raritydrop_big_{quality}.png");
		bind.SetString("img_icon", text);
		bind.SetString("txt_desc", itemConfig.desc);
		bind.SetString("txt_count", "x" + num5);
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("nameLayout"));
		animRoot.Play("ani_LeftMiddleReward_in");
		_StopInAnimTimer();
		m_inAnimTimerId = TimerMgr.instance.Once(OnTimerAnimOut, 3f);
	}

	private void OnTimerAnimOut(float t)
	{
		animRoot.Play("ani_LeftMiddleReward_out");
		_StopOutAnimTimer();
		m_outAnimTimerId = TimerMgr.instance.Once(OnTimerClose, 0.16f);
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}

	private static uint GetHeldTaskItemCount(uint itemId)
	{
		List<TaskItem> taskItems = AzurWorld.TaskMgr.GetTaskItems();
		for (int i = 0; i < taskItems.Count; i++)
		{
			if (taskItems.get_Item(i).itemId == (int)itemId)
			{
				return (uint)taskItems.get_Item(i).itemNum;
			}
		}
		return 0u;
	}

	private void _StopInAnimTimer()
	{
		if (m_inAnimTimerId > 0)
		{
			TimerMgr.instance.Stop(m_inAnimTimerId);
			m_inAnimTimerId = 0;
		}
	}

	private void _StopOutAnimTimer()
	{
		if (m_outAnimTimerId > 0)
		{
			TimerMgr.instance.Stop(m_outAnimTimerId);
			m_outAnimTimerId = 0;
		}
	}
}
