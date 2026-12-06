using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DOMBIOPCGLK : IMessage<DOMBIOPCGLK>, IMessage, IEquatable<DOMBIOPCGLK>, IDeepCloneable<DOMBIOPCGLK>
{
	private static readonly MessageParser<DOMBIOPCGLK> MMNJJHHIGGP = new MessageParser<DOMBIOPCGLK>(() => new DOMBIOPCGLK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PBGBDGJCIMF = 1;

	private uint GDIBHOOFOKE;

	public const int FGFEOLPOEKA = 2;

	private uint BDIFCOGBKMD;

	[DebuggerNonUserCode]
	public static MessageParser<DOMBIOPCGLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OAIIPANMBDP.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JJIKIEJOOLE
	{
		get
		{
			return GDIBHOOFOKE;
		}
		set
		{
			GDIBHOOFOKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LFBGOBBCKDE
	{
		get
		{
			return BDIFCOGBKMD;
		}
		set
		{
			BDIFCOGBKMD = value;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JJIKIEJOOLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJIKIEJOOLE);
		}
		if (LFBGOBBCKDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFBGOBBCKDE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DOMBIOPCGLK(DOMBIOPCGLK FAGMGGJEEDO)
		: this()
	{
		GDIBHOOFOKE = FAGMGGJEEDO.GDIBHOOFOKE;
		BDIFCOGBKMD = FAGMGGJEEDO.BDIFCOGBKMD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public DOMBIOPCGLK Clone()
	{
		return new DOMBIOPCGLK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JJIKIEJOOLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JJIKIEJOOLE);
		}
		if (LFBGOBBCKDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LFBGOBBCKDE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JJIKIEJOOLE != 0)
		{
			num ^= JJIKIEJOOLE.GetHashCode();
		}
		if (LFBGOBBCKDE != 0)
		{
			num ^= LFBGOBBCKDE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DOMBIOPCGLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JJIKIEJOOLE != 0)
			{
				JJIKIEJOOLE = FAGMGGJEEDO.JJIKIEJOOLE;
			}
			if (FAGMGGJEEDO.LFBGOBBCKDE != 0)
			{
				LFBGOBBCKDE = FAGMGGJEEDO.LFBGOBBCKDE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	public DOMBIOPCGLK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOMBIOPCGLK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DOMBIOPCGLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JJIKIEJOOLE != FAGMGGJEEDO.JJIKIEJOOLE)
		{
			return false;
		}
		if (LFBGOBBCKDE != FAGMGGJEEDO.LFBGOBBCKDE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
				break;
			case 8u:
				JJIKIEJOOLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LFBGOBBCKDE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
