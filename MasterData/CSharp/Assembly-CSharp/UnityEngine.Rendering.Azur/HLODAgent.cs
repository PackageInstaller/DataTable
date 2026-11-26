using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class HLODAgent : AzurQualityBase
{
	public QualityItemInt RetileHlodLevel = new QualityItemInt();

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterInt(RetileHlodLevel, 1, 4, "RetileHlod Level", (QualityItemInt x) =>
		{
			Singleton<DeviceGradingManager>.Instance?.m_sceneRenderHelper?.SetQualityLevel(x.Value);
		}, () => (int)(Singleton<DeviceGradingManager>.Instance?.m_sceneRenderHelper?.DstQualityRenderLevel).GetValueOrDefault());
	}
}
