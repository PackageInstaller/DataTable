namespace cfg.CommonEffect
{
	[Serializable]
	[Name("夜晚赛事", 0)]
	public sealed class NightBattle : CultivationEffectBase
	{
		[fsSerializeAs("NightKey")]
		[LubanName("NightKey")]
		private int __NightKey;

		[fsSerializeAs("DungeonFromWeek")]
		[LubanName("DungeonFromWeek")]
		private List<int> __DungeonFromWeek;

		[fsSerializeAs("RewardPoints")]
		[LubanName("RewardPoints")]
		private List<int> __RewardPoints;

		[fsSerializeAs("RewardFans")]
		[LubanName("RewardFans")]
		private List<int> __RewardFans;

		[fsSerializeAs("PressureMVP")]
		[LubanName("PressureMVP")]
		private List<int> __PressureMVP;

		[fsSerializeAs("PressureAppear")]
		[LubanName("PressureAppear")]
		private List<int> __PressureAppear;

		[fsSerializeAs("PressureAll")]
		[LubanName("PressureAll")]
		private List<int> __PressureAll;

		[fsSerializeAs("ShowTitleId")]
		[LubanName("ShowTitleId")]
		private int __ShowTitleId;

		[fsSerializeAs("ShowTxtId")]
		[LubanName("ShowTxtId")]
		private int __ShowTxtId;

		public const int __ID__ = -1402143906;

		public int NightKey
		{
			get
			{
				return __NightKey;
			}
			set
			{
				__NightKey = value;
			}
		}

		public List<int> DungeonFromWeek
		{
			get
			{
				return __DungeonFromWeek;
			}
			set
			{
				__DungeonFromWeek = value;
			}
		}

		public List<int> RewardPoints
		{
			get
			{
				return __RewardPoints;
			}
			set
			{
				__RewardPoints = value;
			}
		}

		public List<int> RewardFans
		{
			get
			{
				return __RewardFans;
			}
			set
			{
				__RewardFans = value;
			}
		}

		public List<int> PressureMVP
		{
			get
			{
				return __PressureMVP;
			}
			set
			{
				__PressureMVP = value;
			}
		}

		public List<int> PressureAppear
		{
			get
			{
				return __PressureAppear;
			}
			set
			{
				__PressureAppear = value;
			}
		}

		public List<int> PressureAll
		{
			get
			{
				return __PressureAll;
			}
			set
			{
				__PressureAll = value;
			}
		}

		public int ShowTitleId
		{
			get
			{
				return __ShowTitleId;
			}
			set
			{
				__ShowTitleId = value;
			}
		}

		public int ShowTxtId
		{
			get
			{
				return __ShowTxtId;
			}
			set
			{
				__ShowTxtId = value;
			}
		}

		public NightBattle(ByteBuf _buf)
		{
			int num = 2;
			int num7 = default;
			int num11 = default;
			int num6 = default;
			int num5 = default;
			int num10 = default;
			int num2 = default;
			int num8 = default;
			int num13 = default;
			int num12 = default;
			int num9 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((num7 >= num11) ? 4 : 16);
					break;
				case 14:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).RewardPoints = (List<int>)(new List<int>(num6));
					num5 = 0;
					goto IL_0484;
				default:
					base..ctor(_buf);
					((cfg.CommonEffect.NightBattle)(this)).NightKey = (((ByteBuf)(_buf)).ReadInt());
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).DungeonFromWeek = (List<int>)(new List<int>(num10));
					num2 = 0;
					goto IL_01d2;
				case 6:
					num = ((num2 >= num10) ? 14 : 13);
					break;
				case 16:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).PressureAll.Add(item3);
					num7 += 1;
					goto IL_038e;
				}
				case 7:
				{
					int item6 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).RewardFans.Add(item6);
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_036a;
				}
				case 5:
					num13 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).PressureMVP = (List<int>)(new List<int>(num13));
					num12 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0076;
				case 9:
				{
					int item5 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).PressureMVP.Add(item5);
					num12 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0076;
				}
				case 8:
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).RewardFans = (List<int>)(new List<int>(num9));
					num8 = 0;
					goto IL_036a;
				case 18:
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).PressureAll = (List<int>)(new List<int>(num11));
					num7 = 0;
					goto IL_038e;
				case 0:
					num = ((num12 < num13) ? 9 : 17);
					break;
				case 1:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).RewardPoints.Add(item4);
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0484;
				}
				case 11:
					num = ((num3 >= num4) ? 18 : 3);
					break;
				case 10:
					num = ((num8 >= num9) ? 5 : 7);
					break;
				case 12:
					num = ((num5 < num6) ? 1 : 8);
					break;
				case 17:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).PressureAppear = (List<int>)(new List<int>(num4));
					num3 = 0;
					goto IL_008b;
				case 3:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).PressureAppear.Add(item2);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_008b;
				}
				case 13:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).DungeonFromWeek.Add(item);
					num2 += 1;
					goto IL_01d2;
				}
				case 4:
					{
						((cfg.CommonEffect.NightBattle)(this)).ShowTitleId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.NightBattle)(this)).ShowTxtId = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_008b:
					num = 11;
					break;
					IL_038e:
					num = 15;
					break;
					IL_0484:
					num = 12;
					break;
					IL_01d2:
					num = 6;
					break;
					IL_0076:
					num = 0;
					break;
					IL_036a:
					num = 10;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num13 = default;
			int num12 = default;
			int num6 = default;
			int num7 = default;
			int num9 = default;
			int num8 = default;
			int num10 = default;
			int num4 = default;
			int num5 = default;
			int num11 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					num13 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).RewardPoints = (List<int>)(new List<int>(num13));
					num12 = 0;
					goto IL_0187;
				case 7:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).PressureAll = (List<int>)(new List<int>(num6));
					num7 = 0;
					goto IL_0441;
				case 10:
					num = ((num9 < num8) ? 11 : 2);
					break;
				case 6:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).PressureMVP.Add(item);
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005f;
				}
				case 9:
					num = ((num4 < num5) ? 0 : 7);
					break;
				case 11:
				{
					int item6 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).RewardFans.Add(item6);
					num9 += 1;
					goto IL_0459;
				}
				case 5:
				{
					int item5 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).RewardPoints.Add(item5);
					num12 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0187;
				}
				case 3:
					num = ((num12 >= num13) ? 8 : 5);
					break;
				case 0:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).PressureAppear.Add(item4);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_019f;
				}
				case 2:
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).PressureMVP = (List<int>)(new List<int>(num11));
					num10 = 0;
					goto IL_005f;
				case 4:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).DungeonFromWeek.Add(item3);
					num2 += 1;
					goto IL_0222;
				}
				default:
					((cfg.CommonEffect.NightBattle)(this)).NightKey = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).DungeonFromWeek = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_0222;
				case 16:
					num = ((num7 < num6) ? 17 : 13);
					break;
				case 17:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.NightBattle)(this)).PressureAll.Add(item2);
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0441;
				}
				case 12:
					num = ((num10 >= num11) ? 15 : 6);
					break;
				case 8:
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).RewardFans = (List<int>)(new List<int>(num8));
					num9 = 0;
					goto IL_0459;
				case 15:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.NightBattle)(this)).PressureAppear = (List<int>)(new List<int>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019f;
				case 14:
					num = ((num2 < num3) ? 4 : 18);
					break;
				case 13:
					{
						((cfg.CommonEffect.NightBattle)(this)).ShowTitleId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.NightBattle)(this)).ShowTxtId = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0441:
					num = 16;
					break;
					IL_005f:
					num = 12;
					break;
					IL_0222:
					num = 14;
					break;
					IL_019f:
					num = 9;
					break;
					IL_0187:
					num = 3;
					break;
					IL_0459:
					num = 10;
					break;
				}
			}
		}

		public static NightBattle DeserializeNightBattle(ByteBuf _buf)
		{
			return new NightBattle(_buf);
		}

		public override int GetTypeId()
		{
			return -1402143906;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ NightKey:";
			array[1] = ((cfg.CommonEffect.NightBattle)(this)).NightKey.ToString();
			array[2] = ",DungeonFromWeek:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.NightBattle)(this)).DungeonFromWeek));
			array[4] = ",RewardPoints:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.NightBattle)(this)).RewardPoints));
			array[6] = ",RewardFans:";
			array[7] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.NightBattle)(this)).RewardFans));
			array[8] = ",PressureMVP:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.NightBattle)(this)).PressureMVP));
			array[10] = ",PressureAppear:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.NightBattle)(this)).PressureAppear));
			array[12] = ",PressureAll:";
			array[13] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.NightBattle)(this)).PressureAll));
			array[14] = ",ShowTitleId:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.CommonEffect.NightBattle)(this)).ShowTitleId.ToString();
			array[16] = ",ShowTxtId:";
			array[17] = ((cfg.CommonEffect.NightBattle)(this)).ShowTxtId.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
