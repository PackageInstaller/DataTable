using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_TipSuitUpgrade : UIBase
{
	[Header("等级")]
	public UILabel uiLabel_levelOri;

	public UILabel uiLabel_levelAft;

	[Header("主属性")]
	public UILabel uiLabel_mainKeyOri;

	public UILabel uiLabel_mainValueOri;

	public UILabel uiLabel_mainValueAft;

	[Header("副属性")]
	public UILabel[] arrLabel_extraKeyOri = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraValueOri = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraValueAft = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_to = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_new = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_extraAttr = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	private Ctrl_Tips _ctrl_tip;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TipUpgradeResult_RefreshLevel>(CallBack_RefreshLevel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TipUpgradeResult_RefreshMainAttr>(CallBack_RefreshMainAttr);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TipUpgradeResult_RefreshExtraAttr>(CallBack_RefreshExtraAttr);
		_ctrl_tip = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tips>();
		_ctrl_tip.RP_GetSuitUpgradeResult();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TipUpgradeResult_RefreshLevel>(CallBack_RefreshLevel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TipUpgradeResult_RefreshMainAttr>(CallBack_RefreshMainAttr);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TipUpgradeResult_RefreshExtraAttr>(CallBack_RefreshExtraAttr);
	}

	public void CB_Close()
	{
		closeMe();
	}

	private void CallBack_RefreshLevel(int ori, int aft)
	{
		uiLabel_levelOri.text = ori.ToString();
		uiLabel_levelAft.text = aft.ToString();
	}

	private void CallBack_RefreshMainAttr(VecInt2 ori, VecInt2 aft)
	{
		if (!ori.Equals(VecInt2.zero))
		{
			uiLabel_mainKeyOri.text = GLMisc.GetAttributeTitle(ori.x);
			uiLabel_mainValueOri.text = GLMisc.GetAttributeValueText(ori.x, ori.y);
		}
		else
		{
			uiLabel_mainKeyOri.text = string.Empty;
			uiLabel_mainValueOri.text = string.Empty;
		}
		if (!aft.Equals(VecInt2.zero))
		{
			if (!ori.Equals(VecInt2.zero) && ori.x == aft.x)
			{
				if (ori.y < aft.y)
				{
					uiLabel_mainValueAft.text = GLMisc.GetAttributeValueText(aft.x, aft.y);
				}
				else if (ori.y > aft.y)
				{
					uiLabel_mainValueAft.text = GLMisc.GetAttributeValueText(aft.x, aft.y);
				}
				else
				{
					uiLabel_mainValueAft.text = GLMisc.GetAttributeValueText(aft.x, aft.y);
				}
			}
			else
			{
				uiLabel_mainValueAft.text = GLMisc.GetAttributeValueText(aft.x, aft.y);
			}
		}
		else
		{
			uiLabel_mainValueAft.text = string.Empty;
		}
	}

	private void CallBack_RefreshExtraAttr(List<VecInt2> ori, List<VecInt2> aft)
	{
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (i < aft.Count)
			{
				GLMisc.SetActive(arrObj_extraAttr[i], in_enable: true);
				if (i < ori.Count && ori.get_Item(i).y > 0)
				{
					arrLabel_extraKeyOri[i].text = GLMisc.GetAttributeTitle(ori.get_Item(i).x);
					arrLabel_extraValueOri[i].text = GLMisc.GetAttributeValueText(ori.get_Item(i).x, ori.get_Item(i).y);
					GLMisc.SetActive(arrObj_new[i], in_enable: false);
					if (ori.get_Item(i).y == aft.get_Item(i).y)
					{
						arrLabel_extraValueAft[i].text = string.Empty;
						GLMisc.SetActive(arrObj_to[i], in_enable: false);
					}
					else
					{
						arrLabel_extraValueAft[i].text = GLMisc.GetAttributeValueText(aft.get_Item(i).x, aft.get_Item(i).y);
						GLMisc.SetActive(arrObj_to[i], in_enable: true);
					}
				}
				else
				{
					arrLabel_extraKeyOri[i].text = GLMisc.GetAttributeTitle(aft.get_Item(i).x);
					arrLabel_extraValueOri[i].text = GLMisc.GetAttributeValueText(aft.get_Item(i).x, aft.get_Item(i).y);
					GLMisc.SetActive(arrObj_new[i], in_enable: true);
					arrLabel_extraValueAft[i].text = string.Empty;
					GLMisc.SetActive(arrObj_to[i], in_enable: false);
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_extraAttr[i], in_enable: false);
			}
		}
	}
}
