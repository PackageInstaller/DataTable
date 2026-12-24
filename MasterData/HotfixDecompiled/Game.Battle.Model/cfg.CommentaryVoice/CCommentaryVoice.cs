namespace cfg.CommentaryVoice
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCommentaryVoice : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("CommentaryVoiceMatchConditionList")]
		[LubanName("CommentaryVoiceMatchConditionList")]
		private List<CommentaryVoiceMatch> __CommentaryVoiceMatchConditionList;

		public const int __ID__ = -1574468437;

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

		public List<CommentaryVoiceMatch> CommentaryVoiceMatchConditionList
		{
			get
			{
				return __CommentaryVoiceMatchConditionList;
			}
			set
			{
				__CommentaryVoiceMatchConditionList = value;
			}
		}

		public CCommentaryVoice(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1670_default;
			__obf_state_1670_2:
				if (num2 < num3)
				{
					goto __obf_state_1670_0;
				}
				return;
			__obf_state_1670_default:
				base..ctor();
				((CCommentaryVoice)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCommentaryVoice)(this)).CommentaryVoiceMatchConditionList = (List<CommentaryVoiceMatch>)(new List<CommentaryVoiceMatch>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1670_0:
				{
					CommentaryVoiceMatch item = CommentaryVoiceMatch.DeserializeCommentaryVoiceMatch((ByteBuf)(_buf));
					((CCommentaryVoice)(this)).CommentaryVoiceMatchConditionList.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1670_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1671_default;
			__obf_state_1671_default:
				((CCommentaryVoice)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCommentaryVoice)(this)).CommentaryVoiceMatchConditionList = (List<CommentaryVoiceMatch>)(new List<CommentaryVoiceMatch>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1671_1:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1671_0;
			__obf_state_1671_0:
				{
					CommentaryVoiceMatch item = CommentaryVoiceMatch.DeserializeCommentaryVoiceMatch((ByteBuf)(_buf));
					((CCommentaryVoice)(this)).CommentaryVoiceMatchConditionList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1671_1;


		}

		public static CCommentaryVoice DeserializeCCommentaryVoice(ByteBuf _buf)
		{
			return new CCommentaryVoice(_buf);
		}

		public override int GetTypeId()
		{
			return 0x35016F84 ^ -1759057105;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CommentaryVoiceMatch>.Enumerator enumerator = ((CCommentaryVoice)(this)).CommentaryVoiceMatchConditionList.GetEnumerator();
				try
				{
					CommentaryVoiceMatch commentaryVoiceMatch = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								CommentaryVoiceMatch current = enumerator.Current;
								if (current == null)
								{
									commentaryVoiceMatch = current;
									num = 3;
								}
								else
								{
									commentaryVoiceMatch = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((CommentaryVoiceMatch)(commentaryVoiceMatch)).Resolve((Dictionary<string, object>)(_tables));
								break;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CommentaryVoiceMatch>.Enumerator enumerator = ((CCommentaryVoice)(this)).CommentaryVoiceMatchConditionList.GetEnumerator();
				try
				{
					CommentaryVoiceMatch commentaryVoiceMatch = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
								((CommentaryVoiceMatch)(commentaryVoiceMatch)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								CommentaryVoiceMatch current = enumerator.Current;
								if (current == null)
								{
									commentaryVoiceMatch = current;
									num = 3;
								}
								else
								{
									commentaryVoiceMatch = current;
									num = 0;
								}
								continue;
							}
							case 3:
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
			array[1] = ((CCommentaryVoice)(this)).Id.ToString();
			array[2] = ",CommentaryVoiceMatchConditionList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<CommentaryVoiceMatch>)(((CCommentaryVoice)(this)).CommentaryVoiceMatchConditionList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
