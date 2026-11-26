using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGameActReDungeonRankPlayer : UIModule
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

	protected const string CELL_HEAD_PIC = "cellHeadPic";

	protected RectTransform m_cellHeadPic;

	private readonly Color hasTitleColor = new Color(1f, 1f, 1f);

	private readonly Color noTitleColor = new Color(247f / 255f, 242f / 255f, 235f / 255f);

	private readonly Color noTitleImgColor = new Color(1f, 1f, 1f, 0.3f);

	private ModuleHeadPic m_HeadPic;

	private GameActRankData m_rankData;

	private float maxCanvasHeight = 1350f;

	public float MaxCavansHeight
	{
		get
		{
			return maxCanvasHeight;
		}
		set
		{
			maxCanvasHeight = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellHeadPic = bind.GetComponent<RectTransform>("cellHeadPic");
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
	}

	public override void Created()
	{
		m_HeadPic = AddModule<ModuleHeadPic, GameObject>(this, m_cellHeadPic.gameObject);
		m_btnPlayer.Add = OnClickPlayer;
	}

	public override void OnClose()
	{
		m_btnPlayer.Remove = OnClickPlayer;
		base.OnClose();
	}

	public void OnRefresh(int index, GameActRankData rankData)
	{
		m_rankData = rankData;
		int rank = m_rankData.rank;
		if (rank > 3)
		{
			m_txtNum.Value = rank.ToString();
			m_activeTxtNum.Value = true;
			m_activeImgNum.Value = false;
		}
		else
		{
			m_imgNum.Value = $"UI/Page/Rank/tex_repeat_event_rank_icon_0{rank}.png";
			m_activeTxtNum.Value = false;
			m_activeImgNum.Value = true;
		}
		m_txtTime.Value = TimeUtility.SecondsToReadable(m_rankData.passTime);
		OnRefreshPlayerData();
		RefreshHeadPic();
	}

	public void OnRefreshPlayerData()
	{
		string text = string.Empty;
		PlayerInfoData playerBaseInfo = StoreManager.GetStore<GameActReDungeonStore>().GetPlayerBaseInfo(m_rankData.playerId);
		if (playerBaseInfo != null)
		{
			m_txtName.Value = playerBaseInfo.playerName;
			m_txtLevel.Value = $"Lv.{playerBaseInfo.level}";
			text = TDPlayerTitleTable.GetPlayerTitle(playerBaseInfo.preffixTitle, playerBaseInfo.suffixTitle);
		}
		else
		{
			m_txtName.Value = string.Empty;
			m_txtLevel.Value = string.Empty;
		}
		m_txtTitle.Value = text;
		RefreshTitleState(!text.MEquals(TDWordsTable.GetValue("ui_palyertitle_titlenotselect")));
	}

	public void RefreshHeadPic()
	{
		if (StoreManager.GetStore<GameActReDungeonStore>().GetPlayerBaseInfo(m_rankData.playerId) == null)
		{
			m_cellHeadPic.gameObject.SetActive(value: false);
			return;
		}
		m_cellHeadPic.gameObject.SetActive(value: true);
		m_HeadPic.SetHeadPic((ulong)m_rankData.playerId, null);
	}

	private void OnClickPlayer()
	{
		PlayerInfoData baseInfoData = AzurWorld.playerMgr.myPlayerData.baseInfoData;
		if (m_rankData.playerId == baseInfoData.id)
		{
			return;
		}
		Transform transform = gameObject.transform;
		Vector3 vector = UIManager.root.InverseTransformPoint(transform.position);
		float num = 0f;
		float num2 = 0f;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			num = vector.y - 311.7f;
			if (num < 0f - MaxCavansHeight / 2f + 196.29999f)
			{
				num = 0f - MaxCavansHeight / 2f + 196.29999f;
			}
			num2 = -31.070007f;
		}
		else
		{
			num = vector.y - 370.1f;
			if (num < 0f - MaxCavansHeight / 2f + 135.70001f)
			{
				num = 0f - MaxCavansHeight / 2f + 135.70001f;
			}
			num2 = 118.93f;
		}
		Vector2 pos = new Vector2(vector.x + num2, num);
		AzurWorld.FriendManager.ViewPlayerInfoWithOutFriendBtn((uint)m_rankData.playerId, null, EFriendTeamType.Normal, pos, null);
	}

	private void RefreshTitleState(bool hasTitle)
	{
		m_colorTxtTitle.Value = (hasTitle ? hasTitleColor : noTitleColor);
		m_colorImgTitle.Value = (hasTitle ? Color.white : noTitleImgColor);
	}
}
