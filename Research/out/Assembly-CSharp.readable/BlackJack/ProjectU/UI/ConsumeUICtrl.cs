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

	public void Show(BagItem p1, bool p2, int p3)
	{
		if (p1 == null)
		{
			mCostTxt.text = "";
			muiBtnStateCtrl.SetToUIStateExtra("Grey");
			if (p3 > 0)
			{
				mUnLoadBtn.SetActiveSafely(p2: true);
				mBtn.SetActiveSafely(p2: false);
			}
			else
			{
				mUnLoadBtn.SetActiveSafely(p2: false);
				mBtn.SetActiveSafely(p2: true);
			}
			return;
		}
		mBtn.SetActiveSafely(p2: true);
		mUnLoadBtn.SetActiveSafely(p2: false);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.m_itemId);
		_ = GameManager.Instance.PlayerContext;
		string text = UIUtility.AddColorTag(configDataEnchantmentScrollInfo.MoneyCost.ToString(), Color.white);
		if (!p2 || !GameStaticVar.gamePlayer._0024RkD(CurrencyType.CurrencyType_Gold, configDataEnchantmentScrollInfo.MoneyCost))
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
