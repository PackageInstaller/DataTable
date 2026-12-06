using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_gmItem : UIComponentBase
{
	[Header("标题")]
	public UILabel uiLabel_title;

	[Header("描述")]
	public UILabel uiLabel_desc;

	private Action _callback;

	public override void Reset()
	{
		uiLabel_title.text = string.Empty;
		uiLabel_desc.text = string.Empty;
		_callback = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke();
	}

	public void RefreshData(GMType type)
	{
		switch (type)
		{
		case GMType.AddItem:
			uiLabel_title.text = Localization.Get("CS_AutoExportText21");
			uiLabel_desc.text = "添加金币、体力、钻石等通用道具";
			break;
		case GMType.AddCharacter:
			uiLabel_title.text = Localization.Get("CS_AutoExportText22");
			uiLabel_desc.text = Localization.Get("CS_AutoExportText23");
			break;
		case GMType.Drama:
			uiLabel_title.text = "创建Drama";
			uiLabel_desc.text = "打开对应的DramaAgent文件";
			break;
		case GMType.Scenario:
			uiLabel_title.text = Localization.Get("CS_AutoExportText24");
			uiLabel_desc.text = Localization.Get("CS_AutoExportText25");
			break;
		case GMType.ToDungeon:
			uiLabel_title.text = Localization.Get("CS_AutoExportText26");
			uiLabel_desc.text = Localization.Get("CS_AutoExportText27");
			break;
		case GMType.Promote:
			uiLabel_title.text = Localization.Get("CS_AutoExportText28");
			uiLabel_desc.text = Localization.Get("CS_AutoExportText29");
			break;
		case GMType.System:
			uiLabel_title.text = Localization.Get("CS_AutoExportText30");
			uiLabel_desc.text = Localization.Get("CS_AutoExportText31");
			break;
		case GMType.Self:
			uiLabel_title.text = Localization.Get("CS_AutoExportText32");
			uiLabel_desc.text = "自定义GM";
			break;
		case GMType.OutError:
			uiLabel_title.text = "脱离卡死";
			uiLabel_desc.text = "脱离卡死";
			break;
		case GMType.HoldUpTest:
			uiLabel_title.text = "HoldUp打开界面测试";
			break;
		case GMType.Voice:
			uiLabel_title.text = "切换语音";
			uiLabel_desc.text = "切换不同语言声音";
			break;
		}
		_callback = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UI_OpenGMSubPage>()?.Invoke(type);
		};
	}
}
