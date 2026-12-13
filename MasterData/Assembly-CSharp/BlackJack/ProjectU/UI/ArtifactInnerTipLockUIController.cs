using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactInnerTipLockUIController : UIControllerBase
{
	[AutoBind("./LvNum", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lvNum;

	[AutoBind("./LvNum/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void ShowItem(ConfigDataDivineWeaponEnhanceUnitInfo _1, bool _1)
	{
		m_lvNum.SetToUIStateExtra(_1 ? "Normal" : "Red");
		m_text.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_WeaponDivineTip1) + ConfigDataUtils._0024kGb(_1.NameStrKey);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
