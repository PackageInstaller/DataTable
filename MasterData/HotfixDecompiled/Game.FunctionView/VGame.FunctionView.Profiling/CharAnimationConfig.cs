namespace VGame.FunctionView.Profiling
{
	[CreateAssetMenu(fileName = "CharAnimationConfig", menuName = "VGame/CharAnimationConfig", order = 0)]
	public class CharAnimationConfig : ScriptableObject
	{
		[Tooltip("运行时使用的扁平数据：每一项对应 UI 下拉框的一行。")]
		public List<CharAnimEntry> Entries = new List<CharAnimEntry>();

		public int EntryCount
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return Entries.Count;
					}
					num = ((Entries == null) ? 0 : 1);
				}
			}
		}

		public CharAnimEntry GetEntry(int index)
		{
						goto __obf_state_394_default;
			__obf_state_394_default:
				if (Entries != null)
				{
					goto __obf_state_394_0;
				}
				goto IL_0040;
			__obf_state_394_0:
				if (index >= 0)
				{
					goto __obf_state_394_3;
				}
				goto IL_0040;
			__obf_state_394_3:
				if (index < Entries.Count)
				{
					goto __obf_state_394_2;
				}
				goto IL_0040;
			__obf_state_394_2:
				{
					return Entries[index];
				}
			IL_0040:
				return null;


		}

		public List<string> GetUINameList()
		{
			int num = 1;
			List<string> list = default;
			CharAnimEntry current = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<string>();
					if (Entries == null)
					{
						return list;
					}
					break;
				case 0:
				{
					List<CharAnimEntry>.Enumerator enumerator = Entries.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									list.Add(string.Empty);
									break;
								case 2:
									list.Add(((CharAnimEntry)(current)).GetDisplayName());
									break;
								default:
									current = enumerator.Current;
									num = ((current == null) ? 3 : 2);
									continue;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return list;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public AnimationClip GetClipByIndex(int index)
		{
			int num = 0;
			CharAnimEntry charAnimEntry = default;
			while (true)
			{
				switch (num)
				{
				default:
					charAnimEntry = ((CharAnimationConfig)(this)).GetEntry((index));
					if (charAnimEntry == null)
					{
						return null;
					}
					break;
				case 1:
					return charAnimEntry.Clip;
				}
				num = 1;
			}
		}

		public string GetCharacterPathByIndex(int index)
		{
			int num = 1;
			CharAnimEntry charAnimEntry = default;
			while (true)
			{
				switch (num)
				{
				default:
					charAnimEntry = ((CharAnimationConfig)(this)).GetEntry((index));
					if (charAnimEntry == null)
					{
						return null;
					}
					break;
				case 0:
					return charAnimEntry.CharacterPath;
				}
				num = 0;
			}
		}

		public AnimationClip GetClipByUIName(string uiName)
		{
			int num2 = default;
			CharAnimEntry charAnimEntry = default;
						goto __obf_state_395_default;
			__obf_state_395_0:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0052;
			__obf_state_395_4:
				if (Entries == null)
				{
					goto IL_00ab;
				}
				goto __obf_state_395_0;
			__obf_state_395_6:
				return charAnimEntry.Clip;
			__obf_state_395_1:
				if (((CharAnimEntry)(charAnimEntry)).GetDisplayName() == uiName)
				{
					goto __obf_state_395_6;
				}
				goto IL_0080;
			__obf_state_395_default:
				if (!string.IsNullOrEmpty(uiName))
				{
					goto __obf_state_395_4;
				}
				goto IL_00ab;
			__obf_state_395_7:
				num2 += 1;
				goto IL_0052;
			__obf_state_395_5:
				if (num2 < Entries.Count)
				{
					goto __obf_state_395_2;
				}
				return null;
			__obf_state_395_2:
				{
					charAnimEntry = Entries[num2];
					if (charAnimEntry != null)
					{
						goto __obf_state_395_1;
					}
					goto IL_0080;
				}
			IL_00ab:
				return null;
			IL_0052:
				goto __obf_state_395_5;
			IL_0080:
				goto __obf_state_395_7;


		}
	}
}
