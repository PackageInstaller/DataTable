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

	public void UpdateItem(int _1)
	{
		StaticActor staticActor = ((_1 != 0) ? (GameStaticVar.gamePlayer._0024GsD(BotGameUtility.GetCurEquipSeparatorType(), _1) as StaticActor) : null);
		if (staticActor == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		m_nameText1.SetTextSafely(staticActor._0024Old().Name.Substring(0, 1));
		m_nameText2.SetTextSafely(staticActor._0024Old().Name.Substring(1, staticActor._0024Old().Name.Length - 1));
		m_powerText.SetTextSafely(staticActor._0024dJC());
	}

	public void UpdateItem(CharSimplestInfo _1)
	{
		if (_1 == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		m_nameText1.SetTextSafely(configDataCharacterInfo.Name.Substring(0, 1));
		m_nameText2.SetTextSafely(configDataCharacterInfo.Name.Substring(1, configDataCharacterInfo.Name.Length - 1));
		m_powerText.SetTextSafely(_1.BattlePower);
	}
}
