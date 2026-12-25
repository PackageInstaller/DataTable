using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProTrapCollectionItemUICtrl : UIControllerBase
{
	[AutoBind("./Tit/TitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_trapNameText;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_trapDescText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateTrapInfo(int p1)
	{
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(p1);
		m_trapDescText.SetTextSafely(configDataFacilitieInfo.BuffDesc);
		m_trapNameText.SetTextSafely(configDataFacilitieInfo.NameDesc);
	}
}
