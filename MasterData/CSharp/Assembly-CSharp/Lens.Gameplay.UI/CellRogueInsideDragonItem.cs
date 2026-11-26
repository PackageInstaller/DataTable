using System;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueInsideDragonItem : UIModule
{
	public class Const
	{
		public const string TXT_DESC_MAIN = "txt_desc_main";

		public const string BTN_CLICK = "btn_click";

		public const string TXT_DRAGON_NAME = "txt_dragonName";

		public const string IMG_DRAGON_ICON = "img_dragonIcon";

		public const string IMG_SELECT = "img_select";

		public const string IMG_DRAGONLEVEL = "img_dragonLevel";

		public const string TXT_CARPNUM = "txt_carpNum";

		public const string ANI_DRAGON = "ani_dragon";

		public const string CELL_ROGUEATTR = "cellRogueAttr";
	}

	private int m_Id;

	private int m_Type;

	private string m_SimpleDesc = "";

	public Action<CellRogueInsideDragonItem> OnClickCallBack;

	private CellRogueAttr m_cellRogueAttr;

	private TableComponent<CellRogueInsideElementIcon> m_RogueElementItemLst;

	private LTextMeshProUGUI txt_desc_main;

	private LTextMeshProUGUI txt_dragonName;

	private LTextMeshProUGUI txt_carpNum;

	private LImage img_dragonIcon;

	private LImage img_select;

	private LImage img_dragonLevel;

	private LButton btn_Click;

	private Animation m_ani_dragon;

	private RogueDragonHolderData.DragonLevel m_dragonLevel;

	private TDRogueDragon m_rogueDragon;

	private bool m_isItemAdd;

	private string levelStr = "UI/Atlas/DungeonNum/tex_dungeon_dec_numA";

	public override void Created()
	{
		btn_Click = bind.GetComponent<LButton>("btn_click");
		btn_Click.onClick.AddListener(OnClick_Btn);
		txt_dragonName = bind.GetComponent<LTextMeshProUGUI>("txt_dragonName");
		txt_desc_main = bind.GetComponent<LTextMeshProUGUI>("txt_desc_main");
		txt_carpNum = bind.GetComponent<LTextMeshProUGUI>("txt_carpNum");
		img_dragonIcon = bind.GetComponent<LImage>("img_dragonIcon");
		img_select = bind.GetComponent<LImage>("img_select");
		img_dragonLevel = bind.GetComponent<LImage>("img_dragonLevel");
		m_ani_dragon = bind.GetComponent<Animation>("ani_dragon");
		m_RogueElementItemLst = AddComponent<TableComponent<CellRogueInsideElementIcon>>();
		img_select.gameObject.SetActive(value: false);
		m_cellRogueAttr = AddModule<CellRogueAttr, GameObject>(this, bind.GetComponent<RectTransform>("cellRogueAttr").gameObject);
	}

	public override void OnPreOpen()
	{
	}

	private void Refresh()
	{
		m_rogueDragon = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_Id);
		if (!(m_rogueDragon != null))
		{
			return;
		}
		txt_dragonName.text = m_rogueDragon.name.value;
		m_dragonLevel = default;
		int num = 0;
		if (m_isItemAdd)
		{
			if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(m_Id))
			{
				m_dragonLevel = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(m_Id);
			}
		}
		else if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLastLevelDic.ContainsKey(m_Id))
		{
			num = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLastLevelDic.get_Item(m_Id);
		}
		num = ((m_dragonLevel.m_NowLevel - 1 >= 0) ? (m_dragonLevel.m_NowLevel - 1) : 0);
		m_SimpleDesc = m_rogueDragon.newsimpleDesc.get_Item(num).value;
		txt_desc_main.text = m_SimpleDesc;
		img_dragonLevel.LoadSprite(levelStr + (num + 1));
		txt_carpNum.text = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(m_rogueDragon.needCarpType).ToString();
		string icon = m_rogueDragon.GetIcon(num);
		img_dragonIcon.LoadSprite(icon);
		ShowDragonAttr(num);
	}

	public void SelectBy(bool isSelect)
	{
		img_select.gameObject.SetActive(isSelect);
	}

	private void OnClick_Btn()
	{
		OnClickCallBack?.Invoke(this);
	}

	public int GetById()
	{
		return m_Id;
	}

	public void SetDragonID(int id, bool is_SelectFlag = false, bool isItemAdd = true)
	{
		m_Id = id;
		m_ani_dragon.Stop();
		m_isItemAdd = isItemAdd;
		if (is_SelectFlag)
		{
			m_ani_dragon.Play("anim_rogue_insideDragonItem_show");
		}
		else
		{
			m_ani_dragon.Play("anim_rogue_insidedragonObtain_open");
		}
		Refresh();
	}

	public void SetDragonLastLevel()
	{
		RefreshDragonLevelView(m_dragonLevel.m_NowLevel - 1);
	}

	public void SetDragonNextLevel()
	{
		RefreshDragonLevelView(m_dragonLevel.m_NowLevel + 1);
	}

	private void RefreshDragonLevelView(int level)
	{
		if (level > 0 && level <= m_rogueDragon.maxLevel + 1)
		{
			m_SimpleDesc = m_rogueDragon.newsimpleDesc.get_Item(level - 1).value;
			txt_desc_main.text = m_SimpleDesc;
			img_dragonLevel.LoadSprite(levelStr + level);
			string icon = m_rogueDragon.GetIcon(level - 1);
			img_dragonIcon.LoadSprite(icon);
			ShowDragonAttr(level - 1);
		}
	}

	private void ShowDragonAttr(int level)
	{
		RogueItemBattleAttribute rogueDragonAttr = RogueAttrUtil.GetRogueDragonAttr(m_Id, level);
		if (rogueDragonAttr != null)
		{
			CellRogueAttrOptions cellRogueAttrOptions = ClassManager.Get<CellRogueAttrOptions>();
			cellRogueAttrOptions.OnReset();
			cellRogueAttrOptions.attrId = rogueDragonAttr.Id;
			if (rogueDragonAttr.isRatio == 0)
			{
				cellRogueAttrOptions.buffValue = rogueDragonAttr.Value.ToString();
			}
			else
			{
				cellRogueAttrOptions.buffValue = (float)rogueDragonAttr.Value / 100f + "%";
			}
			m_cellRogueAttr?.SetActive(isActive: true);
			m_cellRogueAttr?.RefreshByData(cellRogueAttrOptions);
		}
		else
		{
			m_cellRogueAttr?.SetActive(isActive: false);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		btn_Click.onClick.RemoveListener(OnClick_Btn);
	}
}
