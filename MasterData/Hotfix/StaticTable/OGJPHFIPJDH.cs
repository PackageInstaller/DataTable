using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGJPHFIPJDH : global::LINLNMOMNGG<PLEGIPINOAN>, IMessage<OGJPHFIPJDH>, IMessage, IEquatable<OGJPHFIPJDH>, IDeepCloneable<OGJPHFIPJDH>
{
	private static readonly MessageParser<OGJPHFIPJDH> MMNJJHHIGGP = new MessageParser<OGJPHFIPJDH>(() => new OGJPHFIPJDH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PLEGIPINOAN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PLEGIPINOAN.IDHIIDONIOL);

	private readonly RepeatedField<PLEGIPINOAN> LOMMLHFDEBO = new RepeatedField<PLEGIPINOAN>();

	[DebuggerNonUserCode]
	public static MessageParser<OGJPHFIPJDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunAttributeGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PLEGIPINOAN> MDOEPDEILIN => LOMMLHFDEBO;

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
	public OGJPHFIPJDH Clone()
	{
		return new OGJPHFIPJDH(this);
	}

	[DebuggerNonUserCode]
	public OGJPHFIPJDH(OGJPHFIPJDH FAGMGGJEEDO)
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
	public bool Equals(OGJPHFIPJDH FAGMGGJEEDO)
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

	public override RepeatedField<PLEGIPINOAN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OGJPHFIPJDH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGJPHFIPJDH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGJPHFIPJDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
