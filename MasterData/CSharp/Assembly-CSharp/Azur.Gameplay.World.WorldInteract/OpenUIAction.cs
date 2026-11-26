using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class OpenUIAction : WorldInteractPageActionBase
{
	private const string C_UI_NAME = "uiName";

	private const string C_NPC_ID = "npcId";

	private const string C_NPC_ANIM = "npcAnim";

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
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
		string text = ParamReader.TryGetValue("npcId");
		string text2 = ParamReader.TryGetValue("npcAnim");
		if (int.TryParse(text, out var result))
		{
			m_TarHandle = AzurWorld.WorldMapMgr.TryGetEntity(result);
		}
		if (!string.IsNullOrEmpty(text2) && m_TarHandle != null)
		{
			m_TarHandle.GetEntity<WorldEntity>().PlayWorldAnimation(text2, 0f, (bool obj) =>
			{
				OnAnimEnd(EWorldEvent.OnInteractPageClose, obj);
			}, OnAnimCreate);
		}
		RegisterWorldEvent(m_TarHandle, EWorldEvent.OnInteractPageClose, OnPageClose);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		string[] array = Data.overrideParam.Split(';');
		string text3 = string.Empty;
		int result2 = 0;
		string[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			string[] array3 = array2[num].Split(',');
			luaOptions.table.Set(array3[0], array3[1]);
			if (array3[0].Equals("uiName"))
			{
				text3 = array3[1];
				if (array3.Length >= 3)
				{
					int.TryParse(array3[2], out result2);
				}
			}
		}
		luaOptions.table.Set("entity", worldEntity.BindHandle);
		if (text3 != string.Empty && (result2 <= 0 || AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(result2)))
		{
			UIManager.Open(text3, luaOptions);
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EMainPage2, VarList.Get() < text3 < 1 < $"{AzurWorld.Instance.CurWorldId},{text},{Data.ConfigId}" < string.Empty);
		}
	}

	private void OnAnimCreate(int obj)
	{
		m_AnimHandleId = obj;
	}

	private void OnAnimEnd(EWorldEvent ev, bool obj)
	{
		UnregisterWorldEvent(ev);
	}
}
