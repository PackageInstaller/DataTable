using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OMFMKIGKCLH : FNJFJGIKAEC, IMessage<OMFMKIGKCLH>, IMessage, IEquatable<OMFMKIGKCLH>, IDeepCloneable<OMFMKIGKCLH>
{
	private static readonly MessageParser<OMFMKIGKCLH> MMNJJHHIGGP = new MessageParser<OMFMKIGKCLH>(() => new OMFMKIGKCLH());

	public const int IGIINMDKEDA = 1;

	private uint MEOMBKGJJIJ;

	[DebuggerNonUserCode]
	public static MessageParser<OMFMKIGKCLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProgramGlobalConfigLobbyCookReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LFEEBGHPNIM
	{
		get
		{
			return MEOMBKGJJIJ;
		}
		set
		{
			MEOMBKGJJIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public OMFMKIGKCLH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMFMKIGKCLH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LFEEBGHPNIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LFEEBGHPNIM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LFEEBGHPNIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFEEBGHPNIM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LFEEBGHPNIM != 0)
		{
			num ^= LFEEBGHPNIM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OMFMKIGKCLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LFEEBGHPNIM != FAGMGGJEEDO.LFEEBGHPNIM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OMFMKIGKCLH Clone()
	{
		return new OMFMKIGKCLH(this);
	}

	[DebuggerNonUserCode]
	public OMFMKIGKCLH(OMFMKIGKCLH FAGMGGJEEDO)
		: this()
	{
		MEOMBKGJJIJ = FAGMGGJEEDO.MEOMBKGJJIJ;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMFMKIGKCLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null && FAGMGGJEEDO.LFEEBGHPNIM != 0)
		{
			LFEEBGHPNIM = FAGMGGJEEDO.LFEEBGHPNIM;
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LFEEBGHPNIM = NJLELAOLJLP.ReadUInt32();
			}
		}
	}

	public override long GetID()
	{
		return 0L;
	}
}
