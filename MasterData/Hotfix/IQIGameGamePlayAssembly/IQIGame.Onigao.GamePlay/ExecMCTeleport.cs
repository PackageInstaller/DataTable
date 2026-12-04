using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCTeleport : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int regionCid = cfgExecution.Params.get_Item(0);
		int portalId = cfgExecution.Params.get_Item(1);
		TeleportToPortal(regionCid, portalId).Forget();
	}

	public async UniTaskVoid TeleportToPortal(int regionCid, int portalId)
	{
		MainCityPlayerAvatarEntity playerAvatar = Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl.playerAvatarEntity;
		playerAvatar.dynPlayerAvatarEntity.SetOccupation(MainCityOccupation.EnteringLevel, value: true);
		await Singleton<MainCityModule>.Instance.TeleportToRegion(regionCid, portalId);
		if (playerAvatar.dynPlayerAvatarEntity != null)
		{
			playerAvatar.dynPlayerAvatarEntity.SetOccupation(MainCityOccupation.EnteringLevel, value: false);
		}
	}

	protected override void OnPoolReset()
	{
	}
}
