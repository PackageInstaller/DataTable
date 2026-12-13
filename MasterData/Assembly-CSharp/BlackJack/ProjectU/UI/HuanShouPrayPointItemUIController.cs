using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPrayPointItemUIController : UIControllerBase
{
	private int m_prayPointId;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Item/BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_prayPointId = _1;
		bool flag = !GameStaticVar.gamePlayer._0024xde(_1);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag)
		{
			text = "Gray";
		}
		else
		{
			text = ((_1 == _1) ? "Selected" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(text);
		ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(_1);
		m_image.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouPrayPointInfo.Image);
		m_nameText.text = ConfigDataUtils._0024MGb(configDataSBSectHuanShouPrayPointInfo.NameStrKey);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_prayPointId);
		}
	}
}
