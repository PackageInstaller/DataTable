using Framework.Helper;
using Framework.Resource;
using Naninovel;
using UnityEngine.Rendering;

public class cuVolume : Command
{
	public static readonly string DEFAULT_VOLUME = "默认";

	private static readonly string _PATH_NANI_VOLUME = "NaniVolume/";

	public StringParameter volumeName;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (volumeName.HasValue && !volumeName.Value.IsNullOrEmpty())
		{
			Execute(volumeName.Value);
		}
		return UniTask.CompletedTask;
	}

	public static void Execute(string in_volumeName)
	{
		if (in_volumeName.IsNullOrEmpty())
		{
			return;
		}
		string path = _PATH_NANI_VOLUME + in_volumeName;
		VolumeProfile volumeProfile = Singleton<AssetsManager>.Get().Load<VolumeProfile>(path);
		if (volumeProfile == null)
		{
			return;
		}
		ICameraManager service = Engine.GetService<ICameraManager>();
		if (service != null && service.Camera != null)
		{
			Volume component = service.Camera.GetComponent<Volume>();
			if (component != null)
			{
				component.profile = volumeProfile;
			}
		}
	}
}
