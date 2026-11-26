using System.Collections.Generic;
using UnityEngine;

namespace Wonderm.VegetationNs;

[CreateAssetMenu(fileName = "ast_Profile.asset", menuName = "CreateCustomAsset/Vegetation/Profile")]
public class Profile : ScriptableObject
{
	public string outputPath;

	[NonReorderable]
	public List<LayerData> plants;

	public RendererData datas;

	[ContextMenu("Init")]
	public void Init()
	{
		if (plants == null)
		{
			return;
		}
		plants.ForEach((LayerData o) =>
		{
			o.Init();
		});
		if (datas != null)
		{
			datas.layerInfos.ForEach((LayerInfo o) =>
			{
				o.Init();
			});
		}
	}
}
