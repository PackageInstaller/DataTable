using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTalentDescItemUIController : UIControllerBase
{
	[AutoBind("./TextGroup/Text/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public void UpdateItem(int p1)
	{
		ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(p1);
		if (configDataClimbTowerTalentInfo == null)
		{
			m_stateCtrl.SetToUIStateExtra("lock");
			return;
		}
		m_stateCtrl.SetToUIStateExtra("normal");
		m_descText.text = ConfigDataUtils._0024Shb(configDataClimbTowerTalentInfo.EffectDescStrKey);
	}

	public void SetMaxLevel()
	{
		m_stateCtrl.SetToUIStateExtra("Full");
	}
}
