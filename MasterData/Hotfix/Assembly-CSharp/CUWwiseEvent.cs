using AK.Wwise;
using Framework.Helper;
using UnityEngine;

public class CUWwiseEvent : MonoBehaviour
{
	public Bank bank;

	public AK.Wwise.Event @event;

	public bool StopWhileDisable = true;

	public bool IsLoop;

	private string _switchPath;

	public WwiseAudioMgr.Playing Playing { get; set; }

	public void Play()
	{
		if (!string.IsNullOrEmpty(_switchPath))
		{
			int num = _switchPath.IndexOf('/');
			if (num != -1)
			{
				AkSoundEngine.SetSwitch(_switchPath.Substring(0, num), _switchPath.Substring(num + 1), gameObject);
			}
		}
		Playing = new WwiseAudioMgr.Playing
		{
			bankName = bank.Name,
			eventName = @event.Name,
			go = gameObject
		};
		MonoSingleton<WwiseAudioMgr>.Get().PlaySFX(Playing);
	}

	public void Stop()
	{
		if (Playing != null && StopWhileDisable)
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopSFX(Playing.id, IsLoop);
		}
	}

	private void Message_SetSwitch(string path)
	{
		_switchPath = path;
	}
}
