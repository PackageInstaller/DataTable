using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2EnvItemUIController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public void UpdateItem(int p1)
	{
		ConfigDataCTriditionalStyleExtInitEnvInfo configDataCTriditionalStyleExtInitEnvInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExtInitEnvInfo(p1);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataCTriditionalStyleExtInitEnvInfo.Icon);
		m_nameText.SetTextSafely(configDataCTriditionalStyleExtInitEnvInfo.Name);
		m_descText.SetTextSafely(configDataCTriditionalStyleExtInitEnvInfo.Desc);
	}
}
