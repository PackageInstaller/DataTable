using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2CharListUIController : UIControllerBase
{
	private GameObjectPool<CTriditionalStyleType2CharListItemUIController> m_itemPool = new GameObjectPool<CTriditionalStyleType2CharListItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ScrollView/Viewport/Content/ItemBigGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleType2CharListItemUIController>(m_itemObj);
		m_itemPool.Setup(m_itemObj, m_itemRoot);
		m_itemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		m_itemPool.Deactive();
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(p1);
		if (configDataCTriditionalStyleEntryExtInfo == null)
		{
			return;
		}
		m_itemPool.Deactive();
		foreach (ConfigDataCTriditionalStyleExtCharsInfo value in ConfigDataLoader.Instance.GetAllConfigDataCTriditionalStyleExtCharsInfo().Values)
		{
			if (value.GroupId == configDataCTriditionalStyleEntryExtInfo.CharGroupId)
			{
				bool p2 = false;
				CTriditionalStyleType2CharListItemUIController cTriditionalStyleType2CharListItemUIController = m_itemPool.Allocate(out p2);
				if (p2)
				{
					cTriditionalStyleType2CharListItemUIController.Init();
				}
				cTriditionalStyleType2CharListItemUIController.UpdateItem(value.ID);
			}
		}
		m_scrollRect.verticalNormalizedPosition = 1f;
	}
}
