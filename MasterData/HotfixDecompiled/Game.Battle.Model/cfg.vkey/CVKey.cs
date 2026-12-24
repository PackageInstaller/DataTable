namespace cfg.vkey
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVKey : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private EVKeyType __id;

		[fsSerializeAs("range")]
		[LubanName("range")]
		private IntMinMax __range;

		public const int __ID__ = -512454425;

		public EVKeyType Id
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

		public IntMinMax Range
		{
			get
			{
				return __range;
			}
			set
			{
				__range = value;
			}
		}

		public CVKey(ByteBuf _buf)
		{
			((CVKey)(this)).Id = (EVKeyType)(((ByteBuf)(_buf)).ReadInt());
			((CVKey)(this)).Range = (IntMinMax)(IntMinMax.DeserializeIntMinMax((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CVKey)(this)).Id = (EVKeyType)(((ByteBuf)(_buf)).ReadInt());
			((CVKey)(this)).Range = (IntMinMax)(IntMinMax.DeserializeIntMinMax((ByteBuf)(_buf)));
		}

		public static CVKey DeserializeCVKey(ByteBuf _buf)
		{
			return new CVKey(_buf);
		}

		public override int GetTypeId()
		{
			return -512454425;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 1;
			IntMinMax intMinMax = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((IntMinMax)(intMinMax)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				IntMinMax intMinMax2 = ((CVKey)(this)).Range;
				if (intMinMax2 == null)
				{
					intMinMax = intMinMax2;
					num = 0;
				}
				else
				{
					intMinMax = intMinMax2;
					num = 2;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 2;
			IntMinMax intMinMax = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((IntMinMax)(intMinMax)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				IntMinMax intMinMax2 = ((CVKey)(this)).Range;
				if (intMinMax2 == null)
				{
					intMinMax = intMinMax2;
					num = 0;
				}
				else
				{
					intMinMax = intMinMax2;
					num = 1;
				}
			}
		}

		public override string ToString()
		{
			int num = 2;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			IntMinMax intMinMax = default;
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
					obj2 = intMinMax.ToString();
					goto IL_00c6;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00c6;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[4] = ",}";
						return string.Concat(array);
					}
					IL_00c6:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[5];
				array8[0] = "{ Id:";
				array8[1] = ((CVKey)(this)).Id.ToString();
				array8[2] = ",Range:";
				int num5 = 3;
				IntMinMax intMinMax2 = ((CVKey)(this)).Range;
				if (intMinMax2 == null)
				{
					intMinMax = intMinMax2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
				else
				{
					intMinMax = intMinMax2;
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
