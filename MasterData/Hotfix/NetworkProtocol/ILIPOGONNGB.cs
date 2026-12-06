using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ILIPOGONNGB : IMessage<ILIPOGONNGB>, IMessage, IEquatable<ILIPOGONNGB>, IDeepCloneable<ILIPOGONNGB>, IBufferMessage
{
	private static readonly MessageParser<ILIPOGONNGB> MMNJJHHIGGP = new MessageParser<ILIPOGONNGB>(() => new ILIPOGONNGB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KCLKLCIGNEM = 1;

	private uint CJDMNHDHKLE;

	public const int JBOGDKFDABD = 2;

	private uint CBMONEOIBDN;

	public const int BJDLHBJJDAE = 3;

	private uint GHLJKBFFCBJ;

	public const int HGMHMLJPOFJ = 4;

	private static readonly FieldCodec<uint> EGLEIMJEKJL = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PPJNJJOBBCK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ILIPOGONNGB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(45);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PHFLBOFBCPL
	{
		get
		{
			return CJDMNHDHKLE;
		}
		set
		{
			CJDMNHDHKLE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FIBODHEODAP
	{
		get
		{
			return CBMONEOIBDN;
		}
		set
		{
			CBMONEOIBDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NHLPLGHJDCA
	{
		get
		{
			return GHLJKBFFCBJ;
		}
		set
		{
			GHLJKBFFCBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DGKIKCNKMHK => PPJNJJOBBCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ILIPOGONNGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PHFLBOFBCPL != 0)
			{
				PHFLBOFBCPL = FAGMGGJEEDO.PHFLBOFBCPL;
			}
			if (FAGMGGJEEDO.FIBODHEODAP != 0)
			{
				FIBODHEODAP = FAGMGGJEEDO.FIBODHEODAP;
			}
			if (FAGMGGJEEDO.NHLPLGHJDCA != 0)
			{
				NHLPLGHJDCA = FAGMGGJEEDO.NHLPLGHJDCA;
			}
			PPJNJJOBBCK.Add(FAGMGGJEEDO.PPJNJJOBBCK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PHFLBOFBCPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PHFLBOFBCPL);
		}
		if (FIBODHEODAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FIBODHEODAP);
		}
		if (NHLPLGHJDCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NHLPLGHJDCA);
		}
		PPJNJJOBBCK.WriteTo(ref PIDKCNDGKEF, EGLEIMJEKJL);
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
				PHFLBOFBCPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FIBODHEODAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NHLPLGHJDCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				PPJNJJOBBCK.AddEntriesFrom(ref NJLELAOLJLP, EGLEIMJEKJL);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PHFLBOFBCPL != 0)
		{
			num ^= PHFLBOFBCPL.GetHashCode();
		}
		if (FIBODHEODAP != 0)
		{
			num ^= FIBODHEODAP.GetHashCode();
		}
		if (NHLPLGHJDCA != 0)
		{
			num ^= NHLPLGHJDCA.GetHashCode();
		}
		num ^= PPJNJJOBBCK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILIPOGONNGB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILIPOGONNGB Clone()
	{
		return new ILIPOGONNGB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFLBOFBCPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFLBOFBCPL);
		}
		if (FIBODHEODAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIBODHEODAP);
		}
		if (NHLPLGHJDCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHLPLGHJDCA);
		}
		num += PPJNJJOBBCK.CalculateSize(EGLEIMJEKJL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ILIPOGONNGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFLBOFBCPL != FAGMGGJEEDO.PHFLBOFBCPL)
		{
			return false;
		}
		if (FIBODHEODAP != FAGMGGJEEDO.FIBODHEODAP)
		{
			return false;
		}
		if (NHLPLGHJDCA != FAGMGGJEEDO.NHLPLGHJDCA)
		{
			return false;
		}
		if (!PPJNJJOBBCK.Equals(FAGMGGJEEDO.PPJNJJOBBCK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILIPOGONNGB(ILIPOGONNGB FAGMGGJEEDO)
		: this()
	{
		CJDMNHDHKLE = FAGMGGJEEDO.CJDMNHDHKLE;
		CBMONEOIBDN = FAGMGGJEEDO.CBMONEOIBDN;
		GHLJKBFFCBJ = FAGMGGJEEDO.GHLJKBFFCBJ;
		PPJNJJOBBCK = FAGMGGJEEDO.PPJNJJOBBCK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ILIPOGONNGB()
	{
	}
}
