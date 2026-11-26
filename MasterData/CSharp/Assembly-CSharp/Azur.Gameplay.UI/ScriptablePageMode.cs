using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Log;
using Azur.Gameplay.Timeline;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public abstract class ScriptablePageMode : IClass
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartWait_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode _003C_003E4__this;

		public UniTask<bool> task;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					scriptablePageMode.lazy = task.ToAsyncLazy();
					awaiter = scriptablePageMode.GetAwaiter();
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
				result = awaiter.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitClose_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode _003C_003E4__this;

		public bool isTransition;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result;
			try
			{
				bool flag = default;
				if (num != 0)
				{
					flag = true;
				}
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						if (UIPerformanceMgr.Instance.IsCollecting)
						{
							UIPerformanceMgr.Instance.CloseUI(scriptablePageMode.name);
						}
						if (isTransition)
						{
							UIEntityRegistry.RunTransitionSystem(scriptablePageMode.page, EUITransitionType.Close);
							scriptablePageMode.page.PlayTransition(EUITransitionType.Close);
						}
						if (scriptablePageMode.page.status == EUIStatus.Showed)
						{
							UIManager.TriggerBehaviour(EUIStatus.Hide, scriptablePageMode.page);
						}
						UIManager.TriggerBehaviour(EUIStatus.Closed, scriptablePageMode.page);
						if ((bool)scriptablePageMode.page.gameObject && scriptablePageMode.page.gameObject.GetComponent<CanvasGroup>() != null)
						{
							scriptablePageMode.page.gameObject.GetComponent<CanvasGroup>().interactable = false;
						}
						TransitionComponent component = scriptablePageMode.page.GetComponent<TransitionComponent>();
						if (!isTransition || component == null)
						{
							goto IL_0157;
						}
						component.blendDefinition.PlayChildBlendDefinitionNotBind(EUITransitionType.Close);
						awaiter = component.PlayTransition(EUITransitionType.Close, component.blendDefinition.GetLastBlendDefinitionTime(EUITransitionType.Close)).GetAwaiter();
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
					flag = awaiter.GetResult();
					goto IL_0157;
					IL_0157:
					if ((bool)scriptablePageMode.page.gameObject && scriptablePageMode.page.gameObject.GetComponent<CanvasGroup>() != null)
					{
						scriptablePageMode.page.gameObject.GetComponent<CanvasGroup>().interactable = true;
					}
					if (flag)
					{
						scriptablePageMode.ShowOrHide(showOrHide: false);
					}
					scriptablePageMode.page.status = EUIStatus.None;
				}
				catch (Exception ex)
				{
					flag = false;
					MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
				}
				result = flag;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitCloseAndDestroy_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode _003C_003E4__this;

		public bool isTransition;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result;
			try
			{
				UniTask.Awaiter awaiter;
				UniTask<bool>.Awaiter awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e2;
					}
					awaiter2 = scriptablePageMode.WaitClose(isTransition).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter2.GetResult();
				awaiter = UniTask.DelayFrame(3).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_00e2;
				IL_00e2:
				awaiter.GetResult();
				scriptablePageMode.Destroy();
				result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitCreated_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode _003C_003E4__this;

		private Stopwatch _003Csw_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result;
			try
			{
				WaitComponent component = default;
				UniTask<bool>.Awaiter awaiter;
				bool flag = default;
				switch (num)
				{
				default:
				{
					ResConfig resConfig = scriptablePageMode.page.config.resConfig;
					flag = false;
					if (UIPerformanceMgr.Instance.IsCollecting)
					{
						_003Csw_003E5__2 = new Stopwatch();
						_003Csw_003E5__2.Start();
						awaiter = scriptablePageMode.page.Generate(resConfig.assetRelateName, UIManager.root, resConfig.forceSync || UIManager.isForceSyncLoad, defaultActive: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d5;
					}
					awaiter = scriptablePageMode.page.Generate(resConfig.assetRelateName, UIManager.root, resConfig.forceSync || UIManager.isForceSyncLoad, defaultActive: true).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0178;
				}
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0178;
				case 2:
					{
						try
						{
							if (num != 2)
							{
								if (component != null)
								{
									awaiter = component.Wait().GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__1 = awaiter;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_0297;
								}
								break;
							}
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0297;
							IL_0297:
							flag = awaiter.GetResult();
						}
						catch (Exception ex)
						{
							MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
							flag = false;
						}
						break;
					}
					IL_0178:
					flag = awaiter.GetResult();
					goto IL_0181;
					IL_0181:
					if (scriptablePageMode.page.config.mode == EUIMode.Exclusive && scriptablePageMode.page.blurBackground != null)
					{
						List<Page> allPages = UIManager.GetAllPages(EUIGroup.Stack);
						for (int num2 = allPages.Count - 1; num2 >= 0; num2--)
						{
							Page page = allPages.get_Item(num2);
							if (page.gameObject != null && BlurBackgroundFeatureStack.IsRenderTextureExists(page.gameObject.GetInstanceID()))
							{
								BlurBackgroundFeatureStack.GetRenderTexture(scriptablePageMode.page.gameObject.GetInstanceID(), BlurBackgroundFeatureStack.GetRenderTexture(page.gameObject.GetInstanceID()));
								break;
							}
						}
					}
					if (!flag)
					{
						break;
					}
					component = scriptablePageMode.page.GetComponent<WaitComponent>();
					goto case 2;
					IL_00d5:
					flag = awaiter.GetResult();
					scriptablePageMode.createPrefabCostTime = _003Csw_003E5__2.ElapsedMilliseconds;
					_003Csw_003E5__2 = null;
					goto IL_0181;
				}
				result = flag;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitHide_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isTransition;

		public ScriptablePageMode _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result;
			try
			{
				bool flag;
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					if (isTransition)
					{
						UIEntityRegistry.RunTransitionSystem(scriptablePageMode.page, EUITransitionType.Hide);
						scriptablePageMode.page.PlayTransition(EUITransitionType.Hide);
					}
					UIManager.TriggerBehaviour(EUIStatus.Hide, scriptablePageMode.page);
					TransitionComponent component = scriptablePageMode.page.GetComponent<TransitionComponent>();
					flag = true;
					if (!isTransition || component == null)
					{
						goto IL_00d4;
					}
					component.blendDefinition.PlayChildBlendDefinitionNotBind(EUITransitionType.Hide);
					awaiter = component.PlayTransition(EUITransitionType.Hide, component.blendDefinition.GetLastBlendDefinitionTime(EUITransitionType.Hide)).GetAwaiter();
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
				flag = awaiter.GetResult();
				goto IL_00d4;
				IL_00d4:
				if (flag)
				{
					scriptablePageMode.ShowOrHide(showOrHide: false);
				}
				result = flag;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitPlayOpenTransition_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				UIEntityRegistry.RunTransitionSystem(scriptablePageMode.page, EUITransitionType.Open);
				scriptablePageMode.page.PlayTransition(EUITransitionType.Open);
				TransitionComponent component = scriptablePageMode.page.GetComponent<TransitionComponent>();
				if (component != null)
				{
					component.blendDefinition.PlayChildBlendDefinitionNotBind(EUITransitionType.Open);
					awaiter = component.PlayTransition(EUITransitionType.Open, component.blendDefinition.GetLastBlendDefinitionTime(EUITransitionType.Open)).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00a9;
				}
				result = true;
				goto end_IL_000e;
				IL_00a9:
				result = awaiter.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitShow_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode _003C_003E4__this;

		public bool isTransition;

		public bool topStateChange;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result;
			try
			{
				bool flag;
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					scriptablePageMode.ShowOrHide(showOrHide: true);
					if (isTransition)
					{
						UIEntityRegistry.RunTransitionSystem(scriptablePageMode.page, EUITransitionType.Show);
						scriptablePageMode.page.PlayTransition(EUITransitionType.Show);
					}
					if (topStateChange)
					{
						scriptablePageMode.group.OnTopUIChange();
					}
					UIManager.TriggerBehaviour(EUIStatus.Showed, scriptablePageMode.page);
					TransitionComponent component = scriptablePageMode.page.GetComponent<TransitionComponent>();
					flag = true;
					if (!isTransition || component == null)
					{
						goto IL_00ee;
					}
					component.blendDefinition.PlayChildBlendDefinitionNotBind(EUITransitionType.Show);
					awaiter = component.PlayTransition(EUITransitionType.Show, component.blendDefinition.GetLastBlendDefinitionTime(EUITransitionType.Show)).GetAwaiter();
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
				flag = awaiter.GetResult();
				goto IL_00ee;
				IL_00ee:
				scriptablePageMode.ShowOrHide(showOrHide: true);
				result = flag;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitTransitionOpen_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ScriptablePageMode _003C_003E4__this;

		private bool _003Cresult_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ScriptablePageMode scriptablePageMode = _003C_003E4__this;
			bool result2;
			try
			{
				if ((uint)num > 1u)
				{
					_003Cresult_003E5__2 = true;
				}
				try
				{
					UniTask.Awaiter awaiter;
					UniTask<bool>.Awaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01f7;
						}
						scriptablePageMode.ShowOrHide(showOrHide: true);
						if (UIPerformanceMgr.Instance.IsCollecting)
						{
							Stopwatch stopwatch = new Stopwatch();
							stopwatch.Start();
							UIManager.TriggerBehaviour(EUIStatus.PreOpen, scriptablePageMode.page);
							scriptablePageMode.preOpenCostTime = stopwatch.ElapsedMilliseconds;
							stopwatch.Stop();
							long num2;
							if (scriptablePageMode.m_sw != null)
							{
								scriptablePageMode.m_sw.Stop();
								num2 = scriptablePageMode.m_sw.ElapsedMilliseconds;
							}
							else
							{
								num2 = (long)(scriptablePageMode.createPrefabCostTime + scriptablePageMode.preOpenCostTime);
							}
							UIPerformanceMgr.Instance.OpenUI(scriptablePageMode.name, scriptablePageMode.preOpenCostTime, scriptablePageMode.createPrefabCostTime, num2);
						}
						else
						{
							UIManager.TriggerBehaviour(EUIStatus.PreOpen, scriptablePageMode.page);
						}
						scriptablePageMode.RefreshPagePanel();
						if (pageCommonCutIn.pageName == scriptablePageMode.name)
						{
							UIManager.CloseCutin(scriptablePageMode.name);
						}
						awaiter2 = scriptablePageMode.WaitPlayOpenTransition().GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = awaiter2.GetResult();
					_003Cresult_003E5__2 = result;
					if ("pageCommonCutIn" != scriptablePageMode.name && pageCommonCutIn.IsCutin())
					{
						awaiter = UniTask.WaitWhile(() => pageCommonCutIn.IsCutin()).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01f7;
					}
					goto IL_01fe;
					IL_01fe:
					if (_003Cresult_003E5__2)
					{
						UIManager.TriggerBehaviour(EUIStatus.Opened, scriptablePageMode.page);
						UIManager.TriggerBehaviour(EUIStatus.Showed, scriptablePageMode.page);
					}
					goto end_IL_001a;
					IL_01f7:
					awaiter.GetResult();
					goto IL_01fe;
					end_IL_001a:;
				}
				catch (Exception ex)
				{
					_003Cresult_003E5__2 = false;
					MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
				}
				result2 = _003Cresult_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	protected AsyncLazy<bool> lazy;

	public PageConfig config;

	public UIGroupBase group;

	private Stopwatch m_sw;

	private static UniTaskCompletionSource<bool> s_cutInCloseAnimTriggerCompletionSource;

	public float preOpenCostTime;

	public float createPrefabCostTime;

	public bool m_IsOnlyCloseUI;

	public UIOptions m_UIOptions;

	private Dictionary<string, EUIPageHideMode> m_PageHideModeDict = new Dictionary<string, EUIPageHideMode> { 
	{
		"pageMainCity",
		EUIPageHideMode.ScaleMode
	} };

	private readonly Vector2 m_HidePosition = new Vector2(-100000f, -100000f);

	private readonly Vector2 m_ShowPosition = new Vector2(0f, 0f);

	private readonly Vector3 m_HideScale = new Vector3(0f, 1f, 1f);

	private readonly Vector3 m_ShowScale = new Vector3(1f, 1f, 1f);

	private readonly float m_HideAlpha;

	private readonly float m_ShowAlpha = 1f;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Page page { get; private set; }

	public EUIStatus status
	{
		get
		{
			if (page != null)
			{
				return page.status;
			}
			return EUIStatus.None;
		}
	}

	public string name => config.name;

	public static ScriptablePageMode Create(PageConfig config, UIGroupBase group)
	{
		ScriptablePageMode scriptablePageMode = null;
		switch (config.mode)
		{
		case EUIMode.Coexist:
			scriptablePageMode = ClassManager.Get<CoexistSPM>();
			break;
		case EUIMode.Exclusive:
			scriptablePageMode = ClassManager.Get<ExclusiveSPM>();
			break;
		case EUIMode.Replace:
			scriptablePageMode = ClassManager.Get<ReplaceSPM>();
			break;
		case EUIMode.Simple:
			scriptablePageMode = ClassManager.Get<SimpleSPM>();
			break;
		}
		if (scriptablePageMode != null)
		{
			scriptablePageMode.config = config;
			scriptablePageMode.group = group;
			scriptablePageMode.page = UIEntityRegistry.CreateAndAddEntity(config.csType, config) as Page;
		}
		return scriptablePageMode;
	}

	public void StartPerformanceCollect()
	{
		m_sw = new Stopwatch();
		m_sw.Start();
	}

	private static void Remove(ScriptablePageMode mode)
	{
		if (!mode.m_IsOnlyCloseUI)
		{
			ClassManager.Free(mode);
		}
	}

	public abstract UniTask<bool> OpenAsync(UIOptions options);

	public virtual async UniTask CloseAsync(bool isTransition, bool isDestroy, bool isBackTo = false)
	{
		if (!isBackTo)
		{
			group.OnTopUIChange();
		}
		await this;
		if (isDestroy)
		{
			await WaitCloseAndDestroy(isTransition);
		}
		else
		{
			await WaitClose(isTransition);
		}
	}

	public virtual async UniTask ShowOrHideAsync(bool showOrHide, bool isTransition = true)
	{
		await this;
		if (showOrHide)
		{
			if (status != EUIStatus.Showed)
			{
				await WaitShow(isTransition);
			}
		}
		else if (status != EUIStatus.Hide)
		{
			await WaitHide(isTransition);
		}
	}

	[AsyncStateMachine(typeof(_003CStartWait_003Ed__31))]
	protected UniTask<bool> StartWait(UniTask<bool> task)
	{
		_003CStartWait_003Ed__31 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.task = task;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public UniTask<bool>.Awaiter GetAwaiter()
	{
		if (lazy == null)
		{
			return default;
		}
		return lazy.GetAwaiter();
	}

	public void SetOptions(UIOptions options)
	{
		page.SetOptions(options);
	}

	public void RefreshPagePanel()
	{
		page.RefreshPagePanel();
	}

	public void RefreshBlurBackground()
	{
		if ((bool)page.blurBackground && page.isBlurBackgroundEnabled)
		{
			BlurBackgroundFeatureStack.SetTop(page.blurBackground);
		}
	}

	public void SetOrder(int order)
	{
		switch (config.group)
		{
		case EUIGroup.Stack:
			order = order;
			break;
		case EUIGroup.Freedom:
			order = config.order;
			break;
		}
		if (page == null || !page.canvas)
		{
			return;
		}
		int num = UIManager.recorder.GetLayerRootBaseOrder(config.layerOrder) + order;
		if (page.canvas.sortingOrder != num)
		{
			page.canvas.sortingOrder = num;
			LSortingOrderFromCanvas[] componentsInChildren = page.gameObject.GetComponentsInChildren<LSortingOrderFromCanvas>(includeInactive: false);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetMarkDirty();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CWaitCreated_003Ed__37))]
	protected UniTask<bool> WaitCreated()
	{
		_003CWaitCreated_003Ed__37 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitTransitionOpen_003Ed__38))]
	protected UniTask<bool> WaitTransitionOpen()
	{
		_003CWaitTransitionOpen_003Ed__38 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitPlayOpenTransition_003Ed__39))]
	protected UniTask<bool> WaitPlayOpenTransition()
	{
		_003CWaitPlayOpenTransition_003Ed__39 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitClose_003Ed__40))]
	protected UniTask<bool> WaitClose(bool isTransition = true)
	{
		_003CWaitClose_003Ed__40 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.isTransition = isTransition;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitShow_003Ed__41))]
	protected UniTask<bool> WaitShow(bool isTransition = true, bool topStateChange = false)
	{
		_003CWaitShow_003Ed__41 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.isTransition = isTransition;
		stateMachine.topStateChange = topStateChange;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitHide_003Ed__42))]
	protected UniTask<bool> WaitHide(bool isTransition = true)
	{
		_003CWaitHide_003Ed__42 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.isTransition = isTransition;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected void OpenWithCutInAsync(PageConfig data)
	{
		if (!(data.name == "pageCommonCutIn") && !(data.name == "pageShortcutGuidePc") && !(data.name == UIPageName.pageMainCity) && data.cutinType > 0)
		{
			if (data.blackMaskClosedCallBack)
			{
				UIManager.OpenCutin(data.cutinType);
			}
			else
			{
				UIManager.OpenCutin(data.name, data.cutinType, 2);
			}
		}
	}

	public virtual void onTopChange()
	{
		bool flag = group != null && page != null && group.IsPageOnTop(page, isLastState: true);
		try
		{
			page.OnTopChange();
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
		if (((group != null && page != null) & flag) && !group.IsPageOnTop(page))
		{
			WarnIfPipelineStillHeldAfterLeavingTop();
		}
		if (group.top == this)
		{
			UIManager.audioMiddleware.OnPageBackToTop(page);
		}
	}

	private void WarnIfPipelineStillHeldAfterLeavingTop()
	{
		if (TimelineLoadMgr.Get(page) != null)
		{
			MJLog.LogError("[UI Pipeline] 界面离开顶层后需要卸载相关pipeline资源（未调用 TimelineLoadMgr.Dispose）：page={0}", page.name, ELogModule.UIMgr);
		}
	}

	protected virtual void ShowOrHide(bool showOrHide)
	{
		if (page == null)
		{
			return;
		}
		if (showOrHide)
		{
			CanvasUpdateRegistry.instance.MarkScrollActive(5);
		}
		if (m_PageHideModeDict.TryGetValue(page.name, out var value))
		{
			if (showOrHide && !page.gameObject.activeSelf)
			{
				page.gameObject.ActiveTrans(isActive: true);
			}
			switch (value)
			{
			case EUIPageHideMode.ActiveMode:
				page.gameObject.ActiveTrans(showOrHide);
				break;
			case EUIPageHideMode.PositionMode:
				page.rectTransform.anchoredPosition = (showOrHide ? m_ShowPosition : m_HidePosition);
				break;
			case EUIPageHideMode.ScaleMode:
				page.gameObject.transform.localScale = (showOrHide ? m_ShowScale : m_HideScale);
				break;
			case EUIPageHideMode.AlphaMode:
				page.gameObject.GetComponent<CanvasGroup>().alpha = (showOrHide ? m_ShowAlpha : m_HideAlpha);
				break;
			}
		}
		else
		{
			if (showOrHide && page.rectTransform.localScale.Equals(m_HideScale))
			{
				page.rectTransform.localScale = m_ShowScale;
			}
			page.gameObject.ActiveTrans(showOrHide);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitCloseAndDestroy_003Ed__54))]
	protected UniTask<bool> WaitCloseAndDestroy(bool isTransition = true)
	{
		_003CWaitCloseAndDestroy_003Ed__54 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.isTransition = isTransition;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Destroy()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(page);
		Remove(this);
	}

	public void OnReset()
	{
		page = null;
		lazy = null;
	}
}
