using Lens.Framework.Extension;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.DebugAutoGenerate;

public class DebugAutoGenerateManager : MonoBehaviour
{
	private static DebugAutoGenerateManager s_Instance;

	private static string s_GameObjectName = "[DebugAutoGenerate]";

	public static DebugAutoGenerateManager Instance
	{
		get
		{
			if (s_Instance == null)
			{
				GameObject gameObject = GameObject.Find(s_GameObjectName);
				if (!gameObject)
				{
					gameObject = new GameObject(s_GameObjectName);
				}
				gameObject.hideFlags = HideFlags.DontSave;
				if ((object)s_Instance == null)
				{
					s_Instance = gameObject.GetOrAddComponent<DebugAutoGenerateManager>();
				}
			}
			return s_Instance;
		}
	}

	public static bool HasInstance => s_Instance != null;
}
