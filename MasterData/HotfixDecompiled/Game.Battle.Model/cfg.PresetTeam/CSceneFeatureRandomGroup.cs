namespace cfg.PresetTeam
{
	[Serializable]
	public sealed class CSceneFeatureRandomGroup : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("data")]
		[LubanName("data")]
		private List<SceneFeatureRandomData> __data;

		public const int __ID__ = -1317643199;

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

		public List<SceneFeatureRandomData> Data
		{
			get
			{
				return __data;
			}
			set
			{
				__data = value;
			}
		}

		public CSceneFeatureRandomGroup(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1579_default;
			__obf_state_1579_0:
				{
					SceneFeatureRandomData item = cfg.PresetTeam.SceneFeatureRandomData.DeserializeSceneFeatureRandomData((ByteBuf)(_buf));
					((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Data.Add(item);
					num2 += 1;
					goto IL_004f;
				}
			__obf_state_1579_default:
				base..ctor();
				((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Data = (List<cfg.PresetTeam.SceneFeatureRandomData>)(new List<SceneFeatureRandomData>(num3));
				num2 = 0;
				goto IL_004f;
			__obf_state_1579_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1579_0;
					}
					return;
				}
			IL_004f:
				goto __obf_state_1579_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1580_default;
			__obf_state_1580_2:
				if (num3 < num2)
				{
					goto __obf_state_1580_0;
				}
				return;
			__obf_state_1580_0:
				{
					SceneFeatureRandomData item = cfg.PresetTeam.SceneFeatureRandomData.DeserializeSceneFeatureRandomData((ByteBuf)(_buf));
					((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Data.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1580_default:
				{
					((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Data = (List<cfg.PresetTeam.SceneFeatureRandomData>)(new List<SceneFeatureRandomData>(num2));
					num3 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1580_2;


		}

		public static CSceneFeatureRandomGroup DeserializeCSceneFeatureRandomGroup(ByteBuf _buf)
		{
			return new CSceneFeatureRandomGroup(_buf);
		}

		public override int GetTypeId()
		{
			return -1317643199;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SceneFeatureRandomData>.Enumerator enumerator = ((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Data.GetEnumerator();
				try
				{
					SceneFeatureRandomData sceneFeatureRandomData = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
								((cfg.PresetTeam.SceneFeatureRandomData)(sceneFeatureRandomData)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								SceneFeatureRandomData current = enumerator.Current;
								if (current == null)
								{
									sceneFeatureRandomData = current;
									num = 2;
								}
								else
								{
									sceneFeatureRandomData = current;
									num = 0;
								}
								continue;
							}
							case 2:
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
				List<SceneFeatureRandomData>.Enumerator enumerator = ((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Data.GetEnumerator();
				try
				{
					SceneFeatureRandomData sceneFeatureRandomData = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								SceneFeatureRandomData current = enumerator.Current;
								if (current == null)
								{
									sceneFeatureRandomData = current;
									num = 2;
								}
								else
								{
									sceneFeatureRandomData = current;
									num = 0;
								}
								continue;
							}
							case 2:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((cfg.PresetTeam.SceneFeatureRandomData)(sceneFeatureRandomData)).TranslateText((Func<string, string, string>)(translator));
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Id:";
			array[1] = ((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Name;
			array[4] = ",Data:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.PresetTeam.SceneFeatureRandomData>)(((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Data));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.PresetTeam.CSceneFeatureRandomGroup)(this)).Name.ToString();
		}
	}
}
