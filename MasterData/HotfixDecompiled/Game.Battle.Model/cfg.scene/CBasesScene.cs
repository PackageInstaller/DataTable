namespace cfg.scene
{
	[Serializable]
	public abstract class CBasesScene : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("scene_reskey")]
		[LubanName("scene_reskey")]
		private string __scene_reskey;

		[fsSerializeAs("additive_scene_reskeys")]
		[LubanName("additive_scene_reskeys")]
		private string[] __additive_scene_reskeys;

		[fsSerializeAs("isDestoryImmediately")]
		[LubanName("isDestoryImmediately")]
		private bool __isDestoryImmediately;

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

		public string SceneReskey
		{
			get
			{
				return __scene_reskey;
			}
			set
			{
				__scene_reskey = value;
			}
		}

		public string[] AdditiveSceneReskeys
		{
			get
			{
				return __additive_scene_reskeys;
			}
			set
			{
				__additive_scene_reskeys = value;
			}
		}

		public bool IsDestoryImmediately
		{
			get
			{
				return __isDestoryImmediately;
			}
			set
			{
				__isDestoryImmediately = value;
			}
		}

		public CBasesScene(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string text = ((ByteBuf)(_buf)).ReadString();
					((CBasesScene)(this)).AdditiveSceneReskeys[num3] = text;
					num3 += 1;
					goto IL_0060;
				}
				case 0:
					num = ((num3 >= num2) ? 2 : 1);
					break;
				default:
					base..ctor();
					((CBasesScene)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CBasesScene)(this)).SceneReskey = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBasesScene)(this)).AdditiveSceneReskeys = (new string[num2]);
					num3 = 0;
					goto IL_0060;
				case 2:
					{
						((CBasesScene)(this)).IsDestoryImmediately = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0060:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num3 >= num2) ? 2 : 1);
					break;
				case 1:
				{
					string text = ((ByteBuf)(_buf)).ReadString();
					((CBasesScene)(this)).AdditiveSceneReskeys[num3] = text;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002e;
				}
				default:
					((CBasesScene)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CBasesScene)(this)).SceneReskey = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBasesScene)(this)).AdditiveSceneReskeys = (new string[num2]);
					num3 = 0;
					goto IL_002e;
				case 2:
					{
						((CBasesScene)(this)).IsDestoryImmediately = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_002e:
					num = 0;
					break;
				}
			}
		}

		public static CBasesScene DeserializeCBasesScene(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return new GameScene(_buf);
				case 4:
					return new StoryScene(_buf);
				case 3:
					return new SystemScene(_buf);
				case 2:
					if (num2 == 2070593819)
					{
						num = 3;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				case 0:
					num = ((num2 == 1949749432) ? 1 : 2);
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 == 1183961945) ? 4 : 0);
					break;
				}
			}
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((CBasesScene)(this)).Id.ToString();
			array[2] = ",SceneReskey:";
			array[3] = ((CBasesScene)(this)).SceneReskey;
			array[4] = ",AdditiveSceneReskeys:";
			array[5] = StringUtil.CollectionToString((IEnumerable<string>)(((CBasesScene)(this)).AdditiveSceneReskeys));
			array[6] = ",IsDestoryImmediately:";
			array[7] = ((CBasesScene)(this)).IsDestoryImmediately.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
