using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Json;
using UnityEngine;

namespace Live2D.Cubism.Framework.Expression;

public class CubismExpressionData : ScriptableObject
{
	[Serializable]
	public struct SerializableExpressionParameter
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public float Value;

		[SerializeField]
		public BCECNHDJHND Blend;
	}

	[CompilerGenerated]
	private sealed class GJOFOIADJLP
	{
		public CubismExp3Json json;

		public GJOFOIADJLP()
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

	[CompilerGenerated]
	private sealed class EBHMNIJDNBF
	{
		public int i;

		public GJOFOIADJLP CS_0024_003C_003E8__locals1;

		internal bool INLEHGJGIOI(CubismParameter p)
		{
			return p.name == CS_0024_003C_003E8__locals1.json.Parameters[i].Id;
		}

		public EBHMNIJDNBF()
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

	[SerializeField]
	public string Type;

	[SerializeField]
	public string Name;

	[SerializeField]
	public float FadeInTime;

	[SerializeField]
	public float FadeOutTime;

	[SerializeField]
	public SerializableExpressionParameter[] Parameters;

	public CubismExpressionData()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static SerializableExpressionParameter HKPLAJGMKHO(CubismExpressionData OHABOPDPJKK, string LOFOELMBDBM)
	{
		SerializableExpressionParameter result = new SerializableExpressionParameter
		{
			Id = "",
			Value = 0f,
			Blend = BCECNHDJHND.Override
		};
		if (OHABOPDPJKK == null || string.IsNullOrEmpty(LOFOELMBDBM))
		{
			Debug.LogError("Idle表情为空或者传入节点名为空");
		}
		else
		{
			SerializableExpressionParameter[] parameters = OHABOPDPJKK.Parameters;
			for (int i = 0; i < parameters.Length; i++)
			{
				SerializableExpressionParameter result2 = parameters[i];
				if (LOFOELMBDBM.Equals(result2.Id))
				{
					return result2;
				}
			}
		}
		return result;
	}

	public static CubismExpressionData DEHOBEDIHMI(CubismParameter[] OIPNMIIEPGM, CubismExpressionData OHABOPDPJKK, CubismExp3Json MCKHOKCGENJ, string LJOKKHADJFE = null)
	{
		GJOFOIADJLP gJOFOIADJLP = new GJOFOIADJLP();
		gJOFOIADJLP.json = MCKHOKCGENJ;
		string[] array = Path.GetFileNameWithoutExtension(LJOKKHADJFE).Split('.');
		OHABOPDPJKK.Type = gJOFOIADJLP.json.Type;
		OHABOPDPJKK.FadeInTime = gJOFOIADJLP.json.FadeInTime;
		OHABOPDPJKK.FadeOutTime = gJOFOIADJLP.json.FadeOutTime;
		OHABOPDPJKK.Parameters = new SerializableExpressionParameter[gJOFOIADJLP.json.Parameters.Length];
		OHABOPDPJKK.Name = ((array[0] == null) ? string.Empty : array[0]);
		OIPNMIIEPGM.ToList();
		EBHMNIJDNBF CS_0024_003C_003E8__locals22 = new EBHMNIJDNBF();
		CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1 = gJOFOIADJLP;
		CS_0024_003C_003E8__locals22.i = 0;
		while (CS_0024_003C_003E8__locals22.i < CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.json.Parameters.Length)
		{
			OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Id = CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.json.Parameters[CS_0024_003C_003E8__locals22.i].Id;
			float num = 0f;
			CubismParameter cubismParameter = OIPNMIIEPGM.FirstOrDefault((CubismParameter p) => p.name == CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.json.Parameters[CS_0024_003C_003E8__locals22.i].Id);
			if (cubismParameter != null)
			{
				num = cubismParameter.Value;
			}
			OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Value = num + CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.json.Parameters[CS_0024_003C_003E8__locals22.i].Value;
			switch (CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.json.Parameters[CS_0024_003C_003E8__locals22.i].Blend)
			{
			case "Add":
				OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Blend = BCECNHDJHND.Override;
				break;
			case "Multiply":
				OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Blend = BCECNHDJHND.Multiply;
				break;
			case "Overwrite":
				OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Blend = BCECNHDJHND.Override;
				break;
			default:
				OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Blend = BCECNHDJHND.Additive;
				break;
			}
			if (OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Id.Equals("ParamShine"))
			{
				OHABOPDPJKK.Parameters[CS_0024_003C_003E8__locals22.i].Blend = BCECNHDJHND.Additive;
			}
			int i = CS_0024_003C_003E8__locals22.i + 1;
			CS_0024_003C_003E8__locals22.i = i;
		}
		return OHABOPDPJKK;
	}

	public static CubismExpressionData DEHOBEDIHMI(CubismParameter[] OIPNMIIEPGM, CubismExp3Json MCKHOKCGENJ, string LJOKKHADJFE = null)
	{
		CubismExpressionData oHABOPDPJKK = ScriptableObject.CreateInstance<CubismExpressionData>();
		return DEHOBEDIHMI(OIPNMIIEPGM, oHABOPDPJKK, MCKHOKCGENJ, LJOKKHADJFE);
	}

	public static void COOAFKOBCAK(CubismExpressionData OHABOPDPJKK, BCECNHDJHND GDOKHMHOCKH, CubismExpressionData MMABDNICLBP = null)
	{
		SerializableExpressionParameter[] parameters = OHABOPDPJKK.Parameters;
		OHABOPDPJKK.Parameters = new SerializableExpressionParameter[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			OHABOPDPJKK.Parameters[i].Id = parameters[i].Id;
			if (MMABDNICLBP != null)
			{
				SerializableExpressionParameter serializableExpressionParameter = HKPLAJGMKHO(MMABDNICLBP, parameters[i].Id);
				if (!string.IsNullOrEmpty(serializableExpressionParameter.Id))
				{
					OHABOPDPJKK.Parameters[i].Value = parameters[i].Value + serializableExpressionParameter.Value;
					OHABOPDPJKK.Parameters[i].Blend = GDOKHMHOCKH;
				}
				else
				{
					Debug.LogError(OHABOPDPJKK.Name + "的节点" + parameters[i].Id + "在Idle表情中找不到该节点，按默认值处理\uffe3へ\uffe3");
					OHABOPDPJKK.Parameters[i].Value = 0f;
					OHABOPDPJKK.Parameters[i].Blend = GDOKHMHOCKH;
				}
			}
			else
			{
				OHABOPDPJKK.Parameters[i].Value = parameters[i].Value;
				OHABOPDPJKK.Parameters[i].Blend = GDOKHMHOCKH;
			}
		}
	}
}
