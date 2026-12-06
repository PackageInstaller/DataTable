using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MNMFKFHAJAM : IMessage<MNMFKFHAJAM>, IMessage, IEquatable<MNMFKFHAJAM>, IDeepCloneable<MNMFKFHAJAM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MNMFKFHAJAM> MMNJJHHIGGP = new MessageParser<MNMFKFHAJAM>(() => new MNMFKFHAJAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	public const int OGLLNODGDAE = 2;

	private bool KNENEMAKOBJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MNMFKFHAJAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(148);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool DPMHBEEGHBA
	{
		get
		{
			return KNENEMAKOBJ;
		}
		set
		{
			KNENEMAKOBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NAJBBPEDLOM.WriteTo(ref PIDKCNDGKEF, KDIKPJJACML);
		if (DPMHBEEGHBA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(DPMHBEEGHBA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNMFKFHAJAM(MNMFKFHAJAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
		KNENEMAKOBJ = FAGMGGJEEDO.KNENEMAKOBJ;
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
			case 8u:
			case 10u:
				NAJBBPEDLOM.AddEntriesFrom(ref NJLELAOLJLP, KDIKPJJACML);
				break;
			case 16u:
				DPMHBEEGHBA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29172u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNMFKFHAJAM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MNMFKFHAJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		if (DPMHBEEGHBA != FAGMGGJEEDO.DPMHBEEGHBA)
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
		num ^= NAJBBPEDLOM.GetHashCode();
		if (DPMHBEEGHBA)
		{
			num ^= DPMHBEEGHBA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNMFKFHAJAM Clone()
	{
		return new MNMFKFHAJAM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNMFKFHAJAM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MNMFKFHAJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
			if (FAGMGGJEEDO.DPMHBEEGHBA)
			{
				DPMHBEEGHBA = FAGMGGJEEDO.DPMHBEEGHBA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
		if (DPMHBEEGHBA)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
