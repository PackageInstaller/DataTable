using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomForbidUIController : UIControllerBase
{
	public Action EventOnHeroAdd;

	public GameObject m_heroPrefabObj;

	private List<int> m_heroIds;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/Empty", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_emptyTrans;

	[AutoBind("./Detail/ButtonGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/Tip/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./Detail/SelectScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_heroScrollView;

	[AutoBind("./Detail/SelectScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_heroItemPool;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath);
		m_heroPrefabObj = GameObjectInstanteUtil.Instantiate(p, m_heroScrollView.viewport);
		m_heroPrefabObj.SetActiveSafely(p2: false);
		PoolInfo poolInfoByName = m_heroItemPool.GetPoolInfoByName(m_heroScrollView.prefabPoolName);
		poolInfoByName.prefab.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<PVPLobbyRoomForbidHeroUIController>(poolInfoByName.prefab);
		m_heroItemPool.EventOnPoolObjectCreated += OnHeroItemCreated;
		m_heroItemPool.CreatePools();
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateInfo(List<int> p1, bool p2)
	{
		ConfigDataPVPLobbySetupInfo setUpCnf = PVPLobbyRoomUtil.SetUpCnf;
		m_heroIds = p1;
		int count = p1.Count;
		bool flag = PVPLobbyRoomUtil.IsHost();
		count += (flag ? 1 : 0);
		m_heroScrollView.totalCount = count;
		int p3 = ((!p2) ? m_heroScrollView.StartItemIndex : 0);
		m_heroScrollView.RefillCells(p3, p2);
		string p4 = p1.Count + "/" + setUpCnf.IgnoreCharMax;
		MonoExtension.SetTextSafely(p2: (p1.Count <= setUpCnf.IgnoreCharMax) ? UIUtility.AddColorTag(p4, "#785442") : UIUtility.AddColorTag(p4), p1: m_numTxt);
		m_emptyTrans.SetActiveSafely(count < 1);
	}

	protected void OnHeroItemCreated(string p1, GameObject p2)
	{
		PVPLobbyRoomForbidHeroUIController component = p2.gameObject.GetComponent<PVPLobbyRoomForbidHeroUIController>();
		component.Init(m_heroPrefabObj);
		component.EventOnUIItemNeedFill = OnHeroItemFill;
		component.EventOnHeroDelete = OnHeroItemDelete;
		component.EventOnHeroAdd = OnAddHeroBtnClick;
	}

	protected void OnHeroItemFill(UIControllerBase p1)
	{
		PVPLobbyRoomForbidHeroUIController pVPLobbyRoomForbidHeroUIController = p1 as PVPLobbyRoomForbidHeroUIController;
		if (!(pVPLobbyRoomForbidHeroUIController == null))
		{
			int p2 = ((pVPLobbyRoomForbidHeroUIController.ItemIndex < m_heroIds.Count) ? m_heroIds.get_Item(pVPLobbyRoomForbidHeroUIController.ItemIndex) : 0);
			pVPLobbyRoomForbidHeroUIController.UpdateView(p2);
		}
	}

	protected void OnHeroItemDelete(int p1)
	{
		if (m_heroIds.Contains(p1))
		{
			m_heroIds.Remove(p1);
			UpdateInfo(m_heroIds, p2: false);
		}
	}

	protected void OnAddHeroBtnClick()
	{
		if (EventOnHeroAdd != null)
		{
			EventOnHeroAdd();
		}
	}
}
