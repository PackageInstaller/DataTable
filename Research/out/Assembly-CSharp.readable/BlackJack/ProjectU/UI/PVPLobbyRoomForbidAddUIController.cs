using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomForbidAddUIController : UIControllerBase
{
	public List<int> m_heroIds = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./MainRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./MainRoot/SureBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./MainRoot/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_inputField.onEndEdit.AddListener(OnEndEdit);
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Open" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateInfo(bool p1)
	{
		m_heroIds.Clear();
		m_inputField.text = string.Empty;
	}

	private void OnEndEdit(string p1)
	{
		string text = CharacterSearchFilterUIController.FilterSearchKey(p1);
		m_inputField.text = text;
		List<ConfigDataCharacterBaseInfo> list = CharacterSearchFilterUIController.FilterChars(text);
		m_heroIds.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = list.get_Item(i);
			m_heroIds.Add(configDataCharacterBaseInfo.ID);
		}
	}
}
