using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceCurseUITask(string _1) : XuanYuanEventChoiceTreasureUITask(_1)
{
	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanEventChoiceCurseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/ChoiceCursesUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanEventChoiceCurseUILayer",
			m_attachPath = "./",
			m_ctrlName = "XuanYuanEventChoiceTreasureUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanEventChoiceTreasureUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public new static void StartTask(int _1, int _1, List<int> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, "XuanYuanEventChoiceCurseUITask");
		uIIntentReturnable.SetParam("towerid", _1);
		uIIntentReturnable.SetParam("eventid", _1);
		uIIntentReturnable.SetParam("treasureid", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
	}
}
