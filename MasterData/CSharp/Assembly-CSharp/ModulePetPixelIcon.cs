using Azur.Gameplay.UI;
using UnityEngine;
using XLua;

public class ModulePetPixelIcon : UILuaModule
{
	private LuaFunction m_luaSetGuid;

	private LuaFunction m_luaSetConfigId;

	public override void SetUiName()
	{
		uiName = "modulePetPixelIcon";
	}

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_luaSetGuid = scriptObject.Get<LuaFunction>("setGuid");
		m_luaSetConfigId = scriptObject.Get<LuaFunction>("setConfigId");
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_luaSetGuid != null)
		{
			m_luaSetGuid.Dispose();
			m_luaSetGuid = null;
		}
		if (m_luaSetConfigId != null)
		{
			m_luaSetConfigId.Dispose();
			m_luaSetConfigId = null;
		}
	}

	public void SetGuid(ulong guid, bool autoPlay = false)
	{
		m_luaSetGuid?.Action(scriptObject, guid, autoPlay);
	}

	public void SetConfigId(int configId, bool autoPlay = false, bool isSpecial = false)
	{
		m_luaSetConfigId?.Action(scriptObject, configId, autoPlay, isSpecial);
	}
}
