using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;

public class cuWwiseVoice : Command
{
	public static string VoiceFullName = string.Empty;

	public static float VoicePlayBeginTime = 0f;

	private static uint _playingVoiceId = 0u;

	public StringParameter eventName;

	[ParameterDefaultValue("true")]
	public BooleanParameter effectMouse = true;

	private bool _playDurationGot;

	public static void StopNowVoice()
	{
		if (_playingVoiceId != 0)
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_stop(_playingVoiceId);
			}
			_playingVoiceId = 0u;
		}
		VoiceFullName = string.Empty;
	}

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		VoiceFullName = string.Empty;
		VoicePlayBeginTime = 0f;
		_playDurationGot = false;
		StopNowVoice();
		if (!eventName.Value.IsNullOrEmpty())
		{
			string text = eventName.Value;
			string text2 = eventName.Value;
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				int playerSex = GLMisc.GetPlayerSex();
				int num = eventName.Value.LastIndexOf('_');
				if (num >= 0 && eventName.Value.Substring(num + 1).Length == 3)
				{
					text = eventName.Value + ((playerSex == 0) ? "0" : "1");
					text2 = eventName.Value + ((playerSex == 0) ? "1" : "0");
				}
				_playingVoiceId = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Voice/" + text, callBackPlaySuccess);
				if (_playingVoiceId != 0)
				{
					VoiceFullName = text;
					VoicePlayBeginTime = Time.time;
				}
				else
				{
					_playingVoiceId = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Voice/" + text2, callBackPlaySuccess);
					if (_playingVoiceId != 0)
					{
						VoiceFullName = text2;
						VoicePlayBeginTime = Time.time;
					}
				}
			}
		}
		if (!VoiceFullName.IsNullOrEmpty())
		{
			return UniTask.WaitUntil(() => _playDurationGot);
		}
		return UniTask.CompletedTask;
	}

	private void callBackPlaySuccess(uint in_idNoUse, float length)
	{
		_playDurationGot = true;
		if (MonoSingleton<WwiseAudioMgr>.Valid() && (bool)effectMouse)
		{
			float num = MonoSingleton<WwiseAudioMgr>.Get().PlayingEventDuration_get(VoiceFullName);
			if (num > 0f)
			{
				Singleton<SignalManager>.Get().Find<Signal_Scenario__talkTimeChange>()?.Invoke(num);
			}
		}
	}
}
