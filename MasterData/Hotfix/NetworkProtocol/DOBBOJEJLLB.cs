using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DOBBOJEJLLB : IMessage<DOBBOJEJLLB>, IMessage, IEquatable<DOBBOJEJLLB>, IDeepCloneable<DOBBOJEJLLB>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NDKFCNEDCMO
	{
		public enum LJJIIOBNFFJ
		{
			[OriginalName("None")]
			None,
			[OriginalName("Cast")]
			Cast,
			[OriginalName("Cancel")]
			Cancel
		}
	}

	private static readonly MessageParser<DOBBOJEJLLB> MMNJJHHIGGP = new MessageParser<DOBBOJEJLLB>(() => new DOBBOJEJLLB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MLEJDBPNCOA = 1;

	private NDKFCNEDCMO.LJJIIOBNFFJ BCNANOIJEII;

	public const int IMKHJDLJJOA = 2;

	private int AMHDGPMMEFH;

	public const int OHFIOGIAFCG = 3;

	private long HMEGJJHHANN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DOBBOJEJLLB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDKFCNEDCMO.LJJIIOBNFFJ KBNKFGLPKGM
	{
		get
		{
			return BCNANOIJEII;
		}
		set
		{
			BCNANOIJEII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LPBDKLADNIF
	{
		get
		{
			return HMEGJJHHANN;
		}
		set
		{
			HMEGJJHHANN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KBNKFGLPKGM != NDKFCNEDCMO.LJJIIOBNFFJ.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KBNKFGLPKGM);
		}
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (LPBDKLADNIF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LPBDKLADNIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DOBBOJEJLLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KBNKFGLPKGM != FAGMGGJEEDO.KBNKFGLPKGM)
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (LPBDKLADNIF != FAGMGGJEEDO.LPBDKLADNIF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KBNKFGLPKGM != NDKFCNEDCMO.LJJIIOBNFFJ.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)KBNKFGLPKGM);
		}
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (LPBDKLADNIF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(LPBDKLADNIF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOBBOJEJLLB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				KBNKFGLPKGM = (NDKFCNEDCMO.LJJIIOBNFFJ)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				LPBDKLADNIF = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOBBOJEJLLB(DOBBOJEJLLB FAGMGGJEEDO)
		: this()
	{
		BCNANOIJEII = FAGMGGJEEDO.BCNANOIJEII;
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		HMEGJJHHANN = FAGMGGJEEDO.HMEGJJHHANN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOBBOJEJLLB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOBBOJEJLLB Clone()
	{
		return new DOBBOJEJLLB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DOBBOJEJLLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KBNKFGLPKGM != NDKFCNEDCMO.LJJIIOBNFFJ.None)
			{
				KBNKFGLPKGM = FAGMGGJEEDO.KBNKFGLPKGM;
			}
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			if (FAGMGGJEEDO.LPBDKLADNIF != 0L)
			{
				LPBDKLADNIF = FAGMGGJEEDO.LPBDKLADNIF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KBNKFGLPKGM != NDKFCNEDCMO.LJJIIOBNFFJ.None)
		{
			num ^= KBNKFGLPKGM.GetHashCode();
		}
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (LPBDKLADNIF != 0L)
		{
			num ^= LPBDKLADNIF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
