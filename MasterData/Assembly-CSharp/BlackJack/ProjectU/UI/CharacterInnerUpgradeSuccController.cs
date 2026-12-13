using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterInnerUpgradeSuccController : UIControllerBase
{
	private ConfigDataInnerPowerUnitInfo m_InnerInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx ClickButton;

	[AutoBind("./FontImageNew/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text InnerTypeText;

	[AutoBind("./TextGroupNew/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text Text1;

	[AutoBind("./TextGroupNew/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text Text2;

	[AutoBind("./FontImageNew/GlowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image InnerImage1;

	[AutoBind("./FontImageNew/GlowImage (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Image InnerImage2;

	private event Action<ConfigDataInnerPowerUnitInfo> OnSuccessPanelClose;

	protected override void OnBindFiledsCompleted()
	{
		SetButtonClickListener("ClickButton", delegate
		{
			ClosePanel();
		});
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1, ConfigDataInnerPowerUnitInfo _1, Action<ConfigDataInnerPowerUnitInfo> _1)
	{
		OnSuccessPanelClose = _1;
		gameObject.SetActiveSafely(_1: true);
		StateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
		});
		if (_1 != null)
		{
			InnerPowerType innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(_1, _1);
			InnerImage1.SetColorSafely(CharacterInnerUIUtil.TypeGrowColors[(int)(innerPowerType - 1)]);
			InnerImage2.SetColorSafely(CharacterInnerUIUtil.TypeGrowColors[(int)(innerPowerType - 1)]);
			m_InnerInfo = _1;
			InnerTypeText.SetTextSafely(CharacterInnerUIUtil.TypeStrs[(int)(CharacterInnerUIUtil.GetInnerPowerType(_1, _1) - 1)]);
			int innerLevel = CharacterInnerUIUtil.GetInnerLevel(_1, _1);
			int num = ((_1 != null) ? (CharacterInnerUIUtil.GetInnerLevel(_1, _1) - 1) : (innerLevel - 1));
			Text2.SetTextSafely(innerLevel.ToString());
			Text1.SetTextSafely(num.ToString());
		}
	}

	private IEnumerator AutoClosePanel(int _1)
	{
		while (_1 > 0)
		{
			yield return new WaitForEndOfFrame();
			_1--;
		}
		if (OnSuccessPanelClose != null)
		{
			OnSuccessPanelClose(m_InnerInfo);
		}
		yield return new WaitForEndOfFrame();
		gameObject.SetActive(value: false);
	}

	private void ClosePanel()
	{
		if (OnSuccessPanelClose != null)
		{
			OnSuccessPanelClose(m_InnerInfo);
		}
		gameObject.SetActive(value: false);
	}
}
