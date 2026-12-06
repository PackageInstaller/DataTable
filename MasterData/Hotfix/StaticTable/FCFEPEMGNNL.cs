using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCFEPEMGNNL : global::LINLNMOMNGG<IHLIMPKMAMA>, IMessage<FCFEPEMGNNL>, IMessage, IEquatable<FCFEPEMGNNL>, IDeepCloneable<FCFEPEMGNNL>
{
	private static readonly MessageParser<FCFEPEMGNNL> MMNJJHHIGGP = new MessageParser<FCFEPEMGNNL>(() => new FCFEPEMGNNL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHLIMPKMAMA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHLIMPKMAMA.IDHIIDONIOL);

	private readonly RepeatedField<IHLIMPKMAMA> LOMMLHFDEBO = new RepeatedField<IHLIMPKMAMA>();

	[DebuggerNonUserCode]
	public static MessageParser<FCFEPEMGNNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHLIMPKMAMA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FCFEPEMGNNL(FCFEPEMGNNL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FCFEPEMGNNL Clone()
	{
		return new FCFEPEMGNNL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FCFEPEMGNNL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FCFEPEMGNNL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCFEPEMGNNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<IHLIMPKMAMA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCFEPEMGNNL);
	}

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
