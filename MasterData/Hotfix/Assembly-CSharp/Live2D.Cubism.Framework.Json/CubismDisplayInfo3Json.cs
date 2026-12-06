using System;
using UnityEngine;

namespace Live2D.Cubism.Framework.Json;

[Serializable]
public sealed class CubismDisplayInfo3Json
{
	[Serializable]
	public struct SerializableParameters
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public string GroupId;

		[SerializeField]
		public string Name;
	}

	[Serializable]
	public struct SerializableParameterGroups
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public string GroupId;

		[SerializeField]
		public string Name;
	}

	[Serializable]
	public struct SerializableParts
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public string Name;
	}

	[SerializeField]
	public int Version;

	[SerializeField]
	public SerializableParameters[] Parameters;

	[SerializeField]
	public SerializableParameterGroups[] ParameterGroups;

	[SerializeField]
	public SerializableParts[] Parts;

	public static CubismDisplayInfo3Json BCBIAEHOEBD(string PLFCENNNLFD)
	{
		if (string.IsNullOrEmpty(PLFCENNNLFD))
		{
			return null;
		}
		return JsonUtility.FromJson<CubismDisplayInfo3Json>(PLFCENNNLFD);
	}

	public CubismDisplayInfo3Json()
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
}
