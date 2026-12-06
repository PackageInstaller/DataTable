using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BACCPIIBJEG : IMessage<BACCPIIBJEG>, IMessage, IEquatable<BACCPIIBJEG>, IDeepCloneable<BACCPIIBJEG>, IBufferMessage
{
	private static readonly MessageParser<BACCPIIBJEG> MMNJJHHIGGP = new MessageParser<BACCPIIBJEG>(() => new BACCPIIBJEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HMFBGAFEEAK = 1;

	private static readonly MapField<uint, KOPHNMLEBBA>.Codec NOIGGPPKNKP = new MapField<uint, KOPHNMLEBBA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOPHNMLEBBA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KOPHNMLEBBA> FIDPGKABFAP = new MapField<uint, KOPHNMLEBBA>();

	public const int IAGHNFKNDMK = 2;

	private static readonly MapField<uint, NMKFJAGKOGN>.Codec MPAFFNKDPIJ = new MapField<uint, NMKFJAGKOGN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NMKFJAGKOGN.IDHIIDONIOL), 18u);

	private readonly MapField<uint, NMKFJAGKOGN> NMKGIEDMGNG = new MapField<uint, NMKFJAGKOGN>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BACCPIIBJEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KOPHNMLEBBA> DMCEFHHALJA => FIDPGKABFAP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NMKFJAGKOGN> DAJFJKALPFM => NMKGIEDMGNG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BACCPIIBJEG Clone()
	{
		return new BACCPIIBJEG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BACCPIIBJEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FIDPGKABFAP.Add(FAGMGGJEEDO.FIDPGKABFAP);
			NMKGIEDMGNG.Add(FAGMGGJEEDO.NMKGIEDMGNG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BACCPIIBJEG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FIDPGKABFAP.CalculateSize(NOIGGPPKNKP);
		num += NMKGIEDMGNG.CalculateSize(MPAFFNKDPIJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FIDPGKABFAP.WriteTo(ref PIDKCNDGKEF, NOIGGPPKNKP);
		NMKGIEDMGNG.WriteTo(ref PIDKCNDGKEF, MPAFFNKDPIJ);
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
		num ^= DMCEFHHALJA.GetHashCode();
		num ^= DAJFJKALPFM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BACCPIIBJEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DMCEFHHALJA.Equals(FAGMGGJEEDO.DMCEFHHALJA))
		{
			return false;
		}
		if (!DAJFJKALPFM.Equals(FAGMGGJEEDO.DAJFJKALPFM))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BACCPIIBJEG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BACCPIIBJEG(BACCPIIBJEG FAGMGGJEEDO)
		: this()
	{
		FIDPGKABFAP = FAGMGGJEEDO.FIDPGKABFAP.Clone();
		NMKGIEDMGNG = FAGMGGJEEDO.NMKGIEDMGNG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				FIDPGKABFAP.AddEntriesFrom(ref NJLELAOLJLP, NOIGGPPKNKP);
				break;
			case 18u:
				NMKGIEDMGNG.AddEntriesFrom(ref NJLELAOLJLP, MPAFFNKDPIJ);
				break;
			}
		}
	}
}
