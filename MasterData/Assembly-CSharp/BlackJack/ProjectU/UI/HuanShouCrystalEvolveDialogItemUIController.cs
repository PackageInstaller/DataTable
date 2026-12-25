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

	public void Refresh(int p1, int p2)
	{
		ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(p2);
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
