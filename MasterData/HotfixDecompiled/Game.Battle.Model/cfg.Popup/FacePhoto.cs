namespace cfg.Popup
{
	[Serializable]
	[Name("", 0)]
	public sealed class FacePhoto : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("GroupID")]
		[LubanName("GroupID")]
		private int __GroupID;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private int __type;

		[fsSerializeAs("begin_time")]
		[LubanName("begin_time")]
		private long? __begin_time;

		[fsSerializeAs("end_time")]
		[LubanName("end_time")]
		private long? __end_time;

		[fsSerializeAs("role_login_begin")]
		[LubanName("role_login_begin")]
		private int __role_login_begin;

		[fsSerializeAs("role_login_end")]
		[LubanName("role_login_end")]
		private int __role_login_end;

		[fsSerializeAs("canshu")]
		[LubanName("canshu")]
		private string __canshu;

		[fsSerializeAs("mainHeading")]
		[LubanName("mainHeading")]
		private int __mainHeading;

		[fsSerializeAs("explanatoryTxt")]
		[LubanName("explanatoryTxt")]
		private int __explanatoryTxt;

		[fsSerializeAs("txt_Num")]
		[LubanName("txt_Num")]
		private int __txt_Num;

		[fsSerializeAs("skipID")]
		[LubanName("skipID")]
		private int __skipID;

		[fsSerializeAs("skipLink")]
		[LubanName("skipLink")]
		private string __skipLink;

		[fsSerializeAs("skipParameter")]
		[LubanName("skipParameter")]
		private int __skipParameter;

		[fsSerializeAs("priority")]
		[LubanName("priority")]
		private int __priority;

		[fsSerializeAs("btnImage")]
		[LubanName("btnImage")]
		private string __btnImage;

		[fsSerializeAs("prefab")]
		[LubanName("prefab")]
		private string __prefab;

		[fsSerializeAs("activityStyle")]
		[LubanName("activityStyle")]
		private int __activityStyle;

		public const int __ID__ = -142434605;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int GroupID
		{
			get
			{
				return __GroupID;
			}
			set
			{
				__GroupID = value;
			}
		}

		public int Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public long? BeginTime
		{
			get
			{
				return __begin_time;
			}
			set
			{
				__begin_time = value;
			}
		}

		public long? EndTime
		{
			get
			{
				return __end_time;
			}
			set
			{
				__end_time = value;
			}
		}

		public int RoleLoginBegin
		{
			get
			{
				return __role_login_begin;
			}
			set
			{
				__role_login_begin = value;
			}
		}

		public int RoleLoginEnd
		{
			get
			{
				return __role_login_end;
			}
			set
			{
				__role_login_end = value;
			}
		}

		public string Canshu
		{
			get
			{
				return __canshu;
			}
			set
			{
				__canshu = value;
			}
		}

		public int MainHeading
		{
			get
			{
				return __mainHeading;
			}
			set
			{
				__mainHeading = value;
			}
		}

		public int ExplanatoryTxt
		{
			get
			{
				return __explanatoryTxt;
			}
			set
			{
				__explanatoryTxt = value;
			}
		}

		public int TxtNum
		{
			get
			{
				return __txt_Num;
			}
			set
			{
				__txt_Num = value;
			}
		}

		public int SkipID
		{
			get
			{
				return __skipID;
			}
			set
			{
				__skipID = value;
			}
		}

		public string SkipLink
		{
			get
			{
				return __skipLink;
			}
			set
			{
				__skipLink = value;
			}
		}

		public int SkipParameter
		{
			get
			{
				return __skipParameter;
			}
			set
			{
				__skipParameter = value;
			}
		}

		public int Priority
		{
			get
			{
				return __priority;
			}
			set
			{
				__priority = value;
			}
		}

		public string BtnImage
		{
			get
			{
				return __btnImage;
			}
			set
			{
				__btnImage = value;
			}
		}

		public string Prefab
		{
			get
			{
				return __prefab;
			}
			set
			{
				__prefab = value;
			}
		}

		public int ActivityStyle
		{
			get
			{
				return __activityStyle;
			}
			set
			{
				__activityStyle = value;
			}
		}

		public FacePhoto(ByteBuf _buf)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 6:
					((cfg.Popup.FacePhoto)(this)).BeginTime = (((ByteBuf)(_buf)).ReadLong());
					goto IL_00e7;
				case 0:
					num = (((ByteBuf)(_buf)).ReadBool() ? 4 : 2);
					break;
				default:
					base..ctor();
					((cfg.Popup.FacePhoto)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Popup.FacePhoto)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Popup.FacePhoto)(this)).Type = (((ByteBuf)(_buf)).ReadInt());
					num = (((ByteBuf)(_buf)).ReadBool() ? 6 : 5);
					break;
				case 5:
					((cfg.Popup.FacePhoto)(this)).BeginTime = (null);
					goto IL_00e7;
				case 4:
					((cfg.Popup.FacePhoto)(this)).EndTime = (((ByteBuf)(_buf)).ReadLong());
					goto IL_0125;
				case 2:
					((cfg.Popup.FacePhoto)(this)).EndTime = (null);
					goto IL_0125;
				case 1:
					{
						((cfg.Popup.FacePhoto)(this)).RoleLoginBegin = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).RoleLoginEnd = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).Canshu = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).MainHeading = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).ExplanatoryTxt = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).TxtNum = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).SkipID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).SkipLink = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).SkipParameter = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).BtnImage = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).Prefab = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).ActivityStyle = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0125:
					num = 1;
					break;
					IL_00e7:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.Popup.FacePhoto)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Popup.FacePhoto)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Popup.FacePhoto)(this)).Type = (((ByteBuf)(_buf)).ReadInt());
					num = (((ByteBuf)(_buf)).ReadBool() ? 4 : 1);
					break;
				case 3:
					((cfg.Popup.FacePhoto)(this)).EndTime = (null);
					goto IL_0099;
				case 2:
					((cfg.Popup.FacePhoto)(this)).EndTime = (((ByteBuf)(_buf)).ReadLong());
					goto IL_0099;
				case 4:
					((cfg.Popup.FacePhoto)(this)).BeginTime = (((ByteBuf)(_buf)).ReadLong());
					goto IL_0083;
				case 1:
					((cfg.Popup.FacePhoto)(this)).BeginTime = (null);
					goto IL_0083;
				case 6:
					num = (((ByteBuf)(_buf)).ReadBool() ? 2 : 3);
					break;
				case 0:
					{
						((cfg.Popup.FacePhoto)(this)).RoleLoginBegin = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).RoleLoginEnd = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).Canshu = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).MainHeading = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).ExplanatoryTxt = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).TxtNum = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).SkipID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).SkipLink = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).SkipParameter = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Popup.FacePhoto)(this)).BtnImage = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).Prefab = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Popup.FacePhoto)(this)).ActivityStyle = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0099:
					num = 0;
					break;
					IL_0083:
					num = 6;
					break;
				}
			}
		}

		public static FacePhoto DeserializeFacePhoto(ByteBuf _buf)
		{
			return new FacePhoto(_buf);
		}

		public override int GetTypeId()
		{
			return -142434605;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[37];
			array[0] = "{ ID:";
			array[1] = ((cfg.Popup.FacePhoto)(this)).ID.ToString();
			array[2] = ",GroupID:";
			array[3] = ((cfg.Popup.FacePhoto)(this)).GroupID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Type:";
			array[5] = ((cfg.Popup.FacePhoto)(this)).Type.ToString();
			array[6] = ",BeginTime:";
			array[7] = ((cfg.Popup.FacePhoto)(this)).BeginTime.ToString();
			array[8] = ",EndTime:";
			array[9] = ((cfg.Popup.FacePhoto)(this)).EndTime.ToString();
			array[10] = ",RoleLoginBegin:";
			array[11] = ((cfg.Popup.FacePhoto)(this)).RoleLoginBegin.ToString();
			array[12] = ",RoleLoginEnd:";
			array[13] = ((cfg.Popup.FacePhoto)(this)).RoleLoginEnd.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",Canshu:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.Popup.FacePhoto)(this)).Canshu;
			array[16] = ",MainHeading:";
			array[17] = ((cfg.Popup.FacePhoto)(this)).MainHeading.ToString();
			array[18] = ",ExplanatoryTxt:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((cfg.Popup.FacePhoto)(this)).ExplanatoryTxt.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",TxtNum:";
			array[21] = ((cfg.Popup.FacePhoto)(this)).TxtNum.ToString();
			array[22] = ",SkipID:";
			array[23] = ((cfg.Popup.FacePhoto)(this)).SkipID.ToString();
			array[24] = ",SkipLink:";
			array[25] = ((cfg.Popup.FacePhoto)(this)).SkipLink;
			array[26] = ",SkipParameter:";
			array[0x663CB294 ^ 1715253903] = ((cfg.Popup.FacePhoto)(this)).SkipParameter.ToString();
			array[28] = ",Priority:";
			array[29] = ((cfg.Popup.FacePhoto)(this)).Priority.ToString();
			array[0x23965891 ^ 597055631] = ",BtnImage:";
			array[31] = ((cfg.Popup.FacePhoto)(this)).BtnImage;
			array[32] = ",Prefab:";
			array[33] = ((cfg.Popup.FacePhoto)(this)).Prefab;
			array[34] = ",ActivityStyle:";
			array[ExprUtility.Multiply((-1468429859), (1466438143))] = ((cfg.Popup.FacePhoto)(this)).ActivityStyle.ToString();
			array[36] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
