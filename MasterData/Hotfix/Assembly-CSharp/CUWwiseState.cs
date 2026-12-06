using Framework.Helper;
using UnityEngine;

public class CUWwiseState : MonoBehaviour
{
	public string StateGroup;

	public string StateName;

	private void OnEnable()
	{
		if (!StateGroup.IsNullOrEmpty() && !StateName.IsNullOrEmpty() && MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().SetState(StateGroup, StateName);
		}
	}
}
