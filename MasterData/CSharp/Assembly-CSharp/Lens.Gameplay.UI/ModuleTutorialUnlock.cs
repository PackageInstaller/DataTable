using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleTutorialUnlock : BaseUIModulesUnlock
{
	private int _currentGuideId;

	private InputManager.KeyCallback _cachedCallback;

	private LuaTable _guideInputContext;

	private bool _managedGuide;

	private int _guideViewEpoch;

	public ModuleTutorialUnlock()
	{
		m_moduleName = "moduleTutorial";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			_currentGuideId = 0;
			_cachedCallback = null;
			ExternalManager.AddEvent(EExternalEventType.GuideTutorialStart, EventTutorialStart);
			ExternalManager.AddEvent(EExternalEventType.GuideTutorialEnd, EventTutorialEnd);
			return;
		}
		ExternalManager.RemoveEvent(EExternalEventType.GuideTutorialStart, EventTutorialStart);
		ExternalManager.RemoveEvent(EExternalEventType.GuideTutorialEnd, EventTutorialEnd);
		if (_currentGuideId != 0)
		{
			ClearData();
		}
	}

	public override bool IsUnlock()
	{
		return false;
	}

	private void EventTutorialStart(BaseEventArgs data)
	{
		if (!(data is ModuleTutorialEventArgs e))
		{
			return;
		}
		int currentGuideId = e.luaTable.Get<int>("guideId");
		LuaTable luaTable = e.luaTable.Get<LuaTable>("guideInputContext");
		if (luaTable != null && !GuideContextBoolean(luaTable, "isLive"))
		{
			luaTable.Dispose();
			return;
		}
		_guideInputContext?.Dispose();
		_guideInputContext = luaTable;
		_managedGuide = luaTable != null;
		_guideViewEpoch++;
		ModuleTutorialOptions options = new ModuleTutorialOptions
		{
			luaTable = e.luaTable
		};
		_cachedCallback = e.luaTable.Get<InputManager.KeyCallback>("mainTutorialKeyHandler");
		m_dynamicOptions = options;
		if (_currentGuideId != 0)
		{
			if (!(UIManager.GetPage("pageMainCity") is PageMainCity pageMainCity))
			{
				return;
			}
			UISubModule subModule = pageMainCity.moduleCtrl.GetSubModule("moduleTutorial");
			if (subModule != null && subModule.isActive)
			{
				(pageMainCity.moduleCtrl.GetSubModule("moduleTutorial").script as ModuleTutorial)?.Refresh(options);
			}
		}
		else
		{
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EMainTutorial, OnKeyPress);
		}
		isUnlocked = true;
		_currentGuideId = currentGuideId;
	}

	private void EventTutorialEnd(BaseEventArgs data)
	{
		if (data is ModuleTutorialEventArgs e)
		{
			using LuaTable other = e.luaTable.Get<LuaTable>("guideInputContext");
			if ((!_managedGuide || SameGuideContext(_guideInputContext, other)) && _currentGuideId == e.luaTable.Get<int>("guideId"))
			{
				ClearData();
			}
			return;
		}
		if (!_managedGuide)
		{
			ClearData();
		}
	}

	private void ClearData()
	{
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EMainTutorial, OnKeyPress);
		_cachedCallback = null;
		_guideInputContext?.Dispose();
		_guideInputContext = null;
		_managedGuide = false;
		_guideViewEpoch++;
		_currentGuideId = 0;
		isUnlocked = false;
	}

	private static bool GuideContextBoolean(LuaTable context, string method, params object[] args)
	{
		if (context == null)
		{
			return false;
		}
		using LuaFunction luaFunction = context.Get<LuaFunction>(method);
		object[] array = luaFunction?.Call(args);
		bool flag = default;
		int num;
		if (array != null && array.Length != 0)
		{
			object obj = array[0];
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
	}

	private static bool SameGuideContext(LuaTable current, LuaTable other)
	{
		if (current != null && other != null && current.Get<int>("runId") == other.Get<int>("runId") && current.Get<int>("phaseId") == other.Get<int>("phaseId") && current.Get<int>("nodeId") == other.Get<int>("nodeId"))
		{
			return current.Get<int>("viewId") == other.Get<int>("viewId");
		}
		return false;
	}

	private void OnKeyPress(bool isPress)
	{
		LuaTable guideInputContext = _guideInputContext;
		int guideViewEpoch = _guideViewEpoch;
		if (!_managedGuide || (isPress && GuideContextBoolean(guideInputContext, "isLive") && GuideContextBoolean(guideInputContext, "canInput", "MainInput/MainTutorial", null)))
		{
			InputManager.KeyCallback cachedCallback = _cachedCallback;
			if (guideViewEpoch == _guideViewEpoch)
			{
				cachedCallback?.Invoke(isPress);
			}
		}
	}
}
