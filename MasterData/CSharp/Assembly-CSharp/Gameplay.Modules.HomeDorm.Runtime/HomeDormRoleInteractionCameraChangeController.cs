using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

public class HomeDormRoleInteractionCameraChangeController : MonoBehaviour
{
	public void OnBeforeHomeDormRoleInteractionCameraChangeBehavior()
	{
		AzurWorld.HomeDormMgr.Dispatch(EHomeDormEvents.BeforeHomeDormRoleInteractionCameraChangeBehavior);
	}

	public void OnAfterHomeDormRoleInteractionCameraChangeBehavior()
	{
		AzurWorld.HomeDormMgr.Dispatch(EHomeDormEvents.AfterHomeDormRoleInteractionCameraChangeBehavior);
	}
}
