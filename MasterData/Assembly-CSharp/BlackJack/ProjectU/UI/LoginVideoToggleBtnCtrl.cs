using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LoginVideoToggleBtnCtrl : UIControllerBase
{
	public Action<int> ActionOnToggleClick;

	private int m_index;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./ToggleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleState;

	[AutoBind("./ToggleButton/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleButton.onClick.AddListener(OnToggleClick);
	}

	public void UpdateView(int _1, int _1, bool _1)
	{
		m_index = _1;
		m_toggleState.SetToUIStateExtra(_1 ? "Enable" : "Toggle");
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(_1);
		if (configDataCutInVideo != null)
		{
			m_bGImage.SetSpriteSafely(AssetUtility.GetSprite(configDataCutInVideo.Preview));
		}
	}

	private void OnToggleClick()
	{
		if (ActionOnToggleClick != null)
		{
			ActionOnToggleClick(m_index);
		}
	}
}
