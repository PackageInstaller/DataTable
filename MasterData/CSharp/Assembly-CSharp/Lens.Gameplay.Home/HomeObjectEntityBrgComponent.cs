using System.Collections.Generic;
using Azur.Gameplay.World.BRG;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Home;

public class HomeObjectEntityBrgComponent : BaseHomeObjectEntityComponent
{
	private List<BaseBRGRenderer> m_baseBrgRendererList = new List<BaseBRGRenderer>();

	private HashSet<EEntityHideSource> m_visibleEntities = new HashSet<EEntityHideSource>();

	public bool HasBrgRenderer => m_baseBrgRendererList.Count > 0;

	public bool HasAdded2Brg => false;

	public override void InitComponent(EntityHandle homeObjectEntity)
	{
		base.InitComponent(homeObjectEntity);
	}

	public override void OnReset()
	{
		if (HasAdded2Brg)
		{
			foreach (BaseBRGRenderer baseBrgRenderer in m_baseBrgRendererList)
			{
				baseBrgRenderer.OnHomeBatchRemoveBRG();
			}
		}
		m_baseBrgRendererList.Clear();
		base.OnReset();
	}

	public void SetUsingBrgRenderer(bool immediately)
	{
		if (!HasBrgRenderer || HasAdded2Brg)
		{
			return;
		}
		foreach (BaseBRGRenderer baseBrgRenderer in m_baseBrgRendererList)
		{
			baseBrgRenderer.OnHomeBatchAddBRG();
		}
		if (immediately)
		{
			AzurWorld.HomeMgr.BRGModule.OnExportBatchAddBrgObjs();
		}
	}

	public void UpdateBrgPositionMatrix()
	{
		if (HasBrgRenderer && HasAdded2Brg)
		{
			for (int i = 0; i < m_baseBrgRendererList.Count; i++)
			{
				m_baseBrgRendererList.get_Item(i).OnUpdateHomeBRG(i == m_baseBrgRendererList.Count - 1);
			}
		}
	}

	public void TryRemoveBrgFromVisibleControl(bool immediately)
	{
		foreach (BaseBRGRenderer baseBrgRenderer in m_baseBrgRendererList)
		{
			if (baseBrgRenderer.Added)
			{
				baseBrgRenderer.OnHomeBatchRemoveBRG();
			}
		}
		if (immediately)
		{
			AzurWorld.HomeMgr.BRGModule.OnExportBatchRemove();
		}
	}

	public void OnSetBrgVisible(bool visible, bool immediately, EEntityHideSource reason)
	{
		OnReasonOfSetter(visible, reason);
		bool visible2 = false;
		if (visible)
		{
			visible2 = !OnIsHadHideReason();
		}
		foreach (BaseBRGRenderer baseBrgRenderer in m_baseBrgRendererList)
		{
			if (baseBrgRenderer.Added)
			{
				baseBrgRenderer.OnHomeBatchAoiVisible(visible2);
			}
		}
		if (immediately)
		{
			AzurWorld.HomeMgr.BRGModule.OnExportBatchVisible();
		}
	}

	private void OnReasonOfSetter(bool isShow, EEntityHideSource reason)
	{
		if (isShow)
		{
			m_visibleEntities.Remove(reason);
		}
		else
		{
			m_visibleEntities.Add(reason);
		}
	}

	private bool OnIsHadHideReason()
	{
		return m_visibleEntities.Count > 0;
	}
}
