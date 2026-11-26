using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class ModuleScenarioTipBar_FightMain : UIModule
{
	protected const string TXT_NUM = "txt_num";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private Action _onCloseAction;

	private int _saveId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
	}

	public override void Created()
	{
	}

	public void Init(int saveId)
	{
		_saveId = saveId;
		string format = "×{0}%";
		string text = "";
		text = ((!AzurWorld.scenarioManager.EndlessTrial.IsInTrial) ? string.Format(format, AzurWorld.scenarioManager.RuntimeData.GetPointsRate() * 100f) : string.Format(format, AzurWorld.scenarioManager.DataHelper.GetPointsRate(runtime: false, _saveId) * 100f));
		m_txtNum.Value = text;
	}

	public override void OnClose()
	{
		_onCloseAction?.Invoke();
	}
}
