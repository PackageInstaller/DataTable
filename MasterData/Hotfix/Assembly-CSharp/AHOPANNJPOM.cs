using System.IO;
using System.Text;
using GF.DarKov;
using UnityEngine;

public static class AHOPANNJPOM
{
	private const uint CJPLCPBCDAD = 1280262980u;

	private const int IAFJDOGNNLM = 2;

	private static float[] OJLNACOHHEA(BinaryReader DGLFBLJMNOE, int CCFNJIAIHMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		return (float[])/*OpCode not supported: Nop*/;
	}

	public static void KKOFLOEDLCF(ColliderExportData DMLAAAJAFLL, string FBIHLBMACFJ)
	{
		using FileStream output = new FileStream(FBIHLBMACFJ, FileMode.Create, FileAccess.Write);
		using BinaryWriter pNCDBAIHEDM = new BinaryWriter(output, Encoding.UTF8);
		KKOFLOEDLCF(DMLAAAJAFLL, pNCDBAIHEDM);
	}

	public static ColliderExportData KJLBIBPPDCA(string FBIHLBMACFJ)
	{
		return DIIELFEDCEA(File.ReadAllBytes(FBIHLBMACFJ));
	}

	public static ColliderExportData DIIELFEDCEA(byte[] CBGJPGEAHKH)
	{
		using MemoryStream input = new MemoryStream(CBGJPGEAHKH);
		using BinaryReader dGLFBLJMNOE = new BinaryReader(input, Encoding.UTF8);
		return DIIELFEDCEA(dGLFBLJMNOE);
	}

	public static byte[] IDHKAEFJFDB(ColliderExportData DMLAAAJAFLL)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter pNCDBAIHEDM = new BinaryWriter(memoryStream, Encoding.UTF8);
		KKOFLOEDLCF(DMLAAAJAFLL, pNCDBAIHEDM);
		return memoryStream.ToArray();
	}

	private static void KKOFLOEDLCF(ColliderExportData DMLAAAJAFLL, BinaryWriter PNCDBAIHEDM)
	{
		PNCDBAIHEDM.Write(1280262980u);
		PNCDBAIHEDM.Write(2);
		PNCDBAIHEDM.Write(DMLAAAJAFLL.sceneName ?? "");
		PNCDBAIHEDM.Write(DMLAAAJAFLL.cellSize);
		PNCDBAIHEDM.Write(DMLAAAJAFLL.cellCountX);
		PNCDBAIHEDM.Write(DMLAAAJAFLL.cellCountY);
		PNCDBAIHEDM.Write(DMLAAAJAFLL.cellCountZ);
		GOJGOJFEINC(PNCDBAIHEDM, DMLAAAJAFLL.originOffset, 3);
		PNCDBAIHEDM.Write(DMLAAAJAFLL.totalObjectCount);
		PNCDBAIHEDM.Write(DMLAAAJAFLL.totalBoxCount);
		int num = ((DMLAAAJAFLL.objects != null) ? DMLAAAJAFLL.objects.Length : 0);
		PNCDBAIHEDM.Write(num);
		for (int i = 0; i < num; i++)
		{
			ref ExportObjectData reference = ref DMLAAAJAFLL.objects[i];
			GOJGOJFEINC(PNCDBAIHEDM, reference.d, 7);
			PNCDBAIHEDM.Write(reference.cellX);
			PNCDBAIHEDM.Write(reference.cellY);
			PNCDBAIHEDM.Write(reference.cellZ);
			int num2 = ((reference.boxes != null) ? reference.boxes.Length : 0);
			PNCDBAIHEDM.Write(num2);
			for (int j = 0; j < num2; j++)
			{
				ref ExportBoxData reference2 = ref reference.boxes[j];
				PNCDBAIHEDM.Write(reference2.id);
				PNCDBAIHEDM.Write(reference2.surfaceType);
				GOJGOJFEINC(PNCDBAIHEDM, reference2.d, 10);
			}
		}
	}

	private static void GOJGOJFEINC(BinaryWriter PNCDBAIHEDM, float[] BFCOAEMHEOG, int MHOLJAHNHLD)
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Invalid branch target*/;
	}

	private static ColliderExportData DIIELFEDCEA(BinaryReader DGLFBLJMNOE)
	{
		if (DGLFBLJMNOE.ReadUInt32() != 1280262980)
		{
			Debug.LogError("[ColliderBinary] Invalid magic header.");
			return null;
		}
		int num = DGLFBLJMNOE.ReadInt32();
		if (num < 1 || num > 2)
		{
			Debug.LogError($"[ColliderBinary] Unsupported version: {num}");
			return null;
		}
		ColliderExportData colliderExportData = new ColliderExportData
		{
			sceneName = DGLFBLJMNOE.ReadString(),
			cellSize = DGLFBLJMNOE.ReadSingle(),
			cellCountX = DGLFBLJMNOE.ReadInt32(),
			cellCountY = DGLFBLJMNOE.ReadInt32(),
			cellCountZ = DGLFBLJMNOE.ReadInt32(),
			originOffset = OJLNACOHHEA(DGLFBLJMNOE, 3)
		};
		colliderExportData.totalObjectCount = DGLFBLJMNOE.ReadInt32();
		colliderExportData.totalBoxCount = DGLFBLJMNOE.ReadInt32();
		int num2 = DGLFBLJMNOE.ReadInt32();
		colliderExportData.objects = new ExportObjectData[num2];
		for (int i = 0; i < num2; i++)
		{
			ExportObjectData exportObjectData = new ExportObjectData
			{
				d = OJLNACOHHEA(DGLFBLJMNOE, 7),
				cellX = DGLFBLJMNOE.ReadInt32(),
				cellY = DGLFBLJMNOE.ReadInt32(),
				cellZ = DGLFBLJMNOE.ReadInt32()
			};
			int num3 = DGLFBLJMNOE.ReadInt32();
			exportObjectData.boxes = new ExportBoxData[num3];
			for (int j = 0; j < num3; j++)
			{
				int id = DGLFBLJMNOE.ReadInt32();
				int surfaceType = ((num >= 2) ? DGLFBLJMNOE.ReadInt32() : 0);
				exportObjectData.boxes[j] = new ExportBoxData
				{
					id = id,
					surfaceType = surfaceType,
					d = OJLNACOHHEA(DGLFBLJMNOE, 10)
				};
			}
			colliderExportData.objects[i] = exportObjectData;
		}
		return colliderExportData;
	}
}
