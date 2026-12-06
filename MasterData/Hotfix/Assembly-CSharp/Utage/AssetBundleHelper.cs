using UnityEngine;

namespace Utage;

public class AssetBundleHelper
{
	public static AssetBundleTargetFlags RuntimeAssetBundleTarget()
	{
		return RuntimePlatformToBuildTargetFlag(Application.platform);
	}

	public static AssetBundleTargetFlags RuntimePlatformToBuildTargetFlag(RuntimePlatform platform)
	{
		switch (platform)
		{
		case RuntimePlatform.Android:
			return AssetBundleTargetFlags.Android;
		case RuntimePlatform.IPhonePlayer:
			return AssetBundleTargetFlags.iOS;
		case RuntimePlatform.WebGLPlayer:
			return AssetBundleTargetFlags.WebGL;
		case RuntimePlatform.WindowsPlayer:
			return AssetBundleTargetFlags.Windows;
		case RuntimePlatform.OSXPlayer:
			return AssetBundleTargetFlags.OSX;
		default:
			Debug.LogError("Not support " + platform);
			return (AssetBundleTargetFlags)0;
		}
	}

	public AssetBundleHelper()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
