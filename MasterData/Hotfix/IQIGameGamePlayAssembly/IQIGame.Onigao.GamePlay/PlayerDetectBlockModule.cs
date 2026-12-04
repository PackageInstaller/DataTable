using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class PlayerDetectBlockModule : Singleton<PlayerDetectBlockModule>
{
	private PlayerDetectBlockModule()
	{
	}

	public void Init()
	{
		PlayerDetectBlock.ClearPlayerState();
		MsgDispatcher.AddListener<PlayerDetectBlockType, int>(MsgEventType.PlayerDetectBlockIn, OnPlayerIn);
		MsgDispatcher.AddListener<PlayerDetectBlockType, int>(MsgEventType.PlayerDetectBlockOut, OnPlayerOut);
	}

	public void Shutdown()
	{
		PlayerDetectBlock.ClearPlayerState();
		MsgDispatcher.RemoveListener<PlayerDetectBlockType, int>(MsgEventType.PlayerDetectBlockIn, OnPlayerIn);
		MsgDispatcher.RemoveListener<PlayerDetectBlockType, int>(MsgEventType.PlayerDetectBlockOut, OnPlayerOut);
	}

	private void OnPlayerIn(PlayerDetectBlockType type, int cid)
	{
		if (type == PlayerDetectBlockType.Landmark)
		{
			if (ManagerCenter.UI.IsWindowShowing<UILandmarkPopup>())
			{
				ManagerCenter.UI.CloseWindow<UILandmarkPopup>();
			}
			ManagerCenter.UI.ShowWindow<UILandmarkPopup>(UD_LandmarkPopup.Create(cid));
		}
	}

	private void OnPlayerOut(PlayerDetectBlockType type, int cid)
	{
	}
}
