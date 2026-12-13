using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallDrawCardItemController : HallSceneBaseItemController
{
	[AutoBind("./SearchGod/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_textGroup;

	[AutoBind("./SearchGod", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_searchGod;

	public void ShowItem(HallCharSlotSetting _1)
	{
		m_slot = _1;
		ShowInternal();
	}

	protected override void ShowInternal()
	{
		m_text.text = GameStaticVar.gamePlayer._0024cEe().ToString();
		m_searchGod.SetActiveSafely(HallUtils.IsDrawCardOpen(_1: false));
	}

	protected override void OnBindFiledsCompleted()
	{
		m_searchGod.onClick.AddListener(OnClick);
		if (m_textGroup != null)
		{
			m_textGroup.onClick.AddListener(OnClick);
		}
	}
}
