using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpAssistDescUIController : UIControllerBase
{
	private GameObjectPool<BattleAssistConditionBaseItemUIController> m_assistHeroPool = new GameObjectPool<BattleAssistConditionBaseItemUIController>();

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistName;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistDesc;

	[AutoBind("./CharacterLayout/Heroitem1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroProto;

	[AutoBind("./CharacterLayout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRoot;

	public int ShowingAssistId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_assistHeroPool.Setup(m_heroProto, m_heroRoot);
	}

	public void ShowDescPanel(PeakArenaAssistInfo _1)
	{
		if (_1 == null)
		{
			HideDescPanel();
			return;
		}
		ShowingAssistId = _1.m_configId;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(ShowingAssistId);
		m_assistHeroPool.Deactive();
		if (configDataBattleAssistInfo == null)
		{
			m_assistName.SetTextSafely(string.Empty);
			m_assistDesc.SetTextSafely(string.Empty);
			return;
		}
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(configDataBattleAssistInfo.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo != null)
		{
			BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_assistHeroPool.Allocate();
			battleAssistConditionBaseItemUIController.SetActiveSafely(_1: true);
			battleAssistConditionBaseItemUIController.UpdateInfo(configDataBattleAssistInfo.EyeCharacter);
			battleAssistConditionBaseItemUIController.Gray(!_1.HasEyeCharacter);
			bool flag = _1.m_stateFlag == PeakArenaAssistInfo.StateFlag.Active;
			for (int i = 0; i < configDataBattleAssistActiveCondGroupInfo.ActiveCondList.Count; i++)
			{
				int num = configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(i);
				ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(num);
				if (configDataBattleAssistActiveCondInfo != null)
				{
					bool flag2 = !_1.m_condData.GetValueSafely(i).Value;
					BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController2 = m_assistHeroPool.Allocate();
					battleAssistConditionBaseItemUIController2.UpdateInfo(configDataBattleAssistActiveCondInfo);
					battleAssistConditionBaseItemUIController2.Gray(!flag & flag2);
				}
			}
		}
		m_assistName.SetTextSafely(configDataBattleAssistInfo.AssistName);
		m_assistDesc.SetTextSafely(configDataBattleAssistInfo.AssistDesc);
		gameObject.SetActiveSafely(_1: true);
	}

	public void HideDescPanel()
	{
		ShowingAssistId = -1;
		gameObject.SetActiveSafely(_1: false);
	}
}
