using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModulePixelIcon : UILuaModule
{
	private LuaFunction m_SetGuid;

	private LuaFunction m_SetConfigId;

	private LuaFunction m_OutLineShow;

	private LuaFunction m_SetSelectRootActive;

	public override void SetUiName()
	{
		uiName = "modulePixelIcon";
	}

	public void SetGuid(ulong guid, bool autoPlay = false)
	{
		if (m_SetGuid == null)
		{
			m_SetGuid = scriptObject.Get<LuaFunction>("setGuid");
		}
		if (m_SetGuid != null)
		{
			m_SetGuid.Action(scriptObject, guid, autoPlay);
		}
	}

	public void SetConfigId(int petid, int special = 0)
	{
		if (m_SetConfigId == null)
		{
			m_SetConfigId = scriptObject.Get<LuaFunction>("setConfigId");
		}
		if (m_SetConfigId != null)
		{
			if (special != 0)
			{
				m_SetConfigId.Action(scriptObject, petid, a3: false, special);
			}
			else
			{
				m_SetConfigId.Action(scriptObject, petid);
			}
		}
	}

	public void SetGuidOrConfigId(ulong guid, int configId, int special = 0)
	{
		if (guid != 0 && LuaShitManager.L_PetStore.DoFunc<ulong, LuaTable>("getPetItem", guid) != null)
		{
			SetGuid(guid);
		}
		else if (configId > 0)
		{
			SetConfigId(configId, special);
		}
	}

	public void OutLineShow()
	{
		if (m_OutLineShow == null)
		{
			m_OutLineShow = scriptObject.Get<LuaFunction>("outLineShow");
		}
		if (m_OutLineShow != null)
		{
			m_OutLineShow.Action(scriptObject);
		}
	}

	public void SetSelectRootActive(bool isShow)
	{
		if (m_SetSelectRootActive == null)
		{
			m_SetSelectRootActive = scriptObject.Get<LuaFunction>("setSelectRootActive");
		}
		if (m_SetSelectRootActive != null)
		{
			m_SetSelectRootActive.Action(scriptObject, isShow);
		}
	}
}
