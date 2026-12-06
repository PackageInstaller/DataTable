using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MEDGAMLIFME : IMessage<MEDGAMLIFME>, IMessage, IEquatable<MEDGAMLIFME>, IDeepCloneable<MEDGAMLIFME>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MEDGAMLIFME> MMNJJHHIGGP = new MessageParser<MEDGAMLIFME>(() => new MEDGAMLIFME());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IGAOCAMOAAK = 1;

	private static readonly FieldCodec<uint> MJKOOFEIIDA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> DDHCGJHJMBD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MEDGAMLIFME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DPOFEFNKBDA => DDHCGJHJMBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MEDGAMLIFME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DDHCGJHJMBD.Equals(FAGMGGJEEDO.DDHCGJHJMBD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				DDHCGJHJMBD.AddEntriesFrom(ref NJLELAOLJLP, MJKOOFEIIDA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEDGAMLIFME);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEDGAMLIFME Clone()
	{
		return new MEDGAMLIFME(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEDGAMLIFME()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DDHCGJHJMBD.WriteTo(ref PIDKCNDGKEF, MJKOOFEIIDA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MEDGAMLIFME(MEDGAMLIFME FAGMGGJEEDO)
		: this()
	{
		DDHCGJHJMBD = FAGMGGJEEDO.DDHCGJHJMBD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DDHCGJHJMBD.CalculateSize(MJKOOFEIIDA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MEDGAMLIFME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DDHCGJHJMBD.Add(FAGMGGJEEDO.DDHCGJHJMBD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DDHCGJHJMBD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 29448u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
