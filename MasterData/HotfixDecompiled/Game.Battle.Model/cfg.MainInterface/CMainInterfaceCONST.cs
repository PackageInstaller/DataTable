namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMainInterfaceCONST : BeanBase
	{
		[fsSerializeAs("CharacterPassingLimit")]
		[LubanName("CharacterPassingLimit")]
		private int __CharacterPassingLimit;

		[fsSerializeAs("DayTimeToNight")]
		[LubanName("DayTimeToNight")]
		private int __DayTimeToNight;

		[fsSerializeAs("NightTimeToDay")]
		[LubanName("NightTimeToDay")]
		private int __NightTimeToDay;

		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("DisplayInAnim")]
		[LubanName("DisplayInAnim")]
		private string __DisplayInAnim;

		[fsSerializeAs("DisplayIdleAnim")]
		[LubanName("DisplayIdleAnim")]
		private string __DisplayIdleAnim;

		[fsSerializeAs("DisplayOutAnim")]
		[LubanName("DisplayOutAnim")]
		private string __DisplayOutAnim;

		[fsSerializeAs("DisplayTouchExtraLength")]
		[LubanName("DisplayTouchExtraLength")]
		private float __DisplayTouchExtraLength;

		[fsSerializeAs("AvatarDisplayIdleLength")]
		[LubanName("AvatarDisplayIdleLength")]
		private float __AvatarDisplayIdleLength;

		[fsSerializeAs("TouchLiveCharacterTips")]
		[LubanName("TouchLiveCharacterTips")]
		private int __TouchLiveCharacterTips;

		public const int __ID__ = 1756595672;

		public int CharacterPassingLimit
		{
			get
			{
				return __CharacterPassingLimit;
			}
			set
			{
				__CharacterPassingLimit = value;
			}
		}

		public int DayTimeToNight
		{
			get
			{
				return __DayTimeToNight;
			}
			set
			{
				__DayTimeToNight = value;
			}
		}

		public int NightTimeToDay
		{
			get
			{
				return __NightTimeToDay;
			}
			set
			{
				__NightTimeToDay = value;
			}
		}

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public string DisplayInAnim
		{
			get
			{
				return __DisplayInAnim;
			}
			set
			{
				__DisplayInAnim = value;
			}
		}

		public string DisplayIdleAnim
		{
			get
			{
				return __DisplayIdleAnim;
			}
			set
			{
				__DisplayIdleAnim = value;
			}
		}

		public string DisplayOutAnim
		{
			get
			{
				return __DisplayOutAnim;
			}
			set
			{
				__DisplayOutAnim = value;
			}
		}

		public float DisplayTouchExtraLength
		{
			get
			{
				return __DisplayTouchExtraLength;
			}
			set
			{
				__DisplayTouchExtraLength = value;
			}
		}

		public float AvatarDisplayIdleLength
		{
			get
			{
				return __AvatarDisplayIdleLength;
			}
			set
			{
				__AvatarDisplayIdleLength = value;
			}
		}

		public int TouchLiveCharacterTips
		{
			get
			{
				return __TouchLiveCharacterTips;
			}
			set
			{
				__TouchLiveCharacterTips = value;
			}
		}

		public CMainInterfaceCONST(ByteBuf _buf)
		{
			((CMainInterfaceCONST)(this)).CharacterPassingLimit = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).DayTimeToNight = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).NightTimeToDay = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).DisplayInAnim = (string)(((ByteBuf)(_buf)).ReadString());
			((CMainInterfaceCONST)(this)).DisplayIdleAnim = (string)(((ByteBuf)(_buf)).ReadString());
			((CMainInterfaceCONST)(this)).DisplayOutAnim = (string)(((ByteBuf)(_buf)).ReadString());
			((CMainInterfaceCONST)(this)).DisplayTouchExtraLength = (((ByteBuf)(_buf)).ReadFloat());
			((CMainInterfaceCONST)(this)).AvatarDisplayIdleLength = (((ByteBuf)(_buf)).ReadFloat());
			((CMainInterfaceCONST)(this)).TouchLiveCharacterTips = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CMainInterfaceCONST)(this)).CharacterPassingLimit = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).DayTimeToNight = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).NightTimeToDay = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((CMainInterfaceCONST)(this)).DisplayInAnim = (string)(((ByteBuf)(_buf)).ReadString());
			((CMainInterfaceCONST)(this)).DisplayIdleAnim = (string)(((ByteBuf)(_buf)).ReadString());
			((CMainInterfaceCONST)(this)).DisplayOutAnim = (string)(((ByteBuf)(_buf)).ReadString());
			((CMainInterfaceCONST)(this)).DisplayTouchExtraLength = (((ByteBuf)(_buf)).ReadFloat());
			((CMainInterfaceCONST)(this)).AvatarDisplayIdleLength = (((ByteBuf)(_buf)).ReadFloat());
			((CMainInterfaceCONST)(this)).TouchLiveCharacterTips = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CMainInterfaceCONST DeserializeCMainInterfaceCONST(ByteBuf _buf)
		{
			return new CMainInterfaceCONST(_buf);
		}

		public override int GetTypeId()
		{
			return 1756595672;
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
			array[0] = "{ CharacterPassingLimit:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CMainInterfaceCONST)(this)).CharacterPassingLimit.ToString();
			array[2] = ",DayTimeToNight:";
			array[3] = ((CMainInterfaceCONST)(this)).DayTimeToNight.ToString();
			array[4] = ",NightTimeToDay:";
			array[5] = ((CMainInterfaceCONST)(this)).NightTimeToDay.ToString();
			array[6] = ",StoryID:";
			array[7] = ((CMainInterfaceCONST)(this)).StoryID.ToString();
			array[8] = ",DisplayInAnim:";
			array[9] = ((CMainInterfaceCONST)(this)).DisplayInAnim;
			array[10] = ",DisplayIdleAnim:";
			array[11] = ((CMainInterfaceCONST)(this)).DisplayIdleAnim;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",DisplayOutAnim:";
			array[13] = ((CMainInterfaceCONST)(this)).DisplayOutAnim;
			array[14] = ",DisplayTouchExtraLength:";
			array[0x7FE0CA88 ^ 2145438343] = ((CMainInterfaceCONST)(this)).DisplayTouchExtraLength.ToString();
			array[16] = ",AvatarDisplayIdleLength:";
			array[17] = ((CMainInterfaceCONST)(this)).AvatarDisplayIdleLength.ToString();
			array[18] = ",TouchLiveCharacterTips:";
			array[19] = ((CMainInterfaceCONST)(this)).TouchLiveCharacterTips.ToString();
			array[20] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
