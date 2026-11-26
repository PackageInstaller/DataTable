using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameActReDungeonRankSelf : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_TIME = "txt_time";

	protected const string TXT_NUM = "txt_num";

	protected const string ACTIVE_TXT_NUM = "active_txt_num";

	protected const string IMG_NUM = "img_num";

	protected const string ACTIVE_IMG_NUM = "active_img_num";

	protected const string BTN_PLAYER = "btn_player";

	protected const string COLOR_TXT_TITLE = "color_txtTitle";

	protected const string COLOR_IMG_TITLE = "color_imgTitle";

	protected const string TXT_LEVEL = "txt_level";

	protected const string ACTIVE_TXT_TITLE = "active_txt_title";

	protected const string FONTSIZE_RANK_NUM = "fontsize_rank_num";

	protected const string ACTIVE_TIME = "active_time";

	protected const string ANCHOR_TXT = "anchor_txt";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected GameObjectBinderWrapBool m_activeTxtNum;

	protected LImageBinderWrap<string> m_imgNum;

	protected GameObjectBinderWrapBool m_activeImgNum;

	protected LButtonBinderWrap<UnityAction> m_btnPlayer;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtTitle;

	protected LImageBinderWrapColor m_colorImgTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected GameObjectBinderWrapBool m_activeTxtTitle;

	protected LTextMeshProUGUIBinderWrapInt m_fontsizeRankNum;

	protected GameObjectBinderWrapBool m_activeTime;

	protected RectTransformBinderWrapVector2 m_anchorTxt;

	protected const string CELL_HEAD_PIC = "cellHeadPic";

	protected const string TMP_RANK = "tmpRank";

	protected RectTransform m_cellHeadPic;

	protected LTextMeshProUGUI m_tmpRank;

	private ModuleHeadPic m_HeadPic;

	private readonly Color hasTitleColor = new Color(1f, 1f, 1f);

	private readonly Color noTitleColor = new Color(247f / 255f, 242f / 255f, 235f / 255f);

	private readonly Color noTitleImgColor = new Color(1f, 1f, 1f, 0.3f);

	private readonly int numedFontSize = 48;

	private readonly int stredFontSize = 30;

	private readonly Vector2 numedAnchorPosition = new Vector2(-3.1f, 8.1f);

	private readonly Vector2 stredAnchorPosition = new Vector2(-1.91f, 1.76f);

	private readonly float numedOutlineWidth = 0.2f;

	private readonly float stredOutlineWidth = 0.3f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellHeadPic = bind.GetComponent<RectTransform>("cellHeadPic");
		m_tmpRank = bind.GetComponent<LTextMeshProUGUI>("tmpRank");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_activeTxtNum = new GameObjectBinderWrapBool("active_txt_num", bind);
		m_imgNum = new LImageBinderWrap<string>("img_num", bind);
		m_activeImgNum = new GameObjectBinderWrapBool("active_img_num", bind);
		m_btnPlayer = new LButtonBinderWrap<UnityAction>("btn_player", bind);
		m_colorTxtTitle = new LTextMeshProUGUIBinderWrapColor("color_txtTitle", bind);
		m_colorImgTitle = new LImageBinderWrapColor("color_imgTitle", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_activeTxtTitle = new GameObjectBinderWrapBool("active_txt_title", bind);
		m_fontsizeRankNum = new LTextMeshProUGUIBinderWrapInt("fontsize_rank_num", bind);
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_anchorTxt = new RectTransformBinderWrapVector2("anchor_txt", bind);
	}

	public override void Created()
	{
		m_HeadPic = AddModule<ModuleHeadPic, GameObject>(this, m_cellHeadPic.gameObject);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		PlayerInfoData baseInfoData = AzurWorld.playerMgr.myPlayerData.baseInfoData;
		m_txtName.Value = baseInfoData.playerName;
		m_txtLevel.Value = $"Lv.{baseInfoData.level}";
		string playerTitle = TDPlayerTitleTable.GetPlayerTitle(baseInfoData.preffixTitle, baseInfoData.suffixTitle);
		m_txtTitle.Value = playerTitle;
		RefreshTitleState(!playerTitle.MEquals(TDWordsTable.GetValue("ui_palyertitle_titlenotselect")));
		m_HeadPic.ShowSelf();
		m_HeadPic.RegisterBaseInfoChangedCallback(m_HeadPic.ShowSelf);
	}

	public void OnRefresh(int levelId)
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		int selfRandNum = store.GetSelfRandNum(levelId);
		if (selfRandNum > 0)
		{
			if (selfRandNum > 3)
			{
				m_txtNum.Value = selfRandNum.ToString();
				m_fontsizeRankNum.Value = numedFontSize;
				m_activeTxtNum.Value = true;
				m_activeImgNum.Value = false;
			}
			else
			{
				m_imgNum.Value = $"UI/Page/Rank/tex_repeat_event_rank_icon_0{selfRandNum}.png";
				m_activeTxtNum.Value = false;
				m_activeImgNum.Value = true;
			}
		}
		else
		{
			m_txtNum.Value = TDWordsTable.GetValue("ui_repeat_event_rank_notlisted");
			m_fontsizeRankNum.Value = stredFontSize;
			m_activeTxtNum.Value = true;
			m_activeImgNum.Value = false;
		}
		int levelPassTime = store.GetLevelPassTime(levelId);
		if (levelPassTime > 0)
		{
			string value = TimeUtility.SecondsToReadable(levelPassTime);
			m_txtTime.Value = value;
			m_activeTime.Value = true;
			m_anchorTxt.Value = numedAnchorPosition;
			m_tmpRank.style.outlineWidth = numedOutlineWidth;
			m_tmpRank.RefreshStyle();
		}
		else
		{
			m_activeTime.Value = false;
			m_anchorTxt.Value = stredAnchorPosition;
			m_tmpRank.style.outlineWidth = stredOutlineWidth;
			m_tmpRank.RefreshStyle();
			m_txtTime.Value = TDWordsTable.GetValue("ui_repeat_event_rank_unfinished");
		}
	}

	private void RefreshTitleState(bool hasTitle)
	{
		m_colorTxtTitle.Value = (hasTitle ? hasTitleColor : noTitleColor);
		m_colorImgTitle.Value = (hasTitle ? Color.white : noTitleImgColor);
	}
}
