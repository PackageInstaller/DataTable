using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidDialogSelectionItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./ProfTagImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_profTagImage;

	private int m_id;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(int _1)
	{
		m_id = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		this.SetActiveSafely(configDataItemInfo != null);
		if (configDataItemInfo != null)
		{
			m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			if (!string.IsNullOrEmpty(configDataItemInfo.SpecialTagIcon))
			{
				m_profTagImage.enabled = true;
				m_profTagImage.sprite = AssetUtility.GetSprite(configDataItemInfo.SpecialTagIcon);
			}
			else
			{
				m_profTagImage.enabled = false;
			}
		}
	}

	private void OnClicked()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_id);
		if (configDataItemInfo != null)
		{
			CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, m_id, gameObject, 1);
		}
	}
}
