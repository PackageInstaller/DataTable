using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainMasterNodeUIController : TaiWuXiShuaiMainNodeUIControllerBase
{
	[AutoBind("./SelectCircle", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_selectCircle;

	[AutoBind("./Role", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_roleImage;

	protected override void RefreshInternal(TaiWuXiShuaiMainNodeViewData p1, TaiWuXiShuaiMainNodeDisplayState p2, bool p3)
	{
		if (m_selectCircle != null)
		{
			m_selectCircle.SetActiveSafely(p3);
		}
		RefreshRoleImage(p1);
	}

	protected override bool IsVisible(TaiWuXiShuaiMainNodeViewData p1, TaiWuXiShuaiMainNodeDisplayState p2)
	{
		switch (p2)
		{
		case TaiWuXiShuaiMainNodeDisplayState.Locked:
			return false;
		case TaiWuXiShuaiMainNodeDisplayState.Completed:
			if (p1 != null && p1.GetNodeConfig() != null)
			{
				return p1.GetNodeConfig().isOnce != 1;
			}
			return false;
		default:
			return true;
		}
	}

	private static ConfigDataTaiWuXiShuaiMasterNodeInfo GetMasterConfig(TaiWuXiShuaiMainNodeViewData p1)
	{
		return p1?.GetMasterConfig();
	}

	private void RefreshRoleImage(TaiWuXiShuaiMainNodeViewData p1)
	{
		if (!(m_roleImage == null))
		{
			ConfigDataTaiWuXiShuaiMasterNodeInfo masterConfig = GetMasterConfig(p1);
			m_roleImage.SetSpriteSafely((masterConfig == null || string.IsNullOrEmpty(masterConfig.MasterPortrait)) ? null : AssetUtility.GetSprite(masterConfig.MasterPortrait));
		}
	}
}
