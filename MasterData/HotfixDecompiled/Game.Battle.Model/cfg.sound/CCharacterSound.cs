namespace cfg.sound
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterSound : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("SoundItems")]
		[LubanName("SoundItems")]
		private List<SoundItem> __SoundItems;

		public const int __ID__ = -179178582;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public List<SoundItem> SoundItems
		{
			get
			{
				return __SoundItems;
			}
			set
			{
				__SoundItems = value;
			}
		}

		public CCharacterSound(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1541_default;
			__obf_state_1541_default:
				base..ctor();
				((CCharacterSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCharacterSound)(this)).SoundItems = (List<SoundItem>)(new List<SoundItem>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1541_1:
				{
					SoundItem item = SoundItem.DeserializeSoundItem((ByteBuf)(_buf));
					((CCharacterSound)(this)).SoundItems.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			__obf_state_1541_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1541_1;
				}
			IL_001a:
				goto __obf_state_1541_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					((CCharacterSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCharacterSound)(this)).SoundItems = (List<SoundItem>)(new List<SoundItem>(num3));
					num2 = 0;
					break;
				case 1:
				{
					SoundItem item = SoundItem.DeserializeSoundItem((ByteBuf)(_buf));
					((CCharacterSound)(this)).SoundItems.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 2;
			}
		}

		public static CCharacterSound DeserializeCCharacterSound(ByteBuf _buf)
		{
			return new CCharacterSound(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1655291395), (1476112813));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SoundItem>.Enumerator enumerator = ((CCharacterSound)(this)).SoundItems.GetEnumerator();
				try
				{
					SoundItem soundItem = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								SoundItem current = enumerator.Current;
								if (current == null)
								{
									soundItem = current;
									num = 1;
								}
								else
								{
									soundItem = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 1:
								break;
							case 0:
								((SoundItem)(soundItem)).Resolve((Dictionary<string, object>)(_tables));
								break;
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
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<SoundItem>.Enumerator enumerator = ((CCharacterSound)(this)).SoundItems.GetEnumerator();
				try
				{
					SoundItem soundItem = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								SoundItem current = enumerator.Current;
								if (current == null)
								{
									soundItem = current;
									num = 1;
								}
								else
								{
									soundItem = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								((SoundItem)(soundItem)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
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
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CCharacterSound)(this)).Id.ToString();
			array[2] = ",SoundItems:";
			array[3] = StringUtil.CollectionToString((IEnumerable<SoundItem>)(((CCharacterSound)(this)).SoundItems));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
