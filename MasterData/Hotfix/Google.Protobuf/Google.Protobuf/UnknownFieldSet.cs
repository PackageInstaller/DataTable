using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;

namespace Google.Protobuf;

public sealed class UnknownFieldSet : Object
{
	private readonly IDictionary<int, UnknownField> fields;

	private int lastFieldNumber;

	private UnknownField lastField;

	internal UnknownFieldSet()
	{
		fields = (IDictionary<int, UnknownField>)(object)new Dictionary<int, UnknownField>();
	}

	internal bool HasField(int field)
	{
		return fields.ContainsKey(field);
	}

	public void WriteTo(CodedOutputStream output)
	{
		WriteContext.Initialize(output, out var ctx);
		try
		{
			WriteTo(ref ctx);
		}
		finally
		{
			ctx.CopyStateTo(output);
		}
	}

	[SecuritySafeCritical]
	public void WriteTo(ref WriteContext ctx)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator<KeyValuePair<int, UnknownField>> enumerator = ((IEnumerable<KeyValuePair<int, UnknownField>>)(object)fields).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				KeyValuePair<int, UnknownField> current = enumerator.Current;
				current.Value.WriteTo(current.Key, ref ctx);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	public int CalculateSize()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		IEnumerator<KeyValuePair<int, UnknownField>> enumerator = ((IEnumerable<KeyValuePair<int, UnknownField>>)(object)fields).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				KeyValuePair<int, UnknownField> current = enumerator.Current;
				num += current.Value.GetSerializedSize(current.Key);
			}
			return num;
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	public override bool Equals(object other)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (this == other)
		{
			return true;
		}
		IDictionary<int, UnknownField> val = (other as UnknownFieldSet).fields;
		if (((ICollection<KeyValuePair<int, UnknownField>>)(object)fields).Count != ((ICollection<KeyValuePair<int, UnknownField>>)(object)val).Count)
		{
			return false;
		}
		IEnumerator<KeyValuePair<int, UnknownField>> enumerator = ((IEnumerable<KeyValuePair<int, UnknownField>>)(object)fields).GetEnumerator();
		try
		{
			UnknownField unknownField = default;
			while (((IEnumerator)enumerator).MoveNext())
			{
				KeyValuePair<int, UnknownField> current = enumerator.Current;
				if (!val.TryGetValue(current.Key, ref unknownField))
				{
					return false;
				}
				if (!((Object)current.Value).Equals((object)unknownField))
				{
					return false;
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return true;
	}

	public unsafe override int GetHashCode()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		IEnumerator<KeyValuePair<int, UnknownField>> enumerator = ((IEnumerable<KeyValuePair<int, UnknownField>>)(object)fields).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				KeyValuePair<int, UnknownField> current = enumerator.Current;
				int key = current.Key;
				int num2 = ((Int32*)(&key))->GetHashCode() ^ ((Object)current.Value).GetHashCode();
				num ^= num2;
			}
			return num;
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	private UnknownField GetOrAddField(int number)
	{
		if (lastField != null && number == lastFieldNumber)
		{
			return lastField;
		}
		if (number == 0)
		{
			return null;
		}
		UnknownField result = default;
		if (fields.TryGetValue(number, ref result))
		{
			return result;
		}
		lastField = new UnknownField();
		AddOrReplaceField(number, lastField);
		lastFieldNumber = number;
		return lastField;
	}

	internal UnknownFieldSet AddOrReplaceField(int number, UnknownField field)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (number == 0)
		{
			throw new ArgumentOutOfRangeException("number", "Zero is not a valid field number.");
		}
		fields[number] = field;
		return this;
	}

	private bool MergeFieldFrom(ref ParseContext ctx)
	{
		uint lastTag = ctx.LastTag;
		int tagFieldNumber = WireFormat.GetTagFieldNumber(lastTag);
		switch (WireFormat.GetTagWireType(lastTag))
		{
		case WireFormat.WireType.Varint:
		{
			ulong value4 = ctx.ReadUInt64();
			GetOrAddField(tagFieldNumber).AddVarint(value4);
			return true;
		}
		case WireFormat.WireType.Fixed32:
		{
			uint value3 = ctx.ReadFixed32();
			GetOrAddField(tagFieldNumber).AddFixed32(value3);
			return true;
		}
		case WireFormat.WireType.Fixed64:
		{
			ulong value2 = ctx.ReadFixed64();
			GetOrAddField(tagFieldNumber).AddFixed64(value2);
			return true;
		}
		case WireFormat.WireType.LengthDelimited:
		{
			ByteString value = ctx.ReadBytes();
			GetOrAddField(tagFieldNumber).AddLengthDelimited(value);
			return true;
		}
		case WireFormat.WireType.StartGroup:
		{
			UnknownFieldSet unknownFieldSet = new UnknownFieldSet();
			ParsingPrimitivesMessages.ReadGroup(ref ctx, tagFieldNumber, unknownFieldSet);
			GetOrAddField(tagFieldNumber).AddGroup(unknownFieldSet);
			return true;
		}
		case WireFormat.WireType.EndGroup:
			return false;
		default:
			throw InvalidProtocolBufferException.InvalidWireType();
		}
	}

	internal void MergeGroupFrom(ref ParseContext ctx)
	{
		while (ctx.ReadTag() != 0 && MergeFieldFrom(ref ctx))
		{
		}
	}

	public static UnknownFieldSet MergeFieldFrom(UnknownFieldSet unknownFields, CodedInputStream input)
	{
		ParseContext.Initialize(input, out var ctx);
		try
		{
			return MergeFieldFrom(unknownFields, ref ctx);
		}
		finally
		{
			ctx.CopyStateTo(input);
		}
	}

	[SecuritySafeCritical]
	public static UnknownFieldSet MergeFieldFrom(UnknownFieldSet unknownFields, ref ParseContext ctx)
	{
		if (ctx.DiscardUnknownFields)
		{
			ParsingPrimitivesMessages.SkipLastField(ref ctx.buffer, ref ctx.state);
			return unknownFields;
		}
		if (unknownFields == null)
		{
			unknownFields = new UnknownFieldSet();
		}
		if (!unknownFields.MergeFieldFrom(ref ctx))
		{
			throw new InvalidProtocolBufferException("Merge an unknown field of end-group tag, indicating that the corresponding start-group was missing.");
		}
		return unknownFields;
	}

	private UnknownFieldSet MergeFrom(UnknownFieldSet other)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (other != null)
		{
			IEnumerator<KeyValuePair<int, UnknownField>> enumerator = ((IEnumerable<KeyValuePair<int, UnknownField>>)(object)other.fields).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					KeyValuePair<int, UnknownField> current = enumerator.Current;
					MergeField(current.Key, current.Value);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
		}
		return this;
	}

	public static UnknownFieldSet MergeFrom(UnknownFieldSet unknownFields, UnknownFieldSet other)
	{
		if (other == null)
		{
			return unknownFields;
		}
		if (unknownFields == null)
		{
			unknownFields = new UnknownFieldSet();
		}
		unknownFields.MergeFrom(other);
		return unknownFields;
	}

	private UnknownFieldSet MergeField(int number, UnknownField field)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (number == 0)
		{
			throw new ArgumentOutOfRangeException("number", "Zero is not a valid field number.");
		}
		if (HasField(number))
		{
			GetOrAddField(number).MergeFrom(field);
		}
		else
		{
			AddOrReplaceField(number, field);
		}
		return this;
	}

	public static UnknownFieldSet Clone(UnknownFieldSet other)
	{
		if (other == null)
		{
			return null;
		}
		UnknownFieldSet unknownFieldSet = new UnknownFieldSet();
		unknownFieldSet.MergeFrom(other);
		return unknownFieldSet;
	}
}
