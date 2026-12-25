using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ReputationGetUIController : UIControllerBase
{
	[AutoBind("./TipsGroup/TipsWindowNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExp;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	public void Show(int p1)
	{
		m_uiState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			this.SetActiveSafely(p2: false);
		});
		m_txtExp.text = p1.ToString();
	}

	protected override void OnBindFiledsCompleted()
	{
		m_uiState.SetActiveSafely(p2: false);
	}
}
