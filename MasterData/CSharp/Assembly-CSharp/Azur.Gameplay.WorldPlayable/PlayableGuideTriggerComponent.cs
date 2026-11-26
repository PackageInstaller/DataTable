using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableGuideTriggerComponent : PlayableUnitComponent
{
	private int m_InteractConfigId;

	private int m_InteractSid;

	private GameObject m_HostGo;

	private int m_playableType;

	protected override void OnCreate()
	{
	}

	public override void OnPlayableNodeInitialized()
	{
		RegisterGuideInteract();
	}

	public override void OnPlayableNodeDispose()
	{
		UnregisterGuideInteract();
	}

	protected override void OnDispose()
	{
		UnregisterGuideInteract();
	}

	private void RegisterGuideInteract()
	{
		if (!(playableUnit?.node?.RootObj == null))
		{
			m_InteractConfigId = playableUnit.playableTypeConfig.guide_interact;
			m_playableType = playableUnit.playableTypeConfig.id;
			if (m_InteractConfigId > 0)
			{
				m_HostGo = playableUnit.node.RootObj;
				string param = m_playableType.ToString();
				m_InteractSid = AzurWorld.InteractMgr.AddMonoInteractByConfigId(m_HostGo, m_InteractConfigId, (IClass)null, param, true)?.GetSID() ?? 0;
			}
		}
	}

	private void UnregisterGuideInteract()
	{
		if (!(m_HostGo == null))
		{
			if (m_InteractSid > 0)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractBySId(m_HostGo, m_InteractSid);
			}
			else if (m_InteractConfigId > 0)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(m_HostGo, m_InteractConfigId);
			}
			m_InteractSid = 0;
			m_InteractConfigId = 0;
			m_HostGo = null;
		}
	}

	public override void OnPlayableStart()
	{
		if (m_playableType > 0)
		{
			TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
			e.guideParams.Add(new GuideParam
			{
				type = 1007,
				param = m_playableType.ToString()
			});
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
			ClassManager.Free(e);
		}
	}
}
