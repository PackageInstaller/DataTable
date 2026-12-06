using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HLGFAGJPJIK : IMessage<HLGFAGJPJIK>, IMessage, IEquatable<HLGFAGJPJIK>, IDeepCloneable<HLGFAGJPJIK>, IBufferMessage
{
	public bool AELECOOOOHC;

	private static readonly MessageParser<HLGFAGJPJIK> MMNJJHHIGGP = new MessageParser<HLGFAGJPJIK>(() => new HLGFAGJPJIK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ICKKNJBBOPO = 1;

	private BMELDMHLCHM PCPOIHNNPBE;

	public const int DLBKJPPCCOB = 2;

	private ByteString LOMMLHFDEBO = ByteString.Empty;

	public const int GCEPLHBFGMK = 3;

	private bool PKDMFODIKIL;

	public const int LHEKHPMHFNG = 4;

	private static readonly FieldCodec<int> BPNBAGDHGMC = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AELGOCGNNIO = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HLGFAGJPJIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMELDMHLCHM PLICGIHDNMN
	{
		get
		{
			return PCPOIHNNPBE;
		}
		set
		{
			PCPOIHNNPBE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString MDOEPDEILIN
	{
		get
		{
			return LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HMECJHCLMBE
	{
		get
		{
			return PKDMFODIKIL;
		}
		set
		{
			PKDMFODIKIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> LIMEKOHNHMG => AELGOCGNNIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PCPOIHNNPBE != null)
		{
			num ^= PLICGIHDNMN.GetHashCode();
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num ^= MDOEPDEILIN.GetHashCode();
		}
		if (HMECJHCLMBE)
		{
			num ^= HMECJHCLMBE.GetHashCode();
		}
		num ^= AELGOCGNNIO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLGFAGJPJIK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PCPOIHNNPBE != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PLICGIHDNMN);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteBytes(MDOEPDEILIN);
		}
		if (HMECJHCLMBE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(HMECJHCLMBE);
		}
		AELGOCGNNIO.WriteTo(ref PIDKCNDGKEF, BPNBAGDHGMC);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HLGFAGJPJIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PCPOIHNNPBE != null)
		{
			if (PCPOIHNNPBE == null)
			{
				PLICGIHDNMN = new BMELDMHLCHM();
			}
			PLICGIHDNMN.MergeFrom(FAGMGGJEEDO.PLICGIHDNMN);
		}
		if (FAGMGGJEEDO.MDOEPDEILIN.Length != 0)
		{
			MDOEPDEILIN = FAGMGGJEEDO.MDOEPDEILIN;
		}
		if (FAGMGGJEEDO.HMECJHCLMBE)
		{
			HMECJHCLMBE = FAGMGGJEEDO.HMECJHCLMBE;
		}
		AELGOCGNNIO.Add(FAGMGGJEEDO.AELGOCGNNIO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HLGFAGJPJIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PLICGIHDNMN, FAGMGGJEEDO.PLICGIHDNMN))
		{
			return false;
		}
		if (MDOEPDEILIN != FAGMGGJEEDO.MDOEPDEILIN)
		{
			return false;
		}
		if (HMECJHCLMBE != FAGMGGJEEDO.HMECJHCLMBE)
		{
			return false;
		}
		if (!AELGOCGNNIO.Equals(FAGMGGJEEDO.AELGOCGNNIO))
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
		if (PCPOIHNNPBE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PLICGIHDNMN);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(MDOEPDEILIN);
		}
		if (HMECJHCLMBE)
		{
			num += 2;
		}
		num += AELGOCGNNIO.CalculateSize(BPNBAGDHGMC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HLGFAGJPJIK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HLGFAGJPJIK(HLGFAGJPJIK FAGMGGJEEDO)
		: this()
	{
		PCPOIHNNPBE = ((FAGMGGJEEDO.PCPOIHNNPBE != null) ? FAGMGGJEEDO.PCPOIHNNPBE.Clone() : null);
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO;
		PKDMFODIKIL = FAGMGGJEEDO.PKDMFODIKIL;
		AELGOCGNNIO = FAGMGGJEEDO.AELGOCGNNIO.Clone();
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
			case 10u:
				if (PCPOIHNNPBE == null)
				{
					PLICGIHDNMN = new BMELDMHLCHM();
				}
				NJLELAOLJLP.ReadMessage(PLICGIHDNMN);
				break;
			case 18u:
				MDOEPDEILIN = NJLELAOLJLP.ReadBytes();
				break;
			case 24u:
				HMECJHCLMBE = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
			case 34u:
				AELGOCGNNIO.AddEntriesFrom(ref NJLELAOLJLP, BPNBAGDHGMC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HLGFAGJPJIK Clone()
	{
		return new HLGFAGJPJIK(this);
	}
}
