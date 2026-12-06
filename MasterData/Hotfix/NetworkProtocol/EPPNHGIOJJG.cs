using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EPPNHGIOJJG : IMessage<EPPNHGIOJJG>, IMessage, IEquatable<EPPNHGIOJJG>, IDeepCloneable<EPPNHGIOJJG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EPPNHGIOJJG> MMNJJHHIGGP = new MessageParser<EPPNHGIOJJG>(() => new EPPNHGIOJJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFCLPAGHADN = 4;

	private static readonly MapField<ulong, DHJNJLCNCHG>.Codec PCBKCFBKDDC = new MapField<ulong, DHJNJLCNCHG>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DHJNJLCNCHG.IDHIIDONIOL), 34u);

	private readonly MapField<ulong, DHJNJLCNCHG> CDMAHKGMPEO = new MapField<ulong, DHJNJLCNCHG>();

	public const int ACNMIPFPIHA = 2;

	private static readonly MapField<ulong, string>.Codec FCILFJEHAGE = new MapField<ulong, string>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForString(18u, ""), 18u);

	private readonly MapField<ulong, string> OMFIMKMFAFL = new MapField<ulong, string>();

	public const int KCIFJCBKPGF = 3;

	private static readonly MapField<ulong, bool>.Codec MHAOPPBELEI = new MapField<ulong, bool>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<ulong, bool> HECFLEMNCNC = new MapField<ulong, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EPPNHGIOJJG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, DHJNJLCNCHG> GMIPJNKIHKE => CDMAHKGMPEO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, string> ANHJMBINIJB => OMFIMKMFAFL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, bool> MMPAFOKEPGG => HECFLEMNCNC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPPNHGIOJJG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EPPNHGIOJJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GMIPJNKIHKE.Equals(FAGMGGJEEDO.GMIPJNKIHKE))
		{
			return false;
		}
		if (!ANHJMBINIJB.Equals(FAGMGGJEEDO.ANHJMBINIJB))
		{
			return false;
		}
		if (!MMPAFOKEPGG.Equals(FAGMGGJEEDO.MMPAFOKEPGG))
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
	public EPPNHGIOJJG Clone()
	{
		return new EPPNHGIOJJG(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10626u;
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
			case 18u:
				OMFIMKMFAFL.AddEntriesFrom(ref NJLELAOLJLP, FCILFJEHAGE);
				break;
			case 26u:
				HECFLEMNCNC.AddEntriesFrom(ref NJLELAOLJLP, MHAOPPBELEI);
				break;
			case 34u:
				CDMAHKGMPEO.AddEntriesFrom(ref NJLELAOLJLP, PCBKCFBKDDC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPPNHGIOJJG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPPNHGIOJJG(EPPNHGIOJJG FAGMGGJEEDO)
		: this()
	{
		CDMAHKGMPEO = FAGMGGJEEDO.CDMAHKGMPEO.Clone();
		OMFIMKMFAFL = FAGMGGJEEDO.OMFIMKMFAFL.Clone();
		HECFLEMNCNC = FAGMGGJEEDO.HECFLEMNCNC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OMFIMKMFAFL.WriteTo(ref PIDKCNDGKEF, FCILFJEHAGE);
		HECFLEMNCNC.WriteTo(ref PIDKCNDGKEF, MHAOPPBELEI);
		CDMAHKGMPEO.WriteTo(ref PIDKCNDGKEF, PCBKCFBKDDC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CDMAHKGMPEO.CalculateSize(PCBKCFBKDDC);
		num += OMFIMKMFAFL.CalculateSize(FCILFJEHAGE);
		num += HECFLEMNCNC.CalculateSize(MHAOPPBELEI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GMIPJNKIHKE.GetHashCode();
		num ^= ANHJMBINIJB.GetHashCode();
		num ^= MMPAFOKEPGG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EPPNHGIOJJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CDMAHKGMPEO.Add(FAGMGGJEEDO.CDMAHKGMPEO);
			OMFIMKMFAFL.Add(FAGMGGJEEDO.OMFIMKMFAFL);
			HECFLEMNCNC.Add(FAGMGGJEEDO.HECFLEMNCNC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
