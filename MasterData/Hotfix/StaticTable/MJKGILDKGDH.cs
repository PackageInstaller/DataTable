using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJKGILDKGDH : FNJFJGIKAEC, IMessage<MJKGILDKGDH>, IMessage, IEquatable<MJKGILDKGDH>, IDeepCloneable<MJKGILDKGDH>
{
	private static readonly MessageParser<MJKGILDKGDH> MMNJJHHIGGP = new MessageParser<MJKGILDKGDH>(() => new MJKGILDKGDH());

	public const int GPPAGIMFGCF = 1;

	private uint HIOLBIDDNIN;

	public const int KOKDELKPCPH = 2;

	private static readonly FieldCodec<uint> OMGCDONEGJC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FMGABIGFDCE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MJKGILDKGDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFurnitureOutfitReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LAFAKKGLMGN
	{
		get
		{
			return HIOLBIDDNIN;
		}
		set
		{
			HIOLBIDDNIN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HGDCIDANMCL => FMGABIGFDCE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LAFAKKGLMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAFAKKGLMGN);
		}
		return num + FMGABIGFDCE.CalculateSize(OMGCDONEGJC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LAFAKKGLMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LAFAKKGLMGN);
		}
		FMGABIGFDCE.WriteTo(PIDKCNDGKEF, OMGCDONEGJC);
	}

	public override long GetID()
	{
		return LAFAKKGLMGN;
	}

	[DebuggerNonUserCode]
	public MJKGILDKGDH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJKGILDKGDH);
	}

	[DebuggerNonUserCode]
	public bool Equals(MJKGILDKGDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LAFAKKGLMGN != FAGMGGJEEDO.LAFAKKGLMGN)
		{
			return false;
		}
		if (!FMGABIGFDCE.Equals(FAGMGGJEEDO.FMGABIGFDCE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MJKGILDKGDH(MJKGILDKGDH FAGMGGJEEDO)
		: this()
	{
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LAFAKKGLMGN != 0)
		{
			num ^= LAFAKKGLMGN.GetHashCode();
		}
		return num ^ FMGABIGFDCE.GetHashCode();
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
				LAFAKKGLMGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FMGABIGFDCE.AddEntriesFrom(NJLELAOLJLP, OMGCDONEGJC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MJKGILDKGDH Clone()
	{
		return new MJKGILDKGDH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJKGILDKGDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LAFAKKGLMGN != 0)
			{
				LAFAKKGLMGN = FAGMGGJEEDO.LAFAKKGLMGN;
			}
			FMGABIGFDCE.Add(FAGMGGJEEDO.FMGABIGFDCE);
		}
	}
}
