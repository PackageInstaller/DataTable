namespace cfg.buff
{
	[Serializable]
	[Name("普通Buff", 0)]
	public sealed class CNormalBuff : Buff
	{
		public const int __ID__ = -144081566;

		public CNormalBuff(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CNormalBuff DeserializeCNormalBuff(ByteBuf _buf)
		{
			return new CNormalBuff(_buf);
		}

		public override int GetTypeId()
		{
			return -144081566;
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
			int num = 1;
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
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_01ed;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = overlayType.ToString();
					goto IL_01ed;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[16] = ",Priority:";
						array[17] = ((Buff)(this)).Priority.ToString();
						array[18] = ",GraphIds:";
						array[19] = StringUtil.CollectionToString((IEnumerable<cfg.buff.BuffGraph>)(((Buff)(this)).GraphIds));
						array[20] = ",ChangeList:";
						array[ExprUtility.Add((-225272162), (225272183))] = StringUtil.CollectionToString((IEnumerable<Change>)(((Buff)(this)).ChangeList));
						array[22] = ",}";
						return string.Concat(array);
					}
					IL_01ed:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[23];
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
				array8[ExprUtility.Xor((-2121671537), (-2121671549))] = ",BuffTime:";
				array8[13] = ((Buff)(this)).BuffTime.ToString();
				array8[14] = ",OverlayType:";
				int num5 = ExprUtility.Xor((2145438344), (2145438343));
				OverlayType overlayType2 = ((Buff)(this)).OverlayType;
				if (overlayType2 == null)
				{
					overlayType = overlayType2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					overlayType = overlayType2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public new string DisplayName()
		{
			return ((Buff)(this)).Name.ToString();
		}
	}
}
