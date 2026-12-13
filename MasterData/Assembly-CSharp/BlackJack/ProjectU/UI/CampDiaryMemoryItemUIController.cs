using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDiaryMemoryItemUIController : UIControllerBase
{
	private Color m_color1 = Color.white;

	private Color m_color2 = Color.white;

	private ConfigDataOperationInCamp m_campConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LabelImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_labelImage;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickButton;

	public ConfigDataOperationInCamp InCampConf => m_campConf;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<CampDiaryMemoryItemUIController> EventOnClickCb;

	public void ShowView(ConfigDataOperationInCamp _1)
	{
		m_campConf = _1;
		bool flag = m_playerContext.GamePlayer._0024ALD(_1.ID);
		m_nameText.text = ConfigDataUtils._0024MGb(_1.Title2StrKey);
		m_panelState.SetToUIStateExtra("Plot");
		CommonUIStateController component = m_clickButton.GetComponent<CommonUIStateController>();
		if (flag)
		{
			m_labelImage.SetToUIStateExtra("Chat");
			component.SetToUIStateExtra("Replay2");
			m_clickButton.SetActiveSafely(_1: true);
			m_nameText.color = m_color1;
			return;
		}
		m_clickButton.SetActiveSafely(_1: false);
		m_nameText.text = "----------";
		m_nameText.color = m_color2;
		int _2 = 0;
		bool flag2 = m_playerContext.GamePlayer._0024aPD(_1.DisappearCondition, out _2);
		m_playerContext.GamePlayer._0024aPD(_1.AppearCondition, out _2);
		if (flag2)
		{
			m_labelImage.SetToUIStateExtra("MutuallyExclusive");
			m_clickButton.SetActiveSafely(_1: true);
			component.SetToUIStateExtra("Replay1");
		}
		else
		{
			m_labelImage.SetToUIStateExtra("ChatLock");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.onClick.AddListener(OnClickCb);
		m_color1 = new Color(m_nameText.color.r, m_nameText.color.g, m_nameText.color.b, 1f);
		m_color2 = new Color(m_nameText.color.r, m_nameText.color.g, m_nameText.color.b, 0.65f);
	}

	private void OnClickCb()
	{
		CampDiaryUtils.OnOperationCb(m_campConf);
	}
}
