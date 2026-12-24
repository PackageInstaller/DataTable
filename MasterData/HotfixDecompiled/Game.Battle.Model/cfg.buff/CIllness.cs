namespace cfg.buff
{
	[Serializable]
	[Name("疾病", 0)]
	public sealed class CIllness : Buff
	{
		[fsSerializeAs("disease_strength")]
		[LubanName("disease_strength")]
		private int __disease_strength;

		public const int __ID__ = 588106488;

		public int DiseaseStrength
		{
			get
			{
				return __disease_strength;
			}
			set
			{
				__disease_strength = value;
			}
		}

		public CIllness(ByteBuf _buf)
			: base(_buf)
		{
			((CIllness)(this)).DiseaseStrength = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CIllness)(this)).DiseaseStrength = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CIllness DeserializeCIllness(ByteBuf _buf)
		{
			return new CIllness(_buf);
		}

		public override int GetTypeId()
		{
			return 588106488;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((Buff)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((Buff)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			int num = 2;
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
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_01e4;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = overlayType.ToString();
					goto IL_01e4;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[16] = ",Priority:";
						array[17] = ((Buff)(this)).Priority.ToString();
						array[18] = ",GraphIds:";
						array[19] = StringUtil.CollectionToString((IEnumerable<cfg.buff.BuffGraph>)(((Buff)(this)).GraphIds));
						array[20] = ",ChangeList:";
						array[21] = StringUtil.CollectionToString((IEnumerable<Change>)(((Buff)(this)).ChangeList));
						array[22] = ",DiseaseStrength:";
						array[23] = ((CIllness)(this)).DiseaseStrength.ToString();
						array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",}";
						return string.Concat(array);
					}
					IL_01e4:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[25];
				array8[0] = "{ Id:";
				array8[1] = ((Buff)(this)).Id.ToString();
				array8[2] = ",Name:";
				array8[3] = ((Buff)(this)).Name;
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",Des:";
				array8[5] = ((Buff)(this)).Des;
				array8[6] = ",Icon:";
				array8[7] = ((Buff)(this)).Icon;
				array8[8] = ",BuffType:";
				array8[9] = ((Buff)(this)).BuffType.ToString();
				array8[10] = ",BuffDisplayType:";
				array8[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((Buff)(this)).BuffDisplayType.ToString();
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
					num = 3;
				}
				else
				{
					overlayType = overlayType2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
			}
		}

		public new string DisplayName()
		{
			return ((Buff)(this)).Name.ToString();
		}
	}
}
