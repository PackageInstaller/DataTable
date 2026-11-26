using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class CommonImgData : HudDataHandler
{
	public string ImageSourcePath;

	public Vector3 Scale = Vector3.one;

	public string AnimIn { get; set; }

	public string AnimOut { get; set; }

	public override void OnReset()
	{
		ImageSourcePath = string.Empty;
		AnimIn = string.Empty;
		AnimOut = string.Empty;
		Scale = Vector3.one;
	}

	public override void Init(int uuid, WorldHudDefine.EWorldHudType hudType, WorldHudDefine.IUserTokenData userToken = null)
	{
		base.Init(uuid, hudType, userToken);
		CommonImgUserToken commonImgUserToken = userToken as CommonImgUserToken;
		ImageSourcePath = commonImgUserToken.ImageSourcePath;
		AnimIn = commonImgUserToken.AnimIn;
		AnimOut = commonImgUserToken.AnimOut;
		Scale = commonImgUserToken.Scale;
	}
}
