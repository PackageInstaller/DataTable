using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeSweepItemUIController : UIControllerBase
{
	private GameObjectPool<CommonItemIconUIController> m_itemCtrls = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./DetailGroup/RaidGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_raidGroup;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailGroup;

	[AutoBind("./DetailGroup/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconDummy;

	[AutoBind("./DetailGroup/UndoneText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_undoneText;

	[AutoBind("./DetailGroup/RaidGroup/RaidButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_raidButton;

	[AutoBind("./DetailGroup/DescTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descTextGroup;

	[AutoBind("./DetailGroup/RaidGroup/EnergyCostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyCostGroup;

	[AutoBind("./DetailGroup/RaidGroup/EnergyCostGroup/CostValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costValueText;

	[AutoBind("./DetailGroup/DifficultvalueTxt", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./DetailGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./DetailGroup/RaidGroup/RaidButton/RecommandText", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_recommandText;

	public BossChallengeExLevelInfo LevelInfo { get; private set; }

	public bool IsLock { get; private set; }

	public bool IsPass { get; private set; }

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<BossChallengeExLevelInfo> EventOnItem;

	public event Action<BossChallengeExLevelInfo> EventOnSweepCb;

	public void ShowItem(BossChallengeExLevelInfo p1, int p2 = 0)
	{
		LevelInfo = p1;
		ConfigDataBossChallengeExLevelInfo confExLevelInfo = p1.ConfExLevelInfo;
		BossChallengeExLevelSate state = p1.State;
		IsPass = state != BossChallengeExLevelSate.New;
		m_text.text = confExLevelInfo.LevelDifficulty.ToString();
		m_costValueText.text = confExLevelInfo.EnergySuccess.ToString();
		m_raidGroup.SetActiveSafely(p2: true);
		if (!IsPass)
		{
			m_raidGroup.SetActiveSafely(p2: false);
		}
		m_recommandText.SetActiveSafely(p2 == p1.Id && IsPass);
		UpdateDropReward();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemCtrls.Setup(asset, m_itemGroup);
		m_raidButton.onClick.AddListener(OnSaoDangCb);
	}

	private void UpdateDropReward()
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(LevelInfo.ConfExLevelInfo.SweepDropId, out var p);
		m_itemCtrls.Deactive();
		for (int i = 0; i < p.Count; i++)
		{
			bool p2 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemCtrls.Allocate(out p2);
			if (p2)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p.get_Item(i), p.get_Item(i).m_count > 0);
			}
		}
	}

	private void OnClickCb()
	{
		if (EventOnItem != null)
		{
			EventOnItem(LevelInfo);
		}
	}

	private void OnSaoDangCb()
	{
		if (EventOnSweepCb != null)
		{
			EventOnSweepCb(LevelInfo);
		}
	}
}
