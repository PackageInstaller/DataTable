using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class VATSwitchBlockComponent : AzurUnitComponent, IWorldUnitViewLifeCycle
{
	private HashSet<EVATNPCSwitchBlockSource> m_BlockSources;

	private WorldNpc m_WorldNpc => m_Target as WorldNpc;

	protected override void OnCreate()
	{
		m_BlockSources = new HashSet<EVATNPCSwitchBlockSource>();
	}

	protected override void OnDispose()
	{
		m_BlockSources.Clear();
		m_BlockSources = null;
	}

	private bool IsBlocked()
	{
		return m_BlockSources.Count > 0;
	}

	private void RefreshAOIItemBlockSwitch()
	{
		int defaultAOIContainerId = m_WorldNpc.DefaultAOIContainerId;
		if (defaultAOIContainerId != 0)
		{
			AzurWorld.AOI?.SetVATInstanceSwitchBlock(defaultAOIContainerId, IsBlocked());
		}
	}

	public void AddBlockSource(EVATNPCSwitchBlockSource source)
	{
		if (m_BlockSources.Add(source))
		{
			RefreshAOIItemBlockSwitch();
		}
	}

	public void RemoveBlockSource(EVATNPCSwitchBlockSource source)
	{
		if (m_BlockSources.Remove(source))
		{
			RefreshAOIItemBlockSwitch();
		}
	}

	public void OnPreWorldUnitViewCreate()
	{
	}

	public void OnPostWorldUnitViewCreate()
	{
	}

	public void OnPreWorldUnitViewDestroy()
	{
	}

	public void OnPostWorldUnitViewDestroy()
	{
		m_BlockSources.Clear();
		RefreshAOIItemBlockSwitch();
	}
}
