using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JCEDKFMAOFI : FNJFJGIKAEC, IMessage<JCEDKFMAOFI>, IMessage, IEquatable<JCEDKFMAOFI>, IDeepCloneable<JCEDKFMAOFI>
{
	private static readonly MessageParser<JCEDKFMAOFI> MMNJJHHIGGP = new MessageParser<JCEDKFMAOFI>(() => new JCEDKFMAOFI());

	public const int FBHJFMPKFJI = 1;

	private uint LECGHCBBJJC;

	public const int MOKBLMDLIMA = 2;

	private string EFMNJEHIGBA = "";

	public const int GDIPELOGOFE = 3;

	private string IFDBCEMPKOF = "";

	[DebuggerNonUserCode]
	public static MessageParser<JCEDKFMAOFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeEventReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
		}
	}

	[DebuggerNonUserCode]
	public string PGDBLPKBJKN
	{
		get
		{
			return EFMNJEHIGBA;
		}
		set
		{
			EFMNJEHIGBA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANPGMJAIMJN
	{
		get
		{
			return IFDBCEMPKOF;
		}
		set
		{
			IFDBCEMPKOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint ONGNCEJOLOF => JJEIJPAPPME;

	public string GOKLNBJEHHO => PGDBLPKBJKN;

	public string HDNAHBCMGOL => ANPGMJAIMJN;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				JJEIJPAPPME = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				PGDBLPKBJKN = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				ANPGMJAIMJN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JJEIJPAPPME != 0)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			num ^= PGDBLPKBJKN.GetHashCode();
		}
		if (ANPGMJAIMJN.Length != 0)
		{
			num ^= ANPGMJAIMJN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JJEIJPAPPME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JJEIJPAPPME);
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PGDBLPKBJKN);
		}
		if (ANPGMJAIMJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(ANPGMJAIMJN);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCEDKFMAOFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JJEIJPAPPME != 0)
			{
				JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
			}
			if (FAGMGGJEEDO.PGDBLPKBJKN.Length != 0)
			{
				PGDBLPKBJKN = FAGMGGJEEDO.PGDBLPKBJKN;
			}
			if (FAGMGGJEEDO.ANPGMJAIMJN.Length != 0)
			{
				ANPGMJAIMJN = FAGMGGJEEDO.ANPGMJAIMJN;
			}
		}
	}

	[DebuggerNonUserCode]
	public JCEDKFMAOFI Clone()
	{
		return new JCEDKFMAOFI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JCEDKFMAOFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (PGDBLPKBJKN != FAGMGGJEEDO.PGDBLPKBJKN)
		{
			return false;
		}
		if (ANPGMJAIMJN != FAGMGGJEEDO.ANPGMJAIMJN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCEDKFMAOFI);
	}

	[DebuggerNonUserCode]
	public JCEDKFMAOFI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JJEIJPAPPME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJEIJPAPPME);
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PGDBLPKBJKN);
		}
		if (ANPGMJAIMJN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANPGMJAIMJN);
		}
		return num;
	}

	public override long GetID()
	{
		return JJEIJPAPPME;
	}

	[DebuggerNonUserCode]
	public JCEDKFMAOFI(JCEDKFMAOFI FAGMGGJEEDO)
		: this()
	{
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		EFMNJEHIGBA = FAGMGGJEEDO.EFMNJEHIGBA;
		IFDBCEMPKOF = FAGMGGJEEDO.IFDBCEMPKOF;
	}
}
