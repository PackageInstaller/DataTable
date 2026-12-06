using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKEPGPNMABM : global::LINLNMOMNGG<AJAIODNOLND>, IMessage<PKEPGPNMABM>, IMessage, IEquatable<PKEPGPNMABM>, IDeepCloneable<PKEPGPNMABM>
{
	private static readonly MessageParser<PKEPGPNMABM> MMNJJHHIGGP = new MessageParser<PKEPGPNMABM>(() => new PKEPGPNMABM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AJAIODNOLND> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AJAIODNOLND.IDHIIDONIOL);

	private readonly RepeatedField<AJAIODNOLND> LOMMLHFDEBO = new RepeatedField<AJAIODNOLND>();

	[DebuggerNonUserCode]
	public static MessageParser<PKEPGPNMABM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsBulletTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AJAIODNOLND> MDOEPDEILIN => LOMMLHFDEBO;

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
	public PKEPGPNMABM(PKEPGPNMABM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PKEPGPNMABM Clone()
	{
		return new PKEPGPNMABM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKEPGPNMABM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<AJAIODNOLND> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PKEPGPNMABM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PKEPGPNMABM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as PKEPGPNMABM);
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
