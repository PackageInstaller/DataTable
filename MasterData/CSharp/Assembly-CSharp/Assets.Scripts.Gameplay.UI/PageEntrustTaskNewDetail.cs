using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Gameplay.UI;

[CSPage("PageEntrustTaskNewDetail")]
public class PageEntrustTaskNewDetail : Azur.Gameplay.UI.Page, IEscSystem, IUISystem
{
	private const string TXT_NAME = "txt_name";

	private const string TXT_DES = "txt_des";

	private const string TROOP = "troop";

	private const string BTN_START = "btn_start";

	private const string BTN_CLOSE = "btn_close";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtDes;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LButton m_btn_start;

	private DungeonEntrustSetTroopShow troop;

	private PageEntrustTaskNewDetailParam m_param;

	private EntrustTaskNewStore store;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_des", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void Created()
	{
		store = StoreManager.GetStore<EntrustTaskNewStore>();
		m_param = options as PageEntrustTaskNewDetailParam;
		m_btn_start = bind.Get<RectTransform>("btn_start").GetComponent<LButton>();
		GameObject go = bind.Get<RectTransform>("troop").gameObject;
		troop = AddComponent<TableComponent<DungeonEntrustSetTroopShow>>().Spawn(go);
		new List<int>();
		List<int> showTeamInterim = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData((int)m_param.TaskId).showTeamInterim;
		troop.LockMode(showTeamInterim);
		TDTrainTask data = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData((int)m_param.TaskId);
		m_txtDes.Value = data.dec.value;
		m_txtName.Value = data.taskName.value;
		m_btn_start.SetActive(_active: true);
		m_btn_start.onClick.RemoveAllListeners();
		m_btn_start.onClick.AddListener(OnClickStart);
		m_btnClose.Remove = OnClickStart;
		m_btnClose.Add = OnCloseBtnClick;
	}

	public void OnEsc()
	{
		troop.RequestClosePage(name);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	private void OnClickStart()
	{
		store.DoStart(m_param.SelectType, m_param.TaskId);
	}

	private void OnCloseBtnClick()
	{
		UIManager.Close(name);
	}
}
