namespace cfg.character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterHitEffect : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("ip_id")]
		[LubanName("ip_id")]
		private cfg.ip_character.IPCharacterEnum __ip_id;

		[fsSerializeAs("up")]
		[LubanName("up")]
		private CHitEffectPose __up;

		[fsSerializeAs("mid")]
		[LubanName("mid")]
		private CHitEffectPose __mid;

		[fsSerializeAs("down")]
		[LubanName("down")]
		private CHitEffectPose __down;

		public const int __ID__ = -285063879;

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

		public cfg.unit.CUnit Id_Ref { get; private set; }

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __ip_id;
			}
			set
			{
				__ip_id = value;
			}
		}

		public cfg.ip_character.CIPCharacter IpId_Ref { get; private set; }

		public CHitEffectPose Up
		{
			get
			{
				return __up;
			}
			set
			{
				__up = value;
			}
		}

		public CHitEffectPose Mid
		{
			get
			{
				return __mid;
			}
			set
			{
				__mid = value;
			}
		}

		public CHitEffectPose Down
		{
			get
			{
				return __down;
			}
			set
			{
				__down = value;
			}
		}

		public CCharacterHitEffect(ByteBuf _buf)
		{
			((CCharacterHitEffect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterHitEffect)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CCharacterHitEffect)(this)).Up = (CHitEffectPose)(CHitEffectPose.DeserializeCHitEffectPose((ByteBuf)(_buf)));
			((CCharacterHitEffect)(this)).Mid = (CHitEffectPose)(CHitEffectPose.DeserializeCHitEffectPose((ByteBuf)(_buf)));
			((CCharacterHitEffect)(this)).Down = (CHitEffectPose)(CHitEffectPose.DeserializeCHitEffectPose((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCharacterHitEffect)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterHitEffect)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CCharacterHitEffect)(this)).Up = (CHitEffectPose)(CHitEffectPose.DeserializeCHitEffectPose((ByteBuf)(_buf)));
			((CCharacterHitEffect)(this)).Mid = (CHitEffectPose)(CHitEffectPose.DeserializeCHitEffectPose((ByteBuf)(_buf)));
			((CCharacterHitEffect)(this)).Down = (CHitEffectPose)(CHitEffectPose.DeserializeCHitEffectPose((ByteBuf)(_buf)));
		}

		public static CCharacterHitEffect DeserializeCCharacterHitEffect(ByteBuf _buf)
		{
			return new CCharacterHitEffect(_buf);
		}

		public override int GetTypeId()
		{
			return -285063879;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 4;
			CHitEffectPose cHitEffectPose5 = default;
			CHitEffectPose cHitEffectPose3 = default;
			CHitEffectPose cHitEffectPose = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CHitEffectPose)(cHitEffectPose5)).Resolve((Dictionary<string, object>)(_tables));
					goto case 5;
				case 3:
				{
					CHitEffectPose cHitEffectPose2 = ((CCharacterHitEffect)(this)).Mid;
					if (cHitEffectPose2 == null)
					{
						cHitEffectPose3 = cHitEffectPose2;
						num = 7;
					}
					else
					{
						cHitEffectPose3 = cHitEffectPose2;
						num = 6;
					}
					continue;
				}
				case 6:
					((CHitEffectPose)(cHitEffectPose3)).Resolve((Dictionary<string, object>)(_tables));
					goto case 7;
				case 2:
					return;
				case 5:
					num = 3;
					continue;
				case 8:
				{
					CHitEffectPose cHitEffectPose4 = ((CCharacterHitEffect)(this)).Down;
					if (cHitEffectPose4 == null)
					{
						cHitEffectPose = cHitEffectPose4;
						num = 2;
					}
					else
					{
						cHitEffectPose = cHitEffectPose4;
						num = 0;
					}
					continue;
				}
				case 7:
					num = 8;
					continue;
				case 0:
					((CHitEffectPose)(cHitEffectPose)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				((CCharacterHitEffect)(this)).Id_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CCharacterHitEffect)(this)).Id)));
				((CCharacterHitEffect)(this)).IpId_Ref = (cfg.ip_character.CIPCharacter)(((cfg.ip_character.TbIPCharacter)(_tables["ip_character.TbIPCharacter"] as cfg.ip_character.TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CCharacterHitEffect)(this)).IpId)));
				CHitEffectPose cHitEffectPose6 = ((CCharacterHitEffect)(this)).Up;
				if (cHitEffectPose6 == null)
				{
					cHitEffectPose5 = cHitEffectPose6;
					num = 5;
				}
				else
				{
					cHitEffectPose5 = cHitEffectPose6;
					num = 1;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 1;
			CHitEffectPose cHitEffectPose = default;
			CHitEffectPose cHitEffectPose3 = default;
			CHitEffectPose cHitEffectPose2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					CHitEffectPose cHitEffectPose6 = ((CCharacterHitEffect)(this)).Down;
					if (cHitEffectPose6 == null)
					{
						cHitEffectPose = cHitEffectPose6;
						num = 6;
					}
					else
					{
						cHitEffectPose = cHitEffectPose6;
						num = 7;
					}
					break;
				}
				case 5:
				{
					CHitEffectPose cHitEffectPose5 = ((CCharacterHitEffect)(this)).Mid;
					if (cHitEffectPose5 == null)
					{
						cHitEffectPose3 = cHitEffectPose5;
						num = 8;
					}
					else
					{
						cHitEffectPose3 = cHitEffectPose5;
						num = 4;
					}
					break;
				}
				default:
				{
					CHitEffectPose cHitEffectPose4 = ((CCharacterHitEffect)(this)).Up;
					if (cHitEffectPose4 == null)
					{
						cHitEffectPose2 = cHitEffectPose4;
						num = 0;
					}
					else
					{
						cHitEffectPose2 = cHitEffectPose4;
						num = 2;
					}
					break;
				}
				case 6:
					return;
				case 4:
					((CHitEffectPose)(cHitEffectPose3)).TranslateText((Func<string, string, string>)(translator));
					goto case 8;
				case 2:
					((CHitEffectPose)(cHitEffectPose2)).TranslateText((Func<string, string, string>)(translator));
					goto case 0;
				case 8:
					num = 3;
					break;
				case 0:
					num = 5;
					break;
				case 7:
					((CHitEffectPose)(cHitEffectPose)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
			}
		}

		public override string ToString()
		{
			int num = 7;
			string[] array12 = default;
			string[] array11 = default;
			int num7 = default;
			string[] array14 = default;
			string[] array16 = default;
			int num9 = default;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CHitEffectPose cHitEffectPose = default;
			CHitEffectPose cHitEffectPose3 = default;
			string[] array18 = default;
			string[] array19 = default;
			int num10 = default;
			object obj5 = default;
			CHitEffectPose cHitEffectPose4 = default;
			string[] array9 = default;
			string[] array10 = default;
			int num5 = default;
			object obj3 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array20;
				string[] array21;
				int num12;
				object obj6;
				string[] array13;
				string[] array15;
				int num8;
				object obj4;
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 4:
					array20 = array12;
					array21 = array11;
					num12 = num7;
					obj6 = null;
					goto IL_0203;
				case 9:
					array13 = array14;
					array15 = array16;
					num8 = num9;
					obj4 = null;
					goto IL_01ca;
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cHitEffectPose.ToString();
					goto IL_023c;
				case 5:
					array20 = array12;
					array21 = array11;
					num12 = num7;
					obj6 = cHitEffectPose3.ToString();
					goto IL_0203;
				case 3:
				{
					string[] array17 = array18;
					array19[num10] = (string)obj5;
					array17[8] = ",Down:";
					int num11 = 9;
					CHitEffectPose cHitEffectPose5 = ((CCharacterHitEffect)(this)).Down;
					if (cHitEffectPose5 == null)
					{
						cHitEffectPose = cHitEffectPose5;
						num4 = num11;
						array7 = array17;
						array5 = array17;
						num = 1;
					}
					else
					{
						cHitEffectPose = cHitEffectPose5;
						num4 = num11;
						array7 = array17;
						array5 = array17;
						num = 0;
					}
					continue;
				}
				case 8:
					array13 = array14;
					array15 = array16;
					num8 = num9;
					obj4 = cHitEffectPose4.ToString();
					goto IL_01ca;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_023c;
				case 6:
				{
					string[] array8 = array9;
					array10[num5] = (string)obj3;
					array8[6] = ",Mid:";
					int num6 = 7;
					CHitEffectPose cHitEffectPose2 = ((CCharacterHitEffect)(this)).Mid;
					if (cHitEffectPose2 == null)
					{
						cHitEffectPose3 = cHitEffectPose2;
						num7 = num6;
						array11 = array8;
						array12 = array8;
						num = 4;
					}
					else
					{
						cHitEffectPose3 = cHitEffectPose2;
						num7 = num6;
						array11 = array8;
						array12 = array8;
						num = 5;
					}
					continue;
				}
				case 2:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[10] = ",}";
						return string.Concat(array);
					}
					IL_023c:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 2;
					continue;
					IL_01ca:
					obj3 = obj4;
					num5 = num8;
					array10 = array15;
					array9 = array13;
					num = 6;
					continue;
					IL_0203:
					obj5 = obj6;
					num10 = num12;
					array19 = array21;
					array18 = array20;
					num = 3;
					continue;
				}
				string[] array22 = new string[11];
				array22[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
				array22[1] = ((CCharacterHitEffect)(this)).Id.ToString();
				array22[2] = ",IpId:";
				array22[3] = ((CCharacterHitEffect)(this)).IpId.ToString();
				array22[4] = ",Up:";
				int num13 = 5;
				CHitEffectPose cHitEffectPose6 = ((CCharacterHitEffect)(this)).Up;
				if (cHitEffectPose6 == null)
				{
					cHitEffectPose4 = cHitEffectPose6;
					num9 = num13;
					array16 = array22;
					array14 = array22;
					num = 9;
				}
				else
				{
					cHitEffectPose4 = cHitEffectPose6;
					num9 = num13;
					array16 = array22;
					array14 = array22;
					num = 8;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
