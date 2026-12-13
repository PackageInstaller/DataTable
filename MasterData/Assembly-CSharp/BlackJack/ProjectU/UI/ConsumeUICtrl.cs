using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ConsumeUICtrl : UIControllerBase
{
	public CommonItemIconUIController itemCtrl;

	[AutoBind("./EnchantButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController muiBtnStateCtrl;

	[AutoBind("./EnchantButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx mBtn;

	[AutoBind("./UnloadButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx mUnLoadBtn;

	[AutoBind("./CostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text mCostTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Initialize()
	{
	}

	public void Show(BagItem _1, bool _1, int _1)
	{
		if (_1 == null)
		{
			mCostTxt.text = "";
			muiBtnStateCtrl.SetToUIStateExtra("Grey");
			if (_1 > 0)
			{
				mUnLoadBtn.SetActiveSafely(_1: true);
				mBtn.SetActiveSafely(_1: false);
			}
			else
			{
				mUnLoadBtn.SetActiveSafely(_1: false);
				mBtn.SetActiveSafely(_1: true);
			}
			return;
		}
		mBtn.SetActiveSafely(_1: true);
		mUnLoadBtn.SetActiveSafely(_1: false);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		_ = GameManager.Instance.PlayerContext;
		string text = UIUtility.AddColorTag(configDataEnchantmentScrollInfo.MoneyCost.ToString(), Color.white);
		if (!_1 || !GameStaticVar.gamePlayer._0024reD(CurrencyType.CurrencyType_Gold, configDataEnchantmentScrollInfo.MoneyCost))
		{
			text = UIUtility.AddColorTag(configDataEnchantmentScrollInfo.MoneyCost.ToString(), UIUtility.ColorYellow);
			muiBtnStateCtrl.SetToUIStateExtra("Grey");
		}
		else
		{
			muiBtnStateCtrl.SetToUIStateExtra("Normal");
		}
		mCostTxt.text = text;
	}
}
