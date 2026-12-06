using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Camera/CameraManager")]
public class CameraManager : MonoBehaviour, IBinaryIO
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public string name;

		public _003C_003Ec__DisplayClass5_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CFindCameraRoot_003Eb__0(CameraRoot x)
		{
			return x.name == name;
		}
	}

	[NonSerialized]
	private List<CameraRoot> cameraList;

	private const int Version = 0;

	public string SaveKey => "CameraManager";

	public List<CameraRoot> CameraList
	{
		get
		{
			if (cameraList == null)
			{
				cameraList = new List<CameraRoot>(GetComponentsInChildren<CameraRoot>(includeInactive: true));
			}
			return cameraList;
		}
	}

	public CameraRoot FindCameraRoot(string name)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals2.name = name;
		return CameraList.Find((CameraRoot x) => x.name == CS_0024_003C_003E8__locals2.name);
	}

	internal Camera FindCameraByLayer(int layer)
	{
		int num = 1 << layer;
		foreach (CameraRoot camera in CameraList)
		{
			Camera cachedCamera = camera.LetterBoxCamera.CachedCamera;
			if ((cachedCamera.cullingMask & num) != 0)
			{
				return cachedCamera;
			}
		}
		return null;
	}

	public void OnWrite(BinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(CameraList.Count);
		foreach (CameraRoot camera in CameraList)
		{
			writer.Write(camera.name);
			writer.DDMIGMGFADP(camera.Write);
		}
	}

	public void OnRead(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num < 0 || num > 0)
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return;
		}
		int num2 = reader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			string text = reader.ReadString();
			CameraRoot cameraRoot = FindCameraRoot(text);
			if (cameraRoot != null)
			{
				reader.LLINGPAECFD(cameraRoot.Read);
			}
			else
			{
				reader.KENEAECJMIJ();
			}
		}
	}

	internal void OnClear()
	{
		foreach (CameraRoot camera in CameraList)
		{
			camera.OnClear();
		}
	}

	public CameraManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
