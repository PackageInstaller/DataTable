using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGamePerformanceTuneConditionItemUIController : UIControllerBase
{
	private List<int> m_tempIds = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_content;

	public SimulationGameTuneTitleInfo TuneInfo { get; private set; }

	public void UpdateItem(SimulationGameTuneTitleInfo p1, SGShowCond p2)
	{
		TuneInfo = p1;
		if (p2 == null)
		{
			transform.SetActiveSafely(p2: false);
			return;
		}
		SimulationGameUtility.GetSimulationGameInfo();
		m_tempIds.Clear();
		m_tempIds.AddRange(p1.JoinActorIds);
		bool flag = GameStaticVar.gamePlayer._0024rfe(m_tempIds, p2);
		m_stateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		string text = ((p1.Conf.ShowConds.IndexOf(p2) == 0) ? p1.Conf.ShowCond1Msg : p1.Conf.ShowCond2Msg);
		m_content.SetTextSafely(text);
		transform.SetActiveSafely(!string.IsNullOrEmpty(text));
	}
}
