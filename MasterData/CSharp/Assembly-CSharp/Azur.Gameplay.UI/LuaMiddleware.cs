using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class LuaMiddleware : IMiddleware
{
	private LuaTable m_table;

	private LuaFunction m_createModule;

	private LuaFunction m_createPage;

	private LuaFunction m_addPageUpdateHandler;

	private LuaFunction m_removePageUpdateHandler;

	private LuaFunction m_sendMsg;

	private LuaFunction m_checkUIOpen;

	private LuaFunction m_createPreviewNpc;

	public void Initialize()
	{
	}

	public void InitLuaAdapter(LuaTable table)
	{
		m_table = table;
		m_createModule = m_table.Get<LuaFunction>("createModule");
		m_createPage = m_table.Get<LuaFunction>("createPage");
		m_addPageUpdateHandler = m_table.Get<LuaFunction>("addPageUpdateHandler");
		m_removePageUpdateHandler = m_table.Get<LuaFunction>("removePageUpdateHandler");
		m_sendMsg = m_table.Get<LuaFunction>("sendMsg");
		m_checkUIOpen = m_table.Get<LuaFunction>("checkUIOpen");
		m_createPreviewNpc = m_table.Get<LuaFunction>("createPreviewNpc");
	}

	public void OnPreTrigger(EUIStatus eve, Page p)
	{
	}

	public void OnPostTrigger(EUIStatus eve, Page p)
	{
	}

	public LuaUIOptions GetLuaOptions(LuaTable tab = null)
	{
		LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
		if (tab == null)
		{
			tab = LuaManager.GetLuaEnv().NewTable();
		}
		luaUIOptions.table = tab;
		return luaUIOptions;
	}

	public void InitLuaSubModuleConfig(LuaTable table)
	{
	}

	public LuaTable GetSubModuleConfig(string uiName)
	{
		UISubModuleCfg subModuleConfig = UIManager.moduleConfigMap.GetSubModuleConfig(uiName);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("uiName", subModuleConfig.uiName);
		luaTable.Set("pfPath", subModuleConfig.pfPath);
		luaTable.Set("scriptPath", subModuleConfig.scriptPath);
		luaTable.Set("update", subModuleConfig.bNeedUpdate);
		return luaTable;
	}

	public void InitLuaShorCutInputMap(LuaTable table)
	{
	}

	public LuaTable CreateModule(string name)
	{
		return m_createModule?.Func<string, LuaTable>(name);
	}

	public LuaTable CreatePage(string name, string path)
	{
		return m_createPage?.Func<string, string, LuaTable>(name, path);
	}

	public void AddPageUpdateHandler(int id, LuaTable scriptObject, LuaFunction func)
	{
		m_addPageUpdateHandler?.Action(id, scriptObject, func);
	}

	public void RemovePageUpdateHandler(int id)
	{
		m_removePageUpdateHandler?.Action(id);
	}

	public void SendMsg(EUIStatus status, string msg)
	{
		m_sendMsg?.Action((int)status, msg);
	}

	public bool CheckUIOpen(string path, LuaTable tab)
	{
		if (m_checkUIOpen == null)
		{
			return true;
		}
		return m_checkUIOpen.Func<string, LuaTable, bool>(path, tab);
	}

	public LuaTable CreatePreviewNpcEntity(int uid, GameObject go, string[] needLoadedAnimaNameList = null, EUIEntityEntranceType entityEntranceType = EUIEntityEntranceType.None)
	{
		return m_createPreviewNpc?.Func<int, GameObject, AvatarData, string[], EUIEntityEntranceType, LuaTable>(uid, go, null, needLoadedAnimaNameList, entityEntranceType);
	}

	public LuaTable CreatePreviewMainHeroEntity(int uid, GameObject go, int heroConfigId, AvatarData avatar, string[] needLoadedAnimaNameList = null, EUIEntityEntranceType entityEntranceType = EUIEntityEntranceType.None)
	{
		return m_createPreviewNpc?.Func<int, GameObject, AvatarData, string[], EUIEntityEntranceType, int, LuaTable>(uid, go, avatar, needLoadedAnimaNameList, entityEntranceType, heroConfigId);
	}

	public string GetPageLuaStatus(Page page)
	{
		if (page.status == EUIStatus.Closed)
		{
			return "closed";
		}
		if (page.status == EUIStatus.Hide)
		{
			return "hided";
		}
		if (page.status == EUIStatus.PreOpen || page.status == EUIStatus.Opened || page.status == EUIStatus.Showed)
		{
			return "shown";
		}
		return "opening";
	}

	public LBlendDefinition GetPageLuaBlendDefinition(Page page)
	{
		return page.transition.blendDefinition;
	}
}
