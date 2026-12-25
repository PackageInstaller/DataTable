using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompControllerPeakArena : BattleCompController
{
	public BattleCompControllerPeakArena(IBattleCompOwner p1)
		: base(p1)
	{
		m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerPublicInputTimeOut) * 1000);
		m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaBanPickPublicInputTimeOut) * 1000);
		if (p1 is Battle4PeakArena battle4PeakArena)
		{
			if (p1._0024HEC()._0024mEb())
			{
				m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffPlayerControllerPublicInputTimeOut) * 1000);
				m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffBanPickPublicInputTimeOut) * 1000);
			}
			else if (battle4PeakArena._0024Ufd()._0024OEb())
			{
				m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffPlayerControllerPublicInputTimeOut) * 1000);
				m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffBanPickPublicInputTimeOut) * 1000);
			}
			else if (battle4PeakArena._0024Ufd()._0024PEb())
			{
				m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteControllerPublicInputTimeOut) * 1000);
				m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteBanPickPublicInputTimeOut) * 1000);
			}
		}
	}

	public void _0024uh(ControllerId p1, uint p2)
	{
		if (p1 < ControllerId.ControllerId_AttackPlayer0 || (int)p1 >= m_id2Controller.Length)
		{
			return;
		}
		BattleController battleController = m_id2Controller[(int)p1];
		if (battleController != null && battleController.PublicBanPickTimeout != 0)
		{
			if (battleController.PublicBanPickTimeout > p2)
			{
				battleController.PublicBanPickTimeout -= p2;
			}
			else
			{
				battleController.PublicBanPickTimeout = 0u;
			}
			battleController.ShouldSyncPublicInputTimeout = true;
		}
	}
}
