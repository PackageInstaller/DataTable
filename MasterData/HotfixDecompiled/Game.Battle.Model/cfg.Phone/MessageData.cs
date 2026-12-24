namespace cfg.Phone
{
	[Serializable]
	[Name("消息数据", 0)]
	public sealed class MessageData : BeanBase
	{
		[fsSerializeAs("MessageCondition")]
		[LubanName("MessageCondition")]
		private cfg.LogicCondition.ConditionBase __MessageCondition;

		[fsSerializeAs("Value")]
		[LubanName("Value")]
		private MessageDataBase __Value;

		public const int __ID__ = -2034487407;

		public cfg.LogicCondition.ConditionBase MessageCondition
		{
			get
			{
				return __MessageCondition;
			}
			set
			{
				__MessageCondition = value;
			}
		}

		public MessageDataBase Value
		{
			get
			{
				return __Value;
			}
			set
			{
				__Value = value;
			}
		}

		public MessageData(ByteBuf _buf)
		{
			((MessageData)(this)).MessageCondition = (cfg.LogicCondition.ConditionBase)(cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf)));
			((MessageData)(this)).Value = (MessageDataBase)(MessageDataBase.DeserializeMessageDataBase((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((MessageData)(this)).MessageCondition = (cfg.LogicCondition.ConditionBase)(cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf)));
			((MessageData)(this)).Value = (MessageDataBase)(MessageDataBase.DeserializeMessageDataBase((ByteBuf)(_buf)));
		}

		public static MessageData DeserializeMessageData(ByteBuf _buf)
		{
			return new MessageData(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1792608646), (-241878761));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 3;
			cfg.LogicCondition.ConditionBase conditionBase2 = default;
			MessageDataBase messageDataBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((cfg.LogicCondition.ConditionBase)(conditionBase2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 5;
				case 4:
					return;
				case 0:
				{
					MessageDataBase messageDataBase2 = ((MessageData)(this)).Value;
					if (messageDataBase2 == null)
					{
						messageDataBase = messageDataBase2;
						num = 4;
					}
					else
					{
						messageDataBase = messageDataBase2;
						num = 2;
					}
					break;
				}
				case 5:
					num = 0;
					break;
				default:
				{
					cfg.LogicCondition.ConditionBase conditionBase = ((MessageData)(this)).MessageCondition;
					if (conditionBase == null)
					{
						conditionBase2 = conditionBase;
						num = 5;
					}
					else
					{
						conditionBase2 = conditionBase;
						num = 1;
					}
					break;
				}
				case 2:
					((MessageDataBase)(messageDataBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 3;
			cfg.LogicCondition.ConditionBase conditionBase = default;
			MessageDataBase messageDataBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((cfg.LogicCondition.ConditionBase)(conditionBase)).TranslateText((Func<string, string, string>)(translator));
					goto case 1;
				case 1:
					num = 5;
					break;
				case 0:
					return;
				default:
				{
					cfg.LogicCondition.ConditionBase conditionBase2 = ((MessageData)(this)).MessageCondition;
					if (conditionBase2 == null)
					{
						conditionBase = conditionBase2;
						num = 1;
					}
					else
					{
						conditionBase = conditionBase2;
						num = 2;
					}
					break;
				}
				case 5:
				{
					MessageDataBase messageDataBase2 = ((MessageData)(this)).Value;
					if (messageDataBase2 == null)
					{
						messageDataBase = messageDataBase2;
						num = 0;
					}
					else
					{
						messageDataBase = messageDataBase2;
						num = 4;
					}
					break;
				}
				case 4:
					((MessageDataBase)(messageDataBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
			}
		}

		public override string ToString()
		{
			int num = 4;
			string[] array12 = default;
			string[] array14 = default;
			int num8 = default;
			MessageDataBase messageDataBase = default;
			string[] array9 = default;
			string[] array8 = default;
			int num5 = default;
			object obj3 = default;
			cfg.LogicCondition.ConditionBase conditionBase = default;
			int num4 = default;
			string[] array7 = default;
			string[] array5 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array11;
				string[] array13;
				int num7;
				object obj4;
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 5:
					array11 = array12;
					array13 = array14;
					num7 = num8;
					obj4 = messageDataBase.ToString();
					goto IL_012a;
				case 0:
				{
					string[] array15 = array9;
					array8[num5] = (string)obj3;
					array15[2] = ",Value:";
					int num9 = 3;
					MessageDataBase messageDataBase2 = ((MessageData)(this)).Value;
					if (messageDataBase2 == null)
					{
						messageDataBase = messageDataBase2;
						num8 = num9;
						array14 = array15;
						array12 = array15;
						num = 1;
					}
					else
					{
						messageDataBase = messageDataBase2;
						num8 = num9;
						array14 = array15;
						array12 = array15;
						num = 5;
					}
					break;
				}
				case 1:
					array11 = array12;
					array13 = array14;
					num7 = num8;
					obj4 = null;
					goto IL_012a;
				default:
				{
					string[] array10 = new string[5];
					array10[0] = "{ MessageCondition:";
					int num6 = 1;
					cfg.LogicCondition.ConditionBase conditionBase2 = ((MessageData)(this)).MessageCondition;
					if (conditionBase2 == null)
					{
						conditionBase = conditionBase2;
						num4 = num6;
						array7 = array10;
						array5 = array10;
						num = 3;
					}
					else
					{
						conditionBase = conditionBase2;
						num4 = num6;
						array7 = array10;
						array5 = array10;
						num = 2;
					}
					break;
				}
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00f1;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = conditionBase.ToString();
					goto IL_00f1;
				case 6:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[4] = ",}";
						return string.Concat(array);
					}
					IL_00f1:
					obj3 = obj2;
					num5 = num3;
					array8 = array6;
					array9 = array4;
					num = 0;
					break;
					IL_012a:
					obj = obj4;
					num2 = num7;
					array3 = array13;
					array2 = array11;
					num = 6;
					break;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
