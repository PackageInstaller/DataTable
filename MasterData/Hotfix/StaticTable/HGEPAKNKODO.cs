using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HGEPAKNKODO : FNJFJGIKAEC, IMessage<HGEPAKNKODO>, IMessage, IEquatable<HGEPAKNKODO>, IDeepCloneable<HGEPAKNKODO>
{
	private static readonly MessageParser<HGEPAKNKODO> MMNJJHHIGGP = new MessageParser<HGEPAKNKODO>(() => new HGEPAKNKODO());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int MLIJALMOODK = 2;

	private static readonly FieldCodec<uint> LGHHLNCPAGN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OOPFIGDPJFP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HGEPAKNKODO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BHKLIAFGFBL => OOPFIGDPJFP;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HGEPAKNKODO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!OOPFIGDPJFP.Equals(FAGMGGJEEDO.OOPFIGDPJFP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGEPAKNKODO);
	}

	[DebuggerNonUserCode]
	public HGEPAKNKODO(HGEPAKNKODO FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OOPFIGDPJFP = FAGMGGJEEDO.OOPFIGDPJFP.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGEPAKNKODO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			OOPFIGDPJFP.Add(FAGMGGJEEDO.OOPFIGDPJFP);
		}
	}

	[DebuggerNonUserCode]
	public HGEPAKNKODO()
	{
	}

	[DebuggerNonUserCode]
	public HGEPAKNKODO Clone()
	{
		return new HGEPAKNKODO(this);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OOPFIGDPJFP.AddEntriesFrom(NJLELAOLJLP, LGHHLNCPAGN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		return num + OOPFIGDPJFP.CalculateSize(LGHHLNCPAGN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		OOPFIGDPJFP.WriteTo(PIDKCNDGKEF, LGHHLNCPAGN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num ^ OOPFIGDPJFP.GetHashCode();
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}
}
