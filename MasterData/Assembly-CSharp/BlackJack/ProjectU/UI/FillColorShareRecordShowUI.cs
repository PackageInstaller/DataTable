using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FillColorShareRecordShowUI : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public FillColorBGUIController m_bguiController;

	public int m_bigMuralId;

	public List<int> m_canShareBigMuralList = new List<int>();

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imageDummy;

	[AutoBind("./Detail/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareButton;

	[AutoBind("./Detail/PreviousButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previousButton;

	[AutoBind("./Detail/NextButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextButton;

	[AutoBind("./Detail/FirstShareReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_firstShareReward;

	[AutoBind("./Detail/FirstShareReward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_shareRewardIconImage;

	[AutoBind("./Detail/FirstShareReward/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shareRewardCounttext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		GameObject gameObject = Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangBGUIPrefab.prefab"), m_imageDummy.transform);
		m_bguiController = GameObjectUtility.AddControllerToGameObject<FillColorBGUIController>(gameObject);
		m_bguiController.Init(FillColorWallPaintingUIController.MuralMode.Share);
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(int _1)
	{
		Debug.Log($"RefreshUI bigMuralId:{_1}");
		m_bigMuralId = _1;
		m_bguiController.ShowBigMural(_1, _1: true);
		RefreshLeftRightBtnUI();
		RefreshShareRewardUI();
	}

	public void SwitchBigMural(bool _1)
	{
		if (m_canShareBigMuralList.Count <= 1)
		{
			Debug.LogError("SwitchBigMural Error!");
			return;
		}
		int count = m_canShareBigMuralList.Count;
		int num = m_canShareBigMuralList.IndexOf(m_bigMuralId);
		int index = 0;
		if (_1)
		{
			if (num == 0)
			{
				Debug.LogError("SwitchBigMural 无法向左切换");
			}
			else
			{
				index = num - 1;
			}
		}
		else if (num == count - 1)
		{
			Debug.LogError("SwitchBigMural 无法向右切换");
		}
		else
		{
			index = num + 1;
		}
		m_bigMuralId = m_canShareBigMuralList.get_Item(index);
		m_bguiController.ShowBigMural(m_bigMuralId, _1: true);
		RefreshLeftRightBtnUI();
		Debug.Log($"SwitchBigMural turnLeft:{_1} bigMuralId:{m_bigMuralId}");
	}

	public void HideUIForShare(bool _1)
	{
		if (_1)
		{
			m_backButton.SetActiveSafely(_1: false);
			m_shareButton.SetActiveSafely(_1: false);
			m_previousButton.SetActiveSafely(_1: false);
			m_nextButton.SetActiveSafely(_1: false);
			m_firstShareReward.SetActiveSafely(_1: false);
		}
		else
		{
			m_backButton.SetActiveSafely(_1: true);
			m_shareButton.SetActiveSafely(_1: true);
			m_previousButton.SetActiveSafely(_1: true);
			m_nextButton.SetActiveSafely(_1: true);
			RefreshShareRewardUI();
		}
	}

	public void RefreshLeftRightBtnUI()
	{
		m_canShareBigMuralList.Clear();
		foreach (int item in DunHuangHelper.GetMuralInfoIdsByActivity(DunHuangHelper.GetDunHuangActivityId()))
		{
			if (DunHuangHelper.HasBigMuralUnlockedAndFillColor(item))
			{
				m_canShareBigMuralList.Add(item);
			}
		}
		if (m_canShareBigMuralList.Count == 0)
		{
			m_previousButton.SetActiveSafely(_1: false);
			m_nextButton.SetActiveSafely(_1: false);
		}
		else
		{
			int num = m_canShareBigMuralList.IndexOf(m_bigMuralId);
			m_previousButton.SetActiveSafely(num != 0);
			m_nextButton.SetActiveSafely(num != m_canShareBigMuralList.Count - 1);
		}
	}

	private void RefreshShareRewardUI()
	{
		if (DunHuangHelper.HasAnyMuralShared(DunHuangHelper.GetDunHuangActivityId()))
		{
			m_firstShareReward.SetActiveSafely(_1: false);
			return;
		}
		m_firstShareReward.SetActiveSafely(_1: true);
		m_shareButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("fenxiang", true);
		ConfigDataMailInfo dunHuangShareMailInfo = DunHuangHelper.GetDunHuangShareMailInfo();
		if (dunHuangShareMailInfo.Attachments.Count > 0)
		{
			ItemInfo itemInfo = dunHuangShareMailInfo.Attachments.get_Item(0);
			ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(itemInfo.ItemId, itemInfo.ItemType);
			m_shareRewardCounttext.text = itemInfo.Count.ToString();
			m_shareRewardIconImage.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		}
	}
}
