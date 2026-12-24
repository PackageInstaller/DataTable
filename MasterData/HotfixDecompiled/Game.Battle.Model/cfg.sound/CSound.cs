namespace cfg.sound
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSound : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("Sounds")]
		[LubanName("Sounds")]
		private List<Sound> __Sounds;

		public const int __ID__ = -346167221;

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

		public List<Sound> Sounds
		{
			get
			{
				return __Sounds;
			}
			set
			{
				__Sounds = value;
			}
		}

		public CSound(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((CSound)(this)).Sounds.Add(item);
					num3 += 1;
					break;
				}
				case 2:
					if (num3 < num2)
					{
						num = 0;
						continue;
					}
					return;
				default:
					base..ctor();
					((CSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSound)(this)).Sounds = (List<Sound>)(new List<Sound>(num2));
					num3 = 0;
					break;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1542_default;
			__obf_state_1542_2:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((CSound)(this)).Sounds.Add(item);
					num2 += 1;
					goto IL_0047;
				}
			__obf_state_1542_default:
				((CSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CSound)(this)).Sounds = (List<Sound>)(new List<Sound>(num3));
				num2 = 0;
				goto IL_0047;
			__obf_state_1542_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1542_2;
					}
					return;
				}
			IL_0047:
				goto __obf_state_1542_0;


		}

		public static CSound DeserializeCSound(ByteBuf _buf)
		{
			return new CSound(_buf);
		}

		public override int GetTypeId()
		{
			return -346167221;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Sound>.Enumerator enumerator = ((CSound)(this)).Sounds.GetEnumerator();
				try
				{
					Sound sound = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								Sound current = enumerator.Current;
								if (current == null)
								{
									sound = current;
									num = 2;
								}
								else
								{
									sound = current;
									num = 0;
								}
								continue;
							}
							case 2:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((Sound)(sound)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Sound>.Enumerator enumerator = ((CSound)(this)).Sounds.GetEnumerator();
				try
				{
					Sound sound = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							default:
							{
								Sound current = enumerator.Current;
								if (current == null)
								{
									sound = current;
									num = 0;
								}
								else
								{
									sound = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((Sound)(sound)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CSound)(this)).Id.ToString();
			array[2] = ",Sounds:";
			array[3] = StringUtil.CollectionToString((IEnumerable<Sound>)(((CSound)(this)).Sounds));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
