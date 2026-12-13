using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouHangUpRewardPreviewTabUIController : UIControllerBase
{
	private int m_resourcePointId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	private event Action<int> EventOnTabClick;

	public void Init(Action<int> _1)
	{
		m_button.OnClick.RemoveListener(OnTabClick);
		m_button.onClick.AddListener(OnTabClick);
		EventOnTabClick = null;
		EventOnTabClick += _1;
	}

	public void UpdateItem(int _1, int _1)
	{
		m_resourcePointId = _1;
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		m_text.text = ConfigDataUtils._0024MGb(configDataSBSectHuanShouResourcePointInfo.NameStrKey);
		m_selectStateCtrl.SetToUIStateExtra((_1 == _1) ? "Selected" : "Common");
	}

	private void OnTabClick()
	{
		if (EventOnTabClick != null)
		{
			EventOnTabClick(m_resourcePointId);
		}
	}
}
