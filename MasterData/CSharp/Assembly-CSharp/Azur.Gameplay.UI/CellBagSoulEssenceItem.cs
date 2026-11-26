using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellBagSoulEssenceItem : CellJourneySoulEssenceItem
{
	protected new const string TXT_CUT_NUM = "txtCutNum";

	protected new const string TXT_CUR_MAX_STAR = "txtCurMaxStar";

	protected new const string ACTIVE_CARD_INFO = "activeCardInfo";

	protected new const string IMG_CARD = "imgCard";

	protected new const string ON_CLICK_CARD = "onClickCard";

	protected const string RAW_IMG_UN_SELECT1 = "rawImgUnSelect1";

	protected new const string RAW_IMG_SELECT = "rawImgSelect";

	protected new const string ACTIVE_UN_SELECT = "activeUnSelect";

	protected new const string ACTIVE_SELECT = "activeSelect";

	protected new const string SELECT_GO_RECEIVE = "select_go_receive";

	protected new const string OBJ_CARD_INFO = "obj_cardInfo";

	protected new const string SELECT_TXT_RECEIVE = "select_txt_receive";

	protected const string GO_NARROW = "go_narrow";

	protected const string GO_WIDE = "go_wide";

	protected const string RAW_IMG_UN_SELECT2 = "rawImgUnSelect2";

	protected const string BTN_GAMEPAD = "btn_gamepad";

	protected new LTextMeshProUGUIBinderWrap<string> m_txtCutNum;

	protected new LTextMeshProUGUIBinderWrap<string> m_txtCurMaxStar;

	protected new GameObjectBinderWrapBool m_activeCardInfo;

	protected new LImageBinderWrap<string> m_imgCard;

	protected new LButtonBinderWrap<UnityAction> m_onClickCard;

	protected LRawImageBinderWrap<string> m_rawImgUnSelect1;

	protected new LRawImageBinderWrap<string> m_rawImgSelect;

	protected new GameObjectBinderWrapBool m_activeUnSelect;

	protected new GameObjectBinderWrapBool m_activeSelect;

	protected new GameObjectBinderWrapBool m_selectGoReceive;

	protected new GameObjectBinderWrapBool m_objCardInfo;

	protected new LTextMeshProUGUIBinderWrap<string> m_selectTxtReceive;

	protected GameObjectBinderWrapBool m_goNarrow;

	protected GameObjectBinderWrapBool m_goWide;

	protected LRawImageBinderWrap<string> m_rawImgUnSelect2;

	protected LButtonBinderWrap<UnityAction> m_btnGamepad;

	protected new const string CELL_JOURNEY_SOUL_ESSENCE_ITEM = "cellJourneySoulEssenceItem";

	protected new const string ANIM_SHOW = "animShow";

	protected new const string ANIM_HOVER = "animHover";

	protected new const string ANIM_SELECT = "animSelect";

	protected new const string OBJ_SELECT = "objSelect";

	protected new const string ANIM_ROOT = "anim_root";

	protected new LAdaptiveSelectionItem m_cellJourneySoulEssenceItem;

	protected new Animation m_animShow;

	protected new Animator m_animHover;

	protected new Animation m_animSelect;

	protected new RectTransform m_objSelect;

	protected new Animation m_animRoot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellJourneySoulEssenceItem = bind.GetComponent<LAdaptiveSelectionItem>("cellJourneySoulEssenceItem");
		m_animShow = bind.GetComponent<Animation>("animShow");
		m_animHover = bind.GetComponent<Animator>("animHover");
		m_animSelect = bind.GetComponent<Animation>("animSelect");
		m_objSelect = bind.GetComponent<RectTransform>("objSelect");
		m_animRoot = bind.GetComponent<Animation>("anim_root");
		m_txtCutNum = new LTextMeshProUGUIBinderWrap<string>("txtCutNum", bind);
		m_txtCurMaxStar = new LTextMeshProUGUIBinderWrap<string>("txtCurMaxStar", bind);
		m_activeCardInfo = new GameObjectBinderWrapBool("activeCardInfo", bind);
		m_imgCard = new LImageBinderWrap<string>("imgCard", bind);
		m_onClickCard = new LButtonBinderWrap<UnityAction>("onClickCard", bind);
		m_rawImgUnSelect1 = new LRawImageBinderWrap<string>("rawImgUnSelect1", bind);
		m_rawImgSelect = new LRawImageBinderWrap<string>("rawImgSelect", bind);
		m_activeUnSelect = new GameObjectBinderWrapBool("activeUnSelect", bind);
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_selectGoReceive = new GameObjectBinderWrapBool("select_go_receive", bind);
		m_objCardInfo = new GameObjectBinderWrapBool("obj_cardInfo", bind);
		m_selectTxtReceive = new LTextMeshProUGUIBinderWrap<string>("select_txt_receive", bind);
		m_goNarrow = new GameObjectBinderWrapBool("go_narrow", bind);
		m_goWide = new GameObjectBinderWrapBool("go_wide", bind);
		m_rawImgUnSelect2 = new LRawImageBinderWrap<string>("rawImgUnSelect2", bind);
		m_btnGamepad = new LButtonBinderWrap<UnityAction>("btn_gamepad", bind);
	}

	public void InitData(RewardData reward, bool isWide = false)
	{
		m_activeSelect.Value = false;
		int num = (m_cacheSoulEssenceId = reward.itemId);
		m_goNarrow.Value = !isWide;
		m_goWide.Value = isWide;
		if (isWide)
		{
			SelectionItem.SetNormalWidth = SelectionItem.GetSelectWidth;
		}
		TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(num);
		string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
		m_imgCard.Value = avatarTexture;
		if (tpl.soulessenceSelectPic != null && tpl.soulessenceSelectPic.Length >= 2)
		{
			m_rawImgSelect.Value = tpl.soulessenceSelectPic[0];
			m_rawImgUnSelect1.Value = tpl.soulessenceSelectPic[1];
			m_rawImgUnSelect2.Value = tpl.soulessenceSelectPic[1];
		}
		int soulEssenceNum = AzurWorld.SoulEssenceMgr.getSoulEssenceNum((uint)num);
		m_txtCutNum.Value = ZString.Format(TDWordsTable.GetValue("ui_battlepass_choose_soulessence_owned"), soulEssenceNum.ToString());
		int num2 = Mathf.Max(AzurWorld.SoulEssenceMgr.GetSoulEssenceMaxStar((uint)num) - 1, 0);
		m_txtCurMaxStar.Value = ZString.Format(TDWordsTable.GetValue("ui_battlepass_choose_soulessence_star"), num2.ToString());
		m_objCardInfo.Value = false;
	}

	public override void Created()
	{
		base.Created();
		m_btnGamepad.Add = OnClickGamepad;
	}

	public override void OnClose()
	{
		m_btnGamepad.Remove = OnClickGamepad;
		base.OnClose();
	}

	private void OnClickGamepad()
	{
		if (InputManager.IsEnableGamePad)
		{
			m_cellJourneySoulEssenceItem.OnPointerClick(null);
		}
	}
}
