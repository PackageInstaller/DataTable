using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LKFODLPGCGG : IMessage<LKFODLPGCGG>, IMessage, IEquatable<LKFODLPGCGG>, IDeepCloneable<LKFODLPGCGG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LKFODLPGCGG> MMNJJHHIGGP = new MessageParser<LKFODLPGCGG>(() => new LKFODLPGCGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KILFAIDKEDG = 1;

	private OLADCEFKDHF HHLLIADFNCP;

	public const int ILAOPHKIGHF = 2;

	private uint BNIKBKNGJNJ;

	public const int KPFLLMDIHAL = 3;

	private static readonly FieldCodec<uint> EDADBLIBLFF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EFNJLFKKEHE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LKFODLPGCGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLADCEFKDHF GNLIGLGICJE
	{
		get
		{
			return HHLLIADFNCP;
		}
		set
		{
			HHLLIADFNCP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint PMKJECNDEND
	{
		get
		{
			return BNIKBKNGJNJ;
		}
		set
		{
			BNIKBKNGJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LINNPCKLKMP => EFNJLFKKEHE;

	public uint KGGCAEPMFHB()
	{
		return 21998u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKFODLPGCGG(LKFODLPGCGG FAGMGGJEEDO)
		: this()
	{
		HHLLIADFNCP = ((FAGMGGJEEDO.HHLLIADFNCP != null) ? FAGMGGJEEDO.HHLLIADFNCP.Clone() : null);
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		EFNJLFKKEHE = FAGMGGJEEDO.EFNJLFKKEHE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				if (HHLLIADFNCP == null)
				{
					GNLIGLGICJE = new OLADCEFKDHF();
				}
				NJLELAOLJLP.ReadMessage(GNLIGLGICJE);
				break;
			case 16u:
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				EFNJLFKKEHE.AddEntriesFrom(ref NJLELAOLJLP, EDADBLIBLFF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKFODLPGCGG Clone()
	{
		return new LKFODLPGCGG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HHLLIADFNCP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNLIGLGICJE);
		}
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		num += EFNJLFKKEHE.CalculateSize(EDADBLIBLFF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKFODLPGCGG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HHLLIADFNCP != null)
		{
			num ^= GNLIGLGICJE.GetHashCode();
		}
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		num ^= EFNJLFKKEHE.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LKFODLPGCGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HHLLIADFNCP != null)
		{
			if (HHLLIADFNCP == null)
			{
				GNLIGLGICJE = new OLADCEFKDHF();
			}
			GNLIGLGICJE.MergeFrom(FAGMGGJEEDO.GNLIGLGICJE);
		}
		if (FAGMGGJEEDO.PMKJECNDEND != 0)
		{
			PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
		}
		EFNJLFKKEHE.Add(FAGMGGJEEDO.EFNJLFKKEHE);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKFODLPGCGG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LKFODLPGCGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GNLIGLGICJE, FAGMGGJEEDO.GNLIGLGICJE))
		{
			return false;
		}
		if (PMKJECNDEND != FAGMGGJEEDO.PMKJECNDEND)
		{
			return false;
		}
		if (!EFNJLFKKEHE.Equals(FAGMGGJEEDO.EFNJLFKKEHE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HHLLIADFNCP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GNLIGLGICJE);
		}
		if (PMKJECNDEND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PMKJECNDEND);
		}
		EFNJLFKKEHE.WriteTo(ref PIDKCNDGKEF, EDADBLIBLFF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
