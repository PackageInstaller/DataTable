using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterAssistInfoUIController : UIControllerBase
{
	private GameObjectPool<CharacterAssistCharItemUIController> m_charItemPool = new GameObjectPool<CharacterAssistCharItemUIController>();

	private CharacterAssistCharItemUIController m_curCharItem;

	private List<ConfigDataBattleAssistInfo> m_assistInfos = new List<ConfigDataBattleAssistInfo>();

	private GameObjectPool<BattleAssistConditionBaseItemUIController> m_assistCondPool = new GameObjectPool<BattleAssistConditionBaseItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitBtn;

	[AutoBind("./MainRoot/Detail1/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descScrollView;

	[AutoBind("./MainRoot/Detail1/DescScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./MainRoot/Detail1/DescScrollView/Viewport/Content/HeadItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headItem;

	[AutoBind("./MainRoot/Detail2/FormationGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_formationGroup;

	[AutoBind("./MainRoot/Detail2/FormationGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./MainRoot/Detail2/FormationGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./MainRoot/Detail2/FormationGroup/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_heroScrollRect;

	[AutoBind("./MainRoot/Detail2/FormationGroup/DescScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup;

	[AutoBind("./MainRoot/Detail2/FormationGroup/DescScrollView/Viewport/Content/HeroGroup/ConditionItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_conditionItem1;

	[AutoBind("./MainRoot/Detail2/FormationGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_assistDescText;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public UIProcess CreateShowPanelState(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Open" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1)
	{
		UpdateHeadList(_1);
		UpdateAssistInfo();
	}

	public void CleanCache()
	{
		m_curCharItem = null;
	}

	private void UpdateHeadList(int _1 = 0)
	{
		m_charItemPool.Deactive();
		m_assistInfos.Clear();
		foreach (KeyValuePair<int, ConfigDataBattleAssistInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleAssistInfo())
		{
			if (item.Value.EyeCharacter != 0 && item.Value.ShowCharacter)
			{
				m_assistInfos.Add(item.Value);
			}
		}
		m_assistInfos.Sort(SortItems);
		int num = _1;
		if (num == 0)
		{
			num = ((m_curCharItem != null) ? m_curCharItem.ConfAssist.EyeCharacter : m_assistInfos.get_Item(0).EyeCharacter);
		}
		foreach (ConfigDataBattleAssistInfo assistInfo in m_assistInfos)
		{
			bool _2 = false;
			CharacterAssistCharItemUIController characterAssistCharItemUIController = m_charItemPool.Allocate(out _2);
			if (_2)
			{
				characterAssistCharItemUIController.EventOnItemClick += CharItemClick;
			}
			characterAssistCharItemUIController.ShowItem(assistInfo, HasStaticActor(assistInfo.EyeCharacter));
			if (num == assistInfo.EyeCharacter)
			{
				m_curCharItem = characterAssistCharItemUIController;
				m_curCharItem.SetSelect(_1: true);
			}
			else
			{
				characterAssistCharItemUIController.SetSelect(_1: false);
			}
		}
	}

	private bool HasStaticActor(int _1)
	{
		foreach (IStaticActor item in m_playerContext.GamePlayer._0024AhD())
		{
			if (item._0024QeC() == _1)
			{
				return true;
			}
		}
		return false;
	}

	private void CharItemClick(CharacterAssistCharItemUIController _1)
	{
		if (!(m_curCharItem == _1))
		{
			m_curCharItem.SetSelect(_1: false);
			m_curCharItem = _1;
			m_curCharItem.SetSelect(_1: true);
			UpdateAssistInfo();
		}
	}

	private int SortItems(ConfigDataBattleAssistInfo _1, ConfigDataBattleAssistInfo _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.EyeCharacter);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.EyeCharacter);
		int rarity = (int)configDataCharacterInfo.Rarity;
		Rarity rarity2 = configDataCharacterInfo2.Rarity;
		int num = 0;
		int num2 = (int)(rarity2 - rarity);
		int result = _1.ID - _1.ID;
		if (num2 != 0)
		{
			return num2;
		}
		return result;
	}

	public void ResetToTop(int _1 = 0)
	{
		m_heroScrollRect.normalizedPosition = Vector2.one;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_charItemPool.Setup(m_headItem.gameObject, m_content);
		m_headItem.SetActiveSafely(_1: false);
		m_quitBtn.onClick.AddListener(OnQuitCb);
		m_assistCondPool.Setup(m_conditionItem1.gameObject, m_heroGroup);
		m_conditionItem1.SetActiveSafely(_1: false);
	}

	private void OnQuitCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void UpdateAssistInfo()
	{
		ConfigDataBattleAssistInfo confAssist = ((m_curCharItem != null) ? m_curCharItem.ConfAssist : m_assistInfos.get_Item(0));
		m_assistCondPool.Deactive();
		if (!string.IsNullOrEmpty(confAssist.Icon))
		{
			m_iconImage.sprite = AssetUtility.GetSprite(confAssist.Icon);
		}
		m_nameText.text = ConfigDataUtils._0024kGb(confAssist.SceneNameStrKey);
		m_assistDescText.text = ConfigDataUtils._0024kGb(confAssist.AssistDescStrKey);
		bool  = false;
		BattleAssistConditionBaseItemUIController battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out );
		battleAssistConditionBaseItemUIController.UpdateInfo(confAssist.EyeCharacter);
		Button btn = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
		btn.onClick.RemoveAllListeners();
		btn.onClick.AddListener(() =>
		{
			CharacterAssistTipUITask.StartTask(btn.gameObject, confAssist.EyeCharacter, null);
		});
		ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(confAssist.AssistActiveCondGroup);
		if (configDataBattleAssistActiveCondGroupInfo == null)
		{
			return;
		}
		foreach (int activeCond in configDataBattleAssistActiveCondGroupInfo.ActiveCondList)
		{
			ConfigDataBattleAssistActiveCondInfo activeCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(activeCond);
			if (activeCondInfo != null)
			{
				battleAssistConditionBaseItemUIController = m_assistCondPool.Allocate(out );
				battleAssistConditionBaseItemUIController.UpdateInfo(activeCondInfo);
				Button orAddComponent = battleAssistConditionBaseItemUIController.gameObject.GetOrAddComponent<Button>();
				orAddComponent.onClick.RemoveAllListeners();
				orAddComponent.onClick.AddListener(() =>
				{
					CharacterAssistTipUITask.StartTask(btn.gameObject, 0, activeCondInfo);
				});
			}
		}
	}
}
