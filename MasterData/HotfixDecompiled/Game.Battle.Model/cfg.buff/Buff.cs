namespace cfg.buff
{
	[Serializable]
	[Name("Buff", 0)]
	public abstract class Buff : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("des")]
		[LubanName("des")]
		private string __des;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("buff_type")]
		[LubanName("buff_type")]
		private EBuffType __buff_type;

		[fsSerializeAs("buff_display_type")]
		[LubanName("buff_display_type")]
		private EBuffDisplayType __buff_display_type;

		[fsSerializeAs("buff_time")]
		[LubanName("buff_time")]
		private float __buff_time;

		[fsSerializeAs("overlay_type")]
		[LubanName("overlay_type")]
		private OverlayType __overlay_type;

		[fsSerializeAs("priority")]
		[LubanName("priority")]
		private int __priority;

		[fsSerializeAs("graph_ids")]
		[LubanName("graph_ids")]
		private List<BuffGraph> __graph_ids;

		[fsSerializeAs("change_list")]
		[LubanName("change_list")]
		private List<Change> __change_list;

		public int Id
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

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string Des
		{
			get
			{
				return __des;
			}
			set
			{
				__des = value;
			}
		}

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
			}
		}

		public EBuffType BuffType
		{
			get
			{
				return __buff_type;
			}
			set
			{
				__buff_type = value;
			}
		}

		public EBuffDisplayType BuffDisplayType
		{
			get
			{
				return __buff_display_type;
			}
			set
			{
				__buff_display_type = value;
			}
		}

		public float BuffTime
		{
			get
			{
				return __buff_time;
			}
			set
			{
				__buff_time = value;
			}
		}

		public OverlayType OverlayType
		{
			get
			{
				return __overlay_type;
			}
			set
			{
				__overlay_type = value;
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

		public List<BuffGraph> GraphIds
		{
			get
			{
				return __graph_ids;
			}
			set
			{
				__graph_ids = value;
			}
		}

		public List<Change> ChangeList
		{
			get
			{
				return __change_list;
			}
			set
			{
				__change_list = value;
			}
		}

		public Buff(ByteBuf _buf)
		{
			int num = 0;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num5 >= num4)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					Change item2 = Change.DeserializeChange((ByteBuf)(_buf));
					((Buff)(this)).ChangeList.Add(item2);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_021b;
				}
				case 4:
				{
					BuffGraph item = cfg.buff.BuffGraph.DeserializeBuffGraph((ByteBuf)(_buf));
					((Buff)(this)).GraphIds.Add(item);
					num3 += 1;
					goto IL_002b;
				}
				case 5:
					num = ((num3 < num2) ? 4 : 1);
					break;
				case 1:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((Buff)(this)).ChangeList = (List<Change>)(new List<Change>(num4));
					num5 = 0;
					goto IL_021b;
				default:
					{
						base..ctor();
						((Buff)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
						((Buff)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((Buff)(this)).Des = (string)(((ByteBuf)(_buf)).ReadString());
						((Buff)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						((Buff)(this)).BuffType = (cfg.buff.EBuffType)(((ByteBuf)(_buf)).ReadInt());
						((Buff)(this)).BuffDisplayType = (cfg.buff.EBuffDisplayType)(((ByteBuf)(_buf)).ReadInt());
						((Buff)(this)).BuffTime = (((ByteBuf)(_buf)).ReadFloat());
						((Buff)(this)).OverlayType = (OverlayType)(OverlayType.DeserializeOverlayType((ByteBuf)(_buf)));
						((Buff)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((Buff)(this)).GraphIds = (List<cfg.buff.BuffGraph>)(new List<BuffGraph>(num2));
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_002b;
					}
					IL_021b:
					num = 2;
					break;
					IL_002b:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < num5) ? 4 : 1);
					break;
				default:
					((Buff)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((Buff)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((Buff)(this)).Des = (string)(((ByteBuf)(_buf)).ReadString());
					((Buff)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((Buff)(this)).BuffType = (cfg.buff.EBuffType)(((ByteBuf)(_buf)).ReadInt());
					((Buff)(this)).BuffDisplayType = (cfg.buff.EBuffDisplayType)(((ByteBuf)(_buf)).ReadInt());
					((Buff)(this)).BuffTime = (((ByteBuf)(_buf)).ReadFloat());
					((Buff)(this)).OverlayType = (OverlayType)(OverlayType.DeserializeOverlayType((ByteBuf)(_buf)));
					((Buff)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((Buff)(this)).GraphIds = (List<cfg.buff.BuffGraph>)(new List<BuffGraph>(num5));
					num2 = 0;
					goto IL_004c;
				case 0:
					if (num3 >= num4)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((Buff)(this)).ChangeList = (List<Change>)(new List<Change>(num4));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003a;
				case 3:
				{
					Change item2 = Change.DeserializeChange((ByteBuf)(_buf));
					((Buff)(this)).ChangeList.Add(item2);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_003a;
				}
				case 4:
					{
						BuffGraph item = cfg.buff.BuffGraph.DeserializeBuffGraph((ByteBuf)(_buf));
						((Buff)(this)).GraphIds.Add(item);
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_004c;
					}
					IL_003a:
					num = 0;
					break;
					IL_004c:
					num = 2;
					break;
				}
			}
		}

		public static Buff DeserializeBuff(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return new CIllness(_buf);
				case 0:
					return new CNormalBuff(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 != -144081566) ? 2 : 0);
					break;
				case 2:
					if (num2 == 588106488)
					{
						num = 3;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				}
			}
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
			int num = 1;
			OverlayType overlayType2 = default;
			BuffGraph buffGraph = default;
			Change change = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((OverlayType)(overlayType2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 2;
				default:
				{
					OverlayType overlayType = ((Buff)(this)).OverlayType;
					if (overlayType == null)
					{
						overlayType2 = overlayType;
						num = 2;
					}
					else
					{
						overlayType2 = overlayType;
						num = 3;
					}
					break;
				}
				case 2:
					num = 0;
					break;
				case 0:
				{
					List<BuffGraph>.Enumerator enumerator = ((Buff)(this)).GraphIds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0093:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									break;
								case 3:
									((cfg.buff.BuffGraph)(buffGraph)).Resolve((Dictionary<string, object>)(_tables));
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007b;
									}
									num = 1;
									continue;
								default:
								{
									BuffGraph current = enumerator.Current;
									if (current == null)
									{
										buffGraph = current;
										num = 2;
									}
									else
									{
										buffGraph = current;
										num = 3;
									}
									continue;
								}
								}
								goto IL_0093;
								continue;
								end_IL_007b:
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
					switch (0)
					{
					default:
					{
						List<Change>.Enumerator enumerator2 = ((Buff)(this)).ChangeList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										break;
									case 1:
										((Change)(change)).Resolve((Dictionary<string, object>)(_tables));
										break;
									case 3:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									default:
									{
										Change current2 = enumerator2.Current;
										if (current2 == null)
										{
											change = current2;
											num = 2;
										}
										else
										{
											change = current2;
											num = 1;
										}
										continue;
									}
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				}
			}
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
			int num = 2;
			OverlayType overlayType2 = default;
			BuffGraph buffGraph = default;
			Change change = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((OverlayType)(overlayType2)).TranslateText((Func<string, string, string>)(translator));
					goto case 0;
				case 0:
					num = 1;
					break;
				default:
				{
					OverlayType overlayType = ((Buff)(this)).OverlayType;
					if (overlayType == null)
					{
						overlayType2 = overlayType;
						num = 0;
					}
					else
					{
						overlayType2 = overlayType;
						num = 3;
					}
					break;
				}
				case 1:
				{
					List<BuffGraph>.Enumerator enumerator = ((Buff)(this)).GraphIds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0093:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007b;
									}
									num = 1;
									continue;
								case 3:
									((cfg.buff.BuffGraph)(buffGraph)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									BuffGraph current = enumerator.Current;
									if (current == null)
									{
										buffGraph = current;
										num = 0;
									}
									else
									{
										buffGraph = current;
										num = 3;
									}
									continue;
								}
								}
								goto IL_0093;
								continue;
								end_IL_007b:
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
					switch (0)
					{
					default:
					{
						List<Change>.Enumerator enumerator2 = ((Buff)(this)).ChangeList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										break;
									case 3:
										if (enumerator2.MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									case 0:
										((Change)(change)).TranslateText((Func<string, string, string>)(translator));
										break;
									default:
									{
										Change current2 = enumerator2.Current;
										if (current2 == null)
										{
											change = current2;
											num = 1;
										}
										else
										{
											change = current2;
											num = 0;
										}
										continue;
									}
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				}
			}
		}

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			OverlayType overlayType = default;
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
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_01cf;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = overlayType.ToString();
					goto IL_01cf;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[16] = ",Priority:";
						array[17] = ((Buff)(this)).Priority.ToString();
						array[18] = ",GraphIds:";
						array[19] = StringUtil.CollectionToString((IEnumerable<cfg.buff.BuffGraph>)(((Buff)(this)).GraphIds));
						array[ExprUtility.Multiply((-875938825), (1760768908))] = ",ChangeList:";
						array[ExprUtility.Add((-225272162), (225272183))] = StringUtil.CollectionToString((IEnumerable<Change>)(((Buff)(this)).ChangeList));
						array[22] = ",}";
						return string.Concat(array);
					}
					IL_01cf:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[23];
				array8[0] = "{ Id:";
				array8[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Buff)(this)).Id.ToString();
				array8[2] = ",Name:";
				array8[3] = ((Buff)(this)).Name;
				array8[4] = ",Des:";
				array8[5] = ((Buff)(this)).Des;
				array8[6] = ",Icon:";
				array8[7] = ((Buff)(this)).Icon;
				array8[8] = ",BuffType:";
				array8[9] = ((Buff)(this)).BuffType.ToString();
				array8[10] = ",BuffDisplayType:";
				array8[11] = ((Buff)(this)).BuffDisplayType.ToString();
				array8[12] = ",BuffTime:";
				array8[13] = ((Buff)(this)).BuffTime.ToString();
				array8[14] = ",OverlayType:";
				int num5 = 0x7FE0CA88 ^ 2145438343;
				OverlayType overlayType2 = ((Buff)(this)).OverlayType;
				if (overlayType2 == null)
				{
					overlayType = overlayType2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					overlayType = overlayType2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ((Buff)(this)).Name.ToString();
		}
	}
}
