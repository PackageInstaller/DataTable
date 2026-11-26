using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleLevelProcess : UIModule
{
	private const string TXT_LEVEL = "txt_level";

	private const string TXT_PROCESS = "txt_process";

	private const string LMG_PROCESS = "lmg_process";

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtProcess;

	private LImageBinderWrapFloat m_lmgProcess;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtProcess = new LTextMeshProUGUIBinderWrap<string>("txt_process", bind);
		m_lmgProcess = new LImageBinderWrapFloat("lmg_process", bind);
	}

	public override void Created()
	{
		SetDataContent(null);
	}

	public void SetDataContent(ExplorationRewardPageData data)
	{
		if (data == null)
		{
			m_txtLevel.Value = string.Empty;
			m_txtProcess.Value = "0/0";
			m_lmgProcess.Value = 0f;
		}
		else
		{
			int nextLevelExp = data.NextLevelExp;
			m_txtLevel.Value = data.CurrentLevel.ToString();
			m_txtProcess.Value = ((nextLevelExp > 0) ? $"{data.CurrentExp}/{nextLevelExp}" : $"{data.CurrentExp}/{data.CurrentExp}");
			m_lmgProcess.Value = ((nextLevelExp > 0) ? Mathf.Clamp01((float)data.CurrentExp / (float)nextLevelExp) : 1f);
		}
	}
}
