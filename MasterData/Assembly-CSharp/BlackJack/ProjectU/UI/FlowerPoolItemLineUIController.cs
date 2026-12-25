using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FlowerPoolItemLineUIController : UIControllerBase
{
	public bool m_isUnLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public ConfigDataFlowerPoolNodeInfo NodeInfoConf { get; private set; }

	public void ShowView(ConfigDataFlowerPoolNodeInfo p1)
	{
		NodeInfoConf = p1;
		if (p1 == null)
		{
			Debug.LogError("in FlowerPoolItemLineUIController, get conf error !!");
			return;
		}
		m_isUnLock = GameStaticVar.gamePlayer._0024cQD(p1.ConditionInfos, out var _);
		m_panelState.SetToUIStateExtra(m_isUnLock ? "Light" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
