using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDetailEnemyUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./HeroHeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./Job/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	public void Refresh(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		m_state.SetToUIStateExtra((configDataCharacterInfo == null) ? "Empty" : "Normal", p2: true);
		m_portrait.SetSpriteSafely(configDataCharacterInfo?.GetCharacterCircleHeadIconPath());
		m_name.SetTextSafely((configDataCharacterInfo == null) ? string.Empty : ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey));
		m_propertyDummy.gameObject.SetActiveSafely(configDataCharacterInfo != null);
		if (configDataCharacterInfo != null)
		{
			ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		}
	}
}
