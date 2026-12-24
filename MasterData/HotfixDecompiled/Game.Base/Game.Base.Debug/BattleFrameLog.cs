namespace Game.Base.Debug
{
	public sealed class BattleFrameLog<T> where T : struct, Enum
	{
		public sealed class Numerics
		{
			private struct Slot
			{
				public LogKey Key;

				public long FinalRaw;

				public long MaxRaw;
			}

			private readonly long entityId;

			private readonly Dictionary<T, Slot> slots = new Dictionary<T, Slot>();

			internal Numerics(long entityId)
			{
				this.entityId = entityId;
			}

			public unsafe void Record(T id, FP final, FP max)
			{
				if (slots.TryGetValue(id, out var value))
				{
					if (value.FinalRaw == ((FP*)((nint)(&final)))->RawValue && value.MaxRaw == ((FP*)((nint)(&max)))->RawValue)
					{
						Log.RetainLogStateKey((value.Key));
						return;
					}
				}
				else
				{
					value.Key = LogKey.Make(entityId, id);
				}
				Log.LogState((value.Key), (((byte)(0))) != 0, (final), (string)("/"), (max));
				value.FinalRaw = ((FP*)((nint)(&final)))->RawValue;
				value.MaxRaw = ((FP*)((nint)(&max)))->RawValue;
				slots[id] = value;
			}
		}

		private struct Section
		{
			private readonly LogKey key;

			private string cached;

			private bool aligned;

			internal Section(LogKey key)
			{
				this.key = key;
				cached = null;
				aligned = (byte)(0) != 0;
			}

			public unsafe void Record(ref Utf16ValueStringBuilder text)
			{
				if (aligned && SameText(text, cached))
				{
					Log.RetainLogStateKey((key));
					return;
				}
				aligned = (byte)(1) != 0;
				if (((Utf16ValueStringBuilder*)((nint)Unsafe.AsPointer(ref text)))->Length == 0)
				{
					cached = null;
					Log.ClearLogState((key));
				}
				else
				{
					cached = text.ToString();
					Log.LogState((key), (((byte)(0))) != 0, (string)(cached));
				}
			}

			private unsafe static bool SameText(Utf16ValueStringBuilder text, string cached)
			{
				if (string.IsNullOrEmpty(cached))
				{
					return ((Utf16ValueStringBuilder*)((nint)(&text)))->Length == 0;
				}
				if (cached.Length != ((Utf16ValueStringBuilder*)((nint)(&text)))->Length)
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				ReadOnlySpan<char> readOnlySpan = ((Utf16ValueStringBuilder*)((nint)(&text)))->AsSpan();
				for (int i = ExprUtility.Multiply((-1691519837), (0)); i < readOnlySpan.Length; i += 1)
				{
					if (readOnlySpan[i] != cached[i])
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		public sealed class Sections
		{
			private Section tokens;

			private Section states;

			private Section inputs;

			internal Sections(long id)
			{
				tokens = new Section(LogKey.TokenKey((id)));
				states = new Section(LogKey.StateKey((id)));
				inputs = new Section(LogKey.InputKey((id)));
			}

			public void RecordTokens(ref Utf16ValueStringBuilder text)
			{
				tokens.Record(ref text);
			}

			public void RecordStates(ref Utf16ValueStringBuilder text)
			{
				states.Record(ref text);
			}

			public void RecordInputs(ref Utf16ValueStringBuilder text)
			{
				inputs.Record(ref text);
			}
		}

		private Dictionary<long, Numerics> numerics;

		private Dictionary<long, Sections> sections;

		private readonly List<string> lines = new List<string>();

		private bool firstWrite;

		public int Count => lines.Count;

		public Numerics GetNumerics(long id)
		{
			if (numerics == null)
			{
				numerics = new Dictionary<long, Numerics>();
			}
			if (!numerics.TryGetValue(id, out var value))
			{
				numerics.Add(id, value = new Numerics(id));
			}
			return value;
		}

		public Sections GetSections(long id)
		{
			if (sections == null)
			{
				sections = new Dictionary<long, Sections>();
			}
			if (!sections.TryGetValue(id, out var value))
			{
				sections.Add(id, value = new Sections(id));
			}
			return value;
		}

		public void Clear()
		{
			numerics?.Clear();
			sections?.Clear();
			lines.Clear();
			firstWrite = (byte)(0) != 0;
		}

		public void Begin(string header)
		{
			lines.Clear();
			lines.Add(header);
			firstWrite = (byte)(1) != 0;
		}

		public void Add(string line)
		{
			lines.Add(line);
		}

		public void Flush(string path, Encoding encoding)
		{
			if (firstWrite)
			{
				File.WriteAllLines(path, lines, encoding);
			}
			else
			{
				File.AppendAllLines(path, lines, encoding);
			}
			firstWrite = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			lines.Clear();
		}
	}
}
