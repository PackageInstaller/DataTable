using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class ActDispatchAreaListItem : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string IMG_ICON = "img_icon";

	private const string GB_DISPATCHING = "gb_dispatching";

	private const string GB_COMPLETE = "gb_complete";

	private const string GB_SELECT = "gb_select";

	private const string GB_NORMAL = "gb_normal";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_gbDispatching;

	private GameObjectBinderWrapBool m_gbComplete;

	private GameObjectBinderWrapBool m_gbSelect;

	private GameObjectBinderWrapBool m_gbNormal;

	private Action<ActDispatchAreaListItem, bool> m_selectCall;

	public TDGameEventsKiboTourGroup Info;

	public bool IsSelect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_gbDispatching = new GameObjectBinderWrapBool("gb_dispatching", bind);
		m_gbComplete = new GameObjectBinderWrapBool("gb_complete", bind);
		m_gbSelect = new GameObjectBinderWrapBool("gb_select", bind);
		m_gbNormal = new GameObjectBinderWrapBool("gb_normal", bind);
	}

	public override void Created()
	{
	}

	public void Refresh()
	{
		GameActDispatchSetStore store = StoreManager.GetStore<GameActDispatchSetStore>();
		bool flag = store.CurrAreaCfg.id == Info.id;
		m_gbSelect.Value = flag;
		m_gbNormal.Value = !flag;
		IsSelect = flag;
		int areaState = store.GetAreaState(Info.id);
		m_gbDispatching.Value = areaState == 0;
		m_gbComplete.Value = areaState == 1;
	}

	public void SetData(TDGameEventsKiboTourGroup info, int index, Action<ActDispatchAreaListItem, bool> selectCall)
	{
		Info = info;
		m_selectCall = selectCall;
		m_txtName.Value = info.name.value;
		m_imgIcon.Value = info.icon[0];
		gameObject.GetComponent<LButton>().onClick.AddListener(OnClick);
		Refresh();
		if (m_gbSelect.Value)
		{
			m_selectCall(this, arg2: false);
		}
	}

	public void OnClick()
	{
		m_selectCall(this, arg2: true);
	}

	public void DoClick()
	{
		m_selectCall(this, arg2: false);
	}
}
