namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCutsceneMusicClip : BeanBase
	{
		[fsSerializeAs("cutsceneName")]
		[LubanName("cutsceneName")]
		private string __cutsceneName;

		[fsSerializeAs("WwiseClipInfoList")]
		[LubanName("WwiseClipInfoList")]
		private List<WwiseClipInfo> __WwiseClipInfoList;

		public const int __ID__ = -2079560256;

		public string CutsceneName
		{
			get
			{
				return __cutsceneName;
			}
			set
			{
				__cutsceneName = value;
			}
		}

		public List<WwiseClipInfo> WwiseClipInfoList
		{
			get
			{
				return __WwiseClipInfoList;
			}
			set
			{
				__WwiseClipInfoList = value;
			}
		}

		public CCutsceneMusicClip(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					((CCutsceneMusicClip)(this)).CutsceneName = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCutsceneMusicClip)(this)).WwiseClipInfoList = (List<WwiseClipInfo>)(new List<WwiseClipInfo>(num3));
					num2 = 0;
					break;
				case 2:
				{
					WwiseClipInfo item = WwiseClipInfo.DeserializeWwiseClipInfo((ByteBuf)(_buf));
					((CCutsceneMusicClip)(this)).WwiseClipInfoList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1708_default;
			__obf_state_1708_1:
				{
					WwiseClipInfo item = WwiseClipInfo.DeserializeWwiseClipInfo((ByteBuf)(_buf));
					((CCutsceneMusicClip)(this)).WwiseClipInfoList.Add(item);
					num2 += 1;
					goto IL_009e;
				}
			__obf_state_1708_default:
				((CCutsceneMusicClip)(this)).CutsceneName = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCutsceneMusicClip)(this)).WwiseClipInfoList = (List<WwiseClipInfo>)(new List<WwiseClipInfo>(num3));
				num2 = 0;
				goto IL_009e;
			__obf_state_1708_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1708_1;
				}
			IL_009e:
				goto __obf_state_1708_0;


		}

		public static CCutsceneMusicClip DeserializeCCutsceneMusicClip(ByteBuf _buf)
		{
			return new CCutsceneMusicClip(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-259473053), (-773707968));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<WwiseClipInfo>.Enumerator enumerator = ((CCutsceneMusicClip)(this)).WwiseClipInfoList.GetEnumerator();
				try
				{
					WwiseClipInfo wwiseClipInfo = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								WwiseClipInfo current = enumerator.Current;
								if (current == null)
								{
									wwiseClipInfo = current;
									num = 1;
								}
								else
								{
									wwiseClipInfo = current;
									num = 0;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								((WwiseClipInfo)(wwiseClipInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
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
				List<WwiseClipInfo>.Enumerator enumerator = ((CCutsceneMusicClip)(this)).WwiseClipInfoList.GetEnumerator();
				try
				{
					WwiseClipInfo wwiseClipInfo = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								WwiseClipInfo current = enumerator.Current;
								if (current == null)
								{
									wwiseClipInfo = current;
									num = 1;
								}
								else
								{
									wwiseClipInfo = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((WwiseClipInfo)(wwiseClipInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CutsceneName:";
			array[1] = ((CCutsceneMusicClip)(this)).CutsceneName;
			array[2] = ",WwiseClipInfoList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<WwiseClipInfo>)(((CCutsceneMusicClip)(this)).WwiseClipInfoList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CCutsceneMusicClip)(this)).CutsceneName.ToString();
		}
	}
}
