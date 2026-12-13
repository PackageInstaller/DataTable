using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompControllerArenaBattle : BattleCompController
{
	public BattleCompControllerArenaBattle(IBattleCompOwner _1)
		: base(_1)
	{
		m_configPublicInputTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleInviteControllerPublicInputTimeOut) * 1000);
	}
}
