using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using XLua;

namespace Azur.Gameplay.Task;

public class TaskEntityOpenBook : TaskEntityBase
{
	private const string BookPageName = "pageLibraryBookBrowse";

	private int m_BookId;

	private bool m_Persist;

	private IEventDispatcher<EWorldEvent>.Listener m_PageCloseListener;

	private bool m_WaitingPageClose;

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TriggerOver);
	}

	public void TriggerOver()
	{
		if (GetState() && !IsComplate() && !IsStepOver() && !m_WaitingPageClose && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			if (m_PageCloseListener == null)
			{
				m_PageCloseListener = OnPageClose;
			}
			m_WaitingPageClose = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnInteractPageClose, m_PageCloseListener);
			OpenBookPage();
		}
	}

	private void OpenBookPage()
	{
		TaskOpenBookData contentData = GetContentData<TaskOpenBookData>();
		m_BookId = contentData.bookId;
		m_Persist = contentData.persist;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("bookBrowseId", m_BookId);
		luaTable.Set("forceShowBookId", m_BookId);
		LuaManager.UIOpen("pageLibraryBookBrowse", luaTable, OnBookPageOpen);
	}

	private void OnBookPageOpen(bool success)
	{
	}

	private void OnPageClose(EWorldEvent id, VarList args)
	{
		if (args.GetString(0) == "pageLibraryBookBrowse")
		{
			CompleteBookWait();
		}
	}

	private void CompleteBookWait()
	{
		if (m_WaitingPageClose && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			ClearPageCloseListener();
			StepOver();
			Complate();
		}
	}

	public override void Complate()
	{
		ClearPageCloseListener();
		base.Complate();
	}

	public override void Delete()
	{
		ClearPageCloseListener();
		m_BookId = 0;
		m_Persist = false;
		base.Delete();
	}

	private void ClearPageCloseListener()
	{
		if (m_WaitingPageClose)
		{
			m_WaitingPageClose = false;
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnInteractPageClose, m_PageCloseListener);
		}
	}
}
