using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FMBDODJPEEF : IMessage<FMBDODJPEEF>, IMessage, IEquatable<FMBDODJPEEF>, IDeepCloneable<FMBDODJPEEF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FMBDODJPEEF> MMNJJHHIGGP = new MessageParser<FMBDODJPEEF>(() => new FMBDODJPEEF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DEFDLEIEMFO = 1;

	private static readonly FieldCodec<uint> NDKPALJEJOK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GLJLDDDNDMJ = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FMBDODJPEEF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MFOOFDCCHFI => GLJLDDDNDMJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FMBDODJPEEF FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMBDODJPEEF(FMBDODJPEEF FAGMGGJEEDO)
		: this()
	{
		GLJLDDDNDMJ = FAGMGGJEEDO.GLJLDDDNDMJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMBDODJPEEF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FMBDODJPEEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GLJLDDDNDMJ.Add(FAGMGGJEEDO.GLJLDDDNDMJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMBDODJPEEF);
	}

	public uint KGGCAEPMFHB()
	{
		return 11030u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMBDODJPEEF Clone()
	{
		return new FMBDODJPEEF(this);
	}
}
