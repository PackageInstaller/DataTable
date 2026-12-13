using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUICenterStarNode : UIControllerBase
{
	private StringBuilder strBld = new StringBuilder(12);

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./LockNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLock;

	[AutoBind("./InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(int _1, ConfigDataStarStepTemplateInfo _1)
	{
		if (_1 == null)
		{
			m_commonUIState.SetToUIStateExtra("Lock");
			return;
		}
		if (_1 < _1.Level)
		{
			m_commonUIState.SetToUIStateExtra("Lock");
			m_txtLock.SetTextSafely(_1.Level);
			return;
		}
		m_commonUIState.SetToUIStateExtra("Normal");
		strBld.Length = 0;
		for (int i = 0; i < _1.Properties.Count; i++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1.Properties.get_Item(i).Id);
			strBld.Append(ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey));
			strBld.Append("+");
			strBld.Append(CharacterUtil.GetPropertyValueById(configDataPropertiesInfo.ID, _1.Properties.get_Item(i).Value));
			if (i < _1.Properties.Count - 1)
			{
				strBld.AppendLine();
			}
		}
		m_txtInfo.SetTextSafely(strBld.ToString());
	}

	public void Show(ConfigDataCharacterStargazingLevelInfo _1)
	{
		m_commonUIState.SetToUIStateExtra("Normal");
		strBld.Length = 0;
		for (int i = 0; i < _1.Properties.Count; i++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1.Properties.get_Item(i).Id);
			strBld.Append(ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey));
			strBld.Append("+");
			strBld.Append(CharacterUtil.GetPropertyValueById(configDataPropertiesInfo.ID, _1.Properties.get_Item(i).Value));
			if (i < _1.Properties.Count - 1)
			{
				strBld.AppendLine();
			}
		}
		m_txtInfo.SetTextSafely(strBld.ToString());
	}
}
