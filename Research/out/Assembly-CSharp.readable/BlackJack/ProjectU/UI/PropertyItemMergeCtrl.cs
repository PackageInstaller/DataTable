using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropertyItemMergeCtrl : UIControllerBase
{
	public PropertiesId mPropId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlocktxt;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	public void ShowProp(PropertiesId p1, int p2)
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_txtTitle.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgIcon, p1);
		if (m_unlocktxt != null)
		{
			if (p2 > 0)
			{
				m_unlocktxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock), p2);
			}
			else
			{
				m_unlocktxt.text = "";
			}
		}
		mPropId = p1;
	}

	public void SetGreyState()
	{
		m_stateCtrl.SetToUIStateExtra("Grey");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
