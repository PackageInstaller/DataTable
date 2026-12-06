using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MEOIBHCDKOH : FNJFJGIKAEC, IMessage<MEOIBHCDKOH>, IMessage, IEquatable<MEOIBHCDKOH>, IDeepCloneable<MEOIBHCDKOH>
{
	private static readonly MessageParser<MEOIBHCDKOH> MMNJJHHIGGP = new MessageParser<MEOIBHCDKOH>(() => new MEOIBHCDKOH());

	public const int OJHLCIJBAKP = 1;

	private uint ADEEBBNAEJE;

	public const int NNMLIOFLFJP = 2;

	private uint LFKCBPHLJPC;

	[DebuggerNonUserCode]
	public static MessageParser<MEOIBHCDKOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ArticleTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KJDGFOJPJCL
	{
		get
		{
			return ADEEBBNAEJE;
		}
		set
		{
			ADEEBBNAEJE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EBBMKNMKILA
	{
		get
		{
			return LFKCBPHLJPC;
		}
		set
		{
			LFKCBPHLJPC = value;
		}
	}

	public uint OAECAMNLCID => KJDGFOJPJCL;

	public uint GPDDACIFEMK => EBBMKNMKILA;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJDGFOJPJCL != 0)
		{
			num ^= KJDGFOJPJCL.GetHashCode();
		}
		if (EBBMKNMKILA != 0)
		{
			num ^= EBBMKNMKILA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJDGFOJPJCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJDGFOJPJCL);
		}
		if (EBBMKNMKILA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBBMKNMKILA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MEOIBHCDKOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJDGFOJPJCL != FAGMGGJEEDO.KJDGFOJPJCL)
		{
			return false;
		}
		if (EBBMKNMKILA != FAGMGGJEEDO.EBBMKNMKILA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEOIBHCDKOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KJDGFOJPJCL != 0)
			{
				KJDGFOJPJCL = FAGMGGJEEDO.KJDGFOJPJCL;
			}
			if (FAGMGGJEEDO.EBBMKNMKILA != 0)
			{
				EBBMKNMKILA = FAGMGGJEEDO.EBBMKNMKILA;
			}
		}
	}

	[DebuggerNonUserCode]
	public MEOIBHCDKOH(MEOIBHCDKOH FAGMGGJEEDO)
		: this()
	{
		ADEEBBNAEJE = FAGMGGJEEDO.ADEEBBNAEJE;
		LFKCBPHLJPC = FAGMGGJEEDO.LFKCBPHLJPC;
	}

	[DebuggerNonUserCode]
	public MEOIBHCDKOH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEOIBHCDKOH);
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
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				KJDGFOJPJCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EBBMKNMKILA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KJDGFOJPJCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJDGFOJPJCL);
		}
		if (EBBMKNMKILA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EBBMKNMKILA);
		}
	}

	public override long GetID()
	{
		return KJDGFOJPJCL;
	}

	[DebuggerNonUserCode]
	public MEOIBHCDKOH Clone()
	{
		return new MEOIBHCDKOH(this);
	}
}
