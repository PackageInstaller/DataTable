using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class FormationModule : Singleton<FormationModule>, CNetFormation, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendSaveFormation_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FormationPOD pod;

		public FormationModule _003C_003E4__this;

		private UniTask<CNetFormation.SaveFormationResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			FormationModule formationModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<CNetFormation.SaveFormationResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_saveFormation(pod).GetAwaiter();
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
				if (awaiter.GetResult().IsSuccess)
				{
					FormationData arg = formationModule.ChangeData(pod);
					MsgDispatcher.Broadcast(MsgEventType.FormationChanged, arg);
					result = true;
				}
				else
				{
					result = false;
				}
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

	private FormationModuleData moduleData => GameDataCenter.PlayerData?.formation;

	public int defaultFormId => moduleData.defaultFormId;

	public static CNetFormation NetCore => Singleton<FormationModule>.Instance;

	private FormationModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		FormationModuleData formation = new FormationModuleData(playerPOD.defFormId);
		GameDataCenter.PlayerData.formation = formation;
		foreach (FormationPOD form in playerPOD.forms)
		{
			ChangeData(form);
		}
	}

	public void ClearModule()
	{
		FormationModuleData formation = GameDataCenter.PlayerData.formation;
		GameDataCenter.PlayerData.formation = null;
		formation?.Clear();
	}

	void CNetFormation.SC_notifyFormation(ISession session, FormationPOD formationPOD)
	{
		FormationData arg = ChangeData(formationPOD);
		MsgDispatcher.Broadcast(MsgEventType.FormationChanged, arg);
	}

	public void SC_setDefaultResult(ISession session, ref CNetFormation.SetDefaultResultData data)
	{
		if (data.IsSuccess)
		{
			moduleData.UpdateDefaultFomrId(data.formId);
			MsgDispatcher.Broadcast(MsgEventType.FormationDefaultFomrIdChanged);
		}
		NetCore._SC_setDefaultResult(session, ref data);
	}

	ISession CNetFormation.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	[AsyncStateMachine(typeof(_003CSendSaveFormation_003Ed__12))]
	public UniTask<bool> SendSaveFormation(FormationPOD pod)
	{
		_003CSendSaveFormation_003Ed__12 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.pod = pod;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected FormationData ChangeData(FormationPOD pod)
	{
		FormationData formation = moduleData.GetFormation(pod.formId);
		if (formation == null)
		{
			LogGame.LogError($"同步了不存在的队伍，FormId = {pod.formId}");
			return null;
		}
		formation.Sync(pod);
		return formation;
	}

	public FormationData GetFormationByIndex(int index)
	{
		return moduleData.GetFormationByIndex(index);
	}

	public FormationData GetFormation(int formId)
	{
		return GetFormationByIndex(formId - 1);
	}

	public int FormIndex2Pos(int index)
	{
		int num = ((index < FormationConst.RegularMemberCount) ? 1 : (FormationConst.BenchStartPos - FormationConst.RegularMemberCount));
		return index + num;
	}

	public int FormPos2Index(int pos)
	{
		int num = ((pos < FormationConst.BenchStartPos) ? 1 : (FormationConst.BenchStartPos - FormationConst.RegularMemberCount));
		return pos - num;
	}
}
