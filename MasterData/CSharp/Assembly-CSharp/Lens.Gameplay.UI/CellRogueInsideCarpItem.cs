using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueInsideCarpItem : UIModule
{
	public class Const
	{
		public const string BTN_CLICK = "btn_click";

		public const string TXT_DESC_MAIN = "txt_desc_main";

		public const string TXT_CARD_NAME = "txt_cardName";

		public const string IMG_CARD_ICON = "img_cardIcon";

		public const string IMG_SELECT = "img_select";

		public const string IMG_QUALITY = "img_Quality";

		public const string IMG_QUALITY_1 = "img_Quality_1";

		public const string TXT_DESC_LEVEL = "txt_desc_Level";

		public const string CELLROGUEINSIDEEXCLUSIVE = "cellRogueInsideExclusive";

		public const string GO_EXCLUSIVE = "go_Exclusive";

		public const string IMG_CARPQUALITYEXCLUSIVE = "img_carpQualityExclusive";

		public const string CARP_ICONEXCLUSIVE = "img_cardIconExclusive";

		public const string IMG_DRAGONQUALITYEXCLUSIVE = "img_dragonIconExclusive";

		public const string CARP_UNIVERSAL = "carp_Universal";

		public const string GO_UNIVERSAL = "go_Universal";

		public const string IMG_BGMOHU = "img_bgMohuUniversal";

		public const string IMG_CARPQUALITYUNIVERSAL = "img_carpQualityUniversal";

		public const string CARP_ICONUNIVERSAL = "img_cardIconUniversal";

		public const string FX_UI_BOARD_GLOW_BLUE = "fx_ui_board_glow_blue";

		public const string FX_UI_BOARD_GLOW_PURPLE = "fx_ui_board_glow_purple";

		public const string FX_UI_BOARD_GLOW_GOLD = "fx_ui_board_glow_gold";

		public const string ANIMATOR_CARP = "animator_carp";

		public const string ANI_CARP = "ani_carp";

		public const string FX_ANIM_SELECT = "fx_anim_select";

		public const string CELL_ROGUEATTR = "cellRogueAttr";
	}

	private enum CarpType
	{
		None,
		Blue,
		Purple,
		Gold
	}

	private int m_Id;

	private int m_Type;

	private int m_quality;

	private bool m_isAcquire = true;

	private string simpleDesc = "";

	public Action<CellRogueInsideCarpItem> OnClickCallBack;

	private LTextMeshProUGUI txt_desc_main;

	private LTextMeshProUGUI txt_carpName;

	private LImage img_carpIcon;

	private LImage img_select;

	private LImage img_Quality;

	private LImage img_Quality_1;

	private LImage img_QualityExclusive;

	private LImage img_QualityUniversal;

	private LImage img_carpIconExclusive;

	private LImage img_carpIconUniversal;

	private LImage img_dragonIconExclusive;

	private LImage img_bgMohuUniversal;

	private LButton btn_Click;

	private GameObject m_carpUniversal;

	private GameObject m_carpDesLevel;

	private GameObject m_goExclusive;

	private GameObject m_goUniversal;

	private GameObject m_fxBlue;

	private GameObject m_fxPurple;

	private GameObject m_fxGold;

	private GameObject m_fxSelect;

	private CanvasGroup m_blue;

	private CanvasGroup m_purple;

	private CanvasGroup m_gold;

	private Animator m_animator_carp;

	private Animation m_animation_carp;

	private CellRogueInsideActivation m_cellRogueInsideExclusive;

	private CellRogueAttr m_cellRogueAttr;

	private bool m_is_SelectFlag;

	private bool m_isExclusive;

	private bool m_isDynamicChild;

	private string quality = "UI/Texture/RoguePage/tex_rogue_nono_bg_select_quality_0";

	private readonly (int value, string mohuBg, string img_bg)[] img_color = new (int, string, string)[3]
	{
		(1, "#4b85aa", "#3AB3FF"),
		(2, "#9258ea", "#A264FF"),
		(3, "#8c7537", "#FFBF35")
	};

	public override void Created()
	{
		btn_Click = bind.GetComponent<LButton>("btn_click");
		btn_Click.onClick.AddListener(OnClick_Btn);
		btn_Click.onPointerEnter.AddListener(OnEnter_Btn);
		txt_desc_main = bind.GetComponent<LTextMeshProUGUI>("txt_desc_main");
		txt_carpName = bind.GetComponent<LTextMeshProUGUI>("txt_cardName");
		img_carpIcon = bind.GetComponent<LImage>("img_cardIcon");
		img_carpIconExclusive = bind.GetComponent<LImage>("img_cardIconExclusive");
		img_carpIconUniversal = bind.GetComponent<LImage>("img_cardIconUniversal");
		img_select = bind.GetComponent<LImage>("img_select");
		img_bgMohuUniversal = bind.GetComponent<LImage>("img_bgMohuUniversal");
		img_dragonIconExclusive = bind.GetComponent<LImage>("img_dragonIconExclusive");
		img_QualityExclusive = bind.GetComponent<LImage>("img_carpQualityExclusive");
		img_QualityUniversal = bind.GetComponent<LImage>("img_carpQualityUniversal");
		m_carpDesLevel = bind.GetComponent<RectTransform>("txt_desc_Level").gameObject;
		img_Quality = bind.GetComponent<LImage>("img_Quality");
		img_Quality_1 = bind.GetComponent<LImage>("img_Quality_1");
		m_carpUniversal = bind.GetComponent<RectTransform>("carp_Universal").gameObject;
		m_goExclusive = bind.GetComponent<RectTransform>("go_Exclusive").gameObject;
		m_goUniversal = bind.GetComponent<RectTransform>("go_Universal").gameObject;
		m_fxBlue = bind.GetComponent<RectTransform>("fx_ui_board_glow_blue").gameObject;
		m_fxPurple = bind.GetComponent<RectTransform>("fx_ui_board_glow_purple").gameObject;
		m_fxGold = bind.GetComponent<RectTransform>("fx_ui_board_glow_gold").gameObject;
		m_fxSelect = bind.GetComponent<RectTransform>("fx_anim_select").gameObject;
		m_blue = m_fxBlue.GetComponent<CanvasGroup>();
		m_purple = m_fxPurple.GetComponent<CanvasGroup>();
		m_gold = m_fxGold.GetComponent<CanvasGroup>();
		m_animator_carp = bind.GetComponent<Animator>("animator_carp");
		m_animation_carp = bind.GetComponent<Animation>("ani_carp");
		m_cellRogueInsideExclusive = AddModule<CellRogueInsideActivation, GameObject>(this, bind.GetComponent<RectTransform>("cellRogueInsideExclusive").gameObject);
		m_cellRogueAttr = AddModule<CellRogueAttr, GameObject>(this, bind.GetComponent<RectTransform>("cellRogueAttr").gameObject);
	}

	private void Refresh()
	{
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(m_Id);
		if (data == null)
		{
			return;
		}
		m_Type = data.type;
		txt_carpName.text = data.name.value;
		simpleDesc = data.simpleDesc.value;
		txt_desc_main.text = simpleDesc;
		string path = quality + data.quality + ".png";
		img_Quality.LoadSprite(path, isAtlas: false);
		string path2 = data.littleicon[0];
		m_quality = data.quality;
		(int, string, string)[] array = img_color;
		for (int i = 0; i < array.Length; i++)
		{
			var (num, htmlString, htmlString2) = array[i];
			if (data.quality == num)
			{
				ColorUtility.TryParseHtmlString(htmlString, out var color);
				ColorUtility.TryParseHtmlString(htmlString2, out var color2);
				img_bgMohuUniversal.color = color;
				img_QualityUniversal.color = color2;
				img_QualityExclusive.color = color2;
				break;
			}
		}
		int exclusiveDragon = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.GetExclusiveDragon(data.type);
		m_carpUniversal.SetActive(exclusiveDragon == 0);
		m_goUniversal.SetActive(exclusiveDragon == 0);
		m_goExclusive.SetActive(exclusiveDragon != 0);
		m_cellRogueInsideExclusive.gameObject.SetActive(exclusiveDragon != 0);
		m_animation_carp.Stop();
		if (m_is_SelectFlag)
		{
			m_animation_carp.Play("anim_rogue_insideCardItem_show");
		}
		else
		{
			m_animation_carp.Play("anim_rogue_insidecarpObtain_open");
		}
		if (exclusiveDragon != 0)
		{
			m_isExclusive = true;
			TDRogueDragon data2 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(exclusiveDragon);
			int typeCount = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(data.type);
			m_cellRogueInsideExclusive.SetActivationId(exclusiveDragon, m_isAcquire);
			if (m_is_SelectFlag)
			{
				m_cellRogueInsideExclusive.HintElement(data.type, isPlayAnim: false);
			}
			else
			{
				m_cellRogueInsideExclusive?.DragonNeedCarpNum(typeCount, data2.maxLevelNum);
			}
			m_carpDesLevel.SetActive(typeCount <= data2.maxLevelNum);
			img_carpIconExclusive.LoadSprite(path2);
			int num2 = 0;
			if (m_isAcquire)
			{
				int lastTypeCount = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetLastTypeCount(data.type);
				num2 = GetLevelByCount(lastTypeCount, data2.carpTypeNeedLevelUp);
			}
			else
			{
				int typeCount2 = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(data.type);
				num2 = GetLevelByCount(typeCount2, data2.carpTypeNeedLevelUp);
			}
			string icon = data2.GetIcon(num2);
			img_dragonIconExclusive.LoadSprite(icon);
		}
		else
		{
			img_carpIconUniversal.LoadSprite(path2);
		}
		RogueItemBattleAttribute rogueCarpAttr = RogueAttrUtil.GetRogueCarpAttr(m_Id);
		if (rogueCarpAttr != null)
		{
			CellRogueAttrOptions cellRogueAttrOptions = ClassManager.Get<CellRogueAttrOptions>();
			cellRogueAttrOptions.OnReset();
			cellRogueAttrOptions.attrId = rogueCarpAttr.Id;
			if (rogueCarpAttr.isRatio == 0)
			{
				cellRogueAttrOptions.buffValue = rogueCarpAttr.Value.ToString();
			}
			else
			{
				cellRogueAttrOptions.buffValue = (float)rogueCarpAttr.Value / 100f + "%";
			}
			m_cellRogueAttr?.SetActive(isActive: true);
			m_cellRogueAttr?.RefreshByData(cellRogueAttrOptions);
		}
		else
		{
			m_cellRogueAttr?.SetActive(isActive: false);
		}
	}

	private int GetLevelByCount(int count, Dictionary<int, int> needLevelUp)
	{
		int result = 0;
		foreach (KeyValuePair<int, int> item in needLevelUp)
		{
			if (count >= item.Value)
			{
				result = item.Key;
			}
		}
		return result;
	}

	public void SelectBy(bool isSelect)
	{
		img_select.gameObject.SetActive(isSelect);
		if (isSelect && !m_isDynamicChild)
		{
			switch ((CarpType)m_quality)
			{
			case CarpType.Blue:
				m_fxBlue.SetActive(value: true);
				break;
			case CarpType.Purple:
				m_fxPurple.SetActive(value: true);
				break;
			case CarpType.Gold:
				m_fxGold.SetActive(value: true);
				break;
			}
			m_isDynamicChild = true;
		}
		switch ((CarpType)m_quality)
		{
		case CarpType.None:
			m_fxBlue.SetActive(value: false);
			m_fxPurple.SetActive(value: false);
			m_fxGold.SetActive(value: false);
			break;
		case CarpType.Blue:
			m_blue.alpha = (isSelect ? 1f : 0f);
			break;
		case CarpType.Purple:
			m_purple.alpha = (isSelect ? 1f : 0f);
			break;
		case CarpType.Gold:
			m_gold.alpha = (isSelect ? 1f : 0f);
			break;
		}
		if (m_isExclusive)
		{
			m_cellRogueInsideExclusive?.SelectCarpItem(RogueActivationStatus.MultipleChoice, isSelect);
		}
		btn_Click.enabled = !isSelect;
		m_animation_carp.Stop();
		if (isSelect)
		{
			m_animation_carp.Play("anim_rogue_insideCarpbtn_select_big");
		}
		else
		{
			m_animation_carp.Play("anim_rogue_insideCarpbtn_select_normal");
		}
	}

	private void OnClick_Btn()
	{
		OnClickCallBack?.Invoke(this);
	}

	private void OnEnter_Btn()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_GainHalidom_Choose_Hover");
	}

	public int GetById()
	{
		return m_Id;
	}

	public int GetByType()
	{
		return m_Type;
	}

	public void SetCarpId(int id, bool isSelectFlag, bool isAcquire = true)
	{
		m_Id = id;
		m_is_SelectFlag = isSelectFlag;
		m_isAcquire = isAcquire;
		ClearData();
		Refresh();
	}

	private void ClearData()
	{
		m_isExclusive = false;
		m_isDynamicChild = false;
		m_quality = 0;
		m_fxSelect.SetActive(value: false);
		SelectBy(isSelect: false);
	}

	public override void OnClose()
	{
		base.OnClose();
		btn_Click.onClick.RemoveListener(OnClick_Btn);
		btn_Click.onPointerEnter.RemoveListener(OnEnter_Btn);
	}
}
