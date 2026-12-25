using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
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
		GameObject p = Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangBGUIPrefab.prefab"), m_imageDummy.transform);
		m_bguiController = GameObjectUtility.AddControllerToGameObject<FillColorBGUIController>(p);
		m_bguiController.Init(FillColorWallPaintingUIController.MuralMode.Share);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(int p1)
	{
		Debug.Log($"RefreshUI bigMuralId:{p1}");
		m_bigMuralId = p1;
		m_bguiController.ShowBigMural(p1, p2: true);
		RefreshLeftRightBtnUI();
		RefreshShareRewardUI();
	}

	public void SwitchBigMural(bool p1)
	{
		if (m_canShareBigMuralList.Count <= 1)
		{
			Debug.LogError("SwitchBigMural Error!");
			return;
		}
		int count = m_canShareBigMuralList.Count;
		int num = m_canShareBigMuralList.IndexOf(m_bigMuralId);
		int index = 0;
		if (p1)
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
		m_bguiController.ShowBigMural(m_bigMuralId, p2: true);
		RefreshLeftRightBtnUI();
		Debug.Log($"SwitchBigMural turnLeft:{p1} bigMuralId:{m_bigMuralId}");
	}

	public void HideUIForShare(bool p1)
	{
		if (p1)
		{
			m_backButton.SetActiveSafely(p2: false);
			m_shareButton.SetActiveSafely(p2: false);
			m_previousButton.SetActiveSafely(p2: false);
			m_nextButton.SetActiveSafely(p2: false);
			m_firstShareReward.SetActiveSafely(p2: false);
		}
		else
		{
			m_backButton.SetActiveSafely(p2: true);
			m_shareButton.SetActiveSafely(p2: true);
			m_previousButton.SetActiveSafely(p2: true);
			m_nextButton.SetActiveSafely(p2: true);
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
			m_previousButton.SetActiveSafely(p2: false);
			m_nextButton.SetActiveSafely(p2: false);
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
			m_firstShareReward.SetActiveSafely(p2: false);
			m_shareButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("baocun", p2: true);
		}
		else
		{
			m_firstShareReward.SetActiveSafely(p2: false);
			m_shareButton.GetComponent<CommonUIStateController>().SetToUIStateExtra("baocun", p2: true);
		}
	}
}
