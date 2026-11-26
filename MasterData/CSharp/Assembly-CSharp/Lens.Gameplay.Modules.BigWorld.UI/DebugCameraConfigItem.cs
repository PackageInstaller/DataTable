using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DebugCameraConfigItem : MonoBehaviour
{
	public LText text;

	public LButton loadBtn;

	public LButton delBtn;

	private new string name;

	public void Set(string n)
	{
		text.text = n;
		delBtn.gameObject.SetActive(Application.isEditor);
	}
}
