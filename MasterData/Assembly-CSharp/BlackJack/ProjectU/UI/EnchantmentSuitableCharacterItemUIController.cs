using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantmentSuitableCharacterItemUIController : UIControllerBase
{
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_percent;

	public void Initialize(int p1, EnchantmentScrollSuitableCharacterList p2)
	{
		m_bgImage.SetActiveSafely(p1 % 2 == 0);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2.CharacterID);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		m_qualityImage.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterInfo.GetSmallHeadRarityPath()));
		m_headImage.SetSpriteSafely(AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(configDataCharacterInfo.ID)));
		m_percent.text = (float)p2.Percent / 100f + "%";
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
