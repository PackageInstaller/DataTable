namespace cfg.CommonEffect
{
	[Serializable]
	[Name("增加状态效果id", 0)]
	public sealed class AddStatusEffetInfo : CultivationEffectBase
	{
		[fsSerializeAs("EffectId")]
		[LubanName("EffectId")]
		private List<int> __EffectId;

		public const int __ID__ = -938925247;

		public List<int> EffectId
		{
			get
			{
				return __EffectId;
			}
			set
			{
				__EffectId = value;
			}
		}

		public List<CCultivationEffectInfo> EffectId_Ref { get; private set; }

		public AddStatusEffetInfo(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1650_default;
			__obf_state_1650_2:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1650_0;
			__obf_state_1650_default:
				base..ctor(_buf);
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1650_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1650_2;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 0;
			}
		}

		public static AddStatusEffetInfo DeserializeAddStatusEffetInfo(ByteBuf _buf)
		{
			return new AddStatusEffetInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -938925247;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				TbCultivationEffectInfo tbCultivationEffectInfo = (TbCultivationEffectInfo)_tables["CommonEffect.TbCultivationEffectInfo"];
				((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId_Ref = (List<cfg.CommonEffect.CCultivationEffectInfo>)(new List<CCultivationEffectInfo>());
				List<int>.Enumerator enumerator = ((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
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
						int current = enumerator.Current;
						((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId_Ref.Add(((cfg.CommonEffect.TbCultivationEffectInfo)(tbCultivationEffectInfo)).GetOrDefault((current)));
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

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ EffectId:" + StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.AddStatusEffetInfo)(this)).EffectId)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
