using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XYSCharacterSelectUIController : UIControllerBase
{
	public readonly List<XYSHeroItemUIController> m_heroItemUIControllers = new List<XYSHeroItemUIController>();

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/TeamValue/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/FilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterButton;

	[AutoBind("./Detail/FilterButton/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortBtnText;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	public event Action<BaseHeroItemUIController> EventOnHeroItemClick;

	public event Action<XYSHeroItemUIController> EventOnHeroItemDetailBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitUIItem();
	}

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateScrollView(List<XYSHeroInfo> _1, string _1, List<XYSHeroInfo> _1 = null)
	{
		foreach (XYSHeroItemUIController heroItemUIController in m_heroItemUIControllers)
		{
			heroItemUIController.SetSelect(_1: false);
			heroItemUIController.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < _1.Count && i < m_heroItemUIControllers.Count; i++)
		{
			m_heroItemUIControllers.get_Item(i).SetActiveSafely(_1: true);
			m_heroItemUIControllers.get_Item(i).m_watchButton.SetActiveSafely(_1: true);
			m_heroItemUIControllers.get_Item(i).InitByHeroInfo(_1.get_Item(i));
			m_heroItemUIControllers.get_Item(i).EventOnHeroItemClick += EventOnHeroItemClick;
			m_heroItemUIControllers.get_Item(i).EventOnHeroItemDetailBtnClick += EventOnHeroItemDetailBtnClick;
			if (_1 == null)
			{
				continue;
			}
			foreach (XYSHeroInfo item in _1)
			{
				if (item.CharId == m_heroItemUIControllers.get_Item(i).m_heroItemInfo.CharId)
				{
					m_heroItemUIControllers.get_Item(i).SetSelect(_1: true);
					break;
				}
			}
		}
		m_sortBtnText.text = _1;
	}

	public void SetTeamSelectNum(int _1, int _1)
	{
		if (_1 != _1)
		{
			m_valueText.text = $"<color=#FF0000>{_1.ToString()}</color>/3";
		}
		else
		{
			m_valueText.text = $"{_1.ToString()}/3";
		}
	}

	private void InitUIItem()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanSwordHeroItemUIPrefab.prefab"), m_content.transform);
		gameObject.SetActiveSafely(_1: true);
		XYSHeroItemUIController xYSHeroItemUIController = GameObjectUtility.AddControllerToGameObject<XYSHeroItemUIController>(gameObject);
		m_heroItemUIControllers.Add(xYSHeroItemUIController);
		xYSHeroItemUIController.SetActiveSafely(_1: false);
		int actorPool = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(XuanYuanSwordTowerClimbData.Instance.TowerId).ActorPool;
		int count = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool).FilterParams.Count;
		for (int i = 0; i < count - 1; i++)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, m_content.transform);
			m_heroItemUIControllers.Add(gameObject2.GetComponent<XYSHeroItemUIController>());
		}
	}
}
