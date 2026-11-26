using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScenarioStoryAssistor : UIModule
{
	private const string BTN_HEAD_ICON = "btnHeadIcon";

	private const string TXT_ROLE_LV = "txtRoleLv";

	private const string IMG_HEAD_ICON = "imgHeadIcon";

	private LButtonBinderWrap<UnityAction> m_btnHeadIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtRoleLv;

	private LImageBinderWrap<string> m_imgHeadIcon;

	private int m_Id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnHeadIcon = new LButtonBinderWrap<UnityAction>("btnHeadIcon", bind);
		m_txtRoleLv = new LTextMeshProUGUIBinderWrap<string>("txtRoleLv", bind);
		m_imgHeadIcon = new LImageBinderWrap<string>("imgHeadIcon", bind);
	}

	public override void Created()
	{
		m_btnHeadIcon.Add = OnItemClick;
	}

	public void SetData(int data)
	{
		m_Id = data;
		m_txtRoleLv.Value = string.Empty;
		m_imgHeadIcon.Value = GetIcon();
	}

	private string GetIcon()
	{
		int level = 0;
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(m_Id, out var value))
		{
			level = value.level;
		}
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(m_Id, level);
		if (data == null)
		{
			return string.Empty;
		}
		if (data.icon == null)
		{
			return string.Empty;
		}
		if (data.icon.Length == 0)
		{
			return string.Empty;
		}
		return data.icon[0];
	}

	public void OnItemClick()
	{
	}
}
