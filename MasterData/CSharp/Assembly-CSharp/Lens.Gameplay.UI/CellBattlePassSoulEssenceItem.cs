using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellBattlePassSoulEssenceItem : UIModule
{
	private const string TXT_CUT_NUM = "txtCutNum";

	private const string TXT_CUR_MAX_STAR = "txtCurMaxStar";

	private const string ACTIVE_CARD_INFO = "activeCardInfo";

	private const string IMG_CARD = "imgCard";

	private const string ON_CLICK_SELECT = "onClickSelect";

	private const string ON_CLICK_CARD = "onClickCard";

	private const string RAW_IMG_UN_SELECT = "rawImgUnSelect";

	private const string RAW_IMG_SELECT = "rawImgSelect";

	private const string ACTIVE_UN_SELECT = "activeUnSelect";

	private const string ACTIVE_SELECT = "activeSelect";

	private const string ON_CLICK_UN_SELECT = "onClickUnSelect";

	private LTextMeshProUGUIBinderWrap<string> m_txtCutNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurMaxStar;

	private GameObjectBinderWrapBool m_activeCardInfo;

	private LImageBinderWrap<string> m_imgCard;

	private LButtonBinderWrap<UnityAction> m_onClickSelect;

	private LButtonBinderWrap<UnityAction> m_onClickCard;

	private LRawImageBinderWrap<string> m_rawImgUnSelect;

	private LRawImageBinderWrap<string> m_rawImgSelect;

	private GameObjectBinderWrapBool m_activeUnSelect;

	private GameObjectBinderWrapBool m_activeSelect;

	private LButtonBinderWrap<UnityAction> m_onClickUnSelect;

	private const string ANIM_ROOT = "anim_root";

	private Animation m_animRoot;

	private int m_cacheSoulEssenceId;

	private Action<int> clickItemCallBack;

	private Action<float> animSetScaleCB;

	private bool bIsSelected;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_animRoot = bind.GetComponent<Animation>("anim_root");
		m_txtCutNum = new LTextMeshProUGUIBinderWrap<string>("txtCutNum", bind);
		m_txtCurMaxStar = new LTextMeshProUGUIBinderWrap<string>("txtCurMaxStar", bind);
		m_activeCardInfo = new GameObjectBinderWrapBool("activeCardInfo", bind);
		m_imgCard = new LImageBinderWrap<string>("imgCard", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClickSelect", bind);
		m_onClickCard = new LButtonBinderWrap<UnityAction>("onClickCard", bind);
		m_rawImgUnSelect = new LRawImageBinderWrap<string>("rawImgUnSelect", bind);
		m_rawImgSelect = new LRawImageBinderWrap<string>("rawImgSelect", bind);
		m_activeUnSelect = new GameObjectBinderWrapBool("activeUnSelect", bind);
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_onClickUnSelect = new LButtonBinderWrap<UnityAction>("onClickUnSelect", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClick;
		m_onClickUnSelect.Add = OnClick;
		m_onClickCard.Add = OnClickCard;
	}

	public void InitData(int soulEssenceId, Action<int> clickAction, Action<float> animCallBack)
	{
		m_cacheSoulEssenceId = soulEssenceId;
		clickItemCallBack = clickAction;
		animSetScaleCB = animCallBack;
		TDSoulessence tpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulEssenceId);
		string avatarTexture = TDSoulessenceTable.GetAvatarTexture(ref tpl, 0);
		m_imgCard.Value = avatarTexture;
		int resIdBySoulEssenceId = BattlePassStore.GetResIdBySoulEssenceId(m_cacheSoulEssenceId);
		if (resIdBySoulEssenceId != 0)
		{
			TDBattlePassResource data = TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetData(resIdBySoulEssenceId);
			string[] selectPic = data.selectPic;
			if (selectPic != null && selectPic.Length != 0)
			{
				m_rawImgSelect.Value = data.selectPic[0];
			}
			string[] notselectPic = data.notselectPic;
			if (notselectPic != null && notselectPic.Length != 0)
			{
				m_rawImgUnSelect.Value = data.notselectPic[0];
			}
		}
	}

	public void SetSelected(int soulEssenceId)
	{
		bool flag = soulEssenceId == m_cacheSoulEssenceId;
		m_activeCardInfo.Value = flag;
		m_activeSelect.Value = flag;
		if (flag)
		{
			RefreshCurCardInfos();
		}
		if (flag != bIsSelected)
		{
			bIsSelected = flag;
			PlayRootAnim();
		}
	}

	private void RefreshCurCardInfos()
	{
		int soulEssenceNum = AzurWorld.SoulEssenceMgr.getSoulEssenceNum((uint)m_cacheSoulEssenceId);
		int arg = math.max(AzurWorld.SoulEssenceMgr.GetSoulEssenceMaxStar((uint)m_cacheSoulEssenceId) - 1, 0);
		m_txtCutNum.Value = TDWordsTable.Get("ui_battlepass_choose_soulessence_owned", soulEssenceNum);
		m_txtCurMaxStar.Value = TDWordsTable.Get("ui_battlepass_choose_soulessence_star", arg);
	}

	private void PlayRootAnim()
	{
		m_animRoot.Stop();
		if (bIsSelected)
		{
			m_animRoot.Play("anim_soulessence_item_select");
		}
		else
		{
			m_animRoot.Play("anim_soulessence_item_select_init");
		}
		if (animSetScaleCB != null)
		{
			animSetScaleCB(0.6f);
		}
	}

	private void OnClick()
	{
		clickItemCallBack?.Invoke(m_cacheSoulEssenceId);
	}

	private void OnClickCard()
	{
		BattlePassSoulEssencelPreviewOptions battlePassSoulEssencelPreviewOptions = ClassManager.Get<BattlePassSoulEssencelPreviewOptions>();
		battlePassSoulEssencelPreviewOptions.soulEssenceId = m_cacheSoulEssenceId;
		UIManager.Open("pageBattlePassSoulEssencelPreview", battlePassSoulEssencelPreviewOptions);
	}
}
