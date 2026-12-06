using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GHFIOCCBCEH : IMessage<GHFIOCCBCEH>, IMessage, IEquatable<GHFIOCCBCEH>, IDeepCloneable<GHFIOCCBCEH>, IBufferMessage
{
	private static readonly MessageParser<GHFIOCCBCEH> MMNJJHHIGGP = new MessageParser<GHFIOCCBCEH>(() => new GHFIOCCBCEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FNODPMBBJFL = 1;

	private static readonly MapField<uint, LAOLMCOJMMM>.Codec NPABFELEANE = new MapField<uint, LAOLMCOJMMM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LAOLMCOJMMM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, LAOLMCOJMMM> CJIANMPGLNO = new MapField<uint, LAOLMCOJMMM>();

	public const int NJMOIMHBOKC = 2;

	private static readonly MapField<uint, bool>.Codec JJKOOHDPKHF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> CAONJFFNLKD = new MapField<uint, bool>();

	public const int PHCONNFGAHF = 3;

	private static readonly MapField<uint, GHLGNOAFGLO>.Codec MNIFNMBCPAG = new MapField<uint, GHLGNOAFGLO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GHLGNOAFGLO.IDHIIDONIOL), 26u);

	private readonly MapField<uint, GHLGNOAFGLO> EDNIAMHOEGP = new MapField<uint, GHLGNOAFGLO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHFIOCCBCEH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LAOLMCOJMMM> KKCNHFMMJPK => CJIANMPGLNO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> AKHBIMCEKHI => CAONJFFNLKD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GHLGNOAFGLO> JPCAKPMBIJH => EDNIAMHOEGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHFIOCCBCEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KKCNHFMMJPK.Equals(FAGMGGJEEDO.KKCNHFMMJPK))
		{
			return false;
		}
		if (!AKHBIMCEKHI.Equals(FAGMGGJEEDO.AKHBIMCEKHI))
		{
			return false;
		}
		if (!JPCAKPMBIJH.Equals(FAGMGGJEEDO.JPCAKPMBIJH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				CJIANMPGLNO.AddEntriesFrom(ref NJLELAOLJLP, NPABFELEANE);
				break;
			case 18u:
				CAONJFFNLKD.AddEntriesFrom(ref NJLELAOLJLP, JJKOOHDPKHF);
				break;
			case 26u:
				EDNIAMHOEGP.AddEntriesFrom(ref NJLELAOLJLP, MNIFNMBCPAG);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CJIANMPGLNO.CalculateSize(NPABFELEANE);
		num += CAONJFFNLKD.CalculateSize(JJKOOHDPKHF);
		num += EDNIAMHOEGP.CalculateSize(MNIFNMBCPAG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHFIOCCBCEH Clone()
	{
		return new GHFIOCCBCEH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJIANMPGLNO.WriteTo(ref PIDKCNDGKEF, NPABFELEANE);
		CAONJFFNLKD.WriteTo(ref PIDKCNDGKEF, JJKOOHDPKHF);
		EDNIAMHOEGP.WriteTo(ref PIDKCNDGKEF, MNIFNMBCPAG);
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
	public GHFIOCCBCEH(GHFIOCCBCEH FAGMGGJEEDO)
		: this()
	{
		CJIANMPGLNO = FAGMGGJEEDO.CJIANMPGLNO.Clone();
		CAONJFFNLKD = FAGMGGJEEDO.CAONJFFNLKD.Clone();
		EDNIAMHOEGP = FAGMGGJEEDO.EDNIAMHOEGP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHFIOCCBCEH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHFIOCCBCEH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KKCNHFMMJPK.GetHashCode();
		num ^= AKHBIMCEKHI.GetHashCode();
		num ^= JPCAKPMBIJH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GHFIOCCBCEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJIANMPGLNO.Add(FAGMGGJEEDO.CJIANMPGLNO);
			CAONJFFNLKD.Add(FAGMGGJEEDO.CAONJFFNLKD);
			EDNIAMHOEGP.Add(FAGMGGJEEDO.EDNIAMHOEGP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
