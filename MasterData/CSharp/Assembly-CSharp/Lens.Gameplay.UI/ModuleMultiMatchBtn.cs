using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMultiMatchBtn : UIModule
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
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("txtName", name);
		luaTable.Set("callback", clickAction);
		ModuleBtn moduleBtn = m_moduleBtn;
		if (moduleBtn != null)
		{
			moduleBtn.scriptObject.DoAction("setData", luaTable);
		}
	}

	private void InitStaticModule()
	{
		m_moduleBtn = UIEntityRegistry.CreateAndAddEntity<ModuleBtn, GameObject>(bind.GetComponent<RectTransform>("moduleSolidBtnMiddle")?.gameObject, this);
		if (m_moduleBtn == null)
		{
			MJLog.LogError("多人组队，ModuleBtn is null obj name: {0}", gameObject?.name);
		}
	}
}
