using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MCLEBENDMIN : IMessage<MCLEBENDMIN>, IMessage, IEquatable<MCLEBENDMIN>, IDeepCloneable<MCLEBENDMIN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MCLEBENDMIN> MMNJJHHIGGP = new MessageParser<MCLEBENDMIN>(() => new MCLEBENDMIN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IOLENHNCCIL = 6;

	private static readonly MapField<uint, int>.Codec LJOGHCPFGEM = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 50u);

	private readonly MapField<uint, int> ADCKOLPLLDC = new MapField<uint, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MCLEBENDMIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(187);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> AJIKLMICEKD => ADCKOLPLLDC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCLEBENDMIN Clone()
	{
		return new MCLEBENDMIN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29191u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ADCKOLPLLDC.CalculateSize(LJOGHCPFGEM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCLEBENDMIN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 50)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				ADCKOLPLLDC.AddEntriesFrom(ref NJLELAOLJLP, LJOGHCPFGEM);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MCLEBENDMIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AJIKLMICEKD.Equals(FAGMGGJEEDO.AJIKLMICEKD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AJIKLMICEKD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCLEBENDMIN(MCLEBENDMIN FAGMGGJEEDO)
		: this()
	{
		ADCKOLPLLDC = FAGMGGJEEDO.ADCKOLPLLDC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCLEBENDMIN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ADCKOLPLLDC.WriteTo(ref PIDKCNDGKEF, LJOGHCPFGEM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MCLEBENDMIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ADCKOLPLLDC.Add(FAGMGGJEEDO.ADCKOLPLLDC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
