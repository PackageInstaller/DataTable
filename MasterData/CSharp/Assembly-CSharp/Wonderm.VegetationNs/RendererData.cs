using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wonderm.VegetationNs;

[Serializable]
public class RendererData
{
	[NonReorderable]
	public List<LayerInfo> layerInfos;
}
