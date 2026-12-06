using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HHHNCBDJNJG : IMessage<HHHNCBDJNJG>, IMessage, IEquatable<HHHNCBDJNJG>, IDeepCloneable<HHHNCBDJNJG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HHHNCBDJNJG> MMNJJHHIGGP = new MessageParser<HHHNCBDJNJG>(() => new HHHNCBDJNJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DEFDLEIEMFO = 1;

	private static readonly FieldCodec<uint> NDKPALJEJOK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GLJLDDDNDMJ = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HHHNCBDJNJG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MFOOFDCCHFI => GLJLDDDNDMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GLJLDDDNDMJ.CalculateSize(NDKPALJEJOK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHHNCBDJNJG(HHHNCBDJNJG FAGMGGJEEDO)
		: this()
	{
		GLJLDDDNDMJ = FAGMGGJEEDO.GLJLDDDNDMJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GLJLDDDNDMJ.WriteTo(ref PIDKCNDGKEF, NDKPALJEJOK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHHNCBDJNJG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHHNCBDJNJG Clone()
	{
		return new HHHNCBDJNJG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHHNCBDJNJG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HHHNCBDJNJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GLJLDDDNDMJ.Equals(FAGMGGJEEDO.GLJLDDDNDMJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 11029u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HHHNCBDJNJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GLJLDDDNDMJ.Add(FAGMGGJEEDO.GLJLDDDNDMJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				GLJLDDDNDMJ.AddEntriesFrom(ref NJLELAOLJLP, NDKPALJEJOK);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GLJLDDDNDMJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
