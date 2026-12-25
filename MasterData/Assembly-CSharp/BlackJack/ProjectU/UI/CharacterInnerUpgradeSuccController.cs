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
		SetButtonClickListener("ClickButton", (UIControllerBase p1) =>
		{
			ClosePanel();
		});
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, ConfigDataInnerPowerUnitInfo p3, Action<ConfigDataInnerPowerUnitInfo> p4)
	{
		OnSuccessPanelClose = p4;
		gameObject.SetActiveSafely(p2: true);
		StateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
		});
		if (p3 != null)
		{
			InnerPowerType innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(p1, p3);
			InnerImage1.SetColorSafely(CharacterInnerUIUtil.TypeGrowColors[(int)(innerPowerType - 1)]);
			InnerImage2.SetColorSafely(CharacterInnerUIUtil.TypeGrowColors[(int)(innerPowerType - 1)]);
			m_InnerInfo = p3;
			InnerTypeText.SetTextSafely(CharacterInnerUIUtil.TypeStrs[(int)(CharacterInnerUIUtil.GetInnerPowerType(p1, p3) - 1)]);
			int innerLevel = CharacterInnerUIUtil.GetInnerLevel(p1, p3);
			int num = ((p2 != null) ? (CharacterInnerUIUtil.GetInnerLevel(p1, p2) - 1) : (innerLevel - 1));
			Text2.SetTextSafely(innerLevel.ToString());
			Text1.SetTextSafely(num.ToString());
		}
	}

	private IEnumerator AutoClosePanel(int p1)
	{
		while (p1 > 0)
		{
			yield return new WaitForEndOfFrame();
			p1--;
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
