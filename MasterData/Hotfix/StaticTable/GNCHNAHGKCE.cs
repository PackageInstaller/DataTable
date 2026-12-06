using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GNCHNAHGKCE : global::LINLNMOMNGG<HCJPFFAJDCB>, IMessage<GNCHNAHGKCE>, IMessage, IEquatable<GNCHNAHGKCE>, IDeepCloneable<GNCHNAHGKCE>
{
	private static readonly MessageParser<GNCHNAHGKCE> MMNJJHHIGGP = new MessageParser<GNCHNAHGKCE>(() => new GNCHNAHGKCE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HCJPFFAJDCB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HCJPFFAJDCB.IDHIIDONIOL);

	private readonly RepeatedField<HCJPFFAJDCB> LOMMLHFDEBO = new RepeatedField<HCJPFFAJDCB>();

	[DebuggerNonUserCode]
	public static MessageParser<GNCHNAHGKCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AppointmentSectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HCJPFFAJDCB> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GNCHNAHGKCE(GNCHNAHGKCE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNCHNAHGKCE);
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
	public GNCHNAHGKCE()
	{
	}

	[DebuggerNonUserCode]
	public GNCHNAHGKCE Clone()
	{
		return new GNCHNAHGKCE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNCHNAHGKCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HCJPFFAJDCB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(GNCHNAHGKCE FAGMGGJEEDO)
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
}
