using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EntrustIconButtonUIController : UIControllerBase
{
	[AutoBind("./Detail/CardImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	private EntrustInfo m_info;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(EntrustInfo _1)
	{
		m_info = _1;
		this.SetActiveSafely(m_info != null);
		if (m_info != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.actorId);
			if (configDataCharacterInfo != null)
			{
				m_iconImage.enabled = true;
				m_iconImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterShowInfo().Head);
			}
			else
			{
				m_iconImage.enabled = false;
			}
		}
		else
		{
			m_iconImage.enabled = false;
		}
	}

	private void OnClicked()
	{
		UnchartedUIUtility.ShowEntrustLevelInfo(m_info);
	}
}
