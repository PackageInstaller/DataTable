using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.Scenario;

public class CellTravelTopinfo : UIModule
{
	protected const string ENERGY_1 = "energy_1";

	protected const string ENERGY_2 = "energy_2";

	protected const string TXT_ENERGY_NUM = "txt_energy_num";

	protected const string IMG_DAYS = "img_days";

	protected const string ENERGY_3 = "energy_3";

	protected LToggleBinderWrapBool m_energy1;

	protected LToggleBinderWrapBool m_energy2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEnergyNum;

	protected LImageBinderWrap<string> m_imgDays;

	protected LToggleBinderWrapBool m_energy3;

	private const string PathDaysImg_Xiaoyu = "UI/Page/Scenario/tex_cul101010_trial02_word_00{0}.png";

	private const string PathDaysImg_Qiandai = "UI/Page/Scenario_Cul104001/tex_cul104001_common_word_00{0}.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_energy1 = new LToggleBinderWrapBool("energy_1", bind);
		m_energy2 = new LToggleBinderWrapBool("energy_2", bind);
		m_txtEnergyNum = new LTextMeshProUGUIBinderWrap<string>("txt_energy_num", bind);
		m_imgDays = new LImageBinderWrap<string>("img_days", bind);
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60002)
		{
			m_energy3 = new LToggleBinderWrapBool("energy_3", bind);
		}
	}

	public override void Created()
	{
		int leftDay = AzurWorld.scenarioManager.RuntimeData.LeftDay;
		string format = ((AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001) ? "UI/Page/Scenario/tex_cul101010_trial02_word_00{0}.png" : "UI/Page/Scenario_Cul104001/tex_cul104001_common_word_00{0}.png");
		m_imgDays.Value = string.Format(format, leftDay);
	}

	public void Refresh()
	{
		int travalCount = AzurWorld.scenarioManager.RuntimeData.TravalCount;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			m_energy1.Value = travalCount > 0;
			m_energy2.Value = travalCount > 1;
			m_txtEnergyNum.Value = $"{travalCount}/2";
			return;
		}
		m_energy1.Value = travalCount > 0;
		m_energy2.Value = travalCount > 1;
		if (m_energy3.bindData.obj != null)
		{
			m_energy3.Value = travalCount > 2;
		}
		m_txtEnergyNum.Value = $"{travalCount}/3";
	}
}
