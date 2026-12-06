using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class CHAADCFJHMH : IMessage<CHAADCFJHMH>, IMessage, IEquatable<CHAADCFJHMH>, IDeepCloneable<CHAADCFJHMH>, IBufferMessage
{
	private static readonly MessageParser<CHAADCFJHMH> MMNJJHHIGGP = new MessageParser<CHAADCFJHMH>(() => new CHAADCFJHMH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GOMKDOADGLI = 1;

	private static readonly FieldCodec<uint> PEKHDDPBONK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> KMBHFNOKILM = new RepeatedField<uint>();

	public const int DILBAAJPGNI = 2;

	private static readonly FieldCodec<uint> GEFLCBEDPBP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PNFAFDLKIMK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CHAADCFJHMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BOGGAAAKMCA => KMBHFNOKILM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NIFLDJLJBAE => PNFAFDLKIMK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHAADCFJHMH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KMBHFNOKILM.CalculateSize(PEKHDDPBONK);
		num += PNFAFDLKIMK.CalculateSize(GEFLCBEDPBP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHAADCFJHMH(CHAADCFJHMH FAGMGGJEEDO)
		: this()
	{
		KMBHFNOKILM = FAGMGGJEEDO.KMBHFNOKILM.Clone();
		PNFAFDLKIMK = FAGMGGJEEDO.PNFAFDLKIMK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CHAADCFJHMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KMBHFNOKILM.Add(FAGMGGJEEDO.KMBHFNOKILM);
			PNFAFDLKIMK.Add(FAGMGGJEEDO.PNFAFDLKIMK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KMBHFNOKILM.WriteTo(ref PIDKCNDGKEF, PEKHDDPBONK);
		PNFAFDLKIMK.WriteTo(ref PIDKCNDGKEF, GEFLCBEDPBP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 10u:
				KMBHFNOKILM.AddEntriesFrom(ref NJLELAOLJLP, PEKHDDPBONK);
				break;
			case 16u:
			case 18u:
				PNFAFDLKIMK.AddEntriesFrom(ref NJLELAOLJLP, GEFLCBEDPBP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CHAADCFJHMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KMBHFNOKILM.Equals(FAGMGGJEEDO.KMBHFNOKILM))
		{
			return false;
		}
		if (!PNFAFDLKIMK.Equals(FAGMGGJEEDO.PNFAFDLKIMK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHAADCFJHMH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHAADCFJHMH Clone()
	{
		return new CHAADCFJHMH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KMBHFNOKILM.GetHashCode();
		num ^= PNFAFDLKIMK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
