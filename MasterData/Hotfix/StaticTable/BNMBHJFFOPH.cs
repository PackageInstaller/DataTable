using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNMBHJFFOPH : global::LINLNMOMNGG<BFPINNFEEAE>, IMessage<BNMBHJFFOPH>, IMessage, IEquatable<BNMBHJFFOPH>, IDeepCloneable<BNMBHJFFOPH>
{
	private static readonly MessageParser<BNMBHJFFOPH> MMNJJHHIGGP = new MessageParser<BNMBHJFFOPH>(() => new BNMBHJFFOPH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BFPINNFEEAE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BFPINNFEEAE.IDHIIDONIOL);

	private readonly RepeatedField<BFPINNFEEAE> LOMMLHFDEBO = new RepeatedField<BFPINNFEEAE>();

	[DebuggerNonUserCode]
	public static MessageParser<BNMBHJFFOPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Slg2DzCoverConvertReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BFPINNFEEAE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNMBHJFFOPH);
	}

	[DebuggerNonUserCode]
	public BNMBHJFFOPH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNMBHJFFOPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BNMBHJFFOPH(BNMBHJFFOPH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BNMBHJFFOPH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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

	public override RepeatedField<BFPINNFEEAE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BNMBHJFFOPH Clone()
	{
		return new BNMBHJFFOPH(this);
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
}
