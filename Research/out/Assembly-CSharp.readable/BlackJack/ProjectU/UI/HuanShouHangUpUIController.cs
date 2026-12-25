using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouHangUpUIController : UIControllerBase
{
	private List<HuanShouHangUpResourceItemUIController> m_itemCtrlList = new List<HuanShouHangUpResourceItemUIController>();

	private List<HuanShouHangUpComposeRewardUIController> m_composeRewardList = new List<HuanShouHangUpComposeRewardUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardPreviewButton;

	[AutoBind("./Detail/ParyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_wishButton;

	[AutoBind("./Detail/MiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Detail/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_composeProgressStateCtrl;

	[AutoBind("./Detail/ProgressBar/ActivateBG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_composeProgressImage;

	[AutoBind("./Detail/ProgressBar/ActivateBG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_composeRewardPreviewItemRoot;

	[AutoBind("./Detail/ItemGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_crystalFragmentItemImage;

	[AutoBind("./Detail/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crystalFragmentCountText;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_crystalFragmentButton;

	public event Action<int> EventOnResourcePointItemClick;

	public event Action<int, GameObject> EventOnComposeRewardItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrlList.Clear();
		foreach (GameObject child in m_itemRoot.GetChildren())
		{
			HuanShouHangUpResourceItemUIController huanShouHangUpResourceItemUIController = GameObjectUtility.AddControllerToGameObject<HuanShouHangUpResourceItemUIController>(child);
			huanShouHangUpResourceItemUIController.Init();
			huanShouHangUpResourceItemUIController.EventOnButtonClick += OnResourcePointItemClick;
			m_itemCtrlList.Add(huanShouHangUpResourceItemUIController);
		}
		m_composeRewardList.Clear();
		foreach (GameObject child2 in m_composeRewardPreviewItemRoot.GetChildren())
		{
			if (child2.transform.name.Contains("WinLevel"))
			{
				HuanShouHangUpComposeRewardUIController huanShouHangUpComposeRewardUIController = GameObjectUtility.AddControllerToGameObject<HuanShouHangUpComposeRewardUIController>(child2);
				huanShouHangUpComposeRewardUIController.EventOnButtonClick += OnComposeRewardItemClick;
				m_composeRewardList.Add(huanShouHangUpComposeRewardUIController);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void OnTick()
	{
		foreach (HuanShouHangUpResourceItemUIController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.gameObject.activeSelf)
			{
				itemCtrl.OnTick();
			}
		}
	}

	public void UpdatePanel(List<int> p1, List<int> p2, bool p3 = false)
	{
		foreach (HuanShouHangUpResourceItemUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.SetActiveSafely(p2: false);
		}
		foreach (int item in p1)
		{
			int num = p1.IndexOf(item);
			if (num < m_itemCtrlList.Count)
			{
				m_itemCtrlList.get_Item(num).SetActiveSafely(p2: true);
				m_itemCtrlList.get_Item(num).UpdateItem(item);
			}
		}
		if (p2.Any())
		{
			m_crystalFragmentButton.SetActiveSafely(p2: true);
			m_composeProgressStateCtrl.gameObject.SetActiveSafely(p2: true);
			int fragmentCount = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalComposeInfo(p2.Last()).FragmentCount;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId));
			int num2 = ((configDataItemInfo != null) ? GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType) : 0);
			m_composeProgressImage.fillAmount = Mathf.Clamp((float)num2 * 1f / (float)fragmentCount, 0f, 1f);
			for (int i = 0; i < m_composeRewardList.Count; i++)
			{
				HuanShouHangUpComposeRewardUIController huanShouHangUpComposeRewardUIController = m_composeRewardList.get_Item(i);
				if (i < p2.Count)
				{
					huanShouHangUpComposeRewardUIController.SetActiveSafely(p2: true);
					huanShouHangUpComposeRewardUIController.UpdateItem(p2.get_Item(i), i + 1, fragmentCount, m_composeRewardPreviewItemRoot.GetComponent<RectTransform>().rect.width);
				}
				else
				{
					huanShouHangUpComposeRewardUIController.SetActiveSafely(p2: false);
				}
			}
			m_composeProgressStateCtrl.SetToUIStateExtra(p3 ? "LevelUp" : "Normal");
			m_crystalFragmentItemImage.sprite = AssetUtility.GetSprite(configDataItemInfo?.ItemIcon);
			m_crystalFragmentCountText.text = num2.ToString();
		}
		else
		{
			m_crystalFragmentButton.SetActiveSafely(p2: false);
			m_composeProgressStateCtrl.gameObject.SetActiveSafely(p2: false);
		}
	}

	private void OnResourcePointItemClick(int p1)
	{
		if (EventOnResourcePointItemClick != null)
		{
			EventOnResourcePointItemClick(p1);
		}
	}

	private void OnComposeRewardItemClick(int p1, GameObject p2)
	{
		if (EventOnComposeRewardItemClick != null)
		{
			EventOnComposeRewardItemClick(p1, p2);
		}
	}
}
