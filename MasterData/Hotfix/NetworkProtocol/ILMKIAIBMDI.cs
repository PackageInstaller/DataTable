using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ILMKIAIBMDI : IMessage<ILMKIAIBMDI>, IMessage, IEquatable<ILMKIAIBMDI>, IDeepCloneable<ILMKIAIBMDI>, IBufferMessage
{
	private static readonly MessageParser<ILMKIAIBMDI> MMNJJHHIGGP = new MessageParser<ILMKIAIBMDI>(() => new ILMKIAIBMDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECCJIIHNPDN = 1;

	private ENAIMFJPCBI IAEGPBOHFDH;

	public const int JGAHKHCNEDE = 2;

	private static readonly MapField<uint, JGEGFEPOJHO>.Codec KEGPCEPFPIG = new MapField<uint, JGEGFEPOJHO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGEGFEPOJHO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, JGEGFEPOJHO> FELOFLBDIFD = new MapField<uint, JGEGFEPOJHO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ILMKIAIBMDI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENAIMFJPCBI NHIDLFNPGIC
	{
		get
		{
			return IAEGPBOHFDH;
		}
		set
		{
			IAEGPBOHFDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JGEGFEPOJHO> KEMHFDEBDOK => FELOFLBDIFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IAEGPBOHFDH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHIDLFNPGIC);
		}
		num += FELOFLBDIFD.CalculateSize(KEGPCEPFPIG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (IAEGPBOHFDH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NHIDLFNPGIC);
		}
		FELOFLBDIFD.WriteTo(ref PIDKCNDGKEF, KEGPCEPFPIG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILMKIAIBMDI(ILMKIAIBMDI FAGMGGJEEDO)
		: this()
	{
		IAEGPBOHFDH = ((FAGMGGJEEDO.IAEGPBOHFDH != null) ? FAGMGGJEEDO.IAEGPBOHFDH.Clone() : null);
		FELOFLBDIFD = FAGMGGJEEDO.FELOFLBDIFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILMKIAIBMDI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ILMKIAIBMDI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IAEGPBOHFDH != null)
		{
			num ^= NHIDLFNPGIC.GetHashCode();
		}
		num ^= KEMHFDEBDOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ILMKIAIBMDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NHIDLFNPGIC, FAGMGGJEEDO.NHIDLFNPGIC))
		{
			return false;
		}
		if (!KEMHFDEBDOK.Equals(FAGMGGJEEDO.KEMHFDEBDOK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ILMKIAIBMDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IAEGPBOHFDH != null)
		{
			if (IAEGPBOHFDH == null)
			{
				NHIDLFNPGIC = new ENAIMFJPCBI();
			}
			NHIDLFNPGIC.MergeFrom(FAGMGGJEEDO.NHIDLFNPGIC);
		}
		FELOFLBDIFD.Add(FAGMGGJEEDO.FELOFLBDIFD);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILMKIAIBMDI Clone()
	{
		return new ILMKIAIBMDI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				if (IAEGPBOHFDH == null)
				{
					NHIDLFNPGIC = new ENAIMFJPCBI();
				}
				NJLELAOLJLP.ReadMessage(NHIDLFNPGIC);
				break;
			case 18u:
				FELOFLBDIFD.AddEntriesFrom(ref NJLELAOLJLP, KEGPCEPFPIG);
				break;
			}
		}
	}
}
