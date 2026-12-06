using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DAIGAJFMCHE : global::LINLNMOMNGG<OHMBNCFFHAG>, IMessage<DAIGAJFMCHE>, IMessage, IEquatable<DAIGAJFMCHE>, IDeepCloneable<DAIGAJFMCHE>
{
	private static readonly MessageParser<DAIGAJFMCHE> MMNJJHHIGGP = new MessageParser<DAIGAJFMCHE>(() => new DAIGAJFMCHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OHMBNCFFHAG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OHMBNCFFHAG.IDHIIDONIOL);

	private readonly RepeatedField<OHMBNCFFHAG> LOMMLHFDEBO = new RepeatedField<OHMBNCFFHAG>();

	[DebuggerNonUserCode]
	public static MessageParser<DAIGAJFMCHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspDanmuReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OHMBNCFFHAG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DAIGAJFMCHE(DAIGAJFMCHE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DAIGAJFMCHE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAIGAJFMCHE);
	}

	[DebuggerNonUserCode]
	public DAIGAJFMCHE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DAIGAJFMCHE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OHMBNCFFHAG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DAIGAJFMCHE Clone()
	{
		return new DAIGAJFMCHE(this);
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
}
