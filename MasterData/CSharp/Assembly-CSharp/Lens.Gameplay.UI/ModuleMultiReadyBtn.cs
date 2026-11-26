using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMultiReadyBtn : UIModule
{
	private ModuleBtn m_moduleBtn = new ModuleBtn();

	public override void Created()
	{
		InitStaticModule();
	}

	public override void Destroy()
	{
		if (m_moduleBtn != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(m_moduleBtn);
		}
		base.Destroy();
	}

	public void Init(string name, Action clickAction)
	{
		if (m_moduleBtn == null)
		{
			MJLog.LogError("多人组队，ModuleBtn is null obj name: {0}", gameObject?.name);
			return;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("txtName", name);
		luaTable.Set("callback", clickAction);
		m_moduleBtn.scriptObject.DoAction("setData", luaTable);
	}

	private void InitStaticModule()
	{
		m_moduleBtn = UIEntityRegistry.CreateAndAddEntity<ModuleBtn, GameObject>(bind.GetComponent<RectTransform>("moduleSolidBtnMiddle")?.gameObject, this);
		if (m_moduleBtn == null)
		{
			MJLog.LogError("多人组队，ModuleBtn is null obj name: {0}", gameObject?.name, ELogModule.MultiTeam);
		}
	}
}
