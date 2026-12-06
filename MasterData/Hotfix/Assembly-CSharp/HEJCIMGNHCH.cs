using System;

public enum HEJCIMGNHCH
{
	E_Resource_Folder,
	[Obsolete("E_Addressable_RemoteAB")]
	E_Remote_AssetBundle,
	[Obsolete("E_Addressable_LocalAB")]
	E_Local_AssetBundle,
	[Obsolete("Not Supported")]
	E_Mix_Local_First,
	E_Addressable_SimulateAB,
	E_Addressable_LocalAB,
	E_Addressable_RemoteAB
}
