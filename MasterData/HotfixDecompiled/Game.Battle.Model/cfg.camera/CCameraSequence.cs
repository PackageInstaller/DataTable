namespace cfg.camera
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCameraSequence : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("Cameras")]
		[LubanName("Cameras")]
		private List<CCameraConf> __Cameras;

		public const int __ID__ = -2109735840;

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

		public List<CCameraConf> Cameras
		{
			get
			{
				return __Cameras;
			}
			set
			{
				__Cameras = value;
			}
		}

		public CCameraSequence(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1686_default;
			__obf_state_1686_default:
				base..ctor();
				((CCameraSequence)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCameraSequence)(this)).Cameras = (List<CCameraConf>)(new List<CCameraConf>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1686_2:
				{
					CCameraConf item = CCameraConf.DeserializeCCameraConf((ByteBuf)(_buf));
					((CCameraSequence)(this)).Cameras.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1686_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1686_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1686_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1687_default;
			__obf_state_1687_1:
				{
					CCameraConf item = CCameraConf.DeserializeCCameraConf((ByteBuf)(_buf));
					((CCameraSequence)(this)).Cameras.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ac;
				}
			__obf_state_1687_default:
				((CCameraSequence)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCameraSequence)(this)).Cameras = (List<CCameraConf>)(new List<CCameraConf>(num3));
				num2 = 0;
				goto IL_00ac;
			__obf_state_1687_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1687_1;
				}
			IL_00ac:
				goto __obf_state_1687_2;


		}

		public static CCameraSequence DeserializeCCameraSequence(ByteBuf _buf)
		{
			return new CCameraSequence(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-885188349), (-1224547491));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCameraConf>.Enumerator enumerator = ((CCameraSequence)(this)).Cameras.GetEnumerator();
				try
				{
					CCameraConf cCameraConf = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CCameraConf current = enumerator.Current;
								if (current == null)
								{
									cCameraConf = current;
									num = 1;
								}
								else
								{
									cCameraConf = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((CCameraConf)(cCameraConf)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CCameraConf>.Enumerator enumerator = ((CCameraSequence)(this)).Cameras.GetEnumerator();
				try
				{
					CCameraConf cCameraConf = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CCameraConf current = enumerator.Current;
								if (current == null)
								{
									cCameraConf = current;
									num = 2;
								}
								else
								{
									cCameraConf = current;
									num = 3;
								}
								continue;
							}
							case 2:
								break;
							case 3:
								((CCameraConf)(cCameraConf)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CCameraSequence)(this)).Id.ToString();
			array[2] = ",Cameras:";
			array[3] = StringUtil.CollectionToString((IEnumerable<CCameraConf>)(((CCameraSequence)(this)).Cameras));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
