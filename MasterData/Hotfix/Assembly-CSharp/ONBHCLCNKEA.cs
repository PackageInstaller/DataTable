using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.BattleRecorder;
using GF2.Message;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public sealed class ONBHCLCNKEA : global::MMAJNENNFBA<ONBHCLCNKEA>
{
	private enum BKFGAIECDGN
	{
		tutorial_log,
		gun_touch_log,
		gun_plot_log,
		stage_plot_log,
		echo_plot_log,
		secret_plot_log,
		activity_click_log,
		stage_reconnect_log,
		wish_log,
		sns_follow_log,
		app_start_log,
		background_change_log,
		lobby_background_log,
		interface_open_log,
		lounge_log,
		gun_diary_log,
		dz_mini_games_log,
		danmu_mini_games_log,
		voice_set_log,
		gun_vow_log,
		gun_file_log,
		stage_story_log,
		app_start_funnel_log,
		tpsshoot_mini_games_log,
		fire_mini_games_log,
		download_funnel_log,
		stage_timeline_log,
		popup_push_log,
		address_memo_log,
		asset_play_log,
		stage_story_puzzle_log,
		god_camera_log,
		gun_mark_log,
		preview_log,
		card_background_log,
		client_setting_log,
		client_button_operate_log,
		share_log,
		general_login_log,
		lobby_interact_log,
		lobby_login_log,
		lobby_logout_log,
		lobby_asmr_log,
		lobby_double_start_log,
		team_copy_log,
		plan_share_log,
		plan_import_log,
		general_jump_log,
		rouge_leave_log,
		lobby_selfie_log,
		lobby_furniture_animation_log,
		lobby_selfie_edit_log,
		avg3d_plot_log,
		sideshow_click_log,
		bulletin_click_log,
		white_item_interact_log,
		asmr_volume_log,
		kitty_cafe_extra_log,
		guildwar_story_log,
		guildwar_information_log,
		lobby_outfit_action_log,
		guildwar_explore_leave_log,
		endless_tower_restart_log,
		lobby_wedding_log,
		grid_opt_log,
		item_log,
		gacha_product_push_log,
		h5_click_log,
		platform_mini_games_log,
		return_activity_jump_log,
		es_avg_plot_log,
		gym_mini_games_log,
		es_tutorial_popup_log,
		es_explore_reconnect_log
	}

	public struct NCIHEHNIIFF
	{
		public int HGKIPJACDKL;

		public string AEBLALNFAHP;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DGDGCHBFACI : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string json;

		private UniTask.Awaiter _003C_003Eu__1;

		private UnityWebRequest _003CwebRequest_003E5__2;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (num == 1)
				{
					goto IL_00a3;
				}
				if (!string.IsNullOrEmpty(json))
				{
					if (string.IsNullOrEmpty(ADBBEHIAMJB))
					{
						awaiter = Singleton<ONBHCLCNKEA>.Instance.DDFMAEIEPMH().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_008a;
					}
					goto IL_00a3;
				}
				goto end_IL_0007;
				IL_008a:
				awaiter.GetResult();
				if (!string.IsNullOrEmpty(ADBBEHIAMJB))
				{
					goto IL_00a3;
				}
				goto end_IL_0007;
				IL_00a3:
				try
				{
					if (num != 1)
					{
						_003CwebRequest_003E5__2 = UnityWebRequest.Post(ADBBEHIAMJB, json);
					}
					try
					{
						UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter2;
						if (num != 1)
						{
							_003CwebRequest_003E5__2.timeout = 15;
							_003CwebRequest_003E5__2.SetRequestHeader("Content-Type", "application/json");
							awaiter2 = _003CwebRequest_003E5__2.SendWebRequest().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter2.GetResult();
						if (!_003CwebRequest_003E5__2.isNetworkError && !_003CwebRequest_003E5__2.isHttpError)
						{
							Encoding.UTF8.GetString(_003CwebRequest_003E5__2.downloadHandler.data);
							goto IL_0196;
						}
					}
					finally
					{
						if (num < 0 && _003CwebRequest_003E5__2 != null)
						{
							((IDisposable)_003CwebRequest_003E5__2).Dispose();
						}
					}
					goto end_IL_00a3;
					IL_0196:
					_003CwebRequest_003E5__2 = null;
					end_IL_00a3:;
				}
				catch (Exception)
				{
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OLANPEONKEJ : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ONBHCLCNKEA _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ONBHCLCNKEA oNBHCLCNKEA = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = oNBHCLCNKEA.CIKNMKDGIKN().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GJENJAOBIBM : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ONBHCLCNKEA _003C_003E4__this;

		private string _003Curl_003E5__2;

		private UnityWebRequest _003CwebRequest_003E5__3;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ONBHCLCNKEA oNBHCLCNKEA = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0060;
				}
				ADBBEHIAMJB = string.Empty;
				string text = oNBHCLCNKEA.NNCOBJHLMCE();
				if (!string.IsNullOrEmpty(text))
				{
					_003Curl_003E5__2 = string.Format(text, DeviceInfoHelper.KBPLNNPKJOA(), ClientConfig.ClientVersion, (int)DeviceInfoHelper.JNLELPCELBP());
					goto IL_0060;
				}
				LoggerHelper.Error("[Oss] targetRequestUrl is empty");
				goto end_IL_000e;
				IL_0060:
				try
				{
					if (num != 0)
					{
						_003CwebRequest_003E5__3 = UnityWebRequest.Get(_003Curl_003E5__2);
					}
					try
					{
						UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter;
						if (num != 0)
						{
							_003CwebRequest_003E5__3.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded");
							_003CwebRequest_003E5__3.timeout = 15;
							awaiter = _003CwebRequest_003E5__3.SendWebRequest().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter.GetResult();
						if (_003CwebRequest_003E5__3.isNetworkError || _003CwebRequest_003E5__3.isHttpError)
						{
							LoggerHelper.Error("[Oss] 不影响正常游戏" + _003CwebRequest_003E5__3.error);
						}
						else
						{
							JsonData jsonData = JsonMapper.ToObject(Encoding.UTF8.GetString(_003CwebRequest_003E5__3.downloadHandler.data));
							if (jsonData.get_Item("code").Int != 0)
							{
								LoggerHelper.Error("平台返回值code不等于0");
							}
							else
							{
								if (jsonData.Contains("data"))
								{
									if (jsonData.get_Item("data").Contains("mica_logserver_url"))
									{
										ADBBEHIAMJB = string.Concat(jsonData.get_Item("data").get_Item("mica_logserver_url"), "/dig_bak");
									}
									else
									{
										LoggerHelper.Error("平台返回值缺少字段: data.mica_logserver_url");
									}
									if (jsonData.get_Item("data").Contains("client_ip"))
									{
										LLMLFKNJLAE = jsonData.get_Item("data").get_Item("client_ip").ToString();
									}
									else
									{
										LoggerHelper.Error("平台返回值缺少字段: data.client_ip");
									}
									if (!string.IsNullOrEmpty(ADBBEHIAMJB))
									{
										Queue<KFKAAODFDAO>.Enumerator enumerator = oNBHCLCNKEA.NALMDJFNBIP.GetEnumerator();
										try
										{
											while (enumerator.MoveNext())
											{
												KFKAAODFDAO current = enumerator.Current;
												HDPALEOEHPN(current.IHBGFLCFFBE, current.NKJOHEMJDNJ, current.OFCHBADIANN, current.HLENHFPIGJE, current.EBKIPKDCCOL, current.GGJBIHEOGJA, current.NAEJIDJEDKH);
											}
										}
										finally
										{
											if (num < 0)
											{
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											}
										}
										oNBHCLCNKEA.NALMDJFNBIP.Clear();
									}
									goto end_IL_0075;
								}
								LoggerHelper.Error("平台返回值缺少字段: data");
							}
						}
						goto end_IL_0060;
						end_IL_0075:;
					}
					finally
					{
						if (num < 0 && _003CwebRequest_003E5__3 != null)
						{
							((IDisposable)_003CwebRequest_003E5__3).Dispose();
						}
					}
					_003CwebRequest_003E5__3 = null;
					end_IL_0060:;
				}
				catch (TimeoutException arg)
				{
					LoggerHelper.Error($"[Oss] 不影响正常游戏 请求超时 RequestUrl:{_003Curl_003E5__2} {arg}");
				}
				catch (Exception arg2)
				{
					LoggerHelper.Error($"[Oss] 不影响正常游戏 RequestUrl:{_003Curl_003E5__2} {arg2}");
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct JIFLJLJNEMD : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private string[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private string _003CrequestUrl_003E5__4;

		private UnityWebRequest _003CwebRequest_003E5__5;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_004e;
				}
				LLMLFKNJLAE = string.Empty;
				_003C_003E7__wrap1 = MJOBNDDJOFB;
				_003C_003E7__wrap2 = 0;
				goto IL_0191;
				IL_017c:
				_003CrequestUrl_003E5__4 = null;
				goto IL_0183;
				IL_0191:
				if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
				{
					_003CrequestUrl_003E5__4 = _003C_003E7__wrap1[_003C_003E7__wrap2];
					if (!AKDDGNJOKFB(LLMLFKNJLAE))
					{
						goto IL_004e;
					}
				}
				_003C_003E7__wrap1 = null;
				goto end_IL_0007;
				IL_0183:
				_003C_003E7__wrap2++;
				goto IL_0191;
				IL_004e:
				try
				{
					if (num != 0)
					{
						_003CwebRequest_003E5__5 = UnityWebRequest.Get(_003CrequestUrl_003E5__4);
					}
					try
					{
						UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter;
						if (num != 0)
						{
							_003CwebRequest_003E5__5.timeout = 15;
							awaiter = _003CwebRequest_003E5__5.SendWebRequest().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter.GetResult();
						if (!_003CwebRequest_003E5__5.isNetworkError && !_003CwebRequest_003E5__5.isHttpError)
						{
							string text = Encoding.UTF8.GetString(_003CwebRequest_003E5__5.downloadHandler.data).Trim('\n');
							if (AKDDGNJOKFB(text))
							{
								LLMLFKNJLAE = text;
								goto IL_0159;
							}
							goto end_IL_0063;
						}
						LoggerHelper.Error(_003CwebRequest_003E5__5.error);
						goto end_IL_0007;
						end_IL_0063:;
					}
					finally
					{
						if (num < 0 && _003CwebRequest_003E5__5 != null)
						{
							((IDisposable)_003CwebRequest_003E5__5).Dispose();
						}
					}
					goto end_IL_004e;
					IL_0159:
					_003CwebRequest_003E5__5 = null;
					goto IL_017c;
					end_IL_004e:;
				}
				catch (Exception arg)
				{
					LoggerHelper.Error($"[Oss] 不影响正常游戏 requestUrl:{_003CrequestUrl_003E5__4} PublicIP获取失败    {arg}");
					goto IL_017c;
				}
				goto IL_0183;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string ADFHEAEJJHP = "1.0.1";

	private const string HMEBJHJOGHN = "gf2secret888";

	private const int GPMONHHNIBA = 15;

	private static readonly StringBuilder PPONOKJECGK = new StringBuilder();

	private static readonly Dictionary<BKFGAIECDGN, string> IOAPPAEGHPI = new Dictionary<BKFGAIECDGN, string>(EqualityComparer<BKFGAIECDGN>.Default);

	private static string ADBBEHIAMJB = string.Empty;

	private static string LLMLFKNJLAE = string.Empty;

	private static readonly Dictionary<int, List<uint>> OELJPAODBPN = new Dictionary<int, List<uint>>();

	private static readonly Dictionary<int, List<uint>> GGPKJAJFEPG = new Dictionary<int, List<uint>>();

	private static readonly Dictionary<int, List<uint>> NAHFNJABEHF = new Dictionary<int, List<uint>>();

	private static readonly List<OHACBPLNIHN> HFMHHAMJEDO = new List<OHACBPLNIHN>();

	private static readonly string[] MJOBNDDJOFB = new string[3] { "http://4.ipw.cn", "http://ip.myhostadmin.net/", "http://6.ipw.cn" };

	private static string KABAHEJKFMO = string.Empty;

	private static string DEAPNIGCLJG = string.Empty;

	private static bool MMFJBMHHIEJ = false;

	public const string PJKDHONGBCB = "event_2";

	public const string MKAENMCHNDO = "event_1";

	public const string ALGOJEBBBGM = "event_18";

	public const string CHOGNIHIJPK = "event_28";

	private List<uint> KEGNLCLCEJH = new List<uint> { 10110u, 10285u, 10310u, 10486u, 10510u, 10610u, 10710u };

	private List<uint> ODOFBGJCOIF = new List<uint> { 3u, 5u, 10u, 20u, 30u, 40u, 50u, 60u };

	private Dictionary<uint, string> LDOHIMHCCHF = new Dictionary<uint, string>();

	private Dictionary<uint, string> MEFNPPDPBHJ = new Dictionary<uint, string>();

	private List<uint> NFHJDAHODLD = new List<uint> { 10101u, 10102u, 10103u, 10104u, 10105u, 10106u, 10107u, 10108u, 10109u, 10110u };

	private List<uint> KMLFNBFJILC = new List<uint> { 10210u, 10310u, 10410u, 10510u, 10610u, 10710u };

	private List<uint> NDJBGFMDFMK = new List<uint> { 10110u, 10210u, 10310u, 10410u, 10510u, 10610u, 10710u };

	private Queue<KFKAAODFDAO> NALMDJFNBIP = new Queue<KFKAAODFDAO>();

	private void ENAHDONIOOD(PMDGGCIDHGD CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.stage_story_puzzle_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.stage_story_puzzle_log), CBJNHMPKKCN.GICFPAGICGE, CBJNHMPKKCN.JOFKANPGNHN, (int)CBJNHMPKKCN.GICFPAGICGE, CBJNHMPKKCN.IGBHOCONEEK, CBJNHMPKKCN.EPCFFBNGGIH, CBJNHMPKKCN.EFJJKLLDCEA, PMDGGCIDHGD.IEPCHPLIGJL))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static string EAGLOBEBOEC(BKFGAIECDGN DINDLIEBJGP)
	{
		if (!IOAPPAEGHPI.TryGetValue(DINDLIEBJGP, out var value))
		{
			LoggerHelper.Error($"未初始化的eventName：{DINDLIEBJGP}");
			return string.Empty;
		}
		return value;
	}

	private static void PLFFLPFBJIG(uint MHCKFIHPAJF, uint CFPDINLKEEA, uint PLDNADKNAIA, int MKLGCENPBKL, List<uint> CKNHLMJMCCO, List<uint> HHOKFNBAFLP, List<uint> FHJHMMMKMJL, uint JHEFBGMLCMB)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.danmu_mini_games_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.danmu_mini_games_log), MHCKFIHPAJF, CFPDINLKEEA, PLDNADKNAIA, MKLGCENPBKL, CKNHLMJMCCO, HHOKFNBAFLP, FHJHMMMKMJL, JHEFBGMLCMB))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LBGEAOJBGAC(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void GFEFEKKEOCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		string attr = "[Oss]ClientSettingLog" + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
		ulong uLong = GameSettingConfig.GetULong(attr, 0uL);
		bool flag = false;
		if (uLong == 0)
		{
			flag = true;
		}
		else
		{
			EHIMLDNAFOP eHIMLDNAFOP = new EHIMLDNAFOP();
			DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(eHIMLDNAFOP, uLong);
			EHIMLDNAFOP eHIMLDNAFOP2 = DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG;
			if (eHIMLDNAFOP.KOEPFFMKOGI != eHIMLDNAFOP2.KOEPFFMKOGI || eHIMLDNAFOP.DIABDOHFGNK != eHIMLDNAFOP2.DIABDOHFGNK || eHIMLDNAFOP.HKGOGPJKHJK != eHIMLDNAFOP2.HKGOGPJKHJK)
			{
				flag = true;
			}
		}
		if (flag)
		{
			NIGMMPJMCJE();
			GameSettingConfig.SetULong(attr, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		}
	}

	private static string COCCKKOIJID(IDictionary<uint, uint> ELPCHDDGFPI)
	{
		if (ELPCHDDGFPI == null || ELPCHDDGFPI.Count == 0)
		{
			return string.Empty;
		}
		PPONOKJECGK.Clear();
		foreach (KeyValuePair<uint, uint> item in ELPCHDDGFPI)
		{
			uint key = item.Key;
			uint value = item.Value;
			PPONOKJECGK.Append(key);
			PPONOKJECGK.Append(":");
			PPONOKJECGK.Append(value);
			PPONOKJECGK.Append(",");
		}
		PPONOKJECGK.Remove(PPONOKJECGK.Length - 1, 1);
		string result = PPONOKJECGK.ToString();
		PPONOKJECGK.Clear();
		return result;
	}

	private void IJIBBJNALJP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KMAHJDHKFFM(((NIAMEHBGBFH)DKMPBDOFJNA.NGKDJOAJPGD).JEKKLONAJKK);
	}

	private void OJDCEINEPFH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		APMHPLNBHFO aPMHPLNBHFO = (APMHPLNBHFO)DKMPBDOFJNA.NGKDJOAJPGD;
		MEMHLAGFPJD(aPMHPLNBHFO.OMPKIALFHKL, aPMHPLNBHFO.CDKIMPJAELO, aPMHPLNBHFO.LJAOFLBJIBF, aPMHPLNBHFO.PLICOCCGIGE, aPMHPLNBHFO.DJJLILLNKDF);
	}

	private void FFFKCLKANFG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NNHFCOKELMB nNHFCOKELMB = (NNHFCOKELMB)DKMPBDOFJNA.NGKDJOAJPGD;
		JDDJAOADJIF(nNHFCOKELMB.APJLCBGMDML, nNHFCOKELMB.JAPGHBLFAKE, nNHFCOKELMB.MNPDHJCGDIC, nNHFCOKELMB.DLLOMGFHHHN, nNHFCOKELMB.BEKELALCFPO, nNHFCOKELMB.LCFGHNAJNBF, nNHFCOKELMB.IHNCDJBLAHP, nNHFCOKELMB.ONGNCEJOLOF, nNHFCOKELMB.OMBDIJEFBBF);
	}

	private void BKOHCINIJFF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			string[] array = new string[1] { DKMPBDOFJNA.PGLIFEADPLM.ToString() };
			if (string.IsNullOrEmpty(array[0]))
			{
				array[0] = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();
			}
			if (KBEBLHEANKM.OKNPILEHHAG())
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("rolemade", array);
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("create_character", array);
			}
		}
	}

	private static void CDLHKHIHLEB(int JDCCNFNLBIP, uint FDALOPCPACA, uint FMKIDFICACD, uint BNGBDKFKIFH)
	{
		if (PMLAOBFKNMO(JDCCNFNLBIP, FDALOPCPACA, FMKIDFICACD, BNGBDKFKIFH))
		{
			return;
		}
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.interface_open_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.interface_open_log), JDCCNFNLBIP, FDALOPCPACA, FMKIDFICACD, BNGBDKFKIFH))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void PPLBALGPEOO()
	{
		int num = 10;
		for (int i = 10; i <= 17; i++)
		{
			string value = "event_" + i;
			MEFNPPDPBHJ.Add(ODOFBGJCOIF.get_Item(i - num), value);
		}
	}

	private void EMOGADIHGIM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)checked((short)/*Error near IL_0003: Stack underflow*/))
		{
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
			{
				/*Error near IL_000c: Unknown opcode: 0x24*/;
			}
			if (/*Error near IL_004c: Stack underflow*/ != /*Error near IL_004c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_004c: Not a type handle*/;
		}
		/*Error near IL_003d: Invalid branch target*/;
	}

	private static void HGCBJHEFOMB(uint BNGBDKFKIFH, uint DECHHFIPCHA, uint PKLHLHFFCLD, uint OJJCIDHACML)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.gacha_product_push_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.gacha_product_push_log), BNGBDKFKIFH, DECHHFIPCHA, PKLHLHFFCLD, OJJCIDHACML))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void CGGFBDIHAON(OKECKLPIOFE CBJNHMPKKCN)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.asmr_volume_log, CBJNHMPKKCN.FOMFAONJJPG, CBJNHMPKKCN.KOPEKKOAHAD, CBJNHMPKKCN.DHIJGMHAHNM, CBJNHMPKKCN.FPJMCBJOJLL, CBJNHMPKKCN.AEDJJBLIEPO, CBJNHMPKKCN.EJEAFLAIJLG, CBJNHMPKKCN.OEHBJHOIKDN, CBJNHMPKKCN.IGLBPMHDBDM, CBJNHMPKKCN.JGIMEEEBCHD, CBJNHMPKKCN.ACFFDNHHDGH));
	}

	private static void MKAAMOBDACM(uint LGNCKEIJOED, uint LEDPGDLPMLE)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.preview_log, LGNCKEIJOED, LEDPGDLPMLE));
	}

	private void AIGFHOIGBKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is GAMDGPOGMBP gAMDGPOGMBP)
		{
			gAMDGPOGMBP.APCHGALNNDA = DeviceInfoHelper.JNLELPCELBP();
			GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.es_explore_reconnect_log, gAMDGPOGMBP.APCHGALNNDA, gAMDGPOGMBP.NEHAAJCANMG, gAMDGPOGMBP.JOFKANPGNHN, gAMDGPOGMBP.GICFPAGICGE, gAMDGPOGMBP.MMDABBJGEAC, gAMDGPOGMBP.BAHBPMFMOFJ, gAMDGPOGMBP.FPKMFENGMCB, gAMDGPOGMBP.HIBMFKMOFGD, gAMDGPOGMBP.OFCHBADIANN));
		}
	}

	private static void BIDNCLJJEFK(uint KANBFHACCCK, uint BLGMNNPMGCB, uint FGMANOEIBJL, uint PMJDFCEAICB)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.avg3d_plot_log, KANBFHACCCK, BLGMNNPMGCB, FGMANOEIBJL, PMJDFCEAICB));
	}

	private static string ODNAAMHKMGI()
	{
		if (!AKDDGNJOKFB(LLMLFKNJLAE))
		{
			return string.Empty;
		}
		return LLMLFKNJLAE;
	}

	private void KKPDFOBJFOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HBBEMCJJFEA(DKMPBDOFJNA.NGKDJOAJPGD as JPBKGNADFHF);
	}

	private static void IBNAOONOKAB(uint DEMPCKPCKPG, uint GLMHFKJLMDP, uint MDKCFBGGFFA, uint NOCDDIBFHED, bool IGFDKGHPMNP)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.gun_plot_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.gun_plot_log), DEMPCKPCKPG, GLMHFKJLMDP, MDKCFBGGFFA, NOCDDIBFHED, IGFDKGHPMNP))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void HAGOINDEDPM(uint GHPFNOFBGGA)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.voice_set_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.voice_set_log), GHPFNOFBGGA))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void HJAHADBGNEH(EOKLDPGJBKO CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		uint oMBDIJEFBBF = CBJNHMPKKCN.OMBDIJEFBBF;
		uint mCMMMOCJECI = CBJNHMPKKCN.MCMMMOCJECI;
		List<uint> gIEOKKIGDDP = CBJNHMPKKCN.GIEOKKIGDDP;
		uint iHBPNBFPAJO = CBJNHMPKKCN.IHBPNBFPAJO;
		List<uint> lHBNKEDANCH = CBJNHMPKKCN.LHBNKEDANCH;
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_selfie_edit_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_selfie_edit_log), oMBDIJEFBBF, gIEOKKIGDDP, lHBNKEDANCH, mCMMMOCJECI, iHBPNBFPAJO))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LAIMFMONHGH(ELACALJHMGK CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.rouge_leave_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.rouge_leave_log), CBJNHMPKKCN.DJGPNFNMKKD, CBJNHMPKKCN.PBBGCPMEAKA, CBJNHMPKKCN.JHJONAFJFEH, CBJNHMPKKCN.DFIEAENAOEP, CBJNHMPKKCN.KKMMIFGPHDN, CBJNHMPKKCN.BIEENOLHIBL, CBJNHMPKKCN.ICNEILPFKDG, CBJNHMPKKCN.PGGGNOJCJJF, CBJNHMPKKCN.KOPEKKOAHAD, CBJNHMPKKCN.OFKJHKMEIFI, CBJNHMPKKCN.KJDMDMKBFFI, CBJNHMPKKCN.ACFFDNHHDGH, CBJNHMPKKCN.FNENOEFABJO, CBJNHMPKKCN.IFBNBJDBGCH, CBJNHMPKKCN.MEOBLINMHAE))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static JArray DPOHPEHMMCC(BKFGAIECDGN DINDLIEBJGP, params object[] MLABEADMMBJ)
	{
		return DPOHPEHMMCC(DINDLIEBJGP.ToString(), EAGLOBEBOEC(DINDLIEBJGP), MLABEADMMBJ);
	}

	private void OMNNOFOCFAA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MOOGECPOOFC mOOGECPOOFC = (MOOGECPOOFC)DKMPBDOFJNA.NGKDJOAJPGD;
		ACAAEGENICD(mOOGECPOOFC.EJOEJOKBFHH, mOOGECPOOFC.OBCNKHDDCMM);
	}

	private void ALPIOLIJEDI(uint GLMHFKJLMDP, uint CJCKPHIPEGA, uint HBCGBACBACP, uint IGFDKGHPMNP)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.gun_file_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.gun_file_log), GLMHFKJLMDP, CJCKPHIPEGA, HBCGBACBACP, IGFDKGHPMNP))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void EKDDGIGAHBE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (((BLMMGGMMKEH)DKMPBDOFJNA.NGKDJOAJPGD & BLMMGGMMKEH.BackendBgmPlay) > (BLMMGGMMKEH)0)
		{
			HKDGOMOAGAJ();
		}
	}

	private static void HDPALEOEHPN(PHLOHBPOEOA LEDPGDLPMLE, int DJBHDJNADEF, int PKLHLHFFCLD, string BCEDKIHLEBA, long LONMINAHLJI, long FNECNLDBPPN, int DEFOAMHMDLH)
	{
		string text = APHCANOMNNA();
		string text2 = DeviceInfoHelper.GDDHNDNBKNC();
		uint num = DeviceInfoHelper.JNLELPCELBP();
		string text3 = DeviceInfoHelper.FLPJHMMKIIJ();
		string text4 = PBJBNHDKNFH.BDCOFLLBAJC;
		string text5 = DeviceInfoHelper.LPJPBCOKCLP();
		string text6 = DeviceInfoHelper.DFPBMLKLCAE();
		int num2 = DeviceInfoHelper.KBPLNNPKJOA();
		string adId = DeviceInfoHelper.GetAdId();
		string text7 = string.Empty;
		if (KABAHEJKFMO == string.Empty)
		{
			DMKFKNILDKE();
		}
		else
		{
			text7 = KABAHEJKFMO;
		}
		LoggerHelper.Info(" DownloadFunnelLog Ip: " + text7 + " userIp " + KABAHEJKFMO);
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.app_start_funnel_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.app_start_funnel_log), text, text2, num, text3, text4, text5, text6, num2, adId, text7, (int)LEDPGDLPMLE, DJBHDJNADEF, BCEDKIHLEBA, LONMINAHLJI, FNECNLDBPPN, PKLHLHFFCLD, DEFOAMHMDLH))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
		DeviceInfoHelper.HAHCLBPJOAP((int)LEDPGDLPMLE);
	}

	private static void PENFIAHPNEM(uint LJIIFBMDKCB, uint JCMDFIOIMBL, uint BBADBPKMNDA)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.return_activity_jump_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.return_activity_jump_log), LJIIFBMDKCB, JCMDFIOIMBL, BBADBPKMNDA))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LEGAIEPCIFE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GlobalTab globalTab = (GlobalTab)DKMPBDOFJNA.NGKDJOAJPGD;
		if (globalTab == null)
		{
			LoggerHelper.Error("[Oss] Dialog onTabSwitched 当前界面未实现GlobalTab!!   ");
		}
		else
		{
			CDLHKHIHLEB(globalTab.KFGBJPBHPHN, globalTab.BNGIJKJJHPO, 0u, 0u);
		}
	}

	private void GKGICIEKHIC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AGIMAGDJPMG aGIMAGDJPMG = (AGIMAGDJPMG)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray oKJCOFCHFDA = DPOHPEHMMCC(BKFGAIECDGN.general_login_log, aGIMAGDJPMG.BMLEAEAAOPK, aGIMAGDJPMG.OBCNKHDDCMM, aGIMAGDJPMG.FHGFCABIMMN, aGIMAGDJPMG.HADLJHNHFNC);
		LoggerHelper.Info("send onGeneralLoginLog");
		GNOKMAEKGJK(oKJCOFCHFDA);
	}

	private void BIEBAKIJLON(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MEEENMLCLML mEEENMLCLML = (MEEENMLCLML)DKMPBDOFJNA.NGKDJOAJPGD;
		PENFIAHPNEM(mEEENMLCLML.LJIIFBMDKCB, mEEENMLCLML.MLFCLCHOPGI, mEEENMLCLML.FCOKPLKDGLF);
	}

	private void HHOMLGOLHAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EPKEJGEMLCF ePKEJGEMLCF = (EPKEJGEMLCF)DKMPBDOFJNA.NGKDJOAJPGD;
		MEKIIHLDKOM(ePKEJGEMLCF.MHOIGDFCJHD, ePKEJGEMLCF.GICFPAGICGE, ePKEJGEMLCF.AFNFJEEMDBH, ePKEJGEMLCF.KMJFHKHIHJC, ePKEJGEMLCF.OOPCDMFNNIE, ePKEJGEMLCF.NOGJOKIJCLC, ePKEJGEMLCF.JHEFBGMLCMB, ePKEJGEMLCF.OJOKMDGGNGF, ePKEJGEMLCF.PNILGHPAHAF, ePKEJGEMLCF.AHEMCDLHDMD, ePKEJGEMLCF.HDICLLGJLHK, ePKEJGEMLCF.KHGADGACIIC, ePKEJGEMLCF.LLKCKALJPPC);
	}

	private void CHDLELLNJCP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HINNIDHOLDM();
	}

	private void BDGKHNKBEKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BEJFLHGFDDA cBJNHMPKKCN = (BEJFLHGFDDA)DKMPBDOFJNA.NGKDJOAJPGD;
		HGKHPFDGMIH(cBJNHMPKKCN);
	}

	private void CAAJEDPEGJP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FOKCCLPGLAJ fOKCCLPGLAJ = (FOKCCLPGLAJ)DKMPBDOFJNA.NGKDJOAJPGD;
		OBGEJGMBPEG(fOKCCLPGLAJ.GICFPAGICGE, fOKCCLPGLAJ.JOFKANPGNHN, fOKCCLPGLAJ.OIBBBJCAJJP, fOKCCLPGLAJ.IGBHOCONEEK, fOKCCLPGLAJ.FOOAJHAKAPD);
	}

	private void HMJAJIEMBJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GOAJGOGHIPC gOAJGOGHIPC = (GOAJGOGHIPC)DKMPBDOFJNA.NGKDJOAJPGD;
		EPOBAGEBIFF(gOAJGOGHIPC.OMPKIALFHKL, gOAJGOGHIPC.KEMDNDPFMLC, gOAJGOGHIPC.NCCIPNCKKHE);
	}

	private static void BELCOHLMCHA(uint FCOKPLKDGLF, uint LLKCKALJPPC, uint AKLDKDNDKIP, uint PLDNADKNAIA, uint LEIAGFOPDHJ, uint KOPEKKOAHAD, uint IJKCIJKPEBO, uint DMBGIAPKJOI)
	{
		JArray jArray = GGHEFJIEPEG();
		uint num = DeviceInfoHelper.JNLELPCELBP();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.gym_mini_games_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.gym_mini_games_log), num, FCOKPLKDGLF, LLKCKALJPPC, AKLDKDNDKIP, PLDNADKNAIA, LEIAGFOPDHJ, KOPEKKOAHAD, IJKCIJKPEBO, DMBGIAPKJOI))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LCCPKGBDNHJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ONHEOOIDFPE oNHEOOIDFPE = (ONHEOOIDFPE)DKMPBDOFJNA.NGKDJOAJPGD;
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.kitty_cafe_extra_log, oNHEOOIDFPE.KJIHNMJKODH, oNHEOOIDFPE.AGKKGEAMLAB));
	}

	private void OAMGFOIDLIK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MDFJEPLLMEO cBJNHMPKKCN = (MDFJEPLLMEO)DKMPBDOFJNA.PGLIFEADPLM;
		KFLOBCOMBMP(cBJNHMPKKCN);
	}

	private void JANNNEOOPBG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LKMJADJGNNL bFONJIOIHAF = (LKMJADJGNNL)DKMPBDOFJNA.NGKDJOAJPGD;
		CDMIFNMFOLM(bFONJIOIHAF);
	}

	[AsyncStateMachine(typeof(DGDGCHBFACI))]
	private static UniTask CBHANJDDBNA(string MCKHOKCGENJ)
	{
		DGDGCHBFACI stateMachine = default;
		stateMachine.json = MCKHOKCGENJ;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void LNCCEFAHEGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			string[] array = new string[3]
			{
				Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString(),
				"null",
				"null"
			};
			try
			{
				array[1] = SystemInfo.systemMemorySize.ToString();
				array[2] = NKKBLDOGAAG().ToString();
			}
			catch (Exception)
			{
			}
			if (KBEBLHEANKM.OKNPILEHHAG())
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("gameloading", array);
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("update1", array);
			}
		}
	}

	private void HKBKEPELKHA(MAKGIIFNBEE CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		uint num = DHAHANAGPJP();
		uint oMPKIALFHKL = CBJNHMPKKCN.OMPKIALFHKL;
		uint dDPHLCLMCJM = CBJNHMPKKCN.DDPHLCLMCJM;
		uint fHGFCABIMMN = CBJNHMPKKCN.FHGFCABIMMN;
		int hEONDKJHGLK = CBJNHMPKKCN.HEONDKJHGLK;
		int pLBHLLMHMND = CBJNHMPKKCN.PLBHLLMHMND;
		int fOLNBIDNHLI = CBJNHMPKKCN.FOLNBIDNHLI;
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_asmr_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_asmr_log), num, oMPKIALFHKL, dDPHLCLMCJM, fHGFCABIMMN, hEONDKJHGLK, pLBHLLMHMND, fOLNBIDNHLI))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void JMBMOGLAHJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PELJFJFNCJG pELJFJFNCJG = (PELJFJFNCJG)DKMPBDOFJNA.NGKDJOAJPGD;
		HGCBJHEFOMB(pELJFJFNCJG.BCHKCJMBCJF, pELJFJFNCJG.FPLAAHCJOOB, pELJFJFNCJG.OFCHBADIANN, pELJFJFNCJG.AGPCGFCBALE);
	}

	private void JGBNCIFNBEE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PMDGGCIDHGD cBJNHMPKKCN = (PMDGGCIDHGD)DKMPBDOFJNA.NGKDJOAJPGD;
		ENAHDONIOOD(cBJNHMPKKCN);
	}

	private void CPMKONAGANH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MAKGIIFNBEE cBJNHMPKKCN = (MAKGIIFNBEE)DKMPBDOFJNA.NGKDJOAJPGD;
		HKBKEPELKHA(cBJNHMPKKCN);
	}

	public void FNIODHLGGJP(long AMKIEDHMBJA)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.sideshow_click_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.sideshow_click_log), AMKIEDHMBJA))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void IMLKAMHKAKO()
	{
		int num = ((DOIAAKIFOEE.IMGCCKBNKIG(19u) == 1) ? 1 : 2);
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.client_button_operate_log, 2, num));
	}

	private void LJGCOJAPEGG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INFDDHNFNAI iNFDDHNFNAI = (INFDDHNFNAI)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.item_log, iNFDDHNFNAI.CICBJAGANKJ, iNFDDHNFNAI.GFJBMGCOCDC, iNFDDHNFNAI.MGACDLBOEFN, iNFDDHNFNAI.FPOADFJIGDO, iNFDDHNFNAI.PPIGBLGBOPG, iNFDDHNFNAI.MOCNOCHBIGD, iNFDDHNFNAI.HJADCJOJMJF))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LJCMJFOGBHG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AONLBGDKEDP cBJNHMPKKCN = (AONLBGDKEDP)DKMPBDOFJNA.NGKDJOAJPGD;
		INNCMHODCLG(cBJNHMPKKCN);
	}

	private void JMHJMIAIEED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		long dJAADHDCAFA = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.LNLDCGMCFBL;
		LJDKGPHNPMM(0L, 0u, IPJEBGDPLAL.DarkzoneStage, NODFEJPDEFA.DzDefault, 0u, 0u, 0, dJAADHDCAFA, 0u);
	}

	private void LFJEADFNJLM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HPDEOKJPOGE hPDEOKJPOGE = (HPDEOKJPOGE)DKMPBDOFJNA.NGKDJOAJPGD;
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.lobby_wedding_log, hPDEOKJPOGE.KOPEKKOAHAD, hPDEOKJPOGE.DHHOFLAJEIH));
	}

	[AsyncStateMachine(typeof(JIFLJLJNEMD))]
	private UniTask OLANJKIILGD()
	{
		JIFLJLJNEMD stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void DMKFKNILDKE()
	{
		LoggerHelper.Info(" GetUserIp Start ");
		GameRoot.Instance.StartCoroutineSys(CNBEDDMEGPA.AKHNNFLIHCK((string ipInfoStr) =>
		{
			LoggerHelper.Info(" GetUserIp GetRequest: " + ipInfoStr);
			if (!string.IsNullOrEmpty(ipInfoStr))
			{
				try
				{
					KABAHEJKFMO = (string)JsonMapper.ToObject(ipInfoStr).get_Item("query");
				}
				catch (Exception ex)
				{
					LoggerHelper.Error(" GetUserIp Exception: " + ex.Message);
				}
			}
		}));
	}

	private void FGNODECECGB(CICGLJFPIDJ CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.plan_share_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.plan_share_log), CBJNHMPKKCN.FHOJABKBECN, CBJNHMPKKCN.KLBJFCNOHED, CBJNHMPKKCN.KOPEKKOAHAD, CBJNHMPKKCN.KLEEPHEGLBK))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void MEKIIHLDKOM(uint MHCKFIHPAJF, uint PAPNJOHELJJ, uint KCDDCPCNLCD, uint PLDNADKNAIA, uint CFPDINLKEEA, string CFJEFFEMCNH, uint JHEFBGMLCMB, uint OJOKMDGGNGF, uint PNILGHPAHAF, uint AHEMCDLHDMD, uint HDICLLGJLHK, uint KHGADGACIIC, uint LLKCKALJPPC)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.fire_mini_games_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.fire_mini_games_log), MHCKFIHPAJF, PAPNJOHELJJ, KCDDCPCNLCD, PLDNADKNAIA, CFPDINLKEEA, CFJEFFEMCNH, JHEFBGMLCMB, OJOKMDGGNGF, PNILGHPAHAF, AHEMCDLHDMD, HDICLLGJLHK, KHGADGACIIC, LLKCKALJPPC))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LJALKOLJIDA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FIBFIFEKIAF((uint)DKMPBDOFJNA.NGKDJOAJPGD);
	}

	private void IHLCGHNLICD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MOHGBLEAJDC mOHGBLEAJDC = (MOHGBLEAJDC)DKMPBDOFJNA.NGKDJOAJPGD;
		GOCJECMIOIE(mOHGBLEAJDC.DFEOIGMPEBP, mOHGBLEAJDC.OOKEJGOGFFC, mOHGBLEAJDC.JCAJPCFPADE, mOHGBLEAJDC.LHFNJANHFHF, mOHGBLEAJDC.BMLEAEAAOPK, mOHGBLEAJDC.HADLJHNHFNC);
	}

	public static void OMEGKJIELBA()
	{
		if (MMFJBMHHIEJ)
		{
			MMFJBMHHIEJ = false;
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.Loading, 0, 2, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}
	}

	private void CNDFIIPPFBO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KFAJHNKBLPC kFAJHNKBLPC = (KFAJHNKBLPC)DKMPBDOFJNA.NGKDJOAJPGD;
		BELCOHLMCHA(kFAJHNKBLPC.HADLJHNHFNC, kFAJHNKBLPC.NCOMDIFMKLO, kFAJHNKBLPC.GICFPAGICGE, kFAJHNKBLPC.KMJFHKHIHJC, kFAJHNKBLPC.APEDAHFFBEK, kFAJHNKBLPC.OMPKIALFHKL, kFAJHNKBLPC.BKHGIFHLICF, kFAJHNKBLPC.FJIGJJKIHAD);
	}

	private void NDJNFDMMPFJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0008: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void MNCPFHHAIJA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OCHAPPNDJNN();
	}

	private static void AOIGONAMOGL(uint MDKCFBGGFFA, uint BHOGADKFOCF, bool MLAEJJNBIAI)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.secret_plot_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.secret_plot_log), MDKCFBGGFFA, BHOGADKFOCF, MLAEJJNBIAI))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void KNKLANDEOIE(uint GLMHFKJLMDP, uint HNPMAKOFEGO, uint LHDMOBJBFMM)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.wish_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.wish_log), GLMHFKJLMDP, HNPMAKOFEGO, LHDMOBJBFMM))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void IANNHCCAIHK(uint DJGPNFNMKKD, uint EKMDKFBMHGM, uint BMOHLIGLBMD, uint DFIEAENAOEP, uint LLKCKALJPPC, uint CNIAKPFKFJF, uint PLDNADKNAIA, uint MKLGCENPBKL, uint PBBGCPMEAKA)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.dz_mini_games_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.dz_mini_games_log), DJGPNFNMKKD, EKMDKFBMHGM, BMOHLIGLBMD, DFIEAENAOEP, LLKCKALJPPC, CNIAKPFKFJF, PLDNADKNAIA, MKLGCENPBKL, PBBGCPMEAKA))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void BPENNIKBGOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NBMHIEOAJJH nBMHIEOAJJH = (NBMHIEOAJJH)DKMPBDOFJNA.NGKDJOAJPGD;
		IBNAOONOKAB(nBMHIEOAJJH.OPEILMDEOON, nBMHIEOAJJH.OMPKIALFHKL, nBMHIEOAJJH.ECHLHBIKPIK, nBMHIEOAJJH.ACGAODIKGGO, nBMHIEOAJJH.IGBHOCONEEK);
	}

	private void HJJACCPLBHL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NNJIDHHDJAJ nNJIDHHDJAJ = (NNJIDHHDJAJ)DKMPBDOFJNA.NGKDJOAJPGD;
		EEIENIBMOHG(nNJIDHHDJAJ.KOPEKKOAHAD, nNJIDHHDJAJ.OMBDIJEFBBF);
	}

	private void CLGFAAEOMFL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			string[] array = new string[3]
			{
				Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString(),
				"null",
				"null"
			};
			try
			{
				array[1] = SystemInfo.systemMemorySize.ToString();
				array[2] = NKKBLDOGAAG().ToString();
			}
			catch (Exception)
			{
			}
			if (KBEBLHEANKM.OKNPILEHHAG())
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("gameloading", array);
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("update2", array);
			}
		}
	}

	private static void ACAAEGENICD(uint FDKMFJFIDEI, uint OMBDIJEFBBF)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_background_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_background_log), FDKMFJFIDEI, OMBDIJEFBBF))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void LDMDOPIJDMH()
	{
		LJDFHPGOAFG lJDFHPGOAFG = new LJDFHPGOAFG
		{
			NFOKFNJACEE = OBJLEDOJGAC.AiPreset
		};
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.share_log, lJDFHPGOAFG.CBPPBBIJIFP()));
	}

	private void KJAJDEEGMHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ELACALJHMGK cBJNHMPKKCN = (ELACALJHMGK)DKMPBDOFJNA.NGKDJOAJPGD;
		LAIMFMONHGH(cBJNHMPKKCN);
	}

	private static void EEIENIBMOHG(uint KOPEKKOAHAD, uint OMBDIJEFBBF)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.gun_mark_log, KOPEKKOAHAD, OMBDIJEFBBF));
	}

	private void DFOIDCHNOOI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LHLEPCBIIMM lHLEPCBIIMM = (LHLEPCBIIMM)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_outfit_action_log, lHLEPCBIIMM.IEFEGJGGKMH, lHLEPCBIIMM.CBNANIEIDMO, lHLEPCBIIMM.OMPKIALFHKL, lHLEPCBIIMM.KPHCPDGPJBC))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	public string NNCOBJHLMCE()
	{
		_ = GameRoot.Instance.LoginServerType;
		return Singlet<PlatformLoginManager>.Instance.AccountAgent.BaseUrl + "client_config?game_channel_id={0}&version={1}&type_id={2}";
	}

	private void KFLOBCOMBMP(MDFJEPLLMEO CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.team_copy_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.team_copy_log), CBJNHMPKKCN.BHOIKAIOJIH, CBJNHMPKKCN.FFODEHHNHGL, CBJNHMPKKCN.GODDLNOFPCP, CBJNHMPKKCN.CKGPJMFGIHI, CBJNHMPKKCN.LEDPGDLPMLE))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void KMCEDPFCMKD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
			if (KBEBLHEANKM.OKNPILEHHAG())
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("rolelogin", param);
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("login", param);
			}
		}
	}

	private static void OCHAPPNDJNN()
	{
		LJDFHPGOAFG lJDFHPGOAFG = new LJDFHPGOAFG
		{
			NFOKFNJACEE = OBJLEDOJGAC.SkinBargain,
			KLEEPHEGLBK = PKBIMDCKBGL.InviteAssist
		};
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.share_log, lJDFHPGOAFG.CBPPBBIJIFP()));
	}

	private static void JDDJAOADJIF(uint APJLCBGMDML, string JAPGHBLFAKE, uint MNPDHJCGDIC, uint DLLOMGFHHHN, string BEKELALCFPO, uint LCFGHNAJNBF, uint IHNCDJBLAHP, uint ONGNCEJOLOF, uint OMBDIJEFBBF)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.asset_play_log, APJLCBGMDML, JAPGHBLFAKE, MNPDHJCGDIC, DLLOMGFHHHN, BEKELALCFPO, LCFGHNAJNBF, IHNCDJBLAHP, ONGNCEJOLOF, OMBDIJEFBBF));
	}

	private void CFKGEHANGBG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EFHLICDFLON eFHLICDFLON = (EFHLICDFLON)DKMPBDOFJNA.NGKDJOAJPGD;
		LNMBIICIGOA(eFHLICDFLON.MDFIDDJAINL, eFHLICDFLON.AOJAMOKHJBC);
	}

	private static JArray GGHEFJIEPEG()
	{
		return new JArray
		{
			"1.0.1",
			Singleton<AccountNetCmdHandler>.Instance.GetUID(),
			DKPKAKAEJLO.IMEHFOJFKKB.PHEBKNPCJGH(),
			Singleton<AccountNetCmdHandler>.Instance.KNHAOEGOJJL(),
			0
		};
	}

	private void EEEMBMAJNKM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.NGKDJOAJPGD == 19)
		{
			IMLKAMHKAKO();
		}
	}

	public override void CLOLOIGJNFF()
	{
		LoggerHelper.Info(" OperationSystem Init");
		DMKFKNILDKE();
		IOAPPAEGHPI.Add(BKFGAIECDGN.tutorial_log, "1.0.2");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gun_touch_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gun_plot_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.stage_plot_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.echo_plot_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.secret_plot_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.activity_click_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.stage_reconnect_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.wish_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.sns_follow_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.app_start_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.background_change_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_background_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.interface_open_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lounge_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gun_diary_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.dz_mini_games_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.danmu_mini_games_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.voice_set_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gun_vow_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.stage_story_log, "1.0.2");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gun_file_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.app_start_funnel_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.tpsshoot_mini_games_log, "1.0.4");
		IOAPPAEGHPI.Add(BKFGAIECDGN.fire_mini_games_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.download_funnel_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.stage_story_puzzle_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.stage_timeline_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.popup_push_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.asset_play_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.god_camera_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gun_mark_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.preview_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.card_background_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.client_setting_log, "1.0.2");
		IOAPPAEGHPI.Add(BKFGAIECDGN.client_button_operate_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.share_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.general_login_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_interact_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_login_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_logout_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_asmr_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_double_start_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.team_copy_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.plan_share_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.plan_import_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.general_jump_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.rouge_leave_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_selfie_log, "1.0.2");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_furniture_animation_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_selfie_edit_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.avg3d_plot_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.sideshow_click_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.bulletin_click_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.white_item_interact_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.asmr_volume_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.kitty_cafe_extra_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.guildwar_story_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.guildwar_information_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_outfit_action_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.guildwar_explore_leave_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.endless_tower_restart_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.lobby_wedding_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.grid_opt_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.item_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gacha_product_push_log, "1.0.1");
		IOAPPAEGHPI.Add(BKFGAIECDGN.h5_click_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.platform_mini_games_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.gym_mini_games_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.return_activity_jump_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.es_avg_plot_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.es_tutorial_popup_log, "1.0.0");
		IOAPPAEGHPI.Add(BKFGAIECDGN.es_explore_reconnect_log, "1.0.0");
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OnTutorialPageRead, MIKAJJIMCGJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OnGunTouchLog, OJDCEINEPFH);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GunPlotLog, BPENNIKBGOE);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.StagePlotLog, GDLBFJAMDPA);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.EchoPlotLog, GEOFFEFGIHB);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.SecretPlotLog, GIHKLPMLIEJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.ActivityClickLog, IHLCGHNLICD);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, DBALFBBCPMC);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, GLDJBHLJKKN);
		Singleton<MessageSystemEx>.Instance.AddListener(1148u, NDJNFDMMPFJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.StageFinishLog, NKEEEILFIIA);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OnLevelUpLog, DBCBHHDEKDL);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.BuyMonthCardLog, AMGDOAHKEGF);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.FirstPayLog, EMGPEKNGMDK);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.onUpdateResourceReYunSDk, MDKJNIBLMKJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OverSeaUpdateCode, LNCCEFAHEGB);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OverSeaUpdateRes, CLGFAAEOMFL);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OverSeaCreateUser, BKOHCINIJFF);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OverSeaLevelUp, FKAIEEGGBPC);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OverSeaLoginSuccess, KMCEDPFCMKD);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PayFinish, LBGEAOJBGAC);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.ReconnectToBattle, GFCLAJPLGKN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.CancelReconnectToBattle, EMOGADIHGIM);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.ReconnectToDarkZone, PIPLCBOMHIL);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.CancelReconnectToDarkZone, JMHJMIAIEED);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.WishLog, AEPJAIKALDN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.SnsFollowLog, LJALKOLJIDA);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.BackgroundChangeLog, PEGBMILACKJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyBackgroundLog, OMNNOFOCFAA);
		Singleton<MessageSystemEx>.Instance.AddListener(1424u, BEBBFCGFJBP);
		Singleton<MessageSystemEx>.Instance.AddListener(301083u, LEGAIEPCIFE);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OnTabSwitched, MOAHOAHLDMD);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, IFHICANKHJN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OnLoungeLog, MCAMHPHKLOA);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OnPlayGunDiary, HMJAJIEMBJB);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PlatformLoginManagerInitialized, FLPNBPGKGHK);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.DzMiniGamesLog, FOGJNMINJIG);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.DanmuMiniGamesLog, KPHHOHHGAJN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.FireMiniGamesLog, HHOMLGOLHAB);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GymMiniGamesLog, CNDFIIPPFBO);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.VoiceSetLog, JPPCFCJMCID);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LoungeRecordLog, NNCCGFIKAIE);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LoveVowLog, FIGKHNBPJKC);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.StageStoryLog, JANNNEOOPBG);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.AppStartFunnelLog, FDAEFENEDMN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.TpsShootMiniGamesLog, KGENGDBOGPN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.StageTimelineLog, CAAJEDPEGJP);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PopupPushLog, EGEDKHDECKD);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.AddressMemoLog, ONLPJMKJADK);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PlayAssetLog, FFFKCLKANFG);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.StageStoryPuzzleLog, JGBNCIFNBEE);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.BattleGodCameraLog, IJIBBJNALJP);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GunMarkLog, HJJACCPLBHL);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PreviewLog, NDBEHFCEHAM);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.CardBackgroundLog, CFKGEHANGBG);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.BackendBGMSwitch, EKDDGIGAHBE);
		Singleton<MessageSystemEx>.Instance.AddListener(5010u, EEEMBMAJNKM);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, GFEFEKKEOCM);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.SkinBargainAssist, MNCPFHHAIJA);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.WorldBossShareOperation, KKPDFOBJFOP);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.AiPresetShareOperation, HNHMABPHIEP);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GeneralLoginLog, GKGICIEKHIC);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyInteractLog, LJCMJFOGBHG);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyLoginLog, BDGKHNKBEKF);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyLogoutLog, PBEDIAJJOLN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyAsmrLog, CPMKONAGANH);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyDualStartLog, LBGJNKIJBLF);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.CopyTeamLog, OAMGFOIDLIK);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PlanShareLog, LGEDBDNAIBJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PlanImportLog, CPNBNOCCBAM);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GeneralJumpLog, PKPGDMNODKN);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.RogueV2LeaveLog, KJAJDEEGMHI);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyPhotoLog, CHDLELLNJCP);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyFurnitureAnimationLog, FOFJMKHKMJJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.lobby_selfie_edit_log, DBPBEFLKFOA);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.Avg3dPlotLog, IKGEFHBGMMH);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.AsmrVolumeLog, FLLECMMHJII);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.KittyCafeExtraLog, LCCPKGBDNHJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GuildWarStoryLog, GGFPADJEIHJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GuildWarInformationLog, HMGDNGMKPHC);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyOutfitActionLog, DFOIDCHNOOI);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.OnLeaveSurvey, AOKGCAKGKOL);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.EndlessTowerRestart, LFFECMGCPND);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.LobbyWeddingLog, LFJEADFNJLM);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GridOptLog, MOMFDLCMMKB);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.ItemLog, LJGCOJAPEGG);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.GachaProductPushLog, JMBMOGLAHJB);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.H5ClickLog, BCFKLHOIHME);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.PlatformMiniGamesLog, EFIFKNFHMMG);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.ReturnActivityJumpLog, BIEBAKIJLON);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.EsAvgPlotLog, IKKEFPOKOCJ);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.EsTutorialPopupLog, GPLFMAAJPFK);
		Singleton<MessageSystemEx>.Instance.AddListener(LPHEALCCDFF.EsExploreReconnectLog, AIGFHOIGBKH);
		GDIKJGMCBLF();
		PPLBALGPEOO();
	}

	private static string MAFGDJEHOIK(int JKGKBGCPPDN)
	{
		PPONOKJECGK.Clear();
		for (int i = 0; i < JKGKBGCPPDN; i++)
		{
			char value = (char)UnityEngine.Random.Range(97, 123);
			PPONOKJECGK.Append(value);
		}
		string result = PPONOKJECGK.ToString();
		PPONOKJECGK.Clear();
		return result;
	}

	private static void PLHHHOBMDKP(ADMOHHHBPKL INDEKEJGNPI, uint DONIJOKCEHD, uint DDDBJCFCICI, int IGFDKGHPMNP, int OEGCNIKIGCE, IDictionary<uint, uint> AEAHECODDMK, uint OHINBFKFPMM, uint PKLHLHFFCLD, NODFEJPDEFA HOEMBIBGEPF, uint DHIALHLNLFH, uint CBHPJJAPKCC)
	{
		JArray jArray = GGHEFJIEPEG();
		string text = COCCKKOIJID(AEAHECODDMK);
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.tutorial_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.tutorial_log), (int)(INDEKEJGNPI + 1), DONIJOKCEHD, DDDBJCFCICI, IGFDKGHPMNP, OEGCNIKIGCE, text, OHINBFKFPMM, PKLHLHFFCLD, HOEMBIBGEPF, DHIALHLNLFH, CBHPJJAPKCC))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static string AHJPDMMCLDA(JObject OFOKKEIHPNI)
	{
		PPONOKJECGK.Clear();
		List<string> list = new List<string>();
		foreach (JToken item in OFOKKEIHPNI.Children())
		{
			list.Add(item.Path);
		}
		list.Sort();
		foreach (string item2 in list)
		{
			PPONOKJECGK.Append(item2);
			PPONOKJECGK.Append("=");
			PPONOKJECGK.Append(OFOKKEIHPNI.get_Item(item2));
			PPONOKJECGK.Append("&");
		}
		PPONOKJECGK.Append("gf2secret888");
		string fPCBBCBABEO = PPONOKJECGK.ToString();
		PPONOKJECGK.Clear();
		return FLMJKEKEBIF(fPCBBCBABEO).ToLower();
	}

	private void GDIKJGMCBLF()
	{
		int num = 3;
		for (int i = 3; i <= 9; i++)
		{
			string value = "event_" + i;
			LDOHIMHCCHF.Add(KEGNLCLCEJH.get_Item(i - num), value);
		}
	}

	private void MDKJNIBLMKJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singlet<PlatformLoginManager>.Instance.TrackCustomEvent("event_18", null);
	}

	private void KGENGDBOGPN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MMMCPJLELDJ mMMCPJLELDJ = (MMMCPJLELDJ)DKMPBDOFJNA.NGKDJOAJPGD;
		OGCDJHHOJAJ(mMMCPJLELDJ.GICFPAGICGE, mMMCPJLELDJ.OMPKIALFHKL, mMMCPJLELDJ.HOHEFNPLCLH, mMMCPJLELDJ.OMKDNPIIEAB, mMMCPJLELDJ.IJENLKIDKAB, mMMCPJLELDJ.GEHDGIPELJC, mMMCPJLELDJ.EINLJKCLLCC, mMMCPJLELDJ.OOHIGDCLJMD, mMMCPJLELDJ.JOFKANPGNHN, mMMCPJLELDJ.APEDAHFFBEK, mMMCPJLELDJ.APCHGALNNDA, mMMCPJLELDJ.IKKLAJMJNFA, mMMCPJLELDJ.KMJFHKHIHJC, mMMCPJLELDJ.DOIKNOJGGDL, mMMCPJLELDJ.MMEEKIOMPOL, mMMCPJLELDJ.JKGLMHDDPKA, mMMCPJLELDJ.OOPCDMFNNIE, mMMCPJLELDJ.LMFCCECHOBA, mMMCPJLELDJ.DBJPOIACDII, mMMCPJLELDJ.MCECGOJNAPA);
	}

	private static void HINNIDHOLDM()
	{
		object[] array = new object[9]
		{
			COHEKJIAPEH.COAOAPMCPKK,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		switch (COHEKJIAPEH.IPFFICMAOAA)
		{
		case BBODEAOMNAN.Camera:
			array[1] = 1;
			break;
		case BBODEAOMNAN.Commander:
			array[1] = 2;
			break;
		case BBODEAOMNAN.Selfie:
			array[1] = 3;
			break;
		default:
			array[1] = 0;
			break;
		}
		array[2] = (COHEKJIAPEH.IKJKACENAIB ? 1 : 0);
		StringBuilder stringBuilder = new StringBuilder();
		if (COHEKJIAPEH.JLCGDBCDOJM != null)
		{
			foreach (KeyValuePair<uint, DJFCOPFGBLA> item in COHEKJIAPEH.JLCGDBCDOJM)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append($"{item.Key}:{(int)item.Value}");
			}
			array[3] = stringBuilder.ToString();
		}
		else
		{
			array[3] = string.Empty;
		}
		stringBuilder.Clear();
		if (COHEKJIAPEH.JLCGDBCDOJM != null)
		{
			foreach (KeyValuePair<uint, PNNGEHPGCCC> item2 in COHEKJIAPEH.HHPMEFBCMOJ)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append($"{item2.Key}:{(int)item2.Value}");
			}
			array[4] = stringBuilder.ToString();
		}
		else
		{
			array[4] = string.Empty;
		}
		array[5] = COHEKJIAPEH.GEFBMLGCNOA;
		array[6] = (COHEKJIAPEH.IPPFHEJKMPC ? 1 : 0);
		array[7] = COHEKJIAPEH.AJHEBBGKPHA;
		array[8] = COHEKJIAPEH.MOCNOCHBIGD;
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.lobby_selfie_log, array));
	}

	public void KMMCGJNPEGP(uint FODFCDFMHCG, uint GLMHFKJLMDP, uint FCPGFIFHLFO, uint FGGOFDJBDKM)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.white_item_interact_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.white_item_interact_log), FODFCDFMHCG, GLMHFKJLMDP, FCPGFIFHLFO, FGGOFDJBDKM))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void MOMFDLCMMKB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DAEPCEPHHMC dAEPCEPHHMC = (DAEPCEPHHMC)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.grid_opt_log, dAEPCEPHHMC.OMBDIJEFBBF, dAEPCEPHHMC.BHOIKAIOJIH, dAEPCEPHHMC.AKLDKDNDKIP, dAEPCEPHHMC.LGLCMOEFFGN))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void MOAHOAHLDMD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PAOGIHIPEPD pAOGIHIPEPD = (PAOGIHIPEPD)DKMPBDOFJNA.PGLIFEADPLM;
		if (pAOGIHIPEPD != null)
		{
			CDLHKHIHLEB((int)pAOGIHIPEPD.KFGBJPBHPHN, pAOGIHIPEPD.JANFBAJHINJ, pAOGIHIPEPD.HADLJHNHFNC, pAOGIHIPEPD.BCHKCJMBCJF);
		}
	}

	private static JObject HCNFPNFDPNA(JArray DMLAAAJAFLL)
	{
		JObject jObject = new JObject();
		jObject.set_Item("nonce", (JToken)MAFGDJEHOIK(6));
		jObject.set_Item("time_stamp", (JToken)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		jObject.set_Item("open_id", (JToken)(Singlet<PlatformLoginManager>.Instance.AccountAgent?.OpenId));
		jObject.set_Item("uid", (JToken)Singleton<AccountNetCmdHandler>.Instance.GetUID());
		jObject.set_Item("game_channel_id", (JToken)DeviceInfoHelper.KBPLNNPKJOA());
		jObject.set_Item("sign", (JToken)AHJPDMMCLDA(jObject));
		jObject.set_Item("data", (JToken)DMLAAAJAFLL);
		return jObject;
	}

	private void GFCLAJPLGKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.KNJHDJNCIJH is NLJMIDDLAFP nLJMIDDLAFP)
		{
			NBCRecorder nBCRecorder = (NBCRecorder)DKMPBDOFJNA.PGLIFEADPLM;
			HAGJPJOODBL hAGJPJOODBL = nLJMIDDLAFP.LEADNIFHFPD?.AKKOFPMMLNN.EDNEIHLCGEG();
			if (hAGJPJOODBL == null)
			{
				LoggerHelper.Error("[Oss] IRoundInfoQuery not found!");
				return;
			}
			long id = nBCRecorder.StageInto.Id;
			uint pAPNJOHELJJ = nLJMIDDLAFP.PLIAKPIMEOB.IHCHOJFOAAJ;
			IPJEBGDPLAL fHHHHHIMABG = (IPJEBGDPLAL)nLJMIDDLAFP.PLIAKPIMEOB.PAPJDGEPNMB;
			uint fGGOFDJBDKM = 0u;
			int hOLGLJJKALN = hAGJPJOODBL.PNMJLDNDKMG;
			long dJAADHDCAFA = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.LNLDCGMCFBL;
			uint lLMKJKKMNAL = 0u;
			LJDKGPHNPMM(id, pAPNJOHELJJ, fHHHHHIMABG, NODFEJPDEFA.DzDefault, fGGOFDJBDKM, 1u, hOLGLJJKALN, dJAADHDCAFA, lLMKJKKMNAL);
		}
	}

	private string NKKBLDOGAAG()
	{
		try
		{
			return (Singlet<PlatformLoginManager>.Instance.GetFreeDiskSpace() / 1048576).ToString();
		}
		catch
		{
			return Singlet<PlatformLoginManager>.Instance.GetFreeDiskSpace().ToString();
		}
	}

	private static void LJDKGPHNPMM(long GOABFOMAKED, uint PAPNJOHELJJ, IPJEBGDPLAL FHHHHHIMABG, NODFEJPDEFA HOEMBIBGEPF, uint FGGOFDJBDKM, uint LHDMOBJBFMM, int HOLGLJJKALN, long DJAADHDCAFA, uint LLMKJKKMNAL)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.stage_reconnect_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.stage_reconnect_log), GOABFOMAKED, PAPNJOHELJJ, FHHHHHIMABG, HOEMBIBGEPF, FGGOFDJBDKM, LHDMOBJBFMM, HOLGLJJKALN, DJAADHDCAFA, LLMKJKKMNAL))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private uint DHAHANAGPJP()
	{
		uint result = 0u;
		if (DeviceInfoHelper.GetAdId() == "pc101")
		{
			result = 4u;
		}
		else if (Application.platform == RuntimePlatform.Android)
		{
			result = 1u;
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			result = 2u;
		}
		else if (Application.platform == RuntimePlatform.WindowsPlayer)
		{
			result = 3u;
		}
		return result;
	}

	private static bool PMLAOBFKNMO(int JDCCNFNLBIP, uint FDALOPCPACA, uint FMKIDFICACD, uint BNGBDKFKIFH)
	{
		if (FDALOPCPACA != 0)
		{
			if (OELJPAODBPN.TryGetValue(JDCCNFNLBIP, out var value))
			{
				if (value.Contains(FDALOPCPACA))
				{
					return true;
				}
				value.Add(FDALOPCPACA);
			}
			else
			{
				OELJPAODBPN.Add(JDCCNFNLBIP, new List<uint> { FDALOPCPACA });
			}
		}
		if (FMKIDFICACD != 0)
		{
			if (GGPKJAJFEPG.TryGetValue(JDCCNFNLBIP, out var value2))
			{
				if (value2.Contains(FMKIDFICACD))
				{
					return true;
				}
				value2.Add(FMKIDFICACD);
			}
			else
			{
				GGPKJAJFEPG.Add(JDCCNFNLBIP, new List<uint> { FMKIDFICACD });
			}
		}
		if (BNGBDKFKIFH != 0)
		{
			if (NAHFNJABEHF.TryGetValue(JDCCNFNLBIP, out var value3))
			{
				if (value3.Contains(BNGBDKFKIFH))
				{
					return true;
				}
				value3.Add(BNGBDKFKIFH);
			}
			else
			{
				NAHFNJABEHF.Add(JDCCNFNLBIP, new List<uint> { BNGBDKFKIFH });
			}
		}
		return false;
	}

	private static void LNENECEEBJJ(uint PAPNJOHELJJ, uint BHOGADKFOCF, bool IGFDKGHPMNP)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.stage_plot_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.stage_plot_log), PAPNJOHELJJ, BHOGADKFOCF, IGFDKGHPMNP))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void DBCBHHDEKDL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint key = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (MEFNPPDPBHJ.ContainsKey(key))
		{
			Singlet<PlatformLoginManager>.Instance.TrackCustomEvent(MEFNPPDPBHJ.get_Item(key), null);
		}
	}

	public override void ClearSysData()
	{
		OELJPAODBPN.Clear();
		GGPKJAJFEPG.Clear();
		NAHFNJABEHF.Clear();
		HFMHHAMJEDO.Clear();
	}

	private void EMGPEKNGMDK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singlet<PlatformLoginManager>.Instance.TrackCustomEvent("event_1", null);
	}

	private static void FIBFIFEKIAF(uint MBCJIIBLGPI)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.sns_follow_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.sns_follow_log), MBCJIIBLGPI))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void GLDJBHLJKKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singlet<PlatformLoginManager>.Instance.TrackCustomEvent("event_28", null);
	}

	private static void IGHIIEAAHBD(uint LLIDDPLPFBH, uint BHOGADKFOCF, bool MLAEJJNBIAI)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.echo_plot_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.echo_plot_log), LLIDDPLPFBH, BHOGADKFOCF, MLAEJJNBIAI))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LGEDBDNAIBJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CICGLJFPIDJ cBJNHMPKKCN = (CICGLJFPIDJ)DKMPBDOFJNA.NGKDJOAJPGD;
		FGNODECECGB(cBJNHMPKKCN);
	}

	private void GDLBFJAMDPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FJAPFAILGMG fJAPFAILGMG = (FJAPFAILGMG)DKMPBDOFJNA.NGKDJOAJPGD;
		LNENECEEBJJ(fJAPFAILGMG.GICFPAGICGE, fJAPFAILGMG.PGOIBKFGLIA, fJAPFAILGMG.IGBHOCONEEK);
	}

	private void EGEDKHDECKD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NJOOFBFHBHB nJOOFBFHBHB = (NJOOFBFHBHB)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.popup_push_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.popup_push_log), nJOOFBFHBHB.IIGJBNJLDBB, nJOOFBFHBHB.CICJAICKJAF, nJOOFBFHBHB.EEONJILHNMF, nJOOFBFHBHB.IHBGFLCFFBE))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void FLLECMMHJII(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OKECKLPIOFE cBJNHMPKKCN = (OKECKLPIOFE)DKMPBDOFJNA.NGKDJOAJPGD;
		cBJNHMPKKCN.FOMFAONJJPG = DeviceInfoHelper.JNLELPCELBP();
		CGGFBDIHAON(cBJNHMPKKCN);
	}

	private static void MEMHLAGFPJD(uint GLMHFKJLMDP, uint AJPCMMCADEA, uint CDNBFBNDOAL, uint DLKLLFNPLPL, uint JBDGHMEFHIO)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.gun_touch_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.gun_touch_log), GLMHFKJLMDP, AJPCMMCADEA, CDNBFBNDOAL, DLKLLFNPLPL, JBDGHMEFHIO))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void PBEDIAJJOLN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LADMPMOKIPE lADMPMOKIPE = (LADMPMOKIPE)DKMPBDOFJNA.NGKDJOAJPGD;
		DGICPDIAGIO(lADMPMOKIPE.BAOEPAKCDLP, lADMPMOKIPE.DKNDMDDOHPM, lADMPMOKIPE.FHGFCABIMMN, lADMPMOKIPE.MEFIHLOFAKF, lADMPMOKIPE.MDFGBMIDPPF, lADMPMOKIPE.COIMENLGOFL, lADMPMOKIPE.AOIMEDNJOKN, lADMPMOKIPE.OBHOCPBIPGL, lADMPMOKIPE.GENOLHNOMJE);
	}

	public override void AOLIBMFIGEL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OnTutorialPageRead, MIKAJJIMCGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OnGunTouchLog, OJDCEINEPFH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GunPlotLog, BPENNIKBGOE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.StagePlotLog, GDLBFJAMDPA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.EchoPlotLog, GEOFFEFGIHB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.SecretPlotLog, GIHKLPMLIEJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.ActivityClickLog, IHLCGHNLICD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, DBALFBBCPMC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, GLDJBHLJKKN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1148u, NDJNFDMMPFJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.StageFinishLog, NKEEEILFIIA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OnLevelUpLog, DBCBHHDEKDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.BuyMonthCardLog, AMGDOAHKEGF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.FirstPayLog, EMGPEKNGMDK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.onUpdateResourceReYunSDk, MDKJNIBLMKJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OverSeaUpdateRes, CLGFAAEOMFL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OverSeaCreateUser, BKOHCINIJFF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OverSeaLevelUp, FKAIEEGGBPC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OverSeaLoginSuccess, KMCEDPFCMKD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PayFinish, LBGEAOJBGAC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.ReconnectToBattle, GFCLAJPLGKN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.CancelReconnectToBattle, EMOGADIHGIM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.ReconnectToDarkZone, PIPLCBOMHIL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.CancelReconnectToDarkZone, JMHJMIAIEED);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.WishLog, AEPJAIKALDN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.SnsFollowLog, LJALKOLJIDA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.BackgroundChangeLog, PEGBMILACKJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyBackgroundLog, OMNNOFOCFAA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1424u, BEBBFCGFJBP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301083u, LEGAIEPCIFE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OnTabSwitched, MOAHOAHLDMD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, IFHICANKHJN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OnLoungeLog, MCAMHPHKLOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OnPlayGunDiary, HMJAJIEMBJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PlatformLoginManagerInitialized, FLPNBPGKGHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.DzMiniGamesLog, FOGJNMINJIG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.DanmuMiniGamesLog, KPHHOHHGAJN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.FireMiniGamesLog, HHOMLGOLHAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GymMiniGamesLog, CNDFIIPPFBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.VoiceSetLog, JPPCFCJMCID);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LoungeRecordLog, NNCCGFIKAIE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LoveVowLog, FIGKHNBPJKC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.StageStoryLog, JANNNEOOPBG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.AppStartFunnelLog, FDAEFENEDMN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.TpsShootMiniGamesLog, KGENGDBOGPN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.StageTimelineLog, CAAJEDPEGJP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PopupPushLog, EGEDKHDECKD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PlayAssetLog, FFFKCLKANFG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.AddressMemoLog, ONLPJMKJADK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.StageStoryPuzzleLog, JGBNCIFNBEE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.BattleGodCameraLog, IJIBBJNALJP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GunMarkLog, HJJACCPLBHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PreviewLog, NDBEHFCEHAM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.CardBackgroundLog, CFKGEHANGBG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.BackendBGMSwitch, EKDDGIGAHBE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5010u, EEEMBMAJNKM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, GFEFEKKEOCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.SkinBargainAssist, MNCPFHHAIJA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.WorldBossShareOperation, KKPDFOBJFOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.AiPresetShareOperation, HNHMABPHIEP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GeneralLoginLog, GKGICIEKHIC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyInteractLog, LJCMJFOGBHG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyLoginLog, BDGKHNKBEKF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyLogoutLog, PBEDIAJJOLN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyAsmrLog, CPMKONAGANH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyDualStartLog, LBGJNKIJBLF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.CopyTeamLog, OAMGFOIDLIK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PlanShareLog, LGEDBDNAIBJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.PlanImportLog, CPNBNOCCBAM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GeneralJumpLog, PKPGDMNODKN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyPhotoLog, CHDLELLNJCP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.lobby_selfie_edit_log, DBPBEFLKFOA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.Avg3dPlotLog, IKGEFHBGMMH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.AsmrVolumeLog, FLLECMMHJII);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.KittyCafeExtraLog, LCCPKGBDNHJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GuildWarStoryLog, GGFPADJEIHJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GuildWarInformationLog, HMGDNGMKPHC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyOutfitActionLog, DFOIDCHNOOI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.OnLeaveSurvey, AOKGCAKGKOL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.EndlessTowerRestart, LFFECMGCPND);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.LobbyWeddingLog, LFJEADFNJLM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GridOptLog, MOMFDLCMMKB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.GachaProductPushLog, JMBMOGLAHJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.ReturnActivityJumpLog, BIEBAKIJLON);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.EsAvgPlotLog, IKKEFPOKOCJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.EsTutorialPopupLog, GPLFMAAJPFK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LPHEALCCDFF.EsExploreReconnectLog, AIGFHOIGBKH);
	}

	private void LFFECMGCPND(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GPPJADEBCDK gPPJADEBCDK = (GPPJADEBCDK)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.endless_tower_restart_log, gPPJADEBCDK.BAOEPAKCDLP, gPPJADEBCDK.JCGILBILHAN, gPPJADEBCDK.IEFLEGHBKJN, gPPJADEBCDK.GICFPAGICGE, gPPJADEBCDK.IEPCHPLIGJL, gPPJADEBCDK.MIABIJBFLBE, gPPJADEBCDK.NAEJIDJEDKH, gPPJADEBCDK.HJOKACKLMNH))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void HKDGOMOAGAJ()
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.client_button_operate_log, 1, DOIAAKIFOEE.PCAKKGEOIDP));
	}

	private void MCAMHPHKLOA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PEPDMKLHNMH pEPDMKLHNMH = (PEPDMKLHNMH)DKMPBDOFJNA.NGKDJOAJPGD;
		CKKMMGDMGLH(pEPDMKLHNMH.OFCHBADIANN, pEPDMKLHNMH.OMPKIALFHKL, pEPDMKLHNMH.FHGFCABIMMN, pEPDMKLHNMH.NJFAACAJCEO);
	}

	private static void OGCDJHHOJAJ(uint AKLDKDNDKIP, uint KOPEKKOAHAD, uint CHNGIMPJNKH, uint HBEBIHNNBJD, uint ODLFOLCHPGJ, string MFEDIPDEJIO, string JAKBGNNIJKP, uint JHEFBGMLCMB, uint BHOIKAIOJIH, uint LEIAGFOPDHJ, uint FOMFAONJJPG, uint HLAINECPEMA, uint PLDNADKNAIA, uint LOKMLJIFKIO, uint GCPJKAMBJDJ, uint IBJBPIFMLHL, uint CFPDINLKEEA, uint NHNDALPJBOG, uint CHPJOHHNPAE, uint JDIOPLGDMBD)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.tpsshoot_mini_games_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.tpsshoot_mini_games_log), AKLDKDNDKIP, KOPEKKOAHAD, CHNGIMPJNKH, HBEBIHNNBJD, ODLFOLCHPGJ, MFEDIPDEJIO, JAKBGNNIJKP, JHEFBGMLCMB, BHOIKAIOJIH, LEIAGFOPDHJ, FOMFAONJJPG, 0, 0, 0, PLDNADKNAIA, LOKMLJIFKIO, GCPJKAMBJDJ, IBJBPIFMLHL, CFPDINLKEEA, NHNDALPJBOG, HLAINECPEMA, CHPJOHHNPAE, JDIOPLGDMBD))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static bool AKDDGNJOKFB(string ALDGCKLHKJK)
	{
		if (string.IsNullOrWhiteSpace(ALDGCKLHKJK))
		{
			return false;
		}
		Regex regex = new Regex("^(?:[0-9]{1,3}\\.){3}[0-9]{1,3}$");
		Regex regex2 = new Regex("^([0-9a-fA-F]{1,4}:){7}[0-9a-fA-F]{1,4}$");
		if (!regex.IsMatch(ALDGCKLHKJK))
		{
			return regex2.IsMatch(ALDGCKLHKJK);
		}
		return true;
	}

	private void HNHMABPHIEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LDMDOPIJDMH();
	}

	private static string FLMJKEKEBIF(string FPCBBCBABEO)
	{
		PPONOKJECGK.Clear();
		byte[] bytes = Encoding.UTF8.GetBytes(FPCBBCBABEO);
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(bytes);
		for (int i = 0; i < array.Length; i++)
		{
			PPONOKJECGK.Append(Convert.ToString(array[i], 16).PadLeft(2, '0'));
		}
		string result = PPONOKJECGK.ToString();
		PPONOKJECGK.Clear();
		return result;
	}

	private void GIHKLPMLIEJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CMNLPPBPOIC cMNLPPBPOIC = (CMNLPPBPOIC)DKMPBDOFJNA.NGKDJOAJPGD;
		AOIGONAMOGL(cMNLPPBPOIC.ECHLHBIKPIK, cMNLPPBPOIC.PGOIBKFGLIA, cMNLPPBPOIC.IGEOKNILOCF);
	}

	private void CPNBNOCCBAM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GCGCPMCFFJN cBJNHMPKKCN = (GCGCPMCFFJN)DKMPBDOFJNA.NGKDJOAJPGD;
		KBEHFIJIHEP(cBJNHMPKKCN);
	}

	private static void GNOKMAEKGJK(JArray OKJCOFCHFDA)
	{
		if (OKJCOFCHFDA == null)
		{
			return;
		}
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken OKJCOFCHFDum in OKJCOFCHFDA)
		{
			jArray.Add(OKJCOFCHFDum);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	public void GNFEBHGFGMG(long IHCHOJFOAAJ, long JJBPJAPNEKF = 0L)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.bulletin_click_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.bulletin_click_log), IHCHOJFOAAJ, JJBPJAPNEKF))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void HMGDNGMKPHC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MHJDNHNHNLL mHJDNHNHNLL = (MHJDNHNHNLL)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.guildwar_information_log, mHJDNHNHNLL.DJGPNFNMKKD, mHJDNHNHNLL.MMFBODLGBOG, mHJDNHNHNLL.PBBGCPMEAKA, mHJDNHNHNLL.IBJBPIFMLHL, mHJDNHNHNLL.JMEIJPLGJKA, mHJDNHNHNLL.KOHJAJMHFAO, mHJDNHNHNLL.KCIPJFKDOHH))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void GNOKMAEKGJK(JObject OFOKKEIHPNI)
	{
		if (OFOKKEIHPNI != null)
		{
			GNOKMAEKGJK(OFOKKEIHPNI.ToString(Formatting.None));
		}
	}

	private static JArray DPOHPEHMMCC(string DINDLIEBJGP, string OMNDMLIAOCM, params object[] MLABEADMMBJ)
	{
		JArray jArray = new JArray();
		jArray.Add(DINDLIEBJGP);
		jArray.Add(OMNDMLIAOCM);
		foreach (object obj in MLABEADMMBJ)
		{
			if (obj is bool flag)
			{
				jArray.Add(flag ? 1 : 0);
			}
			else if (obj is uint num)
			{
				jArray.Add((long)num);
			}
			else if (obj is IList<uint> list)
			{
				PPONOKJECGK.Clear();
				for (int j = 0; j < list.Count; j++)
				{
					uint num2 = list.get_Item(j);
					if (j != list.Count - 1)
					{
						PPONOKJECGK.Append(num2 + ",");
					}
					else
					{
						PPONOKJECGK.Append(num2);
					}
				}
				jArray.Add(PPONOKJECGK.ToString());
				PPONOKJECGK.Clear();
			}
			else
			{
				jArray.Add(obj);
			}
		}
		return jArray;
	}

	private void BCFKLHOIHME(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NLPLMDIKNMG nLPLMDIKNMG = (NLPLMDIKNMG)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.h5_click_log, nLPLMDIKNMG.FCOKPLKDGLF, nLPLMDIKNMG.POJKBGCNNDB))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	[AsyncStateMachine(typeof(GJENJAOBIBM))]
	private UniTask CIKNMKDGIKN()
	{
		GJENJAOBIBM stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void ABFJDAKDDKF(KBHEEGIJIBI CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		DHAHANAGPJP();
		uint hKPKIHEIFDO = CBJNHMPKKCN.HKPKIHEIFDO;
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_double_start_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_double_start_log), hKPKIHEIFDO))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void DGICPDIAGIO(uint PBBGCPMEAKA, uint OGCAPAPBEFE, uint MKLGCENPBKL, uint NGEDFIHLFOG, uint KJJGNNGDEOF, uint BAEHCCBFIJK, uint NLOMNNJGLPP, uint HGCHFLHNDLJ, uint GKKLKOCKAOH)
	{
		JArray jArray = GGHEFJIEPEG();
		uint num = DHAHANAGPJP();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_logout_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_logout_log), num, PBBGCPMEAKA, OGCAPAPBEFE, MKLGCENPBKL, NGEDFIHLFOG, KJJGNNGDEOF, BAEHCCBFIJK, NLOMNNJGLPP, HGCHFLHNDLJ, GKKLKOCKAOH))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	public static void MMJJOPPDKMN()
	{
		MMFJBMHHIEJ = true;
	}

	private void JPPCFCJMCID(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HAGOINDEDPM(((GAGGDPMNPPM)DKMPBDOFJNA.NGKDJOAJPGD).GHPFNOFBGGA);
	}

	private static string APHCANOMNNA()
	{
		if (string.IsNullOrEmpty(DEAPNIGCLJG))
		{
			DEAPNIGCLJG = $"{DKPKAKAEJLO.IMEHFOJFKKB.PHEBKNPCJGH()}_{DeviceInfoHelper.GDDHNDNBKNC()}";
		}
		return DEAPNIGCLJG;
	}

	[AsyncStateMachine(typeof(OLANPEONKEJ))]
	private UniTask DDFMAEIEPMH()
	{
		OLANPEONKEJ stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void EPOBAGEBIFF(uint GLMHFKJLMDP, uint BDEKMFEGEIP, bool IBAIINEKPCE)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.gun_diary_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.gun_diary_log), GLMHFKJLMDP, BDEKMFEGEIP, IBAIINEKPCE))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private async void FLPNBPGKGHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		await DDFMAEIEPMH();
	}

	private static void MFACKJAOIKJ(string BOCDEDANCBH, string EIOHEJCGKHO, string IHFIAKGLGHE, string PAKHPPBIPNG, int AOGGJCLADJL, string AMOENAOFFEJ, uint FOMFAONJJPG)
	{
	}

	public static PECFAIPNLMA CHFKDJILNGC()
	{
		return new PECFAIPNLMA
		{
			NBPPJHMEIBG = ODNAAMHKMGI(),
			OKAALDIBBNG = DeviceInfoHelper.FLPJHMMKIIJ(),
			HBGMBEPNEAE = DeviceInfoHelper.GetAdId(),
			EENNFMCDAIE = DeviceInfoHelper.DFPBMLKLCAE(),
			BDCOFLLBAJC = PBJBNHDKNFH.BDCOFLLBAJC,
			AFKKIOHODHE = DeviceInfoHelper.LPJPBCOKCLP()
		};
	}

	private void FIGKHNBPJKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			OAOBCBPAKGH oAOBCBPAKGH = (OAOBCBPAKGH)DKMPBDOFJNA.NGKDJOAJPGD;
			NJOCMFFDABB(oAOBCBPAKGH.OMPKIALFHKL, oAOBCBPAKGH.IGBHOCONEEK);
		}
	}

	private void CKKMMGDMGLH(uint PKLHLHFFCLD, uint GLMHFKJLMDP, int MKLGCENPBKL, IList<uint> DENHDJCJAGB)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lounge_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lounge_log), PKLHLHFFCLD, GLMHFKJLMDP, MKLGCENPBKL, DENHDJCJAGB))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void NNCCGFIKAIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MBOBPGJHGOF mBOBPGJHGOF = (MBOBPGJHGOF)DKMPBDOFJNA.NGKDJOAJPGD;
		ALPIOLIJEDI(mBOBPGJHGOF.OMPKIALFHKL, mBOBPGJHGOF.OJEKGNBAAFC, mBOBPGJHGOF.CJJGPCEKHHA, mBOBPGJHGOF.IGBHOCONEEK);
	}

	private void PKPGDMNODKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AHGAIOPCMFC cBJNHMPKKCN = (AHGAIOPCMFC)DKMPBDOFJNA.NGKDJOAJPGD;
		HAHLHKFEAOA(cBJNHMPKKCN);
	}

	private static void KMAHJDHKFFM(bool NMBFAHLNFFF)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.god_camera_log, NMBFAHLNFFF));
	}

	private static void HBBEMCJJFEA(JPBKGNADFHF JKCJEAPHING)
	{
		if (JKCJEAPHING != null)
		{
			LJDFHPGOAFG lJDFHPGOAFG = new LJDFHPGOAFG
			{
				NFOKFNJACEE = OBJLEDOJGAC.WorldBoss,
				PLGHBDILIFA = JKCJEAPHING.CJLCLDBNJKK,
				KLEEPHEGLBK = JKCJEAPHING.CKHLCBGIMLD,
				MOCNOCHBIGD = JKCJEAPHING.IGJDGCBELDO
			};
			GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.share_log, lJDFHPGOAFG.CBPPBBIJIFP()));
		}
	}

	private void PIPLCBOMHIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)checked((short)/*Error near IL_0003: Stack underflow*/))
		{
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
			{
				/*Error near IL_000c: Unknown opcode: 0x24*/;
			}
			if (/*Error near IL_004c: Stack underflow*/ != /*Error near IL_004c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_004c: Not a type handle*/;
		}
		/*Error near IL_003d: Invalid branch target*/;
	}

	private void FKAIEEGGBPC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
			bool flag = KBEBLHEANKM.OKNPILEHHAG();
			if (flag)
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("stdrechargeprompt", param);
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("level_up", param);
			}
			if (DKMPBDOFJNA.NGKDJOAJPGD is uint num && num == 20 && !flag)
			{
				Singlet<PlatformLoginManager>.Instance.StatsEvent("level_20", param);
			}
		}
	}

	private void HAHLHKFEAOA(AHGAIOPCMFC CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.general_jump_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.general_jump_log), CBJNHMPKKCN.EJNGLLMEPID, CBJNHMPKKCN.LEEOJJADBJO, CBJNHMPKKCN.FOJDEDODOCM))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void HGKHPFDGMIH(BEJFLHGFDDA CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		uint num = DHAHANAGPJP();
		uint dKNDMDDOHPM = CBJNHMPKKCN.DKNDMDDOHPM;
		uint bAOEPAKCDLP = CBJNHMPKKCN.BAOEPAKCDLP;
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_login_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_login_log), num, bAOEPAKCDLP, dKNDMDDOHPM))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private static void GOCJECMIOIE(uint KDABBICNPDJ, uint ODMIBDPNFMB, uint NFOHGCDNEBN, uint NGLFLNBPMOE, uint NFOKFNJACEE, uint BBADBPKMNDA)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.activity_click_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.activity_click_log), KDABBICNPDJ, ODMIBDPNFMB, NFOHGCDNEBN, NGLFLNBPMOE, NFOKFNJACEE, BBADBPKMNDA))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void MIKAJJIMCGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INPOGMGKEKG iNPOGMGKEKG = (INPOGMGKEKG)DKMPBDOFJNA.NGKDJOAJPGD;
		PLHHHOBMDKP(iNPOGMGKEKG.IADFPNDOMEK, iNPOGMGKEKG.NIGNAOPNOIE, iNPOGMGKEKG.JIHMJKMMILL, iNPOGMGKEKG.IGBHOCONEEK ? 1 : 0, iNPOGMGKEKG.HEKNKKLAOLI ? 1 : 0, iNPOGMGKEKG.BCLMHEALAJJ(), Singleton<AccountNetCmdHandler>.Instance.GetLevel(), iNPOGMGKEKG.OFCHBADIANN, iNPOGMGKEKG.BIJHFJJLPGK, iNPOGMGKEKG.PHCJHHIGEBE, iNPOGMGKEKG.CKDGFNDIMMN);
	}

	private void BEBBFCGFJBP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int nHKPCEKHMKG = ((KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD).NHKPCEKHMKG;
		GlobalTab globalTab = GlobalTab.MHDFFEDEDNF();
		CDLHKHIHLEB(nHKPCEKHMKG, globalTab ? globalTab.BNGIJKJJHPO : 0u, 0u, 0u);
	}

	private void DBPBEFLKFOA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EOKLDPGJBKO cBJNHMPKKCN = (EOKLDPGJBKO)DKMPBDOFJNA.PGLIFEADPLM;
		HJAHADBGNEH(cBJNHMPKKCN);
	}

	private void NDBEHFCEHAM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GJKKGPNBBEF gJKKGPNBBEF = (GJKKGPNBBEF)DKMPBDOFJNA.NGKDJOAJPGD;
		MKAAMOBDACM(gJKKGPNBBEF.LGNCKEIJOED, gJKKGPNBBEF.LEDPGDLPMLE);
	}

	public static void DEBBMOHBIEC()
	{
		if (MMFJBMHHIEJ)
		{
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.Loading, 0, 1, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}
	}

	private void DBALFBBCPMC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0008: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private static void NIGMMPJMCJE()
	{
		KCGMNBEOBDN kCGMNBEOBDN = new KCGMNBEOBDN
		{
			IHFIAKGLGHE = DeviceInfoHelper.FLPJHMMKIIJ(),
			PJBMCCAJMML = ResUtils.GetGetClientVersion(),
			ECHPONAECLP = DeviceInfoHelper.LPJPBCOKCLP(),
			CMGBAOEMMLA = GameRoot.Instance.LanguageType.ToString(),
			EJEAFLAIJLG = ((DMKMMCGGAKC)Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL/*cast due to constrained. prefix*/).ToString(),
			AGKLFPHALGP = ((MDAJHMOKBBG)DOIAAKIFOEE.MJJPFPHICKM/*cast due to constrained. prefix*/).ToString(),
			OAOGAHNGDLC = ((MDAJHMOKBBG)DOIAAKIFOEE.POJKAANGHOA/*cast due to constrained. prefix*/).ToString(),
			OHMEFHJBHCG = DOIAAKIFOEE.CJCNMFMKLGE[DOIAAKIFOEE.BGKALMEMHPN],
			MOEMMKLPPFA = DOIAAKIFOEE.HHGJECGMJNH,
			PFDPKLODJDA = DOIAAKIFOEE.MPPAGKFMHBN,
			HOPGLKDFBHC = DOIAAKIFOEE.KLHHMEGAGHN,
			JPPPEIODNNN = DOIAAKIFOEE.FOICAJBKGLO,
			MENGKOPFOBM = DOIAAKIFOEE.GLDIHAJJGLH,
			AJPNBJOHFLO = DOIAAKIFOEE.DBEDDCBLEMP,
			HBFNOFKGLKA = DOIAAKIFOEE.HIKIJHBDEBB,
			CMGHFAHINMN = DeviceInfoHelper.KBPLNNPKJOA(),
			KNILEHGIFOO = DeviceInfoHelper.GetAdId(),
			JFBKJFJGFGC = DOIAAKIFOEE.JCEPCLHGDFG,
			FAIIIEOBPNA = DOIAAKIFOEE.FFGBBDDCILB,
			AFFGHHGGHHG = DOIAAKIFOEE.LNPBNIKKHLI,
			BBPEGPMGEMN = DOIAAKIFOEE.OHDOFCPBNLE,
			CNFLMOIOKIF = DOIAAKIFOEE.PJGLKFAMJJI
		};
		int num = DOIAAKIFOEE.IGECGDACECE;
		if (num == 0)
		{
			kCGMNBEOBDN.PEGOBOLOJCG = "full_screen";
		}
		else if (num < 0)
		{
			kCGMNBEOBDN.PEGOBOLOJCG = "window_max";
		}
		else
		{
			List<Resolution> list = Singleton<MBHDLHCPHHN>.Instance.GFPFANNINGN;
			if (num <= list.Count)
			{
				Resolution resolution = list.get_Item(num - 1);
				kCGMNBEOBDN.PEGOBOLOJCG = $"{resolution.width}*{resolution.height}";
			}
			else
			{
				kCGMNBEOBDN.PEGOBOLOJCG = "invalid_setting";
			}
		}
		int num2 = DOIAAKIFOEE.JHLLFFMEEAA;
		if (num2 >= 0 && num2 < DOIAAKIFOEE.OIELNBPCAKG.Length)
		{
			int jFDBEBMJNEE = DOIAAKIFOEE.OIELNBPCAKG[num2];
			kCGMNBEOBDN.FJDLDJKEAGP = EBCJIPKAPGO.OFEBOBIAHIM(jFDBEBMJNEE);
		}
		else
		{
			kCGMNBEOBDN.FJDLDJKEAGP = 0;
		}
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.client_setting_log, kCGMNBEOBDN.CBPPBBIJIFP()));
	}

	private void KBEHFIJIHEP(GCGCPMCFFJN CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.plan_import_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.plan_import_log), CBJNHMPKKCN.FHOJABKBECN, CBJNHMPKKCN.KLBJFCNOHED, CBJNHMPKKCN.KOPEKKOAHAD, CBJNHMPKKCN.LNMNIOPABEL, CBJNHMPKKCN.PLDNADKNAIA, CBJNHMPKKCN.CBGHPLMDEPP))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void LBGJNKIJBLF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KBHEEGIJIBI cBJNHMPKKCN = (KBHEEGIJIBI)DKMPBDOFJNA.PGLIFEADPLM;
		ABFJDAKDDKF(cBJNHMPKKCN);
	}

	private void CDMIFNMFOLM(LKMJADJGNNL BFONJIOIHAF)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.stage_story_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.stage_story_log), BFONJIOIHAF.DMHCKOJOPNN, BFONJIOIHAF.CANLHBDBIBC, BFONJIOIHAF.PGOIBKFGLIA, BFONJIOIHAF.EHDNNEELLOF, BFONJIOIHAF.BAHAOJPLAEG, BFONJIOIHAF.OFCHBADIANN, BFONJIOIHAF.IGBHOCONEEK, BFONJIOIHAF.EMKDAPOEPHI, BFONJIOIHAF.GPLMJDMLKJA, BFONJIOIHAF.AOJFJLPGCDP, BFONJIOIHAF.IOKJMCCGMHO))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void GEOFFEFGIHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LHEDDEBEBAC lHEDDEBEBAC = (LHEDDEBEBAC)DKMPBDOFJNA.NGKDJOAJPGD;
		IGHIIEAAHBD(lHEDDEBEBAC.OHJPGALMGGP, lHEDDEBEBAC.PGOIBKFGLIA, lHEDDEBEBAC.IGEOKNILOCF);
	}

	private void GGFPADJEIHJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OGKPJPPKDEI oGKPJPPKDEI = (OGKPJPPKDEI)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.guildwar_story_log, oGKPJPPKDEI.DJGPNFNMKKD, oGKPJPPKDEI.MMFBODLGBOG, oGKPJPPKDEI.PBBGCPMEAKA, oGKPJPPKDEI.IBJBPIFMLHL, oGKPJPPKDEI.JMEIJPLGJKA, oGKPJPPKDEI.ECEBHMECOGM, oGKPJPPKDEI.HKPKIHEIFDO, oGKPJPPKDEI.BJCCIIPEEGL, oGKPJPPKDEI.MHJEHFCMBLK))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void IKGEFHBGMMH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GIFMAPGCIGE gIFMAPGCIGE = (GIFMAPGCIGE)DKMPBDOFJNA.NGKDJOAJPGD;
		BIDNCLJJEFK(gIFMAPGCIGE.DMHCKOJOPNN, gIFMAPGCIGE.CANLHBDBIBC, gIFMAPGCIGE.FOOAJHAKAPD, gIFMAPGCIGE.MILILHIEJNJ);
	}

	private void AEPJAIKALDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OHACBPLNIHN item = (OHACBPLNIHN)DKMPBDOFJNA.NGKDJOAJPGD;
		if (!HFMHHAMJEDO.Contains(item))
		{
			KNKLANDEOIE(item.OMPKIALFHKL, item.NCJEBBJBGDG, item.OBCNKHDDCMM);
			HFMHHAMJEDO.Add(item);
		}
	}

	private void INNCMHODCLG(AONLBGDKEDP CBJNHMPKKCN)
	{
		JArray jArray = GGHEFJIEPEG();
		uint num = 0u;
		if (DeviceInfoHelper.GetAdId() == "pc101")
		{
			num = 4u;
		}
		else if (Application.platform == RuntimePlatform.Android)
		{
			num = 1u;
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			num = 2u;
		}
		else if (Application.platform == RuntimePlatform.WindowsPlayer)
		{
			num = 3u;
		}
		uint dKNDMDDOHPM = CBJNHMPKKCN.DKNDMDDOHPM;
		uint eMPDGEHGJHE = CBJNHMPKKCN.EMPDGEHGJHE;
		uint lAIEICGEBEP = CBJNHMPKKCN.LAIEICGEBEP;
		uint iEFEGJGGKMH = CBJNHMPKKCN.IEFEGJGGKMH;
		uint bAOEPAKCDLP = CBJNHMPKKCN.BAOEPAKCDLP;
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_interact_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_interact_log), num, dKNDMDDOHPM, eMPDGEHGJHE, lAIEICGEBEP, iEFEGJGGKMH, bAOEPAKCDLP))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void NKEEEILFIIA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PCOILLAMMGA pCOILLAMMGA = (PCOILLAMMGA)DKMPBDOFJNA.PGLIFEADPLM;
		if (NFHJDAHODLD.IndexOf(pCOILLAMMGA.GICFPAGICGE) > -1)
		{
			Singlet<PlatformLoginManager>.Instance.TrackCustomEvent($"event_{19 + NFHJDAHODLD.IndexOf(pCOILLAMMGA.GICFPAGICGE)}", null);
		}
		if (pCOILLAMMGA.AKKIOHAPEMJ == EGAHAJMOIEO.Win && LDOHIMHCCHF.ContainsKey(pCOILLAMMGA.GICFPAGICGE))
		{
			Singlet<PlatformLoginManager>.Instance.TrackCustomEvent(LDOHIMHCCHF.get_Item(pCOILLAMMGA.GICFPAGICGE), null);
		}
		if (KBEBLHEANKM.LHPJEEKKJCE() && !KBEBLHEANKM.OKNPILEHHAG())
		{
			string text = "stage_";
			int num = NFHJDAHODLD.IndexOf(pCOILLAMMGA.GICFPAGICGE);
			if (num > -1)
			{
				text += 101 + num;
				string[] param = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				Singlet<PlatformLoginManager>.Instance.StatsEvent(text, param);
			}
			int num2 = KMLFNBFJILC.IndexOf(pCOILLAMMGA.GICFPAGICGE);
			if (num2 > -1)
			{
				text += 210 + num2 * 100;
				string[] param2 = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				Singlet<PlatformLoginManager>.Instance.StatsEvent(text, param2);
			}
		}
		if (KBEBLHEANKM.LHPJEEKKJCE() && KBEBLHEANKM.OKNPILEHHAG())
		{
			int num3 = NDJBGFMDFMK.IndexOf(pCOILLAMMGA.GICFPAGICGE);
			if (num3 > -1)
			{
				string eventName = "level0" + (num3 * 100 + 110);
				string[] param3 = new string[1] { Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString() };
				Singlet<PlatformLoginManager>.Instance.StatsEvent(eventName, param3);
			}
		}
	}

	private void FOGJNMINJIG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AGOKFHOANOG aGOKFHOANOG = (AGOKFHOANOG)DKMPBDOFJNA.NGKDJOAJPGD;
		IANNHCCAIHK(aGOKFHOANOG.NEHAAJCANMG, aGOKFHOANOG.NFCPDJDMDMH, aGOKFHOANOG.GEIPBDIBPPH, aGOKFHOANOG.IDCDOBMGOKG, aGOKFHOANOG.NCOMDIFMKLO, aGOKFHOANOG.MMDABBJGEAC, aGOKFHOANOG.KMJFHKHIHJC, aGOKFHOANOG.FHGFCABIMMN, aGOKFHOANOG.BAOEPAKCDLP);
	}

	private void OBGEJGMBPEG(uint PAPNJOHELJJ, int FHHHHHIMABG, string JEOKPCNNIPI, bool IGFDKGHPMNP, uint FGMANOEIBJL)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.stage_timeline_log, PAPNJOHELJJ, FHHHHHIMABG, JEOKPCNNIPI, IGFDKGHPMNP, FGMANOEIBJL));
	}

	private void FDAEFENEDMN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KFKAAODFDAO item = (KFKAAODFDAO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (string.IsNullOrEmpty(ADBBEHIAMJB))
		{
			NALMDJFNBIP.Enqueue(item);
		}
		else
		{
			HDPALEOEHPN(item.IHBGFLCFFBE, item.NKJOHEMJDNJ, item.OFCHBADIANN, item.HLENHFPIGJE, item.EBKIPKDCCOL, item.GGJBIHEOGJA, item.NAEJIDJEDKH);
		}
	}

	private static void GNOKMAEKGJK(string MCKHOKCGENJ)
	{
		CBHANJDDBNA(MCKHOKCGENJ);
	}

	private void EFIFKNFHMMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LDIPGFPJHDH lDIPGFPJHDH = (LDIPGFPJHDH)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.platform_mini_games_log, lDIPGFPJHDH.FCOKPLKDGLF, lDIPGFPJHDH.AKLDKDNDKIP, lDIPGFPJHDH.KOPEKKOAHAD, lDIPGFPJHDH.PLDNADKNAIA, lDIPGFPJHDH.AOKMAKJPDIE, lDIPGFPJHDH.CFJEFFEMCNH, lDIPGFPJHDH.JHEFBGMLCMB, lDIPGFPJHDH.GMNHPIOFFFK, lDIPGFPJHDH.AEPPEPMONGD, lDIPGFPJHDH.GENJPKEFLPN))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void AMGDOAHKEGF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singlet<PlatformLoginManager>.Instance.TrackCustomEvent("event_2", null);
	}

	private void IFHICANKHJN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		uint hNPMAKOFEGO = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num == 19)
		{
			KNKLANDEOIE(0u, hNPMAKOFEGO, 2u);
		}
	}

	private static void LNMBIICIGOA(uint FIDPIKFIPEH, uint OCCJPOJFAAF)
	{
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.card_background_log, FIDPIKFIPEH, OCCJPOJFAAF));
	}

	private void IKKEFPOKOCJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ODKDBJNFPGG oDKDBJNFPGG = (ODKDBJNFPGG)DKMPBDOFJNA.NGKDJOAJPGD;
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.es_avg_plot_log, oDKDBJNFPGG.NEHAAJCANMG, oDKDBJNFPGG.DMHCKOJOPNN, oDKDBJNFPGG.OFCHBADIANN, oDKDBJNFPGG.FOOAJHAKAPD, oDKDBJNFPGG.ECACHAFPGOH));
	}

	private void NJOCMFFDABB(uint GLMHFKJLMDP, uint IGFDKGHPMNP)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.gun_vow_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.gun_vow_log), GLMHFKJLMDP, IGFDKGHPMNP))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void ONLPJMKJADK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JBOGINFJEOO jBOGINFJEOO = (JBOGINFJEOO)DKMPBDOFJNA.NGKDJOAJPGD;
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.address_memo_log, jBOGINFJEOO.MOLMKCBPIAH, jBOGINFJEOO.AFKKIOHODHE, jBOGINFJEOO.KEKELANMDNA, jBOGINFJEOO.GPDJGDOKBMM));
	}

	private static void LPOKOCGAAED(uint HBCDHDGPODC, uint NCFJEJECIAP, uint BFIJELIFOBK, uint ALACOJEJHHD)
	{
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.background_change_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.background_change_log), HBCDHDGPODC, NCFJEJECIAP, BFIJELIFOBK, ALACOJEJHHD))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}

	private void GPLFMAAJPFK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is GMANPGEEMMF gMANPGEEMMF)
		{
			GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.es_tutorial_popup_log, gMANPGEEMMF.FOMFAONJJPG, gMANPGEEMMF.ACOMAGONNML, gMANPGEEMMF.ENFPLAHDBNO ? 1 : 0, (uint)gMANPGEEMMF.MJEDOEIJGNA, (uint)gMANPGEEMMF.PKLHLHFFCLD));
		}
	}

	private void AOKGCAKGKOL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MJLAODDLAND mJLAODDLAND = DKMPBDOFJNA.NGKDJOAJPGD as MJLAODDLAND;
		GNOKMAEKGJK(DPOHPEHMMCC(BKFGAIECDGN.guildwar_explore_leave_log, mJLAODDLAND.CBPPBBIJIFP()));
	}

	private void PEGBMILACKJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IGEDBCNNNCP iGEDBCNNNCP = (IGEDBCNNNCP)DKMPBDOFJNA.NGKDJOAJPGD;
		LPOKOCGAAED(iGEDBCNNNCP.JPAJPMMILLE, iGEDBCNNNCP.OJFIKNGMNJF, iGEDBCNNNCP.MCAEGHIJGNK, iGEDBCNNNCP.JNJIPIJILLL);
	}

	private void KPHHOHHGAJN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DEEMAOPDKAE dEEMAOPDKAE = (DEEMAOPDKAE)DKMPBDOFJNA.NGKDJOAJPGD;
		PLFFLPFBJIG(dEEMAOPDKAE.MHOIGDFCJHD, dEEMAOPDKAE.OOPCDMFNNIE, dEEMAOPDKAE.KMJFHKHIHJC, dEEMAOPDKAE.FHGFCABIMMN, dEEMAOPDKAE.FCCHDIONBNB, dEEMAOPDKAE.KKOJIKIGGNO, dEEMAOPDKAE.LALADHLJFBM, dEEMAOPDKAE.JHEFBGMLCMB);
	}

	private void FOFJMKHKMJJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CKPHIEMEJGA cKPHIEMEJGA = (CKPHIEMEJGA)DKMPBDOFJNA.NGKDJOAJPGD;
		JArray jArray = GGHEFJIEPEG();
		foreach (JToken item in DPOHPEHMMCC(BKFGAIECDGN.lobby_furniture_animation_log.ToString(), EAGLOBEBOEC(BKFGAIECDGN.lobby_furniture_animation_log), cKPHIEMEJGA.HGDCIDANMCL, cKPHIEMEJGA.OBCNKHDDCMM))
		{
			jArray.Add(item);
		}
		GNOKMAEKGJK(HCNFPNFDPNA(jArray));
	}
}
