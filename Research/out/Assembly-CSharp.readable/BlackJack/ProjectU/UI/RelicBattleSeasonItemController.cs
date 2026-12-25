using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleSeasonItemController : UIControllerBase
{
	private int m_configId;

	public Action<int> EventOnSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_historyBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_version;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_historyBtn.onClick.AddListener(() =>
		{
			if (EventOnSelect != null)
			{
				EventOnSelect(m_configId);
			}
		});
	}

	public void UpdatePanel(int p1)
	{
		m_configId = p1;
		m_version.text = RelicBattleRankUITask.GetSeasonStr(p1);
		m_name.text = RelicBattleRankUITask.GetSeasonNameStr(p1);
	}
}
