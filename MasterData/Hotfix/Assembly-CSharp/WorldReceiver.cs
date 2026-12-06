using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

public class WorldReceiver : MonoBehaviour
{
	public enum Event
	{
		TriggerEnter,
		TriggerExit,
		GameObjectEnable,
		GameObjectDisable,
		CharacterGroupEmpty,
		WorldLoadComplete,
		CharacterGroupAndAliasKilled,
		Message
	}

	public string Desc = string.Empty;

	public Event receiveEvent;

	public ReceiverFunc _func;

	public WorldTrigger.Param eventParam;

	public float delayResponse;

	public string responseName;

	public WorldTrigger.Param responseParam;

	private void OnEnable()
	{
		_func = ObjectCache<ReceiverFunc>.Get(receiveEvent.ToString());
		_func?.Init(eventParam, delayResponse, responseName, responseParam);
		if (receiveEvent == Event.CharacterGroupEmpty)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Character__GroupEmpty>(Callback_CharacterGroupEmpty);
		}
		if (receiveEvent == Event.WorldLoadComplete)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(callback_WorldLoadEnd);
		}
		if (receiveEvent == Event.CharacterGroupAndAliasKilled)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterFail>(Callback_CombatCombaterFail);
		}
		if (receiveEvent == Event.Message)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(Callback_ReceiverMessage);
		}
	}

	private void OnDisable()
	{
		if (receiveEvent == Event.CharacterGroupEmpty)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__GroupEmpty>(Callback_CharacterGroupEmpty);
		}
		if (receiveEvent == Event.WorldLoadComplete)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(callback_WorldLoadEnd);
		}
		if (receiveEvent == Event.CharacterGroupAndAliasKilled)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterFail>(Callback_CombatCombaterFail);
		}
		if (receiveEvent == Event.Message)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessage>(Callback_ReceiverMessage);
		}
		_func.Dispose();
		ObjectCache<ReceiverFunc>.Recycle(_func);
	}

	private void Update()
	{
		if (receiveEvent == Event.GameObjectEnable || receiveEvent == Event.GameObjectDisable)
		{
			_func?.Update();
		}
	}

	private void Message_TriggerEnter()
	{
		if (receiveEvent == Event.TriggerEnter)
		{
			_func?.Response(null);
		}
	}

	private void Message_TriggerExit()
	{
		if (receiveEvent == Event.TriggerExit)
		{
			_func?.Response(null);
		}
	}

	private void Callback_CharacterGroupEmpty(string code, Character lastCharacter)
	{
		if (!eventParam.GetString(0).Contains(code))
		{
			return;
		}
		_func?.Response(code);
		if (lastCharacter != null && lastCharacter.ActiveModel != null && !eventParam.GetString(1).IsNullOrEmpty() && lastCharacter.ActiveModel[EnumEffectBindPoint.v_root.ToString()] != null)
		{
			CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(ActionEvent_bullet.EFF_SRC_PATH + eventParam.GetString(1), null);
			if (commonEffect != null)
			{
				commonEffect.transform.position = lastCharacter.ActiveModel[EnumEffectBindPoint.v_root.ToString()].position;
				commonEffect.transform.rotation = lastCharacter.ActiveModel[EnumEffectBindPoint.v_root.ToString()].rotation;
			}
		}
	}

	private void callback_WorldLoadEnd(int in_id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		if (receiveEvent == Event.WorldLoadComplete)
		{
			_func?.Response(null);
		}
	}

	private void Callback_ReceiverMessage(int msgType, int msgId, string msgStr)
	{
		if (receiveEvent == Event.Message && eventParam.GetInt(0) == msgId && eventParam.GetInt(1) == msgType)
		{
			_func?.Response(null);
		}
	}

	private void Callback_CombatCombaterFail(DCombater combater)
	{
		if (receiveEvent != Event.CharacterGroupAndAliasKilled || combater == null || !(combater.BindChar != null) || !(combater.BindChar.ActiveModel != null) || combater.BindChar.Data == null || eventParam.GetString(0).IsNullOrEmpty() || !eventParam.GetString(0).Contains(combater.BindChar.GroupCode) || eventParam.GetString(1).IsNullOrEmpty() || !combater.BindChar.Data.alias.LineSpliteContain_and(eventParam.GetString(1)))
		{
			return;
		}
		CharacterGroup characterGroup = Singleton<DCombatGroupManager>.Get().GetCharacterGroup(combater.BindChar.GroupCode);
		if (characterGroup == null || characterGroup.GetNumOfAlias(eventParam.GetString(1), combater.BindChar) == 0)
		{
			_func?.Response(null);
			if (!eventParam.GetString(2).IsNullOrEmpty())
			{
				combater.CreateEffect(ActionEvent_bullet.EFF_SRC_PATH + eventParam.GetString(2), "", combater.BindChar.ActiveModel[EnumEffectBindPoint.v_root.ToString()], followPos: false, followRot: false, DCombatDefine.EffectSource.None);
			}
		}
	}
}
