namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSkillPhoto : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("skill_groups")]
		[LubanName("skill_groups")]
		private List<CSkillPhotoGroup> __skill_groups;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		public const int __ID__ = 1494648652;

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

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public List<CSkillPhotoGroup> SkillGroups
		{
			get
			{
				return __skill_groups;
			}
			set
			{
				__skill_groups = value;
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

		public CSkillPhoto(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CSkillPhoto)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CSkillPhoto)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSkillPhoto)(this)).SkillGroups = (List<CSkillPhotoGroup>)(new List<CSkillPhotoGroup>(num3));
					num2 = 0;
					goto IL_00d1;
				case 3:
				{
					CSkillPhotoGroup item = CSkillPhotoGroup.DeserializeCSkillPhotoGroup((ByteBuf)(_buf));
					((CSkillPhoto)(this)).SkillGroups.Add(item);
					num2 += 1;
					goto IL_00d1;
				}
				case 2:
					num = ((num2 < num3) ? 3 : 0);
					break;
				case 0:
					{
						((CSkillPhoto)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00d1:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CSkillPhoto)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CSkillPhoto)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSkillPhoto)(this)).SkillGroups = (List<CSkillPhotoGroup>)(new List<CSkillPhotoGroup>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c9;
				case 3:
				{
					CSkillPhotoGroup item = CSkillPhotoGroup.DeserializeCSkillPhotoGroup((ByteBuf)(_buf));
					((CSkillPhoto)(this)).SkillGroups.Add(item);
					num2 += 1;
					goto IL_00c9;
				}
				case 1:
					num = ((num2 < num3) ? 3 : 0);
					break;
				case 0:
					{
						((CSkillPhoto)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00c9:
					num = 1;
					break;
				}
			}
		}

		public static CSkillPhoto DeserializeCSkillPhoto(ByteBuf _buf)
		{
			return new CSkillPhoto(_buf);
		}

		public override int GetTypeId()
		{
			return 1494648652;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSkillPhotoGroup>.Enumerator enumerator = ((CSkillPhoto)(this)).SkillGroups.GetEnumerator();
				try
				{
					CSkillPhotoGroup cSkillPhotoGroup = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 0:
								((CSkillPhotoGroup)(cSkillPhotoGroup)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CSkillPhotoGroup current = enumerator.Current;
								if (current == null)
								{
									cSkillPhotoGroup = current;
									num = 1;
								}
								else
								{
									cSkillPhotoGroup = current;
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
				List<CSkillPhotoGroup>.Enumerator enumerator = ((CSkillPhoto)(this)).SkillGroups.GetEnumerator();
				try
				{
					CSkillPhotoGroup cSkillPhotoGroup = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CSkillPhotoGroup current = enumerator.Current;
								if (current == null)
								{
									cSkillPhotoGroup = current;
									num = 2;
								}
								else
								{
									cSkillPhotoGroup = current;
									num = 1;
								}
								continue;
							}
							case 2:
								break;
							case 1:
								((CSkillPhotoGroup)(cSkillPhotoGroup)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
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
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((CSkillPhoto)(this)).Id.ToString();
			array[2] = ",Desc:";
			array[3] = ((CSkillPhoto)(this)).Desc;
			array[4] = ",SkillGroups:";
			array[5] = StringUtil.CollectionToString((IEnumerable<CSkillPhotoGroup>)(((CSkillPhoto)(this)).SkillGroups));
			array[6] = ",Icon:";
			array[7] = ((CSkillPhoto)(this)).Icon;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CSkillPhoto)(this)).Desc.ToString();
		}
	}
}
