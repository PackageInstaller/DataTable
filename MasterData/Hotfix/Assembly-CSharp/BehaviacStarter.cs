using Framework.Helper;
using UnityEngine;

public class BehaviacStarter : MonoBehaviour
{
	public string BehaviacName = "";

	private void OnEnable()
	{
		if (!string.IsNullOrEmpty(BehaviacName))
		{
			MonoSingleton<BehaviacMgr>.Get().CreateDramaAgent(BehaviacName);
		}
	}
}
