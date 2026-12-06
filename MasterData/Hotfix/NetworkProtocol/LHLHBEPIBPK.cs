using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LHLHBEPIBPK : IMessage<LHLHBEPIBPK>, IMessage, IEquatable<LHLHBEPIBPK>, IDeepCloneable<LHLHBEPIBPK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LHLHBEPIBPK> MMNJJHHIGGP = new MessageParser<LHLHBEPIBPK>(() => new LHLHBEPIBPK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AIBIMMIBMBL = 1;

	private uint EJNLPCNHJPF;

	public const int DCCLCAJAPAI = 2;

	private uint ECFGALPLHOL;

	public const int PPAAFPIGNHI = 3;

	private uint CMJGIAICPJE;

	public const int PALKDLLCNKP = 4;

	private bool ELCINFPHFLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LHLHBEPIBPK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(93);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOKPIBODPIN
	{
		get
		{
			return EJNLPCNHJPF;
		}
		set
		{
			EJNLPCNHJPF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CIJHLNPCKFE
	{
		get
		{
			return ECFGALPLHOL;
		}
		set
		{
			ECFGALPLHOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BPKJGBCKEMK
	{
		get
		{
			return CMJGIAICPJE;
		}
		set
		{
			CMJGIAICPJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PLKEIJCDHDJ
	{
		get
		{
			return ELCINFPHFLA;
		}
		set
		{
			ELCINFPHFLA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOKPIBODPIN != 0)
		{
			num ^= BOKPIBODPIN.GetHashCode();
		}
		if (CIJHLNPCKFE != 0)
		{
			num ^= CIJHLNPCKFE.GetHashCode();
		}
		if (BPKJGBCKEMK != 0)
		{
			num ^= BPKJGBCKEMK.GetHashCode();
		}
		if (PLKEIJCDHDJ)
		{
			num ^= PLKEIJCDHDJ.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHLHBEPIBPK(LHLHBEPIBPK FAGMGGJEEDO)
		: this()
	{
		EJNLPCNHJPF = FAGMGGJEEDO.EJNLPCNHJPF;
		ECFGALPLHOL = FAGMGGJEEDO.ECFGALPLHOL;
		CMJGIAICPJE = FAGMGGJEEDO.CMJGIAICPJE;
		ELCINFPHFLA = FAGMGGJEEDO.ELCINFPHFLA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHLHBEPIBPK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LHLHBEPIBPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOKPIBODPIN != FAGMGGJEEDO.BOKPIBODPIN)
		{
			return false;
		}
		if (CIJHLNPCKFE != FAGMGGJEEDO.CIJHLNPCKFE)
		{
			return false;
		}
		if (BPKJGBCKEMK != FAGMGGJEEDO.BPKJGBCKEMK)
		{
			return false;
		}
		if (PLKEIJCDHDJ != FAGMGGJEEDO.PLKEIJCDHDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LHLHBEPIBPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOKPIBODPIN != 0)
			{
				BOKPIBODPIN = FAGMGGJEEDO.BOKPIBODPIN;
			}
			if (FAGMGGJEEDO.CIJHLNPCKFE != 0)
			{
				CIJHLNPCKFE = FAGMGGJEEDO.CIJHLNPCKFE;
			}
			if (FAGMGGJEEDO.BPKJGBCKEMK != 0)
			{
				BPKJGBCKEMK = FAGMGGJEEDO.BPKJGBCKEMK;
			}
			if (FAGMGGJEEDO.PLKEIJCDHDJ)
			{
				PLKEIJCDHDJ = FAGMGGJEEDO.PLKEIJCDHDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHLHBEPIBPK Clone()
	{
		return new LHLHBEPIBPK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOKPIBODPIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOKPIBODPIN);
		}
		if (CIJHLNPCKFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CIJHLNPCKFE);
		}
		if (BPKJGBCKEMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BPKJGBCKEMK);
		}
		if (PLKEIJCDHDJ)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(PLKEIJCDHDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				BOKPIBODPIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CIJHLNPCKFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BPKJGBCKEMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PLKEIJCDHDJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29108u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BOKPIBODPIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOKPIBODPIN);
		}
		if (CIJHLNPCKFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIJHLNPCKFE);
		}
		if (BPKJGBCKEMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPKJGBCKEMK);
		}
		if (PLKEIJCDHDJ)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHLHBEPIBPK);
	}
}
