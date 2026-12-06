using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OIMOFEIOHOD : IMessage<OIMOFEIOHOD>, IMessage, IEquatable<OIMOFEIOHOD>, IDeepCloneable<OIMOFEIOHOD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OIMOFEIOHOD> MMNJJHHIGGP = new MessageParser<OIMOFEIOHOD>(() => new OIMOFEIOHOD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DNGFLOKMLED = 1;

	private static readonly FieldCodec<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> CAFADIKIAIE = FieldCodec.ForMessage(10u, HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO.IDHIIDONIOL);

	private readonly RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> ENLFDGAGGGD = new RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();

	public const int LOPHDPGKELC = 2;

	private AFMCFBKAKGL NEOAFFKAGNG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OIMOFEIOHOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(134);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> GOCDFGIIOJO => ENLFDGAGGGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFMCFBKAKGL GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIMOFEIOHOD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OIMOFEIOHOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		ENLFDGAGGGD.Add(FAGMGGJEEDO.ENLFDGAGGGD);
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new AFMCFBKAKGL();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 24009u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIMOFEIOHOD Clone()
	{
		return new OIMOFEIOHOD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ENLFDGAGGGD.WriteTo(ref PIDKCNDGKEF, CAFADIKIAIE);
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OIMOFEIOHOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ENLFDGAGGGD.Equals(FAGMGGJEEDO.ENLFDGAGGGD))
		{
			return false;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIMOFEIOHOD);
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
				ENLFDGAGGGD.AddEntriesFrom(ref NJLELAOLJLP, CAFADIKIAIE);
				break;
			case 18u:
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new AFMCFBKAKGL();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ENLFDGAGGGD.CalculateSize(CAFADIKIAIE);
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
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
		num ^= ENLFDGAGGGD.GetHashCode();
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIMOFEIOHOD(OIMOFEIOHOD FAGMGGJEEDO)
		: this()
	{
		ENLFDGAGGGD = FAGMGGJEEDO.ENLFDGAGGGD.Clone();
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
