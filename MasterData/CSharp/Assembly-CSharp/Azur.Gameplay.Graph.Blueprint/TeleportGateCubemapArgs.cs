using System;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
public class TeleportGateCubemapArgs
{
	public string tag;

	public BBParameter<string> assetPath;

	public BBParameter<string> nightAssetPath;

	public BBParameter<float> rotation;
}
