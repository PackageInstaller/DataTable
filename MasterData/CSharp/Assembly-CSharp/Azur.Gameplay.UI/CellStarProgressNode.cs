using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellStarProgressNode : UIModule
{
	protected const string COLOR_IMG_SCORE_BG = "color_imgScoreBg";

	protected const string TXT_SCORE = "txtScore";

	protected const string ON_CLICK_ITEM = "onClick_item";

	protected const string ON_CLICK_ICON = "onClick_icon";

	protected const string ON_CLICK_ICON_BIG = "onClick_big_icon";

	protected const string OBJ_BIG_ITEM = "obj_bigItem";

	protected const string OBJ_IMG_TRUE = "obj_imgTrue";

	protected const string OBJ_CELL_ICON_CIRCLE = "obj_cellIconCircle";

	protected const string OBJ_PROGRESS_BIG = "obj_progressBig";

	protected const string OBJ_CLAIMABLE = "obj_claimable";

	protected const string COLOR_TXT_SCORE = "color_txtScore";

	protected LImageBinderWrapColor m_colorImgScoreBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtScore;

	protected LButtonBinderWrap<UnityAction> m_onClickItem;

	protected LButtonBinderWrap<UnityAction> m_onClickIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickIconBig;

	protected GameObjectBinderWrapBool m_objBigItem;

	protected GameObjectBinderWrapBool m_objImgTrue;

	protected GameObjectBinderWrapBool m_objCellIconCircle;

	protected GameObjectBinderWrapBool m_objProgressBig;

	protected GameObjectBinderWrapBool m_objClaimable;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtScore;

	protected const string DARK_ITEM = "dark_item";

	protected const string RECT_PROGRESS = "rect_progress";

	protected const string CELL_ICON_CIRCLE = "cellIconCircle";

	protected const string RECT_IMG_PROGRESS = "rect_imgProgress";

	protected UIDarkenSafeHelper m_darkItem;

	protected RectTransform m_rectProgress;

	protected RectTransform m_cellIconCircle;

	protected RectTransform m_rectImgProgress;

	private JourneyStarState state;

	private RewardData reward;

	private bool isBigReward;

	private CellIconCircle iconCircle;

	private bool hasOpenSoul;

	private readonly Color normalColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private readonly Color completedColor = new Color32(245, 176, 103, byte.MaxValue);

	private readonly Color txtNormalColor = new Color32(122, 105, 95, byte.MaxValue);

	private readonly Color txtCompletedColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private float maxLength = 152f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_darkItem = bind.GetComponent<UIDarkenSafeHelper>("dark_item");
		m_rectProgress = bind.GetComponent<RectTransform>("rect_progress");
		m_cellIconCircle = bind.GetComponent<RectTransform>("cellIconCircle");
		m_rectImgProgress = bind.GetComponent<RectTransform>("rect_imgProgress");
		m_colorImgScoreBg = new LImageBinderWrapColor("color_imgScoreBg", bind);
		m_txtScore = new LTextMeshProUGUIBinderWrap<string>("txtScore", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("onClick_item", bind);
		m_onClickIcon = new LButtonBinderWrap<UnityAction>("onClick_icon", bind);
		m_onClickIconBig = new LButtonBinderWrap<UnityAction>("onClick_big_icon", bind);
		m_objBigItem = new GameObjectBinderWrapBool("obj_bigItem", bind);
		m_objImgTrue = new GameObjectBinderWrapBool("obj_imgTrue", bind);
		m_objCellIconCircle = new GameObjectBinderWrapBool("obj_cellIconCircle", bind);
		m_objProgressBig = new GameObjectBinderWrapBool("obj_progressBig", bind);
		m_objClaimable = new GameObjectBinderWrapBool("obj_claimable", bind);
		m_colorTxtScore = new LTextMeshProUGUIBinderWrapColor("color_txtScore", bind);
	}

	public override void Created()
	{
		m_onClickItem.Add = OnClickItem;
		m_onClickIcon.Add = OnClickItem;
		m_onClickIconBig.Add = OnClickItem;
		iconCircle = AddModule<CellIconCircle, GameObject>(this, m_cellIconCircle.gameObject);
		hasOpenSoul = false;
		InitVisible();
	}

	public void InitData(int value, int max, int markMax, JourneyStarState _state, RewardData rewardData, bool isCur, bool bigReward)
	{
		AzurWorld.ItemMgr.getItemConfig(rewardData.itemType, rewardData.itemId);
		state = _state;
		m_txtScore.Value = markMax.ToString();
		if (max == 0)
		{
			return;
		}
		m_objProgressBig.Value = value >= max;
		m_rectProgress.sizeDelta = new Vector2((float)value / (float)max * maxLength, m_rectProgress.sizeDelta.y);
		reward = rewardData;
		isBigReward = bigReward;
		m_objCellIconCircle.Value = !isBigReward;
		m_objBigItem.Value = isBigReward;
		if (!isBigReward)
		{
			CellIconCircle.CellIconCircleParams param = new CellIconCircle.CellIconCircleParams
			{
				itemType = rewardData.itemType,
				itemId = rewardData.itemId,
				itemNum = rewardData.itemNum,
				hideReduceNum = true
			};
			iconCircle.SetGeneralContent(rewardData.itemType, rewardData.itemId, param);
			iconCircle.SetFixedNum();
		}
		switch (state)
		{
		case JourneyStarState.Normal:
			m_objClaimable.Value = false;
			m_objImgTrue.Value = false;
			m_darkItem.ResetColors();
			break;
		case JourneyStarState.Reward:
			if (!isBigReward)
			{
				m_objClaimable.Value = true;
			}
			else
			{
				m_objClaimable.Value = true;
				m_objImgTrue.Value = false;
				m_darkItem.ResetColors();
			}
			m_colorImgScoreBg.Value = completedColor;
			m_colorTxtScore.Value = txtCompletedColor;
			break;
		case JourneyStarState.Complete:
			if (!isBigReward)
			{
				iconCircle.RefreshState(CellIconCircle.STATE.CLAIMED);
			}
			m_objImgTrue.Value = true;
			m_objClaimable.Value = false;
			m_darkItem.SetGray();
			m_colorImgScoreBg.Value = completedColor;
			m_colorTxtScore.Value = txtCompletedColor;
			break;
		}
	}

	private void InitVisible()
	{
		maxLength = m_rectImgProgress.rect.width;
	}

	public void SetHasOpenSoul(bool _hasOpenSoul)
	{
		hasOpenSoul = _hasOpenSoul;
	}

	private void OnClickItem()
	{
		if (isBigReward)
		{
			StarJourneyArgs starJourneyArgs = ClassManager.Get<StarJourneyArgs>();
			if (hasOpenSoul)
			{
				PageStarSoulEssenceSelectOptions pageStarSoulEssenceSelectOptions = ClassManager.Get<PageStarSoulEssenceSelectOptions>();
				pageStarSoulEssenceSelectOptions.itemId = reward.itemId;
				UIManager.Open("pageJourneySoulEssenceSelect", pageStarSoulEssenceSelectOptions);
			}
			else
			{
				starJourneyArgs.itemId = reward.itemId;
				Emit(EStarJourenyTask.SelectBig, (BaseModuleEventArgs)starJourneyArgs);
			}
			return;
		}
		switch (state)
		{
		case JourneyStarState.Normal:
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", reward.itemType, reward.itemId);
			break;
		case JourneyStarState.Reward:
			StoreManager.GetStore<JourneyStore>().ReqAllCurrentPointReward();
			break;
		case JourneyStarState.Complete:
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", reward.itemType, reward.itemId);
			break;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onClickItem.Remove = OnClickItem;
		m_onClickIcon.Remove = OnClickItem;
		m_onClickIconBig.Remove = OnClickItem;
	}
}
