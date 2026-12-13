using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompControllerPeakArena : BattleCompController
{
	public BattleCompControllerPeakArena(IBattleCompOwner _1)
		: base(_1)
	{
		m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerPublicInputTimeOut) * 1000);
		m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaBanPickPublicInputTimeOut) * 1000);
		if (_1 is Battle4PeakArena battle4PeakArena)
		{
			if (_1._0024Qzc()._0024feb())
			{
				m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffPlayerControllerPublicInputTimeOut) * 1000);
				m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffBanPickPublicInputTimeOut) * 1000);
			}
			else if (battle4PeakArena._0024QZC()._0024Heb())
			{
				m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffPlayerControllerPublicInputTimeOut) * 1000);
				m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PlayOffBanPickPublicInputTimeOut) * 1000);
			}
			else if (battle4PeakArena._0024QZC()._0024Ieb())
			{
				m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteControllerPublicInputTimeOut) * 1000);
				m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteBanPickPublicInputTimeOut) * 1000);
			}
		}
	}

	public void _0024Th(ControllerId _1, uint _1)
	{
		if (_1 < ControllerId.ControllerId_AttackPlayer0 || (int)_1 >= m_id2Controller.Length)
		{
			return;
		}
		BattleController battleController = m_id2Controller[(int)_1];
		if (battleController != null && battleController.PublicBanPickTimeout != 0)
		{
			if (battleController.PublicBanPickTimeout > _1)
			{
				battleController.PublicBanPickTimeout -= _1;
			}
			else
			{
				battleController.PublicBanPickTimeout = 0u;
			}
			battleController.ShouldSyncPublicInputTimeout = true;
		}
	}
}
