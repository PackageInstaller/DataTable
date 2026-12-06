using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HHKBPAPLLIM : IMessage<HHKBPAPLLIM>, IMessage, IEquatable<HHKBPAPLLIM>, IDeepCloneable<HHKBPAPLLIM>, IBufferMessage
{
	private static readonly MessageParser<HHKBPAPLLIM> MMNJJHHIGGP = new MessageParser<HHKBPAPLLIM>(() => new HHKBPAPLLIM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int POBINJGNKPC = 1;

	private LOKDOPKGALF EFLEIHGJPCA;

	public const int IOLENHNCCIL = 5;

	private static readonly MapField<uint, int>.Codec LJOGHCPFGEM = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<uint, int> ADCKOLPLLDC = new MapField<uint, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HHKBPAPLLIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(56);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOKDOPKGALF FDGEILFLDCM
	{
		get
		{
			return EFLEIHGJPCA;
		}
		set
		{
			EFLEIHGJPCA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> AJIKLMICEKD => ADCKOLPLLDC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HHKBPAPLLIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FDGEILFLDCM, FAGMGGJEEDO.FDGEILFLDCM))
		{
			return false;
		}
		if (!AJIKLMICEKD.Equals(FAGMGGJEEDO.AJIKLMICEKD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHKBPAPLLIM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HHKBPAPLLIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EFLEIHGJPCA != null)
		{
			if (EFLEIHGJPCA == null)
			{
				FDGEILFLDCM = new LOKDOPKGALF();
			}
			FDGEILFLDCM.MergeFrom(FAGMGGJEEDO.FDGEILFLDCM);
		}
		ADCKOLPLLDC.Add(FAGMGGJEEDO.ADCKOLPLLDC);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHKBPAPLLIM Clone()
	{
		return new HHKBPAPLLIM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EFLEIHGJPCA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDGEILFLDCM);
		}
		num += ADCKOLPLLDC.CalculateSize(LJOGHCPFGEM);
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
		if (EFLEIHGJPCA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FDGEILFLDCM);
		}
		ADCKOLPLLDC.WriteTo(ref PIDKCNDGKEF, LJOGHCPFGEM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 10u:
				if (EFLEIHGJPCA == null)
				{
					FDGEILFLDCM = new LOKDOPKGALF();
				}
				NJLELAOLJLP.ReadMessage(FDGEILFLDCM);
				break;
			case 42u:
				ADCKOLPLLDC.AddEntriesFrom(ref NJLELAOLJLP, LJOGHCPFGEM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHKBPAPLLIM(HHKBPAPLLIM FAGMGGJEEDO)
		: this()
	{
		EFLEIHGJPCA = ((FAGMGGJEEDO.EFLEIHGJPCA != null) ? FAGMGGJEEDO.EFLEIHGJPCA.Clone() : null);
		ADCKOLPLLDC = FAGMGGJEEDO.ADCKOLPLLDC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EFLEIHGJPCA != null)
		{
			num ^= FDGEILFLDCM.GetHashCode();
		}
		num ^= AJIKLMICEKD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHKBPAPLLIM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
