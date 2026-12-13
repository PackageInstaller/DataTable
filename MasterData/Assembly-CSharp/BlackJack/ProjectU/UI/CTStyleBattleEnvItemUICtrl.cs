using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTStyleBattleEnvItemUICtrl : UIControllerBase
{
	[AutoBind("./IconRoot/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_image;

	[AutoBind("./NoneDescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	public void UpdateInfo(int _1)
	{
		ConfigDataCTriditionalStyleExtInitEnvInfo configDataCTriditionalStyleExtInitEnvInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExtInitEnvInfo(_1);
		m_image.sprite = AssetUtility.GetSprite(configDataCTriditionalStyleExtInitEnvInfo.Icon);
		m_nameText.SetTextSafely(configDataCTriditionalStyleExtInitEnvInfo.Name);
		m_descText.SetTextSafely(configDataCTriditionalStyleExtInitEnvInfo.Desc);
	}
}
