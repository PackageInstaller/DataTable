using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PIENDEPKFBM : IMessage<PIENDEPKFBM>, IMessage, IEquatable<PIENDEPKFBM>, IDeepCloneable<PIENDEPKFBM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PIENDEPKFBM> MMNJJHHIGGP = new MessageParser<PIENDEPKFBM>(() => new PIENDEPKFBM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BFBGPEGKCIH = 1;

	private static readonly FieldCodec<uint> BFOHKDCKOIG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LBIGGKKNMJM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PIENDEPKFBM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OOFADGICAED => LBIGGKKNMJM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIENDEPKFBM(PIENDEPKFBM FAGMGGJEEDO)
		: this()
	{
		LBIGGKKNMJM = FAGMGGJEEDO.LBIGGKKNMJM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LBIGGKKNMJM.CalculateSize(BFOHKDCKOIG);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LBIGGKKNMJM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIENDEPKFBM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIENDEPKFBM Clone()
	{
		return new PIENDEPKFBM(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12337u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LBIGGKKNMJM.WriteTo(ref PIDKCNDGKEF, BFOHKDCKOIG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PIENDEPKFBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LBIGGKKNMJM.Equals(FAGMGGJEEDO.LBIGGKKNMJM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PIENDEPKFBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LBIGGKKNMJM.Add(FAGMGGJEEDO.LBIGGKKNMJM);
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
				LBIGGKKNMJM.AddEntriesFrom(ref NJLELAOLJLP, BFOHKDCKOIG);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIENDEPKFBM()
	{
	}
}
