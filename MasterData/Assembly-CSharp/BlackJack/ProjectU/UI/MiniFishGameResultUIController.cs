using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameResultUIController : UIControllerBase
{
	private GameObjectPoolIns m_pool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/ScoreGroup/TargetScoreGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_targetScore;

	[AutoBind("./Root/ScoreGroup/ThisRoundScoreGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_score;

	[AutoBind("./Root/FishPanel/ReachGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reachGroup;

	[AutoBind("./Root/FishPanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_fishParent;

	[AutoBind("./Root/FishPanel/ScrollView/Viewport/Content/ItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_fishprefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool = new GameObjectPoolIns();
		m_pool.Setup(m_fishprefab.gameObject, m_fishParent.gameObject);
	}

	public UIProcess CreateProcess(string p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1, p3: false, p4: true));
	}

	public void UpdateView(int p1, int p2, List<int> p3)
	{
		p3?.Sort(FishGameUtils.FishSortFunction);
		int num = p3?.Count ?? 0;
		m_pool.Deactive();
		int num2 = 0;
		int num3 = 1;
		for (int i = 0; i < num; i++)
		{
			if (num2 != p3.get_Item(i))
			{
				UpdateFishInfo(num2, num3);
				num2 = p3.get_Item(i);
				num3 = 1;
			}
			else
			{
				num3++;
			}
		}
		UpdateFishInfo(num2, num3);
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(p1);
		m_score.text = p2.ToString();
		if (configDataFishLevelInfo != null)
		{
			m_targetScore.text = configDataFishLevelInfo.AimScore.ToString();
		}
		bool flag = configDataFishLevelInfo != null && p2 >= configDataFishLevelInfo.AimScore;
		m_reachGroup.SetActiveSafely(flag);
		if (flag)
		{
			m_reachGroup.SetToUIStateExtra("Show");
		}
	}

	private void UpdateFishInfo(int p1, int p2)
	{
		ConfigDataFishInfo configDataFishInfo = ConfigDataLoader.Instance.GetConfigDataFishInfo(p1);
		if (configDataFishInfo != null)
		{
			bool p3 = false;
			GameObject gameObject = m_pool.Allocate(out p3);
			gameObject.transform.Find("QualityImage").GetComponent<Image>().sprite = FishGameUtils.GetFishSpriteByRarity(configDataFishInfo.Rarity);
			gameObject.transform.Find("FishImage").GetComponent<Image>().sprite = AssetUtility.GetSprite(configDataFishInfo.Icon);
			gameObject.transform.Find("Text").GetComponent<Text>().text = p2.ToString();
		}
	}
}
