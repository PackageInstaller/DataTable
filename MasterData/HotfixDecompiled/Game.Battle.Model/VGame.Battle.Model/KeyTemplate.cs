namespace VGame.Battle.Model
{
	[Serializable]
	public class KeyTemplate
	{
		public const int CurrentSchemaVersion = 3;

		[fsSerializeAs("schema")]
		public int schemaVersion;

		[fsSerializeAs("rows")]
		public List<KeyTemplateRow> rows = new List<KeyTemplateRow>();

		[fsSerializeAs("entries")]
		public List<KeyTemplateRow> legacyRows;

		[NonSerialized]
		public static string LastLoadError;

		[NonSerialized]
		public static string LastLoadInfo;

		[NonSerialized]
		public bool loadedFromLegacyPath;

		[NonSerialized]
		public string loadedFullPath;

		[NonSerialized]
		public long loadedWriteTicks;

		public static string FileNameOf(EKeyTemplateType type)
		{
			return type switch
			{
				EKeyTemplateType.Attack => "AttackKey", 
				EKeyTemplateType.Skill => "SkillKey", 
				EKeyTemplateType.Super => "SuperKey", 
				EKeyTemplateType.Move => "MoveKey", 
				_ => "AttackKey", 
			};
		}

		public static string TypeFolderOf(EKeyTemplateType type)
		{
			return type switch
			{
				EKeyTemplateType.Attack => "Attack", 
				EKeyTemplateType.Skill => "Skill", 
				EKeyTemplateType.Super => "Super", 
				EKeyTemplateType.Move => "Move", 
				_ => "Attack", 
			};
		}

		public static string MakeRelativePath(int characterId, EKeyTemplateType type)
		{
			return GameCfgPath.Under((string)("TestCase"), (string)(ZString.Format((string)("{0}/{1}/{2}.json"), (characterId), (string)(KeyTemplate.TypeFolderOf((EKeyTemplateType)((int)type))), (string)(KeyTemplate.FileNameOf((EKeyTemplateType)((int)type))))));
		}

		public static string MakeLegacyRelativePath(int characterId, EKeyTemplateType type)
		{
			return GameCfgPath.Under((string)("TestCase"), (string)(ZString.Format((string)("{0}/{1}.json"), (characterId), (string)(KeyTemplate.FileNameOf((EKeyTemplateType)((int)type))))));
		}

		public static string GetFullPath(int characterId, EKeyTemplateType type)
		{
			return GameCfgPath.Key((string)(KeyTemplate.MakeRelativePath((characterId), (EKeyTemplateType)((int)type))));
		}

		public static string GetLegacyFullPath(int characterId, EKeyTemplateType type)
		{
			return GameCfgPath.Key((string)(KeyTemplate.MakeLegacyRelativePath((characterId), (EKeyTemplateType)((int)type))));
		}

		public static string MakeCommonRelativePath()
		{
			return GameCfgPath.Under((string)("TestCase"), (string)("BattleCommon.json"));
		}

		public static string GetCommonFullPath()
		{
			return GameCfgPath.Key((string)(KeyTemplate.MakeCommonRelativePath()));
		}

		public static KeyTemplate LoadCommon()
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_02cd;
			IL_02cd:
			num = 0;
			goto IL_000c;
			IL_000c:
			object obj = default;
			KeyTemplate keyTemplate3 = default;
			object obj7 = default;
			KeyTemplate keyTemplate = default;
			string text3 = default;
			long num3 = default;
			KeyTemplate keyTemplate5 = default;
			string text = default;
			string text2 = default;
			KeyTemplate keyTemplate10 = default;
			KeyTemplate keyTemplate8 = default;
			object obj12 = default;
			object obj2 = default;
			object obj11 = default;
			KeyTemplate keyTemplate7 = default;
			object obj4 = default;
			object obj8 = default;
			while (true)
			{
				object obj9;
				KeyTemplate keyTemplate4;
				long num2;
				KeyTemplate keyTemplate11;
				KeyTemplate keyTemplate9;
				object obj13;
				KeyTemplate keyTemplate2;
				object obj6;
				object obj5;
				KeyTemplate keyTemplate6;
				object obj10;
				object obj3;
				switch (num)
				{
				case 5:
					obj9 = obj;
					TraceRt.WO((obj9), (186821992));
					goto IL_03ce;
				case 19:
					keyTemplate3.loadedFullPath = (string)obj7;
					keyTemplate4 = keyTemplate;
					num2 = File.GetLastWriteTimeUtc(text3).Ticks;
					if (TraceRt.On)
					{
						num3 = num2;
						keyTemplate5 = keyTemplate4;
						num = 18;
						continue;
					}
					goto IL_03b0;
				case 12:
					keyTemplate = KeyTemplate.Deserialize((string)(text), (string)(text2));
					if (keyTemplate != null)
					{
						num = 16;
						continue;
					}
					return null;
				case 4:
					keyTemplate11 = keyTemplate10;
					keyTemplate9 = keyTemplate8;
					obj13 = obj12;
					TraceRt.WO((obj13), (271314136));
					goto IL_034e;
				case 20:
					keyTemplate2 = keyTemplate3;
					obj6 = obj7;
					TraceRt.WO((obj6), (122089518));
					goto IL_0390;
				case 16:
					keyTemplate2 = keyTemplate;
					obj6 = text3;
					if (TraceRt.On)
					{
						obj7 = obj6;
						keyTemplate3 = keyTemplate2;
						num = 20;
						continue;
					}
					goto IL_0390;
				case 2:
					obj5 = obj2;
					TraceRt.WO((obj5), (226833901));
					goto IL_0304;
				case 15:
					keyTemplate6 = keyTemplate10;
					keyTemplate8.loadedFullPath = (string)obj12;
					obj10 = ZString.Format((string)("通用模板尚不存在，将在明确保存时创建：{0}"), (string)(text3));
					if (TraceRt.On)
					{
						obj11 = obj10;
						keyTemplate7 = keyTemplate6;
						num = 13;
						continue;
					}
					goto IL_0370;
				case 8:
					keyTemplate5.loadedWriteTicks = num3;
					((KeyTemplate)(keyTemplate)).Organize((((byte)(0))) != 0);
					obj9 = ZString.Format((string)("当前使用：{0}"), (string)(text3));
					if (TraceRt.On)
					{
						obj = obj9;
						num = 5;
						continue;
					}
					goto IL_03ce;
				case 7:
					keyTemplate11 = new KeyTemplate();
					keyTemplate9 = keyTemplate11;
					obj13 = text3;
					if (TraceRt.On)
					{
						obj12 = obj13;
						keyTemplate8 = keyTemplate9;
						keyTemplate10 = keyTemplate11;
						num = 4;
						continue;
					}
					goto IL_034e;
				case 6:
					obj3 = obj4;
					TraceRt.WO((obj3), (347521372));
					goto IL_0320;
				case 10:
				{
					KeyTemplate result = keyTemplate7;
					LastLoadInfo = (string)obj11;
					return result;
				}
				case 17:
					LastLoadInfo = (string)obj4;
					text2 = KeyTemplate.MakeCommonRelativePath();
					text3 = KeyTemplate.GetCommonFullPath();
					obj8 = (File.Exists(text3) ? File.ReadAllText(text3) : null);
					num = 1;
					continue;
				case 0:
					obj5 = null;
					if (TraceRt.On)
					{
						obj2 = obj5;
						num = 2;
						continue;
					}
					goto IL_0304;
				case 13:
					keyTemplate6 = keyTemplate7;
					obj10 = obj11;
					TraceRt.WO((obj10), (0x53487B68 ^ 1389127559));
					goto IL_0370;
				case 1:
					text = (string)obj8;
					num = ((!string.IsNullOrEmpty(text)) ? 14 : 7);
					continue;
				case 18:
					keyTemplate4 = keyTemplate5;
					num2 = TraceRt.WL((num3), (341186564));
					goto IL_03b0;
				case 14:
					if (KeyTemplate.RejectLegacyFakeSptContent((string)(text), (string)(text2)))
					{
						return null;
					}
					num = 12;
					continue;
				case 3:
					LastLoadError = (string)obj2;
					obj3 = null;
					if (TraceRt.On)
					{
						obj4 = obj3;
						num = 6;
						continue;
					}
					goto IL_0320;
				case 9:
					{
						LastLoadInfo = (string)obj;
						return keyTemplate;
					}
					IL_0304:
					obj2 = obj5;
					num = 3;
					continue;
					IL_03ce:
					obj = obj9;
					num = 9;
					continue;
					IL_0390:
					obj7 = obj6;
					keyTemplate3 = keyTemplate2;
					num = 19;
					continue;
					IL_034e:
					obj12 = obj13;
					keyTemplate8 = keyTemplate9;
					keyTemplate10 = keyTemplate11;
					num = 15;
					continue;
					IL_0320:
					obj4 = obj3;
					num = 17;
					continue;
					IL_03b0:
					num3 = num2;
					keyTemplate5 = keyTemplate4;
					num = 8;
					continue;
					IL_0370:
					obj11 = obj10;
					keyTemplate7 = keyTemplate6;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((359391041));
			goto IL_02cd;
		}

		private static bool RejectLegacyFakeSptContent(string jsonStr, string relative)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_004e;
			IL_004e:
			num = 4;
			goto IL_000b;
			IL_000b:
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj;
				switch (num)
				{
				case 2:
					obj4 = obj3;
					TraceRt.WO((obj4), (ExprUtility.Xor((-1174320059), (-1431618921))));
					goto IL_0156;
				case 4:
					num = (jsonStr.Contains("\"cases\"") ? 5 : 8);
					continue;
				case 8:
					num = (jsonStr.Contains("\"spt\"") ? 6 : 1);
					continue;
				case 9:
					LastLoadError = (string)obj3;
					return (byte)(1) != 0;
				case 0:
					LastLoadError = (string)obj2;
					return (byte)(1) != 0;
				case 5:
					obj4 = ZString.Format((string)("检测到旧 TestCaseSet 基准结构：{0}。本版不再自动迁移假剧本基准，请保留原文件并按新方案重新配置。"), (string)(relative));
					if (TraceRt.On)
					{
						obj3 = obj4;
						num = 2;
						continue;
					}
					goto IL_0156;
				case 7:
					obj = obj2;
					TraceRt.WO((obj), (20830295));
					goto IL_016e;
				case 6:
					obj = ZString.Format((string)("检测到旧假剧本关联字段 spt：{0}。战斗基准不再支持假剧本配置、执行或转换，请按 keys/tracks/op 重新配置；原文件未修改。"), (string)(relative));
					if (TraceRt.On)
					{
						obj2 = obj;
						num = 7;
						continue;
					}
					goto IL_016e;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0156:
					obj3 = obj4;
					num = 9;
					continue;
					IL_016e:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((74275004));
			goto IL_004e;
		}

		private static KeyTemplate Deserialize(string jsonStr, string relative)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((389074589));
			}
			KeyTemplate keyTemplate;
			int num;
			try
			{
				keyTemplate = 0 switch
				{
					_ => JSONSerializer.Deserialize<KeyTemplate>((string)(jsonStr)), 
				};
			}
			catch (Exception ex)
			{
				num = 0;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 1:
						obj2 = obj;
						TraceRt.WO((obj2), (81082362));
						goto IL_00ce;
					default:
					{
						Exception ex2 = ex;
						obj2 = ZString.Format((string)("模板解析失败：{0}，{1}"), (string)(relative), (string)(ex2.Message));
						if (TraceRt.On)
						{
							obj = obj2;
							num = 1;
							break;
						}
						goto IL_00ce;
					}
					case 2:
						{
							LastLoadError = (string)obj;
							return null;
						}
						IL_00ce:
						obj = obj2;
						num = 2;
						break;
					}
				}
			}
			num = ((keyTemplate == null) ? 0 : 1);
			object obj5 = default;
			object obj4 = default;
			while (true)
			{
				object obj6;
				object obj3;
				switch (num)
				{
				case 1:
					if (keyTemplate.schemaVersion <= 3)
					{
						return keyTemplate;
					}
					num = 5;
					continue;
				case 3:
					obj6 = obj5;
					TraceRt.WO((obj6), (268635241));
					break;
				case 5:
					obj6 = ZString.Format((string)("模板由更新版本创建（schema {0} > {1}），为避免静默丢数据已拒绝读取。"), (keyTemplate.schemaVersion), (3));
					if (TraceRt.On)
					{
						obj5 = obj6;
						num = 3;
						continue;
					}
					break;
				case 2:
					LastLoadError = (string)obj4;
					return null;
				default:
					obj3 = ZString.Format((string)("模板解析失败：{0}"), (string)(relative));
					if (TraceRt.On)
					{
						obj4 = obj3;
						num = 6;
						continue;
					}
					goto IL_01e7;
				case 4:
					LastLoadError = (string)obj5;
					return null;
				case 6:
					{
						obj3 = obj4;
						TraceRt.WO((obj3), (442017348));
						goto IL_01e7;
					}
					IL_01e7:
					obj4 = obj3;
					num = 2;
					continue;
				}
				obj5 = obj6;
				num = 4;
			}
		}

		public bool IsSourceModifiedExternally()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((File.GetLastWriteTimeUtc(loadedFullPath).Ticks == loadedWriteTicks) ? 1 : 0) == 0;
				case 5:
					if (File.Exists(loadedFullPath))
					{
						num = 4;
						break;
					}
					goto IL_006e;
				default:
					if (!string.IsNullOrEmpty(loadedFullPath))
					{
						num = 5;
						break;
					}
					goto IL_006e;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((loadedWriteTicks != 0L) ? 3 : 2);
					break;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_006e:
					num = 1;
					break;
				}
			}
		}

		public void SaveCommon()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((KeyTemplate)(this)).SaveToPath((string)(KeyTemplate.GetCommonFullPath()), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((384732663));
			goto IL_002f;
		}

		public static KeyTemplate Load(int characterId, EKeyTemplateType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_00d8;
			IL_00d8:
			num = 19;
			goto IL_000c;
			IL_000c:
			object obj4 = default;
			object obj7 = default;
			KeyTemplate keyTemplate6 = default;
			object obj11 = default;
			string text7 = default;
			object obj3 = default;
			string text4 = default;
			string text = default;
			object obj16 = default;
			KeyTemplate keyTemplate4 = default;
			long num4 = default;
			KeyTemplate keyTemplate3 = default;
			object obj = default;
			object obj13 = default;
			object obj9 = default;
			string text3 = default;
			string text2 = default;
			KeyTemplate keyTemplate2 = default;
			int num3 = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			object obj2 = default;
			string text6 = default;
			string text5 = default;
			while (true)
			{
				KeyTemplate keyTemplate5;
				object obj10;
				object obj15;
				KeyTemplate keyTemplate7;
				long num5;
				object obj14;
				object obj8;
				object obj5;
				object obj12;
				object obj6;
				KeyTemplate keyTemplate;
				int num2;
				switch (num)
				{
				case 1:
					LastLoadInfo = (string)obj4;
					goto IL_059d;
				case 4:
					LastLoadInfo = (string)obj7;
					goto IL_059d;
				case 21:
					keyTemplate5 = keyTemplate6;
					obj10 = obj11;
					TraceRt.WO((obj10), (ExprUtility.Multiply((860022749), (1584141586))));
					goto IL_0519;
				case 15:
					text7 = (string)obj3;
					text4 = File.ReadAllText(text7);
					if (KeyTemplate.RejectLegacyFakeSptContent((string)(text4), (string)(text)))
					{
						return null;
					}
					num = 7;
					continue;
				case 13:
					obj15 = obj16;
					TraceRt.WO((obj15), (337458501));
					goto IL_0487;
				case 8:
					keyTemplate6.loadedFullPath = (string)obj11;
					keyTemplate7 = keyTemplate4;
					num5 = File.GetLastWriteTimeUtc(text7).Ticks;
					if (TraceRt.On)
					{
						num4 = num5;
						keyTemplate3 = keyTemplate7;
						num = 28;
						continue;
					}
					goto IL_0539;
				case 19:
					obj15 = null;
					if (TraceRt.On)
					{
						obj16 = obj15;
						num = 13;
						continue;
					}
					goto IL_0487;
				case 14:
					obj14 = obj;
					TraceRt.WO((obj14), (94968664));
					goto IL_058f;
				case 12:
					LastLoadError = (string)obj13;
					return null;
				case 7:
					keyTemplate4 = KeyTemplate.Deserialize((string)(text4), (string)(text));
					if (keyTemplate4 != null)
					{
						num = 26;
						continue;
					}
					return null;
				case 5:
					obj8 = obj9;
					TraceRt.WO((obj8), (53787110));
					goto IL_04a3;
				case 0:
					obj5 = ZString.Format((string)("新旧模板同时存在；当前只使用新位置：{0}（旧文件保留：{1}）"), (string)(text3), (string)(text2));
					if (TraceRt.On)
					{
						obj4 = obj5;
						num = 10;
						continue;
					}
					goto IL_0557;
				case 3:
					LastLoadError = (string)obj16;
					obj8 = null;
					if (TraceRt.On)
					{
						obj9 = obj8;
						num = 5;
						continue;
					}
					goto IL_04a3;
				case 23:
					obj14 = ZString.Format((string)("当前使用：{0}"), (string)(text3));
					if (TraceRt.On)
					{
						obj = obj14;
						num = 14;
						continue;
					}
					goto IL_058f;
				case 10:
					obj5 = obj4;
					TraceRt.WO((obj5), (77676112));
					goto IL_0557;
				case 22:
					keyTemplate2.loadedFromLegacyPath = (byte)num3 != 0;
					keyTemplate5 = keyTemplate4;
					obj10 = text7;
					if (TraceRt.On)
					{
						obj11 = obj10;
						keyTemplate6 = keyTemplate5;
						num = 21;
						continue;
					}
					goto IL_0519;
				case 11:
					obj12 = obj13;
					TraceRt.WO((obj12), (ExprUtility.Xor((212365829), (286592151))));
					goto IL_04bf;
				case 6:
					flag = ((flag2 ? 1 : 0) == 0) & flag3;
					obj2 = (flag ? text6 : text5);
					num = 25;
					continue;
				case 27:
					obj6 = ZString.Format((string)("当前使用兼容旧位置：{0}。浏览/运行不会自动搬迁。"), (string)(text2));
					if (TraceRt.On)
					{
						obj7 = obj6;
						num = 16;
						continue;
					}
					goto IL_0573;
				case 28:
					keyTemplate7 = keyTemplate3;
					num5 = TraceRt.WL((num4), (226827958));
					goto IL_0539;
				case 2:
					LastLoadInfo = (string)obj9;
					text5 = KeyTemplate.MakeRelativePath((characterId), (EKeyTemplateType)((int)type));
					text6 = KeyTemplate.MakeLegacyRelativePath((characterId), (EKeyTemplateType)((int)type));
					text3 = KeyTemplate.GetFullPath((characterId), (EKeyTemplateType)((int)type));
					text2 = KeyTemplate.GetLegacyFullPath((characterId), (EKeyTemplateType)((int)type));
					flag2 = File.Exists(text3);
					flag3 = File.Exists(text2);
					num = ((flag2 || flag3) ? 6 : 20);
					continue;
				case 20:
					obj12 = ZString.Format((string)("模板文件不存在。新位置：{0}；兼容旧位置：{1}"), (string)(text3), (string)(text2));
					if (TraceRt.On)
					{
						obj13 = obj12;
						num = 11;
						continue;
					}
					goto IL_04bf;
				case 26:
					keyTemplate = keyTemplate4;
					num2 = (flag ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						keyTemplate2 = keyTemplate;
						num = 24;
						continue;
					}
					goto IL_04f9;
				case 17:
					keyTemplate3.loadedWriteTicks = num4;
					((KeyTemplate)(keyTemplate4)).Organize((((byte)(0))) != 0);
					if (ExprUtility.And((flag2 ? 1 : 0), (flag3 ? 1 : 0)) != 0)
					{
						num = 0;
					}
					else
					{
						num = (flag ? 27 : 23);
					}
					continue;
				case 16:
					obj6 = obj7;
					TraceRt.WO((obj6), (0x247D6B1F ^ 839390435));
					goto IL_0573;
				case 25:
					text = (string)obj2;
					obj3 = (flag ? text2 : text3);
					num = 15;
					continue;
				case 24:
					keyTemplate = keyTemplate2;
					num2 = TraceRt.WI((num3), (477408203));
					goto IL_04f9;
				case 18:
					{
						LastLoadInfo = (string)obj;
						goto IL_059d;
					}
					IL_0557:
					obj4 = obj5;
					num = 1;
					continue;
					IL_04a3:
					obj9 = obj8;
					num = 2;
					continue;
					IL_059d:
					return keyTemplate4;
					IL_04f9:
					num3 = num2;
					keyTemplate2 = keyTemplate;
					num = 22;
					continue;
					IL_058f:
					obj = obj14;
					num = 18;
					continue;
					IL_0519:
					obj11 = obj10;
					keyTemplate6 = keyTemplate5;
					num = 8;
					continue;
					IL_0573:
					obj7 = obj6;
					num = 4;
					continue;
					IL_0539:
					num4 = num5;
					keyTemplate3 = keyTemplate7;
					num = 17;
					continue;
					IL_04bf:
					obj13 = obj12;
					num = 12;
					continue;
					IL_0487:
					obj16 = obj15;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((187816148), (characterId));
			goto IL_00d8;
		}

		private void Organize(bool forSave)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_05a7;
			IL_05a7:
			num = 38;
			goto IL_000b;
			IL_000b:
			object obj17 = default;
			KeyTemplate keyTemplate3 = default;
			KeyTemplateRow keyTemplateRow4 = default;
			object obj2 = default;
			object obj7 = default;
			KeyTemplateRow keyTemplateRow13 = default;
			KeyTemplateRow keyTemplateRow25 = default;
			object obj19 = default;
			object obj13 = default;
			KeyTemplateRow keyTemplateRow19 = default;
			KeyTemplate keyTemplate8 = default;
			int num4 = default;
			KeyTemplateRow keyTemplateRow17 = default;
			object obj11 = default;
			KeyTemplateRow keyTemplateRow3 = default;
			int num2 = default;
			List<KeyTemplateRow> list4 = default;
			KeyTemplate keyTemplate6 = default;
			object obj8 = default;
			KeyTemplateRow keyTemplateRow14 = default;
			KeyTemplateRow keyTemplateRow8 = default;
			object obj4 = default;
			object obj10 = default;
			KeyTemplateRow keyTemplateRow16 = default;
			List<KeyTemplateRow> list = default;
			KeyTemplate keyTemplate = default;
			KeyTemplateRow keyTemplateRow6 = default;
			KeyTemplateRow keyTemplateRow = default;
			object obj = default;
			KeyTemplateRow keyTemplateRow10 = default;
			object obj15 = default;
			KeyTemplateRow keyTemplateRow11 = default;
			object obj5 = default;
			while (true)
			{
				KeyTemplate keyTemplate4;
				object obj18;
				KeyTemplateRow keyTemplateRow12;
				object obj6;
				KeyTemplateRow keyTemplateRow18;
				object obj12;
				KeyTemplate keyTemplate7;
				int num3;
				KeyTemplateRow keyTemplateRow24;
				string text5;
				KeyTemplateRow keyTemplateRow15;
				object obj9;
				KeyTemplate keyTemplate5;
				List<KeyTemplateRow> list3;
				KeyTemplateRow keyTemplateRow20;
				object obj14;
				KeyTemplateRow keyTemplateRow21;
				string text4;
				KeyTemplate keyTemplate2;
				List<KeyTemplateRow> list2;
				KeyTemplateRow keyTemplateRow22;
				object obj16;
				KeyTemplateRow keyTemplateRow5;
				string text2;
				KeyTemplateRow keyTemplateRow9;
				string text3;
				KeyTemplateRow keyTemplateRow2;
				string text;
				KeyTemplateRow keyTemplateRow7;
				object obj3;
				switch (num)
				{
				case 41:
					keyTemplate4 = this;
					obj18 = null;
					if (TraceRt.On)
					{
						obj17 = obj18;
						keyTemplate3 = keyTemplate4;
						num = 19;
						continue;
					}
					goto IL_05dd;
				case 30:
					keyTemplateRow12 = keyTemplateRow4;
					obj6 = obj2;
					if (TraceRt.On)
					{
						obj7 = obj6;
						keyTemplateRow13 = keyTemplateRow12;
						num = 2;
						continue;
					}
					goto IL_06af;
				case 35:
					keyTemplateRow18 = keyTemplateRow25;
					obj12 = obj19;
					if (TraceRt.On)
					{
						obj13 = obj12;
						keyTemplateRow19 = keyTemplateRow18;
						num = 22;
						continue;
					}
					goto IL_076e;
				case 21:
					keyTemplate7 = keyTemplate8;
					num3 = TraceRt.WI((num4), (34849254));
					goto IL_05fb;
				case 34:
					keyTemplateRow24 = keyTemplateRow25;
					text5 = string.Empty;
					goto IL_0750;
				case 24:
					keyTemplateRow17.preset = (string)obj11;
					keyTemplateRow24 = keyTemplateRow3;
					text5 = keyTemplateRow3.op;
					if (text5 == null)
					{
						obj19 = text5;
						keyTemplateRow25 = keyTemplateRow24;
						num = 34;
						continue;
					}
					goto IL_0750;
				case 1:
					keyTemplate3.legacyRows = (List<KeyTemplateRow>)obj17;
					if (forSave)
					{
						num = 6;
						continue;
					}
					goto IL_0452;
				case 7:
					keyTemplateRow15 = keyTemplateRow17;
					obj9 = obj11;
					TraceRt.WO((obj9), (488534778));
					goto IL_0732;
				case 22:
					keyTemplateRow18 = keyTemplateRow19;
					obj12 = obj13;
					TraceRt.WO((obj12), (345588171));
					goto IL_076e;
				case 42:
					if (string.IsNullOrEmpty(keyTemplateRow3.id))
					{
						num = 14;
						continue;
					}
					goto IL_0377;
				case 40:
					if (rows.Count != 0)
					{
						goto IL_010d;
					}
					goto IL_0275;
				case 29:
					if (num2 >= rows.Count)
					{
						return;
					}
					num = 37;
					continue;
				case 18:
					keyTemplate5 = this;
					list3 = new List<KeyTemplateRow>();
					if (TraceRt.On)
					{
						list4 = list3;
						keyTemplate6 = keyTemplate5;
						num = 4;
						continue;
					}
					goto IL_0619;
				case 14:
					keyTemplateRow20 = keyTemplateRow3;
					obj14 = TestStableId.NewId((IEnumerable<string>)(null), (string)(""));
					if (TraceRt.On)
					{
						obj8 = obj14;
						keyTemplateRow14 = keyTemplateRow20;
						num = 44;
						continue;
					}
					goto IL_0637;
				case 36:
					keyTemplate6.rows = list4;
					return;
				case 27:
					keyTemplate8.schemaVersion = num4;
					goto IL_0452;
				case 6:
					keyTemplate7 = this;
					num3 = 3;
					if (TraceRt.On)
					{
						num4 = num3;
						keyTemplate8 = keyTemplate7;
						num = 21;
						continue;
					}
					goto IL_05fb;
				case 32:
					num2 += 1;
					goto IL_0547;
				case 43:
					keyTemplateRow8.actor = (string)obj4;
					keyTemplateRow21 = keyTemplateRow3;
					text4 = keyTemplateRow3.preset;
					if (text4 == null)
					{
						obj10 = text4;
						keyTemplateRow16 = keyTemplateRow21;
						num = 33;
						continue;
					}
					goto IL_0714;
				case 19:
					keyTemplate4 = keyTemplate3;
					obj18 = obj17;
					TraceRt.WO((obj18), (456776980));
					goto IL_05dd;
				case 4:
					keyTemplate5 = keyTemplate6;
					list3 = list4;
					TraceRt.WO((list3), (253437838));
					goto IL_0619;
				case 15:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0547;
				case 2:
					keyTemplateRow12 = keyTemplateRow13;
					obj6 = obj7;
					TraceRt.WO((obj6), (174733127));
					goto IL_06af;
				case 38:
					if (rows != null)
					{
						num = 40;
						continue;
					}
					goto IL_0275;
				case 12:
					keyTemplate2 = this;
					list2 = legacyRows;
					if (TraceRt.On)
					{
						list = list2;
						keyTemplate = keyTemplate2;
						num = 0;
						continue;
					}
					goto IL_05c0;
				case 31:
				{
					keyTemplateRow13.keys = (string)obj7;
					KeyTemplateRow keyTemplateRow23 = keyTemplateRow3;
					if (!string.IsNullOrEmpty(keyTemplateRow3.actor))
					{
						keyTemplateRow6 = keyTemplateRow23;
						num = 20;
					}
					else
					{
						keyTemplateRow6 = keyTemplateRow23;
						num = 10;
					}
					continue;
				}
				case 23:
					num = ((rows == null) ? 18 : 15);
					continue;
				case 5:
					keyTemplateRow22 = keyTemplateRow;
					obj16 = obj;
					TraceRt.WO((obj16), (127843083));
					goto IL_0673;
				case 10:
					keyTemplateRow5 = keyTemplateRow6;
					text2 = "subject";
					goto IL_06d8;
				case 45:
					keyTemplateRow22 = keyTemplateRow10;
					obj16 = obj15;
					if (TraceRt.On)
					{
						obj = obj16;
						keyTemplateRow = keyTemplateRow22;
						num = 5;
						continue;
					}
					goto IL_0673;
				case 3:
					keyTemplateRow9 = keyTemplateRow3;
					text3 = keyTemplateRow3.name;
					if (text3 == null)
					{
						obj15 = text3;
						keyTemplateRow10 = keyTemplateRow9;
						num = 26;
						continue;
					}
					goto IL_0655;
				case 28:
					keyTemplateRow2 = keyTemplateRow4;
					text = string.Empty;
					goto IL_0691;
				case 11:
					if (legacyRows != null)
					{
						num = 8;
						continue;
					}
					goto IL_010d;
				case 9:
					keyTemplateRow19.op = (string)obj13;
					goto IL_01d2;
				case 33:
					keyTemplateRow21 = keyTemplateRow16;
					text4 = string.Empty;
					goto IL_0714;
				case 44:
					keyTemplateRow20 = keyTemplateRow14;
					obj14 = obj8;
					TraceRt.WO((obj14), (495222257));
					goto IL_0637;
				case 25:
					keyTemplateRow15 = keyTemplateRow16;
					obj9 = obj10;
					if (TraceRt.On)
					{
						obj11 = obj9;
						keyTemplateRow17 = keyTemplateRow15;
						num = 7;
						continue;
					}
					goto IL_0732;
				case 47:
					keyTemplateRow14.id = (string)obj8;
					goto IL_0377;
				case 37:
					keyTemplateRow3 = rows[num2];
					if (keyTemplateRow3 != null)
					{
						num = 42;
						continue;
					}
					goto IL_01d2;
				case 0:
					keyTemplate2 = keyTemplate;
					list2 = list;
					TraceRt.WO((list2), (308373496));
					goto IL_05c0;
				case 46:
					keyTemplateRow7 = keyTemplateRow11;
					obj3 = obj5;
					if (TraceRt.On)
					{
						obj4 = obj3;
						keyTemplateRow8 = keyTemplateRow7;
						num = 16;
						continue;
					}
					goto IL_06f6;
				case 26:
					keyTemplateRow9 = keyTemplateRow10;
					text3 = string.Empty;
					goto IL_0655;
				case 16:
					keyTemplateRow7 = keyTemplateRow8;
					obj3 = obj4;
					TraceRt.WO((obj3), (476150905));
					goto IL_06f6;
				case 8:
					if (legacyRows.Count > 0)
					{
						num = 12;
						continue;
					}
					goto IL_010d;
				case 17:
					keyTemplate.rows = list;
					goto IL_010d;
				case 20:
					keyTemplateRow5 = keyTemplateRow6;
					text2 = keyTemplateRow3.actor;
					goto IL_06d8;
				case 39:
					{
						keyTemplateRow.name = (string)obj;
						keyTemplateRow2 = keyTemplateRow3;
						text = keyTemplateRow3.keys;
						if (text == null)
						{
							obj2 = text;
							keyTemplateRow4 = keyTemplateRow2;
							num = 28;
							continue;
						}
						goto IL_0691;
					}
					IL_010d:
					num = 41;
					continue;
					IL_06f6:
					obj4 = obj3;
					keyTemplateRow8 = keyTemplateRow7;
					num = 43;
					continue;
					IL_0377:
					num = 3;
					continue;
					IL_01d2:
					num = 32;
					continue;
					IL_0691:
					obj2 = text;
					keyTemplateRow4 = keyTemplateRow2;
					num = 30;
					continue;
					IL_0732:
					obj11 = obj9;
					keyTemplateRow17 = keyTemplateRow15;
					num = 24;
					continue;
					IL_0655:
					obj15 = text3;
					keyTemplateRow10 = keyTemplateRow9;
					num = 45;
					continue;
					IL_06d8:
					obj5 = text2;
					keyTemplateRow11 = keyTemplateRow5;
					num = 46;
					continue;
					IL_0673:
					obj = obj16;
					keyTemplateRow = keyTemplateRow22;
					num = 39;
					continue;
					IL_05dd:
					obj17 = obj18;
					keyTemplate3 = keyTemplate4;
					num = 1;
					continue;
					IL_0452:
					num = 23;
					continue;
					IL_06af:
					obj7 = obj6;
					keyTemplateRow13 = keyTemplateRow12;
					num = 31;
					continue;
					IL_05c0:
					list = list2;
					keyTemplate = keyTemplate2;
					num = 17;
					continue;
					IL_0750:
					obj19 = text5;
					keyTemplateRow25 = keyTemplateRow24;
					num = 35;
					continue;
					IL_0714:
					obj10 = text4;
					keyTemplateRow16 = keyTemplateRow21;
					num = 25;
					continue;
					IL_0547:
					num = 29;
					continue;
					IL_05fb:
					num4 = num3;
					keyTemplate8 = keyTemplate7;
					num = 27;
					continue;
					IL_0637:
					obj8 = obj14;
					keyTemplateRow14 = keyTemplateRow20;
					num = 47;
					continue;
					IL_0619:
					list4 = list3;
					keyTemplate6 = keyTemplate5;
					num = 36;
					continue;
					IL_076e:
					obj13 = obj12;
					keyTemplateRow19 = keyTemplateRow18;
					num = 9;
					continue;
					IL_0275:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E1((350035315), (forSave ? 1 : 0));
			goto IL_05a7;
		}

		public void Save(int characterId, EKeyTemplateType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 3;
			goto IL_000b;
			IL_000b:
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 1:
					if (string.IsNullOrEmpty(loadedFullPath))
					{
						goto IL_0046;
					}
					text2 = loadedFullPath;
					goto IL_0092;
				case 2:
					text2 = KeyTemplate.GetFullPath((characterId), (EKeyTemplateType)((int)type));
					goto IL_0092;
				case 3:
					if (loadedFromLegacyPath)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 4:
					{
						string text = (string)obj;
						((KeyTemplate)(this)).SaveToPath((string)(text), ((loadedFromLegacyPath ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0092:
					obj = text2;
					num = 4;
					continue;
					IL_0046:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((302730666), (characterId));
			goto IL_003e;
		}

		public void MigrateToTypeDirectory(int characterId, EKeyTemplateType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((KeyTemplate)(this)).SaveToPath((string)(KeyTemplate.GetFullPath((characterId), (EKeyTemplateType)((int)type))), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E1((26225540), (characterId));
			goto IL_0029;
		}

		public static bool HasNewAndLegacyFiles(int characterId, EKeyTemplateType type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return File.Exists(KeyTemplate.GetLegacyFullPath((characterId), (EKeyTemplateType)((int)type)));
				case 1:
					return (byte)(0) != 0;
				}
				num = (File.Exists(KeyTemplate.GetFullPath((characterId), (EKeyTemplateType)((int)type))) ? 2 : 1);
			}
		}

		private void SaveToPath(string full, bool legacy)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0164;
			IL_0164:
			num = 4;
			goto IL_0008;
			IL_0008:
			KeyTemplate keyTemplate5 = default;
			int num4 = default;
			long num2 = default;
			KeyTemplate keyTemplate = default;
			object obj2 = default;
			KeyTemplate keyTemplate3 = default;
			string directoryName = default;
			while (true)
			{
				KeyTemplate keyTemplate6;
				long num5;
				KeyTemplate keyTemplate4;
				int num3;
				KeyTemplate keyTemplate2;
				object obj;
				switch (num)
				{
				case 6:
					keyTemplate5.loadedFromLegacyPath = (byte)num4 != 0;
					keyTemplate6 = this;
					num5 = File.GetLastWriteTimeUtc(full).Ticks;
					if (TraceRt.On)
					{
						num2 = num5;
						keyTemplate = keyTemplate6;
						num = 3;
						continue;
					}
					goto IL_0234;
				case 7:
					keyTemplate4 = keyTemplate5;
					num3 = TraceRt.WI((num4), (278437597));
					goto IL_0216;
				case 8:
				{
					string contents = JSONSerializer.Serialize((System.Type)(typeof(KeyTemplate)), (this), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					File.WriteAllText(full, contents, Encoding.UTF8);
					keyTemplate2 = this;
					obj = full;
					if (TraceRt.On)
					{
						obj2 = obj;
						keyTemplate3 = keyTemplate2;
						num = 10;
						continue;
					}
					goto IL_01f8;
				}
				case 2:
					Directory.CreateDirectory(directoryName);
					goto IL_003f;
				case 3:
					keyTemplate6 = keyTemplate;
					num5 = TraceRt.WL((num2), (ExprUtility.Add((-2041075958), (-1796120649))));
					goto IL_0234;
				case 1:
					if (!Directory.Exists(directoryName))
					{
						num = 2;
						continue;
					}
					goto IL_003f;
				case 4:
					((KeyTemplate)(this)).Organize((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					directoryName = Path.GetDirectoryName(full);
					if (!string.IsNullOrEmpty(directoryName))
					{
						num = 1;
						continue;
					}
					goto IL_003f;
				case 9:
					keyTemplate3.loadedFullPath = (string)obj2;
					keyTemplate4 = this;
					num3 = (legacy ? 1 : 0);
					if (TraceRt.On)
					{
						num4 = num3;
						keyTemplate5 = keyTemplate4;
						num = 7;
						continue;
					}
					goto IL_0216;
				case 10:
					keyTemplate2 = keyTemplate3;
					obj = obj2;
					TraceRt.WO((obj), (7462886));
					goto IL_01f8;
				case 0:
					{
						keyTemplate.loadedWriteTicks = num2;
						return;
					}
					IL_0216:
					num4 = num3;
					keyTemplate5 = keyTemplate4;
					num = 6;
					continue;
					IL_003f:
					num = 8;
					continue;
					IL_0234:
					num2 = num5;
					keyTemplate = keyTemplate6;
					num = 0;
					continue;
					IL_01f8:
					obj2 = obj;
					keyTemplate3 = keyTemplate2;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E1((261807853), (legacy ? 1 : 0));
			goto IL_0164;
		}

		public void CollectForStyle(int styleId, List<KeyTemplateRow> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<KeyTemplateRow> list = default;
			KeyTemplateRow current = default;
			List<KeyTemplateRow> list3 = default;
			KeyTemplateRow keyTemplateRow2 = default;
			while (true)
			{
				List<KeyTemplateRow> list4;
				switch (num)
				{
				case 3:
					list4 = list;
					TraceRt.WS((79156555));
					goto IL_007d;
				case 0:
					list4 = ret;
					if (TraceRt.On)
					{
						list = list4;
						num = 3;
						continue;
					}
					goto IL_007d;
				case 1:
					{
						list.Clear();
						List<KeyTemplateRow>.Enumerator enumerator = rows.GetEnumerator();
						try
						{
							while (true)
							{
								num = 5;
								while (true)
								{
									List<KeyTemplateRow> list2;
									KeyTemplateRow keyTemplateRow;
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										list2 = list3;
										keyTemplateRow = keyTemplateRow2;
										TraceRt.WS((239053616));
										goto IL_0147;
									case 0:
										list3.Add(keyTemplateRow2);
										break;
									case 1:
										if (((KeyTemplateRow)(current)).MatchesStyle((styleId)))
										{
											num = 4;
											continue;
										}
										break;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return;
									case 4:
										{
											list2 = ret;
											keyTemplateRow = current;
											if (TraceRt.On)
											{
												keyTemplateRow2 = keyTemplateRow;
												list3 = list2;
												num = 2;
												continue;
											}
											goto IL_0147;
										}
										IL_0147:
										keyTemplateRow2 = keyTemplateRow;
										list3 = list2;
										num = 0;
										continue;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_007d:
					list = list4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((368395294), (styleId));
			goto IL_0020;
		}

		public KeyTemplateRow FindEntry(string entryId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 1;
			goto IL_0008;
			IL_0008:
			KeyTemplateRow current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!string.IsNullOrEmpty(entryId))
					{
						goto IL_003a;
					}
					return null;
				case 2:
				{
					List<KeyTemplateRow>.Enumerator enumerator = rows.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0087:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (current.id == entryId)
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_006f;
								case 1:
									return current;
								}
								goto IL_0087;
								continue;
								end_IL_006f:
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
					return null;
				}
				}
				break;
				IL_003a:
				num = 2;
			}
			TraceRt.E0((156265113));
			goto IL_0053;
		}
	}
}
