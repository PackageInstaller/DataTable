using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOMPIOHPLNF : global::LINLNMOMNGG<AGHHCBCOFKM>, IMessage<AOMPIOHPLNF>, IMessage, IEquatable<AOMPIOHPLNF>, IDeepCloneable<AOMPIOHPLNF>
{
	private static readonly MessageParser<AOMPIOHPLNF> MMNJJHHIGGP = new MessageParser<AOMPIOHPLNF>(() => new AOMPIOHPLNF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AGHHCBCOFKM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AGHHCBCOFKM.IDHIIDONIOL);

	private readonly RepeatedField<AGHHCBCOFKM> LOMMLHFDEBO = new RepeatedField<AGHHCBCOFKM>();

	[DebuggerNonUserCode]
	public static MessageParser<AOMPIOHPLNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartyNodeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AGHHCBCOFKM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(AOMPIOHPLNF FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as AOMPIOHPLNF);
	}

	[DebuggerNonUserCode]
	public AOMPIOHPLNF()
	{
	}

	[DebuggerNonUserCode]
	public AOMPIOHPLNF Clone()
	{
		return new AOMPIOHPLNF(this);
	}

	[DebuggerNonUserCode]
	public AOMPIOHPLNF(AOMPIOHPLNF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOMPIOHPLNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<AGHHCBCOFKM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
