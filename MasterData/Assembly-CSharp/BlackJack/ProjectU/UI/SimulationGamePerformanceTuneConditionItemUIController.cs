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

	public void UpdateItem(SimulationGameTuneTitleInfo _1, SGShowCond _1)
	{
		TuneInfo = _1;
		if (_1 == null)
		{
			transform.SetActiveSafely(_1: false);
			return;
		}
		SimulationGameUtility.GetSimulationGameInfo();
		m_tempIds.Clear();
		m_tempIds.AddRange(_1.JoinActorIds);
		bool flag = GameStaticVar.gamePlayer._0024KYD(m_tempIds, _1);
		m_stateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		string text = ((_1.Conf.ShowConds.IndexOf(_1) == 0) ? _1.Conf.ShowCond1Msg : _1.Conf.ShowCond2Msg);
		m_content.SetTextSafely(text);
		transform.SetActiveSafely(!string.IsNullOrEmpty(text));
	}
}
