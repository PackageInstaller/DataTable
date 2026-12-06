using System;
using System.Collections.Generic;
using UnityEngine;

namespace Live2D.Cubism.Framework.Json;

[Serializable]
public sealed class CubismPose3Json
{
	[Serializable]
	public struct SerializablePoseGroup
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public string[] Link;
	}

	[SerializeField]
	public string Type;

	[SerializeField]
	public float FadeInTime;

	[SerializeField]
	public SerializablePoseGroup[][] Groups;

	public CubismPose3Json()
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

	public static CubismPose3Json BCBIAEHOEBD(string GBNJNJMGPCJ)
	{
		if (string.IsNullOrEmpty(GBNJNJMGPCJ))
		{
			return null;
		}
		CubismPose3Json cubismPose3Json = new CubismPose3Json();
		BFGDHFJBNEA bFGDHFJBNEA = FDPJLCKLLOP.LIOAKEPEPNH(GBNJNJMGPCJ);
		cubismPose3Json.Type = ((bFGDHFJBNEA.GMBACJEEACH("Type") == null) ? null : bFGDHFJBNEA.GMBACJEEACH("Type").BAMKDPCGDHE());
		cubismPose3Json.FadeInTime = ((bFGDHFJBNEA.GMBACJEEACH("FadeInTime") == null) ? 0.5f : bFGDHFJBNEA.GMBACJEEACH("FadeInTime").PEJFEFKAJNC());
		List<BFGDHFJBNEA> list = ((bFGDHFJBNEA.GMBACJEEACH("Groups") == null) ? null : bFGDHFJBNEA.GMBACJEEACH("Groups").OEDODBGHECJ(null));
		if (list != null)
		{
			cubismPose3Json.Groups = new SerializablePoseGroup[list.Count][];
			for (int i = 0; i < list.Count; i++)
			{
				int count = list.get_Item(i).OEDODBGHECJ(null).Count;
				cubismPose3Json.Groups[i] = new SerializablePoseGroup[count];
				for (int j = 0; j < count; j++)
				{
					cubismPose3Json.Groups[i][j].Id = list.get_Item(i).OEDODBGHECJ(null).get_Item(j)
						.GMBACJEEACH("Id")
						.BAMKDPCGDHE();
					List<BFGDHFJBNEA> list2 = list.get_Item(i).OEDODBGHECJ(null).get_Item(j)
						.GMBACJEEACH("Link")
						.OEDODBGHECJ(null);
					if (list2.Count != 0)
					{
						cubismPose3Json.Groups[i][j].Link = new string[list2.Count];
						for (int k = 0; k < list2.Count; k++)
						{
							cubismPose3Json.Groups[i][j].Link[k] = list2.get_Item(k).BAMKDPCGDHE();
						}
					}
				}
			}
		}
		return cubismPose3Json;
	}

	public static CubismPose3Json BCBIAEHOEBD(TextAsset GGCFLGHKJLJ)
	{
		if (!(GGCFLGHKJLJ == null))
		{
			return BCBIAEHOEBD(GGCFLGHKJLJ.text);
		}
		return null;
	}
}
