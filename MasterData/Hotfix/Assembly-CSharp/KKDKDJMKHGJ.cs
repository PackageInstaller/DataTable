using System;
using System.IO;
using System.Text;
using GF.DarKov.VolumeTrigger;

public static class KKDKDJMKHGJ
{
	private const string OBMPCABEPHF = "[VolumeTrigger]";

	private static float[] OJLNACOHHEA(BinaryReader DGLFBLJMNOE, int CCFNJIAIHMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		return (float[])/*OpCode not supported: Nop*/;
	}

	public static byte[] IDHKAEFJFDB(DarKovVolumeTriggerExportFile KODBKDJMNEH)
	{
		if (KODBKDJMNEH == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] write failed: file=null");
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter pNCDBAIHEDM = new BinaryWriter(memoryStream, Encoding.UTF8);
		HMDGGGEHAKD(KODBKDJMNEH, pNCDBAIHEDM);
		return memoryStream.ToArray();
	}

	public static DarKovVolumeTriggerExportFile DIIELFEDCEA(byte[] CBGJPGEAHKH, int GDEDOJBFHKL, int MFJNHGKBPND)
	{
		int num = CBGJPGEAHKH?.Length ?? (-1);
		if (num < 20)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] read failed: len={0} need={1}", num, 20);
			return null;
		}
		try
		{
			using MemoryStream input = new MemoryStream(CBGJPGEAHKH);
			using BinaryReader dGLFBLJMNOE = new BinaryReader(input, Encoding.UTF8);
			return MBHFCEJHLOF(dGLFBLJMNOE, num, GDEDOJBFHKL, MFJNHGKBPND);
		}
		catch (Exception kBPOAHCNKOE)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] read failed: stage={0} difficulty={1} err={2}", GDEDOJBFHKL, MFJNHGKBPND, kBPOAHCNKOE);
			return null;
		}
	}

	private static void GOJGOJFEINC(BinaryWriter PNCDBAIHEDM, float[] BFCOAEMHEOG, int MHOLJAHNHLD)
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Invalid branch target*/;
	}

	private static void HMDGGGEHAKD(DarKovVolumeTriggerExportFile KODBKDJMNEH, BinaryWriter PNCDBAIHEDM)
	{
		int num = ((KODBKDJMNEH.triggers != null) ? KODBKDJMNEH.triggers.Length : 0);
		DarKovVolumeTriggerExportData[] array = new DarKovVolumeTriggerExportData[num];
		if (num > 0)
		{
			Array.Copy(KODBKDJMNEH.triggers, array, num);
			uint[] array2 = new uint[num];
			for (int i = 0; i < num; i++)
			{
				array2[i] = array[i].triggerId;
			}
			Array.Sort(array2, array);
		}
		PNCDBAIHEDM.Write(1196709444u);
		PNCDBAIHEDM.Write(3);
		PNCDBAIHEDM.Write(KODBKDJMNEH.stageId);
		PNCDBAIHEDM.Write(KODBKDJMNEH.difficulty);
		PNCDBAIHEDM.Write(num);
		for (int j = 0; j < num; j++)
		{
			ref DarKovVolumeTriggerExportData reference = ref array[j];
			if (reference.d == null || reference.d.Length < 10 || reference.aabb == null || reference.aabb.Length < 6)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] geometry incomplete, padded zero: id={0} group={1}", reference.triggerId, reference.groupId);
			}
			PNCDBAIHEDM.Write(reference.triggerId);
			PNCDBAIHEDM.Write(reference.groupId);
			PNCDBAIHEDM.Write(reference.shape);
			GOJGOJFEINC(PNCDBAIHEDM, reference.d, 10);
			GOJGOJFEINC(PNCDBAIHEDM, reference.aabb, 6);
			PNCDBAIHEDM.Write(reference.mode);
			PNCDBAIHEDM.Write(reference.phase);
			PNCDBAIHEDM.Write(reference.business);
			PNCDBAIHEDM.Write(reference.cutsceneId);
			PNCDBAIHEDM.Write(reference.initiallyActive);
		}
	}

	private static DarKovVolumeTriggerExportFile MBHFCEJHLOF(BinaryReader DGLFBLJMNOE, int MCDAKDBJJPP, int GDEDOJBFHKL, int MFJNHGKBPND)
	{
		uint num = DGLFBLJMNOE.ReadUInt32();
		if (num != 1196709444)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] read failed: magic=0x{0:X8} need=0x{1:X8}", num, 1196709444u);
			return null;
		}
		int num2 = DGLFBLJMNOE.ReadInt32();
		if (num2 < 1 || num2 > 3)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] read failed: version={0} support=1..{1}", num2, 3);
			return null;
		}
		int num3 = DGLFBLJMNOE.ReadInt32();
		int num4 = DGLFBLJMNOE.ReadInt32();
		int num5 = DGLFBLJMNOE.ReadInt32();
		long num6 = 20 + (long)num5 * (long)(num2 switch
		{
			2 => 83, 
			1 => 78, 
			_ => 84, 
		});
		if (num5 < 0 || num6 > MCDAKDBJJPP)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] read failed: count={0} need={1} len={2}", num5, num6, MCDAKDBJJPP);
			return null;
		}
		if (num3 != GDEDOJBFHKL || num4 != MFJNHGKBPND)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] header mismatch: file={0}/{1} expect={2}/{3}", num3, num4, GDEDOJBFHKL, MFJNHGKBPND);
		}
		DarKovVolumeTriggerExportFile darKovVolumeTriggerExportFile = new DarKovVolumeTriggerExportFile
		{
			stageId = num3,
			difficulty = num4,
			triggers = new DarKovVolumeTriggerExportData[num5]
		};
		for (int i = 0; i < num5; i++)
		{
			darKovVolumeTriggerExportFile.triggers[i] = new DarKovVolumeTriggerExportData
			{
				triggerId = DGLFBLJMNOE.ReadUInt32(),
				groupId = DGLFBLJMNOE.ReadUInt32(),
				shape = DGLFBLJMNOE.ReadInt32(),
				d = OJLNACOHHEA(DGLFBLJMNOE, 10),
				aabb = OJLNACOHHEA(DGLFBLJMNOE, 6),
				mode = DGLFBLJMNOE.ReadByte(),
				phase = DGLFBLJMNOE.ReadByte(),
				business = (byte)((num2 >= 2) ? DGLFBLJMNOE.ReadByte() : 0),
				cutsceneId = ((num2 >= 2) ? DGLFBLJMNOE.ReadUInt32() : 0u),
				initiallyActive = (byte)((num2 < 3) ? 1 : DGLFBLJMNOE.ReadByte())
			};
			KJCLEAEAODO.DLDGJFIJEBG(ref darKovVolumeTriggerExportFile.triggers[i]);
		}
		KJCLEAEAODO.MMBOMDIKIMK(darKovVolumeTriggerExportFile.triggers);
		return darKovVolumeTriggerExportFile;
	}
}
