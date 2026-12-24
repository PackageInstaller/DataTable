namespace cfg.character_detail_audio
{
	[Serializable]
	[Name("详情演出音频", 0)]
	public sealed class CCharacterDetailAudio : BeanBase
	{
		[fsSerializeAs("IP")]
		[LubanName("IP")]
		private cfg.ip_character.IPCharacterEnum __IP;

		[fsSerializeAs("Cam")]
		[LubanName("Cam")]
		private string __Cam;

		[fsSerializeAs("AudioList")]
		[LubanName("AudioList")]
		private List<CStageAudioAction> __AudioList;

		public const int __ID__ = 2011812303;

		public cfg.ip_character.IPCharacterEnum IP
		{
			get
			{
				return __IP;
			}
			set
			{
				__IP = value;
			}
		}

		public string Cam
		{
			get
			{
				return __Cam;
			}
			set
			{
				__Cam = value;
			}
		}

		public List<CStageAudioAction> AudioList
		{
			get
			{
				return __AudioList;
			}
			set
			{
				__AudioList = value;
			}
		}

		public CCharacterDetailAudio(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1680_default;
			__obf_state_1680_default:
				base..ctor();
				((CCharacterDetailAudio)(this)).IP = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				((CCharacterDetailAudio)(this)).Cam = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCharacterDetailAudio)(this)).AudioList = (List<CStageAudioAction>)(new List<CStageAudioAction>(num3));
				num2 = 0;
				goto IL_009d;
			__obf_state_1680_0:
				{
					CStageAudioAction item = CStageAudioAction.DeserializeCStageAudioAction((ByteBuf)(_buf));
					((CCharacterDetailAudio)(this)).AudioList.Add(item);
					num2 += 1;
					goto IL_009d;
				}
			__obf_state_1680_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1680_0;
					}
					return;
				}
			IL_009d:
				goto __obf_state_1680_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1681_default;
			__obf_state_1681_default:
				((CCharacterDetailAudio)(this)).IP = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				((CCharacterDetailAudio)(this)).Cam = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCharacterDetailAudio)(this)).AudioList = (List<CStageAudioAction>)(new List<CStageAudioAction>(num3));
				num2 = 0;
				goto IL_0081;
			__obf_state_1681_2:
				{
					CStageAudioAction item = CStageAudioAction.DeserializeCStageAudioAction((ByteBuf)(_buf));
					((CCharacterDetailAudio)(this)).AudioList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0081;
				}
			__obf_state_1681_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1681_2;
					}
					return;
				}
			IL_0081:
				goto __obf_state_1681_0;


		}

		public static CCharacterDetailAudio DeserializeCCharacterDetailAudio(ByteBuf _buf)
		{
			return new CCharacterDetailAudio(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((707220296), (1304592007));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStageAudioAction>.Enumerator enumerator = ((CCharacterDetailAudio)(this)).AudioList.GetEnumerator();
				try
				{
					CStageAudioAction cStageAudioAction = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 0:
								((CStageAudioAction)(cStageAudioAction)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CStageAudioAction current = enumerator.Current;
								if (current == null)
								{
									cStageAudioAction = current;
									num = 3;
								}
								else
								{
									cStageAudioAction = current;
									num = 0;
								}
								continue;
							}
							case 2:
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CStageAudioAction>.Enumerator enumerator = ((CCharacterDetailAudio)(this)).AudioList.GetEnumerator();
				try
				{
					CStageAudioAction cStageAudioAction = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 2:
								((CStageAudioAction)(cStageAudioAction)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								CStageAudioAction current = enumerator.Current;
								if (current == null)
								{
									cStageAudioAction = current;
									num = 3;
								}
								else
								{
									cStageAudioAction = current;
									num = 2;
								}
								continue;
							}
							case 0:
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ IP:";
			array[1] = ((CCharacterDetailAudio)(this)).IP.ToString();
			array[2] = ",Cam:";
			array[3] = ((CCharacterDetailAudio)(this)).Cam;
			array[4] = ",AudioList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<CStageAudioAction>)(((CCharacterDetailAudio)(this)).AudioList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
