using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BTTreeMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "dispatch_event_msg")]
	public List<DispatchEventMsg> dispatchEventMsgs { get; } = new List<DispatchEventMsg>();

	[ProtoMember(2, Name = "media_pack_play_msg")]
	public List<MediaPackPlayMsg> mediaPackPlayMsgs { get; } = new List<MediaPackPlayMsg>();

	[ProtoMember(3, Name = "custom_media_pack_play_msg")]
	public List<CustomMediaPackPlayMsg> customMediaPackPlayMsgs { get; } = new List<CustomMediaPackPlayMsg>();

	[ProtoMember(4, Name = "dissolve_entity_msg")]
	public List<DissolveEntityMsg> dissolveEntityMsgs { get; } = new List<DissolveEntityMsg>();

	[ProtoMember(5, Name = "set_prefab_effect_active_msg")]
	public List<SetPrefabEffectActiveMsg> setPrefabEffectActiveMsgs { get; } = new List<SetPrefabEffectActiveMsg>();

	[ProtoMember(6, Name = "play_voice_msg")]
	public List<PlayVoiceMsg> playVoiceMsgs { get; } = new List<PlayVoiceMsg>();

	[ProtoMember(7, Name = "set_perform_action_msg")]
	public List<SetPerformActionMsg> setPerformActionMsgs { get; } = new List<SetPerformActionMsg>();

	[ProtoMember(8, Name = "stop_perform_action_msg")]
	public List<StopPerformActionMsg> stopPerformActionMsgs { get; } = new List<StopPerformActionMsg>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (DispatchEventMsg dispatchEventMsg in dispatchEventMsgs)
		{
			if (dispatchEventMsg != null)
			{
				ProtoFactory.Recycle(dispatchEventMsg);
			}
		}
		dispatchEventMsgs.Clear();
		foreach (MediaPackPlayMsg mediaPackPlayMsg in mediaPackPlayMsgs)
		{
			if (mediaPackPlayMsg != null)
			{
				ProtoFactory.Recycle(mediaPackPlayMsg);
			}
		}
		mediaPackPlayMsgs.Clear();
		foreach (CustomMediaPackPlayMsg customMediaPackPlayMsg in customMediaPackPlayMsgs)
		{
			if (customMediaPackPlayMsg != null)
			{
				ProtoFactory.Recycle(customMediaPackPlayMsg);
			}
		}
		customMediaPackPlayMsgs.Clear();
		foreach (DissolveEntityMsg dissolveEntityMsg in dissolveEntityMsgs)
		{
			if (dissolveEntityMsg != null)
			{
				ProtoFactory.Recycle(dissolveEntityMsg);
			}
		}
		dissolveEntityMsgs.Clear();
		foreach (SetPrefabEffectActiveMsg setPrefabEffectActiveMsg in setPrefabEffectActiveMsgs)
		{
			if (setPrefabEffectActiveMsg != null)
			{
				ProtoFactory.Recycle(setPrefabEffectActiveMsg);
			}
		}
		setPrefabEffectActiveMsgs.Clear();
		foreach (PlayVoiceMsg playVoiceMsg in playVoiceMsgs)
		{
			if (playVoiceMsg != null)
			{
				ProtoFactory.Recycle(playVoiceMsg);
			}
		}
		playVoiceMsgs.Clear();
		foreach (SetPerformActionMsg setPerformActionMsg in setPerformActionMsgs)
		{
			if (setPerformActionMsg != null)
			{
				ProtoFactory.Recycle(setPerformActionMsg);
			}
		}
		setPerformActionMsgs.Clear();
		foreach (StopPerformActionMsg stopPerformActionMsg in stopPerformActionMsgs)
		{
			if (stopPerformActionMsg != null)
			{
				ProtoFactory.Recycle(stopPerformActionMsg);
			}
		}
		stopPerformActionMsgs.Clear();
	}
}
