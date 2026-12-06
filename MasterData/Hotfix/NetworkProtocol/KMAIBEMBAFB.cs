using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KMAIBEMBAFB : IMessage<KMAIBEMBAFB>, IMessage, IEquatable<KMAIBEMBAFB>, IDeepCloneable<KMAIBEMBAFB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KMAIBEMBAFB> MMNJJHHIGGP = new MessageParser<KMAIBEMBAFB>(() => new KMAIBEMBAFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GPMKOKAJJAF = 1;

	private uint PMGEPHONLGK;

	public const int FBNJOFJKJPB = 2;

	private bool FBNEIOIHJAI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KMAIBEMBAFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HFNNJAGIJCD
	{
		get
		{
			return PMGEPHONLGK;
		}
		set
		{
			PMGEPHONLGK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LIGIJGDIBIE
	{
		get
		{
			return FBNEIOIHJAI;
		}
		set
		{
			FBNEIOIHJAI = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11077u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KMAIBEMBAFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFNNJAGIJCD != 0)
			{
				HFNNJAGIJCD = FAGMGGJEEDO.HFNNJAGIJCD;
			}
			if (FAGMGGJEEDO.LIGIJGDIBIE)
			{
				LIGIJGDIBIE = FAGMGGJEEDO.LIGIJGDIBIE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMAIBEMBAFB()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMAIBEMBAFB(KMAIBEMBAFB FAGMGGJEEDO)
		: this()
	{
		PMGEPHONLGK = FAGMGGJEEDO.PMGEPHONLGK;
		FBNEIOIHJAI = FAGMGGJEEDO.FBNEIOIHJAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFNNJAGIJCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFNNJAGIJCD);
		}
		if (LIGIJGDIBIE)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LIGIJGDIBIE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KMAIBEMBAFB Clone()
	{
		return new KMAIBEMBAFB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KMAIBEMBAFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFNNJAGIJCD != FAGMGGJEEDO.HFNNJAGIJCD)
		{
			return false;
		}
		if (LIGIJGDIBIE != FAGMGGJEEDO.LIGIJGDIBIE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFNNJAGIJCD != 0)
		{
			num ^= HFNNJAGIJCD.GetHashCode();
		}
		if (LIGIJGDIBIE)
		{
			num ^= LIGIJGDIBIE.GetHashCode();
		}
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
		return Equals(FAGMGGJEEDO as KMAIBEMBAFB);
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
			case 8u:
				HFNNJAGIJCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LIGIJGDIBIE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFNNJAGIJCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFNNJAGIJCD);
		}
		if (LIGIJGDIBIE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
