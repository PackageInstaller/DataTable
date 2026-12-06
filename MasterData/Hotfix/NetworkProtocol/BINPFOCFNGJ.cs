using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BINPFOCFNGJ : IMessage<BINPFOCFNGJ>, IMessage, IEquatable<BINPFOCFNGJ>, IDeepCloneable<BINPFOCFNGJ>, IBufferMessage
{
	private static readonly MessageParser<BINPFOCFNGJ> MMNJJHHIGGP = new MessageParser<BINPFOCFNGJ>(() => new BINPFOCFNGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int AIINEOEONPC = 2;

	private HOPJKOJOIEB IHAJDCLGLDF;

	public const int CDCIICGFHAC = 3;

	private static readonly MapField<uint, uint>.Codec FOEJJFPODAD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> FLKBLCADFFD = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BINPFOCFNGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSeasonReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB MOAOKKHEJPD
	{
		get
		{
			return IHAJDCLGLDF;
		}
		set
		{
			IHAJDCLGLDF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> ACCKFBHMHNN => FLKBLCADFFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BINPFOCFNGJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BINPFOCFNGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.IHAJDCLGLDF != null)
		{
			if (IHAJDCLGLDF == null)
			{
				MOAOKKHEJPD = new HOPJKOJOIEB();
			}
			MOAOKKHEJPD.MergeFrom(FAGMGGJEEDO.MOAOKKHEJPD);
		}
		FLKBLCADFFD.Add(FAGMGGJEEDO.FLKBLCADFFD);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BINPFOCFNGJ(BINPFOCFNGJ FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		IHAJDCLGLDF = ((FAGMGGJEEDO.IHAJDCLGLDF != null) ? FAGMGGJEEDO.IHAJDCLGLDF.Clone() : null);
		FLKBLCADFFD = FAGMGGJEEDO.FLKBLCADFFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (IHAJDCLGLDF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOAOKKHEJPD);
		}
		FLKBLCADFFD.WriteTo(ref PIDKCNDGKEF, FOEJJFPODAD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BINPFOCFNGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!object.Equals(MOAOKKHEJPD, FAGMGGJEEDO.MOAOKKHEJPD))
		{
			return false;
		}
		if (!ACCKFBHMHNN.Equals(FAGMGGJEEDO.ACCKFBHMHNN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (IHAJDCLGLDF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOAOKKHEJPD);
		}
		num += FLKBLCADFFD.CalculateSize(FOEJJFPODAD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BINPFOCFNGJ Clone()
	{
		return new BINPFOCFNGJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (IHAJDCLGLDF != null)
		{
			num ^= MOAOKKHEJPD.GetHashCode();
		}
		num ^= ACCKFBHMHNN.GetHashCode();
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (IHAJDCLGLDF == null)
				{
					MOAOKKHEJPD = new HOPJKOJOIEB();
				}
				NJLELAOLJLP.ReadMessage(MOAOKKHEJPD);
				break;
			case 26u:
				FLKBLCADFFD.AddEntriesFrom(ref NJLELAOLJLP, FOEJJFPODAD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BINPFOCFNGJ()
	{
	}
}
