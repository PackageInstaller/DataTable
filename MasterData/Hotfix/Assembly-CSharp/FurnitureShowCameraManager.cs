using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cinemachine;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UI._3DModel.FurnitureShowScene;
using UnityEngine;

public class FurnitureShowCameraManager : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HMCPFFJEPDI : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureShowCameraManager _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			FurnitureShowCameraManager furnitureShowCameraManager = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					furnitureShowCameraManager.Camera.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseIn;
					furnitureShowCameraManager.Camera.m_DefaultBlend.m_Time = 0.9f;
					MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.showMode = FurnitureShowHelper.PKFNINLHNOI.Free;
					MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.EntersFreeStarAction?.Invoke();
					furnitureShowCameraManager.JEDMLNAMCIJ();
					awaiter = UniTask.Delay(1000).GetAwaiter();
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
				if (!furnitureShowCameraManager.Camera.IsBlending)
				{
					MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.EntersFreeEndAction?.Invoke();
				}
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
	private struct ANHAGDCDKBN : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureShowCameraManager _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			FurnitureShowCameraManager furnitureShowCameraManager = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					furnitureShowCameraManager.Camera.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseIn;
					furnitureShowCameraManager.Camera.m_DefaultBlend.m_Time = 0.9f;
					MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.showMode = FurnitureShowHelper.PKFNINLHNOI.Display;
					MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.EntersDisplayStarAction?.Invoke();
					furnitureShowCameraManager.JEDMLNAMCIJ();
					awaiter = UniTask.Delay(1000).GetAwaiter();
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
				if (!furnitureShowCameraManager.Camera.IsBlending)
				{
					MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.EntersDisplayEndAction?.Invoke();
				}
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

	[SerializeField]
	public Transform CamerLookAtPos;

	[SerializeField]
	public CinemachineBrain Camera;

	[SerializeField]
	public CinemachineVirtualCamera FurnitureCameraPoint1;

	[SerializeField]
	public CinemachineVirtualCamera FurnitureCameraPoint2;

	[SerializeField]
	public CinemachineVirtualCamera BigFurnitureCameraPoint1;

	[SerializeField]
	public CinemachineVirtualCamera BigFurnitureCameraPoint2;

	[SerializeField]
	public CinemachineVirtualCamera HandmadeCameraPoint1;

	[SerializeField]
	public CinemachineVirtualCamera HandmadeCameraPoint2;

	private bool PKMOINEKCNC;

	[AsyncStateMachine(typeof(ANHAGDCDKBN))]
	public UniTask ICCOCDHOFND()
	{
		ANHAGDCDKBN stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(HMCPFFJEPDI))]
	public UniTask JBMMDGNKKJN()
	{
		HMCPFFJEPDI stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void OGAOOIPPDGI()
	{
		if (!PKMOINEKCNC)
		{
			PKMOINEKCNC = true;
			Camera.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.Cut;
			Camera.m_DefaultBlend.m_Time = 0f;
			MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.showMode = FurnitureShowHelper.PKFNINLHNOI.Display;
		}
		else
		{
			Camera.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseIn;
			Camera.m_DefaultBlend.m_Time = 0.9f;
		}
		JEDMLNAMCIJ();
	}

	private void JEDMLNAMCIJ()
	{
		switch (MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.FurnitureShowObjManager.EPKHBCEFKNB)
		{
		case FurnitureShowObjManager.ELJJMHKNFBB.Standard:
			if (MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.showMode == FurnitureShowHelper.PKFNINLHNOI.Display)
			{
				FurnitureCameraPoint1.gameObject.SetActive(value: true);
				FurnitureCameraPoint2.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint1.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint2.gameObject.SetActive(value: false);
				HandmadeCameraPoint1.gameObject.SetActive(value: false);
				HandmadeCameraPoint2.gameObject.SetActive(value: false);
			}
			else
			{
				FurnitureCameraPoint1.gameObject.SetActive(value: false);
				FurnitureCameraPoint2.gameObject.SetActive(value: true);
				BigFurnitureCameraPoint1.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint2.gameObject.SetActive(value: false);
				HandmadeCameraPoint1.gameObject.SetActive(value: false);
				HandmadeCameraPoint2.gameObject.SetActive(value: false);
			}
			break;
		case FurnitureShowObjManager.ELJJMHKNFBB.Big:
			if (MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.showMode == FurnitureShowHelper.PKFNINLHNOI.Display)
			{
				FurnitureCameraPoint1.gameObject.SetActive(value: false);
				FurnitureCameraPoint2.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint1.gameObject.SetActive(value: true);
				BigFurnitureCameraPoint2.gameObject.SetActive(value: false);
				HandmadeCameraPoint1.gameObject.SetActive(value: false);
				HandmadeCameraPoint2.gameObject.SetActive(value: false);
			}
			else
			{
				FurnitureCameraPoint1.gameObject.SetActive(value: false);
				FurnitureCameraPoint2.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint1.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint2.gameObject.SetActive(value: true);
				HandmadeCameraPoint1.gameObject.SetActive(value: false);
				HandmadeCameraPoint2.gameObject.SetActive(value: false);
			}
			break;
		case FurnitureShowObjManager.ELJJMHKNFBB.Handmade:
			if (MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.showMode == FurnitureShowHelper.PKFNINLHNOI.Display)
			{
				FurnitureCameraPoint1.gameObject.SetActive(value: false);
				FurnitureCameraPoint2.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint1.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint2.gameObject.SetActive(value: false);
				HandmadeCameraPoint1.gameObject.SetActive(value: true);
				HandmadeCameraPoint2.gameObject.SetActive(value: false);
			}
			else
			{
				FurnitureCameraPoint1.gameObject.SetActive(value: false);
				FurnitureCameraPoint2.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint1.gameObject.SetActive(value: false);
				BigFurnitureCameraPoint2.gameObject.SetActive(value: false);
				HandmadeCameraPoint1.gameObject.SetActive(value: false);
				HandmadeCameraPoint2.gameObject.SetActive(value: true);
			}
			break;
		}
	}

	private void AMJILNONJIP(Quaternion DHGMFPJDFNG)
	{
		CamerLookAtPos.transform.rotation = DHGMFPJDFNG;
	}

	public FurnitureShowCameraManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
