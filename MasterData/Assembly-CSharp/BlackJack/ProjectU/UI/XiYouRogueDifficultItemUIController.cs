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

	public void UpdatePanelInfo(ConfigDataXiyouDifficultyEffectInfo _1, bool _1)
	{
		m_button.interactable = _1;
		DifficultConfId = _1?.ID ?? 0;
		if (_1 != null)
		{
			m_difficultTxt.text = _1.Name;
			m_descTxt.text = _1.Desc;
			m_unlockTxt.text = _1.UnlcokDesc;
			int redpointMaxDifficult = XiYouRogueEnterUIUtil.GetRedpointMaxDifficult();
			m_new.SetActiveSafely(_1.ID > redpointMaxDifficult && _1.ID <= XiYouRogueEnterUIUtil.MaxUnlockDifficultID);
		}
	}

	public void UpdateSelectState(int _1)
	{
		string text;
		if (DifficultConfId > XiYouRogueEnterUIUtil.MaxUnlockDifficultID)
		{
			text = "Gray";
		}
		else
		{
			text = ((_1 == DifficultConfId) ? "Selected" : "Normal");
		}
		m_mainStateCtrl.SetToUIStateExtra(text);
	}

	private void OnClick()
	{
		m_new.SetActiveSafely(_1: false);
		if (OnSelectEventCallBack != null)
		{
			OnSelectEventCallBack(DifficultConfId);
		}
	}
}
