using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("打开书籍界面【关卡】", 0)]
[Category("世界/玩法")]
[Description("打开/发放书籍")]
public class PlayableOpenLibraryBookTestNode : BasePlayableFlowNode
{
	[ShowIf("bookBrowseId", 0, false)]
	[Name("书籍系列ID", 0)]
	public int seriesId;

	[Name("具体读物ID", 0)]
	[Description("大于0时优先使用，直接打开该读物")]
	public int bookBrowseId;

	[Name("强制显示", 0)]
	[Description("未收藏时也显示内容")]
	public bool forceShow;

	[Name("书籍进收藏", 0)]
	[Description("打开UI前请求服务器发放书籍，使用具体读物ID；具体读物ID为0时使用书籍系列ID的第一本")]
	public bool requestGetBook;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("打开", OnOpenInput);
		m_Out = AddFlowOutput("完成");
	}

	private void OnOpenInput(Flow flow)
	{
		int targetBookId = bookBrowseId;
		if (targetBookId <= 0)
		{
			targetBookId = GetFirstBookIdBySeriesId(seriesId);
		}
		Action onBookPageClosed = () =>
		{
			m_Out?.Call(default);
		};
		if (requestGetBook)
		{
			RequestGetBook(targetBookId, () =>
			{
				OpenBookPage(targetBookId, onBookPageClosed);
			});
		}
		else
		{
			OpenBookPage(targetBookId, onBookPageClosed);
		}
	}

	private void OpenBookPage(int targetBookId, Action onClose)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		if (targetBookId > 0)
		{
			luaOptions.Set("bookBrowseId", targetBookId);
			if (forceShow)
			{
				luaOptions.Set("forceShowBookId", targetBookId);
			}
		}
		else
		{
			luaOptions.Set("seriesId", seriesId);
			luaOptions.Set("forceShow", forceShow);
		}
		luaOptions.Set("closeCB", onClose);
		UIManager.Open("pageLibraryBookBrowse", luaOptions);
	}

	private void RequestGetBook(int targetBookId, Action onComplete)
	{
		if (targetBookId <= 0)
		{
			onComplete?.Invoke();
			return;
		}
		ReadHandbookGet readHandbookGet = ProtoFactory.Get<ReadHandbookGet>();
		readHandbookGet.bookId = (uint)targetBookId;
		readHandbookGet.getType = 1u;
	}

	private static int GetFirstBookIdBySeriesId(int id)
	{
		if (id <= 0)
		{
			return 0;
		}
		TDLibrarySeries data = TDBaseTable<TDLibrarySeriesTable, TDLibrarySeries, int>.GetData(id);
		if (data.subId == null || data.subId.Count <= 0)
		{
			return 0;
		}
		return data.subId.get_Item(0);
	}
}
