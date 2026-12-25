using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GetWayItem : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	public void Show(GetPathData p1)
	{
		ConfigDataNameForGetPathType configDataNameForGetPathType = ConfigDataLoader.Instance.GetConfigDataNameForGetPathType(p1.Name);
		if (configDataNameForGetPathType != null)
		{
			m_txtDesc.text = ConfigDataUtils._0024Shb(configDataNameForGetPathType.NameStrKey);
		}
	}
}
