using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoSlotNodeUIController : UIControllerBase
{
	public Action<int> ActionOnNodeClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nodeBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoIcon;

	public int FaBaoId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nodeBtn.AddClickListener(OnNodeClick);
	}

	public void UpdateNodeInfo(int p1, GDTribulationFaBaoUnlockState p2)
	{
		FaBaoId = p1;
		m_mainStateCtrl.SetToUIStateExtra(p2.ToString());
		ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(p1);
		if (configDataGDTribulationFaBaoInfo != null && !string.IsNullOrEmpty(configDataGDTribulationFaBaoInfo.Icon))
		{
			m_fabaoIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataGDTribulationFaBaoInfo.Icon));
		}
	}

	private void OnNodeClick()
	{
		if (ActionOnNodeClick != null)
		{
			ActionOnNodeClick(FaBaoId);
		}
	}
}
