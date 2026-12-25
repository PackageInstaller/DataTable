using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUICenterSkillItem : UIControllerBase
{
	public CharacterStargazingStepInfo m_stepInfo;

	public Action<DesitnyUICenterSkillItem> OnSelAction;

	public Action<DesitnyUICenterSkillItem> OnCarryAction;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./FxGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fxUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSel;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./CarryIcon", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCarry;

	[AutoBind("./AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLv;

	protected override void OnBindFiledsCompleted()
	{
		m_btnSel.AddClickListener(OnSel);
		m_btnCarry.AddClickListener(OnCarry);
		base.OnBindFiledsCompleted();
	}

	public void Show(int p1, CharacterStargazingStepInfo p2)
	{
		m_stepInfo = p2;
		m_btnCarry.SetActiveSafely(p2: false);
		m_txtLv.SetTextSafely(p2.Level.ToString());
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2.StepId);
		if (configDataCharacterStargazingStepInfo != null)
		{
			m_imgIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterStargazingStepInfo.Icon));
		}
	}

	public void Select(bool p1, bool p2 = false)
	{
		if (p1)
		{
			m_commonUIState.SetToUIStateExtra("Selected");
			m_btnCarry.SetActiveSafely(p2);
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Unselected");
			m_btnCarry.SetActiveSafely(p2: false);
		}
	}

	public void OnSel()
	{
		if (OnSelAction != null)
		{
			OnSelAction(this);
		}
	}

	public void OnCarry()
	{
		if (OnCarryAction != null)
		{
			OnCarryAction(this);
		}
	}

	public void OnUpgrade()
	{
		m_fxUIState.SetActiveSafely(p2: false);
		m_fxUIState.SetToUIStateExtra("Show");
	}
}
