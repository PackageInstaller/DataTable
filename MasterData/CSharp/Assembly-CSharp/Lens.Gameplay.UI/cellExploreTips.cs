using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellExploreTips : UIModule
{
	protected const string M_TXT_DESC = "m_txtDesc";

	protected LTextMeshProUGUIBinderWrap<string> m_mTxtDesc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mTxtDesc = new LTextMeshProUGUIBinderWrap<string>("m_txtDesc", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(int sceneId)
	{
		m_mTxtDesc.Value = TDWordsTable.Get("ui_explore_special_pet_refresh", GetSceneName(sceneId));
	}

	private static string GetSceneName(int sceneId)
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId, showErrorTips: false);
		if (data.rowOffset == 0 || data.city == null)
		{
			return string.Empty;
		}
		return data.city.value;
	}
}
