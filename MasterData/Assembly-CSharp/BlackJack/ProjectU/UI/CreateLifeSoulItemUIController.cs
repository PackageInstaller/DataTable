using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CreateLifeSoulItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	public Action<CreateLifeSoulItemUIController> actionOnClicked;

	private int m_id;

	public int id => m_id;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.AddClickListener(OnClicked);
	}

	public void UpdateView(int _1)
	{
		m_id = _1;
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(_1);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataSoulSuitInfo.Icon);
	}

	private void OnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(this);
		}
	}
}
