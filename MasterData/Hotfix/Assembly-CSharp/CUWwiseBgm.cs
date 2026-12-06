using Framework.Helper;
using UnityEngine;

public class CUWwiseBgm : MonoBehaviour
{
	public string BgmPath;

	public bool stopNowBgm;

	private void OnEnable()
	{
		if (!BgmPath.IsNullOrEmpty() && MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(BgmPath, stopNowBgm);
		}
	}
}
