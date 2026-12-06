using System.Linq;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using Naninovel;
using Naninovel.Commands;
using UnityEngine;

[CommandAlias("print")]
public class cuPrint : PrintText
{
	private static float voiceLength;

	public override async UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (!Text.Value.IsNullOrEmpty() && Text.Value.Contains('|'))
		{
			string[] array = Text.Value.Split('|');
			if (array.Length == 2)
			{
				int playerSex = GLMisc.GetPlayerSex();
				Text = ((playerSex == 0) ? array[0] : array[1]);
			}
		}
		if (PlaybackSpot.InlineIndex == 0)
		{
			voiceLength = 0f;
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				voiceLength = MonoSingleton<WwiseAudioMgr>.Get().PlayingEventDuration_get(cuWwiseVoice.VoiceFullName);
			}
			Singleton<SignalManager>.Get().Find<Signal_Scenario__talkEmotion>()?.Invoke(AuthorId.Value, Text.Value, voiceLength);
		}
		await base.ExecuteAsync(asyncToken);
		if (cuWwiseVoice.VoiceFullName == string.Empty && PlaybackSpot.InlineIndex == 0)
		{
			cuWwiseVoice.StopNowVoice();
		}
		else
		{
			cuWwiseVoice.VoiceFullName = string.Empty;
		}
	}

	protected override async UniTask WaitForInputAsync(string text, AsyncToken asyncToken)
	{
		if (ScriptPlayer.AutoPlayActive)
		{
			float t = (Configuration.ScaleAutoWait ? (PrinterManager.BaseAutoDelay * AssignedRevealSpeed) : PrinterManager.BaseAutoDelay);
			float num = Mathf.Lerp(0f, Configuration.MaxAutoWaitDelay, t) * (float)text.Count(char.IsLetterOrDigit);
			if (voiceLength > 0f)
			{
				if (cuWwiseVoice.VoicePlayBeginTime > 0f)
				{
					voiceLength -= Time.time - cuWwiseVoice.VoicePlayBeginTime;
				}
				voiceLength -= 3.5f;
				num = Mathf.Max(num, voiceLength);
			}
			float waitUntilTime = Time.time + num;
			while ((Time.time < waitUntilTime || CustomWait()) && !asyncToken.Completed)
			{
				await AsyncUtils.DelayFrameAsync(1);
			}
		}
		ScriptPlayer.SetWaitingForInputEnabled(enabled: true);
	}

	public static bool CustomWait()
	{
		if (!PlayingQte())
		{
			return PlayingBookMode();
		}
		return true;
	}

	public static bool PlayingQte()
	{
		if (MonoSingleton<CUQTEModeCustom>.Valid())
		{
			return MonoSingleton<CUQTEModeCustom>.Get().NeedWait;
		}
		return false;
	}

	public static bool PlayingBookMode()
	{
		if (MonoSingleton<CUBookModeCustom>.Valid())
		{
			return MonoSingleton<CUBookModeCustom>.Get().NowBookStage != CUBookModeCustom.BookStage.None;
		}
		return false;
	}
}
