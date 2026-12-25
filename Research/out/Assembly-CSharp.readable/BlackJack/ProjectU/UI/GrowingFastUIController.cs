using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class GrowingFastUIController : UIControllerBase
{
	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIState;

	[AutoBind("./Root/DescGroup/DescTitleText1/DescTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_growingFastLevelText;

	[AutoBind("./Root/DescGroup/TextGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_growingFastDescText;

	[AutoBind("./Root/DescGroup/DescTitleText2/DescTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_growingBuffLevelText;

	[AutoBind("./Root/DescGroup/ScrollTextGroup5/ViewPort/TextGroup5/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_growingBuffDescText;

	public void CloseGrowingFastUI(Action p1 = null)
	{
		m_commonUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void UpdateInfoAndShow()
	{
		NoviceSpeedBuffInfo noviceSpeedBuffInfo = GameStaticVar.gamePlayer._0024KkD();
		if (noviceSpeedBuffInfo != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(noviceSpeedBuffInfo.SrcActivityId);
			if (configDataOperationalActivityInfo != null)
			{
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_NoviceSpeedLevel);
				m_growingFastLevelText.text = string.Format(format, configDataOperationalActivityInfo.OperationalActivityParms.GetValueSafely(0).P1);
			}
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_NoviceSpeedDetail);
			m_growingFastDescText.text = text.Replace("\\n", "\n");
			m_growingBuffLevelText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_NoviceSpeedBuffLevelText);
			string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_NoviceSpeedBuffDescText);
			m_growingBuffDescText.text = text2.Replace("\\n", "\n");
			m_commonUIState.SetToUIStateExtra("Show");
		}
		else
		{
			CloseGrowingFastUI();
		}
	}

	public void UpdateTime()
	{
	}
}
