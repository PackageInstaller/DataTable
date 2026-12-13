using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalEvolveDialogItemUIController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Refresh(int _1, int _1)
	{
		ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(_1);
		if (configDataSBSectHuanShouCrystalTermInfo != null)
		{
			m_contentTxt.text = configDataSBSectHuanShouCrystalTermInfo.Desc;
		}
		else
		{
			m_contentTxt.text = "";
		}
	}
}
