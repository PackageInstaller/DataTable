namespace cfg.EnemyTeamChange
{
	[Serializable]
	public sealed class CEnemyTeamChangeConf : BeanBase
	{
		[fsSerializeAs("teamId")]
		[LubanName("teamId")]
		private int __teamId;

		[fsSerializeAs("teamName")]
		[LubanName("teamName")]
		private string __teamName;

		[fsSerializeAs("positions")]
		[LubanName("positions")]
		private List<CEnemyTeamPositionConf> __positions;

		[fsSerializeAs("tactic2")]
		[LubanName("tactic2")]
		private CEnemyTeamTacticConf __tactic2;

		[fsSerializeAs("tactic3")]
		[LubanName("tactic3")]
		private CEnemyTeamTacticConf __tactic3;

		public const int __ID__ = -1854041105;

		public int TeamId
		{
			get
			{
				return __teamId;
			}
			set
			{
				__teamId = value;
			}
		}

		public string TeamName
		{
			get
			{
				return __teamName;
			}
			set
			{
				__teamName = value;
			}
		}

		public List<CEnemyTeamPositionConf> Positions
		{
			get
			{
				return __positions;
			}
			set
			{
				__positions = value;
			}
		}

		public CEnemyTeamTacticConf Tactic2
		{
			get
			{
				return __tactic2;
			}
			set
			{
				__tactic2 = value;
			}
		}

		public CEnemyTeamTacticConf Tactic3
		{
			get
			{
				return __tactic3;
			}
			set
			{
				__tactic3 = value;
			}
		}

		public CEnemyTeamChangeConf(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num3 >= num2) ? 1 : 2);
					break;
				case 2:
				{
					CEnemyTeamPositionConf item = CEnemyTeamPositionConf.DeserializeCEnemyTeamPositionConf((ByteBuf)(_buf));
					((CEnemyTeamChangeConf)(this)).Positions.Add(item);
					num3 += 1;
					goto IL_00d6;
				}
				default:
					base..ctor();
					((CEnemyTeamChangeConf)(this)).TeamId = (((ByteBuf)(_buf)).ReadInt());
					((CEnemyTeamChangeConf)(this)).TeamName = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamChangeConf)(this)).Positions = (List<CEnemyTeamPositionConf>)(new List<CEnemyTeamPositionConf>(num2));
					num3 = 0;
					goto IL_00d6;
				case 1:
					{
						((CEnemyTeamChangeConf)(this)).Tactic2 = (CEnemyTeamTacticConf)(CEnemyTeamTacticConf.DeserializeCEnemyTeamTacticConf((ByteBuf)(_buf)));
						((CEnemyTeamChangeConf)(this)).Tactic3 = (CEnemyTeamTacticConf)(CEnemyTeamTacticConf.DeserializeCEnemyTeamTacticConf((ByteBuf)(_buf)));
						return;
					}
					IL_00d6:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CEnemyTeamChangeConf)(this)).TeamId = (((ByteBuf)(_buf)).ReadInt());
					((CEnemyTeamChangeConf)(this)).TeamName = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CEnemyTeamChangeConf)(this)).Positions = (List<CEnemyTeamPositionConf>)(new List<CEnemyTeamPositionConf>(num3));
					num2 = 0;
					goto IL_00e2;
				case 1:
				{
					CEnemyTeamPositionConf item = CEnemyTeamPositionConf.DeserializeCEnemyTeamPositionConf((ByteBuf)(_buf));
					((CEnemyTeamChangeConf)(this)).Positions.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00e2;
				}
				case 3:
					num = ((num2 >= num3) ? 2 : 1);
					break;
				case 2:
					{
						((CEnemyTeamChangeConf)(this)).Tactic2 = (CEnemyTeamTacticConf)(CEnemyTeamTacticConf.DeserializeCEnemyTeamTacticConf((ByteBuf)(_buf)));
						((CEnemyTeamChangeConf)(this)).Tactic3 = (CEnemyTeamTacticConf)(CEnemyTeamTacticConf.DeserializeCEnemyTeamTacticConf((ByteBuf)(_buf)));
						return;
					}
					IL_00e2:
					num = 3;
					break;
				}
			}
		}

		public static CEnemyTeamChangeConf DeserializeCEnemyTeamChangeConf(ByteBuf _buf)
		{
			return new CEnemyTeamChangeConf(_buf);
		}

		public override int GetTypeId()
		{
			return -1854041105;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEnemyTeamPositionConf>.Enumerator enumerator = ((CEnemyTeamChangeConf)(this)).Positions.GetEnumerator();
				int num;
				try
				{
					CEnemyTeamPositionConf cEnemyTeamPositionConf = default;
					while (true)
					{
						IL_004b:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							default:
							{
								CEnemyTeamPositionConf current = enumerator.Current;
								if (current == null)
								{
									cEnemyTeamPositionConf = current;
									num = 3;
								}
								else
								{
									cEnemyTeamPositionConf = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((CEnemyTeamPositionConf)(cEnemyTeamPositionConf)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							goto IL_004b;
							continue;
							end_IL_0033:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 4;
				CEnemyTeamTacticConf cEnemyTeamTacticConf4 = default;
				CEnemyTeamTacticConf cEnemyTeamTacticConf = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						CEnemyTeamTacticConf cEnemyTeamTacticConf3 = ((CEnemyTeamChangeConf)(this)).Tactic2;
						if (cEnemyTeamTacticConf3 == null)
						{
							cEnemyTeamTacticConf4 = cEnemyTeamTacticConf3;
							num = 1;
						}
						else
						{
							cEnemyTeamTacticConf4 = cEnemyTeamTacticConf3;
							num = 3;
						}
						break;
					}
					case 3:
						((CEnemyTeamTacticConf)(cEnemyTeamTacticConf4)).Resolve((Dictionary<string, object>)(_tables));
						goto case 1;
					case 1:
						num = 2;
						break;
					case 2:
					{
						CEnemyTeamTacticConf cEnemyTeamTacticConf2 = ((CEnemyTeamChangeConf)(this)).Tactic3;
						if (cEnemyTeamTacticConf2 == null)
						{
							cEnemyTeamTacticConf = cEnemyTeamTacticConf2;
							num = 0;
						}
						else
						{
							cEnemyTeamTacticConf = cEnemyTeamTacticConf2;
							num = 5;
						}
						break;
					}
					case 0:
						return;
					case 5:
						((CEnemyTeamTacticConf)(cEnemyTeamTacticConf)).Resolve((Dictionary<string, object>)(_tables));
						return;
					}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CEnemyTeamPositionConf>.Enumerator enumerator = ((CEnemyTeamChangeConf)(this)).Positions.GetEnumerator();
				int num;
				try
				{
					CEnemyTeamPositionConf cEnemyTeamPositionConf = default;
					while (true)
					{
						IL_007e:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((CEnemyTeamPositionConf)(cEnemyTeamPositionConf)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							default:
							{
								CEnemyTeamPositionConf current = enumerator.Current;
								if (current == null)
								{
									cEnemyTeamPositionConf = current;
									num = 3;
								}
								else
								{
									cEnemyTeamPositionConf = current;
									num = 0;
								}
								continue;
							}
							case 3:
								break;
							}
							goto IL_007e;
							continue;
							end_IL_0033:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 4;
				CEnemyTeamTacticConf cEnemyTeamTacticConf4 = default;
				CEnemyTeamTacticConf cEnemyTeamTacticConf = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						CEnemyTeamTacticConf cEnemyTeamTacticConf3 = ((CEnemyTeamChangeConf)(this)).Tactic2;
						if (cEnemyTeamTacticConf3 == null)
						{
							cEnemyTeamTacticConf4 = cEnemyTeamTacticConf3;
							num = 1;
						}
						else
						{
							cEnemyTeamTacticConf4 = cEnemyTeamTacticConf3;
							num = 3;
						}
						break;
					}
					case 3:
						((CEnemyTeamTacticConf)(cEnemyTeamTacticConf4)).TranslateText((Func<string, string, string>)(translator));
						goto case 1;
					case 2:
						return;
					case 0:
					{
						CEnemyTeamTacticConf cEnemyTeamTacticConf2 = ((CEnemyTeamChangeConf)(this)).Tactic3;
						if (cEnemyTeamTacticConf2 == null)
						{
							cEnemyTeamTacticConf = cEnemyTeamTacticConf2;
							num = 2;
						}
						else
						{
							cEnemyTeamTacticConf = cEnemyTeamTacticConf2;
							num = 5;
						}
						break;
					}
					case 1:
						num = 0;
						break;
					case 5:
						((CEnemyTeamTacticConf)(cEnemyTeamTacticConf)).TranslateText((Func<string, string, string>)(translator));
						return;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			int num = 4;
			string[] array8 = default;
			string[] array7 = default;
			int num5 = default;
			string[] array10 = default;
			string[] array12 = default;
			int num7 = default;
			CEnemyTeamTacticConf cEnemyTeamTacticConf3 = default;
			CEnemyTeamTacticConf cEnemyTeamTacticConf2 = default;
			string[] array5 = default;
			string[] array6 = default;
			int num3 = default;
			object obj2 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array13;
				string[] array14;
				int num8;
				object obj4;
				string[] array9;
				string[] array11;
				int num6;
				object obj3;
				switch (num)
				{
				case 1:
					array13 = array8;
					array14 = array7;
					num8 = num5;
					obj4 = null;
					goto IL_01af;
				case 6:
					array9 = array10;
					array11 = array12;
					num6 = num7;
					obj3 = cEnemyTeamTacticConf3.ToString();
					goto IL_0176;
				case 5:
					array9 = array10;
					array11 = array12;
					num6 = num7;
					obj3 = null;
					goto IL_0176;
				case 2:
					array13 = array8;
					array14 = array7;
					num8 = num5;
					obj4 = cEnemyTeamTacticConf2.ToString();
					goto IL_01af;
				case 3:
				{
					string[] array4 = array5;
					array6[num3] = (string)obj2;
					array4[8] = ",Tactic3:";
					int num4 = 9;
					CEnemyTeamTacticConf cEnemyTeamTacticConf = ((CEnemyTeamChangeConf)(this)).Tactic3;
					if (cEnemyTeamTacticConf == null)
					{
						cEnemyTeamTacticConf2 = cEnemyTeamTacticConf;
						num5 = num4;
						array7 = array4;
						array8 = array4;
						num = 1;
					}
					else
					{
						cEnemyTeamTacticConf2 = cEnemyTeamTacticConf;
						num5 = num4;
						array7 = array4;
						array8 = array4;
						num = 2;
					}
					continue;
				}
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[10] = ",}";
						return string.Concat(array);
					}
					IL_0176:
					obj2 = obj3;
					num3 = num6;
					array6 = array11;
					array5 = array9;
					num = 3;
					continue;
					IL_01af:
					obj = obj4;
					num2 = num8;
					array3 = array14;
					array2 = array13;
					num = 0;
					continue;
				}
				string[] array15 = new string[11];
				array15[0] = "{ TeamId:";
				array15[1] = ((CEnemyTeamChangeConf)(this)).TeamId.ToString();
				array15[2] = ",TeamName:";
				array15[3] = ((CEnemyTeamChangeConf)(this)).TeamName;
				array15[ExprUtility.Add((2018297415), (-2018297411))] = ",Positions:";
				array15[5] = StringUtil.CollectionToString((IEnumerable<CEnemyTeamPositionConf>)(((CEnemyTeamChangeConf)(this)).Positions));
				array15[6] = ",Tactic2:";
				int num9 = 7;
				CEnemyTeamTacticConf cEnemyTeamTacticConf4 = ((CEnemyTeamChangeConf)(this)).Tactic2;
				if (cEnemyTeamTacticConf4 == null)
				{
					cEnemyTeamTacticConf3 = cEnemyTeamTacticConf4;
					num7 = num9;
					array12 = array15;
					array10 = array15;
					num = 5;
				}
				else
				{
					cEnemyTeamTacticConf3 = cEnemyTeamTacticConf4;
					num7 = num9;
					array12 = array15;
					array10 = array15;
					num = 6;
				}
			}
		}

		public string DisplayName()
		{
			return ((CEnemyTeamChangeConf)(this)).TeamName.ToString();
		}
	}
}
