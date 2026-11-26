using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class KiBoDuelAreaLevelUIAction : WorldInteractPageActionBase
{
	private const string C_UI_NAME = "uiName";

	private const string C_NPC_ID = "npcId";

	private const string C_NPC_ANIM = "npcAnim";

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!WorldAdapter.CheckCanInteract(data.ConfigId))
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		ParamReader.SetStrForDict(Data.overrideParam);
		m_PanelName = ParamReader.TryGetValue("uiName");
		string s = ParamReader.TryGetValue("npcId");
		string text = ParamReader.TryGetValue("npcAnim");
		if (int.TryParse(s, out var result))
		{
			m_TarHandle = AzurWorld.WorldMapMgr.TryGetEntity(result);
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_TarHandle.GetEntity<WorldEntity>().worldData.worldUnitId);
		RegisterWorldEvent(m_TarHandle, EWorldEvent.OnInteractPageClose, OnPageClose);
		AddTagAbilityToUnit(worldUnit);
		if (!string.IsNullOrEmpty(text) && m_TarHandle != null)
		{
			m_TarHandle.GetEntity<WorldEntity>().PlayWorldAnimation(text, 0f);
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		string[] array = Data.overrideParam.Split(';');
		string text2 = string.Empty;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split(',');
			luaOptions.table.Set(array3[0], array3[1]);
			if (array3[0].Equals("uiName"))
			{
				text2 = array3[1];
			}
		}
		luaOptions.table.Set("entity", worldEntity.BindHandle);
		if (text2 != string.Empty)
		{
			UIManager.Open(text2, luaOptions);
		}
	}

	private void AddTagAbilityToUnit(WorldUnit unit)
	{
		unit?.GetComponent<TagAbilityComponent>()?.ModuleAddTagAbility(new TagAbilityComponent.ModuleToUnitTagAbilityChange
		{
			module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact,
			interactId = Data.ConfigId
		});
	}

	private void RemoveTagAbilityToUnit(WorldUnit unit)
	{
		unit?.GetComponent<TagAbilityComponent>()?.ModuleRemoveTagAbility(new TagAbilityComponent.ModuleToUnitTagAbilityChange
		{
			module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact,
			interactId = Data.ConfigId
		});
	}

	protected override void OnPageClose(EWorldEvent ev, VarList args)
	{
		base.OnPageClose(ev, args);
		if (args.GetString(0).Equals(m_PanelName))
		{
			WorldEntity worldEntity = null;
			if (m_TarHandle != null)
			{
				worldEntity = m_TarHandle.GetEntity<WorldEntity>();
			}
			if (worldEntity != null)
			{
				WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
				RemoveTagAbilityToUnit(worldUnit);
			}
		}
	}
}
