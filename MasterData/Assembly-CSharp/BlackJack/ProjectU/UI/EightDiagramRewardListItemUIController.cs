using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramRewardListItemUIController : UIControllerBase
{
	private ConfigDataEightDiagramLevelInfo m_levelInfo;

	private GameObjectPool<EightDiagramRewardItemController> m_rewardItemPool = new GameObjectPool<EightDiagramRewardItemController>();

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_levelNameText;

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_bossLevelNameText;

	[AutoBind("./TitleGroup/BossIcon", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_bossIconImage;

	[AutoBind("./TitleGroup/Nature", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_bossSignImage;

	[AutoBind("./RewardGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardItemProto;

	[AutoBind("./RewardGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemPool.Setup(m_rewardItemProto, m_rewardItemRoot);
	}

	public void UpdateView(ConfigDataEightDiagramLevelInfo _1, bool _1 = false)
	{
		m_levelInfo = _1;
		if (m_levelNameText != null)
		{
			m_levelNameText.text = ConfigDataUtils._0024kGb(m_levelInfo.NameStrKey);
		}
		if (_1)
		{
			UpdateBossInfo();
		}
		UpdateDropItemInfo();
	}

	private void UpdateDropItemInfo()
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_levelInfo.NormalDropId, out var );
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_levelInfo.HardDropId, out var _2);
		EightDiagramRewardInfo eightDiagramRewardInfo = GameStaticVar.gamePlayer._0024xQd(m_levelInfo.ID);
		if (eightDiagramRewardInfo == null)
		{
			eightDiagramRewardInfo = new EightDiagramRewardInfo();
		}
		m_rewardItemPool.Deactive();
		foreach (BagItem item in )
		{
			m_rewardItemPool.Allocate().FillInfo(item, _1: true, eightDiagramRewardInfo.GotNormalReward);
		}
		foreach (BagItem item2 in _2)
		{
			m_rewardItemPool.Allocate().FillInfo(item2, _1: false, eightDiagramRewardInfo.GotHardReward);
		}
	}

	private void UpdateBossInfo()
	{
		m_bossLevelNameText.text = ConfigDataUtils._0024kGb(m_levelInfo.NameStrKey);
		string rewardBossImage = m_levelInfo.RewardBossImage;
		if (!string.IsNullOrEmpty(rewardBossImage))
		{
			m_bossIconImage.sprite = AssetUtility.GetSprite(rewardBossImage);
		}
		string normalSignIconPath = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_levelInfo.ActorSign).NormalSignIconPath;
		m_bossSignImage.sprite = AssetUtility.GetSprite(normalSignIconPath);
	}
}
