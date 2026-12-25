using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EntrustTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/Detail/TextTitle", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Detail/Detail/TextDetail/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_targetText;

	public Action actionOnCloseEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
	}

	public void UpdateView(int p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		EntrustInfo entrustInfoById = Singleton<UnchartedManager>.Instance.GetEntrustInfoById(p1);
		ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(p1);
		m_titleText.text = ConfigDataUtils._0024Shb(configDataCliqueMission.NameStrKey);
		m_targetText.text = entrustInfoById.targetStrList.GetValueSafely(0);
	}

	private void OnReturnBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}
}
