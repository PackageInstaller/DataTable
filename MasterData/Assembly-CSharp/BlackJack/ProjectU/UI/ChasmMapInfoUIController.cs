using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmMapInfoUIController : ChasmNodeBaseUIController
{
	public CommonUIStateController m_ctrlState;

	public void Awake()
	{
		m_ctrlState = GetComponent<CommonUIStateController>();
	}

	public override void UpdateNode()
	{
	}
}
