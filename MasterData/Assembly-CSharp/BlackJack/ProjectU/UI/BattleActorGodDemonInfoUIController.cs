using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleActorGodDemonInfoUIController : UIControllerBase
{
	private GodDemonHunLianSimpleUIController m_hunLianCtrl;

	private CareerDescPanelUIController m_careerDescPanelCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_closeBtn;

	[AutoBind("./HunLianGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hunLianPanel;

	[AutoBind("./HunLianGroup/JobTypePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_careerDescPanel;

	public static BattleActorGodDemonInfoUIController Bind(Transform p1)
	{
		if (null == p1)
		{
			return null;
		}
		BattleActorGodDemonInfoUIController battleActorGodDemonInfoUIController = null;
		if (p1.childCount > 0)
		{
			battleActorGodDemonInfoUIController = p1.GetChild(0).GetComponent<BattleActorGodDemonInfoUIController>();
			if (null == battleActorGodDemonInfoUIController)
			{
				battleActorGodDemonInfoUIController = p1.GetComponentInChildren<BattleActorGodDemonInfoUIController>();
			}
		}
		if (null != battleActorGodDemonInfoUIController)
		{
			return battleActorGodDemonInfoUIController;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleActorHunLianPanelUIPrefab.prefab");
		if (null == asset)
		{
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<BattleActorGodDemonInfoUIController>(GameObjectUtility.CloneGameObject(asset, p1));
	}

	protected override void OnBindFiledsCompleted()
	{
		if (null != m_closeBtn)
		{
			m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
		}
		m_hunLianCtrl = GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSimpleUIController>(m_hunLianPanel);
		m_careerDescPanelCtrl = GameObjectUtility.AddControllerToGameObject<CareerDescPanelUIController>(m_careerDescPanel);
	}

	public void ShowInfo(BattleActorInfo p1, List<int> p2, bool p3 = false)
	{
		if (p1 != null)
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("Show");
			}
			m_hunLianCtrl.UpdateView(p1.BattleActor, p2);
			m_careerDescPanelCtrl.SetActiveSafely(p3);
			if (p3)
			{
				m_careerDescPanelCtrl.UpdatePanel(p1.CareerType);
			}
		}
	}

	public void ShowInfo(StaticActor p1, List<int> p2)
	{
		if (p1 != null)
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("Show");
			}
			m_hunLianCtrl.UpdateView(p1, p2);
		}
	}

	private void OnCloseBtnClick()
	{
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Close");
		}
	}
}
