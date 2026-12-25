using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2SelectTreasureUIController : UIControllerBase
{
	private GameObjectPool<CTriditionStyleSelectBufItemUIController> m_treasureItemPool = new GameObjectPool<CTriditionStyleSelectBufItemUIController>();

	private GameObjectPool<CTriditionalStyleType2EnvItemUIController> m_envItemPool = new GameObjectPool<CTriditionalStyleType2EnvItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Battlefield/ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	[AutoBind("./Root/Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fightButtonStateCtrl;

	[AutoBind("./Root/Detail/ChiYouButton (1)", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charDetailButton;

	[AutoBind("./Root/Detail/ChiYouButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_treasureExplainButton;

	[AutoBind("./Root/Battlefield/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_envItemRoot;

	[AutoBind("./Root/Battlefield/Group/EnvItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_envItemObj;

	[AutoBind("./Root/Detail/ItemAll", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureRoot;

	[AutoBind("./Root/Detail/ItemAll/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treasureObj;

	public event Action<int> EventOnTreasureItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CTriditionStyleSelectBufItemUIController>(m_treasureObj);
		m_treasureItemPool.Setup(m_treasureObj, m_treasureRoot);
		m_treasureObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleType2EnvItemUIController>(m_envItemObj);
		m_envItemPool.Setup(m_envItemObj, m_envItemRoot);
		m_envItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, List<int> p2)
	{
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(p1);
		m_envItemPool.Deactive();
		foreach (int initAssistId in configDataCTriditionalStyleEntryExtInfo.InitAssistIds)
		{
			bool p3 = false;
			m_envItemPool.Allocate(out p3).UpdateItem(initAssistId);
		}
		m_treasureItemPool.Deactive();
		foreach (int item in p2)
		{
			bool p4 = false;
			CTriditionStyleSelectBufItemUIController cTriditionStyleSelectBufItemUIController = m_treasureItemPool.Allocate(out p4);
			if (p4)
			{
				cTriditionStyleSelectBufItemUIController.Init(OnTreasureItemClick);
			}
			cTriditionStyleSelectBufItemUIController.UpdateItem(item, 0);
		}
	}

	public void UpdateSelectState(int p1)
	{
		foreach (CTriditionStyleSelectBufItemUIController item in m_treasureItemPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.UpdateSelect(p1);
			}
		}
		m_fightButtonStateCtrl.SetToUIStateExtra((p1 != 0) ? "Normal" : "Gray");
	}

	private void OnTreasureItemClick(int p1)
	{
		if (EventOnTreasureItemClick != null)
		{
			EventOnTreasureItemClick(p1);
		}
	}
}
