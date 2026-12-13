using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampExpGetUIController : UIControllerBase
{
	[AutoBind("./TipsGroup/TipsWindowNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExp;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		this.SetActiveSafely(_1: false);
	}

	public void Show(int _1)
	{
		m_uiState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			this.SetActiveSafely(_1: false);
		});
		m_txtExp.text = _1.ToString();
	}
}
