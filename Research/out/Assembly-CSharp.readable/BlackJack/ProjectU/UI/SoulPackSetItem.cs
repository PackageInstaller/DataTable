using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulPackSetItem : ScrollItemBaseUIController
{
	public CommonItemIconUIController[] m_slotSoulCtrl = new CommonItemIconUIController[3];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./ItemDummy/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemDummy/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemDummy/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./UpImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnUp;

	[AutoBind("./UpImage/UpGrayImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goUpGrey;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSel;

	[AutoBind("./TriImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCur;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goState;

	public Action onTopChange;

	public SoulPlanInfo PlanInfo;

	public CommonItemIconUIController[] mSoulSet = new CommonItemIconUIController[3];

	public GameObject mGosetOne;

	public GameObject mGosetTwo;

	public GameObject mGosetThree;

	public void ShowAdd()
	{
		PlanInfo = null;
		m_goState.SetToUIStateExtra("New");
		SetSelect(p1: false);
		m_goCur.SetActive(value: false);
	}

	public void Show(SoulPlanInfo p1, bool p2, CharacterDetailDataType p3)
	{
		PlanInfo = p1;
		m_goUpGrey.SetActiveSafely(!p1.m_isTop);
		m_goCur.SetActiveSafely(p2);
		m_txtName.text = p1.m_name;
		if (p1.m_instanceId == 0)
		{
			m_goState.SetToUIStateExtra("Present");
		}
		else
		{
			m_goState.SetToUIStateExtra("Other");
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		for (int i = 0; i < PlanInfo.m_soulInstanceIds.Length; i++)
		{
			if (m_slotSoulCtrl[i] == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
				PrefabControllerCreater.CreateAllControllers(gameObject);
				switch (i)
				{
				case 0:
					gameObject.transform.SetParent(m_itemDummy1.transform, worldPositionStays: false);
					break;
				case 1:
					gameObject.transform.SetParent(m_itemDummy2.transform, worldPositionStays: false);
					break;
				case 2:
					gameObject.transform.SetParent(m_itemDummy3.transform, worldPositionStays: false);
					break;
				}
				m_slotSoulCtrl[i] = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
				m_slotSoulCtrl[i].Init();
				m_slotSoulCtrl[i].RegisterDefaultItemClick();
			}
			if (m_slotSoulCtrl[i] != null)
			{
				SoulItemInfo soulItemInfo = projectUPlayerContext.GamePlayer._0024LiD<SoulItemInfo>(PlanInfo.m_soulInstanceIds[i]);
				if (soulItemInfo != null)
				{
					m_slotSoulCtrl[i].SetItemInfo(soulItemInfo, p2: false, p3);
				}
				else
				{
					m_slotSoulCtrl[i].SetNoItemInfo();
				}
			}
		}
	}

	public void UpdateSoulState()
	{
		for (int i = 0; i < m_slotSoulCtrl.Length; i++)
		{
			if (m_slotSoulCtrl[i] != null && m_slotSoulCtrl[i].BagItem is SoulItemInfo soulItemInfo)
			{
				m_slotSoulCtrl[i].SetLock(soulItemInfo.IsLocked);
				m_slotSoulCtrl[i].SetDiscard(soulItemInfo.PreDiscard);
				m_slotSoulCtrl[i].UpdateSoulLabel(soulItemInfo);
			}
		}
	}

	public void OnCreate()
	{
		Init(this);
		m_btnUp.OnClick.RemoveAllListeners();
		m_btnUp.OnClick.AddListener(OnTopFlag);
	}

	public void SetSelect(bool p1)
	{
		m_goSel.SetActiveSafely(p1);
		if (PlanInfo != null && PlanInfo.m_instanceId > 0)
		{
			m_btnUp.SetActiveSafely(PlanInfo.m_isTop | p1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void OnTopFlag()
	{
		if (PlanInfo == null || PlanInfo.m_instanceId == 0)
		{
			return;
		}
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int p = 0;
		if (!obj.GamePlayer._0024Xbe(PlanInfo.m_instanceId, !PlanInfo.m_isTop, out p))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		SoulStonePlanTopSetNetTask soulStonePlanTopSetNetTask = new SoulStonePlanTopSetNetTask(PlanInfo.m_instanceId, !PlanInfo.m_isTop);
		soulStonePlanTopSetNetTask.EventOnStop += (Task task) =>
		{
			if (task is SoulStonePlanTopSetNetTask soulStonePlanTopSetNetTask2)
			{
				if (soulStonePlanTopSetNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(soulStonePlanTopSetNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else if (onTopChange != null)
				{
					onTopChange();
				}
			}
		};
		soulStonePlanTopSetNetTask.Start();
	}
}
