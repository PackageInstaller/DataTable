using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueWayPointTipUIController : UIControllerBase
{
	private List<CommonItemIconUIController> m_rewardItems = new List<CommonItemIconUIController>();

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Root/Root/Detail/GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goButton;

	[AutoBind("./Root/Root/Detail/TopGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Root/Root/Detail/TopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Root/Root/Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/Root/Detail/PossibleGetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Root/Root/Detail/PossibleGetGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardDummyRoot;

	[AutoBind("./Root/Root/Detail/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardTip;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItems.Clear();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardRoot.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.SetActiveSafely(_1: false);
		foreach (GameObject child in m_rewardDummyRoot.GetChildren())
		{
			if (child.transform.name.Contains("Dummy"))
			{
				CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(gameObject, child.transform));
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetActiveSafely(_1: false);
				m_rewardItems.Add(commonItemIconUIController);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1)
	{
		ConfigDataXiyouWayPointGroupInfo configDataXiyouWayPointGroupInfo = ConfigDataLoader.Instance.GetConfigDataXiyouWayPointGroupInfo(_1);
		ConfigDataXiyouWayPointTypeInfo configDataXiyouWayPointTypeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouWayPointTypeInfo((int)configDataXiyouWayPointGroupInfo.Type);
		m_image.sprite = AssetUtility.GetSprite(configDataXiyouWayPointTypeInfo.Icon);
		m_nameText.text = configDataXiyouWayPointTypeInfo.Name;
		m_descText.text = configDataXiyouWayPointTypeInfo.Desc;
		m_scrollView.ScrollToTop();
		m_rewardRoot.SetActiveSafely(_1: false);
		m_rewardTip.SetActiveSafely(_1: false);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (int rewardDroupGroup in configDataXiyouWayPointGroupInfo.RewardDroupGroupList)
		{
			UIUtility.AddItemInfoToListByDropGroup(rewardDroupGroup, list);
		}
		if (list.Count > 0)
		{
			for (int i = 0; i < m_rewardItems.Count; i++)
			{
				if (i < list.Count)
				{
					m_rewardItems.get_Item(i).SetItemInfo(list.get_Item(i), _1: false);
					m_rewardItems.get_Item(i).SetActiveSafely(_1: true);
				}
				else
				{
					m_rewardItems.get_Item(i).SetActiveSafely(_1: false);
				}
			}
			m_rewardRoot.SetActiveSafely(_1: true);
		}
		else if (configDataXiyouWayPointGroupInfo.Type == XiyouWayPointType.XiyouWayPointType_Chest)
		{
			m_rewardTip.SetActiveSafely(_1: true);
		}
	}

	public void UpdatePos(GameObject _1)
	{
		Vector3 position = _1.transform.position;
		m_itemRoot.gameObject.transform.position = position;
		RectTransform rectTransform = gameObject.transform as RectTransform;
		RectTransform rectTransform2 = m_itemRoot.gameObject.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		if (!(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector2 anchoredPosition = rectTransform2.anchoredPosition;
			anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, -1f * rectTransform.rect.width / 2f, rectTransform.rect.width / 2f - rectTransform2.rect.width);
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, -1f * rectTransform.rect.height / 2f + rectTransform2.rect.height / 2f, rectTransform.rect.height / 2f - rectTransform2.rect.height / 2f);
			rectTransform2.anchoredPosition = anchoredPosition;
		}
	}
}
