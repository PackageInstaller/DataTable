using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal class ShortcutTrigger : MonoBehaviour
{
	public int tdId;

	public bool isGray;

	private CellShortcutGuideD script;

	private void Start()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		transform.gameObject.SetActive(isPcPlatformForUI);
		if (isPcPlatformForUI)
		{
			script = UIEntityRegistry.CreateAndAddEntity(typeof(CellShortcutGuideD), transform.gameObject) as CellShortcutGuideD;
			UIEntityRegistry.RunBevSystem(script, EUIStatus.Opened);
			UIEntityRegistry.RunBevSystem(script, EUIStatus.Showed);
			script.Refresh(new ShortcutGuidePcParams
			{
				tdId = tdId,
				isGray = isGray,
				isHide = false
			});
		}
	}

	private void OnDestroy()
	{
		UIEntityRegistry.RunBevSystem(script, EUIStatus.Hide);
		UIEntityRegistry.RunBevSystem(script, EUIStatus.Closed);
		UIEntityRegistry.ReleaseAndRemoveEntity(script);
	}
}
