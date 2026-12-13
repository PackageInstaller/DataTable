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
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath);
		m_heroPrefabObj = GameObjectInstanteUtil.Instantiate(gameObject, m_heroScrollView.viewport);
		m_heroPrefabObj.SetActiveSafely(_1: false);
		PoolInfo poolInfoByName = m_heroItemPool.GetPoolInfoByName(m_heroScrollView.prefabPoolName);
		poolInfoByName.prefab.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<PVPLobbyRoomForbidHeroUIController>(poolInfoByName.prefab);
		m_heroItemPool.EventOnPoolObjectCreated += OnHeroItemCreated;
		m_heroItemPool.CreatePools();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateInfo(List<int> _1, bool _1)
	{
		ConfigDataPVPLobbySetupInfo setUpCnf = PVPLobbyRoomUtil.SetUpCnf;
		m_heroIds = _1;
		int count = _1.Count;
		bool flag = PVPLobbyRoomUtil.IsHost();
		count += (flag ? 1 : 0);
		m_heroScrollView.totalCount = count;
		int num = ((!_1) ? m_heroScrollView.StartItemIndex : 0);
		m_heroScrollView.RefillCells(num, _1);
		string text = _1.Count + "/" + setUpCnf.IgnoreCharMax;
		text = ((_1.Count <= setUpCnf.IgnoreCharMax) ? UIUtility.AddColorTag(text, "#785442") : UIUtility.AddColorTag(text));
		m_numTxt.SetTextSafely(text);
		m_emptyTrans.SetActiveSafely(count < 1);
	}

	protected void OnHeroItemCreated(string _1, GameObject _1)
	{
		PVPLobbyRoomForbidHeroUIController component = _1.gameObject.GetComponent<PVPLobbyRoomForbidHeroUIController>();
		component.Init(m_heroPrefabObj);
		component.EventOnUIItemNeedFill = OnHeroItemFill;
		component.EventOnHeroDelete = OnHeroItemDelete;
		component.EventOnHeroAdd = OnAddHeroBtnClick;
	}

	protected void OnHeroItemFill(UIControllerBase _1)
	{
		PVPLobbyRoomForbidHeroUIController pVPLobbyRoomForbidHeroUIController = _1 as PVPLobbyRoomForbidHeroUIController;
		if (!(pVPLobbyRoomForbidHeroUIController == null))
		{
			int num = ((pVPLobbyRoomForbidHeroUIController.ItemIndex < m_heroIds.Count) ? m_heroIds.get_Item(pVPLobbyRoomForbidHeroUIController.ItemIndex) : 0);
			pVPLobbyRoomForbidHeroUIController.UpdateView(num);
		}
	}

	protected void OnHeroItemDelete(int _1)
	{
		if (m_heroIds.Contains(_1))
		{
			m_heroIds.Remove(_1);
			UpdateInfo(m_heroIds, _1: false);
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
