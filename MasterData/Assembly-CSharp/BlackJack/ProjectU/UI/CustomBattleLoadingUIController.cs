using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CustomBattleLoadingUIController : LoadingUIController
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./PatternImage1", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_patternImage1;

	[AutoBind("./PatternImage2", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_patternImage2;

	[AutoBind("./SideGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_sideGroup;

	[AutoBind("./MiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_middleGroup;

	[AutoBind("./MiddleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	[AutoBind("./MiddleGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	public override void ShowLoadingUI(Action<bool> p1, object p2 = null, object p3 = null)
	{
		if (!(p2 is ConfigDataBattleLoadingUIInfo configDataBattleLoadingUIInfo))
		{
			m_patternImage1.enabled = true;
			m_patternImage2.enabled = false;
			m_sideGroup.SetActiveSafely(p2: false);
			m_middleGroup.SetActiveSafely(p2: false);
			p1?.Invoke(obj: true);
			return;
		}
		if (configDataBattleLoadingUIInfo.IsShowLoadingMask)
		{
			m_patternImage2.sprite = AssetUtility.GetSprite(configDataBattleLoadingUIInfo.CustomLoadingUI);
			m_patternImage1.enabled = false;
			m_patternImage2.enabled = true;
			m_sideGroup.SetActiveSafely(p2: true);
		}
		else
		{
			m_patternImage1.sprite = AssetUtility.GetSprite(configDataBattleLoadingUIInfo.CustomLoadingUI);
			m_patternImage1.enabled = true;
			m_patternImage2.enabled = false;
			m_sideGroup.SetActiveSafely(p2: false);
		}
		if (configDataBattleLoadingUIInfo.IsShowLoadingText && configDataBattleLoadingUIInfo.TitleLoadingText.Count > 0)
		{
			int p4 = configDataBattleLoadingUIInfo.TitleLoadingText.get_Item(UnityEngine.Random.Range(0, configDataBattleLoadingUIInfo.TitleLoadingText.Count));
			ConfigDataLoadingTextInfo configDataLoadingTextInfo = ConfigDataLoader.Instance.GetConfigDataLoadingTextInfo(p4);
			if (configDataLoadingTextInfo != null)
			{
				m_titleText.text = ConfigDataUtils._0024Shb(configDataLoadingTextInfo.LoadingTitleTextStrKey);
				m_descText.text = ConfigDataUtils._0024Shb(configDataLoadingTextInfo.LoadingDescTextStrKey);
			}
			m_middleGroup.SetActiveSafely(p2: true);
		}
		else
		{
			m_middleGroup.SetActiveSafely(p2: false);
		}
		m_root.SetActiveSafely(p2: true);
		m_mainUIState.SetToUIStateExtra("Show", p2: false, p3: false, p1);
	}

	public override void HideLoadingUI(Action<bool> p1)
	{
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: false, p1);
	}
}
