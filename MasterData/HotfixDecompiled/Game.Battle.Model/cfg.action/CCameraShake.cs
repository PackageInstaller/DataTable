namespace cfg.action
{
	[Serializable]
	public sealed class CCameraShake : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("CameraShakeConf")]
		[LubanName("CameraShakeConf")]
		private List<CShakeConf> __CameraShakeConf;

		public const int __ID__ = -1011437738;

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

		public List<CShakeConf> CameraShakeConf
		{
			get
			{
				return __CameraShakeConf;
			}
			set
			{
				__CameraShakeConf = value;
			}
		}

		public CCameraShake(ByteBuf _buf)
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
					CShakeConf item = CShakeConf.DeserializeCShakeConf((ByteBuf)(_buf));
					((CCameraShake)(this)).CameraShakeConf.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				default:
					base..ctor();
					((CCameraShake)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCameraShake)(this)).CameraShakeConf = (List<CShakeConf>)(new List<CShakeConf>(num3));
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

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1879_default;
			__obf_state_1879_default:
				((CCameraShake)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCameraShake)(this)).CameraShakeConf = (List<CShakeConf>)(new List<CShakeConf>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1879_1:
				{
					CShakeConf item = CShakeConf.DeserializeCShakeConf((ByteBuf)(_buf));
					((CCameraShake)(this)).CameraShakeConf.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1879_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1879_1;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1879_0;


		}

		public static CCameraShake DeserializeCCameraShake(ByteBuf _buf)
		{
			return new CCameraShake(_buf);
		}

		public override int GetTypeId()
		{
			return -1011437738;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CShakeConf>.Enumerator enumerator = ((CCameraShake)(this)).CameraShakeConf.GetEnumerator();
				try
				{
					CShakeConf cShakeConf = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CShakeConf current = enumerator.Current;
								if (current == null)
								{
									cShakeConf = current;
									num = 1;
								}
								else
								{
									cShakeConf = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((CShakeConf)(cShakeConf)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								break;
							case 2:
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CShakeConf>.Enumerator enumerator = ((CCameraShake)(this)).CameraShakeConf.GetEnumerator();
				try
				{
					CShakeConf cShakeConf = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								((CShakeConf)(cShakeConf)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								break;
							default:
							{
								CShakeConf current = enumerator.Current;
								if (current == null)
								{
									cShakeConf = current;
									num = 1;
								}
								else
								{
									cShakeConf = current;
									num = 3;
								}
								continue;
							}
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
			array[1] = ((CCameraShake)(this)).Id.ToString();
			array[2] = ",CameraShakeConf:";
			array[3] = StringUtil.CollectionToString((IEnumerable<CShakeConf>)(((CCameraShake)(this)).CameraShakeConf));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
