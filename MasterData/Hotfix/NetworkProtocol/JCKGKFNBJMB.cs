using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JCKGKFNBJMB : IMessage<JCKGKFNBJMB>, IMessage, IEquatable<JCKGKFNBJMB>, IDeepCloneable<JCKGKFNBJMB>, IBufferMessage
{
	private static readonly MessageParser<JCKGKFNBJMB> MMNJJHHIGGP = new MessageParser<JCKGKFNBJMB>(() => new JCKGKFNBJMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMKOCDCFEAF = 1;

	private static readonly MapField<uint, GBFJCKGNEJP>.Codec HLGIMPLBLLJ = new MapField<uint, GBFJCKGNEJP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GBFJCKGNEJP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GBFJCKGNEJP> FLIDAMHDFAF = new MapField<uint, GBFJCKGNEJP>();

	public const int GMAELIHKAMJ = 4;

	private ADOINNKAGBJ HFGBPDPCNDP;

	public const int MLDCBNECGDK = 5;

	private uint ACEAMPPJCOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JCKGKFNBJMB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GBFJCKGNEJP> JFPOJBGBCDM => FLIDAMHDFAF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADOINNKAGBJ DGDCMHNACAL
	{
		get
		{
			return HFGBPDPCNDP;
		}
		set
		{
			HFGBPDPCNDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JKPNMLBFEJG
	{
		get
		{
			return ACEAMPPJCOG;
		}
		set
		{
			ACEAMPPJCOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FLIDAMHDFAF.CalculateSize(HLGIMPLBLLJ);
		if (HFGBPDPCNDP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGDCMHNACAL);
		}
		if (JKPNMLBFEJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKPNMLBFEJG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JCKGKFNBJMB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JCKGKFNBJMB Clone()
	{
		return new JCKGKFNBJMB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FLIDAMHDFAF.WriteTo(ref PIDKCNDGKEF, HLGIMPLBLLJ);
		if (HFGBPDPCNDP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DGDCMHNACAL);
		}
		if (JKPNMLBFEJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JKPNMLBFEJG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCKGKFNBJMB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JCKGKFNBJMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		FLIDAMHDFAF.Add(FAGMGGJEEDO.FLIDAMHDFAF);
		if (FAGMGGJEEDO.HFGBPDPCNDP != null)
		{
			if (HFGBPDPCNDP == null)
			{
				DGDCMHNACAL = new ADOINNKAGBJ();
			}
			DGDCMHNACAL.MergeFrom(FAGMGGJEEDO.DGDCMHNACAL);
		}
		if (FAGMGGJEEDO.JKPNMLBFEJG != 0)
		{
			JKPNMLBFEJG = FAGMGGJEEDO.JKPNMLBFEJG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JFPOJBGBCDM.GetHashCode();
		if (HFGBPDPCNDP != null)
		{
			num ^= DGDCMHNACAL.GetHashCode();
		}
		if (JKPNMLBFEJG != 0)
		{
			num ^= JKPNMLBFEJG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JCKGKFNBJMB(JCKGKFNBJMB FAGMGGJEEDO)
		: this()
	{
		FLIDAMHDFAF = FAGMGGJEEDO.FLIDAMHDFAF.Clone();
		HFGBPDPCNDP = ((FAGMGGJEEDO.HFGBPDPCNDP != null) ? FAGMGGJEEDO.HFGBPDPCNDP.Clone() : null);
		ACEAMPPJCOG = FAGMGGJEEDO.ACEAMPPJCOG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JCKGKFNBJMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JFPOJBGBCDM.Equals(FAGMGGJEEDO.JFPOJBGBCDM))
		{
			return false;
		}
		if (!object.Equals(DGDCMHNACAL, FAGMGGJEEDO.DGDCMHNACAL))
		{
			return false;
		}
		if (JKPNMLBFEJG != FAGMGGJEEDO.JKPNMLBFEJG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				FLIDAMHDFAF.AddEntriesFrom(ref NJLELAOLJLP, HLGIMPLBLLJ);
				break;
			case 34u:
				if (HFGBPDPCNDP == null)
				{
					DGDCMHNACAL = new ADOINNKAGBJ();
				}
				NJLELAOLJLP.ReadMessage(DGDCMHNACAL);
				break;
			case 40u:
				JKPNMLBFEJG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
