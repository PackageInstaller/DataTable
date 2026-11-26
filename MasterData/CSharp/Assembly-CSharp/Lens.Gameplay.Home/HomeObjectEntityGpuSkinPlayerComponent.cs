using System.Collections.Generic;
using GPUSkinInstancing;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Home;

public class HomeObjectEntityGpuSkinPlayerComponent : BaseHomeObjectEntityComponent
{
	private List<GPUSkinInstancingPreview> m_gpuSkinInstancingPreviewList = new List<GPUSkinInstancingPreview>();

	public override void InitComponent(EntityHandle homeObjectEntity)
	{
		base.InitComponent(homeObjectEntity);
		GPUSkinInstancingPreview[] componentsInChildren = m_EntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().GetComponentsInChildren<GPUSkinInstancingPreview>();
		m_gpuSkinInstancingPreviewList.Clear();
		m_gpuSkinInstancingPreviewList.AddRange(componentsInChildren);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public void PlayGpuSkinAnimation(string animName)
	{
		foreach (GPUSkinInstancingPreview gpuSkinInstancingPreview in m_gpuSkinInstancingPreviewList)
		{
			gpuSkinInstancingPreview.PlayAnimation(animName);
		}
	}
}
