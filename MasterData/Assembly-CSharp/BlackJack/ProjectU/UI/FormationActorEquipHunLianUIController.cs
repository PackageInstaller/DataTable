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
				GameObject p = GameObjectUtility.CloneGameObject(asset, m_hunLianDummy.transform);
				m_previewCtrl = GameObjectUtility.AddControllerToGameObject<BattleActorGodDemonInfoUIController>(p);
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
				GameObject p = GameObjectUtility.CloneGameObject(asset, m_hunLianDummy.transform);
				m_editCtrl = GameObjectUtility.AddControllerToGameObject<FormationActorEditorHunLianUIController>(p);
				m_editCtrl.EventOnSlotCharChange = OnSlotCharChange;
				m_editCtrl.EventOnSlotCharChangeClose = OnSlotCharChangeClose;
			}
			return m_editCtrl;
		}
	}

	public void ShowInfo(StaticActor p1, bool p2, List<int> p3)
	{
		if (m_previewCtrl != null)
		{
			m_previewCtrl.SetActiveSafely(p2: false);
		}
		EditCtrl.SetActiveSafely(p2: true);
		EditCtrl.ShowInfo(p1, BattleHelper._0024EVb(), BattleHelper._0024CVb(), p2, p3);
		m_mainRootUIController.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	public void ShowInfoForPreview(BattleActorInfo p1, List<int> p2)
	{
		if (m_editCtrl != null)
		{
			m_editCtrl.SetActiveSafely(p2: false);
		}
		PreviewCtrl.SetActiveSafely(p2: true);
		PreviewCtrl.ShowInfo(p1, p2);
		m_mainRootUIController.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	public void ShowInfoForPreview(StaticActor p1, List<int> p2)
	{
		if (m_editCtrl != null)
		{
			m_editCtrl.SetActiveSafely(p2: false);
		}
		PreviewCtrl.SetActiveSafely(p2: true);
		PreviewCtrl.ShowInfo(p1, p2);
		m_mainRootUIController.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	public bool UpdateInfo(StaticActor p1, bool p2, List<int> p3)
	{
		if (!m_mainRootUIController.CheckCurrentUIState("Show"))
		{
			return false;
		}
		ShowInfo(p1, p2, p3);
		return true;
	}

	public void Close()
	{
		m_mainRootUIController.SetToUIStateExtra("Close", p2: false, p3: false);
	}

	private void OnSlotCharChange(int p1, int p2, int p3, int p4)
	{
		if (EventOnSlotCharChange != null)
		{
			EventOnSlotCharChange(p1, p2, p3, p4);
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
