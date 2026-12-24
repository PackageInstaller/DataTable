namespace VGame.Battle.Model.Audio
{
	public class VGameAudioManagerNew
	{
		public class AudioDataNew : IPoolItem
		{
			public ulong instanceId;

			public List<AudioDataChild> childs = new List<AudioDataChild>();

			public void OnCreate<TItemSource>(TItemSource source)
			{
			}

			public void Recycle()
			{
				instanceId = (ulong)ExprUtility.Multiply((-1691519837), (0));
				childs.Clear();
			}

			public void Clear()
			{
				((VGameAudioManagerNew.AudioDataNew)(this)).Recycle();
			}

			public void ConfigBySource<TItemSource>(TItemSource source)
			{
			}
		}

		public class AudioDataChild : IPoolItem
		{
			public AudioLevel alevel;

			public string evt;

			public ulong instanceId;

			public void OnCreate<TItemSource>(TItemSource source)
			{
			}

			public void Recycle()
			{
				alevel = (AudioLevel)-1;
				evt = "";
				instanceId = (ulong)(0);
			}

			public void Clear()
			{
				((VGameAudioManagerNew.AudioDataChild)(this)).Recycle();
			}

			public void ConfigBySource<TItemSource>(TItemSource source)
			{
			}
		}

		public enum AudioLevel
		{
			None = -1,
			C_Aid_SkillAndVo,
			C_Skill_Vo_H,
			Skill_Vo_H,
			C_Aid_Hit,
			C_Skill_Hit,
			C_Skill_SFX,
			C_Faqi,
			Skill_SFX,
			Skill_Hit
		}

		private VGame.Core.Pool.ObjectPool<AudioDataNew> AudioNewPool = new VGame.Core.Pool.ObjectPool<AudioDataNew>(null, AudioPoolItemRelease);

		private VGame.Core.Pool.ObjectPool<AudioDataChild> AudioChildPool = new VGame.Core.Pool.ObjectPool<AudioDataChild>(null, AudioPoolItemRelease);

		private int MaxCount = 12;

		private HashSet<string> hitdics = new HashSet<string>();

		private Dictionary<ulong, AudioDataNew> alldict = new Dictionary<ulong, AudioDataNew>();

		private ulong GetCtrPlayerInstId => (ulong)(0);

		private static void AudioPoolItemRelease(IPoolItem obj)
		{
			((VGame.Battle.Model.Audio.IPoolItem)(obj)).Clear();
		}

		private bool IsNeedPlay(ulong instanceId, AudioLevel outlv)
		{
			return (byte)(1) != 0;
		}

		private bool HaveSame(AudioDataNew d, string evt, AudioLevel lv)
		{
			int num = 2;
			AudioDataChild audioDataChild2 = default;
			int num2 = default;
			AudioDataChild audioDataChild = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopCur((audioDataChild2.instanceId), (string)(audioDataChild2.evt));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c5;
				case 4:
					if (num2 < d.childs.Count)
					{
						num = 1;
					}
					else
					{
						num = ((audioDataChild2 == null) ? 6 : 5);
					}
					break;
				case 3:
					if (audioDataChild.alevel == lv)
					{
						audioDataChild2 = audioDataChild;
					}
					goto IL_0066;
				default:
					audioDataChild2 = null;
					num2 = 0;
					goto IL_00c5;
				case 1:
					audioDataChild = d.childs[num2];
					if (audioDataChild.evt == evt)
					{
						num = 3;
						break;
					}
					goto IL_0066;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_00c5:
					num = 4;
					break;
					IL_0066:
					num = 0;
					break;
				}
			}
		}

		private int GetCurCount()
		{
			int num2 = default;
			Dictionary<ulong, AudioDataNew>.Enumerator enumerator = default;
						goto __obf_state_855_default;
			__obf_state_855_default:
				num2 = 0;
				enumerator = alldict.GetEnumerator();
				goto IL_004f;
			__obf_state_855_2:
				if (enumerator.MoveNext())
				{
					goto __obf_state_855_0;
				}
				return num2;
			__obf_state_855_0:
				{
					num2 = ExprUtility.Add((num2), (enumerator.Current.Value.childs.Count));
					goto IL_004f;
				}
			IL_004f:
				goto __obf_state_855_2;


		}

		private void CheckLevelMax(AudioLevel lv)
		{
			int num = 16;
			AudioDataChild audioDataChild2 = default;
			AudioDataChild audioDataChild = default;
			Dictionary<ulong, AudioDataNew>.Enumerator enumerator = default;
			int num2 = default;
			int num3 = default;
			Dictionary<ulong, AudioDataNew>.Enumerator enumerator2 = default;
			bool flag = default;
			AudioDataChild audioDataChild3 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopCur((audioDataChild2.instanceId), (string)(audioDataChild2.evt));
					return;
				case 4:
					audioDataChild = enumerator.Current.Value.childs[num2];
					if (lv == (AudioLevel)2)
					{
						num = 11;
						break;
					}
					goto IL_0272;
				case 2:
					num3 = 0;
					goto IL_00e4;
				default:
					if (((VGameAudioManagerNew)(this)).GetCurCount() < MaxCount)
					{
						return;
					}
					num = 13;
					break;
				case 5:
					enumerator2 = alldict.GetEnumerator();
					goto IL_00cc;
				case 3:
					if (!enumerator2.MoveNext())
					{
						goto IL_0251;
					}
					num = 2;
					break;
				case 9:
					num3 += 1;
					goto IL_00e4;
				case 15:
					if (num2 >= enumerator.Current.Value.childs.Count)
					{
						if (flag && audioDataChild2 == null)
						{
							goto IL_0216;
						}
						goto IL_0259;
					}
					num = 4;
					break;
				case 1:
					if (enumerator.MoveNext())
					{
						num = 10;
						break;
					}
					goto IL_0259;
				case 14:
					audioDataChild3 = enumerator2.Current.Value.childs[num3];
					num = ((audioDataChild3.alevel > lv) ? 0 : 9);
					break;
				case 6:
					if (num3 < enumerator2.Current.Value.childs.Count)
					{
						num = 14;
						break;
					}
					goto IL_02eb;
				case 8:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0272;
				case 10:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0245;
				case 0:
					audioDataChild2 = audioDataChild3;
					goto IL_02eb;
				case 13:
					audioDataChild2 = null;
					flag = (byte)(1) != 0;
					enumerator = alldict.GetEnumerator();
					goto IL_0216;
				case 11:
					if (audioDataChild.alevel == lv)
					{
						num = 8;
						break;
					}
					goto IL_0272;
				case 7:
					{
						num2 += 1;
						goto IL_0245;
					}
					IL_0251:
					if (audioDataChild2 != null)
					{
						num = 12;
						break;
					}
					return;
					IL_0245:
					num = 15;
					break;
					IL_02eb:
					if (audioDataChild2 == null)
					{
						goto IL_00cc;
					}
					goto IL_0251;
					IL_00cc:
					num = 3;
					break;
					IL_0216:
					num = 1;
					break;
					IL_0259:
					if (flag)
					{
						num = 5;
						break;
					}
					goto IL_0251;
					IL_00e4:
					num = 6;
					break;
					IL_0272:
					num = 7;
					break;
				}
			}
		}

		public void Dispose(VGameSndInstance snd)
		{
			AudioDataChild audioDataChild2 = default;
			int num2 = default;
						goto __obf_state_856_default;
			__obf_state_856_default:
				audioDataChild2 = null;
				if (alldict.ContainsKey(((VGameSndInstance)(snd)).instanceID))
				{
					goto __obf_state_856_3;
				}
				return;
			__obf_state_856_2:
				if (num2 < alldict[((VGameSndInstance)(snd)).instanceID].childs.Count)
				{
					goto __obf_state_856_1;
				}
				if (audioDataChild2 != null)
				{
					goto __obf_state_856_5;
				}
				goto IL_005b;
			__obf_state_856_7:
				if (alldict[((VGameSndInstance)(snd)).instanceID].childs.Count <= 0)
				{
					goto __obf_state_856_6;
				}
				return;
			__obf_state_856_0:
				num2 += 1;
				goto IL_0132;
			__obf_state_856_5:
				alldict[((VGameSndInstance)(snd)).instanceID].childs.Remove(audioDataChild2);
				((VGame.Core.Pool.ObjectPool<VGameAudioManagerNew.AudioDataChild>)(AudioChildPool)).Release((VGameAudioManagerNew.AudioDataChild)(audioDataChild2));
				goto IL_005b;
			__obf_state_856_3:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0132;
			__obf_state_856_6:
				{
					AudioDataNew audioDataNew = alldict[((VGameSndInstance)(snd)).instanceID];
					alldict.Remove(((VGameSndInstance)(snd)).instanceID);
					((VGame.Core.Pool.ObjectPool<VGameAudioManagerNew.AudioDataNew>)(AudioNewPool)).Release((VGameAudioManagerNew.AudioDataNew)(audioDataNew));
					return;
				}
			__obf_state_856_1:
				{
					AudioDataChild audioDataChild = alldict[((VGameSndInstance)(snd)).instanceID].childs[num2];
					if (audioDataChild.evt == ((VGameSndInstance)(snd)).cachedEvtName)
					{
						audioDataChild2 = audioDataChild;
					}
					goto __obf_state_856_0;
				}
			IL_005b:
				goto __obf_state_856_7;
			IL_0132:
				goto __obf_state_856_2;


		}

		private AudioLevel GetEvtType(string evtname, ulong instanceId, AudioLevel outlv = AudioLevel.None)
		{
			if (instanceId != 0L)
			{
				int num = 7;
				ulong num2 = default;
				while (true)
				{
					switch (num)
					{
					case 8:
						num2 = ((VGameAudioManagerNew)(this)).GetCtrPlayerInstId;
						if (num2 != 0L)
						{
							num = 1;
							break;
						}
						return (AudioLevel)-1;
					case 0:
						if (((HashSet<string>)(hitdics)).Contains((string)(evtname)))
						{
							return (AudioLevel)8;
						}
						num = 6;
						break;
					default:
						if (string.IsNullOrEmpty(evtname))
						{
							return (AudioLevel)-1;
						}
						num = 2;
						break;
					case 6:
						if (((VGameAudioManagerNew)(this)).isVoAudio((string)(evtname)))
						{
							return (AudioLevel)2;
						}
						return (AudioLevel)7;
					case 2:
						if (outlv != (AudioLevel)-1)
						{
							return outlv;
						}
						num = 8;
						break;
					case 1:
						num = ((num2 != instanceId) ? 0 : 3);
						break;
					case 4:
						return (AudioLevel)(1);
					case 5:
						return (AudioLevel)ExprUtility.Add((2018297415), (-2018297411));
					case 9:
						if (!((VGameAudioManagerNew)(this)).isVoAudio((string)(evtname)))
						{
							return (AudioLevel)5;
						}
						num = 4;
						break;
					case 3:
						num = ((!((HashSet<string>)(hitdics)).Contains((string)(evtname))) ? 9 : 5);
						break;
					}
				}
			}
			return (AudioLevel)-1;
		}

		private bool isVoAudio(string evtname)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 16:
					return (byte)(1) != 0;
				case 7:
					return (byte)(1) != 0;
				case 8:
					num = ((!evtname.Contains("Play_v_pvp_xx")) ? 12 : 17);
					break;
				case 10:
					num = (evtname.Contains("Play_v_tsf") ? 9 : 15);
					break;
				case 1:
					return (byte)(1) != 0;
				case 18:
					return (byte)(1) != 0;
				case 6:
					return (byte)(1) != 0;
				case 11:
					num = ((!evtname.Contains("Play_v_pl")) ? 2 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 14:
					num = ((!evtname.Contains("Play_v_js")) ? 11 : 16);
					break;
				case 13:
					num = ((!evtname.Contains("Play_v_wh")) ? 8 : 7);
					break;
				case 12:
					num = (evtname.Contains("Play_v_xx") ? 3 : 10);
					break;
				case 2:
					num = ((!evtname.Contains("Play_v_pvp_pl")) ? 4 : 18);
					break;
				case 17:
					return (byte)(1) != 0;
				case 4:
					num = ((!evtname.Contains("Play_v_pvp_wh")) ? 13 : 1);
					break;
				default:
					num = ((!evtname.Contains("Play_v_jj")) ? 14 : 6);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					return (byte)(0) != 0;
				}
			}
		}

		public void InitAudioNew()
		{
			((HashSet<string>)(hitdics)).Clear();
			HashSet<string> hashSet = new HashSet<string>();
			((HashSet<string>)(hashSet)).Add((string)("play_hit_punch_01"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_punch_02"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_punch_03"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_slash_01"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_punch_04"));
			((HashSet<string>)(hashSet)).Add((string)("play_water_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_punch_ss"));
			((HashSet<string>)(hashSet)).Add((string)("play_elec_m_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_ice_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_elec_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_fire_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_knife_hit_01"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_feng_01"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_feng_02"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_feng_03"));
			((HashSet<string>)(hashSet)).Add((string)("play_fire_hit_1"));
			((HashSet<string>)(hashSet)).Add((string)("play_fire_hit_2"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_kick_m1"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_kick_m2"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_kick_d"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_kick_e"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_kick_a"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_kick_b"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_kick_c"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_fengxingtong"));
			((HashSet<string>)(hashSet)).Add((string)("play_knife_hit_m"));
			((HashSet<string>)(hashSet)).Add((string)("play_knife_hit_s"));
			((HashSet<string>)(hashSet)).Add((string)("play_knife_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_reuse_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_dagger_1"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_dagger_3"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_dagger_2"));
			((HashSet<string>)(hashSet)).Add((string)("play_rock_hit_1"));
			((HashSet<string>)(hashSet)).Add((string)("play_skill_water_s"));
			((HashSet<string>)(hashSet)).Add((string)("play_skill_water_l"));
			((HashSet<string>)(hashSet)).Add((string)("play_teshu_hit"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_metal"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_wood"));
			((HashSet<string>)(hashSet)).Add((string)("play_knife_hit_02"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_stone"));
			((HashSet<string>)(hashSet)).Add((string)("play_knife_hit_03"));
			((HashSet<string>)(hashSet)).Add((string)("play_hit_pottery"));
			((HashSet<string>)(hashSet)).Add((string)("play_skill_zb_hit_ruiqi_01"));
			hitdics = hashSet;
		}

		public void Release()
		{
			alldict.Clear();
			((VGame.Core.Pool.ObjectPool<VGameAudioManagerNew.AudioDataNew>)(AudioNewPool)).Clear();
			((VGame.Core.Pool.ObjectPool<VGameAudioManagerNew.AudioDataChild>)(AudioChildPool)).Clear();
		}
	}
}
