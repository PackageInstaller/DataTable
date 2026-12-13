using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DescriptionItemCtrl : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_txtTitle;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_txtDesc;

	public void ShowData(string[] _1)
	{
		m_txtTitle.text = _1[0];
		m_txtDesc.text = "";
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 1; i < _1.Length; i++)
		{
			stringBuilder.AppendLine(_1[i]);
		}
		m_txtDesc.text = stringBuilder.ToString();
	}
}
