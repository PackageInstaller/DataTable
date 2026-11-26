using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeFruitTreeRelocateAction : WorldInteractActionBase
{
	private uint m_mainBuildGuid;

	private HomeCropBuild m_homeCropBuild;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			interact.Data.overrideParam.ToListInt(value);
			if (value.Count == 0)
			{
				MJLog.LogError("[HomeFruitTreeRelocateAction] Missing main building guid", ELogModule.Home);
				return;
			}
			m_mainBuildGuid = (uint)value.get_Item(0);
			if (m_mainBuildGuid == 0)
			{
				MJLog.LogError("[家园果树移植交互] {0} InitAction m_mainBuildGuid <= 0", GetType(), ELogModule.Home);
				return;
			}
			m_homeCropBuild = AzurWorld.HomeMgr.GetHomeBuild(m_mainBuildGuid) as HomeCropBuild;
			if (m_homeCropBuild == null)
			{
				MJLog.LogError("[家园果树移植交互] {0} InitAction m_mainBuildGuid:{1} m_baseHomeBuild == null", GetType(), m_mainBuildGuid, ELogModule.Home);
			}
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			OnClickBtn();
		}
	}

	private void OnClickBtn()
	{
		if (m_mainBuildGuid == 0 || m_homeCropBuild == null)
		{
			MJLog.LogError("{0} OnClickBtn, m_mainBuildGuid <= 0 || m_homeCropBuild == null", GetType(), ELogModule.Home);
		}
		else if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1502))
		{
			UIManager.Open("pageHomePlayerEditNew", new PageHomePlayerEditNew.PageHomePlayerEditOptions
			{
				Entity = m_homeCropBuild
			});
			AzurWorld.HomeMgr.CropModule.PlayFruitTreeStartRelocateAudio();
		}
	}
}
