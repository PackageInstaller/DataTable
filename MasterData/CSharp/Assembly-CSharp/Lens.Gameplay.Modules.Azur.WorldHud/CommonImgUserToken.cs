using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class CommonImgUserToken : WorldHudDefine.IUserTokenData, IClass
{
	public string ImageSourcePath;

	public Vector3 Scale = Vector3.one;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string AnimIn { get; set; }

	public string AnimOut { get; set; }

	public void OnReset()
	{
		ImageSourcePath = string.Empty;
		AnimIn = string.Empty;
		AnimOut = string.Empty;
		Scale = Vector3.one;
	}
}
