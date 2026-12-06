using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLHCELFMFAE : global::LINLNMOMNGG<MIFHJEBKHPA>, IMessage<MLHCELFMFAE>, IMessage, IEquatable<MLHCELFMFAE>, IDeepCloneable<MLHCELFMFAE>
{
	private static readonly MessageParser<MLHCELFMFAE> MMNJJHHIGGP = new MessageParser<MLHCELFMFAE>(() => new MLHCELFMFAE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MIFHJEBKHPA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MIFHJEBKHPA.IDHIIDONIOL);

	private readonly RepeatedField<MIFHJEBKHPA> LOMMLHFDEBO = new RepeatedField<MIFHJEBKHPA>();

	[DebuggerNonUserCode]
	public static MessageParser<MLHCELFMFAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneNpcParameterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MIFHJEBKHPA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MIFHJEBKHPA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLHCELFMFAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	[DebuggerNonUserCode]
	public MLHCELFMFAE(MLHCELFMFAE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MLHCELFMFAE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLHCELFMFAE);
	}

	[DebuggerNonUserCode]
	public MLHCELFMFAE Clone()
	{
		return new MLHCELFMFAE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MLHCELFMFAE()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
