using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMFBGNHJLIH : global::LINLNMOMNGG<BIGHEDHMJFP>, IMessage<LMFBGNHJLIH>, IMessage, IEquatable<LMFBGNHJLIH>, IDeepCloneable<LMFBGNHJLIH>
{
	private static readonly MessageParser<LMFBGNHJLIH> MMNJJHHIGGP = new MessageParser<LMFBGNHJLIH>(() => new LMFBGNHJLIH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BIGHEDHMJFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BIGHEDHMJFP.IDHIIDONIOL);

	private readonly RepeatedField<BIGHEDHMJFP> LOMMLHFDEBO = new RepeatedField<BIGHEDHMJFP>();

	[DebuggerNonUserCode]
	public static MessageParser<LMFBGNHJLIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeSubReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BIGHEDHMJFP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMFBGNHJLIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMFBGNHJLIH);
	}

	[DebuggerNonUserCode]
	public LMFBGNHJLIH Clone()
	{
		return new LMFBGNHJLIH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LMFBGNHJLIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	public override RepeatedField<BIGHEDHMJFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LMFBGNHJLIH()
	{
	}

	[DebuggerNonUserCode]
	public LMFBGNHJLIH(LMFBGNHJLIH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
