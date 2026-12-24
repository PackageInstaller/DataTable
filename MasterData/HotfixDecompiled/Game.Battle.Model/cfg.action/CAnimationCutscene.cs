namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAnimationCutscene : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("boy_prefab")]
		[LubanName("boy_prefab")]
		private string __boy_prefab;

		[fsSerializeAs("girl_prefab")]
		[LubanName("girl_prefab")]
		private string __girl_prefab;

		[fsSerializeAs("break_blend_in")]
		[LubanName("break_blend_in")]
		private float __break_blend_in;

		[fsSerializeAs("hide_equip")]
		[LubanName("hide_equip")]
		private bool __hide_equip;

		public const int __ID__ = -504536093;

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

		public string BoyPrefab
		{
			get
			{
				return __boy_prefab;
			}
			set
			{
				__boy_prefab = value;
			}
		}

		public string GirlPrefab
		{
			get
			{
				return __girl_prefab;
			}
			set
			{
				__girl_prefab = value;
			}
		}

		public float BreakBlendIn
		{
			get
			{
				return __break_blend_in;
			}
			set
			{
				__break_blend_in = value;
			}
		}

		public bool HideEquip
		{
			get
			{
				return __hide_equip;
			}
			set
			{
				__hide_equip = value;
			}
		}

		public CAnimationCutscene(ByteBuf _buf)
		{
			((CAnimationCutscene)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationCutscene)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationCutscene)(this)).BoyPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationCutscene)(this)).GirlPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationCutscene)(this)).BreakBlendIn = (((ByteBuf)(_buf)).ReadFloat());
			((CAnimationCutscene)(this)).HideEquip = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CAnimationCutscene)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CAnimationCutscene)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationCutscene)(this)).BoyPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationCutscene)(this)).GirlPrefab = (string)(((ByteBuf)(_buf)).ReadString());
			((CAnimationCutscene)(this)).BreakBlendIn = (((ByteBuf)(_buf)).ReadFloat());
			((CAnimationCutscene)(this)).HideEquip = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CAnimationCutscene DeserializeCAnimationCutscene(ByteBuf _buf)
		{
			return new CAnimationCutscene(_buf);
		}

		public override int GetTypeId()
		{
			return -504536093;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CAnimationCutscene)(this)).Id.ToString();
			array[2] = ",Desc:";
			array[3] = ((CAnimationCutscene)(this)).Desc;
			array[4] = ",BoyPrefab:";
			array[5] = ((CAnimationCutscene)(this)).BoyPrefab;
			array[6] = ",GirlPrefab:";
			array[7] = ((CAnimationCutscene)(this)).GirlPrefab;
			array[8] = ",BreakBlendIn:";
			array[9] = ((CAnimationCutscene)(this)).BreakBlendIn.ToString();
			array[10] = ",HideEquip:";
			array[11] = ((CAnimationCutscene)(this)).HideEquip.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CAnimationCutscene)(this)).Desc.ToString();
		}
	}
}
