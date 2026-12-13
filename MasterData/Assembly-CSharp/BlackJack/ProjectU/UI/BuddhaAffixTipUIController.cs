using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaAffixTipUIController : UIControllerBase
{
	private int m_affixId;

	private BuddhaAffixItemUIController m_affixCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/BuffDummy/BuffItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixItem;

	[AutoBind("./Detail/ConditionScrollView/Viewport/Content/DescTextItem", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_affixDescTxt;

	[AutoBind("./Detail/ConditionUnlock", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCtrl;

	[AutoBind("./Detail/ConditionUnlock/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyBtn;

	[AutoBind("./Detail/ConditionUnlock/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_consumeImage;

	[AutoBind("./Detail/ConditionUnlock/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Detail/ConditionUnlock/ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_priceTxt;

	public event Action<int> EventOnBuyAffixBySupport;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyBtn.onClick.AddListener(OnBuyBtnClick);
		m_affixCtrl = GameObjectUtility.AddControllerToGameObject<BuddhaAffixItemUIController>(m_affixItem);
	}

	public void ShowAffix(int _1, int _1, BuddhaParameterComp _1)
	{
		gameObject.SetActiveSafely(_1: true);
		m_affixId = _1;
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo == null)
		{
			return;
		}
		BuddhaUnitInfo buddhaInfo = BuddhaUIUtil.GetBuddhaInfo(_1);
		bool flag = null == _1 || _1.IsAffixUnlockDepend(m_affixId);
		m_affixCtrl.SetAffixInfoForTipUI(_1, _1, _1);
		m_affixDescTxt.text = ConfigDataUtils._0024kGb(configDataBuddhaAffixInfo.BuddhaAffixInfoStrKey);
		bool flag2 = configDataBuddhaAffixInfo.Price <= 0 || !flag;
		m_itemCtrl.SetToUIStateExtra(flag2 ? "Level" : "Buy");
		if (flag2)
		{
			string text = ((!flag) ? ConfigDataUtils._0024lGb(8023) : string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BuddhaTips1), configDataBuddhaAffixInfo.UnlockScore));
			m_levelTxt.text = text;
			return;
		}
		string format = "<color=#FF0000FF>{0}</color>";
		string format2 = "<color=#FFEFDDFF>{0}</color>";
		m_priceTxt.text = ((buddhaInfo != null && buddhaInfo.SupportPoint >= configDataBuddhaAffixInfo.Price) ? string.Format(format2, configDataBuddhaAffixInfo.Price) : string.Format(format, configDataBuddhaAffixInfo.Price));
		ConfigDataItemInfo buddhaSurportItemCnf = BuddhaUIUtil.GetBuddhaSurportItemCnf(BuddhaUIUtil.GetBuddhaCityConfig(_1).ID);
		if (buddhaSurportItemCnf != null)
		{
			m_consumeImage.sprite = AssetUtility.GetSprite(buddhaSurportItemCnf.ItemIcon);
		}
	}

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	private void OnBuyBtnClick()
	{
		if (EventOnBuyAffixBySupport != null)
		{
			EventOnBuyAffixBySupport(m_affixId);
		}
	}
}
