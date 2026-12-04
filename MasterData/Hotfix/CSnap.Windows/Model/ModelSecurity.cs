#define LOG_PUBLISH
using System.Collections;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using Google.Protobuf;
using ProtoCsmsg;
using UnityEngine;

namespace Model;

public class ModelSecurity : ModelBase
{
	private const float SendTokenIntervalMin = 180f;

	private const float SendTokenIntervalMax = 240f;

	private float _nextCheckTime;

	private Coroutine _sendCo;

	protected override void Ctor()
	{
		Signals.Get<OnEnterBattleSignal>().AddListener(OnEnterBattle);
		Signals.Get<OnExitBattleSignal>().AddListener(OnExitBattle);
		BindServerMessage(typeof(SC_AntiCheatRsp), OnAntiCheatRsp);
	}

	protected override void Dtor()
	{
		Signals.Get<OnEnterBattleSignal>().RemoveListener(OnEnterBattle);
		Signals.Get<OnExitBattleSignal>().RemoveListener(OnExitBattle);
		UnbindServerMessage(typeof(SC_AntiCheatRsp), OnAntiCheatRsp);
	}

	protected override void OnReset()
	{
		_nextCheckTime = 0f;
		StopRandomTimeSendToken();
	}

	private void OnEnterBattle()
	{
		StopRandomTimeSendToken();
		StartRandomTimeSendToken();
	}

	private void OnExitBattle()
	{
		StopRandomTimeSendToken();
	}

	private void SendAntiCheatReq(int code, string token, int osType, uint battleId)
	{
		CS_AntiCheatReq cS_AntiCheatReq = GenericPool<CS_AntiCheatReq>.Get();
		cS_AntiCheatReq.Ret = code;
		cS_AntiCheatReq.Token = token;
		cS_AntiCheatReq.OsId = osType;
		cS_AntiCheatReq.BattleId = (int)battleId;
		cS_AntiCheatReq.Ip = Util.GetLocalIPv4();
		NetManager.Instance.Send(cS_AntiCheatReq);
		GenericPool<CS_AntiCheatReq>.Release(cS_AntiCheatReq, collectionCheck: false);
	}

	private void OnAntiCheatRsp(IMessage message)
	{
		SC_AntiCheatRsp sC_AntiCheatRsp = message as SC_AntiCheatRsp;
		if (sC_AntiCheatRsp.ErrCode != 0)
		{
			CSnapLogInstance.Error($"[OnAntiCheatRsp] err={sC_AntiCheatRsp.ErrCode} token={sC_AntiCheatRsp.Token}");
		}
	}

	private void OnGetTokenFinished(int code, string token, int osType)
	{
		if (code != 200)
		{
			CSnapLogInstance.Error($"[ModelSecurity][OnGetTokenFinished]GetTokenFailed,code={code},token={token},osType={osType}");
			return;
		}
		uint battleId = (ModelFacade4All.GetModel<ModelBattle>().IsInBattle ? DSConnectionBlackBoard.BattleId : 0u);
		SendAntiCheatReq(code, token, osType, battleId);
	}

	private IEnumerator RandomSendTokenInBattleCo()
	{
		ModelBattle modelBattle = ModelFacade4All.GetModel<ModelBattle>();
		while (modelBattle.IsInBattle)
		{
			float time = Time.time;
			if (time < _nextCheckTime)
			{
				yield return null;
				continue;
			}
			_nextCheckTime = time + Random.Range(180f, 240f);
			yield return MonoSingleton<YiDunSDKManager>.Instance.GetTokenAsync(OnGetTokenFinished);
		}
		_sendCo = null;
	}

	private void StartRandomTimeSendToken()
	{
		_nextCheckTime = Time.time;
		_sendCo = MonoSingleton<YiDunSDKManager>.Instance.StartCoroutine(RandomSendTokenInBattleCo());
	}

	private void StopRandomTimeSendToken()
	{
		if (_sendCo != null && MonoSingleton<YiDunSDKManager>.HasInstance())
		{
			MonoSingleton<YiDunSDKManager>.Instance.StopCoroutine(_sendCo);
		}
		_sendCo = null;
	}

	public void SendTokenOnLogin()
	{
		MonoSingleton<YiDunSDKManager>.Instance.StartCoroutine(MonoSingleton<YiDunSDKManager>.Instance.GetTokenAsync(OnGetTokenFinished));
	}
}
