namespace cfg.CommonEffect
{
	[Serializable]
	[Name("剧情版我Free了", 0)]
	public sealed class IAmFreeByStory : CultivationEffectBase
	{
		[fsSerializeAs("AssistEffectId")]
		[LubanName("AssistEffectId")]
		private int __AssistEffectId;

		[fsSerializeAs("AssistEffectLv")]
		[LubanName("AssistEffectLv")]
		private int __AssistEffectLv;

		public const int __ID__ = -958797329;

		public int AssistEffectId
		{
			get
			{
				return __AssistEffectId;
			}
			set
			{
				__AssistEffectId = value;
			}
		}

		public int AssistEffectLv
		{
			get
			{
				return __AssistEffectLv;
			}
			set
			{
				__AssistEffectLv = value;
			}
		}

		public IAmFreeByStory(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.IAmFreeByStory)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.IAmFreeByStory)(this)).AssistEffectLv = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.IAmFreeByStory)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.IAmFreeByStory)(this)).AssistEffectLv = (((ByteBuf)(_buf)).ReadInt());
		}

		public static IAmFreeByStory DeserializeIAmFreeByStory(ByteBuf _buf)
		{
			return new IAmFreeByStory(_buf);
		}

		public override int GetTypeId()
		{
			return -958797329;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ AssistEffectId:";
			array[1] = ((cfg.CommonEffect.IAmFreeByStory)(this)).AssistEffectId.ToString();
			array[2] = ",AssistEffectLv:";
			array[3] = ((cfg.CommonEffect.IAmFreeByStory)(this)).AssistEffectLv.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
