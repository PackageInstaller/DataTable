using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleFetterPreviewItemUIController : UIControllerBase
{
	public ConfigDataGuildBattleFetterInfo m_fetterInfo;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fetterIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public void UpdateItem(ConfigDataGuildBattleFetterInfo p1)
	{
		m_fetterInfo = p1;
		ConfigDataGuildFetterInfo configDataGuildFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildFetterInfo((int)m_fetterInfo.FetterAttrType);
		m_charCount.text = p1.UnlockActorCount.ToString();
		m_fetterIcon.sprite = AssetUtility.GetSprite(configDataGuildFetterInfo.FetterIcon);
	}

	public void Init()
	{
		m_button.AddClickListener(OnButtonClick);
	}

	private void OnButtonClick()
	{
		GuildFetterDetailUITask.StartUITask((int)m_fetterInfo.FetterAttrType, m_fetterInfo.UnlockActorCount);
	}
}
