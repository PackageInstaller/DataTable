using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellNestCoinReward : UIModule
{
	private const string TXT_NAME = "Txt_Name";

	private const string TXT_NUM = "Txt_Num";

	private const string IMG_CURRENCY_ICON = "IMG_CURRENCY_ICON";

	private const string ACTIVE_FX = "activeFx";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LImageBinderWrap<string> m_imgCurrencyIcon;

	private GameObjectBinderWrapBool m_activeFx;

	private const string ANIM_COIN = "anim_Coin";

	private Animation m_animCoin;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animCoin = bind.GetComponent<Animation>("anim_Coin");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("Txt_Name", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("Txt_Num", bind);
		m_imgCurrencyIcon = new LImageBinderWrap<string>("IMG_CURRENCY_ICON", bind);
		m_activeFx = new GameObjectBinderWrapBool("activeFx", bind);
	}

	public override void Created()
	{
		InitCurrencyIcon();
	}

	private void InitCurrencyIcon()
	{
		IReadOnlyList<int> listVal = TDGameTable.GetData("NESTCOOP_CURRENY").listVal;
		if (listVal.Count >= 2)
		{
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(listVal.get_Item(0));
			if (data != null)
			{
				m_imgCurrencyIcon.Value = data.iconSmall[0];
			}
		}
	}

	private void InitData(LangString name, int num)
	{
		SetName(name);
		SetNum(num);
	}

	public void SetName(LangString name)
	{
		if (name != null)
		{
			LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Name");
			if (lTextMeshProUGUI != null)
			{
				lTextMeshProUGUI.SetLangString(name);
			}
		}
	}

	public void SetNum(int num)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Num");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.SetText(num.ToString());
		}
	}

	public void SetActive(bool active)
	{
		gameObject?.SetActive(active);
	}

	public void SetAnimAutoPlay(bool autoPlay)
	{
		m_animCoin.playAutomatically = autoPlay;
		if (!autoPlay)
		{
			m_activeFx.Value = false;
		}
	}
}
