using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LianYaoWeaponMatItemUI : UIControllerBase
{
	public int m_matConfigId;

	public ConfigDataRefineDemonMaterialInfo m_matConfig;

	public bool m_isEmpty = true;

	public bool m_isSelect;

	public CommonUIStateController m_mainState;

	public ButtonEx m_mainBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./BGImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_internalIconImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainState = GetComponent<CommonUIStateController>();
		m_mainBtn = GetComponent<ButtonEx>();
	}

	public void SetData(int _1)
	{
		if (_1 == 0)
		{
			m_isEmpty = true;
			m_mainState.SetToUIStateExtra("Empty");
			m_isSelect = false;
			m_matConfigId = 0;
		}
		else
		{
			m_mainState.SetToUIStateExtra("Normal");
			m_isEmpty = false;
			m_matConfig = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(_1);
			m_matConfigId = _1;
			m_iconImage.sprite = AssetUtility.GetSprite(m_matConfig.HeadImage);
			m_internalIconImage.sprite = AssetUtility.GetSprite(m_matConfig.HeadImage2);
		}
	}

	public void SetSelect(bool _1)
	{
		if (!m_isEmpty && _1 != m_isSelect)
		{
			m_mainState.SetToUIStateExtra(_1 ? "Select" : "Normal");
			m_isSelect = _1;
		}
	}
}
