using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallNpcItemController : HallSceneBaseItemController
{
	private SouShenMissionNPCInfo m_npcInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Qipao", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qipao;

	public void ShowItem(HallCharSlotSetting _1, SouShenMissionNPCInfo _1)
	{
		m_slot = _1;
		m_npcInfo = _1;
		ShowInternal();
	}

	protected override void ShowInternal()
	{
		m_text.text = m_npcInfo.MissionRefinerConf.Name;
		m_qipao.SetToUIStateExtra("Sigh");
	}

	protected override void OnBindFiledsCompleted()
	{
		m_panelState = m_ctrl;
		base.OnBindFiledsCompleted();
	}
}
