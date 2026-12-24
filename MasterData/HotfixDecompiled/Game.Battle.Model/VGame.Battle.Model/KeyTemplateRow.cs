namespace VGame.Battle.Model
{
	[Serializable]
	public class KeyTemplateRow
	{
		[fsSerializeAs("id")]
		public string id = "";

		[fsSerializeAs("name")]
		public string name = "";

		[fsSerializeAs("keys")]
		public string keys = "";

		[fsSerializeAs("actor")]
		public string actor = "subject";

		[fsSerializeAs("preset")]
		public string preset = "";

		[fsSerializeAs("params")]
		public Dictionary<string, string> parameters;

		[fsSerializeAs("tracks")]
		public List<KeyTemplateTrack> tracks;

		[fsSerializeAs("op")]
		public string op = "";

		[fsSerializeAs("observeFrames")]
		public int observeFrames;

		[fsSerializeAs("timeoutFrames")]
		public int timeoutFrames;

		[fsSerializeAs("style")]
		public List<int> styleIds;

		public bool MatchesStyle(int styleId)
		{
						goto __obf_state_2498_default;
			__obf_state_2498_2:
				if (styleIds.Count != 0)
				{
					goto __obf_state_2498_1;
				}
				goto IL_0026;
			__obf_state_2498_1:
				return styleIds.Contains(styleId);
			__obf_state_2498_default:
				if (styleIds != null)
				{
					goto __obf_state_2498_2;
				}
				goto IL_0026;
			__obf_state_2498_0:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0026:
				goto __obf_state_2498_0;


		}

		public EKeyRowExecType GetExecType()
		{
			int num2 = default;
			EKeyRowExecType result = default;
						goto __obf_state_2499_default;
			__obf_state_2499_2:
				if (!string.IsNullOrWhiteSpace(op))
				{
					goto __obf_state_2499_6;
				}
				goto IL_0041;
			__obf_state_2499_0:
				if (num2 != (1))
				{
					return (EKeyRowExecType)-1;
				}
				return result;
			__obf_state_2499_7:
				if (tracks.Count > 0)
				{
					goto __obf_state_2499_5;
				}
				goto IL_0031;
			__obf_state_2499_6:
				num2 += 1;
				result = (EKeyRowExecType)2;
				goto IL_0041;
			__obf_state_2499_1:
				if (tracks != null)
				{
					goto __obf_state_2499_7;
				}
				goto IL_0031;
			__obf_state_2499_3:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				result = (EKeyRowExecType)(0);
				goto IL_0060;
			__obf_state_2499_5:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				result = (EKeyRowExecType)(1);
				goto IL_0031;
			__obf_state_2499_default:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					result = (EKeyRowExecType)-1;
					if (!string.IsNullOrWhiteSpace(keys))
					{
						goto __obf_state_2499_3;
					}
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_2499_1;
			IL_0041:
				goto __obf_state_2499_0;
			IL_0031:
				goto __obf_state_2499_2;


		}

		public void SetExecType(EKeyRowExecType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0008;
			}
			goto IL_00c0;
			IL_00c0:
			num = 7;
			goto IL_0008;
			IL_0008:
			KeyTemplateRow keyTemplateRow2 = default;
			object obj2 = default;
			object obj4 = default;
			KeyTemplateRow keyTemplateRow4 = default;
			KeyTemplateRow keyTemplateRow5 = default;
			object obj5 = default;
			while (true)
			{
				KeyTemplateRow keyTemplateRow3;
				object obj3;
				KeyTemplateRow keyTemplateRow6;
				object obj6;
				KeyTemplateRow keyTemplateRow;
				object obj;
				switch (num)
				{
				case 1:
					keyTemplateRow2.tracks = (List<KeyTemplateTrack>)obj2;
					goto IL_0062;
				case 7:
					if (type != EKeyRowExecType.Keys)
					{
						num = 5;
						continue;
					}
					goto IL_00cb;
				case 0:
					keyTemplateRow3 = this;
					obj3 = string.Empty;
					if (TraceRt.On)
					{
						obj4 = obj3;
						keyTemplateRow4 = keyTemplateRow3;
						num = 3;
						continue;
					}
					goto IL_01cc;
				case 12:
					keyTemplateRow6 = keyTemplateRow5;
					obj6 = obj5;
					TraceRt.WO((obj6), (102453363));
					goto IL_0194;
				case 9:
					if (type != (EKeyRowExecType)2)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					keyTemplateRow6 = this;
					obj6 = string.Empty;
					if (TraceRt.On)
					{
						obj5 = obj6;
						keyTemplateRow5 = keyTemplateRow6;
						num = 12;
						continue;
					}
					goto IL_0194;
				case 10:
					if (type != (EKeyRowExecType)(1))
					{
						num = 2;
						continue;
					}
					goto IL_0062;
				case 4:
					keyTemplateRow4.op = (string)obj4;
					return;
				case 6:
					keyTemplateRow5.keys = (string)obj5;
					goto IL_00cb;
				case 2:
					keyTemplateRow = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						keyTemplateRow2 = keyTemplateRow;
						num = 8;
						continue;
					}
					goto IL_01af;
				case 3:
					keyTemplateRow3 = keyTemplateRow4;
					obj3 = obj4;
					TraceRt.WO((obj3), (531158255));
					goto IL_01cc;
				case 8:
					{
						keyTemplateRow = keyTemplateRow2;
						obj = obj2;
						TraceRt.WO((obj), (105435259));
						goto IL_01af;
					}
					IL_01cc:
					obj4 = obj3;
					keyTemplateRow4 = keyTemplateRow3;
					num = 4;
					continue;
					IL_01af:
					obj2 = obj;
					keyTemplateRow2 = keyTemplateRow;
					num = 1;
					continue;
					IL_0062:
					num = 9;
					continue;
					IL_00cb:
					num = 10;
					continue;
					IL_0194:
					obj5 = obj6;
					keyTemplateRow5 = keyTemplateRow6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((443757856));
			goto IL_00c0;
		}
	}
}
