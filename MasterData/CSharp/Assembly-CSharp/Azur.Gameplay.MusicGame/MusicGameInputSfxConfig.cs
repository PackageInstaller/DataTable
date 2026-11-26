using System;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

[Serializable]
public struct MusicGameInputSfxConfig
{
	[Tooltip("组名称在Words表中的Key")]
	public string NameKey;

	public string DownSfxName;

	public string UpSfxName;

	public string PressingSfxName;

	public string GetSfxName(EMusicGameInputType inputType)
	{
		return inputType switch
		{
			EMusicGameInputType.Down => DownSfxName, 
			EMusicGameInputType.Up => UpSfxName, 
			EMusicGameInputType.Press => PressingSfxName, 
			_ => null, 
		};
	}
}
