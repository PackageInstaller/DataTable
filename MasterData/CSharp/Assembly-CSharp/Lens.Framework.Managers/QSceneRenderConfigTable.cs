using UnityEngine;

namespace Lens.Framework.Managers;

[CreateAssetMenu(fileName = "SceneRenderConfigTable", menuName = "CreateCustomAsset/WorldScene/Quality Scene Render Config", order = 0)]
public class QSceneRenderConfigTable : ScriptableObject
{
	public QPlatformSceneRenderConfig StandardConfig = new QPlatformSceneRenderConfig();

	public QPlatformSceneRenderConfig MobileConfig = new QPlatformSceneRenderConfig();

	public QPlatformSceneRenderConfig CloudConfig = new QPlatformSceneRenderConfig();
}
