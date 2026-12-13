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

	public override void ShowLoadingUI(Action<bool> _1, object _1 = null, object _1 = null)
	{
		if (!(_1 is ConfigDataBattleLoadingUIInfo configDataBattleLoadingUIInfo))
		{
			m_patternImage1.enabled = true;
			m_patternImage2.enabled = false;
			m_sideGroup.SetActiveSafely(_1: false);
			m_middleGroup.SetActiveSafely(_1: false);
			_1?.Invoke(obj: true);
			return;
		}
		if (configDataBattleLoadingUIInfo.IsShowLoadingMask)
		{
			m_patternImage2.sprite = AssetUtility.GetSprite(configDataBattleLoadingUIInfo.CustomLoadingUI);
			m_patternImage1.enabled = false;
			m_patternImage2.enabled = true;
			m_sideGroup.SetActiveSafely(_1: true);
		}
		else
		{
			m_patternImage1.sprite = AssetUtility.GetSprite(configDataBattleLoadingUIInfo.CustomLoadingUI);
			m_patternImage1.enabled = true;
			m_patternImage2.enabled = false;
			m_sideGroup.SetActiveSafely(_1: false);
		}
		if (configDataBattleLoadingUIInfo.IsShowLoadingText && configDataBattleLoadingUIInfo.TitleLoadingText.Count > 0)
		{
			int num = configDataBattleLoadingUIInfo.TitleLoadingText.get_Item(UnityEngine.Random.Range(0, configDataBattleLoadingUIInfo.TitleLoadingText.Count));
			ConfigDataLoadingTextInfo configDataLoadingTextInfo = ConfigDataLoader.Instance.GetConfigDataLoadingTextInfo(num);
			if (configDataLoadingTextInfo != null)
			{
				m_titleText.text = ConfigDataUtils._0024MGb(configDataLoadingTextInfo.LoadingTitleTextStrKey);
				m_descText.text = ConfigDataUtils._0024MGb(configDataLoadingTextInfo.LoadingDescTextStrKey);
			}
			m_middleGroup.SetActiveSafely(_1: true);
		}
		else
		{
			m_middleGroup.SetActiveSafely(_1: false);
		}
		m_root.SetActiveSafely(_1: true);
		m_mainUIState.SetToUIStateExtra("Show", _1: false, _1: false, _1);
	}

	public override void HideLoadingUI(Action<bool> _1)
	{
		m_mainUIState.SetToUIStateExtra("Close", _1: false, _1: false, _1);
	}
}
