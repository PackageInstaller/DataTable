using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceCurseUITask(string p1) : XuanYuanEventChoiceTreasureUITask(p1)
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

	public new static void StartTask(int p1, int p2, List<int> p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, "XuanYuanEventChoiceCurseUITask");
		uIIntentReturnable.SetParam("towerid", p1);
		uIIntentReturnable.SetParam("eventid", p2);
		uIIntentReturnable.SetParam("treasureid", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true);
	}
}
