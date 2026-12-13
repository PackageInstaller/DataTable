using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupAffixItemUIController : UIControllerBase
{
	private int m_affixId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public event Action<int> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(int _1)
	{
		m_affixId = _1;
		ConfigDataWuDaoCupAffixInfo configDataWuDaoCupAffixInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupAffixInfo(_1);
		m_nameText.SetTextSafely((configDataWuDaoCupAffixInfo != null) ? configDataWuDaoCupAffixInfo.Name : string.Empty);
		m_stateCtrl.SetToUIStateExtra("Common");
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_affixId);
		}
	}
}
