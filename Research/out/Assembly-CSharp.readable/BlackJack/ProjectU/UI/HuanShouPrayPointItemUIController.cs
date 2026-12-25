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

	public void UpdateItem(int p1, int p2)
	{
		m_prayPointId = p1;
		bool flag = !GameStaticVar.gamePlayer._0024FEe(p1);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p3;
		if (flag)
		{
			p3 = "Gray";
		}
		else
		{
			p3 = ((p2 == p1) ? "Selected" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(p3);
		ConfigDataSBSectHuanShouPrayPointInfo configDataSBSectHuanShouPrayPointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouPrayPointInfo(p1);
		m_image.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouPrayPointInfo.Image);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataSBSectHuanShouPrayPointInfo.NameStrKey);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_prayPointId);
		}
	}
}
