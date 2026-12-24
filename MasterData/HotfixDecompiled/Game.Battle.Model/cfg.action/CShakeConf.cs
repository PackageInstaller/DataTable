namespace cfg.action
{
	[Serializable]
	public sealed class CShakeConf : BeanBase
	{
		[fsSerializeAs("duration")]
		[LubanName("duration")]
		private float __duration;

		[fsSerializeAs("dampDuration")]
		[LubanName("dampDuration")]
		private float __dampDuration;

		[fsSerializeAs("x_offset")]
		[LubanName("x_offset")]
		private float __x_offset;

		[fsSerializeAs("y_offset")]
		[LubanName("y_offset")]
		private float __y_offset;

		[fsSerializeAs("z_offset")]
		[LubanName("z_offset")]
		private float __z_offset;

		[fsSerializeAs("x_Rotoffset")]
		[LubanName("x_Rotoffset")]
		private float __x_Rotoffset;

		[fsSerializeAs("y_Rotoffset")]
		[LubanName("y_Rotoffset")]
		private float __y_Rotoffset;

		[fsSerializeAs("z_Rotoffset")]
		[LubanName("z_Rotoffset")]
		private float __z_Rotoffset;

		[fsSerializeAs("profile")]
		[LubanName("profile")]
		private string __profile;

		[fsSerializeAs("enableVCams")]
		[LubanName("enableVCams")]
		private ECameraTemplateType[] __enableVCams;

		public const int __ID__ = -1647575809;

		public float Duration
		{
			get
			{
				return __duration;
			}
			set
			{
				__duration = value;
			}
		}

		public float DampDuration
		{
			get
			{
				return __dampDuration;
			}
			set
			{
				__dampDuration = value;
			}
		}

		public float XOffset
		{
			get
			{
				return __x_offset;
			}
			set
			{
				__x_offset = value;
			}
		}

		public float YOffset
		{
			get
			{
				return __y_offset;
			}
			set
			{
				__y_offset = value;
			}
		}

		public float ZOffset
		{
			get
			{
				return __z_offset;
			}
			set
			{
				__z_offset = value;
			}
		}

		public float XRotoffset
		{
			get
			{
				return __x_Rotoffset;
			}
			set
			{
				__x_Rotoffset = value;
			}
		}

		public float YRotoffset
		{
			get
			{
				return __y_Rotoffset;
			}
			set
			{
				__y_Rotoffset = value;
			}
		}

		public float ZRotoffset
		{
			get
			{
				return __z_Rotoffset;
			}
			set
			{
				__z_Rotoffset = value;
			}
		}

		public string Profile
		{
			get
			{
				return __profile;
			}
			set
			{
				__profile = value;
			}
		}

		public ECameraTemplateType[] EnableVCams
		{
			get
			{
				return __enableVCams;
			}
			set
			{
				__enableVCams = value;
			}
		}

		public CShakeConf(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					ECameraTemplateType eCameraTemplateType = (ECameraTemplateType)((ByteBuf)(_buf)).ReadInt();
					((CShakeConf)(this)).EnableVCams[num3] = eCameraTemplateType;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					((CShakeConf)(this)).Duration = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).DampDuration = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).XOffset = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).YOffset = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).ZOffset = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).XRotoffset = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).YRotoffset = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).ZRotoffset = (((ByteBuf)(_buf)).ReadFloat());
					((CShakeConf)(this)).Profile = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CShakeConf)(this)).EnableVCams = (new ECameraTemplateType[num2]);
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
						goto __obf_state_1888_default;
			__obf_state_1888_0:
				{
					ECameraTemplateType eCameraTemplateType = (ECameraTemplateType)((ByteBuf)(_buf)).ReadInt();
					((CShakeConf)(this)).EnableVCams[num2] = eCameraTemplateType;
					num2 += 1;
					goto IL_002a;
				}
			__obf_state_1888_default:
				((CShakeConf)(this)).Duration = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).DampDuration = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).XOffset = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).YOffset = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).ZOffset = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).XRotoffset = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).YRotoffset = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).ZRotoffset = (((ByteBuf)(_buf)).ReadFloat());
				((CShakeConf)(this)).Profile = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CShakeConf)(this)).EnableVCams = (new ECameraTemplateType[num3]);
				num2 = 0;
				goto IL_002a;
			__obf_state_1888_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1888_0;
					}
					return;
				}
			IL_002a:
				goto __obf_state_1888_2;


		}

		public static CShakeConf DeserializeCShakeConf(ByteBuf _buf)
		{
			return new CShakeConf(_buf);
		}

		public override int GetTypeId()
		{
			return -1647575809;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-225272162), (225272183))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Duration:";
			array[1] = ((CShakeConf)(this)).Duration.ToString();
			array[2] = ",DampDuration:";
			array[3] = ((CShakeConf)(this)).DampDuration.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",XOffset:";
			array[5] = ((CShakeConf)(this)).XOffset.ToString();
			array[6] = ",YOffset:";
			array[7] = ((CShakeConf)(this)).YOffset.ToString();
			array[8] = ",ZOffset:";
			array[9] = ((CShakeConf)(this)).ZOffset.ToString();
			array[10] = ",XRotoffset:";
			array[11] = ((CShakeConf)(this)).XRotoffset.ToString();
			array[12] = ",YRotoffset:";
			array[13] = ((CShakeConf)(this)).YRotoffset.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",ZRotoffset:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CShakeConf)(this)).ZRotoffset.ToString();
			array[16] = ",Profile:";
			array[17] = ((CShakeConf)(this)).Profile;
			array[18] = ",EnableVCams:";
			array[ExprUtility.Add((-603827156), (603827175))] = StringUtil.CollectionToString((IEnumerable<ECameraTemplateType>)(((CShakeConf)(this)).EnableVCams));
			array[20] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
