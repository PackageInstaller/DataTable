using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellJourneySoulEssenceItem : UIModule
{
	protected const string TXT_CUT_NUM = "txtCutNum";

	protected const string TXT_CUR_MAX_STAR = "txtCurMaxStar";

	protected const string ACTIVE_CARD_INFO = "activeCardInfo";

	protected const string IMG_CARD = "imgCard";

	protected const string ON_CLICK_CARD = "onClickCard";

	protected const string RAW_IMG_UN_SELECT = "rawImgUnSelect";

	protected const string RAW_IMG_SELECT = "rawImgSelect";

	protected const string ACTIVE_UN_SELECT = "activeUnSelect";

	protected const string ACTIVE_SELECT = "activeSelect";

	protected const string SELECT_GO_RECEIVE = "select_go_receive";

	protected const string OBJ_CARD_INFO = "obj_cardInfo";

	protected const string SELECT_TXT_RECEIVE = "select_txt_receive";

	protected const string GO_RANDOM = "go_Random";

	protected const string CARDGROUP = "cardgroup";

	protected const string ON_CLICK_CARD_GAMEPAD = "onClickCard_GamePad";

	protected LTextMeshProUGUIBinderWrap<string> m_txtCutNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurMaxStar;

	protected GameObjectBinderWrapBool m_activeCardInfo;

	protected LImageBinderWrap<string> m_imgCard;

	protected LButtonBinderWrap<UnityAction> m_onClickCard;

	protected LRawImageBinderWrap<string> m_rawImgUnSelect;

	protected LRawImageBinderWrap<string> m_rawImgSelect;

	protected GameObjectBinderWrapBool m_activeUnSelect;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected GameObjectBinderWrapBool m_selectGoReceive;

	protected GameObjectBinderWrapBool m_objCardInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_selectTxtReceive;

	protected GameObjectBinderWrapBool m_goRandom;

	protected GameObjectBinderWrapBool m_cardgroup;

	protected LButtonBinderWrap<UnityAction> m_onClickCardGamePad;

	protected const string CELL_JOURNEY_SOUL_ESSENCE_ITEM = "cellJourneySoulEssenceItem";

	protected const string ANIM_SHOW = "animShow";

	protected const string ANIM_HOVER = "animHover";

	protected const string ANIM_SELECT = "animSelect";

	protected const string OBJ_SELECT = "objSelect";

	protected const string ANIM_ROOT = "anim_root";

	protected LAdaptiveSelectionItem m_cellJourneySoulEssenceItem;

	protected Animation m_animShow;

	protected Animator m_animHover;

	protected Animation m_animSelect;

	protected RectTransform m_objSelect;

	protected Animation m_animRoot;

	private const string animHoverTrigger = "Highlighted";

	private const string animUnHoverTrigger = "Normal";

	private const string animShowStr = "";

	private const string animSelectStr = "anim_journeysoulessence_item_select_click";

	private const string animUnSelectStr = "anim_journeysoulessence_item_to_unselect";

	private bool isSelected;

	protected int m_cacheSoulEssenceId;

	private LAdaptiveSelectionGroup m_selectionGroup;

	private UIInputActionBinding m_uiInputActionBinding;

	private bool m_hasGamepadButton;

	public LAdaptiveSelectionItem SelectionItem => m_cellJourneySoulEssenceItem;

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
		m_rawImgUnSelect = new LRawImageBinderWrap<string>("rawImgUnSelect", bind);
		m_rawImgSelect = new LRawImageBinderWrap<string>("rawImgSelect", bind);
		m_activeUnSelect = new GameObjectBinderWrapBool("activeUnSelect", bind);
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_selectGoReceive = new GameObjectBinderWrapBool("select_go_receive", bind);
		m_objCardInfo = new GameObjectBinderWrapBool("obj_cardInfo", bind);
		m_selectTxtReceive = new LTextMeshProUGUIBinderWrap<string>("select_txt_receive", bind);
		m_goRandom = new GameObjectBinderWrapBool("go_Random", bind);
		m_cardgroup = new GameObjectBinderWrapBool("cardgroup", bind);
		m_onClickCardGamePad = new LButtonBinderWrap<UnityAction>("onClickCard_GamePad", bind);
	}

	public override void Created()
	{
		m_onClickCard.Add = OnClickCard;
		if (m_onClickCardGamePad.bindData.obj != null)
		{
			m_onClickCardGamePad.Add = OnGamepadFocus;
		}
		m_selectionGroup = gameObject.GetComponentInParent<LAdaptiveSelectionGroup>();
		m_selectionGroup.CenterSelectedItem = InputManager.IsEnableGamePad;
		m_uiInputActionBinding = gameObject.GetComponent<UIInputActionBinding>();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		SelectionItem.RegisterOnSelected(OnSelectionGroupSelected);
		SelectionItem.RegisterOnDeselected(OnSelectionGroupDeselected);
		SelectionItem.RegisterOnHoverEnter(PlayHoverAnim);
		SelectionItem.RegisterOnHoverExit(PlayUnHoverAnim);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onClickCard.Remove = OnClickCard;
		if (m_hasGamepadButton)
		{
			m_onClickCardGamePad.Remove = OnGamepadFocus;
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		SelectionItem.UnregisterOnSelected(OnSelectionGroupSelected);
		SelectionItem.UnregisterOnDeselected(OnSelectionGroupDeselected);
		SelectionItem.UnregisterOnHoverEnter(PlayHoverAnim);
		SelectionItem.UnregisterOnHoverExit(PlayUnHoverAnim);
	}

	public void InitData(RewardData reward)
	{
		m_activeSelect.Value = false;
		int num = (m_cacheSoulEssenceId = reward.itemId);
		m_goRandom.Value = num == 0;
		m_cardgroup.Value = num != 0;
		m_objCardInfo.Value = false;
		if (num == 0)
		{
			m_imgCard.Value = string.Empty;
			m_rawImgSelect.Value = "UI/Texture/SoulessenceSelect/tex_pic_soulessences_select_random.png";
			m_rawImgUnSelect.Value = "UI/Texture/SoulessenceNotSelect/tex_pic_soulessences_notselect_random.png";
			m_txtCutNum.Value = string.Empty;
			m_txtCurMaxStar.Value = string.Empty;
			return;
		}
		TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(num);
		string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
		m_imgCard.Value = avatarTexture;
		if (tpl.soulessenceSelectPic != null && tpl.soulessenceSelectPic.Length >= 2)
		{
			m_rawImgSelect.Value = tpl.soulessenceSelectPic[0];
			m_rawImgUnSelect.Value = tpl.soulessenceSelectPic[1];
		}
		int soulEssenceNum = AzurWorld.SoulEssenceMgr.getSoulEssenceNum((uint)num);
		m_txtCutNum.Value = soulEssenceNum.ToString();
		int num2 = Mathf.Max(AzurWorld.SoulEssenceMgr.GetSoulEssenceMaxStar((uint)num) - 1, 0);
		m_txtCurMaxStar.Value = num2.ToString();
		m_objCardInfo.Value = false;
	}

	public void SetReceive(bool show, string content)
	{
		m_selectGoReceive.Value = show;
		if (show && !string.IsNullOrEmpty(content))
		{
			m_selectTxtReceive.Value = content;
		}
	}

	private void OnClickCard()
	{
		if (m_cacheSoulEssenceId > 0)
		{
			pageSoulEssencePreviewOptions pageSoulEssencePreviewOptions2 = ClassManager.Get<pageSoulEssencePreviewOptions>();
			pageSoulEssencePreviewOptions2.soulEssenceGuid = m_cacheSoulEssenceId;
			UIManager.Open("pageSoulEssencePreview", pageSoulEssencePreviewOptions2);
		}
	}

	private void OnGamepadFocus()
	{
		if (m_selectionGroup != null)
		{
			m_selectionGroup.SelectItem(SelectionItem);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		m_selectionGroup.CenterSelectedItem = InputManager.IsEnableGamePad;
	}

	public void OnSelectionGroupSelected()
	{
		if (m_uiInputActionBinding != null)
		{
			m_uiInputActionBinding.enabled = true;
		}
		PlaySelectAnim();
	}

	public void OnSelectionGroupDeselected()
	{
		if (m_uiInputActionBinding != null)
		{
			m_uiInputActionBinding.enabled = false;
		}
		PlayDeSelectAnim();
	}

	public void PlayShowAnim()
	{
	}

	public void PlaySelectAnim()
	{
		AudioManager.Play("Play_SFX_System_UI_StarJourney_Reward_Click_L1");
		m_objCardInfo.Value = true;
		isSelected = true;
		m_activeUnSelect.Value = false;
		m_activeSelect.Value = true;
		m_animSelect.Play("anim_journeysoulessence_item_select_click");
	}

	public void PlayDeSelectAnim()
	{
		m_objCardInfo.Value = false;
		m_activeUnSelect.Value = true;
		m_animSelect.Play("anim_journeysoulessence_item_to_unselect");
	}

	public void PlayHoverAnim()
	{
		AudioManager.Play("Play_SFX_System_UI_StarJourney_Reward_Hover_L1");
		m_animHover.SetTrigger("Highlighted");
	}

	public void PlayUnHoverAnim()
	{
		m_animHover.SetTrigger("Normal");
	}
}
