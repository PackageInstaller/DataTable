using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.Networking;

public sealed class ANOHKGCHPHH : global::MMAJNENNFBA<ANOHKGCHPHH>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HGEGJFOGMHB : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ANOHKGCHPHH _003C_003E4__this;

		public JMFKALNHAMM logReportType;

		private string _003ClogReportUrl_003E5__2;

		private string _003Ctoken_003E5__3;

		private long _003Ctimestamp_003E5__4;

		private Dictionary<CHCAEGMPMLD, int> _003CresultDict_003E5__5;

		private List<string>.Enumerator _003C_003E7__wrap5;

		private UniTask<CHCAEGMPMLD>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ANOHKGCHPHH aNOHKGCHPHH = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00a9;
				}
				if (aNOHKGCHPHH.FBLIKIPELPP)
				{
					aNOHKGCHPHH.IOKAJPAMCMD = true;
					Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UICommanderInfoPanel)?.OOBMAFNFHCM();
					_003ClogReportUrl_003E5__2 = ClientConfig.LogReportUrl;
					_003Ctoken_003E5__3 = Singlet<PlatformLoginManager>.Instance.Token;
					_003Ctimestamp_003E5__4 = DKPKAKAEJLO.IMEHFOJFKKB.PHEBKNPCJGH();
					List<string> list = new List<string>();
					LoggerHelper.GetLogFiles(list, 10);
					_003CresultDict_003E5__5 = new Dictionary<CHCAEGMPMLD, int>();
					_003C_003E7__wrap5 = list.GetEnumerator();
					goto IL_00a9;
				}
				LoggerHelper.Error("[LogReport] 当前用户不在白名单, 不可上传Log!");
				PDOCNHDPILG.DLPJCGHFIBL("用户不在白名单, 不可上传Log!");
				goto end_IL_000e;
				IL_00a9:
				try
				{
					if (num == 0)
					{
						goto IL_00be;
					}
					goto IL_0194;
					IL_0194:
					string current = default;
					if (_003C_003E7__wrap5.MoveNext())
					{
						current = _003C_003E7__wrap5.Current;
						goto IL_00be;
					}
					goto end_IL_00a9;
					IL_00be:
					try
					{
						UniTask<CHCAEGMPMLD>.Awaiter awaiter;
						if (num != 0)
						{
							awaiter = aNOHKGCHPHH.CBHANJDDBNA(_003ClogReportUrl_003E5__2, _003Ctoken_003E5__3, logReportType, _003Ctimestamp_003E5__4, current).GetAwaiter();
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
						CHCAEGMPMLD result = awaiter.GetResult();
						if (!_003CresultDict_003E5__5.ContainsKey(result))
						{
							_003CresultDict_003E5__5.Add(result, 1);
						}
						else
						{
							Dictionary<CHCAEGMPMLD, int> dictionary = _003CresultDict_003E5__5;
							CHCAEGMPMLD key = result;
							int value = dictionary.get_Item(key) + 1;
							dictionary.set_Item(key, value);
						}
					}
					catch (Exception ex)
					{
						LoggerHelper.Error("[LogReport]\n" + ex);
					}
					goto IL_0194;
					end_IL_00a9:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap5/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap5 = default;
				if (_003CresultDict_003E5__5.ContainsKey(CHCAEGMPMLD.Error) && _003CresultDict_003E5__5.get_Item(CHCAEGMPMLD.Error) > 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260089));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260171));
				}
				aNOHKGCHPHH.IOKAJPAMCMD = false;
				Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UICommanderInfoPanel)?.OOBMAFNFHCM();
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
	private struct GCKGOBHPPML : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<CHCAEGMPMLD> _003C_003Et__builder;

		public ANOHKGCHPHH _003C_003E4__this;

		public string url;

		public string filePath;

		public JMFKALNHAMM logReportType;

		public long timestamp;

		public string token;

		private UnityWebRequest _003CwebRequest_003E5__2;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ANOHKGCHPHH aNOHKGCHPHH = _003C_003E4__this;
			CHCAEGMPMLD result;
			try
			{
				if (num == 0)
				{
					goto IL_00e3;
				}
				if (!aNOHKGCHPHH.FBLIKIPELPP)
				{
					LoggerHelper.Error("[LogReport] 当前用户不在白名单, 不可上传Log!");
					result = CHCAEGMPMLD.Error;
				}
				else if (string.IsNullOrEmpty(url))
				{
					LoggerHelper.Error("[LogReport] Post url is empty!");
					result = CHCAEGMPMLD.Error;
				}
				else
				{
					FileInfo fileInfo = new FileInfo(filePath);
					if (fileInfo.Exists)
					{
						WWWForm wWWForm = new WWWForm();
						wWWForm.AddField("type", logReportType.ToString());
						wWWForm.AddField("file_time", timestamp.ToString());
						byte[] contents = File.ReadAllBytes(filePath);
						wWWForm.AddBinaryData("file", contents, fileInfo.Name);
						_003CwebRequest_003E5__2 = UnityWebRequest.Post(url, wWWForm);
						goto IL_00e3;
					}
					LoggerHelper.Error("[LogReport] fileInfo is not Exists!");
					result = CHCAEGMPMLD.Error;
				}
				goto end_IL_000e;
				IL_00e3:
				try
				{
					UniTask<UnityWebRequest>.Awaiter awaiter;
					if (num != 0)
					{
						_003CwebRequest_003E5__2.SetRequestHeader("Authorization", token);
						IProgress<float> progress = Progress.Create((float x) =>
						{
						});
						awaiter = _003CwebRequest_003E5__2.SendWebRequest().ToUniTask(progress).GetAwaiter();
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
					if (_003CwebRequest_003E5__2.isNetworkError || _003CwebRequest_003E5__2.isHttpError)
					{
						LoggerHelper.Error("[LogReport] 发送失败!");
						result = CHCAEGMPMLD.Error;
					}
					else
					{
						JsonData jsonData = JsonMapper.ToObject(Encoding.UTF8.GetString(_003CwebRequest_003E5__2.downloadHandler.data));
						if (jsonData.get_Item("code").Int != 0)
						{
							if (jsonData.get_Item("message").String.Contains("add record failed"))
							{
								LoggerHelper.Error("[LogReport] 重复发送！");
								result = CHCAEGMPMLD.Repeat;
							}
							else
							{
								LoggerHelper.Error("[LogReport] 发送失败! result code不为0！");
								result = CHCAEGMPMLD.Error;
							}
						}
						else
						{
							result = CHCAEGMPMLD.Succeeded;
						}
					}
				}
				catch (Exception arg)
				{
					LoggerHelper.Error($"[LogReport] 发送失败!  {arg}");
					result = CHCAEGMPMLD.Error;
				}
				finally
				{
					if (num < 0 && _003CwebRequest_003E5__2 != null)
					{
						((IDisposable)_003CwebRequest_003E5__2).Dispose();
					}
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
			_003C_003Et__builder.SetResult(result);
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

	[CompilerGenerated]
	private bool HFAPEMNBMPD__BackingField;

	[CompilerGenerated]
	private bool PNCNOFKAOGN__BackingField;

	private const int HIKKMIMGPDD = 10;

	public bool FBLIKIPELPP
	{
		[CompilerGenerated]
		get
		{
			return HFAPEMNBMPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFAPEMNBMPD__BackingField = value;
		}
	}

	public bool IOKAJPAMCMD
	{
		[CompilerGenerated]
		get
		{
			return PNCNOFKAOGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNCNOFKAOGN__BackingField = value;
		}
	}

	public override void ClearSysData()
	{
		FBLIKIPELPP = false;
	}

	public void AIFCIHCOGPE()
	{
		if (!FBLIKIPELPP)
		{
			LoggerHelper.Error("[LogReport] 当前用户不在白名单, 不可上传Log!");
			return;
		}
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(260069);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(260068);
		MessageBox.FJCKNDEFDKB(fGEANDDHBBM, fCMKJABEDAA, null, (object NBGPKFCBCMC) =>
		{
			GNOBOBHCGAE(JMFKALNHAMM.NormalLog);
		}, null, 0, 0, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	public override void AOLIBMFIGEL()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JHOEIEDKMKN>(AFKDMDMGOAJ.MsgScUserSendLog, FCIKCJDAMMC);
	}

	[CompilerGenerated]
	private void ICHOBFNCOOA(object NBGPKFCBCMC)
	{
		GNOBOBHCGAE(JMFKALNHAMM.NormalLog);
	}

	private void FCIKCJDAMMC(JHOEIEDKMKN LHFNMFCGFHD)
	{
		FBLIKIPELPP = LHFNMFCGFHD.BFNMHCFDELN == FGLCGGHCKLD.Allow;
		Singleton<KOOODOBOGBA>.Instance.BCANDBBGAKC();
		GameRoot.Instance.KEOFHCPAJHM();
	}

	public override void CLOLOIGJNFF()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JHOEIEDKMKN>(AFKDMDMGOAJ.MsgScUserSendLog, FCIKCJDAMMC);
	}

	[AsyncStateMachine(typeof(GCKGOBHPPML))]
	private UniTask<CHCAEGMPMLD> CBHANJDDBNA(string FMBBPDFFBOA, string FLJLLILPOHI, JMFKALNHAMM KLECKPMNJPK, long DJBGJECPPLA, string FBIHLBMACFJ)
	{
		GCKGOBHPPML stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.url = FMBBPDFFBOA;
		stateMachine.token = FLJLLILPOHI;
		stateMachine.logReportType = KLECKPMNJPK;
		stateMachine.timestamp = DJBGJECPPLA;
		stateMachine.filePath = FBIHLBMACFJ;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<CHCAEGMPMLD>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder<CHCAEGMPMLD> asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(HGEGJFOGMHB))]
	private UniTask GNOBOBHCGAE(JMFKALNHAMM KLECKPMNJPK)
	{
		HGEGJFOGMHB stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.logReportType = KLECKPMNJPK;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
