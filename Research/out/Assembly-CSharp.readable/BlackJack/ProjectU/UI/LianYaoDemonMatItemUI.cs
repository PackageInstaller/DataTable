using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LianYaoDemonMatItemUI : UIControllerBase
{
	public ConfigDataRefineDemonMaterialInfo m_matConfig;

	public bool m_isEmpty = true;

	public bool m_isSelect;

	public CommonUIStateController m_mainState;

	public ButtonEx m_mainBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainState = GetComponent<CommonUIStateController>();
		m_mainBtn = GetComponent<ButtonEx>();
	}

	public void SetData(int p1)
	{
		if (p1 == 0)
		{
			m_isEmpty = true;
			m_isSelect = false;
			m_mainState.SetToUIStateExtra("Empty");
		}
		else
		{
			m_mainState.SetToUIStateExtra("Normal");
			m_isEmpty = false;
			m_matConfig = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(p1);
			m_iconImage.sprite = AssetUtility.GetSprite(m_matConfig.HeadImage);
		}
	}

	public void SetSelect(bool p1)
	{
		if (!m_isEmpty && p1 != m_isSelect)
		{
			m_mainState.SetToUIStateExtra(p1 ? "Select" : "Normal");
			m_isSelect = p1;
		}
	}
}
