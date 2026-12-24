namespace cfg.sound
{
	[Serializable]
	[Name("", 0)]
	public sealed class SoundItem : BeanBase
	{
		[fsSerializeAs("CharacterCondition")]
		[LubanName("CharacterCondition")]
		private CharacterConditionBase __CharacterCondition;

		[fsSerializeAs("Sounds")]
		[LubanName("Sounds")]
		private List<Sound> __Sounds;

		public const int __ID__ = -1226895741;

		public CharacterConditionBase CharacterCondition
		{
			get
			{
				return __CharacterCondition;
			}
			set
			{
				__CharacterCondition = value;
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

		public SoundItem(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					((SoundItem)(this)).CharacterCondition = (CharacterConditionBase)(CharacterConditionBase.DeserializeCharacterConditionBase((ByteBuf)(_buf)));
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((SoundItem)(this)).Sounds = (List<Sound>)(new List<Sound>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((SoundItem)(this)).Sounds.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Sound item = Sound.DeserializeSound((ByteBuf)(_buf));
					((SoundItem)(this)).Sounds.Add(item);
					num3 += 1;
					break;
				}
				case 1:
					if (num3 < num2)
					{
						num = 0;
						continue;
					}
					return;
				default:
					((SoundItem)(this)).CharacterCondition = (CharacterConditionBase)(CharacterConditionBase.DeserializeCharacterConditionBase((ByteBuf)(_buf)));
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((SoundItem)(this)).Sounds = (List<Sound>)(new List<Sound>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 1;
			}
		}

		public static SoundItem DeserializeSoundItem(ByteBuf _buf)
		{
			return new SoundItem(_buf);
		}

		public override int GetTypeId()
		{
			return -1226895741;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 0;
			CharacterConditionBase characterConditionBase2 = default;
			Sound sound = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CharacterConditionBase)(characterConditionBase2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 2;
				default:
				{
					CharacterConditionBase characterConditionBase = ((SoundItem)(this)).CharacterCondition;
					if (characterConditionBase == null)
					{
						characterConditionBase2 = characterConditionBase;
						num = 2;
					}
					else
					{
						characterConditionBase2 = characterConditionBase;
						num = 1;
					}
					break;
				}
				case 2:
					num = 3;
					break;
				case 3:
				{
					List<Sound>.Enumerator enumerator = ((SoundItem)(this)).Sounds.GetEnumerator();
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
									break;
								default:
								{
									Sound current = enumerator.Current;
									if (current == null)
									{
										sound = current;
										num = 3;
									}
									else
									{
										sound = current;
										num = 2;
									}
									continue;
								}
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								case 2:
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
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			CharacterConditionBase characterConditionBase2 = default;
			Sound sound = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					break;
				case 2:
					((CharacterConditionBase)(characterConditionBase2)).TranslateText((Func<string, string, string>)(translator));
					goto case 1;
				default:
				{
					CharacterConditionBase characterConditionBase = ((SoundItem)(this)).CharacterCondition;
					if (characterConditionBase == null)
					{
						characterConditionBase2 = characterConditionBase;
						num = 1;
					}
					else
					{
						characterConditionBase2 = characterConditionBase;
						num = 2;
					}
					break;
				}
				case 3:
				{
					List<Sound>.Enumerator enumerator = ((SoundItem)(this)).Sounds.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									((Sound)(sound)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									Sound current = enumerator.Current;
									if (current == null)
									{
										sound = current;
										num = 3;
									}
									else
									{
										sound = current;
										num = 0;
									}
									continue;
								}
								case 3:
									break;
								case 1:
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
		}

		public override string ToString()
		{
			int num = 3;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CharacterConditionBase characterConditionBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = characterConditionBase.ToString();
					goto IL_009c;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_009c;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[2] = ",Sounds:";
						array[3] = StringUtil.CollectionToString((IEnumerable<Sound>)(((SoundItem)(this)).Sounds));
						array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
						return string.Concat(array);
					}
					IL_009c:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[5];
				array8[0] = "{ CharacterCondition:";
				int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
				CharacterConditionBase characterConditionBase2 = ((SoundItem)(this)).CharacterCondition;
				if (characterConditionBase2 == null)
				{
					characterConditionBase = characterConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
				else
				{
					characterConditionBase = characterConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
