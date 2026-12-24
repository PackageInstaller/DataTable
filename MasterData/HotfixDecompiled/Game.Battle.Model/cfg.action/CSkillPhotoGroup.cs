namespace cfg.action
{
	[Serializable]
	public sealed class CSkillPhotoGroup : BeanBase
	{
		[fsSerializeAs("sl")]
		[LubanName("sl")]
		private int __sl;

		[fsSerializeAs("e")]
		[LubanName("e")]
		private int __e;

		public const int __ID__ = -927715693;

		public int Sl
		{
			get
			{
				return __sl;
			}
			set
			{
				__sl = value;
			}
		}

		public CAnimationCutscene Sl_Ref { get; private set; }

		public int E
		{
			get
			{
				return __e;
			}
			set
			{
				__e = value;
			}
		}

		public CAnimationCutscene E_Ref { get; private set; }

		public CSkillPhotoGroup(ByteBuf _buf)
		{
			((CSkillPhotoGroup)(this)).Sl = (((ByteBuf)(_buf)).ReadInt());
			((CSkillPhotoGroup)(this)).E = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSkillPhotoGroup)(this)).Sl = (((ByteBuf)(_buf)).ReadInt());
			((CSkillPhotoGroup)(this)).E = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CSkillPhotoGroup DeserializeCSkillPhotoGroup(ByteBuf _buf)
		{
			return new CSkillPhotoGroup(_buf);
		}

		public override int GetTypeId()
		{
			return -927715693;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CSkillPhotoGroup)(this)).Sl_Ref = (CAnimationCutscene)(((TbAnimationCutscene)(_tables["action.TbAnimationCutscene"] as TbAnimationCutscene)).GetOrDefault((((CSkillPhotoGroup)(this)).Sl)));
			((CSkillPhotoGroup)(this)).E_Ref = (CAnimationCutscene)(((TbAnimationCutscene)(_tables["action.TbAnimationCutscene"] as TbAnimationCutscene)).GetOrDefault((((CSkillPhotoGroup)(this)).E)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Sl:";
			array[1] = ((CSkillPhotoGroup)(this)).Sl.ToString();
			array[2] = ",E:";
			array[3] = ((CSkillPhotoGroup)(this)).E.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
