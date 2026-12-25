using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldSupplyEffectUIController : UIControllerBase
{
	[AutoBind("./IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_value;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./DesGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_description;

	public void Refresh(ConfigDataMajorBattleFieldSupplyBattleEffectInfo p1, int p2)
	{
		m_value.SetTextSafely(p1.EffectSupply.ToString());
		m_description.SetTextSafely(p1.Desc);
		m_state.SetToUIStateExtra(MajorBattleFieldSuppliesGroupUIController.GetSupplyColor(p1.EffectSupply, p2));
	}
}
