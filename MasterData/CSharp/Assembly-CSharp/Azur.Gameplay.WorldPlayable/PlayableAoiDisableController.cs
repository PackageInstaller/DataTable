using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableAoiDisableController : PlayableUnitComponent
{
	private PlayableAoiDisableConfig m_Config;

	private bool m_IsAoiDisabled;

	protected override void OnCreate()
	{
		m_Config = null;
		m_IsAoiDisabled = false;
	}

	protected override void OnDispose()
	{
		StopAoiDisable();
		m_Config = null;
	}

	public override void OnPlayableNodeStartInit(PlayableConfig config)
	{
		StopAoiDisable();
		m_Config = config?.aoiDisableConfig;
	}

	public override void OnPlayableNodeDispose()
	{
		StopAoiDisable();
		m_Config = null;
	}

	public override void OnPlayableStart()
	{
		if (!m_IsAoiDisabled)
		{
			m_IsAoiDisabled = SetAoiDisable(disable: true);
		}
	}

	public override void OnPlayableStop()
	{
		StopAoiDisable();
	}

	private void StopAoiDisable()
	{
		if (m_IsAoiDisabled)
		{
			SetAoiDisable(disable: false);
			m_IsAoiDisabled = false;
		}
	}

	private bool SetAoiDisable(bool disable)
	{
		WorldAOIMgr aOI = AzurWorld.AOI;
		if (aOI == null || m_Config == null)
		{
			return false;
		}
		switch (m_Config.disableMode)
		{
		case EPlayableDisableAoiMode.WholeSceneAll:
			aOI.SetAllDisable(disable, EAOIDisableType.DisableAll, EAOIDisableReason.WorldPlayable);
			return true;
		case EPlayableDisableAoiMode.WholeSceneWithCheckType:
			if (m_Config.checkTypes == null || m_Config.checkTypes.Count == 0)
			{
				return false;
			}
			foreach (EAOICheckType checkType in m_Config.checkTypes)
			{
				aOI.SetCheckTypeDisable(disable, checkType, EAOIDisableType.DisableAll, EAOIDisableReason.WorldPlayable);
			}
			return true;
		default:
			return false;
		}
	}
}
