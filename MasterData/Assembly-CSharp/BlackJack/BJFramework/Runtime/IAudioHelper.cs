namespace BlackJack.BJFramework.Runtime;

public interface IAudioHelper
{
	bool StopOnDisable { get; set; }

	AudioType AudioType { get; set; }

	string SoundName { get; set; }

	float Delay { get; set; }
}
