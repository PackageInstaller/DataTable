using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompControllerPVPLobby : BattleCompController
{
	public BattleCompControllerPVPLobby(IBattleCompOwner p1)
		: base(p1)
	{
		m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerControllerPublicInputTimeOut) * 1000);
		m_configPublicBanPickTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaBanPickPublicInputTimeOut) * 1000);
		m_configPublicInputTimeout = (uint)(m_owner._0024iEC(GameInitParamType.PVPLobby_BackupTime) * 1000);
	}

	public void _0024Th(ControllerId p1, uint p2)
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
