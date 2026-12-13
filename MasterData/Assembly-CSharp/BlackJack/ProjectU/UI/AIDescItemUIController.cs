using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AIDescItemUIController : UIControllerBase
{
	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_title.text = string.Empty;
		m_desc.text = string.Empty;
	}

	public void UpdateView(string _1)
	{
		string[] array = _1.Split('@');
		if (array.Length != 0)
		{
			m_title.text = array[0];
		}
		if (array.Length > 1)
		{
			m_desc.text = array[1];
		}
		gameObject.SetActiveSafely(_1: true);
	}
}
