namespace Azur.Gameplay.GamePermission;

public class MicrophoneSlot : BasePermissionSlot
{
	public override EPermissionType PermissionType => EPermissionType.Microphone;

	protected override void RegisterAndroid()
	{
	}

	protected override bool HasAndroidPermission()
	{
		return false;
	}

	protected override void RegisterIOS()
	{
	}

	protected override bool HasIOSPermission()
	{
		return false;
	}

	protected override void RegisterHarmony()
	{
	}

	protected override bool HasHarmonyPermission()
	{
		return false;
	}
}
