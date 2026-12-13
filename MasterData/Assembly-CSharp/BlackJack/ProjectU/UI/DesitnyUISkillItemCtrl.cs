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

	public void Show(ConfigDataCharacterStargazingStepInfo _1, int _1, bool _1 = false)
	{
		StepInfo = _1;
		Level = _1;
		if (StepInfo == null || _1 < 0)
		{
			m_commonUIState.SetToUIStateExtra("Locked2");
			return;
		}
		Text txtname = m_txtname;
		string text = (m_darktxtname.text = ConfigDataUtils._0024kGb(_1.NameStrKey));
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
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnLockFetter);
			m_txtunlock.text = string.Format(format, _1.CharacterLevel);
			return;
		}
		if (!_1)
		{
			bSelected = false;
		}
		if (!bSelected)
		{
			if (_1)
			{
				m_commonUIState.SetToUIStateExtra("Normal", true);
				m_commonUIState.SetToUIStateExtra((Level > 0) ? "LevelUp" : "OpenAni");
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Normal");
			}
		}
		else if (_1)
		{
			m_commonUIState.SetToUIStateExtra("Selected", true);
			m_commonUIState.SetToUIStateExtra((Level > 0) ? "LevelUp" : "OpenAni");
		}
		else
		{
			m_commonUIState.SetToUIStateExtra("Selected");
		}
		m_levelvalue.text = Level.ToString();
	}

	public void SetSelect(bool _1)
	{
		if (!IsLocked && StepInfo != null && Level >= 0)
		{
			if (_1)
			{
				m_commonUIState.SetToUIStateExtra("Selected", true);
			}
			else
			{
				m_commonUIState.SetToUIStateExtra("Normal", true);
			}
			bSelected = _1;
		}
	}
}
