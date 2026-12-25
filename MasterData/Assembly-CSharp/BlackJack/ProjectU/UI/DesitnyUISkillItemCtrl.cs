using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUISkillItemCtrl : UIControllerBase
{
	private bool bSelected;

	public int Level;

	public ConfigDataCharacterStargazingStepInfo StepInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./NumBGImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelvalue;

	[AutoBind("./LockImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtunlock;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtname;

	[AutoBind("./TextGray", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_darktxtname;

	public bool IsLocked => false;

	public bool CanUnLock => Level == 0;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void Show(ConfigDataCharacterStargazingStepInfo p1, int p2, bool p3 = false)
	{
		StepInfo = p1;
		Level = p2;
		if (StepInfo == null || p2 < 0)
		{
			m_commonUIState.SetToUIStateExtra("Locked2");
			return;
		}
		Text txtname = m_txtname;
		string text = (m_darktxtname.text = ConfigDataUtils._0024Shb(p1.NameStrKey));
		txtname.text = text;
		if (IsLocked)
		{
			if (CanUnLock)
			{
				m_commonUIState.SetToUIStateExtra("Tips");
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Locked");
			}
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnLockFetter);
			m_txtunlock.text = string.Format(format, p1.CharacterLevel);
			return;
		}
		if (!p3)
		{
			bSelected = false;
		}
		if (!bSelected)
		{
			if (p3)
			{
				m_commonUIState.SetToUIStateExtra("Normal", p2: true);
				m_commonUIState.SetToUIStateExtra((Level > 0) ? "LevelUp" : "OpenAni");
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Normal");
			}
		}
		else if (p3)
		{
			m_commonUIState.SetToUIStateExtra("Selected", p2: true);
			m_commonUIState.SetToUIStateExtra((Level > 0) ? "LevelUp" : "OpenAni");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Selected");
		}
		m_levelvalue.text = Level.ToString();
	}

	public void SetSelect(bool p1)
	{
		if (!IsLocked && StepInfo != null && Level >= 0)
		{
			if (p1)
			{
				m_commonUIState.SetToUIStateExtra("Selected", p2: true);
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Normal", p2: true);
			}
			bSelected = p1;
		}
	}
}
