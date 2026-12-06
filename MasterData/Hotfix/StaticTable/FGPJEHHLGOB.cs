using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FGPJEHHLGOB : global::LINLNMOMNGG<IFMLMNCNJHB>, IMessage<FGPJEHHLGOB>, IMessage, IEquatable<FGPJEHHLGOB>, IDeepCloneable<FGPJEHHLGOB>
{
	private static readonly MessageParser<FGPJEHHLGOB> MMNJJHHIGGP = new MessageParser<FGPJEHHLGOB>(() => new FGPJEHHLGOB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IFMLMNCNJHB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IFMLMNCNJHB.IDHIIDONIOL);

	private readonly RepeatedField<IFMLMNCNJHB> LOMMLHFDEBO = new RepeatedField<IFMLMNCNJHB>();

	[DebuggerNonUserCode]
	public static MessageParser<FGPJEHHLGOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreCashRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IFMLMNCNJHB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGPJEHHLGOB);
	}

	public override RepeatedField<IFMLMNCNJHB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FGPJEHHLGOB Clone()
	{
		return new FGPJEHHLGOB(this);
	}

	[DebuggerNonUserCode]
	public FGPJEHHLGOB(FGPJEHHLGOB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FGPJEHHLGOB FAGMGGJEEDO)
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
	public void MergeFrom(FGPJEHHLGOB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FGPJEHHLGOB()
	{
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
