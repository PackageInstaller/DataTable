using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageNetCheck")]
public class PageNetCheck : Page, IEscSystem, IUISystem, ICheckable
{
	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_ERROR_TIPS = "txtErrorTips";

	protected const string BTN_CHECK = "btnCheck";

	protected const string NODE_CHECKING = "nodeChecking";

	protected const string TXT_CHECK_LABLE = "txt_CheckLable";

	protected const string BTN_CHECK_VALID = "btnCheckValid";

	protected const string SCROLL_CHECK_LIST = "scroll_checkList";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtErrorTips;

	protected LButtonBinderWrap<UnityAction> m_btnCheck;

	protected GameObjectBinderWrapBool m_nodeChecking;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCheckLable;

	protected LButtonBinderWrapBool m_btnCheckValid;

	protected LTableViewBinderWrapTable m_scrollCheckList;

	private UnityAction<GameObject, int, bool, CellNetCheckItem> m_scroll_checkList_CellNetCheckItem_action;

	private TableComponent<CellNetCheckItem> m_scroll_checkListCellNetCheckItemTable;

	private ENetCheckState netCheckState;

	private int clickCloseNum;

	private int maxClickCloseNum = 2;

	private Dictionary<ENetCheckState, NetCheckBtnStatus> mBtnStatusDict;

	private Dictionary<ENetCheckEntry, NetCheckEntry> mCheckDict;

	private NetCheckStore netCheckStore = StoreManager.GetStore<NetCheckStore>();

	private void AddscrollCheckListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellCheckItem")
		{
			CellNetCheckItem cellNetCheckItem = m_scroll_checkListCellNetCheckItemTable.Spawn(go, index);
			m_scroll_checkList_CellNetCheckItem_action?.Invoke(go, index, isAn, cellNetCheckItem);
			cellNetCheckItem.OnRefresh(mCheckDict.get_Item((ENetCheckEntry)index));
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtErrorTips = new LTextMeshProUGUIBinderWrap<string>("txtErrorTips", bind);
		m_btnCheck = new LButtonBinderWrap<UnityAction>("btnCheck", bind);
		m_nodeChecking = new GameObjectBinderWrapBool("nodeChecking", bind);
		m_txtCheckLable = new LTextMeshProUGUIBinderWrap<string>("txt_CheckLable", bind);
		m_btnCheckValid = new LButtonBinderWrapBool("btnCheckValid", bind);
		m_scrollCheckList = new LTableViewBinderWrapTable("scroll_checkList", bind);
		m_scroll_checkListCellNetCheckItemTable = AddComponent<TableComponent<CellNetCheckItem>>();
		m_scrollCheckList.SetOnAddAction(AddscrollCheckListAction);
	}

	public override void Created()
	{
		mBtnStatusDict = new Dictionary<ENetCheckState, NetCheckBtnStatus>
		{
			{
				ENetCheckState.None,
				new NetCheckBtnStatus("开始检测", ENetCheckState.None, OnClickStart)
			},
			{
				ENetCheckState.Checking,
				new NetCheckBtnStatus("检测中...", ENetCheckState.Checking, OnClickChecking)
			},
			{
				ENetCheckState.Success,
				new NetCheckBtnStatus("确认", ENetCheckState.Success, OnClickSuccess)
			},
			{
				ENetCheckState.Fail,
				new NetCheckBtnStatus("确定并复制错误信息", ENetCheckState.Fail, OnClickFail)
			}
		};
		mCheckDict = new Dictionary<ENetCheckEntry, NetCheckEntry>
		{
			{
				ENetCheckEntry.DNS,
				new NetCheckEntry("域名解析", ENetCheckState.None, ENetCheckEntry.DNS)
			},
			{
				ENetCheckEntry.Ping,
				new NetCheckEntry("PING检测", ENetCheckState.None, ENetCheckEntry.Ping)
			},
			{
				ENetCheckEntry.WebAccess,
				new NetCheckEntry("网页访问检测", ENetCheckState.None, ENetCheckEntry.WebAccess)
			}
		};
		m_btnClose.Add = ExecuteAndCheckPageCanClose;
		m_btnCheck.Add = OnClickCheckBtnEvent;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_scrollCheckList.Count = mCheckDict.Count;
	}

	public override void OnClose()
	{
		ResetProperty();
		m_btnClose.Remove = ExecuteAndCheckPageCanClose;
		m_btnCheck.Remove = OnClickCheckBtnEvent;
		base.OnClose();
	}

	public void OnEsc()
	{
		ExecuteAndCheckPageCanClose();
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	private void ExecuteCheck()
	{
		if (netCheckState != ENetCheckState.Checking)
		{
			SetCheckState(ENetCheckState.Checking);
			clickCloseNum = 0;
		}
	}

	private void ExecuteAndCheckPageCanClose()
	{
		clickCloseNum++;
		if (netCheckState == ENetCheckState.Checking && clickCloseNum < maxClickCloseNum)
		{
			string data = "当前正在进行网络检测,再次点击将中断检测,退出当前页面";
			AzurWorld.FlymsgManager.ShowNormalMsg(data);
		}
		else
		{
			UIManager.Close(name);
		}
	}

	private void ResetProperty()
	{
		SetCheckState(ENetCheckState.None);
		clickCloseNum = 0;
	}

	private void SetCheckState(ENetCheckState state)
	{
		if (state != netCheckState)
		{
			netCheckState = state;
			NetCheckBtnStatus netCheckBtnStatus = mBtnStatusDict.get_Item(state);
			m_btnCheckValid.Value = true;
			m_txtCheckLable.Value = netCheckBtnStatus.Name;
		}
	}

	private void OnClickCheckBtnEvent()
	{
		mBtnStatusDict.get_Item(netCheckState).Execute();
	}

	private void OnClickStart()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = "整个检查过程预计持续2~3分钟,是否开始网络检查？";
		pageCommonTipParams.txtTitle = "网络检查";
		pageCommonTipParams.confirmCallback = ExecuteCheck;
		GameUtil.ShowNetCommonTip(pageCommonTipParams);
	}

	private void OnClickChecking()
	{
		SetCheckState(ENetCheckState.Fail);
	}

	private void OnClickSuccess()
	{
		UIManager.Close(name);
	}

	private void OnClickFail()
	{
		GUIUtility.systemCopyBuffer = "测试复制错误信息";
		SetCheckState(ENetCheckState.Success);
	}
}
