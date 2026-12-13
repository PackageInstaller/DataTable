using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalUIItemCharNameController : ActivityEntrySceneItemBaseController
{
	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public void ShowName(string _1)
	{
		m_nameText.text = _1;
	}
}
