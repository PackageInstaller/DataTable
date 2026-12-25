using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationResidentRewardUIController : UIControllerBase
{
	private GameObjectPool<GDTribulationResidentRewardItemUIController> m_itemPool = new GameObjectPool<GDTribulationResidentRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./LeftGroup/ItemRoot/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./LeftGroup/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_killFxName;

	[AutoBind("./RawImage", AutoBindAttribute.InitState.NotInit, false)]
	public RawImage m_rawImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<GDTribulationResidentRewardItemUIController>(m_rewardItemObj);
		m_itemPool.Setup(m_rewardItemObj, m_rewardItemRoot);
		m_rewardItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		int p2 = 0;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		List<int> residentRewardList = GDTribulationMainUtil.GetResidentRewardList(p1, out p2);
		m_itemPool.Deactive();
		foreach (int item in residentRewardList)
		{
			GDTribulationResidentRewardItemUIController gDTribulationResidentRewardItemUIController = m_itemPool.Allocate(out var p3);
			if (p3)
			{
				gDTribulationResidentRewardItemUIController.Init();
			}
			gDTribulationResidentRewardItemUIController.UpdateItem(p1, item);
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(configDataGDTribulationEntryInfo.KillEffectId);
		m_killFxName.SetTextSafely(configDataCharacterKillEffectInfo.Name);
	}
}
