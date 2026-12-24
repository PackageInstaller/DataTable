namespace cfg.EnemyTeamChange
{
	[Serializable]
	public sealed class CEnemyTeamPositionConf : BeanBase
	{
		[fsSerializeAs("position")]
		[LubanName("position")]
		private int __position;

		[fsSerializeAs("round2")]
		[LubanName("round2")]
		private CEnemyTeamRoundConf __round2;

		[fsSerializeAs("round3")]
		[LubanName("round3")]
		private CEnemyTeamRoundConf __round3;

		public const int __ID__ = 1266573864;

		public int Position
		{
			get
			{
				return __position;
			}
			set
			{
				__position = value;
			}
		}

		public CEnemyTeamRoundConf Round2
		{
			get
			{
				return __round2;
			}
			set
			{
				__round2 = value;
			}
		}

		public CEnemyTeamRoundConf Round3
		{
			get
			{
				return __round3;
			}
			set
			{
				__round3 = value;
			}
		}

		public CEnemyTeamPositionConf(ByteBuf _buf)
		{
			((CEnemyTeamPositionConf)(this)).Position = (((ByteBuf)(_buf)).ReadInt());
			((CEnemyTeamPositionConf)(this)).Round2 = (CEnemyTeamRoundConf)(CEnemyTeamRoundConf.DeserializeCEnemyTeamRoundConf((ByteBuf)(_buf)));
			((CEnemyTeamPositionConf)(this)).Round3 = (CEnemyTeamRoundConf)(CEnemyTeamRoundConf.DeserializeCEnemyTeamRoundConf((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEnemyTeamPositionConf)(this)).Position = (((ByteBuf)(_buf)).ReadInt());
			((CEnemyTeamPositionConf)(this)).Round2 = (CEnemyTeamRoundConf)(CEnemyTeamRoundConf.DeserializeCEnemyTeamRoundConf((ByteBuf)(_buf)));
			((CEnemyTeamPositionConf)(this)).Round3 = (CEnemyTeamRoundConf)(CEnemyTeamRoundConf.DeserializeCEnemyTeamRoundConf((ByteBuf)(_buf)));
		}

		public static CEnemyTeamPositionConf DeserializeCEnemyTeamPositionConf(ByteBuf _buf)
		{
			return new CEnemyTeamPositionConf(_buf);
		}

		public override int GetTypeId()
		{
			return 0x45B8080B ^ 247884323;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 5;
			CEnemyTeamRoundConf cEnemyTeamRoundConf2 = default;
			CEnemyTeamRoundConf cEnemyTeamRoundConf = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CEnemyTeamRoundConf cEnemyTeamRoundConf4 = ((CEnemyTeamPositionConf)(this)).Round2;
					if (cEnemyTeamRoundConf4 == null)
					{
						cEnemyTeamRoundConf2 = cEnemyTeamRoundConf4;
						num = 3;
					}
					else
					{
						cEnemyTeamRoundConf2 = cEnemyTeamRoundConf4;
						num = 1;
					}
					break;
				}
				case 3:
					num = 0;
					break;
				case 0:
				{
					CEnemyTeamRoundConf cEnemyTeamRoundConf3 = ((CEnemyTeamPositionConf)(this)).Round3;
					if (cEnemyTeamRoundConf3 == null)
					{
						cEnemyTeamRoundConf = cEnemyTeamRoundConf3;
						num = 2;
					}
					else
					{
						cEnemyTeamRoundConf = cEnemyTeamRoundConf3;
						num = 4;
					}
					break;
				}
				case 2:
					return;
				case 1:
					((CEnemyTeamRoundConf)(cEnemyTeamRoundConf2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 3;
				case 4:
					((CEnemyTeamRoundConf)(cEnemyTeamRoundConf)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 4;
			CEnemyTeamRoundConf cEnemyTeamRoundConf = default;
			CEnemyTeamRoundConf cEnemyTeamRoundConf2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 0;
					break;
				case 1:
					return;
				case 0:
				{
					CEnemyTeamRoundConf cEnemyTeamRoundConf4 = ((CEnemyTeamPositionConf)(this)).Round3;
					if (cEnemyTeamRoundConf4 == null)
					{
						cEnemyTeamRoundConf = cEnemyTeamRoundConf4;
						num = 1;
					}
					else
					{
						cEnemyTeamRoundConf = cEnemyTeamRoundConf4;
						num = 2;
					}
					break;
				}
				default:
				{
					CEnemyTeamRoundConf cEnemyTeamRoundConf3 = ((CEnemyTeamPositionConf)(this)).Round2;
					if (cEnemyTeamRoundConf3 == null)
					{
						cEnemyTeamRoundConf2 = cEnemyTeamRoundConf3;
						num = 3;
					}
					else
					{
						cEnemyTeamRoundConf2 = cEnemyTeamRoundConf3;
						num = 5;
					}
					break;
				}
				case 5:
					((CEnemyTeamRoundConf)(cEnemyTeamRoundConf2)).TranslateText((Func<string, string, string>)(translator));
					goto case 3;
				case 2:
					((CEnemyTeamRoundConf)(cEnemyTeamRoundConf)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
			}
		}

		public override string ToString()
		{
			int num = 2;
			string[] array9 = default;
			string[] array11 = default;
			int num6 = default;
			CEnemyTeamRoundConf cEnemyTeamRoundConf = default;
			string[] array13 = default;
			string[] array12 = default;
			int num7 = default;
			object obj4 = default;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CEnemyTeamRoundConf cEnemyTeamRoundConf2 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array8;
				string[] array10;
				int num5;
				object obj3;
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 4:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = cEnemyTeamRoundConf.ToString();
					goto IL_0169;
				case 0:
				{
					string[] array14 = array13;
					array12[num7] = (string)obj4;
					array14[ExprUtility.Add((2018297415), (-2018297411))] = ",Round3:";
					int num8 = 5;
					CEnemyTeamRoundConf cEnemyTeamRoundConf3 = ((CEnemyTeamPositionConf)(this)).Round3;
					if (cEnemyTeamRoundConf3 == null)
					{
						cEnemyTeamRoundConf = cEnemyTeamRoundConf3;
						num6 = num8;
						array11 = array14;
						array9 = array14;
						num = 3;
					}
					else
					{
						cEnemyTeamRoundConf = cEnemyTeamRoundConf3;
						num6 = num8;
						array11 = array14;
						array9 = array14;
						num = 4;
					}
					continue;
				}
				case 3:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = null;
					goto IL_0169;
				case 5:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cEnemyTeamRoundConf2.ToString();
					goto IL_0130;
				case 6:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_0130;
				case 1:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[6] = ",}";
						return string.Concat(array);
					}
					IL_0169:
					obj = obj3;
					num2 = num5;
					array3 = array10;
					array2 = array8;
					num = 1;
					continue;
					IL_0130:
					obj4 = obj2;
					num7 = num3;
					array12 = array6;
					array13 = array4;
					num = 0;
					continue;
				}
				string[] array15 = new string[7];
				array15[0] = "{ Position:";
				array15[1] = ((CEnemyTeamPositionConf)(this)).Position.ToString();
				array15[2] = ",Round2:";
				int num9 = 3;
				CEnemyTeamRoundConf cEnemyTeamRoundConf4 = ((CEnemyTeamPositionConf)(this)).Round2;
				if (cEnemyTeamRoundConf4 == null)
				{
					cEnemyTeamRoundConf2 = cEnemyTeamRoundConf4;
					num4 = num9;
					array7 = array15;
					array5 = array15;
					num = 6;
				}
				else
				{
					cEnemyTeamRoundConf2 = cEnemyTeamRoundConf4;
					num4 = num9;
					array7 = array15;
					array5 = array15;
					num = 5;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
