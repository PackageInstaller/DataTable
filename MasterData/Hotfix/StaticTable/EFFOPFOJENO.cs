using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EFFOPFOJENO : global::LINLNMOMNGG<FEFJHHDPOFB>, IMessage<EFFOPFOJENO>, IMessage, IEquatable<EFFOPFOJENO>, IDeepCloneable<EFFOPFOJENO>
{
	private static readonly MessageParser<EFFOPFOJENO> MMNJJHHIGGP = new MessageParser<EFFOPFOJENO>(() => new EFFOPFOJENO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FEFJHHDPOFB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FEFJHHDPOFB.IDHIIDONIOL);

	private readonly RepeatedField<FEFJHHDPOFB> LOMMLHFDEBO = new RepeatedField<FEFJHHDPOFB>();

	[DebuggerNonUserCode]
	public static MessageParser<EFFOPFOJENO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FEFJHHDPOFB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EFFOPFOJENO Clone()
	{
		return new EFFOPFOJENO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFFOPFOJENO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EFFOPFOJENO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EFFOPFOJENO(EFFOPFOJENO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EFFOPFOJENO FAGMGGJEEDO)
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
	public EFFOPFOJENO()
	{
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

	public override RepeatedField<FEFJHHDPOFB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
