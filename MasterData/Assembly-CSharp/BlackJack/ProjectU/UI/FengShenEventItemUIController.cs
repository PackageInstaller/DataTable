using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenEventItemUIController : UIControllerBase
{
	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./DescriptionGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public void UpdateEffectItem(int p1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p1);
		m_titleText.text = configDataFengShenEffectInfo.EffectName;
		m_descText.text = configDataFengShenEffectInfo.EffectDesc;
	}

	public void UpdateEffectGroupItem(int p1)
	{
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(p1);
		m_titleText.text = configDataFengShenEffectGroupInfo.EffectName;
		m_descText.text = configDataFengShenEffectGroupInfo.EffectDesc;
	}
}
