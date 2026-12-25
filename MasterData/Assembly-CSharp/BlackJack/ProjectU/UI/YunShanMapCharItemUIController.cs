using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanMapCharItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./HeroGroup/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./HeroGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./HeroGroup/Escort1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guardMarkRoot1;

	[AutoBind("./HeroGroup/Escort2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guardMarkRoot2;

	[AutoBind("./HeroGroup/Escort1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guardMark1;

	[AutoBind("./HeroGroup/Escort2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guardMark2;

	[AutoBind("./HeroGroup/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public YunShanActorInfo ActorInfo { get; private set; }

	public void UpdateView(YunShanActorInfo p1, bool p2, bool p3)
	{
		ActorInfo = p1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		m_nameText.text = configDataCharacterInfo.Name;
		UIUtility.SetSmallHeadIconWithoutSkin(m_iconImage, null, p1.CharId);
		m_guardMarkRoot1.SetActiveSafely(p2);
		m_guardMarkRoot2.SetActiveSafely(p2);
		m_guardMark1.SetActiveSafely(p1._0024cob(0) > 0);
		m_guardMark2.SetActiveSafely(p1._0024cob(1) > 0);
		bool flag = p1._0024cob(0) <= 0 || p1._0024cob(1) <= 0;
		m_redPointObj.SetActiveSafely(p2 & p3 & flag);
	}
}
