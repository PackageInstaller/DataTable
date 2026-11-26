using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAccessoryInfoTipLarge")]
public class PageAccessoryInfoTipLarge : Page
{
	protected const string TXT_NAME = "txt_name";

	protected const string LIST_MAIN_ATT = "list_main_att";

	protected const string LIST_SUB_ATT = "list_sub_att";

	protected const string MODULE_ACCESSORY_SUIT = "module_accessory_suit";

	protected const string TXT_SUIT_DESCRIBE = "txt_suit_describe";

	protected const string LIST_ACCESS = "list_access";

	protected const string TXT_NUM = "txt_num";

	protected const string ON_CLICK_CLOSE = "on_click_close";

	protected const string IMG_QUALITY = "img_quality";

	protected const string IMG_ICON = "img_icon";

	protected const string LIST_ACCESSORY_STAR = "list_accessory_star";

	protected const string ON_CLICK_BG = "on_click_bg";

	protected const string CELL_ACCESSORY_PROFESSION = "cell_accessory_profession";

	protected const string SCROLLVIEW_CONTENT = "scrollview_content";

	protected const string IMG_QUALITYBG = "img_qualityBg";

	protected const string TXT_QUALITYNAME = "txt_qualityName";

	protected const string GO_QUALITYNODE = "go_qualityNode";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LListBinderModuleWrap<CellMainAtt> m_listMainAtt;

	protected LListBinderModuleWrap<CellAccessorySubAtt> m_listSubAtt;

	protected UIBindingBinderWrap<ModuleAccessorySuit> m_moduleAccessorySuit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSuitDescribe;

	protected LListBinderModuleWrap<CellItemAccess> m_listAccess;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LImageBinderWrap<string> m_imgQuality;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LListBinderModuleWrap<cellStarContainer> m_listAccessoryStar;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected UIBindingBinderWrap<CellAccessoryProfession> m_cellAccessoryProfession;

	protected LScrollViewBinderWrapFloat m_scrollviewContent;

	protected LImageBinderWrap<string> m_qualityBg;

	protected LTextMeshProUGUIBinderWrap<string> m_qualityName;

	protected GameObjectBinderWrapBool m_goQualityNode;

	private List<string> m_listQualityPath = new List<string> { "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_gary01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_green01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_blue01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_purple01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_gold01.png" };

	private PageAccessoryInfoTipLargeParams m_param;

	private int m_itemType = 15;

	private readonly List<CellMainAttParams> m_mainDataList = new List<CellMainAttParams>();

	private readonly List<CellAccessorySubAttParams> m_subDataList = new List<CellAccessorySubAttParams>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listMainAtt = new LListBinderModuleWrap<CellMainAtt>("list_main_att", bind, this);
		m_listSubAtt = new LListBinderModuleWrap<CellAccessorySubAtt>("list_sub_att", bind, this);
		m_moduleAccessorySuit = new UIBindingBinderWrap<ModuleAccessorySuit>("module_accessory_suit", bind, this);
		m_txtSuitDescribe = new LTextMeshProUGUIBinderWrap<string>("txt_suit_describe", bind);
		m_listAccess = new LListBinderModuleWrap<CellItemAccess>("list_access", bind, this);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("on_click_close", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_listAccessoryStar = new LListBinderModuleWrap<cellStarContainer>("list_accessory_star", bind, this);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("on_click_bg", bind);
		m_cellAccessoryProfession = new UIBindingBinderWrap<CellAccessoryProfession>("cell_accessory_profession", bind, this);
		m_scrollviewContent = new LScrollViewBinderWrapFloat("scrollview_content", bind);
		m_qualityBg = new LImageBinderWrap<string>("img_qualityBg", bind);
		m_qualityName = new LTextMeshProUGUIBinderWrap<string>("txt_qualityName", bind);
		m_goQualityNode = new GameObjectBinderWrapBool("go_qualityNode", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listMainAtt.Dispose();
		m_listSubAtt.Dispose();
		m_moduleAccessorySuit.Dispose();
		m_listAccess.Dispose();
		m_listAccessoryStar.Dispose();
		m_cellAccessoryProfession.Dispose();
	}

	public override void Created()
	{
		m_onClickClose.Add = _OnClickClose;
		m_onClickBg.Add = _OnClickClose;
		m_listAccess.SetOnAddAction(_OnListAccessAdd);
		m_listAccessoryStar.SetOnAddAction(_OnListAccessStarAdd);
		m_listMainAtt.SetOnAddAction(_OnListMainAttAdd);
		m_listSubAtt.SetOnAddAction(_OnListSubAttAdd);
		if (options is PageAccessoryInfoTipLargeParams param)
		{
			m_param = param;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			if (m_param == null)
			{
				m_param = new PageAccessoryInfoTipLargeParams();
			}
			m_param.guid = luaUIOptions.Get<int>("guid");
			m_param.itemId = luaUIOptions.Get<int>("itemId");
			m_param.scrollToAccess = luaUIOptions.Get<bool>("scrollToAccess");
			m_param.isBlockJump = luaUIOptions.Get<bool>("isBlockJump");
		}
		_RefreshPage();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_param.scrollToAccess)
		{
			m_scrollviewContent.Value = 1f;
			ScrollToAccessWithTween();
		}
	}

	private void ScrollToAccessWithTween()
	{
		float scrollview = 1f;
		DOTween.To(() => scrollview, (float value) =>
		{
			m_scrollviewContent.Value = value;
		}, 0f, 0.42f).SetEase(Ease.InOutSine);
	}

	public override void OnClose()
	{
		m_onClickClose.Remove = _OnClickClose;
		m_onClickBg.Remove = _OnClickClose;
		m_listAccess.SetOnAddAction(null);
		m_listAccessoryStar.SetOnAddAction(null);
	}

	private void _RefreshPage()
	{
		if (m_param == null)
		{
			return;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_param.itemId);
		if (data == null)
		{
			return;
		}
		m_imgQuality.Value = $"UI/Atlas/Bag/tex_bag_rarity_tips_w_{data.rarity}.png";
		m_txtSuitDescribe.Value = data.desc.ToString();
		m_listAccess.Count = ((!m_param.isBlockJump) ? data.GetWayList().Count : 0);
		m_cellAccessoryProfession.Value.SetData(data.position);
		m_moduleAccessorySuit.Value.InitModule(m_itemType, m_param.itemId, m_param.guid, 0uL);
		m_txtNum.Value = LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", m_itemType, m_param.itemId).ToString();
		string text = data.texture[0];
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_param.guid);
		if (accessory == null)
		{
			m_txtName.Value = data.name.value ?? "";
			AccessoryManager.AccessoryUpgradeData accessoryUpgradeConfig = AzurWorld.AccessoryMgr.getAccessoryUpgradeConfig(data.rarity, 0);
			m_listAccessoryStar.Count = accessoryUpgradeConfig.maxGrade;
			m_goQualityNode.Value = false;
		}
		else
		{
			AccessoryManager.AccessoryUpgradeData accessoryUpgradeConfig2 = AzurWorld.AccessoryMgr.getAccessoryUpgradeConfig(data.rarity, (int)accessory.grade);
			TDAccessoryQuality data2 = TDBaseTable<TDAccessoryQualityTable, TDAccessoryQuality, int>.GetData((int)accessory.quality);
			m_txtName.Value = $"{data.name.value}+{accessory.level}";
			m_listAccessoryStar.Count = accessoryUpgradeConfig2.maxGrade;
			m_goQualityNode.Value = accessory.quality != 0;
			if (accessory.quality != 0)
			{
				m_qualityBg.Value = m_listQualityPath.get_Item((int)(accessory.quality - 1));
				m_qualityName.Value = data2.name.value;
			}
			if (accessory.quality == 5 && !string.IsNullOrEmpty(text) && text.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - 4) + "_G.png";
			}
		}
		m_imgIcon.Value = text;
		AccessoryManager.AccessoryAttPack accessoryAttPack = ((accessory != null) ? AzurWorld.AccessoryMgr.getPackAtt(accessory) : AzurWorld.AccessoryMgr.getPreviewPackAttByConfigId(m_param.itemId));
		m_mainDataList.Clear();
		if (accessoryAttPack.elemAtt != null && accessoryAttPack.elemAtt.groupId != 0)
		{
			m_mainDataList.Add(BuildMainRow(accessoryAttPack.elemAtt, showEle: true));
		}
		if (accessoryAttPack.mainAtt != null)
		{
			List<AccessoryManager.AccessoryAtt> list = new List<AccessoryManager.AccessoryAtt>(accessoryAttPack.mainAtt);
			list.Sort((AccessoryManager.AccessoryAtt a, AccessoryManager.AccessoryAtt b) => a.index.CompareTo(b.index));
			for (int num = 0; num < list.Count; num++)
			{
				m_mainDataList.Add(BuildMainRow(list.get_Item(num), showEle: false));
			}
		}
		m_subDataList.Clear();
		if (accessoryAttPack.subAtt != null)
		{
			for (int num2 = 0; num2 < accessoryAttPack.subAtt.Count; num2++)
			{
				AccessoryManager.SkillEntry skillEntry = accessoryAttPack.subAtt.get_Item(num2);
				m_subDataList.Add(new CellAccessorySubAttParams
				{
					name = (skillEntry.skillName ?? string.Empty),
					isLock = skillEntry.bLock,
					id = skillEntry.id,
					skillEntryId = skillEntry.skillEntryId,
					level = skillEntry.skillLv,
					skillIconPath = skillEntry.iconPath,
					star = skillEntry.star
				});
			}
		}
		m_listMainAtt.Count = m_mainDataList.Count;
		m_listSubAtt.Count = m_subDataList.Count;
	}

	private static CellMainAttParams BuildMainRow(AccessoryManager.AccessoryAtt item, bool showEle)
	{
		return new CellMainAttParams
		{
			mainAttName = (item.showName ?? string.Empty),
			elementType = item.elemType,
			mainValue = FormatBattleAttNumber(item.attId, item.value),
			showEle = showEle
		};
	}

	private static string FormatBattleAttNumber(int attId, float value)
	{
		string showTxt = TDBattleInfoTable.getShowTxt(attId, value);
		return "+" + showTxt;
	}

	private void _OnListAccessAdd(GameObject go, int index, bool isAnim, CellItemAccess cell)
	{
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_param.itemId);
		List<int> wayList = data.GetWayList();
		List<LangString> wayDescList = data.GetWayDescList();
		if (cell != null && index >= 0 && index < wayList.Count && index < wayDescList.Count)
		{
			cell.onJump = () =>
			{
				UIManager.Close(name);
			};
			cell.Refresh(wayList.get_Item(index), wayDescList.get_Item(index).ToString(), (ulong)m_param.itemId, 0, 15);
		}
	}

	private void _OnListAccessStarAdd(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_param.guid);
		cell?.Refresh(1, accessory != null && index < accessory.grade);
	}

	private void _OnListMainAttAdd(GameObject go, int index, bool isAnim, CellMainAtt cell)
	{
		if (cell != null && index >= 0 && index < m_mainDataList.Count)
		{
			cell.InitCell(m_mainDataList.get_Item(index));
		}
	}

	private void _OnListSubAttAdd(GameObject go, int index, bool isAnim, CellAccessorySubAtt cell)
	{
		if (cell != null && index >= 0 && index < m_subDataList.Count)
		{
			cell.InitCell(m_subDataList.get_Item(index));
		}
	}

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}
}
