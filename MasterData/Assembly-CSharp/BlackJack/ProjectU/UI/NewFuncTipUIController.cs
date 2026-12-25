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

	public void UpdateView(GameFunctionType p1)
	{
		m_contentText.text = GetFuncName(p1);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			actionOnShowEnd();
		});
	}

	private string GetFuncName(GameFunctionType p1)
	{
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo())
		{
			if (item.Value.GameFunctionType == p1)
			{
				return ConfigDataUtils._0024Shb(item.Value.NameStrKey);
			}
		}
		return string.Empty;
	}
}
