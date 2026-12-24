namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterDetail : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private IPCharacterEnum __ID;

		[fsSerializeAs("ShortDesc")]
		[LubanName("ShortDesc")]
		private string __ShortDesc;

		[fsSerializeAs("TagDesc1")]
		[LubanName("TagDesc1")]
		private string __TagDesc1;

		[fsSerializeAs("TagDesc2")]
		[LubanName("TagDesc2")]
		private string __TagDesc2;

		[fsSerializeAs("TagDesc3")]
		[LubanName("TagDesc3")]
		private string __TagDesc3;

		[fsSerializeAs("LongDesc")]
		[LubanName("LongDesc")]
		private string __LongDesc;

		[fsSerializeAs("CameraController")]
		[LubanName("CameraController")]
		private string __CameraController;

		[fsSerializeAs("SceneProps")]
		[LubanName("SceneProps")]
		private List<CStageSceneProp> __SceneProps;

		public const int __ID__ = -1355567020;

		public IPCharacterEnum ID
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

		public string ShortDesc
		{
			get
			{
				return __ShortDesc;
			}
			set
			{
				__ShortDesc = value;
			}
		}

		public string TagDesc1
		{
			get
			{
				return __TagDesc1;
			}
			set
			{
				__TagDesc1 = value;
			}
		}

		public string TagDesc2
		{
			get
			{
				return __TagDesc2;
			}
			set
			{
				__TagDesc2 = value;
			}
		}

		public string TagDesc3
		{
			get
			{
				return __TagDesc3;
			}
			set
			{
				__TagDesc3 = value;
			}
		}

		public string LongDesc
		{
			get
			{
				return __LongDesc;
			}
			set
			{
				__LongDesc = value;
			}
		}

		public string CameraController
		{
			get
			{
				return __CameraController;
			}
			set
			{
				__CameraController = value;
			}
		}

		public List<CStageSceneProp> SceneProps
		{
			get
			{
				return __SceneProps;
			}
			set
			{
				__SceneProps = value;
			}
		}

		public CCharacterDetail(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1758_default;
			__obf_state_1758_default:
				base..ctor();
				((cfg.ip_character.CCharacterDetail)(this)).ID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				((cfg.ip_character.CCharacterDetail)(this)).ShortDesc = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.ip_character.CCharacterDetail)(this)).TagDesc1 = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.ip_character.CCharacterDetail)(this)).TagDesc2 = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.ip_character.CCharacterDetail)(this)).TagDesc3 = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.ip_character.CCharacterDetail)(this)).LongDesc = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.ip_character.CCharacterDetail)(this)).CameraController = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.ip_character.CCharacterDetail)(this)).SceneProps = (List<cfg.ip_character.CStageSceneProp>)(new List<CStageSceneProp>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1758_1:
				{
					CStageSceneProp item = cfg.ip_character.CStageSceneProp.DeserializeCStageSceneProp((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterDetail)(this)).SceneProps.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			__obf_state_1758_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1758_1;
				}
			IL_001a:
				goto __obf_state_1758_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1759_default;
			__obf_state_1759_1:
				{
					CStageSceneProp item = cfg.ip_character.CStageSceneProp.DeserializeCStageSceneProp((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterDetail)(this)).SceneProps.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0058;
				}
			__obf_state_1759_2:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1759_1;
			__obf_state_1759_default:
				{
					((cfg.ip_character.CCharacterDetail)(this)).ID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterDetail)(this)).ShortDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterDetail)(this)).TagDesc1 = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterDetail)(this)).TagDesc2 = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterDetail)(this)).TagDesc3 = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterDetail)(this)).LongDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterDetail)(this)).CameraController = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterDetail)(this)).SceneProps = (List<cfg.ip_character.CStageSceneProp>)(new List<CStageSceneProp>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_1759_2;


		}

		public static CCharacterDetail DeserializeCCharacterDetail(ByteBuf _buf)
		{
			return new CCharacterDetail(_buf);
		}

		public override int GetTypeId()
		{
			return -1355567020;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStageSceneProp>.Enumerator enumerator = ((cfg.ip_character.CCharacterDetail)(this)).SceneProps.GetEnumerator();
				try
				{
					CStageSceneProp cStageSceneProp = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CStageSceneProp current = enumerator.Current;
								if (current == null)
								{
									cStageSceneProp = current;
									num = 2;
								}
								else
								{
									cStageSceneProp = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((cfg.ip_character.CStageSceneProp)(cStageSceneProp)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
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
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CStageSceneProp>.Enumerator enumerator = ((cfg.ip_character.CCharacterDetail)(this)).SceneProps.GetEnumerator();
				try
				{
					CStageSceneProp cStageSceneProp = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							case 3:
								((cfg.ip_character.CStageSceneProp)(cStageSceneProp)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								CStageSceneProp current = enumerator.Current;
								if (current == null)
								{
									cStageSceneProp = current;
									num = 2;
								}
								else
								{
									cStageSceneProp = current;
									num = 3;
								}
								continue;
							}
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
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
			}
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[0] = "{ ID:";
			array[1] = ((cfg.ip_character.CCharacterDetail)(this)).ID.ToString();
			array[2] = ",ShortDesc:";
			array[3] = ((cfg.ip_character.CCharacterDetail)(this)).ShortDesc;
			array[4] = ",TagDesc1:";
			array[5] = ((cfg.ip_character.CCharacterDetail)(this)).TagDesc1;
			array[6] = ",TagDesc2:";
			array[7] = ((cfg.ip_character.CCharacterDetail)(this)).TagDesc2;
			array[8] = ",TagDesc3:";
			array[9] = ((cfg.ip_character.CCharacterDetail)(this)).TagDesc3;
			array[10] = ",LongDesc:";
			array[11] = ((cfg.ip_character.CCharacterDetail)(this)).LongDesc;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",CameraController:";
			array[13] = ((cfg.ip_character.CCharacterDetail)(this)).CameraController;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",SceneProps:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.CStageSceneProp>)(((cfg.ip_character.CCharacterDetail)(this)).SceneProps));
			array[16] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.ip_character.CCharacterDetail)(this)).ShortDesc.ToString();
		}
	}
}
