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

	public void Show(int p1, ConfigDataStarStepTemplateInfo p2)
	{
		if (p2 == null)
		{
			m_commonUIState.SetToUIStateExtra("Lock");
			return;
		}
		if (p1 < p2.Level)
		{
			m_commonUIState.SetToUIStateExtra("Lock");
			m_txtLock.SetTextSafely(p2.Level);
			return;
		}
		m_commonUIState.SetToUIStateExtra("Normal");
		strBld.Length = 0;
		for (int i = 0; i < p2.Properties.Count; i++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p2.Properties.get_Item(i).Id);
			strBld.Append(ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey));
			strBld.Append("+");
			strBld.Append(CharacterUtil.GetPropertyValueById(configDataPropertiesInfo.ID, p2.Properties.get_Item(i).Value));
			if (i < p2.Properties.Count - 1)
			{
				strBld.AppendLine();
			}
		}
		m_txtInfo.SetTextSafely(strBld.ToString());
	}

	public void Show(ConfigDataCharacterStargazingLevelInfo p1)
	{
		m_commonUIState.SetToUIStateExtra("Normal");
		strBld.Length = 0;
		for (int i = 0; i < p1.Properties.Count; i++)
		{
			ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1.Properties.get_Item(i).Id);
			strBld.Append(ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey));
			strBld.Append("+");
			strBld.Append(CharacterUtil.GetPropertyValueById(configDataPropertiesInfo.ID, p1.Properties.get_Item(i).Value));
			if (i < p1.Properties.Count - 1)
			{
				strBld.AppendLine();
			}
		}
		m_txtInfo.SetTextSafely(strBld.ToString());
	}
}
