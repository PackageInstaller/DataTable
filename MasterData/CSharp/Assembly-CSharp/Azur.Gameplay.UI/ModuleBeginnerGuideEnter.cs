using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class ModuleBeginnerGuideEnter : UIModule
{
	protected const string NODE_GUIDE = "nodeGuide";

	protected const string BTN_GUIDE = "btnGuide";

	protected const string TXT_DESC = "txtDesc";

	protected GameObjectBinderWrapBool m_nodeGuide;

	protected LButtonBinderWrap<UnityAction> m_btnGuide;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private int m_curSubGuideId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_nodeGuide = new GameObjectBinderWrapBool("nodeGuide", bind);
		m_btnGuide = new LButtonBinderWrap<UnityAction>("btnGuide", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
	}

	public override void Created()
	{
		m_btnGuide.Add = OnClickGuide;
		m_nodeGuide.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnGuide.Remove = OnClickGuide;
		m_curSubGuideId = 0;
	}

	public void OnRefresh(int targetId)
	{
		TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(targetId);
		int currentSubGuideId = ((data != null) ? data.guides_jumpid : 0);
		SetCurrentSubGuideId(currentSubGuideId);
	}

	private void SetCurrentSubGuideId(int subGuideId)
	{
		m_curSubGuideId = subGuideId;
		bool flag = BeginnerGuideHelper.CheckGuideUnlockStatus(m_curSubGuideId);
		m_nodeGuide.Value = flag;
		if (flag)
		{
			TDJourneyGuidesSubCategory data = TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetData(m_curSubGuideId);
			m_txtDesc.Value = data.name.value;
		}
	}

	private void OnClickGuide()
	{
		BeginnerGuideHelper.OpenBeginnerGuide(m_curSubGuideId, showBackButton: true);
	}
}
