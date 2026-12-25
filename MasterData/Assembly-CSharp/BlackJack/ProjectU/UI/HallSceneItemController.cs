using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallSceneItemController : HallSceneBaseItemController
{
	private SouShenGuildHallMonsterRefinerInfo m_refinerInfo;

	[AutoBind("./Qipao", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qipao;

	[AutoBind("./Qipao", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qipaoBtn;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon;

	[AutoBind("./Icon/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public void ShowItem(SouShenGuildHallMonsterRefinerInfo p1, HallCharSlotSetting p2)
	{
		m_slot = p2;
		m_refinerInfo = p1;
		ShowInternal();
	}

	protected override void ShowInternal()
	{
		m_qipao.SetToUIStateExtra("Battle");
		m_icon.SetActiveSafely(p2: false);
		if (m_refinerInfo != null)
		{
			m_text.text = m_refinerInfo.GuildHallMonsterRefinerConf.Name;
			m_icon.SetActiveSafely(m_refinerInfo._0024Ymb().Count > 0);
			m_numText.text = m_refinerInfo._0024Ymb().Count.ToString();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		m_qipaoBtn.onClick.AddListener(OnClick);
		base.OnBindFiledsCompleted();
	}
}
