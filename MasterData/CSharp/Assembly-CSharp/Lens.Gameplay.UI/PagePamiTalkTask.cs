using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pagePamiTalkTask")]
public class PagePamiTalkTask : Page
{
	private const string TEXT_TASK = "text_task";

	private const string TEXT_DESC = "text_desc";

	private const string ON_CLOSE = "onClick_close";

	private const string ON_DETAIL = "onClick_detail";

	protected BinderWrap<string> p_textTask;

	protected BinderWrap<string> p_textDesc;

	protected ActionBinderWrap p_clickClose;

	protected ActionBinderWrap p_clickDetail;

	protected int p_taskId;

	public override void BindComponent()
	{
		base.BindComponent();
		p_textTask = new BinderWrap<string>("text_task", bind);
		p_textDesc = new BinderWrap<string>("text_desc", bind);
		p_clickClose = new ActionBinderWrap("onClick_close", bind);
		p_clickDetail = new ActionBinderWrap("onClick_detail", bind);
	}

	public override void Created()
	{
		p_clickDetail += new UnityAction(ClickDetail);
		p_clickClose += new UnityAction(Close);
	}

	public override void Destroy()
	{
		p_clickDetail -= new UnityAction(ClickDetail);
		p_clickClose -= new UnityAction(Close);
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		CommonUIOptions<int> commonUIOptions = options as CommonUIOptions<int>;
		p_taskId = commonUIOptions.value;
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(p_taskId);
		p_textTask.value = data.name.value;
		p_textDesc.value = data.desc.value;
		AudioManager.Play("Play_SFX_System_UI_PamiPost_Mail_Open_GetTask");
	}

	public void ClickDetail()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, 2);
		luaTable.Set(2, p_taskId);
		luaOptions.Set("jumpParams", luaTable);
		UIManager.Open("pageTask", luaOptions);
	}

	public void Close()
	{
		UIManager.Close<PagePamiTalkTask>();
	}
}
