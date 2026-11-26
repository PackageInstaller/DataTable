using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable.JadeRestoration;

[Serializable]
public struct JadeRestoreCfgData
{
	public int cameraConfigId;

	public float cutInBlendTime;

	public float cutOutBlendTime;

	public WorldCameraConst.EBlendStyle cameraBlendStyle;

	public string sfxRotating;

	public string sfxPickPiece;

	public string sfxRestoreCorrect;

	public string sfxRestoreMiss;

	public string sfxRestoreValid;

	public string sfxSuccess;

	public Action onStop;

	public Action onFinish;
}
