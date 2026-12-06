using System;

[Flags]
public enum EBALAKAHFCL
{
	None = 0,
	Move = 1,
	CameraRotate = 2,
	CameraZoom = 4,
	FKey = 8,
	All = -1
}
