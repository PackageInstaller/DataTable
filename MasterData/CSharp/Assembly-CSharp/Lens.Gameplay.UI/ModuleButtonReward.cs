using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleButtonReward : UIModule
{
	private const string GO_REWARD_BG = "go_rewardBg";

	private const string GO_NUM_BG = "go_numBg";

	private const string GO_REWARD_NUM = "go_rewardNum";

	private const string GO_ROME_NUM = "go_romeNum";

	private const string TXT_REWARD_NUM = "txt_rewardNum";

	private const string TXT_ROME_NUM = "txt_romeNum";

	private const string IMG_BOX = "img_Box";

	private const string IMG_STAR = "img_Star";

	private const string BTN_HIT = "btn_hit";

	private GameObjectBinderWrapBool m_goRewardBg;

	private GameObjectBinderWrapBool m_goNumBg;

	private GameObjectBinderWrapBool m_goRewardNum;

	private GameObjectBinderWrapBool m_goRomeNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtRewardNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtRomeNum;

	private LImageBinderWrap<string> m_imgBox;

	private LImageBinderWrap<string> m_imgStar;

	private LButtonBinderWrap<UnityAction> m_btnHit;

	private const string REWARDS_TIP_BTN_B = "rewardsTipBtn_B";

	private const string REDDOT_SMALL = "reddotSmall";

	private Animator m_rewardsTipBtnB;

	private RectTransform m_reddotSmall;

	private string rewardBox_HasReward = "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_box_01.png";

	private string rewardBox_NoReward = "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_box_02.png";

	private string rewardStar_HasReward = "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_Star_01.png";

	private string rewardStar_NoReward = "UI/Atlas/EntrustTask/tex_dungeonentrust_icon_bx_Star_02.png";

	private ModuleButtonRewardParams m_params;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardsTipBtnB = bind.GetComponent<Animator>("rewardsTipBtn_B");
		m_reddotSmall = bind.GetComponent<RectTransform>("reddotSmall");
		m_goRewardBg = new GameObjectBinderWrapBool("go_rewardBg", bind);
		m_goNumBg = new GameObjectBinderWrapBool("go_numBg", bind);
		m_goRewardNum = new GameObjectBinderWrapBool("go_rewardNum", bind);
		m_goRomeNum = new GameObjectBinderWrapBool("go_romeNum", bind);
		m_txtRewardNum = new LTextMeshProUGUIBinderWrap<string>("txt_rewardNum", bind);
		m_txtRomeNum = new LTextMeshProUGUIBinderWrap<string>("txt_romeNum", bind);
		m_imgBox = new LImageBinderWrap<string>("img_Box", bind);
		m_imgStar = new LImageBinderWrap<string>("img_Star", bind);
		m_btnHit = new LButtonBinderWrap<UnityAction>("btn_hit", bind);
	}

	public override void Created()
	{
		InitFields();
		BindUIEvents();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		UnBindRed();
	}

	public override void Destroy()
	{
		base.Destroy();
		UnBindRed();
	}

	private void InitFields()
	{
	}

	private void BindUIEvents()
	{
		m_btnHit.Add = OnClickReward;
	}

	public void RefreshByData(ModuleButtonRewardParams param)
	{
		m_params = param;
		RefreshUI();
		BindRed();
	}

	private void RefreshUI()
	{
		bool canReward = m_params.canReward;
		m_goNumBg.Value = !canReward;
		m_goRewardBg.Value = canReward;
		m_rewardsTipBtnB.SetBool("full", canReward);
		m_imgBox.Value = (canReward ? rewardBox_HasReward : rewardBox_NoReward);
		m_imgStar.Value = (canReward ? rewardStar_HasReward : rewardStar_NoReward);
		if (!canReward)
		{
			m_txtRewardNum.Value = $"{m_params.receivedNum}/{m_params.allNum}";
		}
	}

	private void OnClickReward()
	{
		m_params?.clickCallback();
	}

	private void BindRed()
	{
		if (!string.IsNullOrEmpty(m_params.reddotKey))
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(m_params.reddotKey, new RedDotRenderConfig(m_reddotSmall.gameObject));
		}
	}

	private void UnBindRed()
	{
		if (!string.IsNullOrEmpty(m_params.reddotKey))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_params.reddotKey);
		}
	}
}
