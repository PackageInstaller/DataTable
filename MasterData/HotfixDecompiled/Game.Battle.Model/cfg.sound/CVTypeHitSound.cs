namespace cfg.sound
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVTypeHitSound : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("vTypeID")]
		[LubanName("vTypeID")]
		private int __vTypeID;

		[fsSerializeAs("weaponType")]
		[LubanName("weaponType")]
		private EVTypeWeaponType __weaponType;

		[fsSerializeAs("Sounds")]
		[LubanName("Sounds")]
		private List<Sound> __Sounds;

		public const int __ID__ = 867441000;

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

		public EVTypeWeaponType WeaponType
		{
			get
			{
				return __weaponType;
			}
			set
			{
				__weaponType = value;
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

		public CVTypeHitSound(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1543_default;
			__obf_state_1543_1:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((CVTypeHitSound)(this)).Sounds.Add(item);
					num3 += 1;
					goto IL_004f;
				}
			__obf_state_1543_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1543_1;
			__obf_state_1543_default:
				{
					base..ctor();
					((CVTypeHitSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CVTypeHitSound)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
					((CVTypeHitSound)(this)).WeaponType = (EVTypeWeaponType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVTypeHitSound)(this)).Sounds = (List<Sound>)(new List<Sound>(num2));
					num3 = 0;
					goto IL_004f;
				}
			IL_004f:
				goto __obf_state_1543_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((CVTypeHitSound)(this)).Sounds.Add(item);
					num2 += 1;
					break;
				}
				default:
					((CVTypeHitSound)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CVTypeHitSound)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
					((CVTypeHitSound)(this)).WeaponType = (EVTypeWeaponType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVTypeHitSound)(this)).Sounds = (List<Sound>)(new List<Sound>(num3));
					num2 = 0;
					break;
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public static CVTypeHitSound DeserializeCVTypeHitSound(ByteBuf _buf)
		{
			return new CVTypeHitSound(_buf);
		}

		public override int GetTypeId()
		{
			return 867441000;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Sound>.Enumerator enumerator = ((CVTypeHitSound)(this)).Sounds.GetEnumerator();
				try
				{
					Sound sound = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								((Sound)(sound)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								Sound current = enumerator.Current;
								if (current == null)
								{
									sound = current;
									num = 1;
								}
								else
								{
									sound = current;
									num = 3;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<Sound>.Enumerator enumerator = ((CVTypeHitSound)(this)).Sounds.GetEnumerator();
				try
				{
					Sound sound = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
							{
								Sound current = enumerator.Current;
								if (current == null)
								{
									sound = current;
									num = 1;
								}
								else
								{
									sound = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((Sound)(sound)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((CVTypeHitSound)(this)).Id.ToString();
			array[2] = ",VTypeID:";
			array[3] = ((CVTypeHitSound)(this)).VTypeID.ToString();
			array[4] = ",WeaponType:";
			array[5] = ((CVTypeHitSound)(this)).WeaponType.ToString();
			array[6] = ",Sounds:";
			array[7] = StringUtil.CollectionToString((IEnumerable<Sound>)(((CVTypeHitSound)(this)).Sounds));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
