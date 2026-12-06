using System;
using System.Collections.Generic;
using Live2D.Cubism.Framework.UserData;
using UnityEngine;

namespace Live2D.Cubism.Framework.Json;

[Serializable]
public sealed class CubismUserData3Json
{
	[Serializable]
	public struct SerializableMeta
	{
		[SerializeField]
		public int UserDataCount;

		[SerializeField]
		public int TotalUserDataCount;
	}

	[Serializable]
	public struct SerializableUserData
	{
		[SerializeField]
		public string Target;

		[SerializeField]
		public string Id;

		[SerializeField]
		public string Value;
	}

	[SerializeField]
	public int Version;

	[SerializeField]
	public SerializableMeta Meta;

	[SerializeField]
	public SerializableUserData[] UserData;

	public CubismUserDataBody[] IDEIMKGKBPB(JBJGDKAALMH NIBPJNFAFLJ)
	{
		List<CubismUserDataBody> list = new List<CubismUserDataBody>();
		for (int i = 0; i < UserData.Length; i++)
		{
			CubismUserDataBody item = new CubismUserDataBody
			{
				Id = UserData[i].Id,
				Value = UserData[i].Value
			};
			if (NIBPJNFAFLJ == JBJGDKAALMH.ArtMesh && UserData[i].Target == "ArtMesh")
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public CubismUserData3Json()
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

	public static CubismUserData3Json BCBIAEHOEBD(string ILMBCPMEJDG)
	{
		if (!string.IsNullOrEmpty(ILMBCPMEJDG))
		{
			return JsonUtility.FromJson<CubismUserData3Json>(ILMBCPMEJDG);
		}
		return null;
	}

	public static CubismUserData3Json BCBIAEHOEBD(TextAsset EMOIEKFAAAA)
	{
		if (!(EMOIEKFAAAA == null))
		{
			return BCBIAEHOEBD(EMOIEKFAAAA.text);
		}
		return null;
	}
}
