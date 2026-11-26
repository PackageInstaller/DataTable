using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Units.World;

public class HomeStrollRoleInteractComponent : AzurUnitComponent
{
	private WorldUnit m_worldUnit;

	private EntityHandle m_worldEntity;

	private int m_roleId = -1;

	private TDHomeDormScene m_tdHomeDormScene;

	private const int INTERACT_TOPIC_ID = 110;

	public int RoleId => m_roleId;

	protected override void OnCreate()
	{
		m_worldUnit = m_Target as WorldUnit;
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitEntityChange);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitEntityChange);
	}

	public void Populate(int roleId)
	{
		m_roleId = roleId;
		m_tdHomeDormScene = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(m_roleId);
	}

	private void OnWorldUnitEntityChange(EWorldObjectEvent id, VarList varList)
	{
		if (id != EWorldObjectEvent.WorldUnitGameObjectChange || varList.GetUlong(0) != m_worldUnit.id)
		{
			return;
		}
		m_worldEntity = m_worldUnit.GetInstance<WorldEntity>()?.BindHandle;
		if (m_worldEntity != null)
		{
			int interactId = m_tdHomeDormScene.interactIdList.SafeGetData(0);
			string value = m_tdHomeDormScene.InteractParamsStringList.SafeGetData(0);
			List<int> resultList = new List<int>();
			value.ToListInt(ref resultList);
			if (resultList.Count != 2)
			{
				MJLog.LogError("[家园][闲逛角色对话] storyId 配置有误", ELogModule.Home);
			}
			HomeDormStoryBranchAction.ActionParams actionParams = new HomeDormStoryBranchAction.ActionParams();
			actionParams.inDormStoryId = resultList.SafeGetData(0);
			actionParams.outDormStoryId = resultList.SafeGetData(1);
			actionParams.heroId = m_roleId;
			string interactParam = HomeDormStoryBranchAction.ActionParams2Json(ref actionParams);
			AddInteractData(interactId, interactParam);
		}
	}

	private WorldInteractData AddInteractData(int interactId, string interactParam = null, LangString btnName = null, string btnIcon = null)
	{
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactId);
		if (data == null)
		{
			return null;
		}
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(m_worldEntity, interactId);
		if (worldInteractObject == null)
		{
			return null;
		}
		WorldInteractData data2 = worldInteractObject.GetData();
		data2.SetLangString((btnName == null) ? data.desc : btnName);
		data2.OverrideBtnIcon = (string.IsNullOrEmpty(btnIcon) ? null : btnIcon);
		data2.overrideParam = interactParam;
		return data2;
	}
}
