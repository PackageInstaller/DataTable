using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalUIItemController : FestivalUIItemBaseController
{
	private bool m_isUnlock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public new Button m_btn;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_text;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_redMark;

	public void ShowItem()
	{
		ShowInternal();
	}

	public void UpdateRedPoint()
	{
		RedPointComponent component = m_btn.GetComponent<RedPointComponent>();
		if ((bool)component)
		{
			if (m_isUnlock)
			{
				component._0024Fpb();
			}
			component.SetActiveSafely(m_isUnlock);
		}
	}

	private void ShowInternal()
	{
		m_isUnlock = FestivalSpUtils.CheckFestivalFunOpen(EntryParam);
		UpdateRedPoint();
		CommonUIStateController component = m_btn.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			string text = (m_isUnlock ? "Light" : "Gray");
			if (component.GetUIStateDescByName(text) != null)
			{
				component.SetToUIStateExtra(text, true);
			}
		}
	}
}
