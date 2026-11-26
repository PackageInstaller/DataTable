using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.PageSelectPetDuelLevel;

namespace Azur.Gameplay.World.WorldInteract;

public class KiboDuelAction : WorldInteractPageActionBase
{
	private int groupId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_TarHandle = GetHostEntityHandle();
		if (m_TarHandle != null)
		{
			WorldEntity entity = m_TarHandle.GetEntity<WorldEntity>();
			if (entity != null)
			{
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(entity.worldData.spawnerId);
				if (data != null)
				{
					string text = ((Data.btnName == null) ? null : Data.btnName.Value);
					text = ((!string.IsNullOrEmpty(text)) ? text.Replace("{0}", data.name.value) : data.name.value);
					Data.SetCustomBtnName(text);
				}
			}
		}
		string[] array = Data.overrideParam.Split('|');
		if (array.Length != 0 && int.TryParse(array[0], out var result))
		{
			groupId = result;
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (groupId == 0)
		{
			return false;
		}
		if (!StoreManager.GetStore<KiBoDuelStore>().IsLevelGroupUnlock(groupId))
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u || Host.GetWorldEntity() == null || groupId == 0)
		{
			return;
		}
		TDKiboDuelNpcLevelGroup data = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetData(groupId);
		if (data.levelGroup.Count == 0)
		{
			return;
		}
		if (data.levelGroup.Count == 1)
		{
			int num = data.levelGroup.get_Item(0);
			if (StoreManager.GetStore<KiBoDuelStore>().IsUnlockAreaLevel(num))
			{
				m_PanelName = "pagePetDuelMain";
				RegisterWorldEvent(m_TarHandle, EWorldEvent.OnInteractPageClose, OnPageClose);
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("levelId", num);
				UIManager.Open("pagePetDuelMain", luaOptions);
			}
			return;
		}
		int num2 = 0;
		for (int i = 0; i < data.levelGroup.Count; i++)
		{
			int levelId = data.levelGroup.get_Item(i);
			if (!StoreManager.GetStore<KiBoDuelStore>().IsUnlockAreaLevel(levelId))
			{
				break;
			}
			num2++;
		}
		if (num2 == 1)
		{
			int value = data.levelGroup.get_Item(0);
			m_PanelName = "pagePetDuelMain";
			RegisterWorldEvent(m_TarHandle, EWorldEvent.OnInteractPageClose, OnPageClose);
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions2.table.Set("levelId", value);
			UIManager.Open("pagePetDuelMain", luaOptions2);
		}
		else
		{
			m_PanelName = "PageSelectPetDuelLevel";
			RegisterWorldEvent(m_TarHandle, EWorldEvent.OnInteractPageClose, OnPageClose);
			PageSelectPetDuelLevelParams pageSelectPetDuelLevelParams = ClassManager.Get<PageSelectPetDuelLevelParams>();
			pageSelectPetDuelLevelParams.kiboDuelGroupId = groupId;
			UIManager.Open<PageSelectPetDuelLevel>(pageSelectPetDuelLevelParams);
		}
	}
}
