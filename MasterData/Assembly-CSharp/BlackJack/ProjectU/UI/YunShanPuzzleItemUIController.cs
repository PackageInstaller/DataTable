using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanPuzzleItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public ConfigDataYunShanPuzzleOptionInfo Config { get; set; }

	public void UpdateView(ConfigDataYunShanPuzzleOptionInfo p1)
	{
		Config = p1;
		m_text.text = p1.Words;
	}
}
