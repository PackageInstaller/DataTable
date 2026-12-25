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
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateScrollView(List<XYSHeroInfo> p1, string p2, List<XYSHeroInfo> p3 = null)
	{
		foreach (XYSHeroItemUIController heroItemUIController in m_heroItemUIControllers)
		{
			heroItemUIController.SetSelect(p1: false);
			heroItemUIController.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < p1.Count && i < m_heroItemUIControllers.Count; i++)
		{
			m_heroItemUIControllers.get_Item(i).SetActiveSafely(p2: true);
			m_heroItemUIControllers.get_Item(i).m_watchButton.SetActiveSafely(p2: true);
			m_heroItemUIControllers.get_Item(i).InitByHeroInfo(p1.get_Item(i));
			m_heroItemUIControllers.get_Item(i).EventOnHeroItemClick += EventOnHeroItemClick;
			m_heroItemUIControllers.get_Item(i).EventOnHeroItemDetailBtnClick += EventOnHeroItemDetailBtnClick;
			if (p3 == null)
			{
				continue;
			}
			foreach (XYSHeroInfo item in p3)
			{
				if (item.CharId == m_heroItemUIControllers.get_Item(i).m_heroItemInfo.CharId)
				{
					m_heroItemUIControllers.get_Item(i).SetSelect(p1: true);
					break;
				}
			}
		}
		m_sortBtnText.text = p2;
	}

	public void SetTeamSelectNum(int p1, int p2)
	{
		if (p1 != p2)
		{
			m_valueText.text = $"<color=#FF0000>{p1.ToString()}</color>/3";
		}
		else
		{
			m_valueText.text = $"{p1.ToString()}/3";
		}
	}

	private void InitUIItem()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanSwordHeroItemUIPrefab.prefab"), m_content.transform);
		gameObject.SetActiveSafely(p2: true);
		XYSHeroItemUIController xYSHeroItemUIController = GameObjectUtility.AddControllerToGameObject<XYSHeroItemUIController>(gameObject);
		m_heroItemUIControllers.Add(xYSHeroItemUIController);
		xYSHeroItemUIController.SetActiveSafely(p2: false);
		int actorPool = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(XuanYuanSwordTowerClimbData.Instance.TowerId).ActorPool;
		int count = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool).FilterParams.Count;
		for (int i = 0; i < count - 1; i++)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, m_content.transform);
			m_heroItemUIControllers.Add(gameObject2.GetComponent<XYSHeroItemUIController>());
		}
	}
}
