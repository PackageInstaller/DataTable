using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JEFIGOPPJIB : IMessage<JEFIGOPPJIB>, IMessage, IEquatable<JEFIGOPPJIB>, IDeepCloneable<JEFIGOPPJIB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JEFIGOPPJIB> MMNJJHHIGGP = new MessageParser<JEFIGOPPJIB>(() => new JEFIGOPPJIB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMKOCDCFEAF = 1;

	private static readonly MapField<uint, GBFJCKGNEJP>.Codec HLGIMPLBLLJ = new MapField<uint, GBFJCKGNEJP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GBFJCKGNEJP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GBFJCKGNEJP> FLIDAMHDFAF = new MapField<uint, GBFJCKGNEJP>();

	public const int GMAELIHKAMJ = 2;

	private ADOINNKAGBJ HFGBPDPCNDP;

	public const int MLDCBNECGDK = 3;

	private uint ACEAMPPJCOG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JEFIGOPPJIB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(177);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GBFJCKGNEJP> JFPOJBGBCDM => FLIDAMHDFAF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEFIGOPPJIB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JEFIGOPPJIB(JEFIGOPPJIB FAGMGGJEEDO)
		: this()
	{
		FLIDAMHDFAF = FAGMGGJEEDO.FLIDAMHDFAF.Clone();
		HFGBPDPCNDP = ((FAGMGGJEEDO.HFGBPDPCNDP != null) ? FAGMGGJEEDO.HFGBPDPCNDP.Clone() : null);
		ACEAMPPJCOG = FAGMGGJEEDO.ACEAMPPJCOG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 18u:
				if (HFGBPDPCNDP == null)
				{
					DGDCMHNACAL = new ADOINNKAGBJ();
				}
				NJLELAOLJLP.ReadMessage(DGDCMHNACAL);
				break;
			case 24u:
				JKPNMLBFEJG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JEFIGOPPJIB FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JEFIGOPPJIB()
	{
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FLIDAMHDFAF.WriteTo(ref PIDKCNDGKEF, HLGIMPLBLLJ);
		if (HFGBPDPCNDP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DGDCMHNACAL);
		}
		if (JKPNMLBFEJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JKPNMLBFEJG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29306u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JEFIGOPPJIB FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JEFIGOPPJIB Clone()
	{
		return new JEFIGOPPJIB(this);
	}
}
