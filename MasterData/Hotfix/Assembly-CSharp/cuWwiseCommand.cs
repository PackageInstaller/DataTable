using System.Collections.Generic;
using Framework.Helper;
using Naninovel;

public class cuWwiseCommand : Command
{
	public StringParameter eventName;

	private static List<uint> _playedId = new List<uint>();

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (!eventName.Value.IsNullOrEmpty() && MonoSingleton<WwiseAudioMgr>.Valid())
		{
			string in_fullName = "Common/" + eventName.Value;
			uint num = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play(in_fullName);
			if (num != 0 && !_playedId.Contains(num))
			{
				_playedId.Add(num);
			}
		}
		return UniTask.CompletedTask;
	}

	public static void StopPlaying()
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			for (int i = 0; i < _playedId.Count; i++)
			{
				MonoSingleton<WwiseAudioMgr>.Get().StopSFX(_playedId.get_Item(i), isloop: false);
			}
			_playedId.Clear();
		}
	}
}
