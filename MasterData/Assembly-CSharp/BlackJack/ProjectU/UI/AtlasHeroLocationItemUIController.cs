using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasHeroLocationItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_locationName;

	public void Refresh(int _1)
	{
		ConfigDataCharacterLocationData configDataCharacterLocationData = ConfigDataLoader.Instance.GetConfigDataCharacterLocationData(_1);
		m_locationName.text = ConfigDataUtils._0024MGb(configDataCharacterLocationData.NameStrKey);
		m_stateCtrl.SetToUIStateExtra(GetLocationStateName(configDataCharacterLocationData.Type));
	}

	public string GetLocationStateName(int _1)
	{
		return _1 switch
		{
			1 => "Red", 
			2 => "Purple", 
			3 => "Green", 
			4 => "Blue", 
			5 => "Yellow", 
			_ => "", 
		};
	}
}
