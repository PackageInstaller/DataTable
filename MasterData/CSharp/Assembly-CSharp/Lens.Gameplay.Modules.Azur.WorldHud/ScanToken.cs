using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class ScanToken : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public string path;

	public Color iconColor;

	public EntityHandle owner { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
		path = string.Empty;
		iconColor = Color.white;
	}
}
