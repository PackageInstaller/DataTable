namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterRoom : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private IPCharacterEnum __id;

		[fsSerializeAs("RoomIconName")]
		[LubanName("RoomIconName")]
		private string __RoomIconName;

		[fsSerializeAs("RoomIconOutlineName")]
		[LubanName("RoomIconOutlineName")]
		private string __RoomIconOutlineName;

		[fsSerializeAs("CharacterDetail")]
		[LubanName("CharacterDetail")]
		private string __CharacterDetail;

		[fsSerializeAs("RoomScene")]
		[LubanName("RoomScene")]
		private List<cfg.MainInterface.CSceneTimePeriod> __RoomScene;

		[fsSerializeAs("RoomPerformanceList")]
		[LubanName("RoomPerformanceList")]
		private List<RoomPerformance> __RoomPerformanceList;

		[fsSerializeAs("LiveStationTemplateID")]
		[LubanName("LiveStationTemplateID")]
		private int __LiveStationTemplateID;

		[fsSerializeAs("AStationTemplateID")]
		[LubanName("AStationTemplateID")]
		private int __AStationTemplateID;

		[fsSerializeAs("ALobbyShowStationTemplateID")]
		[LubanName("ALobbyShowStationTemplateID")]
		private int __ALobbyShowStationTemplateID;

		[fsSerializeAs("AVisitShowStationTemplateID")]
		[LubanName("AVisitShowStationTemplateID")]
		private int __AVisitShowStationTemplateID;

		[fsSerializeAs("BStationTemplateID")]
		[LubanName("BStationTemplateID")]
		private int __BStationTemplateID;

		[fsSerializeAs("EmptyStationTemplateID")]
		[LubanName("EmptyStationTemplateID")]
		private int __EmptyStationTemplateID;

		[fsSerializeAs("EmptyCamID")]
		[LubanName("EmptyCamID")]
		private int __EmptyCamID;

		public const int __ID__ = 964378014;

		public IPCharacterEnum Id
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

		public string RoomIconName
		{
			get
			{
				return __RoomIconName;
			}
			set
			{
				__RoomIconName = value;
			}
		}

		public string RoomIconOutlineName
		{
			get
			{
				return __RoomIconOutlineName;
			}
			set
			{
				__RoomIconOutlineName = value;
			}
		}

		public string CharacterDetail
		{
			get
			{
				return __CharacterDetail;
			}
			set
			{
				__CharacterDetail = value;
			}
		}

		public List<cfg.MainInterface.CSceneTimePeriod> RoomScene
		{
			get
			{
				return __RoomScene;
			}
			set
			{
				__RoomScene = value;
			}
		}

		public List<RoomPerformance> RoomPerformanceList
		{
			get
			{
				return __RoomPerformanceList;
			}
			set
			{
				__RoomPerformanceList = value;
			}
		}

		public int LiveStationTemplateID
		{
			get
			{
				return __LiveStationTemplateID;
			}
			set
			{
				__LiveStationTemplateID = value;
			}
		}

		public int AStationTemplateID
		{
			get
			{
				return __AStationTemplateID;
			}
			set
			{
				__AStationTemplateID = value;
			}
		}

		public int ALobbyShowStationTemplateID
		{
			get
			{
				return __ALobbyShowStationTemplateID;
			}
			set
			{
				__ALobbyShowStationTemplateID = value;
			}
		}

		public int AVisitShowStationTemplateID
		{
			get
			{
				return __AVisitShowStationTemplateID;
			}
			set
			{
				__AVisitShowStationTemplateID = value;
			}
		}

		public int BStationTemplateID
		{
			get
			{
				return __BStationTemplateID;
			}
			set
			{
				__BStationTemplateID = value;
			}
		}

		public int EmptyStationTemplateID
		{
			get
			{
				return __EmptyStationTemplateID;
			}
			set
			{
				__EmptyStationTemplateID = value;
			}
		}

		public int EmptyCamID
		{
			get
			{
				return __EmptyCamID;
			}
			set
			{
				__EmptyCamID = value;
			}
		}

		public CCharacterRoom(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num4 < num3) ? 6 : 3);
					break;
				case 5:
					num = ((num2 >= num5) ? 0 : 2);
					break;
				case 6:
				{
					cfg.MainInterface.CSceneTimePeriod item2 = cfg.MainInterface.CSceneTimePeriod.DeserializeCSceneTimePeriod((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterRoom)(this)).RoomScene.Add(item2);
					num4 += 1;
					goto IL_004e;
				}
				case 3:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterRoom)(this)).RoomPerformanceList = (List<cfg.ip_character.RoomPerformance>)(new List<RoomPerformance>(num5));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0084;
				default:
					base..ctor();
					((cfg.ip_character.CCharacterRoom)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterRoom)(this)).RoomIconName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterRoom)(this)).RoomIconOutlineName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterRoom)(this)).CharacterDetail = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterRoom)(this)).RoomScene = (List<cfg.MainInterface.CSceneTimePeriod>)(new List<cfg.MainInterface.CSceneTimePeriod>(num3));
					num4 = 0;
					goto IL_004e;
				case 2:
				{
					RoomPerformance item = cfg.ip_character.RoomPerformance.DeserializeRoomPerformance((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterRoom)(this)).RoomPerformanceList.Add(item);
					num2 += 1;
					goto IL_0084;
				}
				case 0:
					{
						((cfg.ip_character.CCharacterRoom)(this)).LiveStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).AStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).ALobbyShowStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).AVisitShowStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).BStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).EmptyStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).EmptyCamID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0084:
					num = 5;
					break;
					IL_004e:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num2 < num5) ? 1 : 3);
					break;
				case 0:
				{
					cfg.MainInterface.CSceneTimePeriod item2 = cfg.MainInterface.CSceneTimePeriod.DeserializeCSceneTimePeriod((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterRoom)(this)).RoomScene.Add(item2);
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01c9;
				}
				case 5:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterRoom)(this)).RoomPerformanceList = (List<cfg.ip_character.RoomPerformance>)(new List<RoomPerformance>(num5));
					num2 = 0;
					goto IL_00d5;
				case 4:
					num = ((num4 >= num3) ? 5 : 0);
					break;
				default:
					((cfg.ip_character.CCharacterRoom)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterRoom)(this)).RoomIconName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterRoom)(this)).RoomIconOutlineName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterRoom)(this)).CharacterDetail = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterRoom)(this)).RoomScene = (List<cfg.MainInterface.CSceneTimePeriod>)(new List<cfg.MainInterface.CSceneTimePeriod>(num3));
					num4 = 0;
					goto IL_01c9;
				case 1:
				{
					RoomPerformance item = cfg.ip_character.RoomPerformance.DeserializeRoomPerformance((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterRoom)(this)).RoomPerformanceList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d5;
				}
				case 3:
					{
						((cfg.ip_character.CCharacterRoom)(this)).LiveStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).AStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).ALobbyShowStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).AVisitShowStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).BStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).EmptyStationTemplateID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterRoom)(this)).EmptyCamID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_01c9:
					num = 4;
					break;
					IL_00d5:
					num = 6;
					break;
				}
			}
		}

		public static CCharacterRoom DeserializeCCharacterRoom(ByteBuf _buf)
		{
			return new CCharacterRoom(_buf);
		}

		public override int GetTypeId()
		{
			return 964378014;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.MainInterface.CSceneTimePeriod>.Enumerator enumerator = ((cfg.ip_character.CCharacterRoom)(this)).RoomScene.GetEnumerator();
				try
				{
					cfg.MainInterface.CSceneTimePeriod cSceneTimePeriod = default;
					while (true)
					{
						IL_0072:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							case 0:
								((cfg.MainInterface.CSceneTimePeriod)(cSceneTimePeriod)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								break;
							default:
							{
								cfg.MainInterface.CSceneTimePeriod current = enumerator.Current;
								if (current == null)
								{
									cSceneTimePeriod = current;
									num = 1;
								}
								else
								{
									cSceneTimePeriod = current;
									num = 0;
								}
								continue;
							}
							}
							goto IL_0072;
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
				switch (0)
				{
				default:
				{
					List<RoomPerformance>.Enumerator enumerator2 = ((cfg.ip_character.CCharacterRoom)(this)).RoomPerformanceList.GetEnumerator();
					try
					{
						RoomPerformance roomPerformance = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									break;
								case 0:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								default:
								{
									RoomPerformance current2 = enumerator2.Current;
									if (current2 == null)
									{
										roomPerformance = current2;
										num = 1;
									}
									else
									{
										roomPerformance = current2;
										num = 2;
									}
									continue;
								}
								case 2:
									((cfg.ip_character.RoomPerformance)(roomPerformance)).Resolve((Dictionary<string, object>)(_tables));
									break;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<cfg.MainInterface.CSceneTimePeriod>.Enumerator enumerator = ((cfg.ip_character.CCharacterRoom)(this)).RoomScene.GetEnumerator();
				try
				{
					cfg.MainInterface.CSceneTimePeriod cSceneTimePeriod = default;
					while (true)
					{
						IL_006a:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							case 0:
								((cfg.MainInterface.CSceneTimePeriod)(cSceneTimePeriod)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
							default:
							{
								cfg.MainInterface.CSceneTimePeriod current = enumerator.Current;
								if (current == null)
								{
									cSceneTimePeriod = current;
									num = 1;
								}
								else
								{
									cSceneTimePeriod = current;
									num = 0;
								}
								continue;
							}
							}
							goto IL_006a;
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
				switch (0)
				{
				default:
				{
					List<RoomPerformance>.Enumerator enumerator2 = ((cfg.ip_character.CCharacterRoom)(this)).RoomPerformanceList.GetEnumerator();
					try
					{
						RoomPerformance roomPerformance = default;
						while (true)
						{
							int num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								case 0:
									((cfg.ip_character.RoomPerformance)(roomPerformance)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									RoomPerformance current2 = enumerator2.Current;
									if (current2 == null)
									{
										roomPerformance = current2;
										num = 1;
									}
									else
									{
										roomPerformance = current2;
										num = 0;
									}
									continue;
								}
								case 1:
									break;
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

		public override string ToString()
		{
			string[] array = new string[0x663CB294 ^ 1715253903];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((cfg.ip_character.CCharacterRoom)(this)).Id.ToString();
			array[2] = ",RoomIconName:";
			array[3] = ((cfg.ip_character.CCharacterRoom)(this)).RoomIconName;
			array[4] = ",RoomIconOutlineName:";
			array[5] = ((cfg.ip_character.CCharacterRoom)(this)).RoomIconOutlineName;
			array[6] = ",CharacterDetail:";
			array[7] = ((cfg.ip_character.CCharacterRoom)(this)).CharacterDetail;
			array[8] = ",RoomScene:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.MainInterface.CSceneTimePeriod>)(((cfg.ip_character.CCharacterRoom)(this)).RoomScene));
			array[ExprUtility.Add((-201418147), (201418157))] = ",RoomPerformanceList:";
			array[11] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.RoomPerformance>)(((cfg.ip_character.CCharacterRoom)(this)).RoomPerformanceList));
			array[12] = ",LiveStationTemplateID:";
			array[13] = ((cfg.ip_character.CCharacterRoom)(this)).LiveStationTemplateID.ToString();
			array[14] = ",AStationTemplateID:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.ip_character.CCharacterRoom)(this)).AStationTemplateID.ToString();
			array[16] = ",ALobbyShowStationTemplateID:";
			array[17] = ((cfg.ip_character.CCharacterRoom)(this)).ALobbyShowStationTemplateID.ToString();
			array[18] = ",AVisitShowStationTemplateID:";
			array[19] = ((cfg.ip_character.CCharacterRoom)(this)).AVisitShowStationTemplateID.ToString();
			array[20] = ",BStationTemplateID:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.ip_character.CCharacterRoom)(this)).BStationTemplateID.ToString();
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",EmptyStationTemplateID:";
			array[23] = ((cfg.ip_character.CCharacterRoom)(this)).EmptyStationTemplateID.ToString();
			array[24] = ",EmptyCamID:";
			array[25] = ((cfg.ip_character.CCharacterRoom)(this)).EmptyCamID.ToString();
			array[26] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.ip_character.CCharacterRoom)(this)).RoomIconName.ToString();
		}
	}
}
