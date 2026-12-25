using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipmentSuitItemUiController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public void Initialize(StaticActor p1, int p2)
	{
		bool flag = CharacterUtil.IsCharacterSuitInfoActive(p1, p2);
		ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(p2);
		m_text.text = ConfigDataUtils._0024Shb(configDataCharacterEquipSuitInfo.DescStrKey);
		if (flag)
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Grey");
		}
	}
}
