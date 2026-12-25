using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationNameItemUIController : UIControllerBase
{
	[AutoBind("./Name", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText1;

	[AutoBind("./Name1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText2;

	[AutoBind("./ShuZi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_powerText;

	public void UpdateItem(int p1)
	{
		StaticActor staticActor = ((p1 != 0) ? (GameStaticVar.gamePlayer._0024ItD(BotGameUtility.GetCurEquipSeparatorType(), p1) as StaticActor) : null);
		if (staticActor == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		m_nameText1.SetTextSafely(staticActor._0024Qmd().Name.Substring(0, 1));
		m_nameText2.SetTextSafely(staticActor._0024Qmd().Name.Substring(1, staticActor._0024Qmd().Name.Length - 1));
		m_powerText.SetTextSafely(staticActor._0024AKC());
	}

	public void UpdateItem(CharSimplestInfo p1)
	{
		if (p1 == null || p1.CharId == 0)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		m_nameText1.SetTextSafely(configDataCharacterInfo.Name.Substring(0, 1));
		m_nameText2.SetTextSafely(configDataCharacterInfo.Name.Substring(1, configDataCharacterInfo.Name.Length - 1));
		m_powerText.SetTextSafely(p1.BattlePower);
	}
}
