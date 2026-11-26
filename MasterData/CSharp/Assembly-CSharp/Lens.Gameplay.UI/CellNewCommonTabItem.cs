using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Tea.Utils;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellNewCommonTabItem : UIModule
{
	public int id;

	public bool isLast;

	public string redKey;

	private Dictionary<string, bool> m_redDotDic;

	public LImage img_offIcon;

	public LImage img_onIcon;

	public LTabItem tabId;

	public GameObject active_line;

	public override void Created()
	{
		InitUIBinding();
	}

	public override void OnOpen()
	{
	}

	public override void OnClose()
	{
		DisposeRedDot();
	}

	public void InitCell(CellNewCommonTabItemData cellNewCommonTabItemData)
	{
		id = cellNewCommonTabItemData.id;
		isLast = cellNewCommonTabItemData.isLast;
		redKey = cellNewCommonTabItemData.redKey;
		if (id < 0)
		{
			TDCommonTab data = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(201);
			img_offIcon.LoadSprite(data.icon[0]);
			img_onIcon.LoadSprite(data.icon[0]);
			tabId.id = id;
			active_line.TrySetActive(!isLast);
		}
		else
		{
			TDCommonTab data2 = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(id);
			if (data2.icon.Length != 0)
			{
				img_offIcon.LoadSprite(data2.icon[0]);
				img_onIcon.LoadSprite(data2.icon[0]);
			}
			tabId.id = id;
			active_line.TrySetActive(!isLast);
		}
		if (!string.IsNullOrEmpty(redKey) && uiBinding.BindComponentMap.ContainsKey("transRed"))
		{
			RegisterRedDot(uiBinding.BindComponentMap.Get("transRed").GetComponent<RectTransform>(), redKey);
		}
	}

	public void RegisterRedDot(RectTransform node, string key)
	{
		LuaShitManager.L_ReddotManager.DoAction("registerReddot", node, key);
		if (m_redDotDic == null)
		{
			m_redDotDic = new Dictionary<string, bool>();
		}
		m_redDotDic.set_Item(key, true);
	}

	public new void DisposeRedDot()
	{
		if (m_redDotDic == null)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> item in m_redDotDic)
		{
			string key = item.Key;
			LuaShitManager.L_ReddotManager.DoAction("unregisterReddotByKey", key);
		}
		m_redDotDic.Clear();
	}

	public void InitUIBinding()
	{
		Dictionary<string, UIBinding.BindConfig> label2BindConfigDic = uiBinding.GetLabel2BindConfigDic();
		img_offIcon = label2BindConfigDic.Get("img_offIcon").obj as LImage;
		img_onIcon = label2BindConfigDic.Get("img_onIcon").obj as LImage;
		tabId = label2BindConfigDic.Get("tabId").obj as LTabItem;
		active_line = label2BindConfigDic.Get("active_line").obj as GameObject;
		img_offIcon.LoadSprite("");
		img_onIcon.LoadSprite("");
		tabId.id = -1;
		active_line.TrySetActive(isActive: false);
	}
}
