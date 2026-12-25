using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPropSignItemUIController : UIControllerBase
{
	private ActorSign m_sign;

	private int m_val;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public void ShowProp(ActorSign p1, int p2)
	{
		m_sign = p1;
		m_val = p2;
		ShowInternal();
	}

	private void ShowInternal()
	{
		ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_sign);
		m_text.text = m_val.ToString();
	}
}
