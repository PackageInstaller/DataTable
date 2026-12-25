using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueDifficultItemUIController : UIControllerBase
{
	public Action<int> OnSelectEventCallBack;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTxt;

	[AutoBind("./RightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./LeftGroup/BG/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultTxt;

	[AutoBind("./NewText", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_new;

	public int DifficultConfId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.OnClick.AddListener(OnClick);
	}

	public void UpdatePanelInfo(ConfigDataXiyouDifficultyEffectInfo p1, bool p2)
	{
		m_button.interactable = p2;
		DifficultConfId = p1?.ID ?? 0;
		if (p1 != null)
		{
			m_difficultTxt.text = p1.Name;
			m_descTxt.text = p1.Desc;
			m_unlockTxt.text = p1.UnlcokDesc;
			int redpointMaxDifficult = XiYouRogueEnterUIUtil.GetRedpointMaxDifficult();
			m_new.SetActiveSafely(p1.ID > redpointMaxDifficult && p1.ID <= XiYouRogueEnterUIUtil.MaxUnlockDifficultID);
		}
	}

	public void UpdateSelectState(int p1)
	{
		string p2;
		if (DifficultConfId > XiYouRogueEnterUIUtil.MaxUnlockDifficultID)
		{
			p2 = "Gray";
		}
		else
		{
			p2 = ((p1 == DifficultConfId) ? "Selected" : "Normal");
		}
		m_mainStateCtrl.SetToUIStateExtra(p2);
	}

	private void OnClick()
	{
		m_new.SetActiveSafely(p2: false);
		if (OnSelectEventCallBack != null)
		{
			OnSelectEventCallBack(DifficultConfId);
		}
	}
}
