namespace cfg.sound
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVTypeSound : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("vTypeID")]
		[LubanName("vTypeID")]
		private int __vTypeID;

		[fsSerializeAs("Sounds")]
		[LubanName("Sounds")]
		private List<Sound> __Sounds;

		public const int __ID__ = 1417611363;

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

		public int VTypeID
		{
			get
			{
				return __vTypeID;
			}
			set
			{
				__vTypeID = value;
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

		public CVTypeSound(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1544_default;
			__obf_state_1544_default:
				base..ctor();
				((CVTypeSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CVTypeSound)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CVTypeSound)(this)).Sounds = (List<Sound>)(new List<Sound>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1544_0:
				if (num2 < num3)
				{
					goto __obf_state_1544_2;
				}
				return;
			__obf_state_1544_2:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((CVTypeSound)(this)).Sounds.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1544_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1545_default;
			__obf_state_1545_0:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((CVTypeSound)(this)).Sounds.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c7;
				}
			__obf_state_1545_default:
				((CVTypeSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CVTypeSound)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CVTypeSound)(this)).Sounds = (List<Sound>)(new List<Sound>(num3));
				num2 = 0;
				goto IL_00c7;
			__obf_state_1545_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1545_0;
					}
					return;
				}
			IL_00c7:
				goto __obf_state_1545_1;


		}

		public static CVTypeSound DeserializeCVTypeSound(ByteBuf _buf)
		{
			return new CVTypeSound(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-1398465764), (-119925889));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Sound>.Enumerator enumerator = ((CVTypeSound)(this)).Sounds.GetEnumerator();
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
							case 0:
								break;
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
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 1:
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
				List<Sound>.Enumerator enumerator = ((CVTypeSound)(this)).Sounds.GetEnumerator();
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
							case 0:
								((Sound)(sound)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								break;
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
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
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
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CVTypeSound)(this)).Id.ToString();
			array[2] = ",VTypeID:";
			array[3] = ((CVTypeSound)(this)).VTypeID.ToString();
			array[4] = ",Sounds:";
			array[5] = StringUtil.CollectionToString((IEnumerable<Sound>)(((CVTypeSound)(this)).Sounds));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
