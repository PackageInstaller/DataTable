using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellNestLike : UIModule
{
	private const string GO_MVP = "Go_Mvp";

	private const string GO_FRIEND = "Go_Friend";

	private const string TXT_NAME = "Txt_Name";

	private const string BTN_LIKE = "Btn_Like";

	private const string TXT_LIKE_NUM = "Txt_Like_Num";

	private const string BTN_HEAD = "BTN_Head";

	private const string BTN_ADD = "Btn_Add";

	private const string GO_ADD = "Go_Add";

	private const string ACTIVE_LIKE_OFF = "ACTIVE_LIKE_OFF";

	private const string ACTIVE_LIKE_ON = "ACTIVE_LIKE_ON";

	private const string ACTIVE_BUTTOM_INFO = "ACTIVE_BUTTOM_INFO";

	private GameObjectBinderWrapBool m_goMvp;

	private GameObjectBinderWrapBool m_goFriend;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LButtonBinderWrap<UnityAction> m_btnLike;

	private LTextMeshProUGUIBinderWrap<string> m_txtLikeNum;

	private LButtonBinderWrap<UnityAction> m_btnHead;

	private LButtonBinderWrap<UnityAction> m_btnAdd;

	private GameObjectBinderWrapBool m_goAdd;

	private GameObjectBinderWrapBool m_activeLikeOff;

	private GameObjectBinderWrapBool m_activeLikeOn;

	private GameObjectBinderWrapBool m_activeButtomInfo;

	private const string LAYOUT_ELEMENT_LIKE = "layoutElementLike";

	private const string RECT_CELL_HEAD_PIC = "rect_cellHeadPic";

	private LayoutElement m_layoutElementLike;

	private RectTransform m_rectCellHeadPic;

	private ModuleHeadPic moduleHeadPic;

	private ulong m_playerId;

	private bool m_isNpc;

	private bool m_isLike;

	private bool m_isMulti;

	private int m_posIndex;

	private readonly float preferredWidthUnLike = 173.4566f;

	private readonly float preferredWidthIsLike = 163f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutElementLike = bind.GetComponent<LayoutElement>("layoutElementLike");
		m_rectCellHeadPic = bind.GetComponent<RectTransform>("rect_cellHeadPic");
		m_goMvp = new GameObjectBinderWrapBool("Go_Mvp", bind);
		m_goFriend = new GameObjectBinderWrapBool("Go_Friend", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("Txt_Name", bind);
		m_btnLike = new LButtonBinderWrap<UnityAction>("Btn_Like", bind);
		m_txtLikeNum = new LTextMeshProUGUIBinderWrap<string>("Txt_Like_Num", bind);
		m_btnHead = new LButtonBinderWrap<UnityAction>("BTN_Head", bind);
		m_btnAdd = new LButtonBinderWrap<UnityAction>("Btn_Add", bind);
		m_goAdd = new GameObjectBinderWrapBool("Go_Add", bind);
		m_activeLikeOff = new GameObjectBinderWrapBool("ACTIVE_LIKE_OFF", bind);
		m_activeLikeOn = new GameObjectBinderWrapBool("ACTIVE_LIKE_ON", bind);
		m_activeButtomInfo = new GameObjectBinderWrapBool("ACTIVE_BUTTOM_INFO", bind);
	}

	public override void Created()
	{
		moduleHeadPic = AddModule<ModuleHeadPic, GameObject>(this, m_rectCellHeadPic.gameObject);
		RegisterEvents();
	}

	public override void Destroy()
	{
		ClearEvents();
		base.Destroy();
	}

	public ulong GetPlayerId()
	{
		return m_playerId;
	}

	public void InitAndRefresh(ulong playerId, string name, bool isMvp, bool isFriend, bool isNPC, bool isMulti, int posIndex)
	{
		m_playerId = playerId;
		m_isNpc = isNPC;
		m_isMulti = isMulti;
		m_posIndex = posIndex;
		m_activeButtomInfo.Value = isMulti;
		SetName(name);
		ShowMvp(isMvp & isMulti);
		if ((m_playerId == LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId")) | isNPC)
		{
			ShowFriend(isFriend: false);
			ShowAddBtn(isFriend: false);
		}
		else
		{
			RefreshFriend(isFriend);
		}
		RefreshLikeBtnState();
		LoadHead();
	}

	public void UpdateLikeNum(int likeNum)
	{
		RefreshLikeBtnState();
		m_txtLikeNum.Value = "x" + likeNum;
	}

	public void RefreshFriend(bool IsFriend)
	{
		ShowFriend(IsFriend);
		ShowAddBtn(!IsFriend);
	}

	private void LoadHead()
	{
		if (m_playerId == 0L)
		{
			return;
		}
		if (m_isNpc)
		{
			TDNestcoopNpc data = TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetData((int)m_playerId);
			if (data != null)
			{
				moduleHeadPic.UpdateHeadPicInfoByPlayerCardDressId(data.playercard_dress_id);
			}
		}
		else
		{
			moduleHeadPic.UpdateHeadPicInfoByPlayerId(m_playerId);
		}
	}

	private void RegisterEvents()
	{
		bind.Get<LButton>("Btn_Add")?.onClick.AddListener(AddFriend);
		bind.Get<LButton>("Btn_Like")?.onClick.AddListener(Like);
		bind.Get<LButton>("BTN_Head")?.onClick.AddListener(OpenPlayerInfo);
	}

	private void ClearEvents()
	{
		bind.Get<LButton>("Btn_Add")?.onClick.RemoveListener(AddFriend);
		bind.Get<LButton>("Btn_Like")?.onClick.RemoveListener(Like);
		bind.Get<LButton>("BTN_Head")?.onClick.RemoveListener(OpenPlayerInfo);
	}

	private void OpenPlayerInfo()
	{
		MJLog.LogError("OpenPlayerInfo", ELogModule.MultiNest);
		if (m_playerId != LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId") && !m_isNpc)
		{
			Transform transform = gameObject.transform;
			Vector3 vector = UIManager.root.InverseTransformPoint(transform.position);
			Vector2 pos;
			if (AppConfigManager.IsPcPlatformForUI)
			{
				pos = ((m_posIndex != 2) ? new Vector2(vector.x + 480f, -77f) : new Vector2(vector.x - 490f, -77f));
			}
			else
			{
				pos = ((m_posIndex != 2) ? new Vector2(vector.x + 120f, -52f) : new Vector2(vector.x - 730f, -52f));
			}
			AzurWorld.FriendManager.ViewPlayerInfoWithBgClose((uint)m_playerId, null, EFriendTeamType.Nest, pos, null);
		}
	}

	private void AddFriend()
	{
		bind.Get<GameObject>("Go_Add")?.gameObject.SetActive(value: false);
		AzurWorld.FriendManager.AddFriend((int)m_playerId);
		MJLog.LogError("AddFriend", ELogModule.MultiNest);
	}

	private void Like()
	{
		if (!m_isLike && m_playerId != LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId"))
		{
			m_isLike = true;
			MJLog.LogError("Like", ELogModule.MultiNest);
			AzurWorld.MultiTeamMgr.ReqAddLike(m_playerId);
		}
	}

	private void ShowMvp(bool isMvp)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Mvp");
		if (gameObject != null)
		{
			gameObject.SetActive(isMvp);
		}
	}

	private void ShowFriend(bool isFriend)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Friend");
		if (gameObject != null)
		{
			gameObject.SetActive(isFriend);
		}
	}

	private void ShowAddBtn(bool isFriend)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Add");
		if (gameObject != null)
		{
			gameObject.SetActive(isFriend);
		}
	}

	private void RefreshLikeBtnState()
	{
		if (m_playerId != 0L && !m_isNpc)
		{
			bool flag;
			if (!(flag = AzurWorld.playerMgr.myPlayerId == m_playerId))
			{
				flag = StoreManager.GetStore<MultiTeamStore>().TryGetIsLike((int)m_playerId);
			}
			if (bind.Get<GameObject>("ACTIVE_LIKE_ON") != null)
			{
				m_activeLikeOn.Value = flag;
				m_activeLikeOff.Value = !flag;
				m_layoutElementLike.preferredWidth = (flag ? preferredWidthIsLike : preferredWidthUnLike);
			}
		}
	}

	private void SetName(string name)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Name");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.SetText(name);
		}
	}
}
