namespace cfg.CommentaryVoice
{
	[Serializable]
	public sealed class CommentaryVoiceMatch : BeanBase
	{
		[fsSerializeAs("round")]
		[LubanName("round")]
		private int __round;

		[fsSerializeAs("selfTeamCheckType")]
		[LubanName("selfTeamCheckType")]
		private cfg.action.CheckTeamType __selfTeamCheckType;

		[fsSerializeAs("enemyTeamCheckType")]
		[LubanName("enemyTeamCheckType")]
		private cfg.action.CheckTeamType __enemyTeamCheckType;

		[fsSerializeAs("selfTeam")]
		[LubanName("selfTeam")]
		private int[] __selfTeam;

		[fsSerializeAs("enemyTeam")]
		[LubanName("enemyTeam")]
		private int[] __enemyTeam;

		[fsSerializeAs("weight")]
		[LubanName("weight")]
		private int __weight;

		[fsSerializeAs("advantageWwiseEventName")]
		[LubanName("advantageWwiseEventName")]
		private string __advantageWwiseEventName;

		[fsSerializeAs("disadvantageWwiseEventName")]
		[LubanName("disadvantageWwiseEventName")]
		private string __disadvantageWwiseEventName;

		[fsSerializeAs("balanceWwiseEventName")]
		[LubanName("balanceWwiseEventName")]
		private string __balanceWwiseEventName;

		public const int __ID__ = 121597505;

		public int Round
		{
			get
			{
				return __round;
			}
			set
			{
				__round = value;
			}
		}

		public cfg.action.CheckTeamType SelfTeamCheckType
		{
			get
			{
				return __selfTeamCheckType;
			}
			set
			{
				__selfTeamCheckType = value;
			}
		}

		public cfg.action.CheckTeamType EnemyTeamCheckType
		{
			get
			{
				return __enemyTeamCheckType;
			}
			set
			{
				__enemyTeamCheckType = value;
			}
		}

		public int[] SelfTeam
		{
			get
			{
				return __selfTeam;
			}
			set
			{
				__selfTeam = value;
			}
		}

		public int[] EnemyTeam
		{
			get
			{
				return __enemyTeam;
			}
			set
			{
				__enemyTeam = value;
			}
		}

		public int Weight
		{
			get
			{
				return __weight;
			}
			set
			{
				__weight = value;
			}
		}

		public string AdvantageWwiseEventName
		{
			get
			{
				return __advantageWwiseEventName;
			}
			set
			{
				__advantageWwiseEventName = value;
			}
		}

		public string DisadvantageWwiseEventName
		{
			get
			{
				return __disadvantageWwiseEventName;
			}
			set
			{
				__disadvantageWwiseEventName = value;
			}
		}

		public string BalanceWwiseEventName
		{
			get
			{
				return __balanceWwiseEventName;
			}
			set
			{
				__balanceWwiseEventName = value;
			}
		}

		public CommentaryVoiceMatch(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num4 = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num3 >= num4) ? 1 : 2);
					break;
				case 1:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommentaryVoiceMatch)(this)).EnemyTeam = (new int[num6]);
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00dc;
				case 6:
				{
					int num7 = ((ByteBuf)(_buf)).ReadInt();
					((CommentaryVoiceMatch)(this)).EnemyTeam[num5] = num7;
					num5 += 1;
					goto IL_00dc;
				}
				case 4:
					num = ((num5 >= num6) ? 5 : 6);
					break;
				default:
					base..ctor();
					((CommentaryVoiceMatch)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
					((CommentaryVoiceMatch)(this)).SelfTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					((CommentaryVoiceMatch)(this)).EnemyTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommentaryVoiceMatch)(this)).SelfTeam = (new int[num4]);
					num3 = 0;
					goto IL_004a;
				case 2:
				{
					int num2 = ((ByteBuf)(_buf)).ReadInt();
					((CommentaryVoiceMatch)(this)).SelfTeam[num3] = num2;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_004a;
				}
				case 5:
					{
						((CommentaryVoiceMatch)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
						((CommentaryVoiceMatch)(this)).AdvantageWwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
						((CommentaryVoiceMatch)(this)).DisadvantageWwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
						((CommentaryVoiceMatch)(this)).BalanceWwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_004a:
					num = 3;
					break;
					IL_00dc:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num6 = ((ByteBuf)(_buf)).ReadInt();
					((CommentaryVoiceMatch)(this)).SelfTeam[num2] = num6;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002c;
				}
				default:
					((CommentaryVoiceMatch)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
					((CommentaryVoiceMatch)(this)).SelfTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					((CommentaryVoiceMatch)(this)).EnemyTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommentaryVoiceMatch)(this)).SelfTeam = (new int[num3]);
					num2 = 0;
					goto IL_002c;
				case 2:
				{
					int num7 = ((ByteBuf)(_buf)).ReadInt();
					((CommentaryVoiceMatch)(this)).EnemyTeam[num4] = num7;
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0193;
				}
				case 6:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommentaryVoiceMatch)(this)).EnemyTeam = (new int[num5]);
					num4 = 0;
					goto IL_0193;
				case 4:
					num = ((num4 < num5) ? 2 : 0);
					break;
				case 3:
					num = ((num2 < num3) ? 1 : 6);
					break;
				case 0:
					{
						((CommentaryVoiceMatch)(this)).Weight = (((ByteBuf)(_buf)).ReadInt());
						((CommentaryVoiceMatch)(this)).AdvantageWwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
						((CommentaryVoiceMatch)(this)).DisadvantageWwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
						((CommentaryVoiceMatch)(this)).BalanceWwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_0193:
					num = 4;
					break;
					IL_002c:
					num = 3;
					break;
				}
			}
		}

		public static CommentaryVoiceMatch DeserializeCommentaryVoiceMatch(ByteBuf _buf)
		{
			return new CommentaryVoiceMatch(_buf);
		}

		public override int GetTypeId()
		{
			return 121597505;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-603827156), (603827175))];
			array[0] = "{ Round:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CommentaryVoiceMatch)(this)).Round.ToString();
			array[2] = ",SelfTeamCheckType:";
			array[3] = ((CommentaryVoiceMatch)(this)).SelfTeamCheckType.ToString();
			array[4] = ",EnemyTeamCheckType:";
			array[5] = ((CommentaryVoiceMatch)(this)).EnemyTeamCheckType.ToString();
			array[6] = ",SelfTeam:";
			array[7] = StringUtil.CollectionToString((IEnumerable<int>)(((CommentaryVoiceMatch)(this)).SelfTeam));
			array[8] = ",EnemyTeam:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((CommentaryVoiceMatch)(this)).EnemyTeam));
			array[10] = ",Weight:";
			array[11] = ((CommentaryVoiceMatch)(this)).Weight.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",AdvantageWwiseEventName:";
			array[13] = ((CommentaryVoiceMatch)(this)).AdvantageWwiseEventName;
			array[14] = ",DisadvantageWwiseEventName:";
			array[0x7FE0CA88 ^ 2145438343] = ((CommentaryVoiceMatch)(this)).DisadvantageWwiseEventName;
			array[16] = ",BalanceWwiseEventName:";
			array[17] = ((CommentaryVoiceMatch)(this)).BalanceWwiseEventName;
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CommentaryVoiceMatch)(this)).AdvantageWwiseEventName.ToString();
		}
	}
}
