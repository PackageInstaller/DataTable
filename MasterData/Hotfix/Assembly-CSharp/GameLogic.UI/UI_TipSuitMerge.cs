using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_TipSuitMerge : UIBase
{
	[Header("转移属性")]
	public UILabel uiLabel_extraKey;

	public UILabel uiLabel_extraValue;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TipMergeResult_RefreshExtraAttr>(CallBack_RefreshExtraAttr);
		_ctrl_tip = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tips>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_tip.RP_GetSuitMergeResult();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TipMergeResult_RefreshExtraAttr>(CallBack_RefreshExtraAttr);
	}

	public void CB_Close()
	{
		closeMe();
	}

	private void CallBack_RefreshExtraAttr(List<VecInt2> oldAttrs, List<VecInt2> newAttrs)
	{
		if (newAttrs == null || newAttrs.Count == 0)
		{
			return;
		}
		for (int i = 0; i < newAttrs.Count; i++)
		{
			if (oldAttrs != null)
			{
				bool flag = false;
				for (int j = 0; j < oldAttrs.Count; j++)
				{
					if (oldAttrs.get_Item(j).x == newAttrs.get_Item(i).x)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					uiLabel_extraKey.text = GLMisc.GetAttributeTitle(newAttrs.get_Item(i).x);
					uiLabel_extraValue.text = GLMisc.GetAttributeValueText(newAttrs.get_Item(i).x, newAttrs.get_Item(i).y);
					break;
				}
				continue;
			}
			uiLabel_extraKey.text = GLMisc.GetAttributeTitle(newAttrs.get_Item(i).x);
			uiLabel_extraValue.text = GLMisc.GetAttributeValueText(newAttrs.get_Item(i).x, newAttrs.get_Item(i).y);
			break;
		}
	}
}
