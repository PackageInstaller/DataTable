namespace VGame.Battle.Model.Audio
{
	public class VGameAudioEventManager
	{
		private HashSet<string> NeedLoadEvent = new HashSet<string>(new NeedLoadEventHashComp());

		private HashSet<string> HaveLoadEvent = new HashSet<string>();

		private HashSet<string> MainEvent = new HashSet<string>();

		private bool Isinit;

		private uint MaxHaveLoad = (uint)(20);

		private string[] loadoneEvent = new string[1];

		public void PreLoadMainEvent(List<string> evts)
		{
			int num2 = default;
			string text = default;
						goto __obf_state_833_default;
			__obf_state_833_3:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00dc;
			__obf_state_833_1:
				loadoneEvent[0] = text;
				AkSoundEngine.PrepareEvent((AkPreparationType)(0), (loadoneEvent), ((uint)(1)));
				WwiseLogger.Log((string)("PrepareEvent"), (string)(ZString.Format((string)("event={0}, type=MainEvent"), (string)(text))));
				((HashSet<string>)(MainEvent)).Add((string)(text));
				goto IL_00e7;
			__obf_state_833_4:
				text = evts[num2];
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_833_1;
				}
				goto IL_00e7;
			__obf_state_833_2:
				if (num2 >= evts.Count)
				{
					return;
				}
				goto __obf_state_833_4;
			__obf_state_833_default:
				{
					((VGameAudioEventManager)(this)).Init();
					num2 = 0;
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_833_2;
			IL_00e7:
				goto __obf_state_833_3;


		}

		public void LoadEvent(string evt)
		{
						goto __obf_state_834_default;
			__obf_state_834_1:
				if (((HashSet<string>)(NeedLoadEvent)).Contains((string)(evt)))
				{
					goto __obf_state_834_3;
				}
				return;
			__obf_state_834_3:
				loadoneEvent[0] = evt;
				AkSoundEngine.PrepareEvent((AkPreparationType)(0), (loadoneEvent), ((uint)ExprUtility.Xor((-2097817526), (-2097817525))));
				WwiseLogger.Log((string)("PrepareEvent"), (string)(ZString.Format((string)("event={0}, type=LoadEvent"), (string)(evt))));
				((HashSet<string>)(HaveLoadEvent)).Add((string)(evt));
				return;
			__obf_state_834_0:
				if (((HashSet<string>)(MainEvent)).Contains((string)(evt)))
				{
					return;
				}
				goto __obf_state_834_1;
			__obf_state_834_default:
				if (!((HashSet<string>)(HaveLoadEvent)).Contains((string)(evt)))
				{
					goto __obf_state_834_0;
				}
				return;


		}

		private void Init()
		{
			Dictionary<int, HashSet<string>>.Enumerator enumerator = default;
			Dictionary<int, HashSet<string>> dictionary = default;
						goto __obf_state_835_default;
			__obf_state_835_default:
				if (!Isinit)
				{
					goto __obf_state_835_3;
				}
				return;
			__obf_state_835_1:
				Isinit = (byte)(1) != 0;
				enumerator = dictionary.GetEnumerator();
				goto IL_00a3;
			__obf_state_835_3:
				dictionary = null;
				CfgManager.tables;
				if (dictionary != null)
				{
					goto __obf_state_835_1;
				}
				return;
			__obf_state_835_4:
				{
					HashSet<string> value = enumerator.Current.Value;
					VGame.LinqExtensions.AddRange((HashSet<string>)(NeedLoadEvent), (IEnumerable<string>)(value));
					goto IL_00a3;
				}
			__obf_state_835_2:
				{
					if (enumerator.MoveNext())
					{
						goto __obf_state_835_4;
					}
					return;
				}
			IL_00a3:
				goto __obf_state_835_2;


		}
	}
}
