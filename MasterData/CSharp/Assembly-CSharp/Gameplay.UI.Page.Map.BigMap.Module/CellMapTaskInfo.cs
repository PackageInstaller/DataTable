using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellMapTaskInfo : UIModule
{
	private const string DESC = "desc";

	private const string GO_UNDONE = "go_undone";

	private const string GO_DONE = "go_done";

	private const string COLOR_UNDONE = "color_undone";

	private const string COLOR_DONE = "color_done";

	private const string COUNT = "count";

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private GameObjectBinderWrapBool m_goUndone;

	private GameObjectBinderWrapBool m_goDone;

	private LImageBinderWrapColor m_colorUndone;

	private LImageBinderWrapColor m_colorDone;

	private LTextMeshProUGUIBinderWrap<string> m_count;

	private CellTaskTargetInfoData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_goUndone = new GameObjectBinderWrapBool("go_undone", bind);
		m_goDone = new GameObjectBinderWrapBool("go_done", bind);
		m_colorUndone = new LImageBinderWrapColor("color_undone", bind);
		m_colorDone = new LImageBinderWrapColor("color_done", bind);
		m_count = new LTextMeshProUGUIBinderWrap<string>("count", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(CellTaskTargetInfoData data, int index)
	{
		m_data = data;
		m_desc.Value = data.desc;
		m_count.Value = $"{data.currCount}/{data.needCount}";
		m_goUndone.Value = data.goUndone;
		m_goDone.Value = data.goDone;
		m_colorUndone.Value = data.colorUndone;
		m_colorDone.Value = data.colorDone;
	}

	public void setDataContent(CellTaskTargetInfoData data, int index)
	{
		SetDataContent(data, index);
	}
}
