using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class CellTravelOption : UIModule
{
	protected const string TXT_CONTENT = "txt_content";

	protected const string TXT_NUMBER = "txt_number";

	protected const string TXT_LOCK = "txt_lock";

	protected const string GO_LOCK = "go_lock";

	protected const string ON_SELECTION = "onSelection";

	protected const string IS_ON = "isOn";

	protected LHyperTextBinderWrap<string> m_txtContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumber;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLock;

	protected GameObjectBinderWrapBool m_goLock;

	protected LToggleBinderWrap<UnityAction> m_onSelection;

	protected LToggleBinderWrapBool m_isOn;

	private int curOptionID;

	private readonly string contentFormat = "<line-indent=0.95em>【{0}<img name=\"Scenario/tex_cul101010_travel_bg_08.png\" w=33 size=32 x=1 y=-5.5 c=#697eb7/><img name=\"Scenario/tex_cul101010_travel_dec_dot_{1}.png\"w=0.01 size=30 x=-19.3 y=-4.5/>】{2}";

	private readonly string contentDiffcultFormat = "<line-indent=0.95em>【{0}<img name=\"Scenario/tex_cul101010_travel_bg_08.png\" w=33 size=32 x=1 y=-5.5 c=#a96071/><img name=\"Scenario/tex_cul101010_travel_dec_dot_{1}.png\"w=0.01 size=30 x=-19.3 y=-4.5/>】{2}";

	private readonly string contentFormat_Qiandai = "<line-indent=0.95em>【{0}<img name=\"Scenario_Cul104001/tex_cul104001_travel_icon_dice_07.png\" w=66 size=60 x=2.5 y=-9/>{1} 】{2}";

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtContent = new LHyperTextBinderWrap<string>("txt_content", bind);
		m_txtNumber = new LTextMeshProUGUIBinderWrap<string>("txt_number", bind);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txt_lock", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_onSelection = new LToggleBinderWrap<UnityAction>("onSelection", bind);
		m_isOn = new LToggleBinderWrapBool("isOn", bind);
	}

	public override void Created()
	{
		m_onSelection.Add = OnSelection;
	}

	public void SetNumber(int number)
	{
		m_txtNumber.Value = number + ".";
	}

	public void SetOptionID(int optionID)
	{
		TDGameEventsCulEventoption data = TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>.GetData(optionID);
		if (data == null)
		{
			return;
		}
		curOptionID = optionID;
		m_isOn.Value = false;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			if (data.checkDifficulty >= 6)
			{
				m_txtContent.Value = string.Format(contentDiffcultFormat, data.optionName.value, data.checkDifficulty.ToString(), data.optionDesc.value);
			}
			else if (data.checkDifficulty > 0)
			{
				m_txtContent.Value = string.Format(contentFormat, data.optionName.value, data.checkDifficulty.ToString(), data.optionDesc.value);
			}
			else
			{
				m_txtContent.Value = "<line-indent=1.45em>" + data.optionName.value;
			}
		}
		else if (data.checkDifficulty > 0)
		{
			m_txtContent.Value = string.Format(contentFormat_Qiandai, data.optionName.value, data.checkDifficulty.ToString(), data.optionDesc.value);
		}
		else
		{
			m_txtContent.Value = "<line-indent=1.45em>" + data.optionName.value;
		}
	}

	private void OnSelection()
	{
		Emit(EModuleScenarioEvent.OnTravelEventOptionSelection);
	}

	private void OnClickUnlock()
	{
	}

	private void OnClickLock()
	{
	}
}
