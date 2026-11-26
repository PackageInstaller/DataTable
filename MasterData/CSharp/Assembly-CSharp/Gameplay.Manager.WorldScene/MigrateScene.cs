using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Manager.WorldScene;

public class MigrateScene : MonoBehaviour
{
	public List<Object> scenePathes;

	public Dictionary<string, Object> resources = new Dictionary<string, Object>();
}
