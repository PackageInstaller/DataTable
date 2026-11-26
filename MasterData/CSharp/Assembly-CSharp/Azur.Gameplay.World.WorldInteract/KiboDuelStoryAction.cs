using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using XLua;

namespace Azur.Gameplay.World.WorldInteract;

public class KiboDuelStoryAction : WorldInteractPageActionBase
{
	private int m_StoryId;

	private int m_KiboDuelId;

	private LuaTable m_petDuelStore;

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
		string[] array = Data.overrideParam.Split(',');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out m_StoryId);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out m_KiboDuelId);
		}
		else
		{
			MJLog.LogError(ZString.Format("overrideParam \"{0}\" 参数错误！可能是参数在 WorldInteractManager.TryAddWorldInteractComponent 被移除了！", Data.overrideParam));
		}
		m_petDuelStore = LuaShitManager.GetTable("L_PetDuelStore");
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!m_petDuelStore.DoFunc<int, bool>("isUnlockAreaLevel", m_KiboDuelId))
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u && Host.GetWorldEntity() != null)
		{
			string[] array = Data.overrideParam.Split(',');
			if (array.Length >= 3)
			{
				m_PanelName = array[2];
			}
			RegisterWorldEvent(m_TarHandle, EWorldEvent.OnInteractPageClose, OnPageClose);
			if (!AzurWorld.StoryMgr.IsPlaying)
			{
				AzurWorld.StoryMgr.PlayStory(m_StoryId, StoryRealEndCallback);
			}
		}
	}

	private void StoryRealEndCallback(bool arg1, StoryRealEndCallbackParam arg2)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("levelId", m_KiboDuelId);
		UIManager.Open("pagePetDuelMain", luaOptions);
	}
}
