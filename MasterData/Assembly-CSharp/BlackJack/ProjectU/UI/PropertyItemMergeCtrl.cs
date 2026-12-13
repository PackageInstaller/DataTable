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

	public void ShowProp(PropertiesId _1, int _1)
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_txtTitle.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgIcon, _1);
		if (m_unlocktxt != null)
		{
			if (_1 > 0)
			{
				m_unlocktxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulPropUnLock), _1);
			}
			else
			{
				m_unlocktxt.text = "";
			}
		}
		mPropId = _1;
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
