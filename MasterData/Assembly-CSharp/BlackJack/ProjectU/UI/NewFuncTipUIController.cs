using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewFuncTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/EventNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_contentText;

	public Action actionOnShowEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(GameFunctionType _1)
	{
		m_contentText.text = GetFuncName(_1);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			actionOnShowEnd();
		});
	}

	private string GetFuncName(GameFunctionType _1)
	{
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo())
		{
			if (item.Value.GameFunctionType == _1)
			{
				return ConfigDataUtils._0024MGb(item.Value.NameStrKey);
			}
		}
		return string.Empty;
	}
}
