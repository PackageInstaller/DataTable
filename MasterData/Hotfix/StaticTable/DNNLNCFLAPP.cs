using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNNLNCFLAPP : global::LINLNMOMNGG<PDGNAHOECIL>, IMessage<DNNLNCFLAPP>, IMessage, IEquatable<DNNLNCFLAPP>, IDeepCloneable<DNNLNCFLAPP>
{
	private static readonly MessageParser<DNNLNCFLAPP> MMNJJHHIGGP = new MessageParser<DNNLNCFLAPP>(() => new DNNLNCFLAPP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PDGNAHOECIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PDGNAHOECIL.IDHIIDONIOL);

	private readonly RepeatedField<PDGNAHOECIL> LOMMLHFDEBO = new RepeatedField<PDGNAHOECIL>();

	[DebuggerNonUserCode]
	public static MessageParser<DNNLNCFLAPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessCalculateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PDGNAHOECIL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public DNNLNCFLAPP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DNNLNCFLAPP FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNNLNCFLAPP);
	}

	[DebuggerNonUserCode]
	public DNNLNCFLAPP(DNNLNCFLAPP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DNNLNCFLAPP Clone()
	{
		return new DNNLNCFLAPP(this);
	}

	public override RepeatedField<PDGNAHOECIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNNLNCFLAPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
