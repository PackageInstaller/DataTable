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

	protected override void RefreshInternal(TaiWuXiShuaiMainNodeViewData _1, TaiWuXiShuaiMainNodeDisplayState _1, bool _1)
	{
		if (m_selectCircle != null)
		{
			m_selectCircle.SetActiveSafely(_1);
		}
		RefreshRoleImage(_1);
	}

	protected override bool IsVisible(TaiWuXiShuaiMainNodeViewData _1, TaiWuXiShuaiMainNodeDisplayState _1)
	{
		switch (_1)
		{
		case TaiWuXiShuaiMainNodeDisplayState.Locked:
			return false;
		case TaiWuXiShuaiMainNodeDisplayState.Completed:
			if (_1 != null && _1.GetNodeConfig() != null)
			{
				return _1.GetNodeConfig().isOnce != 1;
			}
			return false;
		default:
			return true;
		}
	}

	private static ConfigDataTaiWuXiShuaiMasterNodeInfo GetMasterConfig(TaiWuXiShuaiMainNodeViewData _1)
	{
		return _1?.GetMasterConfig();
	}

	private void RefreshRoleImage(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (!(m_roleImage == null))
		{
			ConfigDataTaiWuXiShuaiMasterNodeInfo masterConfig = GetMasterConfig(_1);
			m_roleImage.SetSpriteSafely((masterConfig == null || string.IsNullOrEmpty(masterConfig.MasterPortrait)) ? null : AssetUtility.GetSprite(masterConfig.MasterPortrait));
		}
	}
}
