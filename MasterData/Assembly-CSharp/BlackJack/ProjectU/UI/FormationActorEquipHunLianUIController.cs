using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FormationActorEquipHunLianUIController : UIControllerBase
{
	public Action EventOnSlotCharChangeClose;

	public Action<int, int, int, int> EventOnSlotCharChange;

	private BattleActorGodDemonInfoUIController m_previewCtrl;

	private FormationActorEditorHunLianUIController m_editCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainRootUIController;

	[AutoBind("./CloseArrow", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeArrow;

	[AutoBind("./HunLianPanelDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_hunLianDummy;

	private BattleActorGodDemonInfoUIController PreviewCtrl
	{
		get
		{
			if (null == m_previewCtrl)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleFormationHunLianPreviewPrefab.prefab");
				if (null == asset)
				{
					return null;
				}
				GameObject gameObject = GameObjectUtility.CloneGameObject(asset, m_hunLianDummy.transform);
				m_previewCtrl = GameObjectUtility.AddControllerToGameObject<BattleActorGodDemonInfoUIController>(gameObject);
			}
			return m_previewCtrl;
		}
	}

	private FormationActorEditorHunLianUIController EditCtrl
	{
		get
		{
			if (null == m_editCtrl)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleFormationHunLianEditPrefab.prefab");
				if (null == asset)
				{
					return null;
				}
				GameObject gameObject = GameObjectUtility.CloneGameObject(asset, m_hunLianDummy.transform);
				m_editCtrl = GameObjectUtility.AddControllerToGameObject<FormationActorEditorHunLianUIController>(gameObject);
				m_editCtrl.EventOnSlotCharChange = OnSlotCharChange;
				m_editCtrl.EventOnSlotCharChangeClose = OnSlotCharChangeClose;
			}
			return m_editCtrl;
		}
	}

	public void ShowInfo(StaticActor _1, bool _1, List<int> _1)
	{
		if (m_previewCtrl != null)
		{
			m_previewCtrl.SetActiveSafely(_1: false);
		}
		EditCtrl.SetActiveSafely(_1: true);
		EditCtrl.ShowInfo(_1, BattleHelper._0024xUb(), BattleHelper._0024vUb(), _1, _1);
		m_mainRootUIController.SetToUIStateExtra("Show", false, false);
	}

	public void ShowInfoForPreview(BattleActorInfo _1, List<int> _1)
	{
		if (m_editCtrl != null)
		{
			m_editCtrl.SetActiveSafely(_1: false);
		}
		PreviewCtrl.SetActiveSafely(_1: true);
		PreviewCtrl.ShowInfo(_1, _1);
		m_mainRootUIController.SetToUIStateExtra("Show", false, false);
	}

	public void ShowInfoForPreview(StaticActor _1, List<int> _1)
	{
		if (m_editCtrl != null)
		{
			m_editCtrl.SetActiveSafely(_1: false);
		}
		PreviewCtrl.SetActiveSafely(_1: true);
		PreviewCtrl.ShowInfo(_1, _1);
		m_mainRootUIController.SetToUIStateExtra("Show", false, false);
	}

	public bool UpdateInfo(StaticActor _1, bool _1, List<int> _1)
	{
		if (!m_mainRootUIController.CheckCurrentUIState("Show"))
		{
			return false;
		}
		ShowInfo(_1, _1, _1);
		return true;
	}

	public void Close()
	{
		m_mainRootUIController.SetToUIStateExtra("Close", false, false);
	}

	private void OnSlotCharChange(int _1, int _1, int _1, int _1)
	{
		if (EventOnSlotCharChange != null)
		{
			EventOnSlotCharChange(_1, _1, _1, _1);
		}
	}

	private void OnSlotCharChangeClose()
	{
		if (EventOnSlotCharChangeClose != null)
		{
			EventOnSlotCharChangeClose();
		}
	}
}
