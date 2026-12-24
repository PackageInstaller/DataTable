namespace cfg.News
{
	[Serializable]
	[Name("", 0)]
	public sealed class CNews : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private NewsType __Type;

		[fsSerializeAs("Pic")]
		[LubanName("Pic")]
		private string __Pic;

		[fsSerializeAs("Title")]
		[LubanName("Title")]
		private int __Title;

		[fsSerializeAs("SubTitle")]
		[LubanName("SubTitle")]
		private int __SubTitle;

		[fsSerializeAs("Style")]
		[LubanName("Style")]
		private NewsStyle __Style;

		[fsSerializeAs("Content")]
		[LubanName("Content")]
		private int __Content;

		[fsSerializeAs("Like")]
		[LubanName("Like")]
		private int __Like;

		[fsSerializeAs("Favorite")]
		[LubanName("Favorite")]
		private int __Favorite;

		[fsSerializeAs("Condition")]
		[LubanName("Condition")]
		private NewsConditionBase __Condition;

		public const int __ID__ = 1288490747;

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

		public NewsType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public string Pic
		{
			get
			{
				return __Pic;
			}
			set
			{
				__Pic = value;
			}
		}

		public int Title
		{
			get
			{
				return __Title;
			}
			set
			{
				__Title = value;
			}
		}

		public int SubTitle
		{
			get
			{
				return __SubTitle;
			}
			set
			{
				__SubTitle = value;
			}
		}

		public NewsStyle Style
		{
			get
			{
				return __Style;
			}
			set
			{
				__Style = value;
			}
		}

		public int Content
		{
			get
			{
				return __Content;
			}
			set
			{
				__Content = value;
			}
		}

		public int Like
		{
			get
			{
				return __Like;
			}
			set
			{
				__Like = value;
			}
		}

		public int Favorite
		{
			get
			{
				return __Favorite;
			}
			set
			{
				__Favorite = value;
			}
		}

		public NewsConditionBase Condition
		{
			get
			{
				return __Condition;
			}
			set
			{
				__Condition = value;
			}
		}

		public CNews(ByteBuf _buf)
		{
			((CNews)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Type = (NewsType)(((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Pic = (string)(((ByteBuf)(_buf)).ReadString());
			((CNews)(this)).Title = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).SubTitle = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Style = (NewsStyle)(((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Content = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Like = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Favorite = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Condition = (NewsConditionBase)(NewsConditionBase.DeserializeNewsConditionBase((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CNews)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Type = (NewsType)(((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Pic = (string)(((ByteBuf)(_buf)).ReadString());
			((CNews)(this)).Title = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).SubTitle = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Style = (NewsStyle)(((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Content = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Like = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Favorite = (((ByteBuf)(_buf)).ReadInt());
			((CNews)(this)).Condition = (NewsConditionBase)(NewsConditionBase.DeserializeNewsConditionBase((ByteBuf)(_buf)));
		}

		public static CNews DeserializeCNews(ByteBuf _buf)
		{
			return new CNews(_buf);
		}

		public override int GetTypeId()
		{
			return 1288490747;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 1;
			NewsConditionBase newsConditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((NewsConditionBase)(newsConditionBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				NewsConditionBase newsConditionBase2 = ((CNews)(this)).Condition;
				if (newsConditionBase2 == null)
				{
					newsConditionBase = newsConditionBase2;
					num = 0;
				}
				else
				{
					newsConditionBase = newsConditionBase2;
					num = 2;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 1;
			NewsConditionBase newsConditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((NewsConditionBase)(newsConditionBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				NewsConditionBase newsConditionBase2 = ((CNews)(this)).Condition;
				if (newsConditionBase2 == null)
				{
					newsConditionBase = newsConditionBase2;
					num = 2;
				}
				else
				{
					newsConditionBase = newsConditionBase2;
					num = 0;
				}
			}
		}

		public override string ToString()
		{
			int num = 0;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			NewsConditionBase newsConditionBase = default;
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
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = newsConditionBase.ToString();
					goto IL_023e;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_023e;
				case 1:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[20] = ",}";
						return string.Concat(array);
					}
					IL_023e:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 1;
					continue;
				}
				string[] array8 = new string[21];
				array8[0] = "{ ID:";
				array8[1] = ((CNews)(this)).ID.ToString();
				array8[2] = ",Type:";
				array8[3] = ((CNews)(this)).Type.ToString();
				array8[4] = ",Pic:";
				array8[5] = ((CNews)(this)).Pic;
				array8[6] = ",Title:";
				array8[7] = ((CNews)(this)).Title.ToString();
				array8[8] = ",SubTitle:";
				array8[9] = ((CNews)(this)).SubTitle.ToString();
				array8[10] = ",Style:";
				array8[11] = ((CNews)(this)).Style.ToString();
				array8[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Content:";
				array8[13] = ((CNews)(this)).Content.ToString();
				array8[14] = ",Like:";
				array8[ExprUtility.Xor((2145438344), (2145438343))] = ((CNews)(this)).Like.ToString();
				array8[16] = ",Favorite:";
				array8[17] = ((CNews)(this)).Favorite.ToString();
				array8[18] = ",Condition:";
				int num5 = 19;
				NewsConditionBase newsConditionBase2 = ((CNews)(this)).Condition;
				if (newsConditionBase2 == null)
				{
					newsConditionBase = newsConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
				else
				{
					newsConditionBase = newsConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
