using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBLLJNDDJNO : IMessage<GBLLJNDDJNO>, IMessage, IEquatable<GBLLJNDDJNO>, IDeepCloneable<GBLLJNDDJNO>, IBufferMessage
{
	private static readonly MessageParser<GBLLJNDDJNO> MMNJJHHIGGP = new MessageParser<GBLLJNDDJNO>(() => new GBLLJNDDJNO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FIDMBNOIMHC = 1;

	private long IINDFOOCILK;

	public const int CLMGOGLDOIJ = 2;

	private int LDJKFJGCFPK;

	public const int JNCGCLLOKFA = 3;

	private static readonly FieldCodec<uint> FDLDIJGAAKG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AJLNFGKAMLA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GBLLJNDDJNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(44);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LMFLKLGDPKG
	{
		get
		{
			return IINDFOOCILK;
		}
		set
		{
			IINDFOOCILK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NLNIOFKGBOH
	{
		get
		{
			return LDJKFJGCFPK;
		}
		set
		{
			LDJKFJGCFPK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CLBEPHNHPGJ => AJLNFGKAMLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBLLJNDDJNO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBLLJNDDJNO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMFLKLGDPKG != 0L)
		{
			num ^= LMFLKLGDPKG.GetHashCode();
		}
		if (NLNIOFKGBOH != 0)
		{
			num ^= NLNIOFKGBOH.GetHashCode();
		}
		num ^= AJLNFGKAMLA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMFLKLGDPKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(LMFLKLGDPKG);
		}
		if (NLNIOFKGBOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NLNIOFKGBOH);
		}
		AJLNFGKAMLA.WriteTo(ref PIDKCNDGKEF, FDLDIJGAAKG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				LMFLKLGDPKG = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				NLNIOFKGBOH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
			case 26u:
				AJLNFGKAMLA.AddEntriesFrom(ref NJLELAOLJLP, FDLDIJGAAKG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBLLJNDDJNO(GBLLJNDDJNO FAGMGGJEEDO)
		: this()
	{
		IINDFOOCILK = FAGMGGJEEDO.IINDFOOCILK;
		LDJKFJGCFPK = FAGMGGJEEDO.LDJKFJGCFPK;
		AJLNFGKAMLA = FAGMGGJEEDO.AJLNFGKAMLA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMFLKLGDPKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LMFLKLGDPKG);
		}
		if (NLNIOFKGBOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLNIOFKGBOH);
		}
		num += AJLNFGKAMLA.CalculateSize(FDLDIJGAAKG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GBLLJNDDJNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMFLKLGDPKG != 0L)
			{
				LMFLKLGDPKG = FAGMGGJEEDO.LMFLKLGDPKG;
			}
			if (FAGMGGJEEDO.NLNIOFKGBOH != 0)
			{
				NLNIOFKGBOH = FAGMGGJEEDO.NLNIOFKGBOH;
			}
			AJLNFGKAMLA.Add(FAGMGGJEEDO.AJLNFGKAMLA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBLLJNDDJNO Clone()
	{
		return new GBLLJNDDJNO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GBLLJNDDJNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMFLKLGDPKG != FAGMGGJEEDO.LMFLKLGDPKG)
		{
			return false;
		}
		if (NLNIOFKGBOH != FAGMGGJEEDO.NLNIOFKGBOH)
		{
			return false;
		}
		if (!AJLNFGKAMLA.Equals(FAGMGGJEEDO.AJLNFGKAMLA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
